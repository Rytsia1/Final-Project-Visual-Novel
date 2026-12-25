#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>
/// Pengujian EditMode Fase 7d (07_EVENT.md bagian 8):
/// T1 (Jadwal minggu 1 & cap per titik cek), T2 (Event wajib tidak hilang + EV-01c iff terlambat),
/// T3 (Izin tinggal selesai tanpa softlock), T4 (Status onset tidak spam: FULL 1x lalu TOAST),
/// T6 (Integritas graf flag seluruh DB & C#), T8 (Rumus & BVA gerbang Hari 4),
/// serta integritas seed/graf node 14000-15299, UR-06, dan Yang Mei belum dikenal sebelum Hari 4.
/// </summary>
[TestFixture]
public class EventScheduleTests
{
    private string DbPath => Path.Combine(Application.streamingAssetsPath, "game_database.db");

    private class SimEventLogEntry
    {
        public int day;
        public SimTimeBlock block;
        public EventTriggerPoint triggerPoint;
        public int eventId;
        public EventLogMode mode;
    }

    private class EventScheduleRunResult
    {
        public SimState finalState;
        public List<SimEventLogEntry> log = new List<SimEventLogEntry>();
        public bool ur01DoneEndOfDay7;
        public bool ur01DoneEndOfDay8;
    }

    private List<GameEvent> LoadAllEventsFromDb()
    {
        var list = new List<GameEvent>();
        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM tbl_events ORDER BY priority DESC, event_id ASC;";
                var dt = new DataTable();
                using (var r = cmd.ExecuteReader()) dt.Load(r);
                foreach (DataRow row in dt.Rows)
                {
                    var ev = GameEvent.FromDataRow(row);
                    if (ev != null) list.Add(ev);
                }
            }
        }
        return list;
    }

    private static EventScheduleRunResult RunScheduleSimulation(
        SurveyArchetype archetype,
        int totalDays,
        List<GameEvent> allDbEvents,
        BalanceConfig cfg,
        Dictionary<string, ActivityDefinition> catalog)
    {
        var res = new EventScheduleRunResult();
        var state = SimState.CreateNewGame(cfg);
        var flags = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var history = new EventHistorySnapshot();
        var completed = new HashSet<int>();
        StatusFlag prevStatuses = state.GetStatuses(cfg);

        // Host lokal EventManager (non-aktif agar Awake tidak dipanggil)
        var host = new GameObject("_EventScheduleTests_Host");
        host.SetActive(false);
        var em = host.AddComponent<EventManager>();

        // Salin daftar event bersih untuk simulasi ini
        var events = allDbEvents
            .Where(e => e.isEnabled)
            .OrderByDescending(e => e.priority)
            .ThenBy(e => e.eventId)
            .ToList();

        try
        {
            Func<EventEvaluationContext> makeCtx = () =>
            {
                var ctx = new EventEvaluationContext
                {
                    currentDay = state.day,
                    currentTimeBlock = (TimeBlock)(int)state.timeBlock,
                    isWorkday = state.IsWorkday,
                    languageProficiency = state.lp,
                    culturalEtiquette = state.ce,
                    mentalHealth = state.mh,
                    physicalHealth = state.ph,
                    academicTheoretical = state.at,
                    academicPractical = state.ap,
                    appLiteracy = state.appLiteracy,
                    globalRumorLevel = state.globalRumorLevel,
                    isBurnedOut = state.isBurnedOut,
                    activeStatuses = state.GetStatuses(cfg),
                    config = cfg,
                    completedEvents = new HashSet<int>(completed),
                    flags = new Dictionary<string, int>(flags, StringComparer.OrdinalIgnoreCase),
                    npcRelations = new Dictionary<int, (int guanxi, int affection)>(),
                    npcLoneliness = new Dictionary<int, int>(),
                    npcDaysSinceInteract = new Dictionary<int, int>()
                };
                foreach (var rel in state.relations)
                {
                    ctx.npcRelations[rel.npcId] = (rel.guanxiScore, rel.affectionState);
                    ctx.npcLoneliness[rel.npcId] = rel.lonelinessMeter;
                    ctx.npcDaysSinceInteract[rel.npcId] = rel.daysSinceLastInteract;
                }
                return ctx;
            };

            Action<EventTriggerPoint, string> fireTrigger = null;
            fireTrigger = (tp, param) =>
            {
                int cap = Math.Max(1, cfg.EventMaxPerTrigger);
                int playedFullHere = 0;
                int lastFiredInChain = 0;

                for (int guard = 0; guard < 10; guard++)
                {
                    var ctx = makeCtx();
                    GameEvent chosen = null;
                    EventLogMode chosenMode = EventLogMode.FULL;

                    // 1. Cek rantai chain_after terlebih dahulu bila ada event baru saja selesai di titik cek ini
                    if (lastFiredInChain > 0)
                    {
                        foreach (var e in events)
                        {
                            if (e.chainAfter != lastFiredInChain) continue;
                            if (!EventTriggerMatcher.Matches(e.GetTriggerPoint(), e.triggerParam, tp, param)) continue;
                            if (!em.EvaluateConditions(e, ctx)) continue;
                            if (!EventRepeatRules.CanTrigger(e.eventId, EventTriggerMatcher.ParseRepeatMode(e.repeatMode, e.isRepeatable), completed.Contains(e.eventId), tp, e.cooldownDays, state.day, history, cfg, out EventLogMode mode)) continue;
                            chosen = e;
                            chosenMode = mode;
                            break;
                        }
                    }

                    // 2. Bila tidak ada rantai, evaluasi kandidat reguler (tanpa chain_after); sesudah satu event cerita hanya minor
                    if (chosen == null)
                    {
                        foreach (var e in events)
                        {
                            if (e.chainAfter.HasValue && e.chainAfter.Value > 0) continue;
                            if (playedFullHere > 0 && e.countsTowardCap) continue;
                            if (!EventTriggerMatcher.Matches(e.GetTriggerPoint(), e.triggerParam, tp, param)) continue;
                            if (!em.EvaluateConditions(e, ctx)) continue;
                            if (!EventRepeatRules.CanTrigger(e.eventId, EventTriggerMatcher.ParseRepeatMode(e.repeatMode, e.isRepeatable), completed.Contains(e.eventId), tp, e.cooldownDays, state.day, history, cfg, out EventLogMode mode)) continue;
                            chosen = e;
                            chosenMode = mode;
                            break;
                        }
                    }

                    if (chosen == null) break;

                    if (chosenMode == EventLogMode.FULL && chosen.countsTowardCap && playedFullHere >= cap)
                    {
                        res.log.Add(new SimEventLogEntry
                        {
                            day = state.day,
                            block = state.timeBlock,
                            triggerPoint = tp,
                            eventId = chosen.eventId,
                            mode = EventLogMode.SKIPPED_CAP
                        });
                        break;
                    }

                    // Catat log & riwayat
                    res.log.Add(new SimEventLogEntry
                    {
                        day = state.day,
                        block = state.timeBlock,
                        triggerPoint = tp,
                        eventId = chosen.eventId,
                        mode = chosenMode
                    });
                    history.Record(chosen.eventId, state.day, chosenMode.ToString());
                    if (EventTriggerMatcher.ParseRepeatMode(chosen.repeatMode, chosen.isRepeatable) == EventRepeatMode.ONCE)
                    {
                        completed.Add(chosen.eventId);
                    }

                    if (chosenMode == EventLogMode.FULL)
                    {
                        if (chosen.countsTowardCap) playedFullHere++;
                        lastFiredInChain = chosen.eventId;
                    }
                    else
                    {
                        // TOAST mengakhiri titik cek (sama dengan EventManager)
                        break;
                    }

                    // Terapkan efek minimal deklaratif yang memengaruhi jadwal/flag simulasi
                    if (chosen.eventId == 104)
                    {
                        var ym = state.FindRelation(103);
                        if (ym != null && ym.affectionState < 0)
                        {
                            ym.affectionState = 0;
                            ym.guanxiScore = 10;
                        }
                        flags["d4_yangmei_met"] = 1;
                    }
                    else if (chosen.eventId == 1112)
                    {
                        // EV-01c: tandai forcedUr01Pending agar Siang dieksekusi
                        flags["residence_late"] = 1;
                        state.forcedUr01Pending = true;
                        var xb = state.FindRelation(101);
                        if (xb != null) xb.guanxiScore = Math.Max(0, xb.guanxiScore + cfg.AdminLateGxPenalty);
                        state.mh = Math.Max(0, state.mh + cfg.AdminLateMhPenalty);
                    }
                    else if (chosen.eventId == 1121)
                    {
                        flags["seen_toilet"] = 1;
                    }
                    else if (chosen.eventId == 1126 && archetype != SurveyArchetype.Penyendiri)
                    {
                        flags["d6_outing_accepted"] = 1;
                    }
                    else if (chosen.eventId == 1113)
                    {
                        flags["card_collected"] = 1;
                        state.cardCollected = true;
                    }

                    // Jika tidak ada lagi rantai dan sudah mencapai cap atau hanya 1 regular non-chain event per blok?
                    // Cek apakah ada rantai berikutnya; bila tidak ada rantai, cek lagi (dibatasi cap)
                    bool hasChainCandidate = events.Any(e => e.chainAfter == chosen.eventId);
                    if (!hasChainCandidate)
                    {
                        // Di titik cek selain rantai, lanjutkan hanya jika ada kandidat lain & masih di bawah cap
                        lastFiredInChain = 0;
                    }
                }
            };

            Action checkStatusOnset = () =>
            {
                StatusFlag curr = state.GetStatuses(cfg);
                StatusFlag newlyActive = curr & ~prevStatuses;
                prevStatuses = curr;
                if (newlyActive == StatusFlag.None) return;

                foreach (StatusFlag single in new[] { StatusFlag.Burnout, StatusFlag.Sick, StatusFlag.Homesick, StatusFlag.Withdrawn })
                {
                    if ((newlyActive & single) != 0)
                    {
                        fireTrigger(EventTriggerPoint.STATUS_ONSET, single.ToString());
                    }
                }
            };

            // Jalankan hari 1..totalDays
            for (int day = 1; day <= totalDays; day++)
            {
                state.day = day;
                state.timeBlock = SimTimeBlock.Pagi;
                state.isBurnedOut = false;

                // Cek status card_overdue di pagi hari kerja
                if (state.ur01Completed && !state.cardCollected && state.cardDueDay > 0 && state.IsWorkday)
                {
                    if (day >= ActivityRules.ComputeCardOverdueDay(state.cardDueDay))
                    {
                        flags["card_overdue"] = 1;
                    }
                }

                // BLOCK_START Pagi
                fireTrigger(EventTriggerPoint.BLOCK_START, "");

                // Pagi -> Siang -> Malam (menggunakan logika aktivitas yang selaras dengan HeadlessSimulationRunner)
                bool sleptEarly = false;
                for (int slotIdx = 0; slotIdx < 3; slotIdx++)
                {
                    state.timeBlock = (SimTimeBlock)slotIdx;
                    if (slotIdx > 0)
                    {
                        fireTrigger(EventTriggerPoint.BLOCK_START, "");
                    }

                    // Jika Burnout, eksekusi istirahat paksa dan lewati slot
                    if ((state.GetStatuses(cfg) & StatusFlag.Burnout) != 0)
                    {
                        state.ph = Math.Min(100, state.ph + cfg.BurnoutRecoverPh);
                        state.mh = Math.Min(100, state.mh + cfg.BurnoutRecoverMh);
                        state.isBurnedOut = true;
                        prevStatuses = state.GetStatuses(cfg);
                        continue;
                    }

                    // Aksi cepat WeChat harian (SO-02) ke Edelweiss untuk Balanced & PureSocial
                    if (slotIdx == 0 && (archetype == SurveyArchetype.Balanced || archetype == SurveyArchetype.PureSocial))
                    {
                        var so02 = ActivityRules.Resolve(catalog["SO-02"], state, cfg, new ActivityChoice { targetNpcId = 104 });
                        if (so02.valid) ActivityRules.ApplyOutcome(state, so02, cfg);
                    }

                    // Pilih aktivitas slot
                    string chosenCode = null;
                    var choice = new ActivityChoice();

                    if (slotIdx == 1 && state.forcedUr01Pending && state.IsWorkday)
                    {
                        chosenCode = "UR-01";
                        choice.companionNpcId = 101;
                        choice.forceSuccess = true;
                        state.forcedUr01Pending = false;
                    }
                    else if (state.IsWorkday && slotIdx == 0)
                    {
                        chosenCode = "AK-01";
                    }
                    else if (state.IsWorkday && slotIdx == 1 && (((state.day - 1) % 7) == 1 || ((state.day - 1) % 7) == 3))
                    {
                        chosenCode = "AK-02";
                    }
                    else if (slotIdx == 1 && state.IsWorkday && !state.ur01Completed && day <= cfg.AdminDeadlineDay && archetype != SurveyArchetype.PureAcademic && archetype != SurveyArchetype.Penyendiri)
                    {
                        var edel = state.FindRelation(104);
                        if (edel != null && edel.guanxiScore >= cfg.CompanionMinGuanxi)
                        {
                            chosenCode = "UR-01";
                            choice.companionNpcId = 104;
                        }
                    }

                    if (chosenCode == null)
                    {
                        if (slotIdx == 2)
                        {
                            if (archetype == SurveyArchetype.PureAcademic && state.ph >= 20)
                                chosenCode = "AK-03";
                            else if (archetype == SurveyArchetype.PureSocial && state.mh >= 30 && state.ph >= 25)
                            {
                                chosenCode = "SO-01";
                                choice.targetNpcId = 104;
                            }
                            else
                            {
                                chosenCode = "PU-01";
                                sleptEarly = true;
                            }
                        }
                        else if (archetype == SurveyArchetype.PureAcademic)
                        {
                            chosenCode = "AK-03";
                        }
                        else if (archetype == SurveyArchetype.PureSocial)
                        {
                            chosenCode = "SO-01";
                            choice.targetNpcId = 104;
                        }
                        else if (archetype == SurveyArchetype.Penyendiri)
                        {
                            chosenCode = state.mh < 40 ? "PU-02" : "AK-04";
                        }
                        else
                        {
                            chosenCode = state.mh < 45 ? "PU-02" : "AK-04";
                        }
                    }

                    if (catalog.TryGetValue(chosenCode, out var def))
                    {
                        var outcome = ActivityRules.Resolve(def, state, cfg, choice);
                        if (!outcome.valid && chosenCode != "PU-01")
                        {
                            def = catalog["PU-02"];
                            outcome = ActivityRules.Resolve(def, state, cfg, new ActivityChoice());
                        }
                        if (outcome.valid)
                        {
                            ActivityRules.ApplyOutcome(state, outcome, cfg);
                            if (outcome.marksUr01Done)
                            {
                                flags["ur01_admin_done"] = 1;
                                flags["card_due_day"] = state.cardDueDay;
                            }
                            if (outcome.marksCardCollected)
                            {
                                flags["card_collected"] = 1;
                                flags["card_overdue"] = 0;
                            }
                            string afterParam = $"{def.activityCode}:{(outcome.succeeded ? "OK" : "FAIL")}";
                            fireTrigger(EventTriggerPoint.AFTER_ACTIVITY, afterParam);
                            checkStatusOnset();
                        }
                    }
                }

                // END_OF_DAY
                state.timeBlock = SimTimeBlock.Malam;
                fireTrigger(EventTriggerPoint.END_OF_DAY, "");

                if (day == 7) res.ur01DoneEndOfDay7 = state.ur01Completed;
                if (day == 8) res.ur01DoneEndOfDay8 = state.ur01Completed;

                ActivityRules.AdvanceEndOfDay(state, sleptEarly, cfg);
                checkStatusOnset();
            }

            res.finalState = state;
            return res;
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(host);
        }
    }

    // =========================================================================
    // T1 — JADWAL MINGGU 1 KEEMPAT ARKETIPE & BATAS event_max_per_trigger
    // =========================================================================

    [Test]
    public void T1_Week1EventSchedule_AllFourArchetypes_RespectOrderAndCap()
    {
        var cfg = BalanceConfig.CreateDefaults(suppressWarnings: true);
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();
        cfg.BindActivityCatalog(catalog);
        var dbEvents = LoadAllEventsFromDb();

        foreach (SurveyArchetype arch in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var run = RunScheduleSimulation(arch, 8, dbEvents, cfg, catalog);
            var fullLog = run.log.Where(e => e.mode == EventLogMode.FULL).ToList();

            // 1. Setiap titik cek (day, block, triggerPoint) tidak pernah melebihi event_max_per_trigger
            var grouped = fullLog.GroupBy(e => (e.day, e.block, e.triggerPoint));
            foreach (var g in grouped)
            {
                Assert.LessOrEqual(g.Count(), cfg.EventMaxPerTrigger,
                    $"[T1/{arch}] Titik cek {g.Key} memutar {g.Count()} event FULL (maks {cfg.EventMaxPerTrigger}).");
            }

            // 2. Urutan wajib minggu 1 (tabel 6.1)
            int idx1120 = fullLog.FindIndex(e => e.eventId == 1120);
            int idx1110 = fullLog.FindIndex(e => e.eventId == 1110);
            int idx1121 = fullLog.FindIndex(e => e.eventId == 1121);
            int idx1122 = fullLog.FindIndex(e => e.eventId == 1122);
            int idx1124 = fullLog.FindIndex(e => e.eventId == 1124);
            int idx1125 = fullLog.FindIndex(e => e.eventId == 1125);
            int idx1126 = fullLog.FindIndex(e => e.eventId == 1126);
            int idx107  = fullLog.FindIndex(e => e.eventId == 107);
            int idx1127 = fullLog.FindIndex(e => e.eventId == 1127);

            Assert.GreaterOrEqual(idx1120, 0, $"[T1/{arch}] 1120 (EV-02a) wajib muncul.");
            Assert.AreEqual(idx1120 + 1, idx1110, $"[T1/{arch}] 1110 (EV-01a) wajib dirantai tepat setelah 1120 (Hari 1 Pagi).");
            Assert.Greater(idx1121, idx1110, $"[T1/{arch}] 1121 (EV-02b) wajib muncul setelah 1110 (Hari 1 Siang).");
            Assert.Greater(idx1122, idx1121, $"[T1/{arch}] 1122 (EV-02c) wajib muncul setelah 1121 (Hari 2 Malam).");
            Assert.Greater(idx1124, idx1122, $"[T1/{arch}] 1124 (EV-02e) wajib muncul setelah 1122 (Hari 3 Malam).");
            Assert.Greater(idx1125, idx1124, $"[T1/{arch}] 1125 (EV-02f) wajib muncul setelah 1124 (Hari 5 EOD).");
            Assert.AreEqual(idx1125 + 1, idx1126, $"[T1/{arch}] 1126 (EV-02g) wajib dirantai tepat setelah 1125.");
            Assert.Greater(idx107, idx1126, $"[T1/{arch}] 107 (Eval Mingguan) wajib muncul setelah 1126 (Hari 7 Siang).");
            Assert.Greater(idx1127, idx107, $"[T1/{arch}] 1127 (EV-02h) wajib muncul setelah 107 (Hari 7 EOD).");

            // 3. Tidak ada event lama nonaktif (101, 102, 105, 1101) yang pernah terpicu
            foreach (int disabledId in new[] { 101, 102, 105, 1101 })
            {
                Assert.IsFalse(run.log.Any(e => e.eventId == disabledId),
                    $"[T1/{arch}] Event nonaktif {disabledId} tidak boleh terpicu.");
            }
        }
    }

    // =========================================================================
    // T2 — EVENT WAJIB TIDAK HILANG & 1112 IFF IZIN BELUM SELESAI AKHIR HARI 7
    // =========================================================================

    [Test]
    public void T2_MandatoryEvents_NeverLost_And_EV01c_IffLate()
    {
        var cfg = BalanceConfig.CreateDefaults(suppressWarnings: true);
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();
        cfg.BindActivityCatalog(catalog);
        var dbEvents = LoadAllEventsFromDb();

        foreach (SurveyArchetype arch in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var run = RunScheduleSimulation(arch, 60, dbEvents, cfg, catalog);
            var fullLog = run.log.Where(e => e.mode == EventLogMode.FULL).ToList();

            Assert.AreEqual(1, fullLog.Count(e => e.eventId == 1120), $"[T2/{arch}] Event 1120 wajib tepat 1x.");
            Assert.AreEqual(1, fullLog.Count(e => e.eventId == 1110), $"[T2/{arch}] Event 1110 wajib tepat 1x.");
            Assert.AreEqual(1, fullLog.Count(e => e.eventId == 1001), $"[T2/{arch}] Event 1001 (UTS Hari 30) wajib tepat 1x.");
            Assert.AreEqual(1, fullLog.Count(e => e.eventId == 104), $"[T2/{arch}] Event 104 (Hari 4: Dua Wajah) wajib tepat 1x (boleh tertunda).");

            int ev1112Count = fullLog.Count(e => e.eventId == 1112);
            if (run.ur01DoneEndOfDay7)
            {
                Assert.AreEqual(0, ev1112Count, $"[T2/{arch}] 1112 (EV-01c) tidak boleh terpicu bila izin selesai sebelum akhir Hari 7.");
            }
            else
            {
                Assert.AreEqual(1, ev1112Count, $"[T2/{arch}] 1112 (EV-01c) wajib terpicu tepat 1x bila izin belum selesai di akhir Hari 7.");
            }
        }
    }

    // =========================================================================
    // T3 — IZIN TINGGAL SELESAI PALING LAMBAT HARI 8 (SEMUA ARKETIPE + BURNOUT)
    // =========================================================================

    [Test]
    public void T3_ResidencePermitCompletedByDay8_And_NoSoftlockOnBurnout()
    {
        var cfg = BalanceConfig.CreateDefaults(suppressWarnings: true);
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();
        cfg.BindActivityCatalog(catalog);

        // 1. Keempat arketipe pada HeadlessSimulationRunner penuh 60 hari
        foreach (SurveyArchetype arch in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var report = HeadlessSimulationRunner.Run60Days(arch, catalog, cfg);
            Assert.Greater(report.ur01CompletedDay, 0, $"[T3/{arch}] Izin tinggal (UR-01) wajib selesai tanpa softlock.");
            Assert.LessOrEqual(report.ur01CompletedDay, 10, $"[T3/{arch}] Izin tinggal (UR-01) harus tuntas paling lambat minggu 2 (hari 8, atau hari kerja berikut jika Burnout).");
        }

        // 2. Simulasi jadwal sampai Hari 8 -> semua arketipe ur01_admin_done = 1 paling lambat Hari 8
        var dbEvents = LoadAllEventsFromDb();
        foreach (SurveyArchetype arch in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var run = RunScheduleSimulation(arch, 8, dbEvents, cfg, catalog);
            Assert.IsTrue(run.ur01DoneEndOfDay8, $"[T3/{arch}] ur01_admin_done wajib = 1 paling lambat akhir Hari 8.");
        }

        // 3. Edge-case: EV-01c terpicu Hari 8 Pagi, tapi Hari 8 Siang kena Burnout -> ditunda ke Hari 9 Siang dan tetap selesai
        var burnState = SimState.CreateNewGame(cfg);
        burnState.day = 8;
        burnState.timeBlock = SimTimeBlock.Pagi;
        burnState.ur01Completed = false;
        Assert.IsTrue(ActivityRules.ShouldForceAdmin(burnState, cfg), "Hari 8 Pagi tanpa UR-01 wajib memicu ShouldForceAdmin.");

        burnState.forcedUr01Pending = true;
        burnState.timeBlock = SimTimeBlock.Siang;
        burnState.ph = 0; // Burnout saat Siang Hari 8
        var blocked = ActivityRules.Resolve(catalog["UR-01"], burnState, cfg, new ActivityChoice { companionNpcId = 101, forceSuccess = true });
        Assert.IsFalse(blocked.valid, "UR-01 paksa tetap tertunda selama Burnout aktif.");

        // Hari 9 Siang pulih -> forceSuccess lolos walau hari 9 adalah Selasa (normalnya terkunci AK-02)
        burnState.day = 9;
        burnState.ph = 60;
        burnState.mh = 60;
        var forcedOk = ActivityRules.Resolve(catalog["UR-01"], burnState, cfg, new ActivityChoice { companionNpcId = 101, forceSuccess = true });
        Assert.IsTrue(forcedOk.valid && forcedOk.succeeded && forcedOk.marksUr01Done,
            "UR-01 paksa pasca-Burnout wajib lolos di hari kerja berikutnya tanpa softlock.");
    }

    // =========================================================================
    // T4 — ONSET TIDAK SPAM: PureAcademic SAKIT (1203) FULL 1x, SISANYA TOAST
    // =========================================================================

    [Test]
    public void T4_StatusOnset_NoSpam_PureAcademic_SickFullOnceThenToast()
    {
        var cfg = new BalanceConfig();
        var catalog = new Dictionary<string, ActivityDefinition>(StringComparer.OrdinalIgnoreCase);
        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT config_key, value FROM tbl_balance_config;";
                var dt = new DataTable();
                using (var r = cmd.ExecuteReader()) dt.Load(r);
                cfg.LoadFromDataTable(dt);
            }
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM tbl_activities WHERE is_enabled = 1;";
                var dt = new DataTable();
                using (var r = cmd.ExecuteReader()) dt.Load(r);
                foreach (DataRow row in dt.Rows)
                {
                    var def = ActivityDefinition.FromDataRow(row);
                    catalog[def.activityCode] = def;
                }
            }
        }
        cfg.BindActivityCatalog(catalog);
        var dataset = SimEventDatasetLoader.LoadDefault();

        var report = HeadlessSimulationRunner.Run60Days(SurveyArchetype.PureAcademic, catalog, cfg, 60, dataset);
        var sickLogs = report.eventLog.Where(e => e.eventId == 1203).ToList();

        Assert.GreaterOrEqual(sickLogs.Count, 2,
            "[T4] PureAcademic 60 hari seharusnya mengalami onset Sakit lebih dari 1 kali untuk membuktikan transisi FULL -> TOAST.");
        Assert.AreEqual(1, sickLogs.Count(e => e.mode == EventLogMode.FULL),
            "[T4] Event 1203 (Sakit) wajib diputar FULL tepat 1 kali.");
        Assert.AreEqual(EventLogMode.FULL, sickLogs[0].mode,
            "[T4] Kemunculan pertama 1203 wajib FULL.");
        for (int i = 1; i < sickLogs.Count; i++)
        {
            Assert.AreEqual(EventLogMode.TOAST, sickLogs[i].mode,
                $"[T4] Kemunculan ke-{i + 1} event 1203 wajib TOAST, bukan FULL.");
        }
    }

    // =========================================================================
    // T6 — INTEGRITAS GRAF FLAG (SETIAP FLAG YANG DIBACA HARUS DISET)
    // =========================================================================

    [Test]
    public void T6_FlagGraphIntegrity_EveryReadFlagIsWritten()
    {
        var reads = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var writes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var flagRegex = new Regex(@"FLAG:([A-Za-z0-9_\-]+)", RegexOptions.IgnoreCase);
        var setFlagActionRegex = new Regex(@"SET_FLAG:([A-Za-z0-9_]+)", RegexOptions.IgnoreCase);

        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();

            // 1. Kumpulkan semua flag yang DIBACA dari tbl_events aktif, tbl_dialogue_nodes, tbl_dialogue_options
            CollectColumn(conn, "SELECT req_flag_name FROM tbl_events WHERE is_enabled = 1 AND req_flag_name IS NOT NULL AND TRIM(req_flag_name) != '';", reads, null);
            CollectColumn(conn, "SELECT req_flag_name FROM tbl_dialogue_nodes WHERE req_flag_name IS NOT NULL AND TRIM(req_flag_name) != '';", reads, null);
            CollectColumn(conn, "SELECT condition_expr FROM tbl_events WHERE is_enabled = 1 AND condition_expr LIKE '%FLAG:%';", reads, flagRegex);
            CollectColumn(conn, "SELECT condition_expr FROM tbl_dialogue_nodes WHERE condition_expr LIKE '%FLAG:%';", reads, flagRegex);
            CollectColumn(conn, "SELECT condition_expr FROM tbl_dialogue_options WHERE condition_expr LIKE '%FLAG:%';", reads, flagRegex);

            // 2. Kumpulkan semua flag yang DITULIS dari DB (opsi dialog + aksi SET_FLAG)
            CollectColumn(conn, "SELECT set_flag_name FROM tbl_dialogue_options WHERE set_flag_name IS NOT NULL AND TRIM(set_flag_name) != '';", writes, null);
            CollectColumn(conn, "SELECT set_flag_key FROM tbl_dialogue_options WHERE set_flag_key IS NOT NULL AND TRIM(set_flag_key) != '';", writes, null);
            CollectColumn(conn, "SELECT on_start_action FROM tbl_events WHERE on_start_action LIKE '%SET_FLAG:%';", writes, setFlagActionRegex);
            CollectColumn(conn, "SELECT on_complete_action FROM tbl_events WHERE on_complete_action LIKE '%SET_FLAG:%';", writes, setFlagActionRegex);
            CollectColumn(conn, "SELECT action_code FROM tbl_dialogue_options WHERE action_code LIKE '%SET_FLAG:%';", writes, setFlagActionRegex);

            // Ajakan yang diterima disimpan mesin sebagai flag forced_activity_<kode aktivitas>
            var forced = new HashSet<string>();
            CollectColumn(conn, "SELECT action_code FROM tbl_dialogue_options WHERE action_code LIKE '%FORCE_ACTIVITY_NEXT_BLOCK:%';", forced,
                new Regex(@"FORCE_ACTIVITY_NEXT_BLOCK:([A-Za-z0-9\-]+)"));
            foreach (string kode in forced) writes.Add("forced_activity_" + kode);
        }

        // 3. Kumpulkan semua flag yang DITULIS oleh kode runtime C# (SetFlag("..."))
        var csSetFlagRegex = new Regex(@"SetFlag\(\s*""([A-Za-z0-9_]+)""");
        string scriptsRoot = Path.Combine(Application.dataPath, "Scripts");
        foreach (string csFile in Directory.GetFiles(scriptsRoot, "*.cs", SearchOption.AllDirectories))
        {
            if (csFile.Contains(Path.DirectorySeparatorChar + "Editor" + Path.DirectorySeparatorChar))
                continue;
            string content = File.ReadAllText(csFile);
            foreach (Match m in csSetFlagRegex.Matches(content))
            {
                writes.Add(m.Groups[1].Value);
            }
        }

        var orphans = reads.Where(r => !writes.Contains(r)).OrderBy(r => r).ToList();
        Assert.IsEmpty(orphans,
            $"[T6] Ditemukan flag yatim (dibaca tetapi tidak pernah diset oleh opsi/aksi/runtime): {string.Join(", ", orphans)}");
    }

    // =========================================================================
    // T8 — GERBANG HARI 4 (RUMUS K7 & BVA 1x vs 2x AK-04)
    // =========================================================================

    [Test]
    public void T8_Day4GateFormula_And_BVA_OneVsTwoVocabSessions()
    {
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();
        var cfg = BalanceConfig.CreateDefaults(suppressWarnings: true);
        cfg.BindActivityCatalog(catalog);

        int ak04Lang = catalog["AK-04"].deltaLang;
        int expectedGate = cfg.StartLp + 2 * ak04Lang;
        Assert.AreEqual(expectedGate, cfg.GateD4Lp,
            "[T8] gate_d4_lp harus sama dengan rumus K7: start_lp + 2 * AK-04.delta_lang.");

        // State 2x AK-04 tanpa Brain Fog -> lolos gerbang LP >= @gate_d4_lp
        var ctxTwo = new DialogueConditionContext { lp = cfg.StartLp + 2 * ak04Lang, config = cfg };
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("LP >= @gate_d4_lp", ctxTwo),
            "[T8] State start_lp + 2x AK-04 (tanpa Brain Fog) wajib lolos LP >= @gate_d4_lp.");
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("LP < @gate_d4_lp", ctxTwo));

        // State 1x AK-04 -> tidak lolos
        var ctxOne = new DialogueConditionContext { lp = cfg.StartLp + 1 * ak04Lang, config = cfg };
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("LP >= @gate_d4_lp", ctxOne),
            "[T8] State start_lp + 1x AK-04 tidak boleh lolos LP >= @gate_d4_lp.");
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("LP < @gate_d4_lp", ctxOne));

        // Pastikan 0 angka mati tersisa di condition_expr Hari 4 & Hari 6 pada DB
        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM tbl_dialogue_nodes WHERE node_id BETWEEN 12000 AND 13999 AND condition_expr GLOB '*[<>=] [0-9]*';";
                Assert.AreEqual(0L, Convert.ToInt64(cmd.ExecuteScalar()), "[T8] Tidak boleh ada angka mati pada condition_expr node Hari 4/6.");

                cmd.CommandText = "SELECT COUNT(*) FROM tbl_dialogue_options WHERE option_id BETWEEN 12000 AND 13999 AND condition_expr GLOB '*[<>=] [0-9]*';";
                Assert.AreEqual(0L, Convert.ToInt64(cmd.ExecuteScalar()), "[T8] Tidak boleh ada angka mati pada condition_expr opsi Hari 4/6.");
            }
        }
    }

    // =========================================================================
    // INTEGRITAS SEED FASE 7d (GRAF 14000-15299, EVENT LAMA, YANG MEI, UR-06, R10)
    // =========================================================================

    [Test]
    public void Fase7d_SeedIntegrity_DisabledLegacy_YangMeiUnknown_UR06_And_R10()
    {
        var cfg = BalanceConfig.CreateDefaults(suppressWarnings: true);
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();
        cfg.BindActivityCatalog(catalog);

        // 1. Yang Mei (103) & Li Haoran (102) belum dikenal di SimState.CreateNewGame
        var fresh = SimState.CreateNewGame(cfg);
        Assert.AreEqual(-1, fresh.FindRelation(103).affectionState, "Yang Mei (103) wajib mulai dengan affectionState = -1.");
        Assert.AreEqual(-1, fresh.FindRelation(102).affectionState, "Li Haoran (102) wajib mulai dengan affectionState = -1 sampai Hari 8.");
        Assert.AreEqual(0, fresh.FindRelation(104).affectionState, "Edelweiss (104) wajib dikenal sejak Hari 1.");

        // 2. UR-06 jendela 5 hari kerja + geser akhir pekan & libur nasional ke hari kerja berikutnya
        // Pengajuan Senin (hari 1): 1 + 14 = 15 (Senin kerja)
        Assert.AreEqual(15, ActivityRules.ComputeCardDueDay(1, 14));
        // Pengajuan Jumat/Sabtu (hari 5/6): +14 jatuh di libur Guoqing (19/20) -> geser ke hari kerja pertama setelah libur (25 = Kam 8 Okt)
        Assert.AreEqual(25, ActivityRules.ComputeCardDueDay(5, 14));
        Assert.AreEqual(25, ActivityRules.ComputeCardDueDay(6, 14));
        // Overdue dari 25: 25(Kam #1), 26(Jum #2), 27(Sab tiaoxiu #3), 28(Min libur), 29(Sen #4), 30(Sel #5) -> hari kerja ke-6 = 31 (Rab)
        Assert.AreEqual(31, ActivityRules.ComputeCardOverdueDay(25));

        fresh.ur01Completed = true;
        fresh.cardDueDay = 25;
        fresh.cardCollected = false;
        fresh.timeBlock = SimTimeBlock.Siang;
        fresh.day = 24;
        Assert.IsFalse(ActivityRules.Check(catalog["UR-06"], fresh, cfg).isAvailable, "UR-06 tidak boleh muncul sebelum card_due_day.");
        fresh.day = 25;
        Assert.IsTrue(ActivityRules.Check(catalog["UR-06"], fresh, cfg).isAvailable, "UR-06 wajib muncul di card_due_day Siang hari kerja.");
        fresh.day = 31;
        Assert.IsFalse(ActivityRules.Check(catalog["UR-06"], fresh, cfg).isAvailable, "UR-06 tidak boleh muncul di menu setelah jendela 5 hari kerja lewat.");

        // 3. Verifikasi DB: event nonaktif, event 4/2/3, R01 bersih, graf 14000-15299 utuh
        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                // Event 101, 102, 105, 1101 nonaktif
                cmd.CommandText = "SELECT COUNT(*) FROM tbl_events WHERE event_id IN (101, 102, 105, 1101) AND is_enabled = 0;";
                Assert.AreEqual(4L, Convert.ToInt64(cmd.ExecuteScalar()));

                // Event 4 npc_id = 104, priority = 78
                cmd.CommandText = "SELECT npc_id, priority FROM tbl_events WHERE event_id = 4;";
                using (var r = cmd.ExecuteReader())
                {
                    Assert.IsTrue(r.Read());
                    Assert.AreEqual(104, Convert.ToInt32(r["npc_id"]));
                    Assert.AreEqual(78, Convert.ToInt32(r["priority"]));
                }

                // Event 2 & 3 STATUS_ONSET Burnout + FIRST_FULL_THEN_TOAST
                cmd.CommandText = "SELECT COUNT(*) FROM tbl_events WHERE event_id IN (2, 3) AND trigger_point = 'STATUS_ONSET' AND trigger_param = 'Burnout' AND repeat_mode = 'FIRST_FULL_THEN_TOAST';";
                Assert.AreEqual(2L, Convert.ToInt64(cmd.ExecuteScalar()));

                // Yang Mei (103) & Li Haoran (102) baseline di DB = -1
                cmd.CommandText = "SELECT COUNT(*) FROM tbl_npc_relations WHERE npc_id IN (102, 103) AND affection_state = -1;";
                Assert.AreEqual(2L, Convert.ToInt64(cmd.ExecuteScalar()));

                // R01 bersih dari tbl_activities & tbl_dialogue_nodes
                cmd.CommandText = "SELECT COUNT(*) FROM tbl_activities WHERE survey_ref LIKE '%R01%';";
                Assert.AreEqual(0L, Convert.ToInt64(cmd.ExecuteScalar()));
                cmd.CommandText = "SELECT COUNT(*) FROM tbl_dialogue_nodes WHERE dialogue_text LIKE '%R01%';";
                Assert.AreEqual(0L, Convert.ToInt64(cmd.ExecuteScalar()));
            }

            // Integritas tautan graf node 14000-19399 + 11010-11012
            var allNodeIds = new HashSet<int>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT node_id FROM tbl_dialogue_nodes;";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) allNodeIds.Add(Convert.ToInt32(r[0]));
                }
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT node_id, next_dialogue_id, alt_next_node_id FROM tbl_dialogue_nodes WHERE (node_id BETWEEN 14000 AND 19399) OR node_id IN (11010, 11011, 11012);";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int nid = Convert.ToInt32(r["node_id"]);
                        int nxt = r["next_dialogue_id"] != DBNull.Value ? Convert.ToInt32(r["next_dialogue_id"]) : 0;
                        int alt = r["alt_next_node_id"] != DBNull.Value ? Convert.ToInt32(r["alt_next_node_id"]) : 0;
                        Assert.IsTrue(nxt == 0 || allNodeIds.Contains(nxt), $"Node {nid} next_dialogue_id {nxt} tidak ditemukan.");
                        Assert.IsTrue(alt == 0 || allNodeIds.Contains(alt), $"Node {nid} alt_next_node_id {alt} tidak ditemukan.");
                    }
                }
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT option_id, node_id, next_node_id FROM tbl_dialogue_options WHERE option_id BETWEEN 14000 AND 19299;";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int oid = Convert.ToInt32(r["option_id"]);
                        int nid = Convert.ToInt32(r["node_id"]);
                        int nxt = r["next_node_id"] != DBNull.Value ? Convert.ToInt32(r["next_node_id"]) : 0;
                        Assert.IsTrue(allNodeIds.Contains(nid), $"Option {oid} node_id {nid} tidak ditemukan.");
                        Assert.IsTrue(nxt == 0 || allNodeIds.Contains(nxt), $"Option {oid} next_node_id {nxt} tidak ditemukan.");
                    }
                }
            }
        }
    }

    [Test]
    public void TerapkanSemuaSeed_IsiDatabaseTetap()
    {
        string tmp = Path.Combine(Path.GetTempPath(), "semua_seed_" + Guid.NewGuid().ToString("N") + ".db");
        File.Copy(DbPath, tmp);
        try
        {
            DatabaseMigrationEditor.ApplySurveyMigrationToDatabase(tmp, DatabaseMigrationEditor.SeedFiles());
            foreach (string tabel in new[] { "tbl_dialogue_nodes", "tbl_dialogue_options", "tbl_events", "tbl_activities", "tbl_balance_config" })
                CollectionAssert.AreEqual(Baris(DbPath, tabel), Baris(tmp, tabel), tabel);
        }
        finally
        {
            SQLiteConnection.ClearAllPools();
            try { File.Delete(tmp); } catch (IOException) { }
        }
    }

    /// <summary>Semua kolom tiap baris; akhir baris disamakan.</summary>
    private static List<string> Baris(string db, string tabel)
    {
        var rows = new List<string>();
        using (var conn = new SQLiteConnection("Data Source=" + db + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = new SQLiteCommand("SELECT * FROM " + tabel + ";", conn))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                {
                    var kolom = new string[r.FieldCount];
                    for (int i = 0; i < kolom.Length; i++) kolom[i] = r[i].ToString().Replace("\r", "");
                    rows.Add(string.Join("|", kolom));
                }
        }
        rows.Sort(StringComparer.Ordinal);
        return rows;
    }

    [Test]
    public void T5_HeadlessSimulation_EventLog_IdenticalAcrossTwoRuns()
    {
        var dataset = SimEventDatasetLoader.LoadDefault();
        Assert.IsTrue(dataset.events.Count > 0, "SimEventDataset harus memuat event dari game_database.db.");

        var cfg = BalanceConfig.CreateDefaults(suppressWarnings: true);
        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT config_key, value FROM tbl_balance_config;";
                var dt = new DataTable();
                using (var r = cmd.ExecuteReader()) dt.Load(r);
                cfg.LoadFromDataTable(dt);
            }
        }
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();
        cfg.BindActivityCatalog(catalog);

        foreach (SurveyArchetype arc in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var r1 = HeadlessSimulationRunner.Run60Days(arc, catalog, cfg, 60, dataset);
            var r2 = HeadlessSimulationRunner.Run60Days(arc, catalog, cfg, 60, dataset);

            Assert.IsTrue(r1.eventLog.Count > 0, $"[{arc}] eventLog 60 hari tidak boleh kosong.");
            Assert.AreEqual(r1.eventLog.Count, r2.eventLog.Count, $"[{arc}] Jumlah log event harus identik antara 2 run.");
            for (int i = 0; i < r1.eventLog.Count; i++)
            {
                Assert.AreEqual(r1.eventLog[i].day, r2.eventLog[i].day, $"[{arc}] baris log #{i} day beda.");
                Assert.AreEqual(r1.eventLog[i].block, r2.eventLog[i].block, $"[{arc}] baris log #{i} block beda.");
                Assert.AreEqual(r1.eventLog[i].triggerPoint, r2.eventLog[i].triggerPoint, $"[{arc}] baris log #{i} TP beda.");
                Assert.AreEqual(r1.eventLog[i].eventId, r2.eventLog[i].eventId, $"[{arc}] baris log #{i} eventId beda.");
                Assert.AreEqual(r1.eventLog[i].mode, r2.eventLog[i].mode, $"[{arc}] baris log #{i} mode beda.");
                Assert.AreEqual(r1.eventLog[i].startNodeId, r2.eventLog[i].startNodeId, $"[{arc}] baris log #{i} startNode beda.");
                CollectionAssert.AreEqual(r1.eventLog[i].chosenOptionIds, r2.eventLog[i].chosenOptionIds, $"[{arc}] baris log #{i} pilihan beda.");
            }
        }
    }

    private static void CollectColumn(SQLiteConnection conn, string sql, HashSet<string> target, Regex regex)
    {
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = sql;
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    string val = r[0] != DBNull.Value ? r[0].ToString() : "";
                    if (string.IsNullOrWhiteSpace(val)) continue;
                    if (regex == null)
                    {
                        target.Add(val.Trim());
                    }
                    else
                    {
                        foreach (Match m in regex.Matches(val))
                        {
                            target.Add(m.Groups[1].Value.Trim());
                        }
                    }
                }
            }
        }
    }
}
#endif
