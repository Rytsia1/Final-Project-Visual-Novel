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
/// Verifikasi BVA lengkap Fase 7g (22 kasus uji + validasi kalender & seed):
/// - ev143x_zhongqiu.md (11 kasus BVA Event 1430-1432)
/// - ev144x_tiaoxiu.md (11 kasus BVA tbl_calendar_days, Event 1440-1441 & late_class_*)
/// Seluruh ambang, pengali, dan penalti dibaca dari BalanceConfig (bukan hardcoded).
/// </summary>
[TestFixture]
public class Fase7gZhongqiuTiaoxiuBvaTests
{
    private BalanceConfig _cfg;
    private Dictionary<string, ActivityDefinition> _catalog;
    private SimEventDataset _dataset;

    private static string DbPath => Path.Combine(Application.streamingAssetsPath, "game_database.db");

    [SetUp]
    public void SetUp()
    {
        CalendarDays.ResetToDefault();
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
        _dataset = SimEventDatasetLoader.LoadFromSqliteFile(DbPath);
        SimEventDatasetLoader.SyncCalendarDaysFromSqliteFile(DbPath);
    }

    private SimEventRuntime NewRuntime(int day, SimTimeBlock block = SimTimeBlock.Pagi)
    {
        var state = SimState.CreateNewGame(_cfg);
        state.day = day;
        state.timeBlock = block;
        return new SimEventRuntime
        {
            state = state,
            catalog = _catalog,
            cfg = _cfg,
            dataset = _dataset,
            policy = new SimEventPolicy { archetype = SurveyArchetype.Balanced }
        };
    }

    private int RouteNext(int routerNodeId, SimEventRuntime rt)
    {
        var node = _dataset.nodesById[routerNodeId];
        bool ok = SimConditionEvaluator.Evaluate(node.conditionExpr, rt.BuildConditionData());
        return ok ? node.nextDialogueId : node.altNextNodeId;
    }

    // =========================================================================
    // EV143x ZHONGQIU (1430-1432) — 11 KASUS BVA
    // =========================================================================

    [Test]
    public void BVA_Ev143x_All11Cases_MatchSpec()
    {
        // 1: Hari 12 Pagi, tidak TAHU_INFO_GRUP -> 1430 ke varian gedung terkunci (15553), flag zq_tidak_tahu=1, AK-01 terkunci
        var rt1 = NewRuntime(day: 12, block: SimTimeBlock.Pagi);
        rt1.state.lp = _cfg.LpTier1 - 1;
        rt1.state.appLiteracy = 0;
        rt1.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        Assert.AreEqual(15553, RouteNext(15550, rt1), "ZQ-1: tanpa TAHU_INFO_GRUP harus ke gedung terkunci (15553).");
        var fired1430 = SimEventRunner.TryTrigger(rt1, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(fired1430.Any(x => x.eventId == 1430), "ZQ-1: Event 1430 wajib terpicu Hari 12 Pagi.");
        Assert.AreEqual(1, rt1.flags.GetValueOrDefault("zq_tidak_tahu"), "ZQ-1: zq_tidak_tahu harus terset 1.");
        Assert.IsFalse(ActivityRules.Check(_catalog["AK-01"], rt1.state, _cfg).isAvailable, "ZQ-1: AK-01 terkunci di Hari 12 libur nasional.");

        // 2: Hari 12, DONE:106 = 1 vs 0 -> router 15560 ke V1 Yang Mei (15561) vs V2 Tetangga (15610)
        var rt2 = NewRuntime(day: 12, block: SimTimeBlock.Siang);
        rt2.completedEvents.Add(106);
        Assert.AreEqual(15561, RouteNext(15560, rt2), "ZQ-2a: DONE:106 harus ke V1 Yang Mei (15561).");
        rt2.completedEvents.Remove(106);
        Assert.AreEqual(15610, RouteNext(15560, rt2), "ZQ-2b: tanpa 106 harus ke V2 Tetangga (15610).");

        // 3 & 4: V1, LP = @lp_tier1 - 1, tanpa vs dengan s1301_catat_kata -> P1-C (15563) muncul sesuai syarat
        var rt3 = NewRuntime(day: 12, block: SimTimeBlock.Siang);
        rt3.completedEvents.Add(106);
        rt3.state.lp = _cfg.LpTier1 - 1;
        var opt15563 = _dataset.optionsByNode[15566].Find(o => o.optionId == 15563);
        Assert.IsNotNull(opt15563);
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt15563.conditionExpr, rt3.BuildConditionData()),
            "ZQ-3: LP < @lp_tier1 tanpa s1301_catat_kata tidak boleh memunculkan P1-C.");
        rt3.flags["s1301_catat_kata"] = 1;
        Assert.IsTrue(SimConditionEvaluator.Evaluate(opt15563.conditionExpr, rt3.BuildConditionData()),
            "ZQ-4: dengan s1301_catat_kata, P1-C wajib muncul.");

        // 5: V1 P1-B, AL = 0, GX:104 = @companion_min_guanxi - 1 -> Adegan 2 jalur SELAIN ITU (15584 -> 15586)
        var rt5 = NewRuntime(day: 12, block: SimTimeBlock.Siang);
        rt5.completedEvents.Add(106);
        rt5.state.appLiteracy = 0;
        rt5.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        int s2Next = RouteNext(15578, rt5);
        Assert.AreEqual(15581, s2Next, "ZQ-5: AL=0 harus cek GX:104 di 15581.");
        Assert.AreEqual(15584, RouteNext(15581, rt5), "ZQ-5: GX:104 < ambang harus masuk cabang belum tahu (15584 -> P2 15586).");

        // 6: V1 P2-A -> janji ke 103 aktif; SO-01 dengan 103 di Hari 13 atau 14 menepatinya
        var rt6 = NewRuntime(day: 12, block: SimTimeBlock.Siang);
        rt6.completedEvents.Add(106);
        rt6.state.lp = _cfg.LpTier1;
        var rel103 = rt6.state.FindRelation(103);
        rel103.affectionState = 0;
        rel103.guanxiScore = 20;
        rt6.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
        {
            if (eid != 1431) return null;
            if (nid == 15566) return 15563; // P1-C -> langsung P2 (15595)
            if (nid == 15595) return 15581; // P2-A jujur + janji (DECLINE_SOFT_PROMISE)
            return null;
        };
        SimEventRunner.TryTrigger(rt6, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(rt6.state.promises.Any(p => p.npcId == 103 && p.status == 0),
            "ZQ-6: P2-A wajib mengaktifkan janji ke Yang Mei (103).");
        rt6.state.day = 13;
        rt6.state.timeBlock = SimTimeBlock.Siang;
        int gxBeforePromise = rel103.guanxiScore;
        var so01 = ActivityRules.Resolve(_catalog["SO-01"], rt6.state, _cfg, new ActivityChoice { targetNpcId = 103 });
        ActivityRules.ApplyOutcome(rt6.state, so01, _cfg);
        Assert.IsTrue(rt6.state.promises.Any(p => p.npcId == 103 && p.status == 1),
            "ZQ-6: SO-01 dengan 103 pada Hari 13 wajib menepati janji.");
        Assert.AreEqual(gxBeforePromise + _catalog["SO-01"].deltaGuanxi + _cfg.PromiseKeptGx, rel103.guanxiScore,
            "ZQ-6: Menepati janji memberi bonus +@promise_kept_gx.");

        // 7: V2, snack_stock = 0 -> Opsi A (15601) tidak muncul; snack_stock = 1 -> muncul dan mengurangi stok
        var rt7 = NewRuntime(day: 12, block: SimTimeBlock.Siang);
        rt7.state.snackStock = 0;
        var opt15601 = _dataset.optionsByNode[15621].Find(o => o.optionId == 15601);
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt15601.conditionExpr, rt7.BuildConditionData()),
            "ZQ-7: snack_stock 0 menyembunyikan opsi balas camilan.");
        rt7.state.snackStock = 1;
        Assert.IsTrue(SimConditionEvaluator.Evaluate(opt15601.conditionExpr, rt7.BuildConditionData()),
            "ZQ-7: snack_stock 1 memunculkan opsi balas camilan.");
        rt7.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1431 && nid == 15621) ? 15601 : (int?)null;
        SimEventRunner.TryTrigger(rt7, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(0, rt7.state.snackStock, "ZQ-7: Memilih V2-A mengurangi snack_stock 1.");

        // 8: V2 dengan s1301_tetangga -> router 15611 menuju 15612 ("红烧肉！ ... 回礼！")
        var rt8 = NewRuntime(day: 12, block: SimTimeBlock.Siang);
        rt8.flags["s1301_tetangga"] = 1;
        Assert.AreEqual(15612, RouteNext(15611, rt8), "ZQ-8: s1301_tetangga wajib mengarah ke 15612.");
        StringAssert.Contains("回礼", _dataset.nodesById[15612].dialogueText);

        // 9: 1432, GX:104 = @companion_min_guanxi - 1 -> tidak ada pesan Edelweiss (15632->15639) dan Opsi A (15631) tersembunyi
        var rt9 = NewRuntime(day: 12, block: SimTimeBlock.Malam);
        rt9.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        Assert.AreEqual(15639, RouteNext(15632, rt9), "ZQ-9: GX:104 < ambang melewatkan pesan Edelweiss.");
        var opt15631 = _dataset.optionsByNode[15639].Find(o => o.optionId == 15631);
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt15631.conditionExpr, rt9.BuildConditionData()),
            "ZQ-9: Opsi A (15631) tersembunyi saat GX:104 < ambang.");

        // 10: 1432 opsi A dengan DONE:106 dan zq_iyakan -> ke node 15644 ("Did you try the mooncakes?") + party SO-01 (104, 103)
        var rt10 = NewRuntime(day: 12, block: SimTimeBlock.Malam);
        rt10.completedEvents.Add(104);
        rt10.completedEvents.Add(1003);
        rt10.completedEvents.Add(106);
        rt10.flags["zq_iyakan"] = 1;
        rt10.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi;
        rt10.state.FindRelation(103).affectionState = 0;
        int ymGxBefore = rt10.state.FindRelation(103).guanxiScore;
        int edGxBefore = rt10.state.FindRelation(104).guanxiScore;
        Assert.AreEqual(15643, RouteNext(15641, rt10), "ZQ-10: zq_iyakan harus melewati 15641 ke 15643.");
        Assert.AreEqual(15644, RouteNext(15643, rt10), "ZQ-10: 15643 harus ke node 15644 ('Did you try the mooncakes?').");
        StringAssert.Contains("Did you try the mooncakes?", _dataset.nodesById[15644].dialogueText);
        rt10.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1432 && nid == 15639) ? 15631 : (int?)null;
        SimEventRunner.TryTrigger(rt10, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(edGxBefore + _catalog["SO-01"].deltaGuanxi, rt10.state.FindRelation(104).guanxiScore,
            "ZQ-10: SO-01 party di 1432 wajib menambah GX Edelweiss (104).");
        Assert.AreEqual(ymGxBefore + _catalog["SO-01"].deltaGuanxi, rt10.state.FindRelation(103).guanxiScore,
            "ZQ-10: SO-01 party di 1432 wajib menambah GX Yang Mei (103).");

        // 11: Hari 12 Malam dengan DONE:1130 -> 1432 jalan, 1401 tidak (Hari 12 libur nasional, 1401 day_type = Workday)
        var rt11 = NewRuntime(day: 12, block: SimTimeBlock.Malam);
        rt11.completedEvents.Add(104);
        rt11.completedEvents.Add(1003);
        rt11.completedEvents.Add(1130);
        rt11.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1432 && nid == 15639) ? 15632 : (int?)null;
        var fired11 = SimEventRunner.TryTrigger(rt11, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(fired11.Any(x => x.eventId == 1432), "ZQ-11: 1432 wajib jalan di Hari 12 Malam.");
        Assert.IsFalse(fired11.Any(x => x.eventId == 1401), "ZQ-11: 1401 tidak boleh jalan di Hari 12 libur nasional (day_type = Workday).");
        var ev1401 = _dataset.events.Find(e => e.eventId == 1401);
        Assert.AreEqual("Workday", ev1401.dayType, "ZQ-11: Event 1401 berjenis Workday sehingga aman tidak bertabrakan dengan libur Hari 12.");
    }

    // =========================================================================
    // EV144x TIAOXIU & KALENDER (1440-1441) — 11 KASUS BVA
    // =========================================================================

    [Test]
    public void BVA_Ev144x_All11Cases_MatchSpec()
    {
        // 1: IsWorkday(7) dan IsWorkday(27) = true
        Assert.IsTrue(CalendarDays.IsWorkday(7), "TX-1: Hari 7 (Minggu 20 Sep) wajib workday tiaoxiu.");
        Assert.IsTrue(CalendarDays.IsWorkday(27), "TX-1: Hari 27 (Sabtu 10 Okt) wajib workday tiaoxiu.");

        // 2: IsWorkday(12), IsWorkday(18), IsWorkday(24) = false
        Assert.IsFalse(CalendarDays.IsWorkday(12), "TX-2: Hari 12 (Zhongqiu) wajib libur.");
        Assert.IsFalse(CalendarDays.IsWorkday(18), "TX-2: Hari 18 (Guoqing awal) wajib libur.");
        Assert.IsFalse(CalendarDays.IsWorkday(24), "TX-2: Hari 24 (Guoqing akhir) wajib libur.");

        // 3: Event 107 di Hari 7 tetap terpicu meskipun Hari 7 sekarang workday (day_type = 'Any')
        var rt3 = NewRuntime(day: 7, block: SimTimeBlock.Siang);
        var fired3 = SimEventRunner.TryTrigger(rt3, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(fired3.Any(x => x.eventId == 107), "TX-3: Event 107 di Hari 7 Siang wajib tetap terpicu.");

        // 4: Hari 7, LP = @lp_tier1 - 1, AL = 0, GX:104 = @companion_min_guanxi - 1 -> Cabang B (15660)
        var rt4 = NewRuntime(day: 7, block: SimTimeBlock.Pagi);
        rt4.state.lp = _cfg.LpTier1 - 1;
        rt4.state.appLiteracy = 0;
        rt4.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        Assert.AreEqual(15660, RouteNext(15650, rt4), "TX-4: Tidak tahu info grup harus ke Cabang B (15660).");

        // 5: Sama, tapi LP = @lp_tier1 -> Cabang A (15651 -> 15653 varian pengumuman)
        var rt5 = NewRuntime(day: 7, block: SimTimeBlock.Pagi);
        rt5.state.lp = _cfg.LpTier1;
        rt5.state.appLiteracy = 0;
        rt5.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        Assert.AreEqual(15651, RouteNext(15650, rt5), "TX-5: LP >= @lp_tier1 harus ke Cabang A.");
        Assert.AreEqual(15653, RouteNext(15651, rt5), "TX-5: LP >= @lp_tier1 memilih varian pengumuman (15653).");

        // 6: Sama dengan 4, tapi GX:104 = @companion_min_guanxi -> Cabang A varian pesan Edelweiss (15652)
        var rt6 = NewRuntime(day: 7, block: SimTimeBlock.Pagi);
        rt6.state.lp = _cfg.LpTier1 - 1;
        rt6.state.appLiteracy = 0;
        rt6.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi;
        Assert.AreEqual(15651, RouteNext(15650, rt6), "TX-6: GX:104 >= ambang harus ke Cabang A.");
        Assert.AreEqual(15652, RouteNext(15651, rt6), "TX-6: Tanpa LP memadai + GX:104 cukup harus ke pesan Edelweiss (15652).");

        // 7: Hari 7 cabang B opsi A (15661: APPLY_ACTIVITY:AK-01:late=1) -> AT += floor(AK-01.AT * @late_class_gain_mult), GX 101 += @late_class_gx_penalty
        var rt7 = NewRuntime(day: 7, block: SimTimeBlock.Pagi);
        rt7.state.lp = _cfg.LpTier1 - 1;
        rt7.state.appLiteracy = 0;
        rt7.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        int atBefore = rt7.state.at;
        int gx101Before = rt7.state.FindRelation(101).guanxiScore;
        rt7.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
        {
            if (eid != 1440) return null;
            if (nid == 15666) return 15661; // Lari ke kelas (AK-01:late=1)
            if (nid == 15673) return 15671; // Pin grup (tx_cek_grup)
            return null;
        };
        SimEventRunner.TryTrigger(rt7, EventTriggerPoint.BLOCK_START);
        int expectedLateAt = BalanceConfig.FloorGainMin1(_catalog["AK-01"].deltaTheory, _cfg.LateClassGainMult);
        Assert.AreEqual(atBefore + expectedLateAt, rt7.state.at, "TX-7: Kuliah terlambat memberi setengah AT AK-01.");
        Assert.AreEqual(gx101Before + _cfg.LateClassGxPenalty, rt7.state.FindRelation(101).guanxiScore,
            "TX-7: Kuliah terlambat memberi penalti @late_class_gx_penalty ke GX Xiang Bai (101).");
        Assert.IsTrue(rt7.consumedSlotByEventAction, "TX-7: Opsi A mengonsumsi blok Pagi.");

        // 8: Hari 7 P2-A (tx_cek_grup = 1), lalu Hari 27 dengan LP/AL/GX rendah -> Hari 27 Cabang A (15701)
        var rt8 = NewRuntime(day: 27, block: SimTimeBlock.Pagi);
        rt8.state.lp = 0;
        rt8.state.appLiteracy = 0;
        rt8.state.FindRelation(104).guanxiScore = 0;
        rt8.flags["tx_cek_grup"] = 1;
        Assert.AreEqual(15701, RouteNext(15700, rt8), "TX-8: tx_cek_grup=1 membuat Hari 27 tahu (Cabang A 15701).");

        // 9: Hari 7 opsi B izin (tx7_izin = 1) + P2-B (tx7_biarkan = 1), lalu Hari 27 LP rendah -> Hari 27 Cabang A (15701)
        var rt9 = NewRuntime(day: 27, block: SimTimeBlock.Pagi);
        rt9.state.lp = 0;
        rt9.state.appLiteracy = 0;
        rt9.state.FindRelation(104).guanxiScore = 0;
        rt9.flags["tx7_izin"] = 1;
        rt9.flags["tx7_biarkan"] = 1;
        Assert.AreEqual(15701, RouteNext(15700, rt9), "TX-9: tx7_izin=1 tetap membuat Hari 27 tahu (Cabang A 15701).");

        // 10: Hari 7 opsi A (tx7_terlambat = 1) + P2-B (tx7_biarkan = 1), lalu Hari 27 LP rendah -> Hari 27 Cabang B (15710)
        var rt10 = NewRuntime(day: 27, block: SimTimeBlock.Pagi);
        rt10.state.lp = 0;
        rt10.state.appLiteracy = 0;
        rt10.state.FindRelation(104).guanxiScore = 0;
        rt10.flags["tx7_terlambat"] = 1;
        rt10.flags["tx7_biarkan"] = 1;
        Assert.AreEqual(15710, RouteNext(15700, rt10), "TX-10: Tanpa cek grup & tanpa izin, Hari 27 terlambat lagi (Cabang B 15710).");

        // 11: Kalender 60 hari memiliki 40 hari kerja + DB tbl_calendar_days selaras + IZ-01/IZ-03 dari Event B bisa berjalan di hari non-Sick
        Assert.AreEqual(40, CalendarDays.CountWorkdays(1, 60), "TX-11: Jumlah hari kerja dalam 60 hari wajib tepat 40.");
        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*), SUM(is_workday) FROM tbl_calendar_days;";
                using (var r = cmd.ExecuteReader())
                {
                    Assert.IsTrue(r.Read());
                    Assert.AreEqual(60, Convert.ToInt32(r[0]));
                    Assert.AreEqual(40, Convert.ToInt32(r[1]));
                }
            }
        }
        var sNonSick = SimState.CreateNewGame(_cfg);
        sNonSick.day = 7;
        sNonSick.timeBlock = SimTimeBlock.Pagi;
        var iz03Bypass = ActivityRules.Resolve(_catalog["IZ-03"], sNonSick, _cfg, new ActivityChoice { bypassReqChecks = true });
        Assert.IsTrue(iz03Bypass.valid && iz03Bypass.succeeded, "TX-11: IZ-03 via event 1440 harus sah meski tidak Sick.");
    }
}
#endif
