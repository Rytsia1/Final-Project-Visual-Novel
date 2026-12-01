using System;
using System.Data;
using System.Collections.Generic;
using UnityEngine;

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

    // ponytail: hanya di memori (event_id -> hari terakhir terpicu); hilang saat scene dimuat ulang,
    // jadi bisa terpicu sekali lagi di hari yang sama setelah load. Simpan ke SQLite bila itu mengganggu.
    private readonly Dictionary<int, int> _repeatableLastDay = new Dictionary<int, int>();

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

    // =========================================================================
    // 1. DATA-DRIVEN EVENT CONDITION ENGINE (EVALUASI & PEMILIHAN)
    // =========================================================================

    /// <summary>
    /// Mengambil kandidat event dari SQLite (tbl_events), mengevaluasi 14 parameter kondisi,
    /// memilih event dengan prioritas tertinggi, dan mengeksekusinya via DialogueManager.
    /// </summary>
    public bool TryTriggerEligibleEvent()
    {
        if (DatabaseManager.Instance == null) return false;

        // Jangan mengevaluasi/memicu event baru selagi satu event masih berjalan
        // (dialog/gameplay-nya belum mencapai CompleteEvent).
        if (_activeEvent != null) return false;

        try
        {
            int currentDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;

            // 1. Ambil seluruh kandidat event dari SQLite yang belum selesai (atau repeatable) dan berada di rentang hari ini
            string query = $"SELECT * FROM tbl_events " +
                           $"WHERE (is_completed = 0 OR is_repeatable = 1) " +
                           $"  AND min_day <= {currentDay} AND max_day >= {currentDay} " +
                           $"ORDER BY priority DESC, event_id ASC;";
            DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);

            if (dt == null || dt.Rows.Count == 0) return false;

            List<GameEvent> eligibleEvents = new List<GameEvent>();

            // 2. Evaluasi 14 kondisi untuk setiap kandidat
            foreach (DataRow row in dt.Rows)
            {
                GameEvent candidate = GameEvent.FromDataRow(row);
                if (candidate == null) continue;

                // Event repeatable maksimal sekali per hari; tanpa ini ia menang di setiap
                // evaluasi blok waktu selama kondisinya bertahan dan menutup event lain.
                if (candidate.isRepeatable && _repeatableLastDay.TryGetValue(candidate.eventId, out int lastDay) && lastDay == currentDay) continue;

                if (EvaluateConditions(candidate))
                {
                    eligibleEvents.Add(candidate);
                }
            }

            if (eligibleEvents.Count == 0) return false;

            // 3. Urutkan berdasarkan priority DESC (tertinggi dieksekusi pertama)
            eligibleEvents.Sort((a, b) => b.priority.CompareTo(a.priority));

            // 4. Ambil dan eksekusi event prioritas teratas
            GameEvent topEvent = eligibleEvents[0];
            ExecuteEvent(topEvent);
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"[EventManager] Terjadi kesalahan saat evaluasi event: {ex.Message}");
            // ExecuteEvent() bisa gagal setelah menandai event aktif. Tanpa ini _activeEvent
            // tertinggal terisi dan tidak ada event lain yang bisa terpicu sampai game ditutup.
            _activeEvent = null;
        }

        return false;
    }

    // Mock context untuk automated testing & BVA Test Suite
    public static EventEvaluationContext MockContext = null;

    /// <summary>
    /// Mengevaluasi 14 parameter kondisi satu GameEvent secara deklaratif dan modular.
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

        // 4. Kondisi Player Stats (Language, Etiquette, MH [min,max], PH, Theory, Practice)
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
                    if (liveRel == null || liveRel.guanxiScore < e.minGuanxi || liveRel.affectionState < e.minAffectionState)
                        return false;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                if (rel.guanxi < e.minGuanxi) return false;
                if (rel.affection < e.minAffectionState) return false;
            }

            // Q13 (03 bagian C): Rekan berhenti mengajak saat loneliness >= ln_stop_invite (40)
            // Hanya berlaku pada event inisiatif NPC (priority < 70, bukan pengingat sistem/wajib)
            if (e.priority < 70 && e.eventId != 1101 && ctx.npcLoneliness.TryGetValue(e.npcId.Value, out int ln))
            {
                int stopInviteThreshold = ActivityCatalog.Instance != null
                    ? ActivityCatalog.Instance.Config.LnStopInvite
                    : 40;
                if (ln >= stopInviteThreshold) return false;
            }
        }

        // 6. Kondisi Level Rumor Kampus
        if (ctx.globalRumorLevel < e.minRumorLevel) return false;

        // 7. Kondisi Prerequisite Event (Event Chaining).
        // ctx.completedEvents adalah satu-satunya sumber kebenaran di sini (diisi penuh oleh
        // EventEvaluationContext.CreateFromRuntime() untuk evaluasi runtime). Sebelumnya method
        // ini juga memanggil IsEventCompleted() (query SQLite langsung) setiap kali
        // ctx.completedEvents TIDAK berisi id prasyarat — artinya path evaluasi "murni" via
        // MockContext/ctx eksplisit tetap diam-diam menyentuh database asli setiap kali sebuah
        // prasyarat diuji sebagai "belum selesai", sehingga tidak bisa diuji secara deterministik
        // tanpa database nyata. Dihapus agar ctx yang di-mock benar-benar terisolasi.
        if (e.prereqEventId.HasValue && e.prereqEventId.Value > 0)
        {
            if (!ctx.completedEvents.Contains(e.prereqEventId.Value))
                return false;
        }

        // 8. Kondisi Story Flag Naratif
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

        // 9. Aturan khusus Event Cerita Hari 4 (104: Dua Wajah) & Hari 6 (106: Kota Lama)
        // Hari 4 ditunda jika status Burnout sedang aktif (d4_ditunda)
        if (e.eventId == 104 && ctx.isBurnedOut)
        {
            return false;
        }

        // Hari 6 Kota Lama hanya terpicu jika pemain menerima ajakan EV-02g (d6_outing_accepted)
        // atau fallback flag event Hari 5 (weekend_outing_accepted)
        if (e.eventId == 106)
        {
            bool accepted =
                (ctx.flags.TryGetValue("d6_outing_accepted", out int v1) && v1 >= 1) ||
                (ctx.flags.TryGetValue("weekend_outing_accepted", out int v2) && v2 >= 1);

            if (!accepted && FlagManager.Instance != null && ctx.flags.Count == 0)
            {
                accepted = FlagManager.Instance.HasFlag("d6_outing_accepted", 1) ||
                           FlagManager.Instance.HasFlag("weekend_outing_accepted", 1);
            }

            if (!accepted) return false;
        }

        return true;
    }

    // =========================================================================
    // 2. EKSEKUSI DAN PENYELESAIAN EVENT
    // =========================================================================

    /// <summary>
    /// Mengeksekusi event terpilih, memicu dialog, dan menandai status di database.
    /// </summary>
    public void ExecuteEvent(GameEvent e)
    {
        Debug.Log($"<color=yellow>[EVENT ENGINE]</color> <b>Event Dipicu:</b> '{e.eventTitle}' " +
                  $"(ID: {e.eventId}, Priority: {e.priority}, Node: {e.startNodeId})");

        // Tandai event sedang berjalan. Penyelesaian (dan penulisan is_completed ke
        // SQLite) baru terjadi di CompleteEvent(), setelah dialog/gameplay-nya benar-benar
        // selesai — bukan di sini, saat event baru dipicu.
        _activeEvent = e;
        if (e.isRepeatable && GameManager.Instance != null)
        {
            _repeatableLastDay[e.eventId] = GameManager.Instance.currentDay;
        }

        // 2. Tampilkan notifikasi HUD
        if (HUDController.Instance != null)
        {
            HUDController.Instance.ShowToastNotification($"[EVENT] {e.eventTitle}");
        }

        // 3. Catat log telemetri
        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.RecordCriticalEvent("TRIGGER_EVENT", $"Event {e.eventTitle} (ID: {e.eventId}) triggered.");
            TelemetryLogger.Instance.LogActionSnapshot($"Event: {e.eventTitle}", e.eventId);
        }

        OnEventTriggered?.Invoke(e);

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

        // Kasus khusus penanganan efek rumor krisis
        if (e.startNodeId == 3001 && SocialManager.Instance != null && SocialManager.Instance.globalRumorLevel >= 3)
        {
            SocialManager.Instance.globalRumorLevel = 2;
        }

        // Kasus khusus Hari 4 (Dua Wajah): inisialisasi Yang Mei GX=10, capture DS Edelweiss, reset decay Edelweiss
        if (e.eventId == 104)
        {
            PrepareDay4DuaWajahEvent();
        }

        // Kasus khusus Hari 6 (Kota Lama): set latar luar ruangan sebelum masuk Adegan 1
        if (e.eventId == 106 && GameManager.Instance != null)
        {
            GameManager.Instance.SetPrologueBackground();
        }

        // Kasus khusus Hari 7: Evaluasi Kuis/Ujian Mingguan AcademicEvaluationSystem
        if (e.eventId == 107)
        {
            bool lulus = AcademicEvaluationSystem.EvaluateWeeklyExam();
            int targetNode = lulus ? 10702 : 10703;
            if (DatabaseManager.Instance != null)
            {
                DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_dialogue_options SET next_node_id = {targetNode} WHERE option_id = 1071;");
                DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_dialogue_nodes SET next_dialogue_id = {targetNode} WHERE node_id = 10701;");
            }
        }

        // Kasus khusus Hari 30: Evaluasi Tengah Semester. Tanpa ini opsi 5011 selalu menuju node
        // "lulus" bawaan seed dan reward/penalti UTS tidak pernah diterapkan di alur normal.
        if (e.eventId == 1001 && GameManager.Instance != null)
        {
            GameManager.Instance.SiapkanEvaluasiTengahSemester();
        }

        // 4. Buka dialog melalui DialogueManager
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
    /// </summary>
    public void CompleteEvent(GameEvent e)
    {
        Debug.Log($"<color=green>[EVENT COMPLETED]</color> Event '{e.eventTitle}' selesai dijalankan.");

        // Tandai event selesai di SQLite jika !isRepeatable. Ini baru terjadi sekarang,
        // setelah dialog/gameplay event benar-benar selesai (bukan saat trigger), agar
        // crash/keluar sebelum selesai tidak meninggalkan event non-repeatable dalam
        // status "completed" padahal sequence-nya belum pernah tuntas.
        if (!e.isRepeatable && DatabaseManager.Instance != null)
        {
            e.isCompleted = true;
            // tbl_events is the source of truth for event completion (read by
            // TryTriggerEligibleEvent/IsEventCompleted above). tbl_game_events is a
            // legacy table kept only for save-file backward compatibility — it is never
            // read by gameplay code, so this write is a mirror, not a second authority.
            DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_events SET is_completed = 1 WHERE event_id = {e.eventId};");
            DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_game_events SET is_completed = 1 WHERE event_id = {e.eventId};");
        }

        // Event sudah selesai berjalan; event baru boleh dievaluasi/dipicu lagi.
        if (_activeEvent == e)
        {
            _activeEvent = null;
        }

        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.RecordCriticalEvent("EVENT_COMPLETED", $"Event '{e.eventTitle}' (ID: {e.eventId}) selesai.");
        }

        OnEventCompleted?.Invoke(e);

        // Penutupan khusus Hari 4 (Dua Wajah): kembalikan latar kamar, tetap di blok Malam
        if (e.eventId == 104 && GameManager.Instance != null)
        {
            GameManager.Instance.SetBedroomBackground();
            if (HUDController.Instance != null) HUDController.Instance.UpdateHUD();
            return;
        }

        // Penutupan khusus Hari 6 (Kota Lama): terapkan 2-slot SO-07 (Pagi+Siang) untuk party {103, 104}
        // lalu geser langsung ke awal Malam (Adegan 7 Galeri tidak memakai slot Malam).
        if (e.eventId == 106)
        {
            ApplyDay6OutingSlotEffects();
            if (GameManager.Instance != null)
            {
                GameManager.Instance.AdvanceDirectlyToEvening();
            }
            return;
        }

        // Jika event terjadi di blok Pagi, lanjutkan alur rutin pagi (kelas wajib / otonomi)
        if (GameManager.Instance != null && GameManager.Instance.currentTimeBlock == TimeBlock.Pagi)
        {
            GameManager.Instance.LanjutRutinitasPagi();
        }
        else if (HUDController.Instance != null)
        {
            HUDController.Instance.UpdateHUD();
        }
    }

    private void PrepareDay4DuaWajahEvent()
    {
        if (SocialManager.Instance != null)
        {
            var edel = SocialManager.Instance.relations.Find(x => x.npcId == 104);
            bool greetedBefore =
                (FlagManager.Instance != null && FlagManager.Instance.HasFlag("d1_3_greeted_edelweiss", 1)) ||
                (edel != null && edel.interactedToday);

            if (FlagManager.Instance != null)
            {
                FlagManager.Instance.SetFlag("d4_edelweiss_chat", greetedBefore ? 1 : 0,
                    "Snapshot apakah pemain sempat menyapa Edelweiss sebelum Hari 4");
            }

            // Reset decay Edelweiss (104) saat event mulai
            if (edel != null)
            {
                edel.daysSinceLastInteract = 0;
                edel.interactedToday = true;
                SocialManager.Instance.EvaluasiAffectionState(edel);
            }

            // Inisialisasi baris Yang Mei (103) dengan Guanxi awal 10 sesuai day4_dua_wajah_v2.md
            bool alreadyMet = FlagManager.Instance != null && FlagManager.Instance.HasFlag("d4_yangmei_met", 1);
            if (!alreadyMet)
            {
                SocialManager.Instance.EnsureOrInitNpcRelation(103, initialGuanxi: 10, initialLoneliness: 0, initialDs: 0, markInteractedToday: true);
                if (FlagManager.Instance != null)
                {
                    FlagManager.Instance.SetFlag("d4_yangmei_met", 1, "Perkenalan pertama Yang Mei pada Hari 4");
                }
            }
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetCustomBackground("Textures/Backgrounds/bg_minimarket_evening");
        }
    }

    private void ApplyDay6OutingSlotEffects()
    {
        if (ActivityCatalog.Instance == null || ActivityExecutor.Instance == null) return;

        var def = ActivityCatalog.Instance.Get("SO-07");
        if (def == null) return;

        var state = ActivityExecutor.Instance.BuildRuntimeState();
        var cfg = ActivityCatalog.Instance.Config;
        var choice = new Tokimemo.Simulation.ActivityChoice
        {
            partyNpcIds = new List<int> { 103, 104 }
        };

        var outcome = Tokimemo.Simulation.ActivityRules.Resolve(def, state, cfg, choice);
        int dPh, dMh, dLang, dEtiq, dTheory, dPractice;
        if (outcome.valid)
        {
            dPh = outcome.dPh;
            dMh = outcome.dMh;
            dLang = outcome.dLang;
            dEtiq = outcome.dEtiq;
            dTheory = outcome.dTheory;
            dPractice = outcome.dPractice;
        }
        else
        {
            // Fallback bila status sementara (mis. Withdrawn) memblokir Check(): outing sudah dijalankan,
            // tetap terapkan efek dasar SO-07 dari tbl_activities dengan modifier kalender aktif.
            var cal = Tokimemo.Simulation.CalendarModifiers.For(state.day, cfg);
            dPh = def.deltaPh < 0 ? Tokimemo.Simulation.BalanceConfig.CeilCost(def.deltaPh, cal.phAllMult) : def.deltaPh;
            dMh = def.deltaMh < 0 ? Tokimemo.Simulation.BalanceConfig.CeilCost(def.deltaMh, cal.GetEffectiveMhMult(def.category)) : def.deltaMh;
            dLang = def.deltaLang;
            dEtiq = def.deltaEtiq;
            dTheory = def.deltaTheory;
            dPractice = def.deltaPractice;
        }

        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.ModifyStats(
                dLanguage: dLang,
                dEtiquette: dEtiq,
                dMental: dMh,
                dPhysical: dPh,
                dTheoretical: dTheory,
                dPractical: dPractice
            );
        }

        // Terapkan Guanxi & reduksi kesepian SO-07 ke Yang Mei (103) & Edelweiss (104)
        // Catatan: pemenuhan janji traktir Edelweiss (EV-02d) dikelola eksplisit oleh Pilihan 4a/4b di Adegan 4.
        if (SocialManager.Instance != null)
        {
            if (outcome.valid && outcome.npcDeltas.Count > 0)
            {
                foreach (var nd in outcome.npcDeltas)
                {
                    SocialManager.Instance.TambahGuanxi(nd.npcId, nd.deltaGuanxi, nd.lonelinessReduction);
                }
            }
            else
            {
                SocialManager.Instance.TambahGuanxi(103, def.deltaGuanxi, def.lonelinessReduction);
                SocialManager.Instance.TambahGuanxi(104, def.deltaGuanxi, def.lonelinessReduction);
            }
        }

        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.LogActionSnapshot("SO-07 (Hari 6 Kota Lama)", 106);
        }

        Debug.Log($"<color=green>[Hari 6 Kota Lama]</color> Efek 2-slot SO-07 diterapkan: PH {dPh}, MH {dMh}, LP {dLang}, CE {dEtiq}.");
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
        // See CompleteEvent(): tbl_events is authoritative, tbl_game_events is the
        // legacy backward-compat mirror kept in lockstep for save-file compatibility.
        DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_events SET is_completed = 0 WHERE event_id = {eventId};");
        DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_game_events SET is_completed = 0 WHERE event_id = {eventId};");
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
    public bool isBurnedOut = false;

    public int globalRumorLevel = 1;
    public Dictionary<int, (int guanxi, int affection)> npcRelations = new Dictionary<int, (int, int)>();
    public Dictionary<int, int> npcLoneliness = new Dictionary<int, int>();
    public HashSet<int> completedEvents = new HashSet<int>();
    public Dictionary<string, int> flags = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

    public static EventEvaluationContext CreateFromRuntime()
    {
        var ctx = new EventEvaluationContext();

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
            ctx.isBurnedOut = PlayerStats.Instance.isBurnedOut;
        }

        if (SocialManager.Instance != null && SocialManager.Instance.relations != null)
        {
            foreach (var r in SocialManager.Instance.relations)
            {
                ctx.npcRelations[r.npcId] = (r.guanxiScore, r.affectionState);
                ctx.npcLoneliness[r.npcId] = r.lonelinessMeter;
            }
        }

        if (FlagManager.Instance != null)
        {
            foreach (var kvp in FlagManager.Instance.GetAllFlags())
            {
                ctx.flags[kvp.Key] = kvp.Value;
            }
        }

        // Muat seluruh event yang sudah selesai sekali di sini agar EvaluateConditions()
        // bisa memakai ctx.completedEvents sebagai satu-satunya sumber kebenaran untuk
        // pengecekan prasyarat (lihat EvaluateConditions bagian 7), tanpa perlu query
        // tambahan per kandidat event.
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
        }

        return ctx;
    }

    public EventEvaluationContext Clone()
    {
        var copy = (EventEvaluationContext)this.MemberwiseClone();
        copy.npcRelations = new Dictionary<int, (int, int)>(this.npcRelations);
        copy.npcLoneliness = new Dictionary<int, int>(this.npcLoneliness);
        copy.completedEvents = new HashSet<int>(this.completedEvents);
        copy.flags = new Dictionary<string, int>(this.flags, StringComparer.OrdinalIgnoreCase);
        return copy;
    }
}
