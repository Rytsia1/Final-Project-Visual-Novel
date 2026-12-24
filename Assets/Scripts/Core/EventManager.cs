using System;
using System.Data;
using System.Collections.Generic;
using UnityEngine;
using Tokimemo.Simulation;

public class EventManager : MonoBehaviour
{
    private static EventManager _instance;
    public static EventManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<EventManager>();
                if (_instance == null)
                {
                    GameObject core = GameObject.Find("GAME_CORE") ?? GameObject.Find("[GAME_CORE]");
                    if (core != null)
                    {
                        _instance = core.AddComponent<EventManager>();
                    }
                    else
                    {
                        GameObject go = new GameObject("[EventManager]");
                        _instance = go.AddComponent<EventManager>();
                    }
                }
            }
            return _instance;
        }
        private set => _instance = value;
    }

    public event Action<GameEvent> OnEventTriggered;
    public event Action<GameEvent> OnEventCompleted;
    public event Action<string, int> OnFlagChanged;

    // Event yang dialog/gameplay-nya sedang berjalan (belum mencapai CompleteEvent).
    // Mencegah re-trigger event yang sama (atau event lain) sebelum sequence saat ini
    // benar-benar selesai — lihat ExecuteEvent() dan CompleteEvent().
    private GameEvent _activeEvent = null;
    public bool IsEventInProgress => _activeEvent != null;

    // State rangkaian pemicu aktif untuk dukungan chain_after & event_max_per_trigger (07_EVENT.md 3.2)
    private EventTriggerPoint _currentTriggerPoint = EventTriggerPoint.BLOCK_START;
    private string _currentTriggerParam = null;
    private int _eventsPlayedInCurrentTrigger = 0;
    private IList<(EventTriggerPoint tp, string param)> _currentTriggerChecks;
    private bool _currentMainStoryOnly;
    private Action _pendingSequenceCallback = null;
    private bool _pendingConsumeSlotOnComplete = false;

    public void RequestConsumeSlotOnComplete() => _pendingConsumeSlotOnComplete = true;

    // Penunda STATUS_ONSET yang terjadi di tengah eksekusi aktivitas (07_EVENT.md bagian 2 aturan #3)
    private bool _inActivityScope = false;
    private StatusFlag _queuedStatusOnsets = StatusFlag.None;

    // Pelacakan kondisi ONCE_PER_ONSET pada sesi berjalan (transisi false -> true)
    private readonly HashSet<int> _onsetConditionWasTrue = new HashSet<int>();

    void Awake()
    {
        // Sengaja tanpa DontDestroyOnLoad: manager gameplay hidup per-scene dan memuat ulang
        // state dari SQLite, supaya tidak ada state basi yang terbawa lewat Main Menu.
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            Destroy(this);
        }
    }

    /// <summary>
    /// Mereset state rangkaian sementara di memori (dipanggil setelah SaveManager.LoadGame()).
    /// Riwayat pemicu utama tetap dibaca persisten dari tbl_event_log.
    /// </summary>
    public void ResetRuntimeSequenceState()
    {
        _activeEvent = null;
        _eventsPlayedInCurrentTrigger = 0;
        _pendingSequenceCallback = null;
        _pendingConsumeSlotOnComplete = false;
        _inActivityScope = false;
        _queuedStatusOnsets = StatusFlag.None;
        _onsetConditionWasTrue.Clear();
    }

#if UNITY_EDITOR
    void Update()
    {
        // Debug shortcut F8 untuk memicu evaluasi event secara instan saat testing
        if (InputGetKeyDown(KeyCode.F8))
        {
            Debug.Log("<color=cyan>[DEBUG EVENT ENGINE]</color> Shortcut F8 ditekan -> Mengevaluasi event...");
            bool triggered = TryTriggerEligibleEvent();
            if (!triggered)
            {
                Debug.Log("<color=yellow>[DEBUG EVENT ENGINE]</color> Tidak ada event yang memenuhi syarat kondisi saat ini.");
                if (HUDController.Instance != null)
                {
                    HUDController.Instance.ShowToastNotification("Tidak ada event aktif yang memenuhi syarat saat ini");
                }
            }
        }
    }

    private bool InputGetKeyDown(KeyCode key)
    {
#if ENABLE_INPUT_SYSTEM
        if (UnityEngine.InputSystem.Keyboard.current != null)
        {
            if (key == KeyCode.F8) return UnityEngine.InputSystem.Keyboard.current.f8Key.wasPressedThisFrame;
        }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(key);
#else
        return false;
#endif
    }
#endif

    // =========================================================================
    // 1. DATA-DRIVEN EVENT CONDITION ENGINE (EVALUASI, TITIK CEK & RANTAI)
    // =========================================================================

    /// <summary>
    /// Overload kompatibilitas lama: mengevaluasi titik cek BLOCK_START.
    /// </summary>
    public bool TryTriggerEligibleEvent()
    {
        return TryTriggerEligibleEvent(EventTriggerPoint.BLOCK_START, null, null);
    }

    /// <summary>
    /// Mengambil kandidat event aktif dari SQLite (tbl_events) pada titik cek tertentu,
    /// mengevaluasi seluruh kondisi (14 kolom lama + blocked_by_status + is_npc_initiative + condition_expr)
    /// serta repeat_mode berbasis tbl_event_log, lalu mengeksekusi kandidat prioritas tertinggi.
    /// </summary>
    public bool TryTriggerEligibleEvent(
        EventTriggerPoint triggerPoint,
        string triggerParam = null,
        Action onSequenceFinished = null)
    {
        return TryTriggerInternal(
            new[] { (triggerPoint, triggerParam) },
            primaryTriggerPoint: triggerPoint,
            primaryTriggerParam: triggerParam,
            onSequenceFinished: onSequenceFinished);
    }

    /// <summary>
    /// Membungkus fase mutasi stat di ActivityExecutor agar STATUS_ONSET yang muncul
    /// di tengah aktivitas diantrekan dan dievaluasi bersama kandidat AFTER_ACTIVITY.
    /// </summary>
    public void BeginActivityScope()
    {
        _inActivityScope = true;
    }

    /// <summary>
    /// Dipanggil PlayerStats.ModifyStats saat terjadi transisi status dari tidak aktif ke aktif.
    /// </summary>
    public void NotifyStatusOnset(StatusFlag newlyAddedStatuses)
    {
        if (newlyAddedStatuses == StatusFlag.None) return;

        if (_inActivityScope || _activeEvent != null || (DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive))
        {
            _queuedStatusOnsets |= newlyAddedStatuses;
            return;
        }

        string statusParam = EventTriggerMatcher.FormatStatusFlagsParam(newlyAddedStatuses);
        if (!string.IsNullOrEmpty(statusParam))
        {
            TryTriggerEligibleEvent(EventTriggerPoint.STATUS_ONSET, statusParam, null);
        }
    }

    /// <summary>
    /// Mengakhiri scope aktivitas dan mengevaluasi kandidat AFTER_ACTIVITY bersamaan dengan
    /// kandidat STATUS_ONSET yang sempat tertunda di tengah aktivitas (07_EVENT.md bagian 2 #3).
    /// Mengembalikan true bila ada event VN penuh yang menahan alur (callback onFinished akan dipanggil
    /// setelah rantai event selesai); false bila langsung selesai (tidak ada event atau hanya TOAST).
    /// </summary>
    public bool EndActivityScopeAndTriggerAfterActivity(string activityParam, Action onFinished)
    {
        _inActivityScope = false;
        StatusFlag queued = _queuedStatusOnsets;
        _queuedStatusOnsets = StatusFlag.None;

        var checks = new List<(EventTriggerPoint tp, string param)>
        {
            (EventTriggerPoint.AFTER_ACTIVITY, activityParam)
        };

        if (queued != StatusFlag.None)
        {
            string statusParam = EventTriggerMatcher.FormatStatusFlagsParam(queued);
            if (!string.IsNullOrEmpty(statusParam))
            {
                checks.Add((EventTriggerPoint.STATUS_ONSET, statusParam));
            }
        }

        return TryTriggerInternal(checks, EventTriggerPoint.AFTER_ACTIVITY, activityParam, onFinished);
    }

    /// <summary>
    /// Mengakhiri scope yang dibuka BeginActivityScope() di luar aktivitas (evaluasi akhir hari) dan memutar
    /// STATUS_ONSET yang tertahan. True bila dialognya menahan alur: onFinished dipanggil setelah dialog selesai.
    /// False bila pemanggil harus melanjutkan sendiri.
    /// </summary>
    public bool ReleaseHeldStatusOnsets(Action onFinished)
    {
        _inActivityScope = false;
        StatusFlag queued = _queuedStatusOnsets;
        _queuedStatusOnsets = StatusFlag.None;

        return queued != StatusFlag.None &&
               TryTriggerEligibleEvent(EventTriggerPoint.STATUS_ONSET, EventTriggerMatcher.FormatStatusFlagsParam(queued), onFinished);
    }

    /// <summary>
    /// Jika pemain tidur lebih awal (PU-01 / Burnout) sebelum blok Siang atau Malam sempat jalan,
    /// cek apakah ada Main Story wajib pada blok tersisa hari ini (mis. ST-MS3A H34 Malam / ST-MS3C H36 Siang)
    /// agar Burnout hanya menghapus slot aktivitas, bukan memotong alur Main Story.
    /// </summary>
    public bool TryTriggerSkippedMainStoryBeforeSleep(Action onFinished)
    {
        if (GameManager.Instance == null || DatabaseManager.Instance == null || _activeEvent != null)
            return false;

        TimeBlock currentBlock = GameManager.Instance.currentTimeBlock;
        if (currentBlock == TimeBlock.Malam)
            return false;

        var blocksToCheck = new List<TimeBlock>();
        if (currentBlock == TimeBlock.Pagi)
            blocksToCheck.Add(TimeBlock.Siang);
        blocksToCheck.Add(TimeBlock.Malam);

        Action<int> runAtIndex = null;
        runAtIndex = idx =>
        {
            if (idx >= blocksToCheck.Count)
            {
                onFinished?.Invoke();
                return;
            }
            GameManager.Instance.currentTimeBlock = blocksToCheck[idx];
            var checks = new List<(EventTriggerPoint tp, string param)> { (EventTriggerPoint.BLOCK_START, null) };
            bool started = TryTriggerInternal(checks, EventTriggerPoint.BLOCK_START, null, () => runAtIndex(idx + 1), mainStoryOnly: true);
            if (!started)
            {
                runAtIndex(idx + 1);
            }
        };

        for (int i = 0; i < blocksToCheck.Count; i++)
        {
            GameManager.Instance.currentTimeBlock = blocksToCheck[i];
            var checks = new List<(EventTriggerPoint tp, string param)> { (EventTriggerPoint.BLOCK_START, null) };
            int nextIdx = i + 1;
            if (TryTriggerInternal(checks, EventTriggerPoint.BLOCK_START, null, () => runAtIndex(nextIdx), mainStoryOnly: true))
            {
                return true;
            }
        }

        GameManager.Instance.currentTimeBlock = currentBlock;
        return false;
    }

    private bool TryTriggerInternal(
        IList<(EventTriggerPoint tp, string param)> triggerChecks,
        EventTriggerPoint primaryTriggerPoint,
        string primaryTriggerParam,
        Action onSequenceFinished,
        bool mainStoryOnly = false,
        bool minorOnly = false)
    {
        if (DatabaseManager.Instance == null) return false;
        if (_activeEvent != null) return false;

        try
        {
            int currentDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
            BalanceConfig cfg = ActivityCatalog.Instance != null
                ? ActivityCatalog.Instance.Config
                : BalanceConfig.CreateDefaults();
            EventEvaluationContext ctx = MockContext ?? EventEvaluationContext.CreateFromRuntime();
            EventHistorySnapshot history = LoadEventHistory();

            List<GameEvent> candidates = QueryEnabledEventsForDay(currentDay);
            if (candidates.Count == 0) return false;

            var eligible = new List<(GameEvent evt, EventLogMode mode, EventTriggerPoint matchedTp, string matchedParam)>();

            for (int i = 0; i < candidates.Count; i++)
            {
                GameEvent candidate = candidates[i];
                if (candidate == null || !candidate.isEnabled) continue;
                if (minorOnly && candidate.countsTowardCap) continue;

                // Event berantai (chain_after != null) hanya boleh jalan setelah induknya selesai di CompleteEvent
                if (candidate.chainAfter.HasValue && candidate.chainAfter.Value > 0) continue;

                EventTriggerPoint candTp = candidate.GetTriggerPoint();
                bool matchedTrigger = false;
                string matchedParam = null;

                for (int t = 0; t < triggerChecks.Count; t++)
                {
                    if (EventTriggerMatcher.Matches(candTp, candidate.triggerParam, triggerChecks[t].tp, triggerChecks[t].param))
                    {
                        matchedTrigger = true;
                        matchedParam = triggerChecks[t].param;
                        break;
                    }
                }
                if (!matchedTrigger) continue;
                if (mainStoryOnly && !EventHistorySnapshot.IsMainStoryEvent(candidate.eventId)) continue;

                // Maksimal 1 story event per hari: jika main story (1500-1509 / 1520-1529) sudah tayang FULL hari ini,
                // event arc karakter (1510-1519 / 1530-1549, prioritas >= 60) mundur ke hari cadangan berikutnya.
                if (EventHistorySnapshot.IsCharacterArcEvent(candidate.eventId) && candidate.priority >= 60 &&
                    history.HasPlayedMainStoryOnDay(currentDay))
                {
                    continue;
                }

                bool condPassed = EvaluateConditions(candidate, ctx);
                EventRepeatMode repMode = candidate.GetEffectiveRepeatMode();

                if (repMode == EventRepeatMode.ONCE_PER_ONSET)
                {
                    if (!condPassed)
                    {
                        _onsetConditionWasTrue.Remove(candidate.eventId);
                        continue;
                    }
                }
                else if (!condPassed)
                {
                    continue;
                }

                if (!EventRepeatRules.CanTrigger(
                    candidate.eventId,
                    repMode,
                    candidate.isCompleted,
                    candTp,
                    candidate.cooldownDays,
                    currentDay,
                    history,
                    cfg,
                    out EventLogMode modeToPlay))
                {
                    continue;
                }

                eligible.Add((candidate, modeToPlay, candTp, matchedParam));
            }

            if (eligible.Count == 0) return false;

            // Urutkan deterministik: priority DESC, event_id ASC
            eligible.Sort((a, b) =>
            {
                int cmp = b.evt.priority.CompareTo(a.evt.priority);
                return cmp != 0 ? cmp : a.evt.eventId.CompareTo(b.evt.eventId);
            });

            var top = eligible[0];
            if (top.evt.GetEffectiveRepeatMode() == EventRepeatMode.ONCE_PER_ONSET)
            {
                _onsetConditionWasTrue.Add(top.evt.eventId);
            }

            if (top.mode == EventLogMode.TOAST)
            {
                ExecuteToastEvent(top.evt, top.matchedTp);
                // TOAST tidak menahan alur dialog: langsung lanjutkan (false -> pemanggil menjalankan lanjutan sinkron)
                return false;
            }

            _currentTriggerPoint = primaryTriggerPoint;
            _currentTriggerParam = primaryTriggerParam;
            _currentTriggerChecks = triggerChecks;
            _currentMainStoryOnly = mainStoryOnly;
            if (!minorOnly) _eventsPlayedInCurrentTrigger = top.evt.countsTowardCap ? 1 : 0;
            _pendingSequenceCallback = onSequenceFinished;

            ExecuteEvent(top.evt, top.matchedTp);
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"[EventManager] Terjadi kesalahan saat evaluasi event: {ex.Message}");
            _activeEvent = null;
            _pendingSequenceCallback = null;
        }

        return false;
    }

    private List<GameEvent> QueryEnabledEventsForDay(int currentDay)
    {
        var list = new List<GameEvent>();
        string query = $"SELECT * FROM tbl_events " +
                       $"WHERE is_enabled = 1 " +
                       $"  AND min_day <= {currentDay} AND max_day >= {currentDay} " +
                       $"ORDER BY priority DESC, event_id ASC;";
        DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);
        if (dt == null || dt.Rows.Count == 0) return list;

        foreach (DataRow row in dt.Rows)
        {
            GameEvent evt = GameEvent.FromDataRow(row);
            if (evt != null) list.Add(evt);
        }
        return list;
    }

    /// <summary>
    /// Memuat riwayat pemicu event persisten dari tbl_event_log ke EventHistorySnapshot.
    /// </summary>
    public EventHistorySnapshot LoadEventHistory()
    {
        var snap = new EventHistorySnapshot();
        foreach (int activeOnsetId in _onsetConditionWasTrue)
        {
            snap.SetOnsetActive(activeOnsetId, true);
        }

        if (DatabaseManager.Instance == null) return snap;

        try
        {
            DataTable dt = DatabaseManager.Instance.ExecuteQuery(
                "SELECT event_id, day, mode_played FROM tbl_event_log ORDER BY log_id ASC;");
            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    int eid = Convert.ToInt32(row["event_id"]);
                    int day = Convert.ToInt32(row["day"]);
                    string mode = row["mode_played"]?.ToString() ?? "FULL";
                    snap.Record(eid, day, mode);
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"<color=orange>[EventManager]</color> Gagal membaca tbl_event_log: {ex.Message}");
        }

        return snap;
    }

    private void RecordEventLog(GameEvent e, EventTriggerPoint tp, EventLogMode mode, int startNodeId)
    {
        if (DatabaseManager.Instance == null || e == null) return;

        int day = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
        string block = GameManager.Instance != null ? GameManager.Instance.currentTimeBlock.ToString() : "Pagi";
        string tpStr = tp.ToString();
        string modeStr = mode.ToString();

        try
        {
            string q = $"INSERT INTO tbl_event_log (event_id, day, time_block, trigger_point, mode_played, start_node_id) " +
                       $"VALUES ({e.eventId}, {day}, '{block}', '{tpStr}', '{modeStr}', {startNodeId});";
            DatabaseManager.Instance.ExecuteNonQuery(q);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"<color=orange>[EventManager]</color> Gagal menulis tbl_event_log: {ex.Message}");
        }
    }

    // Mock context untuk automated testing & BVA Test Suite
    public static EventEvaluationContext MockContext = null;

    /// <summary>
    /// Mengevaluasi seluruh parameter kondisi satu GameEvent secara deklaratif dan modular.
    /// Menggunakan MockContext jika aktif (Black-box testing) atau snapshot runtime.
    /// </summary>
    public bool EvaluateConditions(GameEvent e)
    {
        if (MockContext != null)
        {
            return EvaluateConditions(e, MockContext);
        }
        return EvaluateConditions(e, EventEvaluationContext.CreateFromRuntime());
    }

    /// <summary>
    /// Evaluasi kondisi berbasis Context terisolasi (mencegah NullReferenceException di Editor Window).
    /// </summary>
    public bool EvaluateConditions(GameEvent e, EventEvaluationContext ctx)
    {
        if (e == null || ctx == null) return false;
        if (!e.isEnabled) return false;

        // 1. Kondisi Rentang Hari
        if (ctx.currentDay < e.minDay || ctx.currentDay > e.maxDay) return false;

        // 2. Kondisi Time Block ('Pagi', 'Siang', 'Malam', 'Any')
        if (!string.IsNullOrEmpty(e.timeBlock) && !e.timeBlock.Equals("Any", StringComparison.OrdinalIgnoreCase))
        {
            if (!e.timeBlock.Equals(ctx.currentTimeBlock.ToString(), StringComparison.OrdinalIgnoreCase))
                return false;
        }

        // 3. Kondisi Day Type ('Workday', 'Weekend', 'Any')
        if (!string.IsNullOrEmpty(e.dayType) && !e.dayType.Equals("Any", StringComparison.OrdinalIgnoreCase))
        {
            if (e.dayType.Equals("Workday", StringComparison.OrdinalIgnoreCase) && !ctx.isWorkday) return false;
            if (e.dayType.Equals("Weekend", StringComparison.OrdinalIgnoreCase) && ctx.isWorkday) return false;
        }

        // 4. Kondisi Player Stats (Language, Etiquette, MH [min,max], PH [min,max], Theory, Practice)
        if (ctx.languageProficiency < e.minLang) return false;
        if (ctx.culturalEtiquette < e.minEtiq) return false;
        if (ctx.mentalHealth < e.minMh || ctx.mentalHealth > e.maxMh) return false;
        if (ctx.physicalHealth < e.minPh || ctx.physicalHealth > e.maxPh) return false;
        if (ctx.academicTheoretical < e.minTheory) return false;
        if (ctx.academicPractical < e.minPractice) return false;

        // 5. Kondisi Relasi Sosial & Afeksi NPC (Guanxi & Affection State)
        if (e.npcId.HasValue && e.npcId.Value > 0)
        {
            if (!ctx.npcRelations.TryGetValue(e.npcId.Value, out var rel))
            {
                if (SocialManager.Instance != null && SocialManager.Instance.relations != null)
                {
                    var liveRel = SocialManager.Instance.relations.Find(x => x.npcId == e.npcId.Value);
                    if (liveRel == null || liveRel.affectionState < 0 || liveRel.guanxiScore < e.minGuanxi || liveRel.affectionState < e.minAffectionState)
                        return false;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (rel.affection < 0) return false;
                if (rel.guanxi < e.minGuanxi) return false;
                if (rel.affection < e.minAffectionState) return false;
            }

            // Q13 (07_EVENT.md 3.4 / perbaikan M7): Rekan berhenti mengajak saat loneliness >= ln_stop_invite
            // Hanya berlaku pada event bertanda is_npc_initiative = 1 (tidak lagi menebak dari priority < 70)
            if (e.isNpcInitiative && ctx.npcLoneliness.TryGetValue(e.npcId.Value, out int ln))
            {
                int stopInviteThreshold = ctx.config != null
                    ? ctx.config.LnStopInvite
                    : BalanceConfig.CreateDefaults(suppressWarnings: true).LnStopInvite;
                if (ln >= stopInviteThreshold) return false;
            }
        }

        // 6. Kondisi Level Rumor Kampus
        if (ctx.globalRumorLevel < e.minRumorLevel) return false;
        if (SocialRules.IsEventLockedByRumor(e.eventId, e.eventTitle, e.minGuanxi, ctx.globalRumorLevel, ctx.config)) return false;

        // 7. Kondisi Prerequisite Event (Event Chaining) — ctx.completedEvents sebagai sumber tunggal
        if (e.prereqEventId.HasValue && e.prereqEventId.Value > 0)
        {
            if (!ctx.completedEvents.Contains(e.prereqEventId.Value))
                return false;
        }

        // 8. Kondisi Story Flag Naratif (kolom lama req_flag_name)
        if (!string.IsNullOrEmpty(e.reqFlagName))
        {
            if (ctx.flags.TryGetValue(e.reqFlagName, out int fVal))
            {
                if (fVal < e.reqFlagVal) return false;
            }
            else if (FlagManager.Instance != null)
            {
                if (!FlagManager.Instance.HasFlag(e.reqFlagName, e.reqFlagVal)) return false;
            }
            else
            {
                return false;
            }
        }

        // 9. Pemblokiran berbasis status (kolom blocked_by_status, menggantikan if eventId == 104)
        if (!string.IsNullOrEmpty(e.blockedByStatus))
        {
            StatusFlag effectiveStatuses = ctx.GetEffectiveStatuses();
            if (EventTriggerMatcher.IsBlockedByStatus(e.blockedByStatus, effectiveStatuses))
            {
                return false;
            }
        }

        // 10. Ekspresi kondisi deklaratif lanjutan (kolom condition_expr, dievaluasi setelah 14 kondisi lama)
        if (!string.IsNullOrWhiteSpace(e.conditionExpr))
        {
            var dlgCtx = ctx.ToDialogueConditionContext();
            if (!DialogueConditionEvaluator.Evaluate(e.conditionExpr, dlgCtx))
            {
                return false;
            }
        }

        return true;
    }

    // =========================================================================
    // 2. EKSEKUSI DAN PENYELESAIAN EVENT
    // =========================================================================

    /// <summary>
    /// Mengeksekusi event mode TOAST (kejadian ke-2+ pada repeat_mode FIRST_FULL_THEN_TOAST):
    /// tidak membuka VN, hanya menampilkan toast + menjalankan aksi stat + mencatat log persisten.
    /// </summary>
    private void ExecuteToastEvent(GameEvent e, EventTriggerPoint tp)
    {
        string toastMsg = !string.IsNullOrEmpty(e.toastText) ? e.toastText : e.displayTitle;
        Debug.Log($"<color=yellow>[EVENT TOAST]</color> Event '{e.eventTitle}' (ID: {e.eventId}) dijalankan dalam mode TOAST.");

        RecordEventLog(e, tp, EventLogMode.TOAST, 0);

        if (!string.IsNullOrWhiteSpace(e.onStartAction))
        {
            EventActionRunner.Run(e.onStartAction, e);
        }
        if (!string.IsNullOrWhiteSpace(e.onCompleteAction))
        {
            EventActionRunner.Run(e.onCompleteAction, e);
        }

        if (HUDController.Instance != null)
        {
            HUDController.Instance.ShowToastNotification(toastMsg);
            HUDController.Instance.UpdateHUD();
        }

        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.RecordCriticalEvent("TRIGGER_EVENT", $"Event {e.eventTitle} (ID: {e.eventId}) triggered [mode_played=TOAST].");
            TelemetryLogger.Instance.LogActionSnapshot($"Event: {e.eventTitle}", e.eventId, "TOAST");
        }

        OnEventTriggered?.Invoke(e);
        OnEventCompleted?.Invoke(e);
    }

    /// <summary>
    /// Mengeksekusi event terpilih dalam mode FULL, menjalankan on_start_action,
    /// memicu dialog, dan mencatat status di tbl_event_log.
    /// </summary>
    public void ExecuteEvent(GameEvent e)
    {
        ExecuteEvent(e, e != null ? e.GetTriggerPoint() : EventTriggerPoint.BLOCK_START);
    }

    private void ExecuteEvent(GameEvent e, EventTriggerPoint matchedTp)
    {
        Debug.Log($"<color=yellow>[EVENT ENGINE]</color> <b>Event Dipicu:</b> '{e.eventTitle}' " +
                  $"(ID: {e.eventId}, Priority: {e.priority}, TP: {matchedTp}, Node: {e.startNodeId})");

        _activeEvent = e;

        int startingNode = e.startNodeId;

        // Evaluasi kondisi kegagalan langsung dari event jika didefinisikan
        if (PlayerStats.Instance != null)
        {
            if (e.minLang > 0 && PlayerStats.Instance.languageProficiency < e.minLang && e.failLanguageNodeId > 0)
            {
                startingNode = e.failLanguageNodeId;
            }
            else if (e.minEtiq > 0 && PlayerStats.Instance.culturalEtiquette < e.minEtiq && e.failMianziNodeId > 0)
            {
                startingNode = e.failMianziNodeId;
            }
        }

        // 1. Catat ke tbl_event_log persisten (mode FULL)
        RecordEventLog(e, matchedTp, EventLogMode.FULL, startingNode);

        // 2. Tampilkan notifikasi HUD
        if (HUDController.Instance != null)
        {
            HUDController.Instance.ShowToastNotification(e.displayTitle);
        }

        // 3. Catat log telemetri beserta mode_played
        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.RecordCriticalEvent("TRIGGER_EVENT", $"Event {e.eventTitle} (ID: {e.eventId}) triggered [mode_played=FULL].");
            TelemetryLogger.Instance.LogActionSnapshot($"Event: {e.eventTitle}", e.eventId, "FULL");
        }

        OnEventTriggered?.Invoke(e);

        // 4. Jalankan hook on_start_action deklaratif (menggantikan seluruh if eventId lama)
        if (!string.IsNullOrWhiteSpace(e.onStartAction))
        {
            EventActionRunner.Run(e.onStartAction, e);
        }

        // 5. Buka dialog melalui DialogueManager
        if (DialogueManager.Instance != null && startingNode > 0)
        {
            DialogueManager.Instance.StartDialogue(startingNode, () =>
            {
                CompleteEvent(e);
            });
        }
        else
        {
            CompleteEvent(e);
        }
    }

    /// <summary>
    /// Dipanggil otomatis ketika percakapan dialog event selesai.
    /// Menandai selesai (untuk ONCE), menjalankan on_complete_action, mengecek rantai chain_after
    /// hingga batas event_max_per_trigger, lalu melanjutkan alur titik cek.
    /// </summary>
    public void CompleteEvent(GameEvent e)
    {
        Debug.Log($"<color=green>[EVENT COMPLETED]</color> Event '{e.eventTitle}' selesai dijalankan.");

        EventRepeatMode repMode = e.GetEffectiveRepeatMode();
        if (repMode == EventRepeatMode.ONCE && !e.isRepeatable && DatabaseManager.Instance != null)
        {
            e.isCompleted = true;
            DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_events SET is_completed = 1 WHERE event_id = {e.eventId};");
        }

        if (_activeEvent == e)
        {
            _activeEvent = null;
        }

        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.RecordCriticalEvent("EVENT_COMPLETED", $"Event '{e.eventTitle}' (ID: {e.eventId}) selesai.");
        }

        OnEventCompleted?.Invoke(e);

        // Jalankan hook on_complete_action deklaratif (menggantikan seluruh if eventId lama)
        EventActionExecutionResult completeActions = new EventActionExecutionResult();
        if (!string.IsNullOrWhiteSpace(e.onCompleteAction))
        {
            completeActions = EventActionRunner.Run(e.onCompleteAction, e);
        }

        // Cek apakah ada event berantai (chain_after = e.eventId) pada titik cek yang sama
        if (TryTriggerChainedEvent(e.eventId))
        {
            return;
        }

        // Minor event tidak memakan jatah (07_EVENT.md 3.2, sama dengan SimEventRunner): titik cek yang sama dievaluasi ulang.
        // Bila jatah event cerita sudah terpakai, hanya minor yang boleh menyusul, dan hanya selama bloknya tidak dimakan event cerita itu.
        // Bab cerita utama selalu berdiri sendiri (keputusan S2 ST-MS4: 1503 mengalahkan 1476 di H46).
        bool slotUsed = _pendingConsumeSlotOnComplete || completeActions.handledTimeTransition || EventHistorySnapshot.IsMainStoryEvent(e.eventId);
        if (!slotUsed && _currentTriggerChecks != null &&
            TryTriggerInternal(_currentTriggerChecks, _currentTriggerPoint, _currentTriggerParam, _pendingSequenceCallback, _currentMainStoryOnly,
                minorOnly: _eventsPlayedInCurrentTrigger > 0))
        {
            return;
        }

        // Rangkaian pada titik cek ini selesai
        EventTriggerPoint finishedTp = _currentTriggerPoint;
        Action callback = _pendingSequenceCallback;
        bool consumeSlot = _pendingConsumeSlotOnComplete;
        _pendingSequenceCallback = null;
        _pendingConsumeSlotOnComplete = false;
        _eventsPlayedInCurrentTrigger = 0;

        if (callback != null)
        {
            callback.Invoke();
            return;
        }

        if (consumeSlot && !completeActions.handledTimeTransition && GameManager.Instance != null)
        {
            GameManager.Instance.GeserWaktu();
            return;
        }

        if (completeActions.handledTimeTransition)
        {
            return;
        }

        // Perilaku standar BLOCK_START di Pagi: lanjutkan rutinitas pagi (kelas wajib / otonomi)
        if (finishedTp == EventTriggerPoint.BLOCK_START &&
            GameManager.Instance != null &&
            GameManager.Instance.currentTimeBlock == TimeBlock.Pagi)
        {
            GameManager.Instance.LanjutRutinitasPagi();
        }
        else
        {
            if (HUDController.Instance != null) HUDController.Instance.UpdateHUD();
            // GameManager berhenti begitu ada event di awal blok. Ajakan yang sudah diterima dan pesan tertunda
            // untuk blok ini dilanjutkan di sini, supaya tidak mundur ke hari berikutnya (sama dengan simulator).
            // Dialog tertunda dibuat ajakan Siang untuk Malam, jadi di Siang ia baru saja dibuat dan belum gilirannya.
            if (finishedTp == EventTriggerPoint.BLOCK_START && !EventActionRunner.TryExecutePendingForcedActivity() &&
                GameManager.Instance != null && GameManager.Instance.currentTimeBlock == TimeBlock.Malam)
                EventActionRunner.TryExecutePendingDeferredDialogue();
        }
    }

    private bool TryTriggerChainedEvent(int completedEventId)
    {
        if (DatabaseManager.Instance == null) return false;

        int currentDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
        BalanceConfig cfg = ActivityCatalog.Instance != null
            ? ActivityCatalog.Instance.Config
            : BalanceConfig.CreateDefaults();
        int maxPerTrigger = cfg.EventMaxPerTrigger;

        EventEvaluationContext ctx = MockContext ?? EventEvaluationContext.CreateFromRuntime();
        EventHistorySnapshot history = LoadEventHistory();

        List<GameEvent> candidates = QueryEnabledEventsForDay(currentDay);
        var chained = new List<(GameEvent evt, EventLogMode mode, EventTriggerPoint tp)>();

        for (int i = 0; i < candidates.Count; i++)
        {
            GameEvent cand = candidates[i];
            if (cand == null || !cand.isEnabled) continue;
            if (!cand.chainAfter.HasValue || cand.chainAfter.Value != completedEventId) continue;

            EventTriggerPoint candTp = cand.GetTriggerPoint();
            if (!EventTriggerMatcher.Matches(candTp, cand.triggerParam, _currentTriggerPoint, _currentTriggerParam))
                continue;

            if (!EvaluateConditions(cand, ctx)) continue;

            if (!EventRepeatRules.CanTrigger(
                cand.eventId,
                cand.GetEffectiveRepeatMode(),
                cand.isCompleted,
                candTp,
                cand.cooldownDays,
                currentDay,
                history,
                cfg,
                out EventLogMode modeToPlay))
            {
                continue;
            }

            chained.Add((cand, modeToPlay, candTp));
        }

        if (chained.Count == 0) return false;

        chained.Sort((a, b) =>
        {
            int cmp = b.evt.priority.CompareTo(a.evt.priority);
            return cmp != 0 ? cmp : a.evt.eventId.CompareTo(b.evt.eventId);
        });

        var next = chained[0];
        if (next.mode == EventLogMode.TOAST)
        {
            ExecuteToastEvent(next.evt, next.tp);
            return false;
        }

        if (_eventsPlayedInCurrentTrigger >= maxPerTrigger)
        {
            Debug.Log($"<color=orange>[EVENT CAP]</color> Event berantai '{next.evt.eventTitle}' (ID: {next.evt.eventId}) dilewati karena batas event_max_per_trigger ({maxPerTrigger}).");
            RecordEventLog(next.evt, next.tp, EventLogMode.SKIPPED_CAP, next.evt.startNodeId);
            if (TelemetryLogger.Instance != null)
            {
                TelemetryLogger.Instance.LogActionSnapshot($"Event Skipped Cap: {next.evt.eventTitle}", next.evt.eventId, "SKIPPED_CAP");
            }
            return false;
        }

        if (next.evt.countsTowardCap) _eventsPlayedInCurrentTrigger++;
        ExecuteEvent(next.evt, next.tp);
        return true;
    }

    // =========================================================================
    // 3. HELPER METHOD & DUKUNGAN KOMPATIBILITAS
    // =========================================================================

    public bool TryEvaluateAndTriggerEvent(TimeBlock currentTimeBlock, int currentDay)
    {
        return TryTriggerEligibleEvent();
    }

    public bool IsEventEligible(GameEvent evt, TimeBlock currentTimeBlock, int currentDay)
    {
        return EvaluateConditions(evt);
    }

    public void TriggerEvent(GameEvent evt)
    {
        ExecuteEvent(evt);
    }

    public bool IsEventCompleted(int eventId)
    {
        if (DatabaseManager.Instance == null) return false;

        try
        {
            string query = $"SELECT is_completed FROM tbl_events WHERE event_id = {eventId};";
            DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);
            if (dt != null && dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["is_completed"]) == 1;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[EventManager] Gagal cek is_completed event {eventId}: {ex.Message}");
        }

        return false;
    }

    public void ResetEvent(int eventId)
    {
        if (DatabaseManager.Instance == null) return;
        DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_events SET is_completed = 0 WHERE event_id = {eventId};");
        DatabaseManager.Instance.ExecuteNonQuery($"DELETE FROM tbl_event_log WHERE event_id = {eventId};");
    }

    public void SetFlag(string flagName, int value = 1, string description = "")
    {
        if (string.IsNullOrEmpty(flagName)) return;

        if (FlagManager.Instance != null)
        {
            FlagManager.Instance.SetFlag(flagName, value, description);
        }
        OnFlagChanged?.Invoke(flagName, value);
    }

    public bool HasFlag(string flagName)
    {
        if (string.IsNullOrEmpty(flagName)) return false;

        if (FlagManager.Instance != null)
        {
            return FlagManager.Instance.HasFlag(flagName, 1);
        }
        return false;
    }

    public int GetFlag(string flagName, int defaultValue = 0)
    {
        if (string.IsNullOrEmpty(flagName)) return defaultValue;

        if (FlagManager.Instance != null)
        {
            return FlagManager.Instance.GetFlag(flagName, defaultValue);
        }
        return defaultValue;
    }

    [ContextMenu("Debug: Evaluasi & Picu Event Sekarang")]
    public void DebugTriggerEventNow()
    {
        TryTriggerEligibleEvent();
    }
}

/// <summary>
/// Wadah konteks evaluasi kondisi event terisolasi (untuk runtime snapshot dan unit testing BVA).
/// </summary>
public class EventEvaluationContext
{
    public int currentDay = 10;
    public TimeBlock currentTimeBlock = TimeBlock.Siang;
    public bool isWorkday = true;

    public int languageProficiency = 50;
    public int culturalEtiquette = 50;
    public int mentalHealth = 50;
    public int physicalHealth = 50;
    public int academicTheoretical = 50;
    public int academicPractical = 50;
    public int appLiteracy = 0;
    public int snackStock = 0;
    public bool isBurnedOut = false;

    public StatusFlag activeStatuses = StatusFlag.None;
    public BalanceConfig config = null;

    public int globalRumorLevel = 1;
    public Dictionary<int, (int guanxi, int affection)> npcRelations = new Dictionary<int, (int, int)>();
    public Dictionary<int, int> npcLoneliness = new Dictionary<int, int>();
    public Dictionary<int, int> npcDaysSinceInteract = new Dictionary<int, int>();
    public HashSet<int> activePromiseNpcIds = new HashSet<int>();
    public HashSet<int> completedEvents = new HashSet<int>();
    public Dictionary<int, int> eventTriggerCounts = new Dictionary<int, int>();
    public Dictionary<string, int> flags = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    public HashSet<string> appsLearned = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public StatusFlag GetEffectiveStatuses()
    {
        StatusFlag st = activeStatuses;
        if (isBurnedOut) st |= StatusFlag.Burnout;
        return st;
    }

    public DialogueConditionContext ToDialogueConditionContext()
    {
        var dCtx = new DialogueConditionContext
        {
            lp = languageProficiency,
            ce = culturalEtiquette,
            mh = mentalHealth,
            ph = physicalHealth,
            at = academicTheoretical,
            ap = academicPractical,
            al = appLiteracy,
            snackStock = snackStock,
            day = currentDay,
            timeBlock = currentTimeBlock.ToString(),
            globalRumorLevel = globalRumorLevel,
            isBurnedOut = isBurnedOut,
            activeStatuses = GetEffectiveStatuses(),
            config = config ?? BalanceConfig.CreateDefaults(suppressWarnings: true)
        };

        foreach (var kv in flags) dCtx.flags[kv.Key] = kv.Value;
        foreach (var kv in npcRelations)
        {
            dCtx.npcGuanxi[kv.Key] = kv.Value.guanxi;
            dCtx.npcAffection[kv.Key] = kv.Value.affection;
        }
        foreach (var kv in npcLoneliness) dCtx.npcLoneliness[kv.Key] = kv.Value;
        foreach (var kv in npcDaysSinceInteract) dCtx.npcDaysSinceInteract[kv.Key] = kv.Value;
        foreach (int id in activePromiseNpcIds) dCtx.activePromiseNpcIds.Add(id);
        foreach (int eid in completedEvents) dCtx.completedEvents.Add(eid);
        foreach (var kv in eventTriggerCounts) dCtx.eventTriggerCounts[kv.Key] = kv.Value;
        foreach (string app in appsLearned) dCtx.appsLearned.Add(app);

        return dCtx;
    }

    public static EventEvaluationContext CreateFromRuntime()
    {
        var ctx = new EventEvaluationContext();
        ctx.config = ActivityCatalog.Instance != null
            ? ActivityCatalog.Instance.Config
            : BalanceConfig.CreateDefaults();

        if (GameManager.Instance != null)
        {
            ctx.currentDay = GameManager.Instance.currentDay;
            ctx.currentTimeBlock = GameManager.Instance.currentTimeBlock;
            ctx.isWorkday = GameManager.Instance.IsWorkday();
            ctx.globalRumorLevel = GameManager.Instance.globalRumorLevel;
        }

        if (PlayerStats.Instance != null)
        {
            ctx.languageProficiency = PlayerStats.Instance.languageProficiency;
            ctx.culturalEtiquette = PlayerStats.Instance.culturalEtiquette;
            ctx.mentalHealth = PlayerStats.Instance.mentalHealth;
            ctx.physicalHealth = PlayerStats.Instance.physicalHealth;
            ctx.academicTheoretical = PlayerStats.Instance.academicTheoretical;
            ctx.academicPractical = PlayerStats.Instance.academicPractical;
            ctx.appLiteracy = PlayerStats.Instance.appLiteracy;
            ctx.snackStock = PlayerStats.Instance.snackStock;
            ctx.isBurnedOut = PlayerStats.Instance.isBurnedOut;
            ctx.activeStatuses = PlayerStats.Instance.GetActiveStatuses();
            if (PlayerStats.Instance.appsLearned != null)
            {
                foreach (string app in PlayerStats.Instance.appsLearned)
                {
                    if (!string.IsNullOrWhiteSpace(app)) ctx.appsLearned.Add(app);
                }
            }
        }

        if (SocialManager.Instance != null && SocialManager.Instance.relations != null)
        {
            foreach (var r in SocialManager.Instance.relations)
            {
                ctx.npcRelations[r.npcId] = (r.guanxiScore, r.affectionState);
                ctx.npcLoneliness[r.npcId] = r.lonelinessMeter;
                ctx.npcDaysSinceInteract[r.npcId] = r.daysSinceLastInteract;
            }
        }

        if (PromiseManager.Instance != null && PromiseManager.Instance.promises != null)
        {
            foreach (var p in PromiseManager.Instance.promises)
            {
                if (p.status == 0) ctx.activePromiseNpcIds.Add(p.npcId);
            }
        }

        if (FlagManager.Instance != null)
        {
            foreach (var kvp in FlagManager.Instance.GetAllFlags())
            {
                ctx.flags[kvp.Key] = kvp.Value;
            }
        }

        if (DatabaseManager.Instance != null)
        {
            DataTable dtCompleted = DatabaseManager.Instance.ExecuteQuery("SELECT event_id FROM tbl_events WHERE is_completed = 1;");
            if (dtCompleted != null)
            {
                foreach (DataRow row in dtCompleted.Rows)
                {
                    ctx.completedEvents.Add(Convert.ToInt32(row["event_id"]));
                }
            }
            try
            {
                DataTable dtLog = DatabaseManager.Instance.ExecuteQuery("SELECT event_id, COUNT(*) AS cnt FROM tbl_event_log WHERE mode_played != 'SKIPPED_CAP' GROUP BY event_id;");
                if (dtLog != null)
                {
                    foreach (DataRow row in dtLog.Rows)
                    {
                        ctx.eventTriggerCounts[Convert.ToInt32(row["event_id"])] = Convert.ToInt32(row["cnt"]);
                    }
                }
            }
            catch { }
        }

        return ctx;
    }

    public EventEvaluationContext Clone()
    {
        var copy = (EventEvaluationContext)this.MemberwiseClone();
        copy.npcRelations = new Dictionary<int, (int, int)>(this.npcRelations);
        copy.npcLoneliness = new Dictionary<int, int>(this.npcLoneliness);
        copy.npcDaysSinceInteract = new Dictionary<int, int>(this.npcDaysSinceInteract);
        copy.activePromiseNpcIds = new HashSet<int>(this.activePromiseNpcIds);
        copy.completedEvents = new HashSet<int>(this.completedEvents);
        copy.eventTriggerCounts = new Dictionary<int, int>(this.eventTriggerCounts);
        copy.flags = new Dictionary<string, int>(this.flags, StringComparer.OrdinalIgnoreCase);
        return copy;
    }
}
