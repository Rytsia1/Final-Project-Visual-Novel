using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Tokimemo.Simulation;

/// <summary>
/// Eksekutor runtime tunggal untuk seluruh aktivitas dari katalog tbl_activities.
/// Membangun SimState dari komponen runtime, memanggil ActivityRules.Check & Resolve (murni C#),
/// lalu menerapkan hasil lewat satu panggilan PlayerStats.ModifyStats + SocialManager + TelemetryLogger.
/// </summary>
public class ActivityExecutor : MonoBehaviour
{
    private static ActivityExecutor _instance;
    public static ActivityExecutor Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ActivityExecutor>();
                if (_instance == null)
                {
                    GameObject core = GameObject.Find("GAME_CORE") ?? GameObject.Find("[GAME_CORE]");
                    if (core != null)
                        _instance = core.AddComponent<ActivityExecutor>();
                    else
                    {
                        GameObject go = new GameObject("[ActivityExecutor]");
                        if (!Application.isPlaying) go.hideFlags = HideFlags.HideAndDontSave;
                        _instance = go.AddComponent<ActivityExecutor>();
                    }
                }
            }
            return _instance;
        }
        private set => _instance = value;
    }

    // Pelacakan aksi harian di memori (di-reset setiap pergantian hari di EvaluasiAkhirHari)
    private readonly HashSet<int> _wechatGreetedNpcIdsToday = new HashSet<int>();
    private readonly Dictionary<string, int> _quickActionCountToday = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

    public event Action<ActivityOutcome> OnActivityExecuted;

    void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(this);
    }

    public void ResetDailyTracking()
    {
        _wechatGreetedNpcIdsToday.Clear();
        _quickActionCountToday.Clear();
    }

    /// <summary>Batas harian sebagai teks untuk slot simpanan: "@102" = sudah disapa, "UR-02=1" = jumlah aksi cepat.</summary>
    public string GetDailyTrackingCsv()
    {
        var parts = new List<string>();
        foreach (int id in _wechatGreetedNpcIdsToday) parts.Add("@" + id);
        foreach (var kv in _quickActionCountToday) parts.Add(kv.Key + "=" + kv.Value);
        return string.Join(",", parts);
    }

    /// <summary>Mengganti batas harian dengan isi slot. Slot lama tanpa data ini dianggap belum memakai apa pun.</summary>
    public void SetDailyTrackingFromCsv(string csv)
    {
        ResetDailyTracking();
        foreach (string part in (csv ?? "").Split(','))
        {
            int eq = part.IndexOf('=');
            if (part.StartsWith("@") && int.TryParse(part.Substring(1), out int npcId)) _wechatGreetedNpcIdsToday.Add(npcId);
            else if (eq > 0 && int.TryParse(part.Substring(eq + 1), out int count)) _quickActionCountToday[part.Substring(0, eq)] = count;
        }
    }

    public bool HasGreetedNpcToday(int npcId) => _wechatGreetedNpcIdsToday.Contains(npcId);

    public void MarkWeChatGreetedToday(int npcId)
    {
        if (npcId > 0)
        {
            _wechatGreetedNpcIdsToday.Add(npcId);
        }
    }

    /// <summary>
    /// Membangun snapshot SimState terkini dari seluruh singleton runtime.
    /// </summary>
    public SimState BuildRuntimeState()
    {
        var state = new SimState();

        if (GameManager.Instance != null)
        {
            state.day = GameManager.Instance.currentDay;
            state.timeBlock = (SimTimeBlock)(int)GameManager.Instance.currentTimeBlock;
        }

        if (PlayerStats.Instance != null)
        {
            state.ph = PlayerStats.Instance.physicalHealth;
            state.mh = PlayerStats.Instance.mentalHealth;
            state.lp = PlayerStats.Instance.languageProficiency;
            state.ce = PlayerStats.Instance.culturalEtiquette;
            state.at = PlayerStats.Instance.academicTheoretical;
            state.ap = PlayerStats.Instance.academicPractical;
            state.appLiteracy = PlayerStats.Instance.appLiteracy;
            state.isBurnedOut = PlayerStats.Instance.isBurnedOut;
            state.homesickSuppressed = PlayerStats.Instance.homesickSuppressed;
            state.sickExtraDaysRemaining = PlayerStats.Instance.sickExtraDaysRemaining;
            state.snackStock = PlayerStats.Instance.snackStock;
            foreach (string app in PlayerStats.Instance.appsLearned)
            {
                state.appsLearned.Add(app);
            }
        }

        if (SocialManager.Instance != null)
        {
            state.globalRumorLevel = SocialManager.Instance.globalRumorLevel;
            if (SocialManager.Instance.relations != null)
            {
                foreach (var r in SocialManager.Instance.relations)
                {
                    state.relations.Add(new SimNpcRelation
                    {
                        npcId = r.npcId,
                        npcName = r.npcName,
                        baseDecayRate = r.baseDecayRate,
                        guanxiScore = r.guanxiScore,
                        lonelinessMeter = r.lonelinessMeter,
                        rumorContribution = r.rumorContribution,
                        daysSinceLastInteract = r.daysSinceLastInteract,
                        interactedToday = r.interactedToday,
                        indirectContactToday = r.indirectContactToday,
                        affectionState = r.affectionState
                    });
                }
            }
        }

        if (FlagManager.Instance != null)
        {
            state.ur01Completed = FlagManager.Instance.GetFlag("ur01_admin_done", 0) >= 1;
            state.cardDueDay = FlagManager.Instance.GetFlag("card_due_day", 0);
            state.cardCollected = FlagManager.Instance.GetFlag("card_collected", 0) >= 1;
            state.rumorLevel3ExplodedOnce = FlagManager.Instance.GetFlag(SocialManager.FlagRumorExploded, 0) >= 1;
            state.socialLockUntilDay = FlagManager.Instance.GetFlag(SocialManager.FlagRumorSocialLockUntil, 0);
        }

        if (PromiseManager.Instance != null)
        {
            foreach (var p in PromiseManager.Instance.promises)
            {
                state.promises.Add(p.Clone());
            }
        }

        foreach (int id in _wechatGreetedNpcIdsToday) state.wechatGreetedNpcIdsToday.Add(id);
        foreach (var kv in _quickActionCountToday) state.quickActionCountToday[kv.Key] = kv.Value;

        return state;
    }

    public ActivityAvailability CheckAvailability(string activityCode, int targetNpcId = 0)
    {
        ActivityDefinition def = ActivityCatalog.Instance.Get(activityCode);
        if (def == null) return ActivityAvailability.Locked($"Aktivitas '{activityCode}' tidak ditemukan.");
        return ActivityRules.Check(def, BuildRuntimeState(), ActivityCatalog.Instance.Config, targetNpcId);
    }

    public ActivityOutcome PreviewOutcome(string activityCode, int npcId = 0, ActivityChoice choice = null)
    {
        ActivityDefinition def = ActivityCatalog.Instance.Get(activityCode);
        if (def == null) return new ActivityOutcome { valid = false, blockReason = "Aktivitas tidak ditemukan." };

        choice = choice ?? new ActivityChoice { targetNpcId = npcId };
        if (choice.targetNpcId <= 0 && npcId > 0) choice.targetNpcId = npcId;

        ActivityOutcome outcome = ActivityRules.Resolve(def, BuildRuntimeState(), ActivityCatalog.Instance.Config, choice);
        // Outing: Mental dan Guanxi baru ditentukan oleh tempat dan orangnya (PhoneOutingManager)
        if (def.IsOuting) outcome.dMh = 0;
        return outcome;
    }

    /// <summary>
    /// Merakit judul dan teks preview biaya/efek untuk Tooltip Prediktif HUD
    /// (memperhitungkan modifier kalender & status efek aktif, serta alasan bila terkunci).
    /// </summary>
    public void BuildPredictiveTooltip(string activityCode, int npcId, out string description, out string costGainPreview)
    {
        ActivityDefinition def = ActivityCatalog.Instance.Get(activityCode);
        if (def == null)
        {
            description = activityCode;
            costGainPreview = "Data aktivitas tidak ditemukan.";
            return;
        }

        SimState state = BuildRuntimeState();
        BalanceConfig cfg = ActivityCatalog.Instance.Config;
        var avail = ActivityRules.Check(def, state, cfg, npcId);
        description = $"{def.activityName} — {def.description}";

        if (!avail.isAvailable)
        {
            costGainPreview = $"Terkunci: {avail.reason}";
            return;
        }

        var choice = new ActivityChoice { targetNpcId = npcId > 0 ? npcId : def.GetFixedTargetNpcId() };
        ActivityOutcome preview = PreviewOutcome(activityCode, 0, choice);

        var parts = new List<string>();
        if (preview.dPh != 0) parts.Add($"Fisik {UITheme.Signed(preview.dPh)}");
        if (preview.dMh != 0) parts.Add($"Mental {UITheme.Signed(preview.dMh)}");
        if (preview.dLang != 0) parts.Add($"Bahasa {UITheme.Signed(preview.dLang)}");
        if (preview.dEtiq != 0) parts.Add($"Etika {UITheme.Signed(preview.dEtiq)}");
        if (def.acadChoice)
        {
            int val = preview.dTheory > 0 ? preview.dTheory : preview.dPractice;
            parts.Add($"Teori/Praktik +{val} (pilih)");
        }
        else
        {
            if (preview.dTheory != 0) parts.Add($"Teori {UITheme.Signed(preview.dTheory)}");
            if (preview.dPractice != 0) parts.Add($"Praktik {UITheme.Signed(preview.dPractice)}");
        }
        if (preview.dAppLiteracy != 0) parts.Add($"Aplikasi Lokal +{preview.dAppLiteracy}");
        if (preview.dSnackStock < 0) parts.Add($"Camilan {UITheme.Signed(preview.dSnackStock)}");

        if (def.GuanxiHint != null)
        {
            parts.Add(def.GuanxiHint);
        }
        else if (preview.npcDeltas.Count > 0)
        {
            var nd = preview.npcDeltas[0];
            if (nd.deltaGuanxi != 0) parts.Add($"Guanxi {UITheme.Signed(nd.deltaGuanxi)}");
        }
        else if (def.deltaGuanxi != 0)
        {
            parts.Add($"Guanxi {UITheme.Signed(def.deltaGuanxi)}");
        }
        // Tetap tampil sebelum target dipilih (SO-01, SO-04, SO-08, SO-09)
        if (preview.rumorReduction > 0) parts.Add($"Rumor {UITheme.Signed(-preview.rumorReduction)}");

        string slotTag = def.endsDay ? "Akhiri hari" : (def.slotsUsed == 0 ? "Aksi cepat" : $"{def.slotsUsed} blok");
        var sb = new StringBuilder();
        sb.Append(parts.Count > 0 ? string.Join(" · ", parts) : def.endsDay ? "Sudah bugar" : "Interaksi cerita");
        sb.Append($" · {slotTag}");
        if (def.endsDay && (preview.statusesBefore & StatusFlag.Burnout) == 0) sb.Append($" · Batas pemulihan tidur: {cfg.SleepRecoverCap}");

        // Tampilkan info gerbang bila ada
        int lpGate = ActivityRules.GetEffectiveLpGate(def, cfg);
        if (lpGate > 0 && (def.activityCode.StartsWith("UR-") || def.activityCode == "AK-02"))
        {
            string compNote = string.Equals(def.reqAlt, "companion", StringComparison.OrdinalIgnoreCase)
                ? $" atau pendamping Guanxi ≥ {cfg.CompanionMinGuanxi}" : "";
            string appNote = def.reqMinApp > 0 ? $" & Aplikasi ≥ {def.reqMinApp}" : "";
            sb.Append($" · Syarat: Bahasa ≥ {lpGate}{appNote}{compNote}");
        }

        // Info modifier aktif bila ada
        if (preview.calendarMods.activePeriods != "Normal")
        {
            sb.Append($" · Periode: {preview.calendarMods.activePeriods}");
        }
        if (preview.statusesBefore != StatusFlag.None)
        {
            sb.Append($" · Status: {string.Join(", ", StatusEffects.GetActiveNames(preview.statusesBefore))}");
        }

        costGainPreview = sb.ToString();
    }

    public bool TryExecute(string activityCode, int npcId = 0, ActivityChoice choice = null, bool advanceTime = true)
    {
        ActivityDefinition def = ActivityCatalog.Instance.Get(activityCode);
        if (def == null)
        {
            Debug.LogError($"<color=red>[ActivityExecutor]</color> Aktivitas '{activityCode}' tidak ditemukan di katalog!");
            return false;
        }

        choice = choice ?? new ActivityChoice();
        if (choice.targetNpcId <= 0 && npcId > 0) choice.targetNpcId = npcId;
        if (choice.targetNpcId <= 0) choice.targetNpcId = def.GetFixedTargetNpcId();

        SimState state = BuildRuntimeState();
        BalanceConfig cfg = ActivityCatalog.Instance.Config;
        string lockedRuleBeforeExec = ActivityRules.GetActiveLockedSlotRule(state, cfg);
        ActivityOutcome outcome = ActivityRules.Resolve(def, state, cfg, choice);

        if (!outcome.valid)
        {
            Debug.LogWarning($"<color=orange>[ActivityExecutor]</color> Aktivitas {activityCode} ditolak: {outcome.blockReason}");
            if (HUDController.Instance != null)
            {
                HUDController.Instance.ShowToastNotification(outcome.blockReason);
            }
            return false;
        }

        string codeUpper = def.activityCode.ToUpperInvariant();

        // Kasus khusus SO-90: aktivitas lama Lapor Progres Dosen (tidak mengubah stat langsung; buka dialog 1001/milestone)
        if (codeUpper == "SO-90")
        {
            if (GameManager.Instance != null) GameManager.Instance.SetActivityBackground(codeUpper);
            if (TelemetryLogger.Instance != null)
                TelemetryLogger.Instance.LogActionSnapshot("SO-90");
            if (RelationshipProgressionManager.Instance != null && RelationshipProgressionManager.Instance.TryStartPendingMilestoneEvent(101))
            {
                // Milestone Xiang Bai terbuka
            }
            else if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.StartDialogue(1001);
            }
            OnActivityExecuted?.Invoke(outcome);
            return true;
        }

        // Kasus khusus PU-01: Tidur Lebih Awal -> langsung EvaluasiAkhirHari(sleptEarly: true)
        if (outcome.endsDay)
        {
            if (TelemetryLogger.Instance != null)
                TelemetryLogger.Instance.LogActionSnapshot(def.activityCode);
            OnActivityExecuted?.Invoke(outcome);
            if (advanceTime && GameManager.Instance != null)
            {
                GameManager.Instance.EvaluasiAkhirHari(sleptEarly: true);
            }
            return true;
        }

        // 1. Terapkan seluruh perubahan stat lewat SATU panggilan PlayerStats.ModifyStats
        //    Bungkus dengan BeginActivityScope agar STATUS_ONSET di tengah aktivitas dievaluasi
        //    bersama kandidat AFTER_ACTIVITY setelah outcome diterapkan (07_EVENT.md bagian 2 #3).
        if (EventManager.Instance != null)
        {
            EventManager.Instance.BeginActivityScope();
        }

        if (PlayerStats.Instance != null)
        {
            if (outcome.clearsHomesick)
            {
                PlayerStats.Instance.homesickSuppressed = true;
            }
            if (outcome.addsSickExtraDay)
            {
                PlayerStats.Instance.sickExtraDaysRemaining = Mathf.Max(PlayerStats.Instance.sickExtraDaysRemaining, 1);
            }
            else if (codeUpper == "UR-04" && outcome.succeeded)
            {
                PlayerStats.Instance.sickExtraDaysRemaining = 0;
            }
            if (outcome.dSnackStock != 0)
            {
                PlayerStats.Instance.snackStock = Mathf.Max(0, PlayerStats.Instance.snackStock + outcome.dSnackStock);
            }
            if (!string.IsNullOrEmpty(outcome.learnedAppName))
            {
                PlayerStats.Instance.MarkAppLearned(outcome.learnedAppName);
            }

            PlayerStats.Instance.ModifyStats(
                dLanguage: outcome.dLang,
                dEtiquette: outcome.dEtiq,
                dMental: outcome.dMh,
                dPhysical: outcome.dPh,
                dTheoretical: outcome.dTheory,
                dPractical: outcome.dPractice,
                dAppLiteracy: outcome.dAppLiteracy
            );
            PlayerStats.Instance.SaveProfileInventoryToDatabase();
        }

        // 2. Terapkan perubahan relasi sosial NPC & pemenuhan janji Q11
        if (SocialManager.Instance != null)
        {
            int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
            foreach (var nd in outcome.npcDeltas)
            {
                SocialManager.Instance.ApplyActivityDelta(nd);

                if (outcome.recordsWeChatDailyLimit)
                {
                    _wechatGreetedNpcIdsToday.Add(nd.npcId);
                }

                if (outcome.isSocialSlot && PromiseManager.Instance != null)
                {
                    PromiseManager.Instance.FulfillPromisesForNpc(nd.npcId, curDay);
                }
            }

            if (outcome.globalRumorAdd > 0)
            {
                SocialManager.Instance.TambahRumor(outcome.globalRumorAdd);
            }
        }

        if (outcome.so02Ineffective && HUDController.Instance != null)
        {
            HUDController.Instance.ShowToastNotification(SocialRules.So02IneffectiveNote);
        }

        // 3. Pelacakan batas harian aksi cepat & flag UR-01 / UR-06 / EV-02d
        if (outcome.recordsQuickDailyLimit)
        {
            _quickActionCountToday.TryGetValue(def.activityCode, out int c);
            _quickActionCountToday[def.activityCode] = c + 1;
        }
        if (FlagManager.Instance != null)
        {
            int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;

            if (codeUpper == "UR-01")
            {
                bool hadValidCompanion = choice.forceSuccess ||
                    (choice.companionNpcId > 0 && SocialManager.Instance != null &&
                     SocialManager.Instance.relations.Exists(r => r.npcId == choice.companionNpcId && r.guanxiScore >= cfg.CompanionMinGuanxi));
                FlagManager.Instance.SetFlag("ur01_last_companion", hadValidCompanion ? 1 : 0, "Status pendamping kunjungan UR-01 terakhir");
            }
            if (codeUpper == "UR-06")
            {
                bool hadValidCompanion = choice.companionNpcId > 0 && SocialManager.Instance != null &&
                     SocialManager.Instance.relations.Exists(r => r.npcId == choice.companionNpcId && r.guanxiScore >= cfg.CompanionMinGuanxi);
                FlagManager.Instance.SetFlag("ur06_last_companion", hadValidCompanion ? 1 : 0, "Status pendamping kunjungan UR-06 terakhir");
            }
            if (outcome.marksUr01Done)
            {
                FlagManager.Instance.SetFlag("ur01_admin_done", 1, "Administrasi izin tinggal UR-01 tuntas");
                int dueDay = ActivityRules.ComputeCardDueDay(curDay, cfg.CardDueOffsetDays);
                FlagManager.Instance.SetFlag("card_due_day", dueDay, $"Hari pengambilan kartu izin tinggal (UR-06, +{cfg.CardDueOffsetDays} hari kerja)");
            }
            if (codeUpper == "SO-01" && choice.targetNpcId == 104 && curDay >= 3 && curDay <= 7)
            {
                FlagManager.Instance.SetFlag("ev02d_bersama_edelweiss", 1, "Makan bersama Edelweiss pada jendela EV-02d");
            }
            if (codeUpper == "AK-03" && curDay <= 17 && FlagManager.Instance.GetFlag("ms2_janji_sumber", 0) >= 1)
            {
                FlagManager.Instance.SetFlag("ms2_janji_sumber", 0, "Janji sumber pengganti ST-MS2 ditepati lewat AK-03");
                FlagManager.Instance.SetFlag("ms2_janji_ditepati", 1, "Janji sumber pengganti ST-MS2 ditepati sebelum akhir H17");
                if (PromiseManager.Instance != null)
                {
                    PromiseManager.Instance.FulfillPromisesForNpc(101, curDay);
                }
            }
            if (FlagManager.Instance.GetFlag("ms4_promise_active", 0) >= 1 &&
                FlagManager.Instance.GetFlag("ms4_janji_ditepati", 0) == 0 &&
                FlagManager.Instance.GetFlag("ms4_janji_ingkar", 0) == 0)
            {
                int ms4StartDay = FlagManager.Instance.GetFlag("ms4_start_day", 45);
                if (curDay >= ms4StartDay && curDay <= Ms4Rules.DEADLINE_DAY &&
                    Ms4Rules.IsQualifyingActivity(codeUpper, lockedRuleBeforeExec, choice.choosePractical))
                {
                    int tb = FlagManager.Instance.GetFlag("ms4_tb", 0) + 1;
                    int tp = FlagManager.Instance.GetFlag("ms4_tp", 0);
                    FlagManager.Instance.SetFlag("ms4_tb", tb, "ST-MS4: Tambah blok kerja kualifikasi");

                    if (tp > 0 && tb >= tp)
                    {
                        FlagManager.Instance.SetFlag("ms4_janji_ditepati", 1, "ST-MS4: Target blok kerja tercapai sebelum akhir H53");
                        FlagManager.Instance.SetFlag("ms4_on_track", 1, "ST-MS4: Proyek tepat waktu menuju MS5");
                        FlagManager.Instance.SetFlag("ms4_promise_active", 0, "ST-MS4: Janji blok kerja selesai ditepati");
                        if (FlagManager.Instance.GetFlag("ms4_rencana_penuh", 0) >= 1)
                        {
                            FlagManager.Instance.SetFlag("ms4_demo_siap", 1, "ST-MS4: Demo hidup siap untuk MS5");
                        }
                        if (PromiseManager.Instance != null)
                        {
                            PromiseManager.Instance.FulfillPromisesForNpc(Ms4Rules.XIANG_BAI_NPC_ID, curDay, allowMs4ProjectFulfill: true);
                        }
                    }

                    if (HUDController.Instance != null)
                    {
                        HUDController.Instance.UpdateHUD();
                    }
                }
            }
            if (codeUpper == "AK-03" &&
                curDay >= Ms5Rules.PRESENTATION_DAY && curDay <= Ms5Rules.WRITTEN_PROMISE_DEADLINE_DAY &&
                FlagManager.Instance.GetFlag("ms5_promise_active", 0) >= 1 &&
                FlagManager.Instance.GetFlag("ms5_janji_ditepati", 0) == 0 &&
                FlagManager.Instance.GetFlag("ms5_janji_ingkar", 0) == 0)
            {
                FlagManager.Instance.SetFlag("ms5_promise_active", 0, "Janji jawaban tertulis ST-MS5A ditepati lewat AK-03");
                FlagManager.Instance.SetFlag("ms5_janji_ditepati", 1, "Janji jawaban tertulis ST-MS5A ditepati sebelum akhir H59");
                if (PromiseManager.Instance != null)
                {
                    PromiseManager.Instance.FulfillPromisesForNpc(Ms5Rules.XIANG_BAI_NPC_ID, curDay, allowMs4ProjectFulfill: true);
                }
            }
            if (codeUpper == "AK-06" && FlagManager.Instance.HasFlag("missed_lab_report", 1))
            {
                if (PlayerStats.Instance != null && cfg.LnMissInfoAcadPenalty != 0)
                {
                    PlayerStats.Instance.ModifyStats(dPractical: cfg.LnMissInfoAcadPenalty);
                }
                FlagManager.Instance.SetFlag("missed_lab_report", 0, "Penalti ketinggalan info laporan praktikum (EV-02c) telah diterapkan pada AK-06");
            }
        }

        // 4. Catat telemetri dengan kode aktivitas (AK-01, SO-01, dsb.)
        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.LogActionSnapshot(def.activityCode);
        }

        Debug.Log($"<color=cyan>[ActivityExecutor]</color> Eksekusi <b>{def.activityCode}</b> ({def.activityName}) — {(outcome.succeeded ? "SUKSES" : "GAGAL")}. {outcome.summaryNote}");

        // 5. Titik cek AFTER_ACTIVITY (+ STATUS_ONSET tertunda) sebelum GeserWaktu (07_EVENT.md bagian 2)
        Action finishActivity = () =>
        {
            if (outcome.marksCardCollected && FlagManager.Instance != null)
            {
                FlagManager.Instance.SetFlag("card_collected", 1, "Kartu izin tinggal UR-06 sudah diambil");
                FlagManager.Instance.SetFlag("card_overdue", 0, "Reset status terlambat ambil kartu");
            }

            OnActivityExecuted?.Invoke(outcome);

            // 6. Majukan blok waktu sesuai slots_used
            if (advanceTime && outcome.slotsUsed > 0 && GameManager.Instance != null)
            {
                for (int s = 0; s < outcome.slotsUsed; s++)
                {
                    GameManager.Instance.GeserWaktu();
                }
            }
            else if (HUDController.Instance != null)
            {
                HUDController.Instance.UpdateHUD();
            }
        };

        string afterParam = $"{codeUpper}:{(outcome.succeeded ? "OK" : "FAIL")}";
        bool eventHandledFlow = false;
        if (EventManager.Instance != null)
        {
            eventHandledFlow = EventManager.Instance.EndActivityScopeAndTriggerAfterActivity(afterParam, finishActivity);
        }

        if (eventHandledFlow)
        {
            return true;
        }

        // Fallback perilaku lama bila belum ada baris event AFTER_ACTIVITY yang cocok di tbl_events
        if (!outcome.succeeded && !string.IsNullOrEmpty(outcome.failEventCode))
        {
            TriggerFailDialogue(outcome.failEventCode, codeUpper, finishActivity);
            return true;
        }
        else if (codeUpper == "SO-01" && choice.targetNpcId > 0 && RelationshipProgressionManager.Instance != null)
        {
            // Pertahankan interaksi kasual/milestone saat makan bersama dengan latar kantin kampus
            if (GameManager.Instance != null) GameManager.Instance.SetActivityBackground(codeUpper);
            // Waktu baru maju setelah dialog ditutup, supaya tidak tertimpa event blok atau hari berikutnya
            RelationshipProgressionManager.Instance.StartCasualInteraction(choice.targetNpcId, finishActivity);
            return true;
        }

        finishActivity();
        return true;
    }

    private void TriggerFailDialogue(string failEventCode, string activityCode, Action onFinished)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetActivityBackground(activityCode);
        }
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(failEventCode, onFinished);
            return;
        }
        if (HUDController.Instance != null)
        {
            HUDController.Instance.ShowToastNotification("Aktivitas gagal karena kendala bahasa. Tingkatkan Bahasa Mandarin atau ajak rekan menemanimu.");
        }
        onFinished();
    }

    private static string FmtSigned(int val) => val > 0 ? $"+{val}" : val.ToString();
}
