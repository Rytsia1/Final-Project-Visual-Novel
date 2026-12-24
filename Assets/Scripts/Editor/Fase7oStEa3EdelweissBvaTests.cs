#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

/// <summary>
/// Verifikasi Fase 7o (st_ea3_dijemput.md):
/// - Seluruh 28 kasus uji BVA (T1-T28, Lampiran D) untuk Arc Edelweiss Beat 3 ST-EA3 (1512) + Fallback (1517)
/// - Config ea3_min_gx = 60, konsumsi 2 blok Siang+Malam (ADVANCE_TO:EndOfDay) untuk T10,
///   aturan 1 story event per hari (T8), penanda HUD karakter "Arc 3/3" & "Arc 2/3 (Sebagian)"
/// - Simulasi 60 hari 4 arketipe (T28): Softlock = 0 dan audit ketercapaian GX(104) >= 60 pada H41-48
/// </summary>
[TestFixture]
public class Fase7oStEa3EdelweissBvaTests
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

    private SimEventRuntime NewEligibleRuntime(int day = 41, SimTimeBlock block = SimTimeBlock.Siang)
    {
        var state = SimState.CreateNewGame(_cfg);
        state.day = day;
        state.timeBlock = block;
        state.mh = 60;
        state.globalRumorLevel = 0;
        var ed = state.FindRelation(104);
        ed.affectionState = 2;
        ed.guanxiScore = _cfg.Ea3MinGx;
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
        rt.flags["ea2_done"] = 1;
        return rt;
    }

    private int RouteNext(int routerNodeId, SimEventRuntime rt)
    {
        Assert.IsTrue(_dataset.nodesById.TryGetValue(routerNodeId, out var node), $"Node router {routerNodeId} harus ada.");
        return SimConditionEvaluator.Evaluate(node.conditionExpr, rt.BuildConditionData())
            ? node.nextDialogueId
            : node.altNextNodeId;
    }

    private SimEventDataset CloneDatasetWithExtraEvent(SimEventDef extra)
    {
        var ds = new SimEventDataset();
        foreach (var ev in _dataset.events) ds.AddEvent(ev);
        foreach (var nd in _dataset.nodesById.Values) ds.AddNode(nd);
        foreach (var list in _dataset.optionsByNode.Values) foreach (var o in list) ds.AddOption(o);
        ds.AddEvent(extra);
        ds.SortEvents();
        return ds;
    }

    [Test]
    public void StEa3_GatesWindowBurnoutPriorityAndFallback_T1ToT9_T26_T27()
    {
        // T1: GX:104 = 59 vs 60 pada H41 Siang
        var rt1a = NewEligibleRuntime(41, SimTimeBlock.Siang);
        rt1a.state.FindRelation(104).guanxiScore = _cfg.Ea3MinGx - 1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt1a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512),
            "T1: GX:104 = 59 tidak boleh memicu 1512.");

        var rt1b = NewEligibleRuntime(41, SimTimeBlock.Siang);
        Assert.IsTrue(SimEventRunner.TryTrigger(rt1b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512 && x.mode == EventLogMode.FULL),
            "T1: GX:104 = 60 wajib memicu 1512.");

        // T2: rumor_level = 1 vs 2
        var rt2a = NewEligibleRuntime(41, SimTimeBlock.Siang);
        rt2a.state.globalRumorLevel = 1;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt2a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512 && x.mode == EventLogMode.FULL));
        var rt2b = NewEligibleRuntime(41, SimTimeBlock.Siang);
        rt2b.state.globalRumorLevel = 2;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt2b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512));

        // T3: LN:104 = 39 vs 40
        var rt3a = NewEligibleRuntime(41, SimTimeBlock.Siang);
        rt3a.state.FindRelation(104).lonelinessMeter = 39;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt3a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512 && x.mode == EventLogMode.FULL));
        var rt3b = NewEligibleRuntime(41, SimTimeBlock.Siang);
        rt3b.state.FindRelation(104).lonelinessMeter = 40;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt3b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512));

        // T4: MH = 14 vs 15 (Menarik Diri)
        var rt4a = NewEligibleRuntime(41, SimTimeBlock.Siang);
        rt4a.state.mh = _cfg.WithdrawnMhBelow - 1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt4a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512));
        var rt4b = NewEligibleRuntime(41, SimTimeBlock.Siang);
        rt4b.state.mh = _cfg.WithdrawnMhBelow;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt4b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512 && x.mode == EventLogMode.FULL));

        // T5: H41, H42, H48 Siang terpicu; H43 Siang (hari kerja) tidak terpicu
        foreach (int validDay in new[] { 41, 42, 48 })
        {
            var rtDay = NewEligibleRuntime(validDay, SimTimeBlock.Siang);
            Assert.IsTrue(SimEventRunner.TryTrigger(rtDay, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512 && x.mode == EventLogMode.FULL),
                $"T5: H{validDay} Siang harus memicu 1512.");
        }
        var rt43 = NewEligibleRuntime(43, SimTimeBlock.Siang);
        Assert.IsFalse(SimEventRunner.TryTrigger(rt43, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512),
            "T5: H43 Siang (hari kerja) tidak boleh memicu 1512.");

        // T6: ea2_done tidak ada (ea2_missed) -> EA3 tidak terpicu & TIDAK ADA fallback EA3 (1517)
        var rt6 = NewEligibleRuntime(41, SimTimeBlock.Siang);
        rt6.flags.Remove("ea2_done");
        rt6.flags["ea2_missed"] = 1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt6, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512));
        rt6.state.day = 48;
        rt6.state.timeBlock = SimTimeBlock.Malam;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt6, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512 || x.eventId == 1517),
            "T6: Bila EA2 terlewat, tidak boleh ada EA3 maupun fallback EA3.");

        // T7 & T27: Burnout H41 menunda ke H42 Siang; bila Burnout sampai H48 -> fallback 1517 set ea3_missed
        var rt7 = NewEligibleRuntime(41, SimTimeBlock.Siang);
        rt7.state.isBurnedOut = true;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt7, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512));
        rt7.state.day = 42;
        rt7.state.isBurnedOut = false;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt7, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512 && x.mode == EventLogMode.FULL),
            "T7: Burnout H41 menunda EA3 ke cadangan H42 Siang.");

        var rt27 = NewEligibleRuntime(48, SimTimeBlock.Malam);
        rt27.state.isBurnedOut = true;
        var f27 = SimEventRunner.TryTrigger(rt27, EventTriggerPoint.BLOCK_START);
        Assert.IsFalse(f27.Any(x => x.eventId == 1512));
        Assert.IsTrue(f27.Any(x => x.eventId == 1517 && x.mode == EventLogMode.FULL && x.startNodeId == 16895),
            "T27: Fallback 1517 wajib terpicu di H48 Malam.");
        Assert.AreEqual(1, rt27.flags.GetValueOrDefault("ea3_missed"));
        Assert.AreEqual(0, rt27.flags.GetValueOrDefault("ea3_done"));

        // T8: Main story (1502, priority 88) pada H41 Pagi atau H41 Siang mendahului EA3; EA3 bergeser ke H42 Siang
        var dsT8Same = CloneDatasetWithExtraEvent(new SimEventDef
        {
            eventId = 1502, priority = 88, minDay = 41, maxDay = 41, timeBlock = "Siang", dayType = "Any",
            minMh = 0, maxMh = 100, minPh = 0, maxPh = 100, triggerPoint = "BLOCK_START", repeatMode = "ONCE",
            conditionExpr = "DAY == 41", isEnabled = true
        });
        var rt8a = NewEligibleRuntime(41, SimTimeBlock.Siang);
        rt8a.dataset = dsT8Same;
        var f8a = SimEventRunner.TryTrigger(rt8a, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(f8a.Any(x => x.eventId == 1502 && x.mode == EventLogMode.FULL), "T8: MS3 (88) harus maju dulu.");
        Assert.IsFalse(f8a.Any(x => x.eventId == 1512 && x.mode == EventLogMode.FULL), "T8: EA3 tidak boleh tayang di hari yang sama dengan MS3.");
        rt8a.state.day = 42;
        rt8a.state.timeBlock = SimTimeBlock.Siang;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt8a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512 && x.mode == EventLogMode.FULL),
            "T8: EA3 harus bergeser ke cadangan H42 Siang.");

        var dsT8Pagi = CloneDatasetWithExtraEvent(new SimEventDef
        {
            eventId = 1503, priority = 88, minDay = 41, maxDay = 41, timeBlock = "Pagi", dayType = "Any",
            minMh = 0, maxMh = 100, minPh = 0, maxPh = 100, triggerPoint = "BLOCK_START", repeatMode = "ONCE",
            conditionExpr = "DAY == 41", isEnabled = true
        });
        var rt8b = NewEligibleRuntime(41, SimTimeBlock.Pagi);
        rt8b.dataset = dsT8Pagi;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt8b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1503 && x.mode == EventLogMode.FULL));
        rt8b.state.timeBlock = SimTimeBlock.Siang;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt8b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512),
            "T8 lintas blok: MS4 di H41 Pagi harus menunda EA3 di H41 Siang.");
        rt8b.state.day = 42;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt8b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512 && x.mode == EventLogMode.FULL),
            "T8 lintas blok: EA3 terpicu di cadangan H42 Siang.");

        // T9: EA3 H41 Siang (P=60) menang atas 1479 "Pesan Antar" (P=48); 1479 tidak terpicu hari itu
        var rt9 = NewEligibleRuntime(41, SimTimeBlock.Siang);
        var f9 = SimEventRunner.TryTrigger(rt9, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(f9.Any(x => x.eventId == 1512 && x.mode == EventLogMode.FULL), "T9: 1512 harus menang di H41 Siang.");
        Assert.IsFalse(f9.Any(x => x.eventId == 1479 && x.mode == EventLogMode.FULL), "T9: 1479 tidak boleh terpicu di H41 Siang.");
        Assert.AreEqual(0, rt9.flags.GetValueOrDefault("mn41_batal"), "T9: mn41_batal tidak boleh diset.");
        Assert.AreEqual(0, rt9.flags.GetValueOrDefault("mn41_pesan"), "T9: mn41_pesan tidak boleh diset.");

        // T26: ONCE tidak terpicu dua kali di H42 atau H48
        rt9.state.day = 42;
        rt9.state.timeBlock = SimTimeBlock.Siang;
        rt9.consumedEveningByEventAction = false;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt9, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512), "T26: 1512 ONCE tidak boleh terpicu lagi di H42.");
        rt9.state.day = 48;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt9, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512), "T26: 1512 ONCE tidak boleh terpicu lagi di H48.");
    }

    [Test]
    public void StEa3_TwoBlockConsumptionShiftsEvent1495_T10()
    {
        // Skenario 1: EA3 di H41 Siang mengonsumsi Malam (ADVANCE_TO:EndOfDay) -> 1495 (H41-43 Malam) bergeser ke H42 Malam
        var rt1 = NewEligibleRuntime(41, SimTimeBlock.Siang);
        rt1.state.FindRelation(101).affectionState = 1; // KNOWN:101 untuk 1495

        var fSiang41 = SimEventRunner.TryTrigger(rt1, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(fSiang41.Any(x => x.eventId == 1512 && x.mode == EventLogMode.FULL), "T10a: 1512 terpicu di H41 Siang.");
        Assert.IsTrue(rt1.consumedEveningByEventAction, "T10a: 1512 wajib menandai blok Malam H41 terpakai.");
        Assert.IsFalse(rt1.completedEvents.Contains(1495), "T10a: 1495 tidak boleh ikut terpicu pada H41.");

        // Lanjut H42 Malam -> 1495 terpicu bersih di H42 Malam
        rt1.consumedEveningByEventAction = false;
        rt1.consumedSlotByEventAction = false;
        rt1.state.day = 42;
        rt1.state.timeBlock = SimTimeBlock.Malam;
        var fMalam42 = SimEventRunner.TryTrigger(rt1, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(fMalam42.Any(x => x.eventId == 1495 && x.mode == EventLogMode.FULL),
            "T10a: Pintu 1495 harus bergeser dan terpicu pada H42 Malam.");

        // Skenario 2: EA3 tertunda ke H42 Siang (Burnout H41 Siang) -> 1495 terpicu di H41 Malam (atau H43 Malam)
        var rt2 = NewEligibleRuntime(41, SimTimeBlock.Siang);
        rt2.state.FindRelation(101).affectionState = 1;
        rt2.state.isBurnedOut = true;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt2, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512));
        Assert.IsFalse(rt2.consumedEveningByEventAction);

        rt2.state.isBurnedOut = false;
        rt2.state.timeBlock = SimTimeBlock.Malam;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt2, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1495 && x.mode == EventLogMode.FULL),
            "T10b: Bila EA3 bergeser ke H42, 1495 dapat terpicu di H41 Malam.");

        rt2.state.day = 42;
        rt2.state.timeBlock = SimTimeBlock.Siang;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt2, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1512 && x.mode == EventLogMode.FULL),
            "T10b: EA3 kemudian terpicu di H42 Siang.");
    }

    [Test]
    public void StEa3_AllBranchesCallbacksStatsAndHudBadge_T11ToT25()
    {
        // T11: Pilihan 1A -> ea3_pergi; Adegan 2 tanpa "Di perpus" (router 16831 -> 16833)
        var rt11 = NewEligibleRuntime();
        rt11.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16819 ? 16801 : nid == 16846 ? 16812 : nid == 16873 ? 16821 : nid == 16877 ? 16831 : (int?)null;
        SimEventRunner.TryTrigger(rt11, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt11.flags.GetValueOrDefault("ea3_pergi"), "T11: ea3_pergi set.");
        Assert.AreEqual(0, rt11.flags.GetValueOrDefault("ea3_tanya_dulu"), "T11: ea3_tanya_dulu tidak set.");
        Assert.AreEqual(16833, RouteNext(16831, rt11), "T11: Adegan 2 tanpa baris Di perpus.");

        // T12: Pilihan 1B lalu 1bA -> ea3_tanya_dulu + ea3_pergi; "Aku bilang di perpus… Bibi." (16839 -> 16840)
        var rt12 = NewEligibleRuntime();
        rt12.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16819 ? 16802 : nid == 16822 ? 16804 : nid == 16846 ? 16812 : nid == 16873 ? 16821 : nid == 16877 ? 16831 : (int?)null;
        SimEventRunner.TryTrigger(rt12, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt12.flags.GetValueOrDefault("ea3_tanya_dulu"), "T12: ea3_tanya_dulu set.");
        Assert.AreEqual(1, rt12.flags.GetValueOrDefault("ea3_pergi"), "T12: ea3_pergi set.");
        Assert.AreEqual(16832, RouteNext(16831, rt12), "T12: Adegan 2 tampilkan baris 12.51 Di perpus.");
        Assert.AreEqual(16840, RouteNext(16839, rt12), "T12: Adegan 3 tampilkan 'Aku bilang di perpus… Bibi.'");

        // T13: Pilihan 1B lalu 1bB -> ea3_tidak_datang + ea3_percaya; Adegan 1X; ea3_missed; tanpa ea3_done; GX +0
        var rt13 = NewEligibleRuntime();
        int gx13 = rt13.state.FindRelation(104).guanxiScore;
        rt13.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16819 ? 16802 : nid == 16822 ? 16805 : (int?)null;
        SimEventRunner.TryTrigger(rt13, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt13.flags.GetValueOrDefault("ea3_tidak_datang"), "T13: ea3_tidak_datang set.");
        Assert.AreEqual(1, rt13.flags.GetValueOrDefault("ea3_percaya"), "T13: ea3_percaya set.");
        Assert.AreEqual(16827, RouteNext(16826, rt13), "T13: Adegan 1X tampilkan baris perpustakaan tutup 16.30.");
        Assert.AreEqual(1, rt13.flags.GetValueOrDefault("ea3_missed"), "T13: ea3_missed set.");
        Assert.AreEqual(0, rt13.flags.GetValueOrDefault("ea3_done"), "T13: ea3_done tidak boleh set.");
        Assert.AreEqual(gx13, rt13.state.FindRelation(104).guanxiScore, "T13: tidak ada efek angka.");

        // T14: Pilihan 1C -> ea3_tidak_datang tanpa ea3_percaya; Adegan 1X; ea3_missed
        var rt14 = NewEligibleRuntime();
        int gx14 = rt14.state.FindRelation(104).guanxiScore;
        rt14.policy.pickOptionOverride = (eid, nid, opts, st, cf) => nid == 16819 ? 16803 : (int?)null;
        SimEventRunner.TryTrigger(rt14, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt14.flags.GetValueOrDefault("ea3_tidak_datang"));
        Assert.AreEqual(0, rt14.flags.GetValueOrDefault("ea3_percaya"));
        Assert.AreEqual(16828, RouteNext(16826, rt14), "T14: Adegan 1X tanpa baris ea3_percaya.");
        Assert.AreEqual(1, rt14.flags.GetValueOrDefault("ea3_missed"));
        Assert.AreEqual(0, rt14.flags.GetValueOrDefault("ea3_done"));
        Assert.AreEqual(gx14, rt14.state.FindRelation(104).guanxiScore);

        // T15: Pilihan 3A lalu 3bB -> ea3_tawar_dulu + ea3_jemput; GX +4 - 1 = +3 (plus 4B=0, 5C=0 -> total +3)
        var rt15 = NewEligibleRuntime();
        int gx15 = rt15.state.FindRelation(104).guanxiScore;
        rt15.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16819 ? 16801 : nid == 16846 ? 16811 : nid == 16848 ? 16815 : nid == 16873 ? 16822 : nid == 16877 ? 16833 : (int?)null;
        SimEventRunner.TryTrigger(rt15, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt15.flags.GetValueOrDefault("ea3_tawar_dulu"));
        Assert.AreEqual(1, rt15.flags.GetValueOrDefault("ea3_jemput"));
        Assert.AreEqual(gx15 + 3, rt15.state.FindRelation(104).guanxiScore, "T15: 3A->3bB harus memberi +3 (4-1).");
        Assert.AreEqual(16853, RouteNext(16852, rt15), "T15: Baris 'Tadi kamu nawarin' muncul.");

        // T16: Pilihan 3B langsung -> ea3_jemput; GX +4; tanpa baris 'Tadi kamu nawarin'
        var rt16 = NewEligibleRuntime();
        int gx16 = rt16.state.FindRelation(104).guanxiScore;
        rt16.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16819 ? 16801 : nid == 16846 ? 16812 : nid == 16873 ? 16822 : nid == 16877 ? 16833 : (int?)null;
        SimEventRunner.TryTrigger(rt16, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(0, rt16.flags.GetValueOrDefault("ea3_tawar_dulu"));
        Assert.AreEqual(1, rt16.flags.GetValueOrDefault("ea3_jemput"));
        Assert.AreEqual(gx16 + 4, rt16.state.FindRelation(104).guanxiScore, "T16: 3B langsung harus memberi +4.");
        Assert.AreEqual(16854, RouteNext(16852, rt16), "T16: Tanpa baris 'Tadi kamu nawarin'.");

        // T17 & T18: ea2_tanya_maunya membuka 3D (16814) & 3bD (16817); Pilihan 3D -> ea3_pulang, GX +5
        var rt17No = NewEligibleRuntime();
        var opt3D = _dataset.optionsByNode[16846].First(o => o.optionId == 16814);
        var opt3bD = _dataset.optionsByNode[16848].First(o => o.optionId == 16817);
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt3D.conditionExpr, rt17No.BuildConditionData()), "T17: 3D terkunci tanpa ea2_tanya_maunya.");
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt3bD.conditionExpr, rt17No.BuildConditionData()), "T17: 3bD terkunci tanpa ea2_tanya_maunya.");

        var rt18 = NewEligibleRuntime();
        rt18.flags["ea2_tanya_maunya"] = 1;
        Assert.IsTrue(SimConditionEvaluator.Evaluate(opt3D.conditionExpr, rt18.BuildConditionData()), "T17: 3D terbuka dengan ea2_tanya_maunya.");
        Assert.IsTrue(SimConditionEvaluator.Evaluate(opt3bD.conditionExpr, rt18.BuildConditionData()), "T17: 3bD terbuka dengan ea2_tanya_maunya.");
        int gx18 = rt18.state.FindRelation(104).guanxiScore;
        rt18.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16819 ? 16801 : nid == 16846 ? 16814 : nid == 16873 ? 16822 : nid == 16877 ? 16833 : (int?)null;
        SimEventRunner.TryTrigger(rt18, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt18.flags.GetValueOrDefault("ea3_pulang"), "T18: ea3_pulang set.");
        Assert.AreEqual(gx18 + 5, rt18.state.FindRelation(104).guanxiScore, "T18: 3D memberi +5.");
        Assert.AreEqual(16858, RouteNext(16856, rt18), "T18: Jalur pulang menuju node 16858.");

        // T19-T21 & T24: Router callback (dr_ea3_tawar, d6_outing_accepted, LP tier1, dr_ea3_permen)
        var rtCb = NewEligibleRuntime();
        // T19: dr_ea3_tawar
        Assert.AreEqual(16838, RouteNext(16836, rtCb));
        rtCb.flags["dr_ea3_tawar"] = 1;
        Assert.AreEqual(16837, RouteNext(16836, rtCb));
        // T20: d6_outing_accepted (Adegan 1, 3B, 4)
        Assert.AreEqual(16817, RouteNext(16815, rtCb));
        Assert.AreEqual(16862, RouteNext(16860, rtCb));
        Assert.AreEqual(16867, RouteNext(16865, rtCb));
        rtCb.flags["d6_outing_accepted"] = 1;
        Assert.AreEqual(16816, RouteNext(16815, rtCb));
        Assert.AreEqual(16861, RouteNext(16860, rtCb));
        Assert.AreEqual(16866, RouteNext(16865, rtCb));
        // T21: LP = @lp_tier1 - 1 vs @lp_tier1 (Bibi, 我来接你, pesanan mi)
        rtCb.state.lp = _cfg.LpTier1 - 1;
        Assert.AreEqual(16809, RouteNext(16807, rtCb));
        Assert.AreEqual(16813, RouteNext(16811, rtCb));
        Assert.AreEqual(16852, RouteNext(16849, rtCb));
        Assert.AreEqual(16870, RouteNext(16868, rtCb));
        rtCb.state.lp = _cfg.LpTier1;
        Assert.AreEqual(16808, RouteNext(16807, rtCb));
        Assert.AreEqual(16812, RouteNext(16811, rtCb));
        Assert.AreEqual(16850, RouteNext(16849, rtCb));
        Assert.AreEqual(16869, RouteNext(16868, rtCb));
        // T24: dr_ea3_permen
        Assert.AreEqual(16889, RouteNext(16887, rtCb));
        rtCb.flags["dr_ea3_permen"] = 1;
        Assert.AreEqual(16888, RouteNext(16887, rtCb));

        // T22 & T23: Pilihan 4 (A +2 / B 0) & Pilihan 5 (A +3 / B +2 / C 0 + ea3_impas)
        var rt23b = NewEligibleRuntime();
        int gx23b = rt23b.state.FindRelation(104).guanxiScore;
        rt23b.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16819 ? 16801 : nid == 16846 ? 16813 : nid == 16873 ? 16821 : nid == 16877 ? 16832 : (int?)null;
        SimEventRunner.TryTrigger(rt23b, EventTriggerPoint.BLOCK_START); // 3C(+3) + 4A(+2) + 5B(+2) = +7
        Assert.AreEqual(1, rt23b.flags.GetValueOrDefault("ea3_mama_diam"));
        Assert.AreEqual(1, rt23b.flags.GetValueOrDefault("ea3_bayar"));
        Assert.AreEqual(1, rt23b.flags.GetValueOrDefault("ea3_rebut"));
        Assert.AreEqual(gx23b + 7, rt23b.state.FindRelation(104).guanxiScore, "T22/T23: 3C(+3)+4A(+2)+5B(+2) = +7.");
        Assert.AreEqual(16893, RouteNext(16891, rt23b), "T23: Tanpa ea3_impas tampilkan 'Utang jemput' (16893).");

        // T25: Jalur tertinggi (+10 dengan ea2_tanya_maunya, +9 tanpa) dan terendah (+2)
        var rtMax10 = NewEligibleRuntime();
        rtMax10.flags["ea2_tanya_maunya"] = 1;
        int gxMax10 = rtMax10.state.FindRelation(104).guanxiScore;
        rtMax10.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16819 ? 16801 : nid == 16846 ? 16814 : nid == 16873 ? 16821 : nid == 16877 ? 16831 : (int?)null;
        SimEventRunner.TryTrigger(rtMax10, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(gxMax10 + 10, rtMax10.state.FindRelation(104).guanxiScore, "T25: Tertinggi dengan ea2_tanya_maunya = +10.");
        Assert.AreEqual(1, rtMax10.flags.GetValueOrDefault("ea3_done"));
        Assert.AreEqual(1, rtMax10.flags.GetValueOrDefault("ea3_turun"));
        Assert.AreEqual(0, rtMax10.flags.GetValueOrDefault("ea3_missed"));

        var rtMax9 = NewEligibleRuntime();
        int gxMax9 = rtMax9.state.FindRelation(104).guanxiScore;
        rtMax9.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16819 ? 16801 : nid == 16846 ? 16812 : nid == 16873 ? 16821 : nid == 16877 ? 16831 : (int?)null;
        SimEventRunner.TryTrigger(rtMax9, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(gxMax9 + 9, rtMax9.state.FindRelation(104).guanxiScore, "T25: Tertinggi tanpa ea2_tanya_maunya = +9.");

        var rtMin2 = NewEligibleRuntime();
        int gxMin2 = rtMin2.state.FindRelation(104).guanxiScore;
        rtMin2.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16819 ? 16801 : nid == 16846 ? 16811 : nid == 16848 ? 16816 : nid == 16873 ? 16822 : nid == 16877 ? 16833 : (int?)null;
        SimEventRunner.TryTrigger(rtMin2, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(gxMin2 + 2, rtMin2.state.FindRelation(104).guanxiScore, "T25: Terendah jalur datang = +2.");
        Assert.AreEqual(16892, RouteNext(16891, rtMin2), "T23: Pilihan 5C menyetel ea3_impas dan menghapus 'Utang jemput' di Adegan 6.");

        // Penanda HUD karakter Edelweiss "Arc 3/3" & "Arc 2/3 (Sebagian)"
        Assert.AreEqual("Arc 3/3", NPCRelationCardUI.FormatArcBadge(104, true, false, true, false, true, false));
        Assert.AreEqual("Arc 2/3 (Sebagian)", NPCRelationCardUI.FormatArcBadge(104, true, false, true, false, false, true));
    }

    [Test]
    public void StEa3_Simulation60Days_AllFourArchetypes_And_Day41GxAudit_T28()
    {
        foreach (SurveyArchetype arc in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var res = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, _dataset);
            Assert.AreEqual(0, res.maxConsecutiveSoftlockDays, $"T28 [{arc}]: Softlock wajib 0.");

            bool ea2Done = res.finalFlags.GetValueOrDefault("ea2_done") >= 1;
            bool ea3Done = res.finalFlags.GetValueOrDefault("ea3_done") >= 1;
            bool ea3Missed = res.finalFlags.GetValueOrDefault("ea3_missed") >= 1;

            var r40 = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 40, _dataset);
            var r41 = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 41, _dataset);
            var r48 = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 48, _dataset);
            int idxEd = Array.FindIndex(r41.npcNames, n => n != null && n.IndexOf("Edelweiss", StringComparison.OrdinalIgnoreCase) >= 0);
            Assert.GreaterOrEqual(idxEd, 0);

            Debug.Log($"[T28 Audit] {arc}: GX104(H40)={r40.finalGuanxi[idxEd]}, GX104(H41)={r41.finalGuanxi[idxEd]}, GX104(H48)={r48.finalGuanxi[idxEd]} | ea2_done={ea2Done}, ea3_done={ea3Done}, ea3_missed={ea3Missed}");

            if (!ea2Done)
            {
                Assert.IsFalse(ea3Done, $"T28 [{arc}]: Tanpa ea2_done tidak boleh menyelesaikan EA3.");
                Assert.IsFalse(ea3Missed, $"T28 [{arc}]: Tanpa ea2_done tidak boleh ada fallback ea3_missed.");
            }
            else
            {
                Assert.IsTrue(ea3Done ^ ea3Missed, $"T28 [{arc}]: Dengan ea2_done harus tepat satu dari ea3_done atau ea3_missed.");
            }

            if (arc == SurveyArchetype.Balanced || arc == SurveyArchetype.PureSocial)
            {
                // Arc Yang Mei 24 Des (keputusan Dio): PureSocial boleh melewatkan EA3, hanya bila gate RUMOR < 2 yang menutupnya.
                bool ea3BlockedByRumor = arc == SurveyArchetype.PureSocial && res.maxGlobalRumorLevel >= 2;
                Assert.IsTrue(ea3Done || ea3BlockedByRumor,
                    $"T28 [{arc}]: Arketipe sosial/seimbang wajib menuntaskan EA3 (GX104 H40={r40.finalGuanxi[idxEd]}, H41={r41.finalGuanxi[idxEd]}, H48={r48.finalGuanxi[idxEd]}, gate={_cfg.Ea3MinGx}).");
            }
        }
    }

    private sealed class ConsoleTestCallbacks : ICallbacks
    {
        private int _passed, _failed, _skipped;
        private readonly List<string> _failures = new List<string>();
        private readonly List<string> _highlights = new List<string>();

        public void RunStarted(ITestAdaptor testsToRun) { }
        public void TestStarted(ITestAdaptor test) { }

        public void TestFinished(ITestResultAdaptor res)
        {
            if (res.HasChildren) return;
            if (res.TestStatus == TestStatus.Passed) _passed++;
            else if (res.TestStatus == TestStatus.Failed)
            {
                _failed++;
                _failures.Add($"[FAIL] {res.FullName}: {res.Message}");
            }
            else _skipped++;

            if (res.FullName.Contains("Fase7oStEa3EdelweissBvaTests") || res.FullName.Contains("Database_ContainsNoRealWorldBrandOrCityNames"))
            {
                _highlights.Add($"[{res.TestStatus}] {res.FullName} ({res.Duration:0.###}s) {res.Output?.Trim()}");
            }
        }

        public void RunFinished(ITestResultAdaptor result)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"<color=cyan>[EditModeTests]</color> TOTAL={_passed + _failed + _skipped} PASSED={_passed} FAILED={_failed} SKIPPED={_skipped}");
            foreach (var h in _highlights) sb.AppendLine("  " + h);
            foreach (var f in _failures) sb.AppendLine("  " + f);
            if (_failed > 0) Debug.LogError(sb.ToString());
            else Debug.Log(sb.ToString());
        }
    }

    [MenuItem("Game Debug/Tes/Run All EditMode Tests")]
    public static void RunAllEditModeTestsFromMenu()
    {
        var api = ScriptableObject.CreateInstance<TestRunnerApi>();
        api.RegisterCallbacks(new ConsoleTestCallbacks());
        api.Execute(new ExecutionSettings(new Filter { testMode = TestMode.EditMode }) { runSynchronously = true });
    }
}
#endif
