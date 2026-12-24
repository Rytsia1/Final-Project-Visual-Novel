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
/// Verifikasi Fase 7m (st_ea1_yang_selalu_hadir.md):
/// - Seluruh 17 kasus uji BVA (T1-T17, Lampiran D) untuk Arc Edelweiss Beat 1 ST-EA1 (1510) + Fallback (1515)
/// - Config ea1_min_gx = 30, variabel RUMOR/RUMOR_LEVEL di evaluator kondisi
/// - Penanda HUD karakter NPCRelationCardUI ("Arc 1/3" / "Arc: Terlewat")
/// - Simulasi 60 hari 4 arketipe: gate 30 tetap butuh aktivitas sosial, target 05 lulus, Softlock = 0
/// </summary>
[TestFixture]
public class Fase7mStEa1EdelweissBvaTests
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

    private SimEventRuntime NewEligibleRuntime(int day = 13, SimTimeBlock block = SimTimeBlock.Siang)
    {
        var state = SimState.CreateNewGame(_cfg);
        state.day = day;
        state.timeBlock = block;
        state.mh = 50;
        state.globalRumorLevel = 0;
        var ed = state.FindRelation(104);
        ed.affectionState = 1;
        ed.guanxiScore = _cfg.Ea1MinGx;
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
    public void StEa1_GatesWindowBurnoutOnePerDayAndFallback_T1ToT8_T15_T16()
    {
        // T1: GX:104 = 29 vs 30 pada H13 Siang
        var rt1a = NewEligibleRuntime(13, SimTimeBlock.Siang);
        rt1a.state.FindRelation(104).guanxiScore = _cfg.Ea1MinGx - 1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt1a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1510),
            "T1: GX:104 = 29 tidak boleh memicu 1510.");

        var rt1b = NewEligibleRuntime(13, SimTimeBlock.Siang);
        Assert.IsTrue(SimEventRunner.TryTrigger(rt1b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1510 && x.mode == EventLogMode.FULL),
            "T1: GX:104 = 30 wajib memicu 1510.");

        // T2: rumor_level = 1 vs 2
        var rt2a = NewEligibleRuntime(13, SimTimeBlock.Siang);
        rt2a.state.globalRumorLevel = 1;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt2a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1510 && x.mode == EventLogMode.FULL),
            "T2: RUMOR = 1 wajib memicu 1510.");

        var rt2b = NewEligibleRuntime(13, SimTimeBlock.Siang);
        rt2b.state.globalRumorLevel = 2;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt2b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1510),
            "T2: RUMOR = 2 tidak boleh memicu 1510.");

        // T3: LN:104 = 39 vs 40
        var rt3a = NewEligibleRuntime(13, SimTimeBlock.Siang);
        rt3a.state.FindRelation(104).lonelinessMeter = 39;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt3a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1510 && x.mode == EventLogMode.FULL),
            "T3: LN:104 = 39 wajib memicu 1510.");

        var rt3b = NewEligibleRuntime(13, SimTimeBlock.Siang);
        rt3b.state.FindRelation(104).lonelinessMeter = 40;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt3b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1510),
            "T3: LN:104 = 40 tidak boleh memicu 1510.");

        // T4: MH = 14 vs 15 (withdrawn_mh_below)
        var rt4a = NewEligibleRuntime(13, SimTimeBlock.Siang);
        rt4a.state.mh = _cfg.WithdrawnMhBelow - 1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt4a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1510),
            "T4: MH = 14 tidak boleh memicu 1510.");

        var rt4b = NewEligibleRuntime(13, SimTimeBlock.Siang);
        rt4b.state.mh = _cfg.WithdrawnMhBelow;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt4b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1510 && x.mode == EventLogMode.FULL),
            "T4: MH = 15 wajib memicu 1510.");

        // T5 & T15: H13 Siang terpicu, lalu ONCE tidak terpicu lagi di H15 Malam
        var rt5 = NewEligibleRuntime(13, SimTimeBlock.Siang);
        Assert.IsTrue(SimEventRunner.TryTrigger(rt5, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1510 && x.mode == EventLogMode.FULL));
        rt5.state.day = 15;
        rt5.state.timeBlock = SimTimeBlock.Malam;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt5, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1510),
            "T15: 1510 ONCE tidak boleh terpicu ulang di H15 Malam.");

        // T5 cadangan H15 Malam + S10 router malam (16600 -> 16601)
        var rt5Res = NewEligibleRuntime(15, SimTimeBlock.Malam);
        Assert.AreEqual(16601, RouteNext(16600, rt5Res), "S10: Cadangan Malam memakai pembuka malam (16601).");
        Assert.IsTrue(SimEventRunner.TryTrigger(rt5Res, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1510 && x.mode == EventLogMode.FULL),
            "T5: H15 Malam berfungsi sebagai cadangan bila H13-H14 terlewat.");

        // T6 & T16: Burnout aktif H13-H16 -> 1510 tertunda, jendela habis -> fallback 1515 set ea1_missed tanpa ea1_done
        var rt6 = NewEligibleRuntime(13, SimTimeBlock.Siang);
        rt6.state.isBurnedOut = true;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt6, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1510));
        rt6.state.day = 14;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt6, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1510));
        rt6.state.day = 16;
        rt6.state.timeBlock = SimTimeBlock.Malam;
        var fFb = SimEventRunner.TryTrigger(rt6, EventTriggerPoint.BLOCK_START);
        Assert.IsFalse(fFb.Any(x => x.eventId == 1510), "T6: 1510 tidak terpicu saat Burnout.");
        Assert.IsTrue(fFb.Any(x => x.eventId == 1515 && x.mode == EventLogMode.FULL), "T16: Fallback 1515 wajib terpicu saat jendela habis.");
        Assert.AreEqual(1, rt6.flags.GetValueOrDefault("ea1_missed"), "T16: Fallback wajib menyetel ea1_missed.");
        Assert.AreEqual(0, rt6.flags.GetValueOrDefault("ea1_done"), "T16: Fallback tidak boleh menyetel ea1_done.");

        // T7: PRESENT:104 benar sepanjang H13-H16
        for (int d = 13; d <= 16; d++)
        {
            Assert.IsTrue(NpcPresence.IsPresent(104, d), $"T7: Edelweiss (104) harus PRESENT pada H{d}.");
        }

        // T8: MS2 (1501) sudah selesai di H16 Pagi -> 1510 tidak boleh jatuh di H16 Malam (1 story event per hari)
        var rt8 = NewEligibleRuntime(16, SimTimeBlock.Malam);
        rt8.completedEvents.Add(1501);
        var f8 = SimEventRunner.TryTrigger(rt8, EventTriggerPoint.BLOCK_START);
        Assert.IsFalse(f8.Any(x => x.eventId == 1510), "T8: 1510 tidak boleh jatuh H16 Malam bila MS2 (1501) sudah terjadi.");
    }

    [Test]
    public void StEa1_CallbacksBranchesStatsAndArcBadge_T9ToT14()
    {
        // T9: Callback pintu 1490 (dr_ea1_ambil / _tawar_lagi / _biarkan / tidak ada)
        var rt9 = NewEligibleRuntime(13, SimTimeBlock.Siang);
        Assert.AreEqual(16607, RouteNext(16605, rt9));
        Assert.AreEqual(16609, RouteNext(16607, rt9));
        Assert.AreEqual(16611, RouteNext(16609, rt9), "T9: Tanpa flag pintu langsung ke 16611.");

        rt9.flags["dr_ea1_ambil"] = 1;
        Assert.AreEqual(16606, RouteNext(16605, rt9), "T9: dr_ea1_ambil -> 16606.");
        rt9.flags.Clear();
        rt9.flags["dr_ea1_tawar_lagi"] = 1;
        Assert.AreEqual(16608, RouteNext(16607, rt9), "T9: dr_ea1_tawar_lagi -> 16608.");
        rt9.flags.Clear();
        rt9.flags["dr_ea1_biarkan"] = 1;
        Assert.AreEqual(16610, RouteNext(16609, rt9), "T9: dr_ea1_biarkan -> 16610.");

        // T10: Pilihan 1A lalu 1bA -> ea1_ulang & ea1_konkret set, GX +5, CE +1, router 16620 -> 16621
        var rt10 = NewEligibleRuntime(13, SimTimeBlock.Siang);
        int gx0 = rt10.state.FindRelation(104).guanxiScore;
        int ce0 = rt10.state.ce;
        rt10.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16613 ? 16601 : nid == 16615 ? 16611 : nid == 16666 ? 16621 : (int?)null;
        SimEventRunner.TryTrigger(rt10, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt10.flags.GetValueOrDefault("ea1_ulang"), "T10: ea1_ulang wajib set.");
        Assert.AreEqual(1, rt10.flags.GetValueOrDefault("ea1_konkret"), "T10: ea1_konkret wajib set.");
        Assert.AreEqual(1, rt10.flags.GetValueOrDefault("ea1_tanya_mama"), "T14: Pilihan 2A set ea1_tanya_mama.");
        Assert.AreEqual(1, rt10.flags.GetValueOrDefault("ea1_done"), "ea1_done wajib set.");
        Assert.AreEqual(gx0 + 5, rt10.state.FindRelation(104).guanxiScore, "T10: GX(104) wajib +5.");
        Assert.AreEqual(ce0 + 1, rt10.state.ce, "T10: CE wajib +1.");
        Assert.AreEqual(16621, RouteNext(16620, rt10), "T10: baris pembuka 'kedua' (16621) tampil saat ea1_ulang.");

        // T11: Pilihan 1A lalu 1bB -> ea1_mundur set, GX +1, CE +0
        var rt11 = NewEligibleRuntime(13, SimTimeBlock.Siang);
        int gx11 = rt11.state.FindRelation(104).guanxiScore;
        int ce11 = rt11.state.ce;
        rt11.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16613 ? 16601 : nid == 16615 ? 16612 : nid == 16666 ? 16622 : (int?)null;
        SimEventRunner.TryTrigger(rt11, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt11.flags.GetValueOrDefault("ea1_mundur"), "T11: ea1_mundur wajib set.");
        Assert.AreEqual(1, rt11.flags.GetValueOrDefault("ea1_biarkan_mama"), "T14: Pilihan 2B set ea1_biarkan_mama.");
        Assert.AreEqual(gx11 + 1, rt11.state.FindRelation(104).guanxiScore, "T11: GX(104) wajib +1.");
        Assert.AreEqual(ce11, rt11.state.ce, "T11: CE tidak berubah.");

        // T12: Pilihan 1C -> ea1_tukar set, GX +4, snack_stock tidak berkurang
        var rt12 = NewEligibleRuntime(13, SimTimeBlock.Siang);
        rt12.state.snackStock = 3;
        int gx12 = rt12.state.FindRelation(104).guanxiScore;
        rt12.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16613 ? 16603 : nid == 16666 ? 16622 : (int?)null;
        SimEventRunner.TryTrigger(rt12, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt12.flags.GetValueOrDefault("ea1_tukar"), "T12: ea1_tukar wajib set.");
        Assert.AreEqual(gx12 + 4, rt12.state.FindRelation(104).guanxiScore, "T12: GX(104) wajib +4.");
        Assert.AreEqual(3, rt12.state.snackStock, "T12: snack_stock tidak boleh berkurang.");

        // T13: LP < @lp_tier1 di Adegan 2B (router 16625 -> 16627 vs 16626)
        var rt13 = NewEligibleRuntime(13, SimTimeBlock.Siang);
        rt13.state.lp = _cfg.LpTier1 - 1;
        Assert.AreEqual(16627, RouteNext(16625, rt13), "T13: LP < @lp_tier1 ke 16627.");
        rt13.state.lp = _cfg.LpTier1;
        Assert.AreEqual(16626, RouteNext(16625, rt13), "T13: LP >= @lp_tier1 ke 16626.");

        // HUD karakter Edelweiss penanda arc "1/3" / "Terlewat"
        Assert.AreEqual("Arc 1/3", NPCRelationCardUI.FormatArcBadge(104, true, false));
        Assert.AreEqual("Arc: Terlewat", NPCRelationCardUI.FormatArcBadge(104, false, true));
        Assert.IsNull(NPCRelationCardUI.FormatArcBadge(101, true, false));
    }

    [Test]
    public void StEa1_Simulation60Days_AllFourArchetypes_T17()
    {
        foreach (SurveyArchetype arc in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var res = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, _dataset);
            Assert.AreEqual(0, res.maxConsecutiveSoftlockDays, $"T17 [{arc}]: Softlock wajib 0.");

            bool done = res.finalFlags.GetValueOrDefault("ea1_done") >= 1;
            bool missed = res.finalFlags.GetValueOrDefault("ea1_missed") >= 1;
            Assert.IsTrue(done ^ missed, $"T17 [{arc}]: Harus tepat satu dari ea1_done ({done}) atau ea1_missed ({missed}).");

            // Arketipe tanpa aktivitas sosial (PureAcademic, Penyendiri) tidak boleh melewati gate GX 30 hanya dari dialog
            if (arc == SurveyArchetype.PureAcademic || arc == SurveyArchetype.Penyendiri)
            {
                Assert.IsFalse(done, $"T17 [{arc}]: Arketipe non-sosial tidak boleh melewati gate EA1 hanya lewat dialog.");
                Assert.IsTrue(missed, $"T17 [{arc}]: Arketipe non-sosial harus masuk jalur fallback ea1_missed.");
            }
        }
    }
}
#endif
