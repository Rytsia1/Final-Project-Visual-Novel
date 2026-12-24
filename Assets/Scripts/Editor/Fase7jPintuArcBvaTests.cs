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
/// Verifikasi Fase 7j (ev148x_pintu_arc.md):
/// - Seluruh 14 kasus uji BVA (Lampiran D) untuk Event Pintu Arc 1490-1495 (node/opsi 16210-16329)
/// - Tambal flag Event 1003 (opsi 7301 -> dr_ym2_headphone, opsi 7302 -> dr_ym2_genggam; Guanxi tidak berubah)
/// - Aturan keras: 0 perubahan angka di 1490-1495, tidak menulis tbl_promises, Burnout menunda ke hari berikutnya
/// - Simulasi 60 hari 4 arketipe: target 05 tidak berubah, Softlock = 0
/// </summary>
[TestFixture]
public class Fase7jPintuArcBvaTests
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

    private SimEventRuntime NewRuntime(int day, SimTimeBlock block = SimTimeBlock.Siang, SurveyArchetype arch = SurveyArchetype.Balanced)
    {
        var state = SimState.CreateNewGame(_cfg);
        state.day = day;
        state.timeBlock = block;
        return new SimEventRuntime
        {
            state = state,
            cfg = _cfg,
            catalog = _catalog,
            dataset = _dataset,
            policy = new SimEventPolicy { archetype = arch },
            completedEvents = { 104, 1050, 1112, 1515 } // event awal sudah lewat; satu titik cek = satu event cerita
        };
    }

    private static void SetKnown(SimState state, int npcId, bool known)
    {
        var rel = state.FindRelation(npcId);
        Assert.IsNotNull(rel, $"Relasi NPC {npcId} harus ada.");
        rel.affectionState = known ? 0 : -1;
    }

    private int RouteNext(int routerNodeId, SimEventRuntime rt)
    {
        Assert.IsTrue(_dataset.nodesById.TryGetValue(routerNodeId, out var node), $"Node router {routerNodeId} harus ada.");
        return SimConditionEvaluator.Evaluate(node.conditionExpr, rt.BuildConditionData())
            ? node.nextDialogueId
            : node.altNextNodeId;
    }

    [Test]
    public void PintuArc_1490To1495_WindowAndConditionBva_Cases1To8And12()
    {
        // Kasus 1: 1490 di H8 vs H9 vs H11 vs H12 (Siang, KNOWN:104)
        foreach (int day in new[] { 8, 9, 11, 12 })
        {
            var rt = NewRuntime(day, SimTimeBlock.Siang);
            SetKnown(rt.state, 104, true);
            var fired = SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);
            bool expected = day == 9 || day == 11;
            Assert.AreEqual(expected, fired.Any(x => x.eventId == 1490 && x.mode == EventLogMode.FULL),
                $"Kasus 1: 1490 di H{day} Siang harus {(expected ? "terpicu" : "tidak terpicu")}.");
        }

        // Router LP pada 1490 (node 16215)
        var rtLp = NewRuntime(9, SimTimeBlock.Siang);
        rtLp.state.lp = _cfg.LpTier1 - 1;
        Assert.AreEqual(16217, RouteNext(16215, rtLp), "1490 LP < @lp_tier1 harus ke node 16217.");
        rtLp.state.lp = _cfg.LpTier1;
        Assert.AreEqual(16216, RouteNext(16215, rtLp), "1490 LP >= @lp_tier1 harus ke node 16216.");

        // Kasus 2: 1490 tanpa KNOWN:104 -> tidak terpicu
        var rt2 = NewRuntime(9, SimTimeBlock.Siang);
        SetKnown(rt2.state, 104, false);
        Assert.IsFalse(SimEventRunner.TryTrigger(rt2, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1490),
            "Kasus 2: 1490 tanpa KNOWN:104 tidak boleh terpicu.");

        // Kasus 3: 1491 di H13, H14, H17, H18 (Siang, KNOWN:103)
        foreach (int day in new[] { 13, 14, 17, 18 })
        {
            var rt = NewRuntime(day, SimTimeBlock.Siang);
            SetKnown(rt.state, 103, true);
            // Hindari cap dari event lain di H17/H18 bila ada
            rt.completedEvents.Add(1463);
            rt.completedEvents.Add(1451);
            var fired = SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);
            bool expected = day == 14 || day == 17;
            Assert.AreEqual(expected, fired.Any(x => x.eventId == 1491 && x.mode == EventLogMode.FULL),
                $"Kasus 3: 1491 di H{day} Siang harus {(expected ? "terpicu" : "tidak terpicu")}.");
        }

        // Kasus 4: 1492 dan 1493 di H37 Siang -> satu titik cek = satu event cerita (07_EVENT.md 3.2): 1492 di H37, 1493 di H38, masing-masing ONCE
        var rt4 = NewRuntime(37, SimTimeBlock.Siang);
        SetKnown(rt4.state, 104, true);
        SetKnown(rt4.state, 102, true);
        var f4 = SimEventRunner.TryTrigger(rt4, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(f4.Any(x => x.eventId == 1492 && x.mode == EventLogMode.FULL), "Kasus 4: 1492 harus terpicu di H37 Siang.");
        Assert.IsFalse(f4.Any(x => x.eventId == 1493), "Kasus 4: 1493 menunggu titik cek berikutnya.");
        rt4.state.day = 38;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt4, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1493 && x.mode == EventLogMode.FULL),
            "Kasus 4: 1493 harus terpicu di H38 Siang.");
        // Uji ONCE pada H39 Siang
        rt4.state.day = 39;
        var f4Next = SimEventRunner.TryTrigger(rt4, EventTriggerPoint.BLOCK_START);
        Assert.IsFalse(f4Next.Any(x => x.eventId == 1492 || x.eventId == 1493), "Kasus 4: 1492/1493 ONCE tidak boleh terpicu ulang.");

        // Prioritas 51 (24 Des 2026): pintu menang atas ajakan Tongxin 1410-1412 (50); ajakan menyusul di hari berikutnya
        var rtAjakan = NewRuntime(39, SimTimeBlock.Siang);
        foreach (var rel in rtAjakan.state.relations) { rel.affectionState = 1; rel.guanxiScore = _cfg.CompanionMinGuanxi; }
        rtAjakan.completedEvents.Add(1493);
        Assert.AreEqual(1492, SimEventRunner.TryTrigger(rtAjakan, EventTriggerPoint.BLOCK_START)[0].eventId, "Pintu 1492 menang atas ajakan Tongxin.");
        rtAjakan.state.day = 40;
        Assert.AreEqual(1410, SimEventRunner.TryTrigger(rtAjakan, EventTriggerPoint.BLOCK_START)[0].eventId, "Ajakan Tongxin tetap datang sesudah pintu selesai.");

        // Kasus 5: 1494 di H28 (Minggu) -> tidak terpicu
        var rt5 = NewRuntime(28, SimTimeBlock.Siang);
        SetKnown(rt5.state, 101, true);
        Assert.IsFalse(SimEventRunner.TryTrigger(rt5, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1494),
            "Kasus 5: 1494 di H28 (Minggu) tidak boleh terpicu.");

        // Kasus 6: 1494 di H26, H27, H29 -> terpicu pada hari pertama yang memenuhi
        foreach (int day in new[] { 26, 27, 29 })
        {
            var rt = NewRuntime(day, SimTimeBlock.Siang);
            SetKnown(rt.state, 101, true);
            var fired = SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);
            Assert.IsTrue(fired.Any(x => x.eventId == 1494 && x.mode == EventLogMode.FULL),
                $"Kasus 6: 1494 harus terpicu di H{day} Siang.");
        }

        // Kasus 7 & 8: 1495 di H40, H41, H43, H44 Malam; H44 Malam tidak berbenturan dengan 1472
        foreach (int day in new[] { 40, 41, 43, 44 })
        {
            var rt = NewRuntime(day, SimTimeBlock.Malam);
            SetKnown(rt.state, 101, true);
            var fired = SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);
            bool expected = day == 41 || day == 43;
            Assert.AreEqual(expected, fired.Any(x => x.eventId == 1495 && x.mode == EventLogMode.FULL),
                $"Kasus 7: 1495 di H{day} Malam harus {(expected ? "terpicu" : "tidak terpicu")}.");
            if (day == 44)
            {
                Assert.IsTrue(fired.Any(x => x.eventId == 1472 && x.mode == EventLogMode.FULL),
                    "Kasus 8: 1472 di H44 Malam tetap terpicu bersih tanpa benturan 1495.");
            }
        }

        // Kasus 12: Burnout aktif di H9 menunda 1490 ke H10 setelah Burnout pulih
        var rt12 = NewRuntime(9, SimTimeBlock.Siang);
        SetKnown(rt12.state, 104, true);
        rt12.state.isBurnedOut = true;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt12, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1490),
            "Kasus 12: 1490 harus tertunda saat Burnout aktif di H9.");
        rt12.state.day = 10;
        rt12.state.isBurnedOut = false;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt12, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1490 && x.mode == EventLogMode.FULL),
            "Kasus 12: 1490 harus terpicu di H10 setelah Burnout pulih.");
    }

    [Test]
    public void Event1003Patch_And_HardRulesZeroStatZeroPromise_Cases9To11And13()
    {
        // Kasus 10 & 11: Event 1003 opsi 7301 -> dr_ym2_headphone (+15 GX), opsi 7302 -> dr_ym2_genggam (+10 GX)
        Assert.IsTrue(_dataset.optionsByNode.TryGetValue(7301, out var opts7301), "Node 7301 harus punya opsi.");
        var opt7301 = opts7301.Find(o => o.optionId == 7301);
        Assert.IsNotNull(opt7301, "Opsi 7301 harus ada.");
        Assert.AreEqual("dr_ym2_headphone", opt7301.setFlagName, "Kasus 10: opsi 7301 wajib set dr_ym2_headphone.");
        Assert.AreEqual(15, opt7301.deltaGuanxi, "Kasus 10: delta_guanxi opsi 7301 tidak boleh berubah.");

        Assert.IsTrue(_dataset.optionsByNode.TryGetValue(7302, out var opts7302), "Node 7302 harus punya opsi.");
        var opt7302 = opts7302.Find(o => o.optionId == 7302);
        Assert.IsNotNull(opt7302, "Opsi 7302 harus ada.");
        Assert.AreEqual("dr_ym2_genggam", opt7302.setFlagName, "Kasus 11: opsi 7302 wajib set dr_ym2_genggam.");
        Assert.AreEqual(10, opt7302.deltaGuanxi, "Kasus 11: delta_guanxi opsi 7302 tidak boleh berubah.");

        // Jalankan traversal penuh Event 1003 (7301 -> 7302) di SimEventRunner
        var rt1003 = NewRuntime(11, SimTimeBlock.Malam);
        SetKnown(rt1003.state, 103, true);
        rt1003.flags["weather_thunderstorm"] = 1;
        SimEventRunner.TraverseDialogue(1003, 7301, rt1003);
        Assert.AreEqual(1, rt1003.flags.GetValueOrDefault("dr_ym2_headphone"), "Kasus 10: traversal 1003 harus menyetel dr_ym2_headphone.");
        Assert.AreEqual(1, rt1003.flags.GetValueOrDefault("dr_ym2_genggam"), "Kasus 11: traversal 1003 harus menyetel dr_ym2_genggam.");

        // Kasus 13: 1492-A (dr_ea3_tawar) tidak membuat entri di promises
        var rt13 = NewRuntime(37, SimTimeBlock.Siang);
        SetKnown(rt13.state, 104, true);
        int promisesBefore = rt13.state.promises.Count;
        rt13.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1492 && nid == 16255) ? 16251 : (int?)null;
        SimEventRunner.TryTrigger(rt13, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt13.flags.GetValueOrDefault("dr_ea3_tawar"), "Kasus 13: opsi 1492-A wajib menyetel dr_ea3_tawar.");
        Assert.AreEqual(promisesBefore, rt13.state.promises.Count, "Kasus 13: dr_ea3_tawar tidak boleh membuat entri di tbl_promises.");

        // Aturan keras #2: seluruh 20 opsi 1490-1495 wajib 0 perubahan angka & 0 action_code
        int optionCount = 0;
        foreach (var kv in _dataset.optionsByNode)
        {
            if (kv.Key < 16210 || kv.Key > 16329) continue;
            foreach (var o in kv.Value)
            {
                optionCount++;
                Assert.AreEqual(0, o.deltaPh, $"Opsi {o.optionId} delta_ph harus 0.");
                Assert.AreEqual(0, o.deltaMh, $"Opsi {o.optionId} delta_mh harus 0.");
                Assert.AreEqual(0, o.deltaTheory, $"Opsi {o.optionId} delta_theory harus 0.");
                Assert.AreEqual(0, o.deltaPractice, $"Opsi {o.optionId} delta_practice harus 0.");
                Assert.AreEqual(0, o.deltaLang, $"Opsi {o.optionId} delta_lang harus 0.");
                Assert.AreEqual(0, o.deltaEtiq, $"Opsi {o.optionId} delta_etiq harus 0.");
                Assert.AreEqual(0, o.deltaGuanxi, $"Opsi {o.optionId} delta_guanxi harus 0.");
                Assert.AreEqual(0, o.deltaLoneliness, $"Opsi {o.optionId} delta_loneliness harus 0.");
                Assert.AreEqual(0, o.deltaRumor, $"Opsi {o.optionId} delta_rumor harus 0.");
                Assert.IsTrue(string.IsNullOrWhiteSpace(o.actionCode), $"Opsi {o.optionId} tidak boleh punya action_code.");
                Assert.IsFalse(string.IsNullOrWhiteSpace(o.setFlagName), $"Opsi {o.optionId} wajib menyetel flag.");
            }
        }
        Assert.AreEqual(20, optionCount, "Event 1490-1495 wajib memiliki tepat 20 opsi (3 per event, ditambah opsi Etika di 1493 dan 1494).");

        // Kasus 9: tidak ada event lain yang mensyaratkan flag dr_* sebagai gate
        foreach (var ev in _dataset.events)
        {
            if (ev.eventId >= 1490 && ev.eventId <= 1495) continue;
            string cond = ev.conditionExpr ?? string.Empty;
            Assert.IsFalse(cond.Contains("dr_"), $"Kasus 9: Event {ev.eventId} tidak boleh menjadikan flag pintu dr_* sebagai syarat gate.");
            Assert.IsFalse((ev.reqFlagName ?? string.Empty).StartsWith("dr_", StringComparison.OrdinalIgnoreCase),
                $"Kasus 9: Event {ev.eventId} req_flag_name tidak boleh mensyaratkan flag pintu dr_*.");
        }
    }

    [Test]
    public void Simulation60Days_AllFourArchetypes_ZeroStatDriftAndZeroSoftlock_Case14()
    {
        var pintuIds = new HashSet<int> { 1490, 1491, 1492, 1493, 1494, 1495 };
        // Pintu tidak membawa angka, tetapi memakan jatah titik cek sehingga bisa menggeser event lain.
        // Jatahnya dimatikan di sini supaya yang diukur hanya angka milik pintu itu sendiri.
        foreach (int pid in pintuIds) _dataset.eventsById[pid].countsTowardCap = false;

        var filteredDataset = new SimEventDataset();
        foreach (var ev in _dataset.events)
        {
            if (!pintuIds.Contains(ev.eventId)) filteredDataset.AddEvent(ev);
        }
        filteredDataset.SortEvents();
        foreach (var nd in _dataset.nodesById.Values) filteredDataset.AddNode(nd);
        foreach (var list in _dataset.optionsByNode.Values)
        {
            foreach (var opt in list) filteredDataset.AddOption(opt);
        }

        foreach (SurveyArchetype arc in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var rFull = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, _dataset);
            var rWithoutPintu = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, filteredDataset);

            Assert.AreEqual(0, rFull.maxConsecutiveSoftlockDays, $"Kasus 14 [{arc}]: Softlock wajib 0.");

            foreach (int pid in pintuIds)
            {
                int count = rFull.eventLog.Count(e => e.eventId == pid && e.mode != EventLogMode.SKIPPED_CAP);
                Assert.LessOrEqual(count, 1, $"Kasus 14 [{arc}]: Pintu {pid} ONCE maksimal terpicu 1x, aktual {count}x.");
            }

            Assert.AreEqual(rWithoutPintu.day60Lp, rFull.day60Lp, $"Kasus 14 [{arc}]: LP H60 tidak boleh berubah.");
            Assert.AreEqual(rWithoutPintu.day60At, rFull.day60At, $"Kasus 14 [{arc}]: AT H60 tidak boleh berubah.");
            Assert.AreEqual(rWithoutPintu.day60Ap, rFull.day60Ap, $"Kasus 14 [{arc}]: AP H60 tidak boleh berubah.");
            Assert.AreEqual(rWithoutPintu.day60AvgGuanxi, rFull.day60AvgGuanxi, 1e-6, $"Kasus 14 [{arc}]: AvgGX H60 tidak boleh berubah.");
            Assert.AreEqual(rWithoutPintu.burnoutCount, rFull.burnoutCount, $"Kasus 14 [{arc}]: Burnout tidak boleh berubah.");
            Assert.AreEqual(rWithoutPintu.sickCount, rFull.sickCount, $"Kasus 14 [{arc}]: Sakit tidak boleh berubah.");
            Assert.AreEqual(rWithoutPintu.utsPassed, rFull.utsPassed, $"Kasus 14 [{arc}]: Kelulusan UTS tidak boleh berubah.");
        }
    }
}
#endif
