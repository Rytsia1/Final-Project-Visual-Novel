#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>
/// Verifikasi Fase 7n (st_ea2_kabar_dari_rumah.md):
/// - Seluruh 23 kasus uji BVA (T1-T23, Lampiran D) untuk Arc Edelweiss Beat 2 ST-EA2 (1511) + Fallback (1516)
/// - Config ea2_min_gx = 45, adaptasi cadangan Malam H25-28 (S10), penanda HUD karakter "Arc 2/3"
/// - Simulasi 60 hari 4 arketipe: gate 45 tetap butuh aktivitas sosial; Balanced & PureSocial mencapai GX 45 di H24; Softlock = 0
/// </summary>
[TestFixture]
public class Fase7nStEa2EdelweissBvaTests
{
    private BalanceConfig _cfg;
    private Dictionary<string, ActivityDefinition> _catalog;
    private SimEventDataset _dataset;

    private static string DbPath => Path.Combine(Application.streamingAssetsPath, "game_database.db");

    [SetUp]
    public void SetUp()
    {
        CalendarDays.ResetToDefault();
        NpcPresence.ResetToDefault();
        _cfg = new BalanceConfig();
        _catalog = new Dictionary<string, ActivityDefinition>(StringComparer.OrdinalIgnoreCase);

        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT config_key, value FROM tbl_balance_config;";
                var dt = new DataTable();
                using (var r = cmd.ExecuteReader()) dt.Load(r);
                _cfg.LoadFromDataTable(dt);
            }
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM tbl_activities WHERE is_enabled = 1;";
                var dt = new DataTable();
                using (var r = cmd.ExecuteReader()) dt.Load(r);
                foreach (DataRow row in dt.Rows)
                {
                    var def = ActivityDefinition.FromDataRow(row);
                    _catalog[def.activityCode] = def;
                }
            }
        }

        _cfg.BindActivityCatalog(_catalog);
        SimEventDatasetLoader.SyncCalendarDaysFromSqliteFile(DbPath);
        SimEventDatasetLoader.SyncNpcPresenceFromSqliteFile(DbPath);
        _dataset = SimEventDatasetLoader.LoadFromSqliteFile(DbPath);
    }

    private SimEventRuntime NewEligibleRuntime(int day = 24, SimTimeBlock block = SimTimeBlock.Siang)
    {
        var state = SimState.CreateNewGame(_cfg);
        state.day = day;
        state.timeBlock = block;
        state.mh = 50;
        state.globalRumorLevel = 0;
        var ed = state.FindRelation(104);
        ed.affectionState = 2;
        ed.guanxiScore = _cfg.Ea2MinGx;
        ed.lonelinessMeter = 10;

        var rt = new SimEventRuntime
        {
            state = state,
            cfg = _cfg,
            catalog = _catalog,
            dataset = _dataset,
            policy = new SimEventPolicy { archetype = SurveyArchetype.Balanced },
            completedEvents = { 104 } // event awal sudah lewat; satu titik cek = satu event cerita
        };
        rt.flags["ur01_admin_done"] = 1;
        rt.flags["card_collected"] = 1;
        rt.flags["ea1_done"] = 1;
        return rt;
    }

    private int RouteNext(int routerNodeId, SimEventRuntime rt)
    {
        Assert.IsTrue(_dataset.nodesById.TryGetValue(routerNodeId, out var node), $"Node router {routerNodeId} harus ada.");
        return SimConditionEvaluator.Evaluate(node.conditionExpr, rt.BuildConditionData())
            ? node.nextDialogueId
            : node.altNextNodeId;
    }

    [Test]
    public void StEa2_GatesWindowBurnoutPriorityCoexistenceAndFallback_T1ToT9_T21_T22()
    {
        // T1: GX:104 = 44 vs 45 pada H24 Siang
        var rt1a = NewEligibleRuntime(24, SimTimeBlock.Siang);
        rt1a.state.FindRelation(104).guanxiScore = _cfg.Ea2MinGx - 1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt1a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511),
            "T1: GX:104 = 44 tidak boleh memicu 1511.");

        var rt1b = NewEligibleRuntime(24, SimTimeBlock.Siang);
        Assert.IsTrue(SimEventRunner.TryTrigger(rt1b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511 && x.mode == EventLogMode.FULL),
            "T1: GX:104 = 45 wajib memicu 1511.");

        // T2: rumor_level = 1 vs 2
        var rt2a = NewEligibleRuntime(24, SimTimeBlock.Siang);
        rt2a.state.globalRumorLevel = 1;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt2a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511 && x.mode == EventLogMode.FULL));
        var rt2b = NewEligibleRuntime(24, SimTimeBlock.Siang);
        rt2b.state.globalRumorLevel = 2;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt2b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511));

        // T3: LN:104 = 39 vs 40
        var rt3a = NewEligibleRuntime(24, SimTimeBlock.Siang);
        rt3a.state.FindRelation(104).lonelinessMeter = 39;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt3a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511 && x.mode == EventLogMode.FULL));
        var rt3b = NewEligibleRuntime(24, SimTimeBlock.Siang);
        rt3b.state.FindRelation(104).lonelinessMeter = 40;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt3b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511));

        // T4: MH = 14 vs 15
        var rt4a = NewEligibleRuntime(24, SimTimeBlock.Siang);
        rt4a.state.mh = _cfg.WithdrawnMhBelow - 1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt4a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511));
        var rt4b = NewEligibleRuntime(24, SimTimeBlock.Siang);
        rt4b.state.mh = _cfg.WithdrawnMhBelow;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt4b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511 && x.mode == EventLogMode.FULL));

        // T5 & T21: H24 Siang terpicu; ONCE tidak terpicu lagi di H25 Malam; H25 Malam jalan sebagai cadangan bila H24 lewat
        var rt5 = NewEligibleRuntime(24, SimTimeBlock.Siang);
        Assert.IsTrue(SimEventRunner.TryTrigger(rt5, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511 && x.mode == EventLogMode.FULL));
        rt5.state.day = 25;
        rt5.state.timeBlock = SimTimeBlock.Malam;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt5, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511), "T21: 1511 ONCE.");

        // T6: ea1_done tidak ada (ea1_missed) -> EA2 tidak terpicu & TIDAK ADA fallback EA2 (1516)
        var rt6 = NewEligibleRuntime(24, SimTimeBlock.Siang);
        rt6.flags.Remove("ea1_done");
        rt6.flags["ea1_missed"] = 1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt6, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511));
        rt6.state.day = 28;
        rt6.state.timeBlock = SimTimeBlock.Malam;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt6, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511 || x.eventId == 1516),
            "T6: bila EA1 terlewat, tidak boleh ada EA2 maupun fallback EA2.");

        // T7 & T22: Burnout H24 menunda ke H25 Malam; bila Burnout sampai H28 Malam -> fallback 1516 set ea2_missed
        var rt7 = NewEligibleRuntime(24, SimTimeBlock.Siang);
        rt7.state.isBurnedOut = true;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt7, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511));
        rt7.state.day = 25;
        rt7.state.timeBlock = SimTimeBlock.Malam;
        rt7.state.isBurnedOut = false;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt7, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511 && x.mode == EventLogMode.FULL),
            "T7: Burnout H24 menunda EA2 ke H25 Malam.");

        var rt22 = NewEligibleRuntime(28, SimTimeBlock.Malam);
        rt22.state.isBurnedOut = true;
        var f22 = SimEventRunner.TryTrigger(rt22, EventTriggerPoint.BLOCK_START);
        Assert.IsFalse(f22.Any(x => x.eventId == 1511));
        Assert.IsTrue(f22.Any(x => x.eventId == 1516 && x.mode == EventLogMode.FULL), "T22: Fallback 1516 wajib terpicu di H28 Malam.");
        Assert.AreEqual(1, rt22.flags.GetValueOrDefault("ea2_missed"));
        Assert.AreEqual(0, rt22.flags.GetValueOrDefault("ea2_done"));

        // T8: EA2 (1511, P=60) mendahului kandidat LH1 (1520, P=60) / YM1 (1530, P=60) pada H25 Malam (urut event_id ASC)
        var dsT8 = new SimEventDataset();
        foreach (var ev in _dataset.events) dsT8.AddEvent(ev);
        foreach (var nd in _dataset.nodesById.Values) dsT8.AddNode(nd);
        foreach (var list in _dataset.optionsByNode.Values) foreach (var o in list) dsT8.AddOption(o);
        dsT8.AddEvent(new SimEventDef { eventId = 1520, priority = 60, minDay = 25, maxDay = 29, timeBlock = "Malam", dayType = "Any", minMh = 0, maxMh = 100, minPh = 0, maxPh = 100, triggerPoint = "BLOCK_START", repeatMode = "ONCE", conditionExpr = "DAY == 25", isEnabled = true });
        dsT8.AddEvent(new SimEventDef { eventId = 1530, priority = 60, minDay = 25, maxDay = 29, timeBlock = "Malam", dayType = "Any", minMh = 0, maxMh = 100, minPh = 0, maxPh = 100, triggerPoint = "BLOCK_START", repeatMode = "ONCE", conditionExpr = "DAY == 25", isEnabled = true });
        dsT8.SortEvents();
        var rt8 = NewEligibleRuntime(25, SimTimeBlock.Malam);
        rt8.completedEvents.Add(104); // Hari 4 sudah selesai sebelum Hari 25
        rt8.dataset = dsT8;
        var f8 = SimEventRunner.TryTrigger(rt8, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1511, f8.First(x => x.mode == EventLogMode.FULL).eventId, "T8: EA2 (1511) harus maju pertama di H25 Malam.");

        // T9: EA2 H24 Siang, lalu 1455 H24 Malam -> keduanya terpicu tanpa konflik
        var rt9 = NewEligibleRuntime(24, SimTimeBlock.Siang);
        Assert.IsTrue(SimEventRunner.TryTrigger(rt9, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1511 && x.mode == EventLogMode.FULL));
        rt9.state.timeBlock = SimTimeBlock.Malam;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt9, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1455 && x.mode == EventLogMode.FULL),
            "T9: Event 1455 di H24 Malam tetap terpicu setelah EA2 di H24 Siang.");
    }

    [Test]
    public void StEa2_BranchesStatsCallbacksAndNightAdaptation_T10ToT20()
    {
        // T10: Pilihan 1A lalu 1bA -> ea2_desak, GX -2
        var rt10 = NewEligibleRuntime(24, SimTimeBlock.Siang);
        int gx10 = rt10.state.FindRelation(104).guanxiScore;
        rt10.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16714 ? 16701 : nid == 16717 ? 16711 : (int?)null;
        SimEventRunner.TryTrigger(rt10, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt10.flags.GetValueOrDefault("ea2_desak"), "T10: ea2_desak set.");
        Assert.AreEqual(gx10 - 2, rt10.state.FindRelation(104).guanxiScore, "T10: GX(104) harus -2.");
        Assert.AreEqual(1, rt10.flags.GetValueOrDefault("ea2_done"));

        // T11 & T14A: Pilihan 1B + 2A (jujur) -> ea2_duduk (+1 GX, +1 CE), ea2_jujur (+3 GX) => total +4 GX, +1 CE, tanpa ea2_berhenti
        var rt11 = NewEligibleRuntime(24, SimTimeBlock.Siang);
        int gx11 = rt11.state.FindRelation(104).guanxiScore;
        int ce11 = rt11.state.ce;
        rt11.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16714 ? 16702 : nid == 16734 ? 16721 : (int?)null;
        SimEventRunner.TryTrigger(rt11, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt11.flags.GetValueOrDefault("ea2_duduk"));
        Assert.AreEqual(0, rt11.flags.GetValueOrDefault("ea2_berhenti"), "T11: 1B tidak boleh set ea2_berhenti.");
        Assert.AreEqual(1, rt11.flags.GetValueOrDefault("ea2_jujur"));
        Assert.AreEqual(gx11 + 4, rt11.state.FindRelation(104).guanxiScore, "T11/T14A: total GX +4.");
        Assert.AreEqual(ce11 + 1, rt11.state.ce, "T11: CE +1.");

        // T12 & T14C: Pilihan 1A lalu 1bB + 2C (bertanya) -> ea2_duduk & ea2_berhenti (+1 GX, +1 CE) + 2C (+4 GX) => total +5 GX, +1 CE
        var rt12 = NewEligibleRuntime(24, SimTimeBlock.Siang);
        int gx12 = rt12.state.FindRelation(104).guanxiScore;
        int ce12 = rt12.state.ce;
        rt12.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16714 ? 16701 : nid == 16717 ? 16712 : nid == 16734 ? 16723 : (int?)null;
        SimEventRunner.TryTrigger(rt12, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt12.flags.GetValueOrDefault("ea2_duduk"));
        Assert.AreEqual(1, rt12.flags.GetValueOrDefault("ea2_berhenti"), "T12: 1bB wajib set ea2_berhenti.");
        Assert.AreEqual(1, rt12.flags.GetValueOrDefault("ea2_tanya_maunya"));
        Assert.AreEqual(gx12 + 5, rt12.state.FindRelation(104).guanxiScore, "T12/T14C: total GX +5.");
        Assert.AreEqual(ce12 + 1, rt12.state.ce);
        Assert.AreEqual(16721, RouteNext(16720, rt12), "T12: baris 'melirik' (16721) tampil saat ea2_berhenti.");

        // T14B: Pilihan 1B + 2B (meyakinkan) -> total GX +1
        var rt14b = NewEligibleRuntime(24, SimTimeBlock.Siang);
        int gx14b = rt14b.state.FindRelation(104).guanxiScore;
        rt14b.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16714 ? 16702 : nid == 16734 ? 16722 : (int?)null;
        SimEventRunner.TryTrigger(rt14b, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt14b.flags.GetValueOrDefault("ea2_yakinkan"));
        Assert.AreEqual(gx14b + 1, rt14b.state.FindRelation(104).guanxiScore, "T14B: total GX +1.");

        // T13: Pilihan 1C -> ea2_pergi, GX +1
        var rt13 = NewEligibleRuntime(24, SimTimeBlock.Siang);
        int gx13 = rt13.state.FindRelation(104).guanxiScore;
        rt13.policy.pickOptionOverride = (eid, nid, opts, st, cf) => nid == 16714 ? 16703 : (int?)null;
        SimEventRunner.TryTrigger(rt13, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt13.flags.GetValueOrDefault("ea2_pergi"));
        Assert.AreEqual(gx13 + 1, rt13.state.FindRelation(104).guanxiScore, "T13: GX +1.");

        // T15-T20: Router callback & adaptasi cadangan H25-28
        var rtCb = NewEligibleRuntime(24, SimTimeBlock.Siang);
        // T15: ea1_tanya_mama vs ea1_biarkan_mama (router 16711)
        Assert.AreEqual(16713, RouteNext(16711, rtCb));
        rtCb.flags["ea1_tanya_mama"] = 1;
        Assert.AreEqual(16712, RouteNext(16711, rtCb));
        // T16: ea1_tukar (routers 16704, 16730, 16773)
        Assert.AreEqual(16706, RouteNext(16704, rtCb));
        Assert.AreEqual(16732, RouteNext(16730, rtCb));
        Assert.AreEqual(16775, RouteNext(16773, rtCb));
        rtCb.flags["ea1_tukar"] = 1;
        Assert.AreEqual(16705, RouteNext(16704, rtCb));
        Assert.AreEqual(16731, RouteNext(16730, rtCb));
        Assert.AreEqual(16774, RouteNext(16773, rtCb));
        // T17: ea1_konkret / ea1_ulang -> baris engsel (router 16716 -> 16718)
        Assert.AreEqual(16717, RouteNext(16716, rtCb));
        rtCb.flags["ea1_konkret"] = 1;
        Assert.AreEqual(16718, RouteNext(16716, rtCb));
        // T18: lb20_belajar (router 16725 -> 16726)
        Assert.AreEqual(16727, RouteNext(16725, rtCb));
        rtCb.flags["lb20_belajar"] = 1;
        Assert.AreEqual(16726, RouteNext(16725, rtCb));
        // T19: LP = @lp_tier1 - 1 vs @lp_tier1 (router 16723 -> 16724)
        rtCb.state.lp = _cfg.LpTier1 - 1;
        Assert.AreEqual(16725, RouteNext(16723, rtCb));
        rtCb.state.lp = _cfg.LpTier1;
        Assert.AreEqual(16724, RouteNext(16723, rtCb));
        // T20: H24 Siang vs H25 Malam (routers 16700, 16707, 16727)
        rtCb.state.day = 24;
        Assert.AreEqual(16702, RouteNext(16700, rtCb), "T20: H24 pakai stempel waktu 11.52-14.02.");
        Assert.AreEqual(16709, RouteNext(16707, rtCb), "T20: H24 pakai baris perpustakaan libur.");
        Assert.AreEqual(16729, RouteNext(16727, rtCb), "T20: H24 pakai cahaya jendela berkawat.");
        rtCb.state.day = 25;
        Assert.AreEqual(16701, RouteNext(16700, rtCb), "T20: H25-28 pakai stempel waktu 17.52-20.02.");
        Assert.AreEqual(16708, RouteNext(16707, rtCb), "T20: H25-28 pakai baris perpustakaan UTS.");
        Assert.AreEqual(16728, RouteNext(16727, rtCb), "T20: H25-28 pakai lampu jalan jendela berkawat.");

        // HUD karakter Edelweiss penanda arc "2/3"
        Assert.AreEqual("Arc 2/3", NPCRelationCardUI.FormatArcBadge(104, true, false, true, false));
        Assert.AreEqual("Arc 1/3 (Terlewat)", NPCRelationCardUI.FormatArcBadge(104, true, false, false, true));
    }

    [Test]
    public void StEa2_Simulation60Days_AllFourArchetypes_And_Day24GxCheck_T23()
    {
        foreach (SurveyArchetype arc in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var res = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, _dataset);
            Assert.AreEqual(0, res.maxConsecutiveSoftlockDays, $"T23 [{arc}]: Softlock wajib 0.");

            bool ea1Done = res.finalFlags.GetValueOrDefault("ea1_done") >= 1;
            bool ea2Done = res.finalFlags.GetValueOrDefault("ea2_done") >= 1;
            bool ea2Missed = res.finalFlags.GetValueOrDefault("ea2_missed") >= 1;

            if (!ea1Done)
            {
                Assert.IsFalse(ea2Done, $"T23 [{arc}]: Tanpa ea1_done tidak boleh menyelesaikan EA2.");
                Assert.IsFalse(ea2Missed, $"T23 [{arc}]: Tanpa ea1_done tidak boleh ada fallback ea2_missed.");
            }
            else
            {
                Assert.IsTrue(ea2Done ^ ea2Missed, $"T23 [{arc}]: Dengan ea1_done harus tepat satu dari ea2_done atau ea2_missed.");
            }

            // Pemeriksaan khusus T23: Balanced dan PureSocial mencapai GX(104) >= 45 pada H24
            if (arc == SurveyArchetype.Balanced || arc == SurveyArchetype.PureSocial)
            {
                var r24 = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 24, _dataset);
                int idxEd = Array.FindIndex(r24.npcNames, n => n != null && n.IndexOf("Edelweiss", StringComparison.OrdinalIgnoreCase) >= 0);
                Assert.GreaterOrEqual(idxEd, 0, "NPC Edelweiss harus ada pada laporan simulasi.");
                int gx104Day24 = r24.finalGuanxi[idxEd];
                Assert.GreaterOrEqual(gx104Day24, _cfg.Ea2MinGx,
                    $"T23 [{arc}]: GX Edelweiss pada Hari 24 ({gx104Day24}) wajib >= {_cfg.Ea2MinGx}.");
                Assert.IsTrue(ea2Done, $"T23 [{arc}]: Arketipe sosial/seimbang wajib menuntaskan EA2.");
            }
        }
    }
}
#endif
