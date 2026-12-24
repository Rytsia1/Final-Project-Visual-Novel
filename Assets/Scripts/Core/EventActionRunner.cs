using System;
using System.Collections.Generic;
using UnityEngine;
using Tokimemo.Simulation;

/// <summary>
/// Hasil eksekusi rangkaian aksi on_start_action / on_complete_action dari EventActionRunner.
/// </summary>
public struct EventActionExecutionResult
{
    public bool handledTimeTransition;
    public bool handledDialogueNavigation;
    public int executedCount;
}

/// <summary>
/// Eksekutor runtime untuk kolom on_start_action dan on_complete_action pada tbl_events (07_EVENT.md 5.2).
/// Parsing ekspresi berada di EventActionParser (murni C#); kelas ini hanya menerjemahkan aksi
/// terurai ke pemanggilan manager runtime.
/// </summary>
public static class EventActionRunner
{
    public const string FORCED_ACTIVITY_FLAG_PREFIX = "forced_activity_";
    public const string FORCED_COMPANION_FLAG = "forced_activity_companion";
    public const string FORCED_CANCEL_NODE_FLAG = "forced_activity_cancel_node";
    public const string DEFERRED_DIALOGUE_FLAG = "deferred_dialogue_next_block";
    public const string HUD_BADGE_FLAG_PREFIX = "hud_badge_";
    public const string PROYEK_BIMBINGAN_LABEL = "Proyek Bimbingan";
    public const string PROYEK_BIMBINGAN_TITLE = "Churn Early-Warning Context Graph with Evidence-Cited AI Answers";

    private static readonly Dictionary<string, string> HudBadgeLabels =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "ADAPT", "Masa Adaptasi" },
            { "UTS", "Minggu UTS" },
            { "UAS", "Minggu UAS" },
            { "WINTER", "Musim Dingin" },
            { "PROYEK", PROYEK_BIMBINGAN_LABEL }
        };

    public static EventActionExecutionResult Run(string actionExpr, GameEvent sourceEvent = null)
    {
        var result = new EventActionExecutionResult();
        if (string.IsNullOrWhiteSpace(actionExpr)) return result;

        var actions = EventActionParser.Parse(actionExpr);
        BalanceConfig cfg = ActivityCatalog.Instance != null
            ? ActivityCatalog.Instance.Config
            : BalanceConfig.CreateDefaults();

        for (int i = 0; i < actions.Count; i++)
        {
            var a = actions[i];
            if (!string.IsNullOrEmpty(a.conditionExpr))
            {
                var evalCtx = DialogueConditionContext.CreateFromRuntime();
                if (!DialogueConditionEvaluator.Evaluate(a.conditionExpr, evalCtx))
                    continue;
            }
            if (ExecuteSingle(a, cfg, sourceEvent, out bool transitioned, out bool tookDialogueNav))
            {
                result.executedCount++;
                if (transitioned) result.handledTimeTransition = true;
                if (tookDialogueNav) result.handledDialogueNavigation = true;
            }
        }

        return result;
    }

    // Terisi hanya selama akibat pilihan dijalankan setelah pemain menekan Kirim
    private static WeChatMessageChoices? _composedMessage;

    /// <summary>
    /// Bila aksi pilihan memuat penyusun pesan, buka dulu dan jalankan <paramref name="applyChoice"/> setelah Kirim.
    /// Batal tidak menjalankan apa pun, sehingga flag dan aktivitas pilihan itu tidak ikut tercatat.
    /// </summary>
    public static bool TryComposeFirst(string actionCode, Action applyChoice)
    {
        if (_composedMessage.HasValue || string.IsNullOrEmpty(actionCode)) return false;
        var composer = EventActionParser.Parse(actionCode).Find(a => a.type == EventActionType.OpenWeChatComposer);
        if (composer == null || WeChatComposerUI.Instance == null) return false;

        OpenWeChatComposer(composer, wc =>
        {
            _composedMessage = wc;
            try { applyChoice(); }
            finally { _composedMessage = null; }
        });
        return true;
    }

    private static bool IsNightBlock => GameManager.Instance == null || GameManager.Instance.currentTimeBlock == TimeBlock.Malam;

    private static bool IsIzinMessage(ParsedEventAction action) =>
        !string.Equals(action.arg3, "sapa", StringComparison.OrdinalIgnoreCase) &&
        !string.Equals(action.arg3, "SO-02", StringComparison.OrdinalIgnoreCase);

    private static void OpenWeChatComposer(ParsedEventAction action, Action<WeChatMessageChoices> onSend)
    {
        if (WeChatComposerUI.Instance == null) return;
        int.TryParse(action.arg1, out int passNode);
        int npcId = action.targetNpcId > 0 ? action.targetNpcId : 101;
        WeChatComposerUI.Instance.Open(IsNightBlock, IsIzinMessage(action), onSend, npcId, passNode,
            () => { if (DialogueUIController.Instance != null) DialogueUIController.Instance.ResumeChoice(); });
    }

    private static void SendWeChatMessage(ParsedEventAction action, WeChatMessageChoices wc, BalanceConfig cfg)
    {
        int npcId = action.targetNpcId > 0 ? action.targetNpcId : 101;
        var wcEval = EtiquetteRules.EvaluateWeChat(wc, IsNightBlock, IsIzinMessage(action), cfg, npcId == 101);
        if (SocialManager.Instance != null && wcEval.totalGuanxiPenalty != 0)
        {
            SocialManager.Instance.ModifyGuanxi(npcId, wcEval.totalGuanxiPenalty);
        }
        if (PlayerStats.Instance != null && wcEval.bonusEtiquette != 0)
        {
            PlayerStats.Instance.ModifyStats(dEtiquette: wcEval.bonusEtiquette);
        }
        if (wcEval.passedAll && !string.IsNullOrEmpty(action.passFlagName) && FlagManager.Instance != null)
        {
            FlagManager.Instance.SetFlag(action.passFlagName, 1, "Komposer Tongxin lolos seluruh cek etika");
        }
        if (DialogueManager.Instance != null)
        {
            int.TryParse(wcEval.passedAll ? action.arg1 : action.arg2, out int nextNode);
            if (nextNode > 0) DialogueManager.Instance.StartDialogue(nextNode);
            else DialogueManager.Instance.EndDialogue();
        }
    }

    private static bool ExecuteSingle(
        ParsedEventAction action,
        BalanceConfig cfg,
        GameEvent sourceEvent,
        out bool handledTimeTransition,
        out bool handledDialogueNavigation)
    {
        handledTimeTransition = false;
        handledDialogueNavigation = false;
        if (action == null) return false;

        switch (action.type)
        {
            case EventActionType.PrepD4:
                ExecutePrepDay4();
                return true;

            case EventActionType.SetBg:
                if (GameManager.Instance != null && !string.IsNullOrEmpty(action.arg1))
                {
                    GameManager.Instance.SetCustomBackground(action.arg1);
                }
                return true;

            case EventActionType.BgPrologue:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SetPrologueBackground();
                }
                return true;

            case EventActionType.BgBedroom:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SetBedroomBackground();
                }
                return true;

            case EventActionType.ApplyActivity:
                ExecuteApplyActivity(action, sourceEvent);
                return true;

            case EventActionType.AdvanceTo:
                if (GameManager.Instance != null)
                {
                    if (string.Equals(action.arg1, "EndOfDay", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(action.arg1, "NextDay", StringComparison.OrdinalIgnoreCase))
                    {
                        GameManager.Instance.AdvanceDirectlyToEndOfDay();
                        handledTimeTransition = true;
                    }
                    else if (string.Equals(action.arg1, "Malam", StringComparison.OrdinalIgnoreCase))
                    {
                        GameManager.Instance.AdvanceDirectlyToEvening();
                        handledTimeTransition = true;
                    }
                    else if (Enum.TryParse(action.arg1, true, out TimeBlock targetBlock))
                    {
                        GameManager.Instance.currentTimeBlock = targetBlock;
                        GameManager.Instance.SetBedroomBackground();
                        GameManager.Instance.SaveGameState();
                        if (HUDController.Instance != null) HUDController.Instance.UpdateHUD();
                        handledTimeTransition = true;
                    }
                }
                return true;

            case EventActionType.EvalWeekly:
                ExecuteEvalWeekly();
                return true;

            case EventActionType.EvalMidterm:
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SiapkanEvaluasiTengahSemester();
                }
                return true;

            case EventActionType.RumorReset:
                if (SocialManager.Instance != null && int.TryParse(action.arg1, out int resetLevel))
                {
                    if (SocialManager.Instance.globalRumorLevel > resetLevel)
                    {
                        SocialManager.Instance.globalRumorLevel = resetLevel;
                    }
                }
                return true;

            case EventActionType.SetFlag:
                if (!string.IsNullOrEmpty(action.arg1) && FlagManager.Instance != null)
                {
                    if (EventActionParser.TryResolveIntOrConfig(action.arg2, cfg, out int flagVal))
                    {
                        string note = sourceEvent != null
                            ? $"Diset oleh aksi event {sourceEvent.eventId} ({sourceEvent.eventTitle})"
                            : "Diset oleh EventActionRunner";
                        FlagManager.Instance.SetFlag(action.arg1, flagVal, note);
                    }
                }
                return true;

            case EventActionType.AddGx:
                if (action.targetNpcId > 0 && SocialManager.Instance != null)
                {
                    if (EventActionParser.TryResolveIntOrConfig(action.arg2, cfg, out int deltaGx))
                    {
                        SocialManager.Instance.ModifyGuanxi(action.targetNpcId, deltaGx);
                    }
                }
                return true;

            case EventActionType.AddStat:
                if (!string.IsNullOrEmpty(action.arg1) && PlayerStats.Instance != null)
                {
                    if (EventActionParser.TryResolveIntOrConfig(action.arg2, cfg, out int deltaStat))
                    {
                        ApplySingleStatDelta(action.arg1, deltaStat);
                    }
                }
                return true;

            case EventActionType.ForceActivityNextBlock:
                if (!string.IsNullOrEmpty(action.arg1) && FlagManager.Instance != null)
                {
                    string flagKey = FORCED_ACTIVITY_FLAG_PREFIX + action.arg1.ToUpperInvariant();
                    // Nilai flag = pendampingnya, supaya dua aktivitas paksa yang tertunda tidak saling menimpa
                    FlagManager.Instance.SetFlag(flagKey, Mathf.Max(1, action.targetNpcId), $"Aktivitas paksa blok berikutnya: {action.arg1}");
                    int cancelNode = 0;
                    if (!string.IsNullOrEmpty(action.arg2))
                        int.TryParse(action.arg2, out cancelNode);
                    if (cancelNode > 0) FlagManager.Instance.SetFlag(FORCED_CANCEL_NODE_FLAG, cancelNode, $"Node batal aktivitas paksa ({action.arg1})");
                }
                return true;

            case EventActionType.InitNpc:
                if (action.targetNpcId > 0 && SocialManager.Instance != null)
                {
                    int initGx = 10;
                    if (!string.IsNullOrEmpty(action.arg1))
                        EventActionParser.TryResolveIntOrConfig(action.arg1, cfg, out initGx);
                    SocialManager.Instance.EnsureOrInitNpcRelation(action.targetNpcId, initGx, markInteractedToday: false);
                }
                return true;

            case EventActionType.DeferDialogueNextBlock:
                if (FlagManager.Instance != null && int.TryParse(action.arg1, out int deferNodeId) && deferNodeId > 0)
                {
                    FlagManager.Instance.SetFlag(DEFERRED_DIALOGUE_FLAG, deferNodeId, $"Dialog tertunda ke blok berikutnya: {deferNodeId}");
                }
                return true;

            case EventActionType.ConsumeSlotOnComplete:
                if (EventManager.Instance != null)
                {
                    EventManager.Instance.RequestConsumeSlotOnComplete();
                }
                return true;

            case EventActionType.HudStatus:
                if (!string.IsNullOrEmpty(action.arg1) && FlagManager.Instance != null)
                {
                    bool turnOn = string.Equals(action.arg2, "on", StringComparison.OrdinalIgnoreCase)
                               || string.Equals(action.arg2, "1", StringComparison.OrdinalIgnoreCase);
                    string badgeFlag = HUD_BADGE_FLAG_PREFIX + action.arg1.ToUpperInvariant();
                    FlagManager.Instance.SetFlag(badgeFlag, turnOn ? 1 : 0, $"Badge HUD {action.arg1}: {(turnOn ? "ON" : "OFF")}");
                    if (HUDController.Instance != null)
                    {
                        HUDController.Instance.UpdateHUD();
                    }
                }
                return true;

            case EventActionType.CreatePromise:
                if (action.targetNpcId > 0 && PromiseManager.Instance != null)
                {
                    int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
                    PromiseManager.Instance.CreatePromise(action.targetNpcId, curDay);
                }
                return true;

            case EventActionType.SetPromiseDeadline:
                if (action.targetNpcId > 0 && int.TryParse(action.arg2, out int deadlineDay) && deadlineDay > 0 && PromiseManager.Instance != null)
                {
                    PromiseManager.Instance.SetActivePromiseDeadline(action.targetNpcId, deadlineDay);
                    // Satu-satunya pemakai: janji sumber ST-MS2, yang ditepati lewat AK-03 (ActivityExecutor)
                    PromiseManager.ShowCreatedToast("Kerjakan Belajar Mandiri / Tugas", deadlineDay);
                }
                return true;

            case EventActionType.AddSnack:
                if (PlayerStats.Instance != null && EventActionParser.TryResolveIntOrConfig(action.arg1, cfg, out int dSnack))
                {
                    PlayerStats.Instance.snackStock = Mathf.Max(0, PlayerStats.Instance.snackStock + dSnack);
                    PlayerStats.Instance.SaveProfileInventoryToDatabase();
                    if (HUDController.Instance != null) HUDController.Instance.UpdateHUD();
                }
                return true;

            case EventActionType.ResetDs:
                if (SocialManager.Instance != null)
                {
                    int targetId = action.targetNpcId;
                    if (targetId <= 0 && string.Equals(action.arg1, "TOP_KNOWN_PEER", StringComparison.OrdinalIgnoreCase))
                    {
                        targetId = SocialManager.Instance.GetTopKnownPeerNpcId();
                    }
                    if (targetId > 0)
                    {
                        SocialManager.Instance.ResetDaysSinceInteract(targetId);
                    }
                }
                return true;

            case EventActionType.OpenWeChatComposer:
                handledDialogueNavigation = _composedMessage.HasValue || WeChatComposerUI.Instance != null;
                if (_composedMessage.HasValue) SendWeChatMessage(action, _composedMessage.Value, cfg);
                else OpenWeChatComposer(action, wc => SendWeChatMessage(action, wc, cfg));
                return true;

            case EventActionType.Ms3Jalur:
                ExecuteMs3Jalur();
                return true;

            case EventActionType.Ms4Init:
                ExecuteMs4Init();
                return true;

            case EventActionType.Ms4Hitung:
                ExecuteMs4Hitung();
                return true;

            case EventActionType.Ms4Rencana:
                ExecuteMs4Rencana(action.arg1);
                return true;

            case EventActionType.Ms5Init:
                ExecuteMs5Init();
                return true;

            case EventActionType.Ms5JanjiTertulis:
                ExecuteMs5JanjiTertulis();
                return true;

            case EventActionType.Ms5Hasil:
                ExecuteMs5Hasil();
                return true;

            default:
                Debug.LogWarning($"<color=orange>[EventActionRunner]</color> Aksi tidak dikenal: '{action.rawToken}'");
                return false;
        }
    }

    private static void ExecuteMs5Init()
    {
        if (FlagManager.Instance == null) return;
        BalanceConfig cfg = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config : BalanceConfig.CreateDefaults();

        int at0 = PlayerStats.Instance != null ? PlayerStats.Instance.academicTheoretical : 0;
        int ap0 = PlayerStats.Instance != null ? PlayerStats.Instance.academicPractical : 0;
        int ce0 = PlayerStats.Instance != null ? PlayerStats.Instance.culturalEtiquette : 0;

        FlagManager.Instance.SetFlag("ms5_at0", at0, "ST-MS5A: AT dibekukan saat event mulai");
        FlagManager.Instance.SetFlag("ms5_ap0", ap0, "ST-MS5A: AP dibekukan saat event mulai");
        FlagManager.Instance.SetFlag("ms5_ce0", ce0, "ST-MS5A: CE dibekukan saat event mulai");
        FlagManager.Instance.SetFlag("ms5_at_ok", at0 >= cfg.Ms5AtMin ? 1 : 0, "ST-MS5A: AT >= ms5_at_min");
        FlagManager.Instance.SetFlag("ms5_ap_ok", ap0 >= cfg.Ms5ApMin ? 1 : 0, "ST-MS5A: AP >= ms5_ap_min");
        FlagManager.Instance.SetFlag("ms5_ce_ok", ce0 >= cfg.GateD4CeHigh ? 1 : 0, "ST-MS5A: CE >= gate_d4_ce_high");

        int recMode = Ms5Rules.ComputeRecoveryMode(
            cadanganDua: FlagManager.Instance.HasFlag("ms4_cadangan_dua", 1),
            catatanPerubahan: FlagManager.Instance.HasFlag("ms4_catatan_perubahan", 1));
        FlagManager.Instance.SetFlag("ms5_pulih_cepat", recMode == 2 ? 1 : 0, "ST-MS5A: Pemulihan cepat (cadangan dua tempat)");
        FlagManager.Instance.SetFlag("ms5_pulih_lambat", recMode == 1 ? 1 : 0, "ST-MS5A: Pemulihan lambat (catatan perubahan)");
        FlagManager.Instance.SetFlag("ms5_pulih_gagal", recMode == 0 ? 1 : 0, "ST-MS5A: Pemulihan gagal (satu cadangan tanpa catatan)");

        bool slideOk = Ms5Rules.IsSlideComplete(
            ms3NamaLengkap: FlagManager.Instance.HasFlag("ms3_nama_lengkap", 1),
            ms3NamaSamar: FlagManager.Instance.HasFlag("ms3_nama_samar", 1),
            ms4NamaDiperbaiki: FlagManager.Instance.HasFlag("ms4_nama_diperbaiki", 1),
            ms3EaTakDitulis: FlagManager.Instance.HasFlag("ms3_ea_tak_ditulis", 1));
        FlagManager.Instance.SetFlag("ms5_slide_lengkap", slideOk ? 1 : 0, "ST-MS5A: Kelengkapan slide Bantuan");

        bool ea1 = FlagManager.Instance.HasFlag("ea1_done", 1);
        bool ea3 = FlagManager.Instance.HasFlag("ea3_done", 1);
        bool ym1 = FlagManager.Instance.HasFlag("ym1_done", 1);
        bool ym3 = FlagManager.Instance.HasFlag("ym3_done", 1);
        bool lh1 = FlagManager.Instance.HasFlag("lh1_done", 1);
        bool lh2 = FlagManager.Instance.HasFlag("lh2_done", 1);
        FlagManager.Instance.SetFlag("ms5_ada_ea1", ea1 ? 1 : 0, "ST-MS5A: Snapshot ea1_done");
        FlagManager.Instance.SetFlag("ms5_ada_ea3", ea3 ? 1 : 0, "ST-MS5A: Snapshot ea3_done");
        FlagManager.Instance.SetFlag("ms5_ada_ym1", ym1 ? 1 : 0, "ST-MS5A: Snapshot ym1_done");
        FlagManager.Instance.SetFlag("ms5_ada_ym3", ym3 ? 1 : 0, "ST-MS5A: Snapshot ym3_done");
        FlagManager.Instance.SetFlag("ms5_ada_lh1", lh1 ? 1 : 0, "ST-MS5A: Snapshot lh1_done");
        FlagManager.Instance.SetFlag("ms5_ada_lh2", lh2 ? 1 : 0, "ST-MS5A: Snapshot lh2_done");
        FlagManager.Instance.SetFlag("ms5_ada_pesan", (ea1 || ea3 || ym1 || ym3 || lh1 || lh2) ? 1 : 0, "ST-MS5A: Ada minimal satu pesan penyemangat di Adegan 1");
    }

    private static void ExecuteMs5JanjiTertulis()
    {
        if (FlagManager.Instance == null) return;
        int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : Ms5Rules.PRESENTATION_DAY;
        FlagManager.Instance.SetFlag("ms5_janji_tertulis", 1, "ST-MS5A: Pilihan 3D berjanji menjawab tertulis sebelum Rabu malam");
        FlagManager.Instance.SetFlag("ms5_promise_active", 1, "ST-MS5A: Janji tertulis aktif hingga H59");
        if (PromiseManager.Instance != null)
        {
            PromiseManager.Instance.CreatePromise(Ms5Rules.XIANG_BAI_NPC_ID, curDay);
            PromiseManager.Instance.SetActivePromiseDeadline(Ms5Rules.XIANG_BAI_NPC_ID, Ms5Rules.WRITTEN_PROMISE_DEADLINE_DAY);
            PromiseManager.ShowCreatedToast("Tulis jawabannya lewat Belajar Mandiri / Tugas", Ms5Rules.WRITTEN_PROMISE_DEADLINE_DAY);
        }
    }

    private static void ExecuteMs5Hasil()
    {
        if (FlagManager.Instance == null) return;

        bool exposed = Ms5Rules.IsSourceThreeExposed(
            ms4TautanDiam: FlagManager.Instance.HasFlag("ms4_tautan_diam", 1),
            ms4JanjiDitepati: FlagManager.Instance.HasFlag("ms4_janji_ditepati", 1),
            ms5TautanDibereskan: FlagManager.Instance.HasFlag("ms5_tautan_dibereskan", 1));
        FlagManager.Instance.SetFlag("ms5_tautan_terbuka", exposed ? 1 : 0, "ST-MS5A: Sumber ketiga terbuka ke laporan palsu");

        bool atOk = FlagManager.Instance.HasFlag("ms5_at_ok", 1);
        bool apOk = FlagManager.Instance.HasFlag("ms5_ap_ok", 1);
        bool ceOk = FlagManager.Instance.HasFlag("ms5_ce_ok", 1);
        bool grafOk = FlagManager.Instance.HasFlag("ms4_on_track", 1);

        bool jujurOk = FlagManager.Instance.HasFlag("ms5_jujur", 1) || FlagManager.Instance.HasFlag("ms5_janji_tertulis", 1);
        bool mianziOk = FlagManager.Instance.HasFlag("ms5_mianzi_terima", 1) || FlagManager.Instance.HasFlag("ms5_mianzi_tanya", 1);
        bool gangguanOk = FlagManager.Instance.HasFlag("ms5_tenang", 1) ||
            (FlagManager.Instance.HasFlag("ms5_langsung", 1) && FlagManager.Instance.HasFlag("ms5_pulih_cepat", 1));

        bool hasCap = FlagManager.Instance.HasFlag("ms5_bluff", 1) || exposed || FlagManager.Instance.HasFlag("ms5_mianzi_bantah", 1);
        bool isTunda = FlagManager.Instance.HasFlag("ms4_rencana_tunda", 1);

        int tier = Ms5Rules.ComputeResultTier(atOk, apOk, ceOk, grafOk, jujurOk, mianziOk, gangguanOk, hasCap, isTunda, out _);

        FlagManager.Instance.SetFlag("ms5_hasil_baik", tier == 2 ? 1 : 0, "ST-MS5A: Hasil presentasi akhir Baik");
        FlagManager.Instance.SetFlag("ms5_hasil_cukup", tier == 1 ? 1 : 0, "ST-MS5A: Hasil presentasi akhir Cukup");
        FlagManager.Instance.SetFlag("ms5_hasil_buruk", tier == 0 ? 1 : 0, "ST-MS5A: Hasil presentasi akhir Buruk");

        if (HUDController.Instance != null)
        {
            HUDController.Instance.UpdateHUD();
        }
    }

    private static void ExecuteMs4Init()
    {
        if (FlagManager.Instance == null) return;
        int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 45;
        bool adaLh2 = FlagManager.Instance.HasFlag("lh2_done", 1);
        bool adaXb1 = FlagManager.Instance.HasFlag("xb1_done", 1);
        FlagManager.Instance.SetFlag("ms4_ada_lh2", adaLh2 ? 1 : 0, "ST-MS4: Snapshot lh2_done saat mulai");
        FlagManager.Instance.SetFlag("ms4_ada_xb1", adaXb1 ? 1 : 0, "ST-MS4: Snapshot xb1_done saat mulai");
        FlagManager.Instance.SetFlag("ms4_start_day", curDay, "ST-MS4: Hari mulai event 1503");
    }

    private static void ExecuteMs4Hitung()
    {
        if (FlagManager.Instance == null) return;
        BalanceConfig cfg = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config : BalanceConfig.CreateDefaults();

        Ms4Rules.ComputeTargets(
            cfg,
            ms2HasilBuruk: FlagManager.Instance.HasFlag("ms2_hasil_buruk", 1),
            ms3HasilGoyah: FlagManager.Instance.HasFlag("ms3_hasil_goyah", 1),
            ms4TautanDiam: FlagManager.Instance.HasFlag("ms4_tautan_diam", 1),
            ms4KlaimBerlebih: FlagManager.Instance.HasFlag("ms4_klaim_berlebih", 1),
            ms4KlaimTerbukti: FlagManager.Instance.HasFlag("ms4_klaim_terbukti", 1),
            ms4Konsultasi: FlagManager.Instance.HasFlag("ms4_konsultasi", 1),
            ms4HaoranCatatan: FlagManager.Instance.HasFlag("ms4_haoran_catatan", 1),
            out int ta, out int ti, out int rPosRaw);

        FlagManager.Instance.SetFlag("ms4_ta", ta, "ST-MS4: Target blok Rencana Lengkap (dibekukan)");
        FlagManager.Instance.SetFlag("ms4_ti", ti, "ST-MS4: Target blok Rencana Inti (dibekukan)");
        FlagManager.Instance.SetFlag("ms4_rpos_ge3", rPosRaw >= 3 ? 1 : 0, "ST-MS4: Alasan penambah >= 3 (dibatasi 2)");
    }

    private static void ExecuteMs4Rencana(string mode)
    {
        if (FlagManager.Instance == null) return;
        int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 45;
        string m = string.IsNullOrWhiteSpace(mode) ? "tunda" : mode.Trim().ToLowerInvariant();

        if (m == "penuh" || m == "inti")
        {
            bool isPenuh = m == "penuh";
            int tp = isPenuh
                ? FlagManager.Instance.GetFlag("ms4_ta", 3)
                : FlagManager.Instance.GetFlag("ms4_ti", 1);

            FlagManager.Instance.SetFlag("ms4_rencana_penuh", isPenuh ? 1 : 0, "ST-MS4: Pilihan Rencana Lengkap");
            FlagManager.Instance.SetFlag("ms4_rencana_inti", isPenuh ? 0 : 1, "ST-MS4: Pilihan Rencana Inti");
            FlagManager.Instance.SetFlag("ms4_rencana_tunda", 0, "ST-MS4: Bukan Rencana Tunda");
            FlagManager.Instance.SetFlag("ms4_tp", tp, "ST-MS4: Target blok kerja terpilih");
            FlagManager.Instance.SetFlag("ms4_tb", 0, "ST-MS4: Penghitung blok kerja berjalan");
            FlagManager.Instance.SetFlag("ms4_promise_active", 1, "ST-MS4: Janji blok kerja ke Xiang Bai aktif");

            if (PromiseManager.Instance != null)
            {
                PromiseManager.Instance.CreatePromise(Ms4Rules.XIANG_BAI_NPC_ID, curDay);
                PromiseManager.Instance.SetActivePromiseDeadline(Ms4Rules.XIANG_BAI_NPC_ID, Ms4Rules.DEADLINE_DAY);
                // Daftar aktivitas mengikuti Ms4Rules.IsQualifyingActivity
                PromiseManager.ShowCreatedToast($"Selesaikan {tp} blok kerja (Belajar Mandiri fokus Praktik, Praktikum di luar jadwal kelas, atau Lembur Lab)", Ms4Rules.DEADLINE_DAY, 6f);
            }
        }
        else
        {
            FlagManager.Instance.SetFlag("ms4_rencana_penuh", 0, "ST-MS4: Bukan Rencana Lengkap");
            FlagManager.Instance.SetFlag("ms4_rencana_inti", 0, "ST-MS4: Bukan Rencana Inti");
            FlagManager.Instance.SetFlag("ms4_rencana_tunda", 1, "ST-MS4: Pilihan Rencana Tunda");
            FlagManager.Instance.SetFlag("ms4_tp", 0, "ST-MS4: Tanpa target blok kerja");
            FlagManager.Instance.SetFlag("ms4_tb", 0, "ST-MS4: Tanpa penghitung blok kerja");
            FlagManager.Instance.SetFlag("ms4_promise_active", 0, "ST-MS4: Tanpa janji tbl_promises");
            FlagManager.Instance.SetFlag("ms4_telat", 1, "ST-MS4: Rencana Tunda langsung menandai terlambat untuk MS5");
        }

        if (HUDController.Instance != null)
        {
            HUDController.Instance.UpdateHUD();
        }
    }

    private static void ExecuteMs3Jalur()
    {
        if (FlagManager.Instance == null) return;
        bool ea1 = FlagManager.Instance.HasFlag("ea1_done", 1);
        bool ea2 = FlagManager.Instance.HasFlag("ea2_done", 1);
        bool ym1 = FlagManager.Instance.HasFlag("ym1_done", 1);
        bool lh1 = FlagManager.Instance.HasFlag("lh1_done", 1);
        bool xb1 = FlagManager.Instance.HasFlag("xb1_done", 1);

        int n = (ea1 ? 1 : 0) + (ea2 ? 1 : 0) + (ym1 ? 1 : 0) + (lh1 ? 1 : 0) + (xb1 ? 1 : 0);
        FlagManager.Instance.SetFlag("ms3_n_beat", n, "Jumlah beat arc selesai sebelum ST-MS3");
        FlagManager.Instance.SetFlag("ms3_ada_ea", (ea1 || ea2) ? 1 : 0, "ST-MS3: Edelweiss tersedia");
        FlagManager.Instance.SetFlag("ms3_ada_ym", ym1 ? 1 : 0, "ST-MS3: Yang Mei tersedia");
        FlagManager.Instance.SetFlag("ms3_ada_lh", lh1 ? 1 : 0, "ST-MS3: Li Haoran tersedia");
        FlagManager.Instance.SetFlag("ms3_ada_xb", xb1 ? 1 : 0, "ST-MS3: Xiang Bai tersedia");
        FlagManager.Instance.SetFlag("ms3_jalur_dibantu", n >= 2 ? 1 : 0, "ST-MS3: Jalur dibantu (n >= 2)");
        FlagManager.Instance.SetFlag("ms3_jalur_solo", n < 2 ? 1 : 0, "ST-MS3: Jalur solo (n <= 1)");
    }

    private static void ApplySingleStatDelta(string statCode, int delta)
    {
        if (PlayerStats.Instance == null || delta == 0) return;

        switch (statCode.ToUpperInvariant())
        {
            case "MH": PlayerStats.Instance.ModifyStats(dMental: delta); break;
            case "PH": PlayerStats.Instance.ModifyStats(dPhysical: delta); break;
            case "LP": PlayerStats.Instance.ModifyStats(dLanguage: delta); break;
            case "CE": PlayerStats.Instance.ModifyStats(dEtiquette: delta); break;
            case "AT": PlayerStats.Instance.ModifyStats(dTheoretical: delta); break;
            case "AP": PlayerStats.Instance.ModifyStats(dPractical: delta); break;
            case "AL": PlayerStats.Instance.ModifyStats(dAppLiteracy: delta); break;
            default:
                Debug.LogWarning($"<color=orange>[EventActionRunner]</color> Kode stat tidak dikenal pada ADD_STAT: '{statCode}'");
                break;
        }
    }

    private static void ExecutePrepDay4()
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

            if (edel != null)
            {
                edel.daysSinceLastInteract = 0;
                edel.interactedToday = true;
                SocialManager.Instance.EvaluasiAffectionState(edel);
            }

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
    }

    private static void ExecuteEvalWeekly()
    {
        bool lulus = AcademicEvaluationSystem.EvaluateWeeklyExam();
        int targetNode = lulus ? 10702 : 10703;
        if (DatabaseManager.Instance != null)
        {
            DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_dialogue_options SET next_node_id = {targetNode} WHERE option_id = 1071;");
            DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_dialogue_nodes SET next_dialogue_id = {targetNode} WHERE node_id = 10701;");
        }
    }

    private static void ExecuteApplyActivity(ParsedEventAction action, GameEvent sourceEvent)
    {
        if (ActivityCatalog.Instance == null || ActivityExecutor.Instance == null) return;
        string code = action.arg1;
        var def = ActivityCatalog.Instance.Get(code);
        if (def == null)
        {
            Debug.LogWarning($"<color=orange>[EventActionRunner]</color> APPLY_ACTIVITY gagal: aktivitas '{code}' tidak ditemukan di katalog.");
            return;
        }

        var state = ActivityExecutor.Instance.BuildRuntimeState();
        var cfg = ActivityCatalog.Instance.Config;
        int resolvedNpcId = action.targetNpcId;
        if (resolvedNpcId <= 0 && string.Equals(action.arg2, "TOP_KNOWN_PEER", StringComparison.OrdinalIgnoreCase) && SocialManager.Instance != null)
        {
            resolvedNpcId = SocialManager.Instance.GetTopKnownPeerNpcId();
        }

        // SO-02 maksimal 1x per NPC per hari: pesan kedua tidak berefek (revisi 15 Des; dulu mereset DS, naskah EV-02c & 1202).
        bool isSo02 = string.Equals(code, "SO-02", StringComparison.OrdinalIgnoreCase);
        if (isSo02 && resolvedNpcId > 0 && state.wechatGreetedNpcIdsToday.Contains(resolvedNpcId))
        {
            Debug.Log($"<color=green>[EventActionRunner]</color> APPLY_ACTIVITY SO-02 ke NPC {resolvedNpcId}: sudah disapa hari ini, tanpa efek.");
            return;
        }

        bool isLateClass = string.Equals(action.arg2, "LATE", StringComparison.OrdinalIgnoreCase);
        bool bypassReq = action.bypassReq
            || isLateClass
            || string.Equals(code, "IZ-01", StringComparison.OrdinalIgnoreCase)
            || string.Equals(code, "IZ-03", StringComparison.OrdinalIgnoreCase);

        var choice = new ActivityChoice
        {
            targetNpcId = resolvedNpcId,
            partyNpcIds = action.partyNpcIds != null && action.partyNpcIds.Count > 0
                ? new List<int>(action.partyNpcIds)
                : null,
            bypassReqChecks = bypassReq,
            isLateClass = isLateClass,
            choosePractical = action.choosePractical
        };

        var outcome = ActivityRules.Resolve(def, state, cfg, choice);
        int dPh, dMh, dLang, dEtiq, dTheory, dPractice;
        bool clearsHomesick = false;

        if (outcome.valid)
        {
            dPh = outcome.dPh;
            dMh = outcome.dMh;
            dLang = outcome.dLang;
            dEtiq = outcome.dEtiq;
            dTheory = outcome.dTheory;
            dPractice = outcome.dPractice;
            clearsHomesick = outcome.clearsHomesick;
        }
        else
        {
            // Fallback jika event sudah terjadi walau blok/status sementara menahan Check()
            var cal = CalendarModifiers.For(state.day, cfg);
            dPh = def.deltaPh < 0 ? BalanceConfig.CeilCost(def.deltaPh, cal.phAllMult) : def.deltaPh;
            dMh = def.deltaMh < 0 ? BalanceConfig.CeilCost(def.deltaMh, cal.GetEffectiveMhMult(def.category)) : def.deltaMh;
            if (string.Equals(code, "PU-04", StringComparison.OrdinalIgnoreCase) &&
                (state.GetStatuses(cfg) & StatusFlag.Homesick) != 0)
            {
                dMh = cfg.Pu04HomesickMh;
                clearsHomesick = true;
            }
            dLang = def.deltaLang;
            dEtiq = def.isSocial ? SocialRules.SocialCeGain(def.deltaEtiq, state.globalRumorLevel, cfg) : def.deltaEtiq;
            dTheory = def.acadChoice && action.choosePractical ? 0 : def.deltaTheory;
            dPractice = def.acadChoice && !action.choosePractical ? 0 : def.deltaPractice;
        }

        if (PlayerStats.Instance != null)
        {
            if (clearsHomesick)
            {
                PlayerStats.Instance.homesickSuppressed = true;
            }
            PlayerStats.Instance.ModifyStats(
                dLanguage: dLang,
                dEtiquette: dEtiq,
                dMental: dMh,
                dPhysical: dPh,
                dTheoretical: dTheory,
                dPractical: dPractice
            );
        }

        if (SocialManager.Instance != null)
        {
            if (outcome.valid && outcome.npcDeltas.Count > 0)
            {
                int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
                foreach (var nd in outcome.npcDeltas)
                {
                    SocialManager.Instance.ApplyActivityDelta(nd);
                    if (outcome.isSocialSlot && PromiseManager.Instance != null)
                    {
                        PromiseManager.Instance.FulfillPromisesForNpc(nd.npcId, curDay);
                    }
                }
            }
            else if (action.partyNpcIds != null && action.partyNpcIds.Count > 0)
            {
                foreach (int pid in action.partyNpcIds)
                {
                    SocialManager.Instance.TambahGuanxi(pid, def.deltaGuanxi, 0);
                }
            }
            else if (isSo02 && resolvedNpcId > 0)
            {
                var rel = SocialManager.Instance.relations.Find(x => x.npcId == resolvedNpcId);
                if (rel != null && rel.affectionState >= 0)
                    SocialManager.Instance.ApplyActivityDelta(SocialRules.So02Delta(rel.npcId, rel.daysSinceLastInteract, rel.guanxiScore, def.deltaGuanxi, cfg));
            }
            else if (resolvedNpcId > 0 && def.deltaGuanxi != 0)
            {
                SocialManager.Instance.TambahGuanxi(resolvedNpcId, def.deltaGuanxi, 0);
            }

            // Jalur cadangan tetap berarti pemain datang, jadi janjinya ikut ditepati
            if (!outcome.valid && outcome.isSocialSlot && PromiseManager.Instance != null)
            {
                int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
                if (resolvedNpcId > 0) PromiseManager.Instance.FulfillPromisesForNpc(resolvedNpcId, curDay);
                if (action.partyNpcIds != null)
                    foreach (int pid in action.partyNpcIds) PromiseManager.Instance.FulfillPromisesForNpc(pid, curDay);
            }

            if (outcome.valid && outcome.globalRumorAdd > 0)
            {
                SocialManager.Instance.TambahRumor(outcome.globalRumorAdd);
            }
        }

        if (string.Equals(code, "SO-02", StringComparison.OrdinalIgnoreCase) && resolvedNpcId > 0)
        {
            ActivityExecutor.Instance.MarkWeChatGreetedToday(resolvedNpcId);
            if (FlagManager.Instance != null && resolvedNpcId == 104 && GameManager.Instance != null && GameManager.Instance.currentDay <= 3)
            {
                FlagManager.Instance.SetFlag("d1_3_greeted_edelweiss", 1, "Menyapa Edelweiss via SO-02 pada Hari 1-3");
            }
        }

        if (TelemetryLogger.Instance != null)
        {
            string label = sourceEvent != null ? $"{code} ({sourceEvent.eventTitle})" : $"{code} (Event)";
            TelemetryLogger.Instance.LogActionSnapshot(label, sourceEvent != null ? (int?)sourceEvent.eventId : null);
        }

        Debug.Log($"<color=green>[EventActionRunner]</color> APPLY_ACTIVITY {code}: PH {dPh}, MH {dMh}, LP {dLang}, CE {dEtiq}, AT {dTheory}, AP {dPractice}.");
    }

    /// <summary>
    /// Memeriksa dan mengeksekusi aktivitas paksa (FORCE_ACTIVITY_NEXT_BLOCK) pada blok Siang atau Malam.
    /// Jika undangan sosial terjadwal (SO-*) batal karena Sakit/Burnout/terkunci, batalkan tanpa penalti dan putar node batal.
    /// </summary>
    public static bool TryExecutePendingForcedActivity()
    {
        if (FlagManager.Instance == null || ActivityExecutor.Instance == null || GameManager.Instance == null)
            return false;

        TimeBlock tb = GameManager.Instance.currentTimeBlock;
        if (tb != TimeBlock.Pagi && tb != TimeBlock.Siang && tb != TimeBlock.Malam)
            return false;

        if (!TryFindRunnableForcedActivity(FlagManager.Instance.GetAllFlags(),
                c => ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Get(c) : null,
                tb.ToString(), GameManager.Instance.IsWorkday(),
                out string pendingFlagName, out string pendingCode, out int companionId))
            return false;

        var def = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Get(pendingCode) : null;
        int cancelNodeId = FlagManager.Instance.GetFlag(FORCED_CANCEL_NODE_FLAG, 0);

        StatusFlag st = PlayerStats.Instance != null ? PlayerStats.Instance.GetActiveStatuses() : StatusFlag.None;
        bool isUr = pendingCode.StartsWith("UR-", StringComparison.OrdinalIgnoreCase);

        if (isUr)
        {
            if ((st & StatusFlag.Burnout) != 0) return false;
        }
        else
        {
            BalanceConfig cfg = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config : BalanceConfig.CreateDefaults();
            SimState simState = ActivityExecutor.Instance.BuildRuntimeState();
            ActivityAvailability avail = def != null ? ActivityRules.Check(def, simState, cfg, companionId) : ActivityAvailability.Ok();
            if ((st & StatusFlag.Sick) != 0 || (st & StatusFlag.Burnout) != 0 || !avail.isAvailable)
            {
                ClearForcedActivityFlags(pendingFlagName, $"Aktivitas paksa {pendingCode} batal tanpa penalti");
                if (cancelNodeId > 0 && DialogueManager.Instance != null)
                {
                    DialogueManager.Instance.StartDialogue(cancelNodeId);
                    return true;
                }
                return false;
            }
        }

        ClearForcedActivityFlags(pendingFlagName, $"Aktivitas paksa {pendingCode} dieksekusi");

        Debug.Log($"<color=yellow>[EventActionRunner]</color> Menjalankan aktivitas paksa {tb}: <b>{pendingCode}</b> (pendamping: {companionId}).");
        var choice = new ActivityChoice
        {
            targetNpcId = isUr ? 0 : companionId,
            companionNpcId = isUr ? companionId : 0,
            forceSuccess = isUr
        };
        // Ajakan yang diterima dicatat sebagai janji saat dijalani, lalu ditepati oleh aktivitasnya.
        // Ajakan yang batal (Sakit/Burnout) tidak pernah sampai ke sini, jadi tetap tanpa penalti.
        if (!isUr && companionId > 0 && PromiseManager.Instance != null)
        {
            PromiseManager.Instance.CreatePromise(companionId, GameManager.Instance.currentDay);
        }
        return ActivityExecutor.Instance.TryExecute(pendingCode, choice: choice, advanceTime: true);
    }

    /// <summary>
    /// Aktivitas paksa pertama yang bisa jalan di blok ini. Yang belum bisa jalan dilewati, supaya UR-01 yang
    /// tertunda ke siang tidak menahan ajakan malam yang sudah diterima.
    /// </summary>
    public static bool TryFindRunnableForcedActivity(IEnumerable<KeyValuePair<string, int>> flags, Func<string, ActivityDefinition> getDef,
        string block, bool isWorkday, out string flagName, out string code, out int companionId)
    {
        flagName = code = null;
        companionId = 0;
        int legacyCompanion = 0; // simpanan lama: nilai flag selalu 1, pendamping di flag terpisah
        foreach (var kv in flags)
        {
            if (string.Equals(kv.Key, FORCED_COMPANION_FLAG, StringComparison.OrdinalIgnoreCase)) legacyCompanion = kv.Value;
            if (flagName != null || kv.Value < 1
                || !kv.Key.StartsWith(FORCED_ACTIVITY_FLAG_PREFIX, StringComparison.OrdinalIgnoreCase)
                || string.Equals(kv.Key, FORCED_COMPANION_FLAG, StringComparison.OrdinalIgnoreCase)
                || string.Equals(kv.Key, FORCED_CANCEL_NODE_FLAG, StringComparison.OrdinalIgnoreCase)) continue;

            string c = kv.Key.Substring(FORCED_ACTIVITY_FLAG_PREFIX.Length).Trim().ToUpperInvariant();
            var def = getDef(c);
            if (def != null && !def.IsBlockAllowed(block)) continue;
            if (def != null && !isWorkday && string.Equals(def.dayType, "Workday", StringComparison.OrdinalIgnoreCase)) continue;
            flagName = kv.Key;
            code = c;
            companionId = kv.Value;
        }
        if (companionId == 1) companionId = legacyCompanion;
        return flagName != null;
    }

    private static void ClearForcedActivityFlags(string pendingFlagName, string reason)
    {
        if (FlagManager.Instance == null) return;
        FlagManager.Instance.SetFlag(pendingFlagName, 0, reason);
        FlagManager.Instance.SetFlag(FORCED_COMPANION_FLAG, 0, "Reset pendamping aktivitas paksa");
        // Hanya ajakan (SO-*) yang punya node batal; tugas UR-* tidak boleh menghapus milik ajakan yang masih menunggu
        if (pendingFlagName.IndexOf("SO-", StringComparison.OrdinalIgnoreCase) >= 0)
            FlagManager.Instance.SetFlag(FORCED_CANCEL_NODE_FLAG, 0, "Reset node batal aktivitas paksa");
    }

    /// <summary>
    /// Memutar dialog tertunda (DEFER_DIALOGUE_NEXT_BLOCK) setelah transisi blok jika tidak ada event/aktivitas paksa yang lebih dulu berjalan.
    /// </summary>
    public static bool TryExecutePendingDeferredDialogue()
    {
        if (FlagManager.Instance == null || DialogueManager.Instance == null) return false;
        int deferNodeId = FlagManager.Instance.GetFlag(DEFERRED_DIALOGUE_FLAG, 0);
        if (deferNodeId <= 0) return false;

        FlagManager.Instance.SetFlag(DEFERRED_DIALOGUE_FLAG, 0, $"Dialog tertunda {deferNodeId} dijalankan");
        DialogueManager.Instance.StartDialogue(deferNodeId);
        return true;
    }

    /// <summary>
    /// Menyelaraskan flag badge kalender HUD (mis. mematikan hud_badge_UTS setelah minggu UTS berakhir).
    /// </summary>
    public static void SyncCalendarHudBadgesForDay(int currentDay, BalanceConfig cfg = null)
    {
        if (FlagManager.Instance == null) return;
        if (cfg == null) cfg = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config : BalanceConfig.CreateDefaults();

        if (currentDay > cfg.CalUtsEnd && FlagManager.Instance.GetFlag(HUD_BADGE_FLAG_PREFIX + "UTS", 0) >= 1)
        {
            FlagManager.Instance.SetFlag(HUD_BADGE_FLAG_PREFIX + "UTS", 0, $"Minggu UTS berakhir pada Hari {currentDay}");
        }
    }

    /// <summary>
    /// Mengembalikan label badge HUD aktif yang dipasang lewat aksi HUD_STATUS:&lt;kode&gt;:on/off.
    /// </summary>
    public static List<string> GetActiveHudStatusBadges()
    {
        var badges = new List<string>();
        if (FlagManager.Instance == null) return badges;

        foreach (var kv in FlagManager.Instance.GetAllFlags())
        {
            if (kv.Value < 1 || !kv.Key.StartsWith(HUD_BADGE_FLAG_PREFIX, StringComparison.OrdinalIgnoreCase))
                continue;

            string code = kv.Key.Substring(HUD_BADGE_FLAG_PREFIX.Length).Trim();
            if (string.IsNullOrEmpty(code)) continue;
            badges.Add(HudBadgeLabels.TryGetValue(code, out string label) ? label : code);
        }
        badges.Sort(StringComparer.Ordinal);
        return badges;
    }
}
