using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace Tokimemo.Simulation
{
    public enum SurveyArchetype
    {
        Balanced,
        PureAcademic,
        PureSocial,
        Penyendiri
    }

    public struct SimDailySnapshot
    {
        public string archetype;
        public int day;
        public string dayName;
        public int ph;
        public int mh;
        public int lp;
        public int ce;
        public int at;
        public int ap;
        public int appLiteracy;
        public float avgGuanxi;
        public int maxLoneliness;
        public int globalRumorLevel;
        public bool isBurnedOut;
        public string activeStatuses;
        public string calendarModifiers;
        public string actionsSummary;
        public int gx101;
        public int gx102;
        public int gx103;
        public int gx104;
        public int ln101, ln102, ln103, ln104;
        public int rc101, rc102, rc103, rc104;
    }

    public enum DiagnosticProfileKind
    {
        Default = 0,
        CasualBalanced = 1,
        FocusOneNpc = 2
    }

    public sealed class SimDiagnosticProfile
    {
        public DiagnosticProfileKind kind = DiagnosticProfileKind.Default;
        public int focusNpcId = 104;
        public string label;

        public static SimDiagnosticProfile CasualBalanced() => new SimDiagnosticProfile
        {
            kind = DiagnosticProfileKind.CasualBalanced,
            label = "CasualBalanced"
        };

        public static SimDiagnosticProfile FocusOneNpc(int npcId, string name = null) => new SimDiagnosticProfile
        {
            kind = DiagnosticProfileKind.FocusOneNpc,
            focusNpcId = npcId,
            label = string.IsNullOrEmpty(name) ? $"FocusNpc_{npcId}" : $"FocusNpc_{npcId}_{name}"
        };
    }

    public class SimRunReport
    {
        public SurveyArchetype archetype;
        public string profileLabel;
        public List<SimDailySnapshot> dailyRecords = new List<SimDailySnapshot>();

        // Metrik evaluasi 60 hari (05_BALANCING_DAN_VERIFIKASI.md)
        public int burnoutCount;
        public int burnoutFromMhCount;
        public int burnoutFromPhCount;
        public int brainFogDays;
        public int brainFogInArrivalOrExamDays;
        public int sickCount;
        public bool utsPassed;
        public int utsDay30At;
        public int utsDay30Ap;
        public int utsPassTheoryThreshold;
        public int utsPassPracticeThreshold;
        public int day60Lp;
        public string day60HskTier;
        public int day60At;
        public int day60Ap;
        public float day60AvgGuanxi;
        public int day60NpcsLonelinessGe75;
        public int peakLoneliness;
        public int maxGlobalRumorLevel;
        public bool ur01SucceededBeforeDay7;
        public int ur01CompletedDay;
        public int ur01LatePenaltyCount;
        public int maxConsecutiveSoftlockDays;

        public int[] finalGuanxi = new int[4];
        public int[] finalLoneliness = new int[4];
        public string[] npcNames = new string[4];

        // Metrik Ending E1 (G >= 2 dengan Guanxi >= 50 pada Hari 60)
        public int day60NpcCountGxGe50;
        public int day60PeerCountGxGe50;
        public bool meetsEndingE1;
        public bool meetsEndingE1PeersOnly;

        // Aturan sosial revisi 15 Des 2026
        public int[] firstDayRumorLevel = new int[4];   // indeks 1..3: hari pertama level itu tercapai (0 = tidak pernah)
        public int rumorExplosionDay;
        public bool uasPassed;                           // AK-06 akhir, dievaluasi awal Hari 60
        public int uasAt;
        public int uasAp;
        public string provisionalEndingCode;             // Tabel 3.11 di awal Hari 58
        public string endingCode;                        // Tabel 3.11 final Hari 60
        public int endingG;
        public int endingJ;
        public int endingR;

        public List<SimEventLogRecord> eventLog = new List<SimEventLogRecord>();
        public Dictionary<string, int> finalFlags = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        public SimState finalState;                      // state setelah hari terakhir, sebelum penalti ringkasan Hari 60

        public SimDailySnapshot? GetSnapshotForDay(int day)
        {
            for (int i = 0; i < dailyRecords.Count; i++)
            {
                if (dailyRecords[i].day == day) return dailyRecords[i];
            }
            return null;
        }
    }

    /// <summary>
    /// Simulator 60 hari deterministik murni C# yang memakai ActivityRules, StatusEffects,
    /// CalendarModifiers, SimEventRunner, dan BalanceConfig yang SAMA PERSIS dengan gameplay runtime.
    /// </summary>
    public static class HeadlessSimulationRunner
    {
        public static Func<SimEventDataset> DefaultEventDatasetProvider;
        private static readonly string[] DayNames = { "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu", "Minggu" };

        public static SimRunReport Run60Days(
            SurveyArchetype archetype,
            Dictionary<string, ActivityDefinition> catalog,
            BalanceConfig cfg,
            int totalDays = 60,
            SimEventDataset eventDataset = null,
            SimDiagnosticProfile diagnosticProfile = null)
        {
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();
            if (catalog == null) catalog = ActivityDefinition.CreateDefaultV1Catalog();
            if (eventDataset == null && DefaultEventDatasetProvider != null)
            {
                eventDataset = DefaultEventDatasetProvider();
            }

            bool isCasual = diagnosticProfile != null && diagnosticProfile.kind == DiagnosticProfileKind.CasualBalanced;
            bool isFocus = diagnosticProfile != null && diagnosticProfile.kind == DiagnosticProfileKind.FocusOneNpc;
            int focusNpcId = isFocus ? diagnosticProfile.focusNpcId : 0;

            SimState state = SimState.CreateNewGame(cfg);
            SimEventRuntime rt = eventDataset != null
                ? new SimEventRuntime
                {
                    state = state,
                    catalog = catalog,
                    cfg = cfg,
                    dataset = eventDataset,
                    policy = new SimEventPolicy { archetype = archetype }
                }
                : null;

            var report = new SimRunReport
            {
                archetype = archetype,
                profileLabel = (diagnosticProfile != null && !string.IsNullOrEmpty(diagnosticProfile.label))
                    ? diagnosticProfile.label
                    : archetype.ToString(),
                utsPassTheoryThreshold = cfg.PassTheory,
                utsPassPracticeThreshold = cfg.PassPractice
            };

            int freeWorkdaySlotCounter = 0;
            int pureSocialNightToggle = 0;
            int consecutiveNoActionDays = 0;
            bool ev01cTriggered = false;
            bool currentlySick = (state.GetStatuses(cfg) & StatusFlag.Sick) != 0;

            void TrackSickTransition()
            {
                bool nowSick = (state.GetStatuses(cfg) & StatusFlag.Sick) != 0;
                if (!currentlySick && nowSick)
                {
                    report.sickCount++;
                }
                currentlySick = nowSick;
            }

            for (int day = 1; day <= totalDays; day++)
            {
                state.day = day;
                state.timeBlock = SimTimeBlock.Pagi;
                var actionsToday = new List<string>();
                bool sleptEarlyToday = false;
                bool hadBurnoutToday = false;
                bool hadBrainFogToday = false;
                int actionsExecutedToday = 0;

                void CheckStatusOnsetEvents(StatusFlag prevSt, StatusFlag nowSt)
                {
                    if (rt == null) return;
                    StatusFlag newlyAdded = nowSt & ~prevSt;
                    if (newlyAdded == StatusFlag.None) return;

                    StatusFlag[] ordered =
                    {
                        StatusFlag.Burnout,
                        StatusFlag.Sick,
                        StatusFlag.Homesick,
                        StatusFlag.BrainFog,
                        StatusFlag.Withdrawn
                    };
                    for (int si = 0; si < ordered.Length; si++)
                    {
                        if ((newlyAdded & ordered[si]) != 0)
                        {
                            FireEvents(EventTriggerPoint.STATUS_ONSET, ordered[si].ToString());
                        }
                    }
                }

                void FireEvents(EventTriggerPoint tp, string param = null, StatusFlag onset = StatusFlag.None)
                {
                    if (rt == null) return;
                    bool prevBo = state.isBurnedOut;
                    bool hadLateBefore = rt.flags.TryGetValue("residence_late", out int lv) && lv >= 1;

                    var checks = new List<(EventTriggerPoint tp, string param)> { (tp, param) };
                    if (onset != StatusFlag.None) checks.Add((EventTriggerPoint.STATUS_ONSET, EventTriggerMatcher.FormatStatusFlagsParam(onset)));
                    var fired = SimEventRunner.TryTriggerMulti(rt, checks, tp);
                    for (int fi = 0; fi < fired.Count; fi++)
                    {
                        if (fired[fi].mode == EventLogMode.FULL)
                        {
                            actionsToday.Add($"EVT-{fired[fi].eventId}");
                        }
                    }

                    if (!prevBo && state.isBurnedOut)
                    {
                        hadBurnoutToday = true;
                        report.burnoutCount++;
                        if (state.mh <= 0) report.burnoutFromMhCount++;
                        if (state.ph <= 0) report.burnoutFromPhCount++;
                    }
                    TrackSickTransition();

                    if (!hadLateBefore && rt.flags.TryGetValue("residence_late", out int lvAfter) && lvAfter >= 1)
                    {
                        report.ur01LatePenaltyCount++;
                    }
                }

                bool TryConsumePendingDeferredDialogue()
                {
                    if (rt == null || state.deferredDialogueNodeId <= 0) return false;
                    int dNode = state.deferredDialogueNodeId;
                    state.deferredDialogueNodeId = 0;
                    SimEventRunner.TraverseDialogue(1410, dNode, rt, null);
                    return true;
                }

                // Helper lokal mengeksekusi 1 aktivitas via ActivityRules
                bool DoAct(string code, ActivityChoice ch = null)
                {
                    if (!catalog.TryGetValue(code, out var def)) return false;
                    StatusFlag preActStatuses = state.GetStatuses(cfg);
                    string lockedRuleBeforeExec = ActivityRules.GetActiveLockedSlotRule(state, cfg);
                    var outc = ActivityRules.Resolve(def, state, cfg, ch);
                    if (!outc.valid) return false;

                    bool prevBurnout = state.isBurnedOut;
                    ActivityRules.ApplyOutcome(state, outc, cfg);
                    actionsToday.Add(outc.succeeded ? code : $"{code}(FAIL)");
                    actionsExecutedToday++;

                    if (rt != null)
                    {
                        SimEventRunner.TryRecordMs4QualifyingBlock(rt, code, lockedRuleBeforeExec, ch != null && ch.choosePractical);
                        SimEventRunner.TryFulfillMs5WrittenPromise(rt, code);
                    }

                    if (!prevBurnout && state.isBurnedOut)
                    {
                        hadBurnoutToday = true;
                        report.burnoutCount++;
                        if (state.mh <= 0) report.burnoutFromMhCount++;
                        if (state.ph <= 0) report.burnoutFromPhCount++;
                    }
                    TrackSickTransition();
                    if (outc.marksUr01Done)
                    {
                        if (report.ur01CompletedDay == 0) report.ur01CompletedDay = day;
                        if (day <= cfg.AdminDeadlineDay) report.ur01SucceededBeforeDay7 = true;
                        if (rt != null)
                        {
                            rt.flags["ur01_admin_done"] = 1;
                            rt.flags["card_due_day"] = state.cardDueDay;
                        }
                    }
                    if (outc.marksCardCollected && rt != null)
                    {
                        rt.flags["card_collected"] = 1;
                        rt.flags["card_overdue"] = 0;
                    }
                    if (outc.endsDay)
                    {
                        sleptEarlyToday = true;
                    }

                    if (rt != null)
                    {
                        StatusFlag postActStatuses = state.GetStatuses(cfg);
                        // Satu titik cek untuk aktivitas + status baru, sama dengan EventManager.EndActivityScopeAndTriggerAfterActivity
                        FireEvents(EventTriggerPoint.AFTER_ACTIVITY, $"{code}:{(outc.succeeded ? "OK" : "FAIL")}", postActStatuses & ~preActStatuses);
                    }
                    return true;
                }

                bool TryRunForcedActivityForCurrentBlock()
                {
                    if (string.IsNullOrEmpty(state.forcedActivityCode)) return false;
                    if (!catalog.TryGetValue(state.forcedActivityCode, out var forcedDef)) return false;
                    if (!forcedDef.IsBlockAllowed(state.BlockName)) return false;
                    if (string.Equals(forcedDef.dayType, "Workday", StringComparison.OrdinalIgnoreCase) && !state.IsWorkday)
                        return false;

                    bool isUr = state.forcedActivityCode.StartsWith("UR-", StringComparison.OrdinalIgnoreCase);
                    StatusFlag curSt = state.GetStatuses(cfg);

                    if (isUr)
                    {
                        if ((curSt & StatusFlag.Burnout) != 0) return false;
                    }
                    else
                    {
                        var avail = ActivityRules.Check(forcedDef, state, cfg, state.forcedNextBlockNpcId);
                        if ((curSt & StatusFlag.Sick) != 0 || (curSt & StatusFlag.Burnout) != 0 || !avail.isAvailable)
                        {
                            int cancelNode = state.forcedActivityCancelNodeId;
                            state.forcedActivityCode = "";
                            state.forcedNextBlockNpcId = 0;
                            state.forcedActivityCancelNodeId = 0;
                            if (rt != null && cancelNode > 0)
                            {
                                SimEventRunner.TraverseDialogue(0, cancelNode, rt, null);
                            }
                            return cancelNode > 0;
                        }
                    }

                    string forcedCode = state.forcedActivityCode;
                    int npcArg = state.forcedNextBlockNpcId;
                    state.forcedActivityCode = "";
                    state.forcedNextBlockNpcId = 0;
                    state.forcedActivityCancelNodeId = 0;
                    if (forcedCode == "UR-01") state.forcedUr01Pending = false;
                    // Sama dengan EventActionRunner.TryExecutePendingForcedActivity: ajakan yang dijalani = janji yang ditepati
                    if (!isUr && npcArg > 0) SimEventRunner.AddOrRenewPromise(state, npcArg, cfg);

                    return DoAct(forcedCode, new ActivityChoice
                    {
                        targetNpcId = isUr ? 0 : npcArg,
                        companionNpcId = isUr ? npcArg : 0,
                        forceSuccess = isUr
                    });
                }

                // Sinkronisasi flag pagi (kadaluwarsa badge UTS & jendela overdue EV-01d)
                if (rt != null)
                {
                    rt.consumedSlotByEventAction = false;
                    if (day > cfg.CalUtsEnd && rt.flags.TryGetValue("hud_badge_UTS", out int utsFlag) && utsFlag >= 1)
                    {
                        rt.flags["hud_badge_UTS"] = 0;
                        state.activeHudBadges.Remove("UTS");
                    }
                    if (state.ur01Completed && !state.cardCollected && state.cardDueDay > 0 && state.IsWorkday)
                    {
                        int overdueDay = ActivityRules.ComputeCardOverdueDay(state.cardDueDay);
                        if (day >= overdueDay)
                        {
                            rt.flags["card_overdue"] = 1;
                        }
                    }
                }

                // Ending Tabel 3.11: sementara di awal ST-MS5A (Hari 58), UAS dan ending final di awal Hari 60 (ST-MS5B)
                if (day == Ms5Rules.PRESENTATION_DAY)
                {
                    bool uasForecast = EndingRules.IsUasPassed(state.at, state.ap, cfg);
                    report.provisionalEndingCode = EndingRules.Select(BuildEndingInputs(state, uasForecast, cfg), cfg);
                }
                if (day == 60)
                {
                    report.uasAt = state.at;
                    report.uasAp = state.ap;
                    report.uasPassed = EndingRules.IsUasPassed(state.at, state.ap, cfg);
                    var ei = BuildEndingInputs(state, report.uasPassed, cfg);
                    report.endingG = ei.g;
                    report.endingJ = ei.j;
                    report.endingR = ei.r;
                    report.endingCode = EndingRules.Select(ei, cfg);
                }

                // Evaluasi status awal hari (sebelum Pagi)
                StatusFlag morningStatuses = state.GetStatuses(cfg);
                if ((morningStatuses & StatusFlag.BrainFog) != 0) hadBrainFogToday = true;
                TrackSickTransition();

                // Aksi cepat harian: SO-02 (Balanced & PureSocial -> 1 NPC per hari; PureAcademic & Penyendiri -> 0;
                // CasualBalanced & FocusOneNpc -> hanya 2x/minggu: Senin & Kamis)
                bool allowQuickGreetToday = true;
                if (isCasual || isFocus)
                {
                    int dowQuick = state.DayOfWeekIndex;
                    allowQuickGreetToday = (dowQuick == 0 || dowQuick == 3);
                }

                if (allowQuickGreetToday &&
                    (archetype == SurveyArchetype.Balanced || archetype == SurveyArchetype.PureSocial) &&
                    (morningStatuses & StatusFlag.Burnout) == 0)
                {
                    int greetNpc = isFocus
                        ? PickFocusedWeChatTarget(state, focusNpcId)
                        : PickWeChatTarget(state, day, archetype);
                    if (greetNpc > 0)
                    {
                        var ch = new ActivityChoice
                        {
                            targetNpcId = greetNpc,
                            weChatChoices = WeChatMessageChoices.PoliteDefault
                        };
                        // SO-02 bisa dijalankan di Siang agar tidak bentrok lock workday_pagi
                        SimTimeBlock savedBlock = state.timeBlock;
                        state.timeBlock = SimTimeBlock.Siang;
                        DoAct("SO-02", ch);
                        state.timeBlock = savedBlock;
                    }
                }

                // =========================================================
                // BLOK 1: PAGI
                // =========================================================
                state.timeBlock = SimTimeBlock.Pagi;
                bool pagiConsumedByEvent = false;

                if (rt != null)
                {
                    rt.consumedSlotByEventAction = false;
                    FireEvents(EventTriggerPoint.BLOCK_START);
                    pagiConsumedByEvent = rt.consumedSlotByEventAction || state.timeBlock != SimTimeBlock.Pagi;
                    if (pagiConsumedByEvent)
                    {
                        rt.consumedSlotByEventAction = false;
                        actionsExecutedToday++;
                    }
                }
                else if (!ev01cTriggered && ActivityRules.ShouldForceAdmin(state, cfg))
                {
                    // EV-01c fallback saat simulasi dijalankan tanpa dataset event
                    ev01cTriggered = true;
                    state.forcedUr01Pending = true;
                    report.ur01LatePenaltyCount++;
                    var xiang = state.FindRelation(ActivityRules.LECTURER_NPC_ID);
                    if (xiang != null)
                    {
                        xiang.guanxiScore = Math.Max(0, Math.Min(100, xiang.guanxiScore + cfg.AdminLateGxPenalty));
                        ActivityRules.UpdateAffectionState(xiang);
                    }
                    bool prevBo = state.isBurnedOut;
                    ActivityRules.ApplyStatsDelta(state, dMh: cfg.AdminLateMhPenalty);
                    if (!prevBo && state.isBurnedOut)
                    {
                        hadBurnoutToday = true;
                        report.burnoutCount++;
                        if (state.mh <= 0) report.burnoutFromMhCount++;
                        if (state.ph <= 0) report.burnoutFromPhCount++;
                    }
                    actionsToday.Add("EV-01c");
                }

                if (!pagiConsumedByEvent && state.timeBlock == SimTimeBlock.Pagi)
                {
                    if (TryRunForcedActivityForCurrentBlock())
                    {
                        // Aktivitas paksa Pagi dijalankan
                    }
                    else if (state.isBurnedOut)
                    {
                        DoAct("PU-01");
                    }
                    else if (state.IsWorkday)
                    {
                        if ((state.GetStatuses(cfg) & StatusFlag.Sick) != 0)
                        {
                            // Saat Sakit Pagi hari kerja: IZ-01 (Balanced, PureAcademic, Penyendiri) atau IZ-03 (PureSocial)
                            if (archetype == SurveyArchetype.PureSocial)
                            {
                                DoAct("IZ-03");
                            }
                            else
                            {
                                DoAct("IZ-01", new ActivityChoice { targetNpcId = 101, weChatChoices = WeChatMessageChoices.PoliteDefault });
                            }
                        }
                        else
                        {
                            DoAct("AK-01");
                        }
                    }
                    else
                    {
                        // Akhir Pekan / Libur Nasional Pagi (Sabtu = 5, Minggu = 6, Libur Nasional Hari Kerja < 5)
                        bool isSaturday = state.DayOfWeekIndex == 5;
                        bool isNationalHoliday = state.DayOfWeekIndex < 5;
                        switch (archetype)
                        {
                            case SurveyArchetype.Balanced:
                                if (isFocus)
                                {
                                    // FocusOneNpc tidak memakai SO-07 party semua peer
                                    DoAct("PU-03");
                                }
                                else if (isCasual)
                                {
                                    // CasualBalanced: SO-07 hanya 2 minggu sekali (Sabtu minggu ganjil)
                                    bool isOddWeek = (((day - 1) / 7) % 2) == 0;
                                    if (isSaturday && isOddWeek)
                                        DoAct("SO-07", new ActivityChoice { partyNpcIds = null });
                                    else
                                        DoAct("PU-03");
                                }
                                else if (isSaturday)
                                {
                                    // Sabtu: SO-07 (2 slot: Pagi + Siang) untuk semua peer yang sudah dikenal
                                    DoAct("SO-07", new ActivityChoice { partyNpcIds = null });
                                }
                                else
                                {
                                    // Minggu / Libur Nasional Pagi: PU-03
                                    DoAct("PU-03");
                                }
                                break;

                            case SurveyArchetype.PureAcademic:
                                DoAct("AK-05");
                                break;

                            case SurveyArchetype.PureSocial:
                                if (isSaturday || isNationalHoliday)
                                {
                                    DoAct("SO-07", new ActivityChoice { partyNpcIds = null });
                                }
                                else
                                {
                                    // Minggu Pagi: SO-03 selama stok > 0, bila habis -> SO-07 (atau PU-03 bila tidak tersedia)
                                    int target = PickSocialTarget(state);
                                    if (!DoAct("SO-03", new ActivityChoice { targetNpcId = target }))
                                    {
                                        if (!DoAct("SO-07", new ActivityChoice { partyNpcIds = null }))
                                            DoAct("PU-03");
                                    }
                                }
                                break;

                            case SurveyArchetype.Penyendiri:
                                // Sabtu/Minggu: PU-03; Libur Nasional: lembur lab AK-05 bila kondisi aman, selainnya PU-03
                                if (isNationalHoliday && state.ph >= 45 && state.mh >= 30)
                                    DoAct("AK-05");
                                else
                                    DoAct("PU-03");
                                break;
                        }
                    }
                }

                // =========================================================
                // EVALUASI TENGAH SEMESTER (HARI 30 — setelah Pagi / sebelum Siang)
                // =========================================================
                if (day == 30)
                {
                    bool prevBurnoutUts = state.isBurnedOut;
                    ApplyMidtermEvaluation(state, catalog, cfg, report);
                    if (!prevBurnoutUts && state.isBurnedOut)
                    {
                        hadBurnoutToday = true;
                        report.burnoutCount++;
                        if (state.mh <= 0) report.burnoutFromMhCount++;
                        if (state.ph <= 0) report.burnoutFromPhCount++;
                    }
                    TrackSickTransition();
                }

                // Cek apakah SO-07 memakai blok Siang juga (2 slot) atau ADVANCE_TO:Malam sudah melompati Siang
                bool siangConsumedByOuting = actionsToday.Any(a => a.StartsWith("SO-07"));
                bool advancedToNightAtPagi = state.timeBlock == SimTimeBlock.Malam;

                // =========================================================
                // BLOK 2: SIANG
                // =========================================================
                bool malamConsumedBySiangEvent = false;
                if (!sleptEarlyToday && !siangConsumedByOuting && !advancedToNightAtPagi)
                {
                    state.timeBlock = SimTimeBlock.Siang;
                    bool siangConsumedByEvent = false;
                    if (rt != null)
                    {
                        rt.consumedSlotByEventAction = false;
                        rt.consumedEveningByEventAction = false;
                        FireEvents(EventTriggerPoint.BLOCK_START);
                        TryConsumePendingDeferredDialogue();
                        malamConsumedBySiangEvent = rt.consumedEveningByEventAction;
                        siangConsumedByEvent = rt.consumedSlotByEventAction || state.timeBlock != SimTimeBlock.Siang;
                        if (siangConsumedByEvent)
                        {
                            rt.consumedSlotByEventAction = false;
                            rt.consumedEveningByEventAction = false;
                            actionsExecutedToday++;
                            // Slot bebas yang dipakai event tetap memajukan rotasi mingguan, sama seperti aktivitas paksa
                            if (state.IsWorkday && !state.IsTuesdayOrThursday) freeWorkdaySlotCounter++;
                        }
                        if (malamConsumedBySiangEvent)
                        {
                            actionsExecutedToday++;
                        }
                    }

                    if (!siangConsumedByEvent && state.timeBlock == SimTimeBlock.Siang)
                    {
                        if (TryRunForcedActivityForCurrentBlock())
                        {
                            if (!state.IsTuesdayOrThursday) freeWorkdaySlotCounter++;
                        }
                        else if (state.isBurnedOut)
                        {
                            DoAct("PU-01");
                        }
                        else if (state.IsWorkday && state.forcedUr01Pending && !state.ur01Completed)
                        {
                            // EV-01c fallback saat simulasi tanpa eventDataset
                            if (DoAct("UR-01", new ActivityChoice { companionNpcId = ActivityRules.LECTURER_NPC_ID, forceSuccess = true }))
                            {
                                state.forcedUr01Pending = false;
                                if (!state.IsTuesdayOrThursday) freeWorkdaySlotCounter++;
                            }
                        }
                        else if (state.IsWorkday && state.IsTuesdayOrThursday)
                        {
                            // Siang Selasa & Kamis terkunci ke AK-02 (jadwal lab)
                            DoAct("AK-02");
                        }
                        else if (state.IsWorkday)
                        {
                            // Siang hari kerja bebas (Senin, Rabu, Jumat)
                            switch (archetype)
                            {
                                case SurveyArchetype.Balanced:
                                    ExecuteBalancedFreeWorkdaySiang(state, cfg, day, ref freeWorkdaySlotCounter, DoAct, diagnosticProfile);
                                    break;

                                case SurveyArchetype.PureAcademic:
                                    DoAct("AK-03", new ActivityChoice { choosePractical = state.ms4ProjectPromiseActive || state.ap < state.at });
                                    break;

                                case SurveyArchetype.PureSocial:
                                    // Coba UR-01 sebelum hari 7 begitu ada pendamping GX >= 30, dan UR-06 saat kartu siap
                                    int comp = FindValidCompanion(state, cfg);
                                    if (!state.ur01Completed && day <= cfg.AdminDeadlineDay && comp > 0)
                                    {
                                        DoAct("UR-01", new ActivityChoice { companionNpcId = comp });
                                    }
                                    else if (state.ur01Completed && !state.cardCollected && state.cardDueDay > 0 && day >= state.cardDueDay)
                                    {
                                        DoAct("UR-06");
                                    }
                                    else
                                    {
                                        int target = PickSocialTarget(state);
                                        if (!DoAct("SO-01", new ActivityChoice { targetNpcId = target }))
                                            DoAct("PU-02");
                                    }
                                    break;

                                case SurveyArchetype.Penyendiri:
                                    // Seperti Balanced tapi tanpa aktivitas sosial -> UR-05 hari 1-4, lalu AK-03 / PU-02 (dan PU-02 bila MH kritis <= 15)
                                    if (day <= 4 && state.GetNextUnlearnedApp() != null)
                                    {
                                        DoAct("UR-05");
                                    }
                                    else if (freeWorkdaySlotCounter % 3 == 0 || state.mh <= 15)
                                    {
                                        DoAct("PU-02");
                                    }
                                    else
                                    {
                                        DoAct("AK-03", new ActivityChoice { choosePractical = state.ms4ProjectPromiseActive || state.ap <= state.at + 2 });
                                    }
                                    freeWorkdaySlotCounter++;
                                    break;
                            }
                        }
                        else
                        {
                            // Akhir Pekan / Libur Nasional Siang (jika tidak terpakai SO-07)
                            bool isNationalHoliday = state.DayOfWeekIndex < 5;
                            switch (archetype)
                            {
                                case SurveyArchetype.Balanced:
                                    if (isFocus && state.DayOfWeekIndex == 5)
                                    {
                                        // FocusOneNpc Sabtu Siang: SO-01 ke target bila dikenal & hadir, selainnya AK-03
                                        if (CanInteractInPerson(state, focusNpcId) && DoAct("SO-01", new ActivityChoice { targetNpcId = focusNpcId }))
                                            break;
                                        DoAct("AK-03", new ActivityChoice { choosePractical = state.ap < state.at });
                                    }
                                    else if (isNationalHoliday) DoAct("PU-03");
                                    else DoAct("AK-04");
                                    break;
                                case SurveyArchetype.PureAcademic:
                                    DoAct("AK-03", new ActivityChoice { choosePractical = state.ms4ProjectPromiseActive || state.ap < state.at });
                                    break;
                                case SurveyArchetype.PureSocial:
                                    int target = PickSocialTarget(state);
                                    if (!DoAct("SO-01", new ActivityChoice { targetNpcId = target }))
                                        DoAct("PU-03");
                                    break;
                                case SurveyArchetype.Penyendiri:
                                    // Sabtu: PU-03; Minggu: AK-04; Libur Nasional: AK-03 jika fisik/mental cukup, selainnya PU-03
                                    if (state.DayOfWeekIndex == 5)
                                        DoAct("PU-03");
                                    else if (isNationalHoliday)
                                    {
                                        if (state.ph >= 35 && state.mh >= 25)
                                            DoAct("AK-03", new ActivityChoice { choosePractical = state.ap <= state.at + 2 });
                                        else
                                            DoAct("PU-03");
                                    }
                                    else
                                        DoAct("AK-04");
                                    break;
                            }
                        }
                    }
                }

                // =========================================================
                // BLOK 3: MALAM
                // =========================================================
                if (!sleptEarlyToday && !malamConsumedBySiangEvent)
                {
                    state.timeBlock = SimTimeBlock.Malam;

                    // Event 104 fallback saat simulasi dijalankan tanpa dataset event
                    if (rt == null && day >= 4 && !state.isBurnedOut)
                    {
                        var ym = state.FindRelation(103);
                        if (ym != null && ym.affectionState < 0)
                        {
                            ym.guanxiScore = 10;
                            ym.lonelinessMeter = 0;
                            ym.daysSinceLastInteract = 0;
                            ym.affectionState = 0;
                        }
                    }

                    bool malamConsumedByEvent = false;
                    if (rt != null)
                    {
                        rt.consumedSlotByEventAction = false;
                        FireEvents(EventTriggerPoint.BLOCK_START);
                        TryConsumePendingDeferredDialogue();
                        malamConsumedByEvent = rt.consumedSlotByEventAction;
                        if (malamConsumedByEvent)
                        {
                            rt.consumedSlotByEventAction = false;
                            actionsExecutedToday++;
                        }
                    }

                    if (!malamConsumedByEvent)
                    {
                        if (TryRunForcedActivityForCurrentBlock())
                        {
                            // Aktivitas paksa Malam dijalankan
                        }
                        else if (state.isBurnedOut)
                        {
                            DoAct("PU-01");
                        }
                        else if (!state.IsWorkday)
                        {
                            // Akhir Pekan / Libur Nasional Malam
                            bool isNationalHoliday = state.DayOfWeekIndex < 5;
                            switch (archetype)
                            {
                                case SurveyArchetype.Balanced:
                                    DoAct("PU-01");
                                    break;
                                case SurveyArchetype.Penyendiri:
                                    if (isNationalHoliday && state.ph >= 35 && state.mh >= 20)
                                        DoAct("AK-03", new ActivityChoice { choosePractical = state.ap <= state.at + 2 });
                                    else
                                        DoAct("PU-01");
                                    break;
                                case SurveyArchetype.PureAcademic:
                                    DoAct("AK-04");
                                    break;
                                case SurveyArchetype.PureSocial:
                                    int target = PickSocialTarget(state);
                                    if (!DoAct("SO-05", new ActivityChoice { targetNpcId = target }))
                                        DoAct("PU-01");
                                    break;
                            }
                        }
                        else
                        {
                            // Hari Kerja Malam (Sen=0, Sel=1, Rab=2, Kam=3, Jum=4)
                            int dow = state.DayOfWeekIndex;
                            bool inSpecialWindowNow =
                                (day >= cfg.CalArrivalStart && day <= cfg.CalArrivalEnd) ||
                                (day >= cfg.CalUtsStart && day <= cfg.CalUtsEnd) ||
                                (day >= cfg.CalUasStart && day <= cfg.CalUasEnd);

                            switch (archetype)
                            {
                                case SurveyArchetype.Balanced:
                                    // PU-01 3x/minggu (Sen, Rab, Jum), AK-04 1x (Sel, kecuali MH < 55 atau jendela puncak), SO-05 1x (Kam)
                                    if (dow == 1)
                                    {
                                        if (state.mh < 55 || inSpecialWindowNow) DoAct("PU-01");
                                        else DoAct("AK-04");
                                    }
                                    else if (dow == 3)
                                    {
                                        if (isFocus)
                                        {
                                            if (!CanInteractInPerson(state, focusNpcId) || !DoAct("SO-05", new ActivityChoice { targetNpcId = focusNpcId }))
                                                DoAct("PU-01");
                                        }
                                        else
                                        {
                                            int t = PickSocialTarget(state);
                                            if (!DoAct("SO-05", new ActivityChoice { targetNpcId = t }))
                                                DoAct("PU-01");
                                        }
                                    }
                                    else
                                    {
                                        DoAct("PU-01");
                                    }
                                    break;

                                case SurveyArchetype.PureAcademic:
                                    // Tidak pernah tidur awal
                                    DoAct("AK-04");
                                    break;

                                case SurveyArchetype.PureSocial:
                                    // SO-05 / SO-06 bergantian (tidak tidur awal; jaga agar MH tidak 0 -> fokus fisik)
                                    int st = PickSocialTarget(state);
                                    string nightCode = (pureSocialNightToggle % 2 == 0) ? "SO-05" : "SO-06";
                                    pureSocialNightToggle++;
                                    if (!DoAct(nightCode, new ActivityChoice { targetNpcId = st }))
                                        DoAct("PU-01");
                                    break;

                                case SurveyArchetype.Penyendiri:
                                    // Seperti Balanced tanpa sosial: PU-01 3x, AK-04 1x (Sel jika MH >= 45), PU-04 (Kam, pemulihan non-sosial)
                                    if (dow == 1)
                                    {
                                        if (state.mh < 45) DoAct("PU-01");
                                        else DoAct("AK-04");
                                    }
                                    else if (dow == 3)
                                    {
                                        DoAct("PU-04");
                                    }
                                    else
                                    {
                                        DoAct("PU-01");
                                    }
                                    break;
                            }
                        }
                    }
                }

                // Jika PU-01 (tidur dini / Burnout) mengakhiri hari sebelum blok Siang/Malam sempat jalan,
                // pastikan Main Story wajib pada blok tersisa (mis. ST-MS3A H34 Malam / ST-MS3C H36 Siang) tetap terpicu
                // sesuai aturan: "Burnout menghapus slot aktivitas, bukan event cerita."
                if (rt != null && sleptEarlyToday)
                {
                    SimTimeBlock endedAt = state.timeBlock;
                    if (endedAt == SimTimeBlock.Pagi)
                    {
                        state.timeBlock = SimTimeBlock.Siang;
                        var msSiang = SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START, null, mainStoryOnly: true);
                        for (int fi = 0; fi < msSiang.Count; fi++)
                            if (msSiang[fi].mode == EventLogMode.FULL) actionsToday.Add($"EVT-{msSiang[fi].eventId}");
                    }
                    if (endedAt != SimTimeBlock.Malam)
                    {
                        state.timeBlock = SimTimeBlock.Malam;
                        var msMalam = SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START, null, mainStoryOnly: true);
                        for (int fi = 0; fi < msMalam.Count; fi++)
                            if (msMalam[fi].mode == EventLogMode.FULL) actionsToday.Add($"EVT-{msMalam[fi].eventId}");
                    }
                    state.timeBlock = endedAt;
                }

                // Evaluasi event END_OF_DAY (mis. EV-02f/EV-02g/EV-02h) sebelum rotasi hari
                if (rt != null)
                {
                    FireEvents(EventTriggerPoint.END_OF_DAY);
                }

                // Cek status setelah aktivitas harian sebelum tidur
                StatusFlag endStatuses = state.GetStatuses(cfg);
                if ((endStatuses & StatusFlag.BrainFog) != 0) hadBrainFogToday = true;

                if (hadBrainFogToday)
                {
                    report.brainFogDays++;
                    bool inSpecialWindow =
                        (day >= cfg.CalArrivalStart && day <= cfg.CalArrivalEnd) ||
                        (day >= cfg.CalUtsStart && day <= cfg.CalUtsEnd) ||
                        (day >= cfg.CalUasStart && day <= cfg.CalUasEnd);
                    if (inSpecialWindow) report.brainFogInArrivalOrExamDays++;
                }

                if (actionsExecutedToday == 0)
                {
                    consecutiveNoActionDays++;
                    if (consecutiveNoActionDays > report.maxConsecutiveSoftlockDays)
                        report.maxConsecutiveSoftlockDays = consecutiveNoActionDays;
                }
                else
                {
                    consecutiveNoActionDays = 0;
                }

                // Rekam snapshot harian sebelum pemulihan malam
                float avgGx = state.relations.Count > 0 ? (float)state.relations.Average(r => r.guanxiScore) : 0f;
                int maxLn = state.relations.Count > 0 ? state.relations.Max(r => r.lonelinessMeter) : 0;
                var cal = CalendarModifiers.For(day, cfg);

                // Jalankan evaluasi akhir hari (sebelum day++ di dalam AdvanceEndOfDay)
                StatusFlag preEodStatuses = state.GetStatuses(cfg);
                var eod = ActivityRules.AdvanceEndOfDay(state, sleptEarlyToday, cfg);
                if (rt != null)
                {
                    SimEventRunner.ResolveMs4ExpiredPromise(rt, day, eod.brokenPromiseNpcIds);
                    SimEventRunner.ResolveMs5ExpiredPromise(rt, day, eod.brokenPromiseNpcIds);
                }
                if (!hadBurnoutToday && eod.recoveredFromBurnout)
                {
                    report.burnoutCount++;
                    if (eod.burnoutTriggeredByMh) report.burnoutFromMhCount++;
                    if (eod.burnoutTriggeredByPh) report.burnoutFromPhCount++;
                }
                TrackSickTransition();
                if (rt != null)
                {
                    CheckStatusOnsetEvents(preEodStatuses, state.GetStatuses(cfg));
                }

                // Hitung puncak loneliness & rumor setelah decay akhir hari
                avgGx = state.relations.Count > 0 ? (float)state.relations.Average(r => r.guanxiScore) : 0f;
                maxLn = state.relations.Count > 0 ? state.relations.Max(r => r.lonelinessMeter) : 0;
                if (maxLn > report.peakLoneliness) report.peakLoneliness = maxLn;
                if (state.globalRumorLevel > report.maxGlobalRumorLevel) report.maxGlobalRumorLevel = state.globalRumorLevel;
                for (int lvl = 1; lvl <= 3; lvl++)
                {
                    if (state.globalRumorLevel >= lvl && report.firstDayRumorLevel[lvl] == 0) report.firstDayRumorLevel[lvl] = day;
                }
                if (eod.rumorExplosionTriggered) report.rumorExplosionDay = day;

                int GetKnownGx(int npcId)
                {
                    var rel = state.FindRelation(npcId);
                    return (rel != null && rel.affectionState >= 0) ? rel.guanxiScore : 0;
                }
                int GetLn(int npcId) { var rel = state.FindRelation(npcId); return rel != null ? rel.lonelinessMeter : 0; }
                int GetRc(int npcId) { var rel = state.FindRelation(npcId); return rel != null ? rel.rumorContribution : 0; }

                report.dailyRecords.Add(new SimDailySnapshot
                {
                    archetype = report.profileLabel,
                    day = day,
                    dayName = DayNames[(day - 1) % 7],
                    ph = state.ph,
                    mh = state.mh,
                    lp = state.lp,
                    ce = state.ce,
                    at = state.at,
                    ap = state.ap,
                    appLiteracy = state.appLiteracy,
                    avgGuanxi = avgGx,
                    maxLoneliness = maxLn,
                    globalRumorLevel = state.globalRumorLevel,
                    isBurnedOut = hadBurnoutToday || eod.recoveredFromBurnout,
                    activeStatuses = StatusEffects.FormatActiveCsv(endStatuses),
                    calendarModifiers = cal.activePeriods,
                    actionsSummary = string.Join(" -> ", actionsToday),
                    gx101 = GetKnownGx(101),
                    gx102 = GetKnownGx(102),
                    gx103 = GetKnownGx(103),
                    gx104 = GetKnownGx(104),
                    ln101 = GetLn(101), ln102 = GetLn(102), ln103 = GetLn(103), ln104 = GetLn(104),
                    rc101 = GetRc(101), rc102 = GetRc(102), rc103 = GetRc(103), rc104 = GetRc(104)
                });
            }

            report.finalState = state.Clone();

            // Ringkasan Hari 60 (penalti ketinggalan info juga berlaku saat evaluasi akhir)
            int missInfoEnd = ActivityRules.CountPeersMissingInfo(state, cfg);
            if (missInfoEnd > 0)
            {
                int pen = missInfoEnd * cfg.LnMissInfoAcadPenalty;
                ActivityRules.ApplyStatsDelta(state, dTheory: pen, dPractice: pen);
            }

            report.day60Lp = state.lp;
            report.day60HskTier = StatusEffects.GetHskTier(state.lp, cfg);
            report.day60At = state.at;
            report.day60Ap = state.ap;
            report.day60AvgGuanxi = state.relations.Count > 0 ? (float)state.relations.Average(r => r.guanxiScore) : 0f;
            report.day60NpcsLonelinessGe75 = state.relations.Count(r => r.lonelinessMeter >= cfg.LnMissInfo);
            report.day60NpcCountGxGe50 = state.relations.Count(r => r.affectionState >= 0 && r.guanxiScore >= 50);
            report.day60PeerCountGxGe50 = state.relations.Count(r => r.IsPeer && r.affectionState >= 0 && r.guanxiScore >= 50);
            report.meetsEndingE1 = report.day60NpcCountGxGe50 >= 2;
            report.meetsEndingE1PeersOnly = report.day60PeerCountGxGe50 >= 2;
            if (string.IsNullOrEmpty(report.endingCode))
            {
                // Simulasi lebih pendek dari 60 hari: hitung dari state terakhir
                var ei = BuildEndingInputs(state, EndingRules.IsUasPassed(state.at, state.ap, cfg), cfg);
                report.endingG = ei.g;
                report.endingJ = ei.j;
                report.endingR = ei.r;
                report.endingCode = EndingRules.Select(ei, cfg);
            }

            for (int i = 0; i < Math.Min(4, state.relations.Count); i++)
            {
                report.npcNames[i] = state.relations[i].npcName;
                report.finalGuanxi[i] = state.relations[i].guanxiScore;
                report.finalLoneliness[i] = state.relations[i].lonelinessMeter;
            }

            if (rt != null)
            {
                report.eventLog.AddRange(rt.log);
                foreach (var kv in rt.flags)
                {
                    report.finalFlags[kv.Key] = kv.Value;
                }
            }

            return report;
        }

        private static void ExecuteBalancedFreeWorkdaySiang(
            SimState state,
            BalanceConfig cfg,
            int day,
            ref int slotCounter,
            Func<string, ActivityChoice, bool> doAct,
            SimDiagnosticProfile diagnosticProfile = null)
        {
            bool isFocus = diagnosticProfile != null && diagnosticProfile.kind == DiagnosticProfileKind.FocusOneNpc;
            int focusNpcId = isFocus ? diagnosticProfile.focusNpcId : 0;

            // 1. Jika Sakit, prioritaskan berobat klinik UR-04 dengan pendamping
            if ((state.GetStatuses(cfg) & StatusFlag.Sick) != 0)
            {
                int c = FindValidCompanion(state, cfg);
                if (doAct("UR-04", new ActivityChoice { companionNpcId = c })) return;
            }

            // 2. UR-05 di hari 1-4 (pelajari minimal 1 aplikasi lokal di hari 1)
            if (day <= 4 && state.appLiteracy == 0 && state.GetNextUnlearnedApp() != null)
            {
                if (doAct("UR-05", null)) return;
            }

            // 3. UR-01 wajib tuntas sebelum hari 7 lewat pendamping GX >= 30
            if (!state.ur01Completed && day <= cfg.AdminDeadlineDay)
            {
                int comp = FindValidCompanion(state, cfg);
                if (comp > 0 && doAct("UR-01", new ActivityChoice { companionNpcId = comp })) return;
            }

            // 4. UR-06 ambil kartu izin tinggal bila sudah masuk tanggal pengambilan (sebelum kadaluwarsa 5 hari)
            if (state.ur01Completed && !state.cardCollected && state.cardDueDay > 0 && day >= state.cardDueDay)
            {
                if (doAct("UR-06", null)) return;
            }

            // 5. Rotasi slot Siang bebas
            int mod = slotCounter % 3;
            slotCounter++;

            bool choosePrac = state.ms4ProjectPromiseActive || state.ap < state.at;

            if (isFocus)
            {
                // FocusOneNpc: 1x SO-01 ke target NPC + 2x AK-03
                if (mod == 0 && CanInteractInPerson(state, focusNpcId) && doAct("SO-01", new ActivityChoice { targetNpcId = focusNpcId }))
                    return;
                doAct("AK-03", new ActivityChoice { choosePractical = choosePrac });
                return;
            }

            int socialTarget = PickSocialTarget(state);

            if (mod == 0)
            {
                if (!doAct("SO-01", new ActivityChoice { targetNpcId = socialTarget }))
                    doAct("PU-02", null);
            }
            else if (mod == 1)
            {
                doAct("AK-03", new ActivityChoice { choosePractical = choosePrac });
            }
            else
            {
                if (!doAct("SO-04", new ActivityChoice { targetNpcId = socialTarget, choosePractical = choosePrac }))
                    doAct("AK-03", new ActivityChoice { choosePractical = choosePrac });
            }
        }

        private static EndingInputs BuildEndingInputs(SimState state, bool uasPassed, BalanceConfig cfg)
        {
            return new EndingInputs
            {
                g = EndingRules.CountG(state.relations, cfg),
                j = EndingRules.PromiseBalance(state.promises),
                r = state.globalRumorLevel,
                rumorExploded = state.rumorLevel3ExplodedOnce,
                uasPassed = uasPassed
            };
        }

        private static bool CanInteractInPerson(SimState state, int npcId)
        {
            var rel = state.FindRelation(npcId);
            return rel != null && rel.affectionState >= 0 && !NpcPresence.IsAway(npcId, state.day);
        }

        private static int PickFocusedWeChatTarget(SimState state, int focusNpcId)
        {
            var rel = state.FindRelation(focusNpcId);
            if (rel == null || rel.affectionState < 0) return 0;
            if (state.wechatGreetedNpcIdsToday.Contains(focusNpcId)) return 0;
            return focusNpcId;
        }

        private static void ApplyMidtermEvaluation(
            SimState state,
            Dictionary<string, ActivityDefinition> catalog,
            BalanceConfig cfg,
            SimRunReport report)
        {
            // Beban ujian AK-06 dengan modifier UTS
            var cal = CalendarModifiers.For(30, cfg);
            int basePh = catalog.TryGetValue("AK-06", out var ak06) ? ak06.deltaPh : -15;
            int baseMh = ak06 != null ? ak06.deltaMh : -20;
            int examPh = BalanceConfig.CeilCost(basePh, cal.phAllMult);
            int examMh = BalanceConfig.CeilCost(baseMh, cal.GetEffectiveMhMult("Akademik"));

            // Q13 Ketinggalan info: AT & AP -3 per rekan sekelas dengan loneliness >= 75
            int missInfoPeers = ActivityRules.CountPeersMissingInfo(state, cfg);
            int missPen = missInfoPeers * cfg.LnMissInfoAcadPenalty;

            ActivityRules.ApplyStatsDelta(state, dPh: examPh, dMh: examMh, dTheory: missPen, dPractice: missPen);

            report.utsDay30At = state.at;
            report.utsDay30Ap = state.ap;
            bool pass = state.at >= cfg.PassTheory && state.ap >= cfg.PassPractice;
            report.utsPassed = pass;

            var xiang = state.FindRelation(ActivityRules.LECTURER_NPC_ID);
            if (pass)
            {
                ActivityRules.ApplyStatsDelta(state, dMh: 15);
                if (xiang != null)
                {
                    xiang.guanxiScore = Math.Min(100, xiang.guanxiScore + 20);
                    xiang.lonelinessMeter = Math.Max(0, xiang.lonelinessMeter - 10);
                    xiang.interactedToday = true;
                    ActivityRules.UpdateAffectionState(xiang);
                }
            }
            else
            {
                ActivityRules.ApplyStatsDelta(state, dMh: -25);
                if (xiang != null)
                {
                    xiang.guanxiScore = Math.Max(0, xiang.guanxiScore - 20);
                    ActivityRules.UpdateAffectionState(xiang);
                }
                foreach (var r in state.relations)
                {
                    r.rumorContribution = Math.Min(100, r.rumorContribution + 20);
                }
            }
        }

        private static int PickWeChatTarget(SimState state, int day, SurveyArchetype archetype)
        {
            if (state.relations.Count == 0) return 0;

            // Di hari 1-4 prioritaskan Edelweiss (104) / Li Haoran (102) yang dikenal agar GX >= 30 cepat tercapai untuk UR-01
            if (day <= 4)
            {
                var edel = state.FindRelation(104);
                if (edel != null && edel.affectionState >= 0 && edel.guanxiScore < 30 && !state.wechatGreetedNpcIdsToday.Contains(104))
                    return 104;
                var li = state.FindRelation(102);
                if (li != null && li.affectionState >= 0 && li.guanxiScore < 30 && !state.wechatGreetedNpcIdsToday.Contains(102))
                    return 102;
            }

            // Setelah itu pilih NPC dikenal yang hadir dengan loneliness tertinggi; bila semua tersisa AWAY, boleh sapa WeChat (SO-02)
            SimNpcRelation best = null;
            SimNpcRelation bestAway = null;
            foreach (var r in state.relations)
            {
                if (r.affectionState < 0) continue;
                if (state.wechatGreetedNpcIdsToday.Contains(r.npcId)) continue;
                if (NpcPresence.IsAway(r.npcId, day))
                {
                    if (bestAway == null || r.lonelinessMeter > bestAway.lonelinessMeter) bestAway = r;
                    continue;
                }
                if (best == null || r.lonelinessMeter > best.lonelinessMeter)
                {
                    best = r;
                }
            }
            if (best != null) return best.npcId;
            return bestAway != null ? bestAway.npcId : 104;
        }

        private static int PickSocialTarget(SimState state)
        {
            SimNpcRelation bestPromisePeer = null;
            SimNpcRelation best = null;
            foreach (var r in state.relations)
            {
                if (r.IsLecturer || r.affectionState < 0 || NpcPresence.IsAway(r.npcId, state.day)) continue; // Hanya peer dikenal yang hadir

                bool hasActivePromise = false;
                if (state.promises != null)
                {
                    foreach (var p in state.promises)
                    {
                        if (p.npcId == r.npcId && p.status == 0)
                        {
                            hasActivePromise = true;
                            break;
                        }
                    }
                }
                if (hasActivePromise && (bestPromisePeer == null || r.lonelinessMeter > bestPromisePeer.lonelinessMeter))
                {
                    bestPromisePeer = r;
                }

                if (best == null || r.lonelinessMeter > best.lonelinessMeter)
                {
                    best = r;
                }
            }
            if (bestPromisePeer != null) return bestPromisePeer.npcId;
            return best != null ? best.npcId : 104;
        }

        private static int FindValidCompanion(SimState state, BalanceConfig cfg)
        {
            foreach (var r in state.relations)
            {
                if (r.IsPeer && r.affectionState >= 0 && !NpcPresence.IsAway(r.npcId, state.day) && r.guanxiScore >= cfg.CompanionMinGuanxi)
                    return r.npcId;
            }
            return 0;
        }

        public static string ExportReportToCsv(SimRunReport report, string outputPath)
        {
            var sb = new StringBuilder();
            // Kolom LN/RC per NPC ditambahkan di akhir (revisi 15 Des) agar kolom lama tetap di posisi yang sama
            sb.AppendLine("Archetype,Day,DayName,PH,MH,LP,CE,AT,AP,AppLiteracy,AvgGuanxi,MaxLoneliness,GlobalRumorLevel,IsBurnedOut,ActiveStatuses,CalendarModifiers,Actions,GX101,GX102,GX103,GX104,LN101,LN102,LN103,LN104,RC101,RC102,RC103,RC104");
            foreach (var rec in report.dailyRecords)
            {
                sb.AppendLine(
                    $"{rec.archetype},{rec.day},{rec.dayName},{rec.ph},{rec.mh},{rec.lp},{rec.ce},{rec.at},{rec.ap},{rec.appLiteracy}," +
                    $"{rec.avgGuanxi.ToString("F2", CultureInfo.InvariantCulture)},{rec.maxLoneliness},{rec.globalRumorLevel},{(rec.isBurnedOut ? 1 : 0)}," +
                    $"\"{rec.activeStatuses}\",\"{rec.calendarModifiers}\",\"{rec.actionsSummary}\",{rec.gx101},{rec.gx102},{rec.gx103},{rec.gx104}," +
                    $"{rec.ln101},{rec.ln102},{rec.ln103},{rec.ln104},{rec.rc101},{rec.rc102},{rec.rc103},{rec.rc104}");
            }

            string dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(outputPath, sb.ToString(), Encoding.UTF8);
            return outputPath;
        }
    }
}
