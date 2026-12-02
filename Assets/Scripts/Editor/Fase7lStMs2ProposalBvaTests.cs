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
/// Verifikasi Fase 7l (st_ms2_presentasi_proposal.md):
/// - Seluruh 20 kasus uji BVA (T1-T20, Lampiran D) untuk Main Story ST-MS2 (event_id 1501, node/opsi 16500-16599)
/// - Config ms2_at_min (38) & ms2_ap_min (36), alias response_code ARGUE_PUBLIC
/// - Janji ms2_janji_sumber (tenggat H17, ditepati via AK-03 -> +5 GX, ingkar di END_OF_DAY H17 -> -10 GX)
/// - Rumus hasil baik / cukup / buruk & pembaruan status HUD Proyek Bimbingan
/// - Simulasi 60 hari 4 arketipe: target 05 lulus, Softlock = 0, distribusi hasil tidak homogen
/// </summary>
[TestFixture]
public class Fase7lStMs2ProposalBvaTests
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

    private SimEventRuntime NewRuntime(int day, SimTimeBlock block = SimTimeBlock.Pagi, SurveyArchetype arch = SurveyArchetype.Balanced)
    {
        var state = SimState.CreateNewGame(_cfg);
        state.day = day;
        state.timeBlock = block;
        var rt = new SimEventRuntime
        {
            state = state,
            cfg = _cfg,
            catalog = _catalog,
            dataset = _dataset,
            policy = new SimEventPolicy { archetype = arch }
        };
        rt.flags["ur01_admin_done"] = 1;
        rt.flags["card_collected"] = 1;
        rt.flags["ms_proyek_aktif"] = 1;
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
    public void StMs2_WindowBurnoutOnceAndRouters_T1ToT8_T18_T19()
    {
        // T1 & T2: H15 (tidak), H16 (ya), H17 cadangan bila H16 terlewat/sakit (ya), H18 libur (tidak)
        foreach (int day in new[] { 15, 16, 17, 18 })
        {
            var rt = NewRuntime(day, SimTimeBlock.Pagi);
            rt.completedEvents.Add(1450); // hindari cap di H18
            var fired = SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);
            bool expected = day == 16 || day == 17;
            Assert.AreEqual(expected, fired.Any(x => x.eventId == 1501 && x.mode == EventLogMode.FULL),
                $"T1/T2: 1501 di H{day} Pagi harus {(expected ? "terpicu" : "tidak terpicu")}.");
        }

        // T3: AT = @ms2_at_min - 1 vs @ms2_at_min (router 16530)
        var rtStats = NewRuntime(16, SimTimeBlock.Pagi);
        rtStats.state.at = _cfg.Ms2AtMin - 1;
        Assert.AreEqual(16532, RouteNext(16530, rtStats), "T3: AT < @ms2_at_min ke 16532 (at_ok=0).");
        rtStats.state.at = _cfg.Ms2AtMin;
        Assert.AreEqual(16531, RouteNext(16530, rtStats), "T3: AT >= @ms2_at_min ke 16531 (at_ok=1).");

        // T4: AP = @ms2_ap_min - 1 vs @ms2_ap_min (router 16534)
        rtStats.state.ap = _cfg.Ms2ApMin - 1;
        Assert.AreEqual(16536, RouteNext(16534, rtStats), "T4: AP < @ms2_ap_min ke 16536 (ap_ok=0).");
        rtStats.state.ap = _cfg.Ms2ApMin;
        Assert.AreEqual(16535, RouteNext(16534, rtStats), "T4: AP >= @ms2_ap_min ke 16535 (ap_ok=1).");

        // T5: CE = @gate_d4_ce_high - 1 vs @gate_d4_ce_high (router 16555)
        rtStats.state.ce = _cfg.GateD4CeHigh - 1;
        Assert.AreEqual(16557, RouteNext(16555, rtStats), "T5: CE < @gate_d4_ce_high ke 16557 (ce_ok=0).");
        rtStats.state.ce = _cfg.GateD4CeHigh;
        Assert.AreEqual(16556, RouteNext(16555, rtStats), "T5: CE >= @gate_d4_ce_high ke 16556 (ce_ok=1).");

        // T6: LP < @lp_tier1 -> baris pengulangan 2 bahasa (router 16526 -> 16527)
        rtStats.state.lp = _cfg.LpTier1 - 1;
        Assert.AreEqual(16527, RouteNext(16526, rtStats), "T6: LP < @lp_tier1 ke catatan 2 bahasa (16527).");
        rtStats.state.lp = _cfg.LpTier1;
        Assert.AreEqual(16529, RouteNext(16526, rtStats), "T6: LP >= @lp_tier1 langsung ke Q1 (16529).");

        // T7: Pilihan 2A callback e1401_bantah_grup (router 16539)
        Assert.AreEqual(16541, RouteNext(16539, rtStats), "T7: tanpa e1401_bantah_grup -> 16541.");
        rtStats.flags["e1401_bantah_grup"] = 1;
        Assert.AreEqual(16540, RouteNext(16539, rtStats), "T7: dengan e1401_bantah_grup -> 16540.");

        // T8: Pilihan 2B callback e1401_iyakan_privat (router 16560)
        Assert.AreEqual(16562, RouteNext(16560, rtStats), "T8: tanpa e1401_iyakan_privat -> 16562.");
        rtStats.flags["e1401_iyakan_privat"] = 1;
        Assert.AreEqual(16561, RouteNext(16560, rtStats), "T8: dengan e1401_iyakan_privat -> 16561.");

        // T18: ONCE tidak terpicu kedua kali di H17 setelah selesai di H16
        var rt18 = NewRuntime(16, SimTimeBlock.Pagi);
        Assert.IsTrue(SimEventRunner.TryTrigger(rt18, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1501 && x.mode == EventLogMode.FULL));
        rt18.state.day = 17;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt18, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1501),
            "T18: 1501 ONCE tidak boleh terpicu ulang.");

        // T19: Burnout aktif di H16 -> tetap terpicu & router status 16506 -> 16507
        var rt19 = NewRuntime(16, SimTimeBlock.Pagi);
        rt19.state.isBurnedOut = true;
        Assert.AreEqual(16507, RouteNext(16506, rt19), "T19: Burnout aktif menampilkan baris keadaan (16507).");
        var f19 = SimEventRunner.TryTrigger(rt19, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(f19.Any(x => x.eventId == 1501 && x.mode == EventLogMode.FULL),
            "T19: 1501 tetap terpicu saat Burnout aktif di H16.");

        // Alias ARGUE_PUBLIC setara GROUP_ARGUE_PUBLIC
        Assert.AreEqual(_cfg.GetDeclineGuanxiDelta("GROUP_ARGUE_PUBLIC", true),
            _cfg.GetDeclineGuanxiDelta("ARGUE_PUBLIC", true),
            "S3: ARGUE_PUBLIC harus menghasilkan penalti identik dengan GROUP_ARGUE_PUBLIC.");
    }

    [Test]
    public void StMs2_PromiseAk03_HaoranBranches_And_ResultFormula_T9ToT17()
    {
        // T9 & T10: Pilihan 2C -> janji aktif tenggat H17; AK-03 sebelum akhir H17 -> ditepati (+5 GX 101)
        var rt10 = NewRuntime(16, SimTimeBlock.Pagi);
        rt10.state.FindRelation(101).guanxiScore = 40;
        rt10.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1501 && nid == 16528) ? 16523 : (int?)null;
        SimEventRunner.TryTrigger(rt10, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt10.flags.GetValueOrDefault("ms2_janji_sumber"), "T9: Pilihan 2C wajib set ms2_janji_sumber.");
        var p10 = rt10.state.promises.Find(p => p.npcId == 101 && p.status == 0);
        Assert.IsNotNull(p10, "T9: Janji aktif untuk NPC 101 harus tercipta.");
        Assert.AreEqual(17, p10.deadlineDay, "T9: Tenggat janji ms2_janji_sumber harus H17.");
        int gxAfterChoice = rt10.state.FindRelation(101).guanxiScore;

        // Jalankan AK-03 pada H17 Siang
        rt10.state.day = 17;
        rt10.state.timeBlock = SimTimeBlock.Siang;
        SimEventRunner.TryTrigger(rt10, EventTriggerPoint.AFTER_ACTIVITY, "AK-03:OK");
        Assert.AreEqual(1, p10.status, "T10: Janji NPC 101 harus ditepati (status=1).");
        Assert.AreEqual(1, rt10.flags.GetValueOrDefault("ms2_janji_ditepati"), "T10: ms2_janji_ditepati harus set.");
        Assert.AreEqual(gxAfterChoice + _cfg.PromiseKeptGx, rt10.state.FindRelation(101).guanxiScore, "T10: GX 101 harus +5.");

        // T11: Pilihan 2C tanpa AK-03 hingga END_OF_DAY H17 -> ingkar (-10 GX 101)
        var rt11 = NewRuntime(16, SimTimeBlock.Pagi);
        rt11.state.FindRelation(101).guanxiScore = 40;
        rt11.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1501 && nid == 16528) ? 16523 : (int?)null;
        SimEventRunner.TryTrigger(rt11, EventTriggerPoint.BLOCK_START);
        int gxBeforeExpire = rt11.state.FindRelation(101).guanxiScore;
        rt11.state.day = 17;
        ActivityRules.AdvanceEndOfDay(rt11.state, true, _cfg);
        SimEventRunner.TryTrigger(rt11, EventTriggerPoint.END_OF_DAY);
        Assert.AreEqual(2, rt11.state.promises.Find(p => p.npcId == 101).status, "T11: Janji NPC 101 harus ingkar (status=2).");
        Assert.AreEqual(1, rt11.flags.GetValueOrDefault("ms2_janji_ingkar"), "T11: ms2_janji_ingkar harus set.");
        Assert.AreEqual(gxBeforeExpire + _cfg.PromiseBrokenGx, rt11.state.FindRelation(101).guanxiScore, "T11: GX 101 harus -10.");

        // T12: DONE:1130 tetapi Haoran AWAY -> router 16512 langsung ke 16521 (tanpa tawaran Haoran)
        var rt12 = NewRuntime(18, SimTimeBlock.Pagi); // H18 Haoran AWAY (18-21)
        rt12.completedEvents.Add(1130);
        rt12.state.FindRelation(102).affectionState = 0;
        Assert.AreEqual(16521, RouteNext(16512, rt12), "T12: saat Haoran AWAY tidak ada tawaran Haoran.");

        // T13: Pilihan 1B (tolak) -> tidak ada Pilihan 1b, penutup langsung "没有" (16549)
        var rt13 = NewRuntime(16, SimTimeBlock.Pagi);
        rt13.completedEvents.Add(1130);
        rt13.state.FindRelation(102).affectionState = 0;
        rt13.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
        {
            if (eid == 1501 && nid == 16520) return 16502; // 1B tolak
            if (eid == 1501 && nid == 16528) return 16522;
            return null;
        };
        SimEventRunner.TryTrigger(rt13, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(0, rt13.flags.GetValueOrDefault("ms2_haoran_cek"), "T13: 1B tidak boleh set ms2_haoran_cek.");
        Assert.AreEqual(0, rt13.flags.GetValueOrDefault("ms2_haoran_dicantumkan"));
        Assert.AreEqual(0, rt13.flags.GetValueOrDefault("ms2_haoran_tak_disebut"));

        // T14: Pilihan 1A + 1b B + 3A vs 3B
        var rt14a = NewRuntime(16, SimTimeBlock.Pagi);
        rt14a.completedEvents.Add(1130);
        rt14a.state.FindRelation(102).affectionState = 0;
        rt14a.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16520 ? 16501 : nid == 16583 ? 16512 : nid == 16528 ? 16522 : nid == 16550 ? 16531 : (int?)null;
        SimEventRunner.TryTrigger(rt14a, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt14a.flags.GetValueOrDefault("ms2_haoran_tak_disebut"), "T14a: ms2_haoran_tak_disebut set.");
        Assert.AreEqual(1, rt14a.flags.GetValueOrDefault("ms2_bantuan_disebut_terlambat"), "T14a: 3A set ms2_bantuan_disebut_terlambat.");

        var rt14b = NewRuntime(16, SimTimeBlock.Pagi);
        rt14b.completedEvents.Add(1130);
        rt14b.state.FindRelation(102).affectionState = 0;
        rt14b.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            nid == 16520 ? 16501 : nid == 16583 ? 16512 : nid == 16528 ? 16522 : nid == 16550 ? 16532 : (int?)null;
        SimEventRunner.TryTrigger(rt14b, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt14b.flags.GetValueOrDefault("ms2_bantuan_tak_disebut"), "T14b: 3B set ms2_bantuan_tak_disebut.");

        // T15: mianzi_ok=1, sum {at,ap,ce} = 2 -> ms2_hasil_baik
        var rt15 = NewRuntime(16, SimTimeBlock.Pagi);
        rt15.state.at = _cfg.Ms2AtMin;
        rt15.state.ap = _cfg.Ms2ApMin;
        rt15.state.ce = _cfg.GateD4CeHigh - 1;
        rt15.policy.pickOptionOverride = (eid, nid, opts, st, cf) => nid == 16528 ? 16522 : (int?)null;
        SimEventRunner.TryTrigger(rt15, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt15.flags.GetValueOrDefault("ms2_hasil_baik"), "T15: mianzi=1, sum=2 -> ms2_hasil_baik.");
        Assert.AreEqual(0, rt15.flags.GetValueOrDefault("ms2_hasil_cukup"));
        Assert.AreEqual(0, rt15.flags.GetValueOrDefault("ms2_hasil_buruk"));
        Assert.AreEqual(1, rt15.flags.GetValueOrDefault("ms2_jam_kerja"), "Pilihan 2B wajib set ms2_jam_kerja.");
        Assert.AreEqual(1, rt15.flags.GetValueOrDefault("ms2_selesai"));

        // T16: mianzi_ok=0 (2A), sum = 3 -> ms2_hasil_cukup (batas atas)
        var rt16 = NewRuntime(16, SimTimeBlock.Pagi);
        rt16.state.at = _cfg.Ms2AtMin;
        rt16.state.ap = _cfg.Ms2ApMin;
        rt16.state.ce = _cfg.GateD4CeHigh;
        rt16.policy.pickOptionOverride = (eid, nid, opts, st, cf) => nid == 16528 ? 16521 : (int?)null;
        SimEventRunner.TryTrigger(rt16, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(0, rt16.flags.GetValueOrDefault("ms2_hasil_baik"));
        Assert.AreEqual(1, rt16.flags.GetValueOrDefault("ms2_hasil_cukup"), "T16: mianzi=0, sum=3 -> ms2_hasil_cukup (batas atas).");
        Assert.AreEqual(0, rt16.flags.GetValueOrDefault("ms2_hasil_buruk"));

        // T17: mianzi_ok=1, sum = 0 -> ms2_hasil_buruk
        var rt17 = NewRuntime(16, SimTimeBlock.Pagi);
        rt17.state.at = _cfg.Ms2AtMin - 1;
        rt17.state.ap = _cfg.Ms2ApMin - 1;
        rt17.state.ce = _cfg.GateD4CeHigh - 1;
        rt17.policy.pickOptionOverride = (eid, nid, opts, st, cf) => nid == 16528 ? 16522 : (int?)null;
        SimEventRunner.TryTrigger(rt17, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(0, rt17.flags.GetValueOrDefault("ms2_hasil_baik"));
        Assert.AreEqual(0, rt17.flags.GetValueOrDefault("ms2_hasil_cukup"));
        Assert.AreEqual(1, rt17.flags.GetValueOrDefault("ms2_hasil_buruk"), "T17: mianzi=1, sum=0 -> ms2_hasil_buruk.");

        // HUD status proposal label
        Assert.AreEqual("Proposal: Baik", HUDController.ResolveProjectProposalStatusLabel(true, false, false));
        Assert.AreEqual("Proposal: Cukup", HUDController.ResolveProjectProposalStatusLabel(false, true, false));
        Assert.AreEqual("Proposal: Perlu Revisi", HUDController.ResolveProjectProposalStatusLabel(false, false, true));
    }

    [Test]
    public void StMs2_Simulation60Days_AllFourArchetypes_T20()
    {
        var outcomes = new HashSet<string>();
        foreach (SurveyArchetype arc in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var res = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, _dataset);
            Assert.AreEqual(0, res.maxConsecutiveSoftlockDays, $"T20 [{arc}]: Softlock wajib 0.");
            Assert.AreEqual(1, res.eventLog.Count(e => e.eventId == 1501 && e.mode == EventLogMode.FULL),
                $"T20 [{arc}]: Main Story ST-MS2 (1501) wajib terpicu tepat 1x.");

            bool baik = res.finalFlags.GetValueOrDefault("ms2_hasil_baik") >= 1;
            bool cukup = res.finalFlags.GetValueOrDefault("ms2_hasil_cukup") >= 1;
            bool buruk = res.finalFlags.GetValueOrDefault("ms2_hasil_buruk") >= 1;
            int sumFlags = (baik ? 1 : 0) + (cukup ? 1 : 0) + (buruk ? 1 : 0);
            Assert.AreEqual(1, sumFlags, $"T20 [{arc}]: Harus tepat 1 flag hasil ms2_hasil_* yang aktif.");

            if (baik) outcomes.Add("baik");
            if (cukup) outcomes.Add("cukup");
            if (buruk) outcomes.Add("buruk");
        }

        Assert.GreaterOrEqual(outcomes.Count, 2,
            "T20: Distribusi hasil ST-MS2 lintas 4 arketipe tidak boleh homogen (harus ada lebih dari 1 kategori hasil).");
    }
}
#endif
