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
/// Verifikasi lengkap Fase 7h: ev145x_libur_nasional.md (26 Kasus Uji BVA T1-T26)
/// Mencakup tbl_npc_presence (AWAY/PRESENT), pembekuan loneliness, pemblokiran event & aktivitas tatap muka,
/// badai Hari 12 -> 11 & 1003, cal_uts_start = 25 & 1420, serta naskah Event 1450-1455 (15750-15899).
/// </summary>
[TestFixture]
public class Fase7hLiburNasionalBvaTests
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
        _dataset = SimEventDatasetLoader.LoadFromSqliteFile(DbPath);
        SimEventDatasetLoader.SyncCalendarDaysFromSqliteFile(DbPath);
        SimEventDatasetLoader.SyncNpcPresenceFromSqliteFile(DbPath);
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
            policy = new SimEventPolicy { archetype = SurveyArchetype.Balanced },
            completedEvents = { 104, 1050, 1112 } // event awal sudah lewat; satu titik cek = satu event cerita
        };
    }

    private int RouteNext(int routerNodeId, SimEventRuntime rt)
    {
        var node = _dataset.nodesById[routerNodeId];
        bool ok = SimConditionEvaluator.Evaluate(node.conditionExpr, rt.BuildConditionData());
        return ok ? node.nextDialogueId : node.altNextNodeId;
    }

    [Test]
    public void BVA_Ev145x_T1_To_T11_CalendarPresenceWeatherAndBlocking()
    {
        // T1: IsWorkday(17), IsWorkday(25) = true
        Assert.IsTrue(CalendarDays.IsWorkday(17), "T1: Hari 17 wajib workday.");
        Assert.IsTrue(CalendarDays.IsWorkday(25), "T1: Hari 25 wajib workday.");

        // T2: IsWorkday(18), IsWorkday(24) = false + day_kind
        Assert.IsFalse(CalendarDays.IsWorkday(18), "T2: Hari 18 wajib libur.");
        Assert.IsFalse(CalendarDays.IsWorkday(24), "T2: Hari 24 wajib libur.");
        Assert.AreEqual("libur_nasional", CalendarDays.GetDayKind(18));
        Assert.AreEqual("libur_nasional", CalendarDays.GetDayKind(24));
        Assert.AreEqual("libur_zhongqiu", CalendarDays.GetDayKind(12));

        // T3: AWAY:103 di Hari 17, 18, 24, 25 -> false, true, true, false
        Assert.IsFalse(SimConditionEvaluator.Evaluate("AWAY:103", new SimConditionData { day = 17 }), "T3 H17");
        Assert.IsTrue(SimConditionEvaluator.Evaluate("AWAY:103", new SimConditionData { day = 18 }), "T3 H18");
        Assert.IsTrue(SimConditionEvaluator.Evaluate("AWAY:103", new SimConditionData { day = 24 }), "T3 H24");
        Assert.IsFalse(SimConditionEvaluator.Evaluate("AWAY:103", new SimConditionData { day = 25 }), "T3 H25");

        // T4: AWAY:102 di Hari 21, 22 -> true, false
        Assert.IsTrue(SimConditionEvaluator.Evaluate("AWAY:102", new SimConditionData { day = 21 }), "T4 H21");
        Assert.IsFalse(SimConditionEvaluator.Evaluate("AWAY:102", new SimConditionData { day = 22 }), "T4 H22");

        // T5 & T6: SO-01..SO-06 ke 103 di Hari 19 ditolak ("sedang pulang kampung"), SO-02 boleh
        var sSocial = SimState.CreateNewGame(_cfg);
        sSocial.day = 19;
        sSocial.timeBlock = SimTimeBlock.Siang;
        sSocial.FindRelation(103).affectionState = 0;
        var avSo01 = ActivityRules.Check(_catalog["SO-01"], sSocial, _cfg, 103);
        Assert.IsFalse(avSo01.isAvailable, "T5: SO-01 ke 103 pada Hari 19 wajib ditolak.");
        StringAssert.Contains("pulang kampung", avSo01.reason.ToLowerInvariant());
        var avSo04 = ActivityRules.Check(_catalog["SO-04"], sSocial, _cfg, 103);
        Assert.IsFalse(avSo04.isAvailable, "T5: SO-04 ke 103 pada Hari 19 wajib ditolak.");
        Assert.IsTrue(ActivityRules.Check(_catalog["SO-02"], sSocial, _cfg, 103).isAvailable, "T6: SO-02 WeChat ke 103 tetap boleh.");

        // T7: Cuaca Hari 11 = HujanBadai, Hari 12 = Cerah, Hari 19 = HujanBadai
        var defaultW = WeatherSystem.CreateDefaultCalendar();
        Assert.AreEqual(WeatherState.HujanBadai, defaultW[11], "T7: Default WeatherSystem Hari 11 wajib HujanBadai.");
        Assert.AreEqual(WeatherState.Cerah, defaultW[12], "T7: Default WeatherSystem Hari 12 wajib Cerah.");
        Assert.AreEqual(WeatherState.HujanBadai, defaultW[19], "T7: Default WeatherSystem Hari 19 wajib HujanBadai.");

        // T8: Loneliness 103 tidak naik di Hari 18-24; normal lagi mulai Hari 25
        var sFreeze = SimState.CreateNewGame(_cfg);
        sFreeze.FindRelation(103).affectionState = 0;
        sFreeze.FindRelation(103).lonelinessMeter = 10;
        sFreeze.FindRelation(104).affectionState = 0;
        sFreeze.FindRelation(104).lonelinessMeter = 10;
        sFreeze.day = 18;
        sFreeze.mh = 10; // bahkan saat Withdrawn (< 15)
        ActivityRules.AdvanceEndOfDay(sFreeze, true, _cfg);
        Assert.AreEqual(10, sFreeze.FindRelation(103).lonelinessMeter, "T8: Loneliness 103 wajib beku selama AWAY (Hari 18).");
        Assert.Greater(sFreeze.FindRelation(104).lonelinessMeter, 10, "T8: Edelweiss (hadir) tetap bertambah loneliness-nya.");
        sFreeze.day = 25;
        int lnBefore25 = sFreeze.FindRelation(103).lonelinessMeter;
        ActivityRules.AdvanceEndOfDay(sFreeze, true, _cfg);
        Assert.Greater(sFreeze.FindRelation(103).lonelinessMeter, lnBefore25, "T8: Mulai Hari 25 loneliness 103 naik normal lagi.");

        // T9: 1411 di Hari 18-24 GX:103 >= 30 tidak terpicu; terpicu normal di Hari 25
        var rt9 = NewRuntime(day: 19, block: SimTimeBlock.Siang);
        rt9.completedEvents.Add(1451);
        rt9.completedEvents.Add(1452);
        rt9.completedEvents.Add(1453);
        rt9.completedEvents.Add(1454);
        rt9.state.FindRelation(103).affectionState = 0;
        rt9.state.FindRelation(103).guanxiScore = _cfg.CompanionMinGuanxi;
        rt9.state.FindRelation(104).guanxiScore = 0;
        var f9Away = SimEventRunner.TryTrigger(rt9, EventTriggerPoint.BLOCK_START);
        Assert.IsFalse(f9Away.Any(x => x.eventId == 1411), "T9: 1411 tidak boleh terpicu saat 103 AWAY (Hari 19).");
        rt9.state.day = 25;
        var f9Back = SimEventRunner.TryTrigger(rt9, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(f9Back.Any(x => x.eventId == 1411), "T9: 1411 wajib terpicu di Hari 25 saat 103 kembali.");

        // T10: 1412 di Hari 21 vs 22 GX:102 >= 30 -> tidak terpicu vs terpicu (serta 1050 tetap boleh)
        var rt10 = NewRuntime(day: 21, block: SimTimeBlock.Siang);
        rt10.state.FindRelation(102).affectionState = 0;
        rt10.state.FindRelation(102).guanxiScore = _cfg.CompanionMinGuanxi;
        rt10.state.FindRelation(104).guanxiScore = 0;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt10, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1412),
            "T10: 1412 tidak boleh terpicu Hari 21 saat 102 AWAY.");
        var rt10Mem = NewRuntime(day: 21, block: SimTimeBlock.Pagi);
        rt10Mem.state.FindRelation(102).affectionState = 0;
        rt10Mem.completedEvents.Add(1450);
        rt10Mem.completedEvents.Add(4);
        rt10Mem.completedEvents.Add(9);
        var ev1050 = _dataset.events.Find(e => e.eventId == 1050);
        Assert.IsTrue(SimConditionEvaluator.Evaluate(ev1050.conditionExpr, rt10Mem.BuildConditionData()),
            "T10 catatan 0.1: Event 1050 (kenangan Haoran) tidak memakai !AWAY:102.");
        rt10.state.day = 22;
        rt10.completedEvents.Add(1454);
        Assert.IsTrue(SimEventRunner.TryTrigger(rt10, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1412),
            "T10: 1412 wajib terpicu Hari 22 saat 102 kembali.");

        // T11: 1003 di Hari 11 terpicu sekali; tidak terpicu lagi di Hari 19 dan 23
        var rt11 = NewRuntime(day: 11, block: SimTimeBlock.Malam);
        rt11.state.FindRelation(103).affectionState = 0;
        rt11.completedEvents.Add(104);
        rt11.flags["weather_thunderstorm"] = WeatherSystem.GetWeatherForDay(11, WeatherSystem.CreateDefaultCalendar()) == WeatherState.HujanBadai ? 1 : 0;
        var f11 = SimEventRunner.TryTrigger(rt11, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(f11.Any(x => x.eventId == 1003), "T11: Event 1003 terpicu di Hari 11 Malam.");
        rt11.state.day = 19;
        rt11.flags["weather_thunderstorm"] = WeatherSystem.GetWeatherForDay(19, WeatherSystem.CreateDefaultCalendar()) == WeatherState.HujanBadai ? 1 : 0;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt11, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1003),
            "T11: Event 1003 tidak boleh terpicu ulang Hari 19.");
        rt11.state.day = 23;
        rt11.flags["weather_thunderstorm"] = WeatherSystem.GetWeatherForDay(23, WeatherSystem.CreateDefaultCalendar()) == WeatherState.HujanBadai ? 1 : 0;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt11, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1003),
            "T11: Event 1003 tidak boleh terpicu ulang Hari 23.");
    }

    [Test]
    public void BVA_Ev145x_T12_To_T26_ScriptsFlagsUtsAndDb()
    {
        // T12: 1450 dengan TAHU_INFO_GRUP true -> Cabang A (15770), lb18_baca=1 tanpa pilihan
        var rt12 = NewRuntime(day: 18, block: SimTimeBlock.Pagi);
        rt12.state.lp = _cfg.LpTier1;
        Assert.AreEqual(15770, RouteNext(15769, rt12), "T12: TAHU_INFO_GRUP wajib ke Cabang A (15770).");
        var f12 = SimEventRunner.TryTrigger(rt12, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(f12.Any(x => x.eventId == 1450), "T12: 1450 terpicu Hari 18 Pagi.");
        Assert.AreEqual(0, f12.First(x => x.eventId == 1450).chosenOptionIds.Count, "T12: Cabang A tanpa pilihan opsi.");
        Assert.AreEqual(1, rt12.flags.GetValueOrDefault("lb18_baca"), "T12: lb18_baca terset otomatis di Cabang A.");
        Assert.AreEqual(1, rt12.flags.GetValueOrDefault("lb18_tahu_kantin"), "T12: LP >= @lp_tier1 menyetel lb18_tahu_kantin.");

        // T13: 1450 TAHU_INFO_GRUP false, P1-A (15771) -> lb18_baca = 1
        var rt13 = NewRuntime(day: 18, block: SimTimeBlock.Pagi);
        rt13.state.lp = _cfg.LpTier1 - 1;
        rt13.state.appLiteracy = 0;
        rt13.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        rt13.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1450 && nid == 15773) ? 15771 : (int?)null;
        SimEventRunner.TryTrigger(rt13, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt13.flags.GetValueOrDefault("lb18_baca"), "T13: P1-A menyetel lb18_baca.");

        // T14: 1450 TAHU_INFO_GRUP false, P1-B (15772) -> lb18_lewati = 1
        var rt14 = NewRuntime(day: 18, block: SimTimeBlock.Pagi);
        rt14.state.lp = _cfg.LpTier1 - 1;
        rt14.state.appLiteracy = 0;
        rt14.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        rt14.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1450 && nid == 15773) ? 15772 : (int?)null;
        SimEventRunner.TryTrigger(rt14, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt14.flags.GetValueOrDefault("lb18_lewati"), "T14: P1-B menyetel lb18_lewati.");

        // T15 & T16: Hari 27 LP rendah, tanpa tx7_izin -> lb18_baca=1 => Cabang A (15701), lb18_lewati=1 => Cabang B (15710)
        var rt15 = NewRuntime(day: 27, block: SimTimeBlock.Pagi);
        rt15.state.lp = _cfg.LpTier1 - 1;
        rt15.state.appLiteracy = 0;
        rt15.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        rt15.flags["lb18_baca"] = 1;
        Assert.AreEqual(15701, RouteNext(15700, rt15), "T15: FLAG:lb18_baca membawa 1441 ke Cabang A.");
        rt15.flags.Clear();
        rt15.flags["lb18_lewati"] = 1;
        Assert.AreEqual(15710, RouteNext(15700, rt15), "T16: Tanpa lb18_baca/tx7_izin, 1441 ke Cabang B.");

        // T17 & T18: 1451 snack_stock=0 -> Opsi B (15782) tersembunyi; GX:104 < ambang -> Opsi C (15783) tersembunyi
        var rt17 = NewRuntime(day: 18, block: SimTimeBlock.Siang);
        rt17.state.snackStock = 0;
        rt17.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        var opt15782 = _dataset.optionsByNode[15786].Find(o => o.optionId == 15782);
        var opt15783 = _dataset.optionsByNode[15786].Find(o => o.optionId == 15783);
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt15782.conditionExpr, rt17.BuildConditionData()), "T17: snack=0 sembunyikan B.");
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt15783.conditionExpr, rt17.BuildConditionData()), "T18: GX104<30 sembunyikan C.");
        rt17.state.snackStock = 1;
        Assert.IsTrue(SimConditionEvaluator.Evaluate(opt15782.conditionExpr, rt17.BuildConditionData()), "T17: snack=1 tampilkan B.");

        // T19: 1452 STATUS:Homesick vs MH >= @homesick_mh_below tanpa Homesick -> 15803 vs 15805
        var rt19 = NewRuntime(day: 19, block: SimTimeBlock.Malam);
        rt19.state.mh = _cfg.HomesickMhBelow - 1;
        Assert.AreEqual(15803, RouteNext(15802, rt19), "T19: Homesick ke paragraf rumah (15803).");
        rt19.state.mh = _cfg.HomesickMhBelow;
        Assert.AreEqual(15805, RouteNext(15802, rt19), "T19: MH >= @homesick_mh_below ke paragraf gema (15805).");

        // T20: 1452 GX:104 < ambang -> skip pesan Edelweiss (15809) & Opsi A (15801) tersembunyi; lulus composer set lb19_edel_ajak
        var rt20 = NewRuntime(day: 19, block: SimTimeBlock.Malam);
        rt20.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        Assert.AreEqual(15809, RouteNext(15806, rt20), "T20: GX104 < ambang lewati pesan Edelweiss.");
        var opt15801 = _dataset.optionsByNode[15809].Find(o => o.optionId == 15801);
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt15801.conditionExpr, rt20.BuildConditionData()), "T20: Opsi A sembunyi.");
        rt20.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi;
        rt20.completedEvents.Add(1003);
        rt20.completedEvents.Add(104);
        rt20.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1452 && nid == 15809) ? 15801 : (int?)null;
        SimEventRunner.TryTrigger(rt20, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt20.flags.GetValueOrDefault("lb19_edel_ajak"), "T20: Composer 1452-A lolos menyetel lb19_edel_ajak.");
        // Revisi 15 Des: SO-02 tidak menambah Guanxi di atas so02_guanxi_cap (25); companion_min_guanxi (30) sudah di atasnya,
        // jadi bukti SO-02 berjalan adalah penanda kuota harian WeChat, bukan kenaikan GX.
        Assert.IsTrue(rt20.state.wechatGreetedNpcIdsToday.Contains(104), "T20: 1452-A menjalankan SO-02.");
        Assert.AreEqual(_cfg.CompanionMinGuanxi, rt20.state.FindRelation(104).guanxiScore, "T20: SO-02 tidak menaikkan GX di atas so02_guanxi_cap.");

        // T21 & T22: 1453 tanpa KNOWN:104 tidak terpicu; GX:104 akrab (15834) vs permen (15850 + @lib_candy_gx)
        var rt21 = NewRuntime(day: 20, block: SimTimeBlock.Siang);
        rt21.state.FindRelation(104).affectionState = -1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt21, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1453),
            "T21: 1453 tanpa KNOWN:104 tidak boleh terpicu.");

        var rt22 = NewRuntime(day: 20, block: SimTimeBlock.Siang);
        rt22.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi;
        Assert.AreEqual(15834, RouteNext(15833, rt22), "T22: GX104 >= ambang ke cabang akrab (15834).");
        rt22.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        int gxBeforeCandy = rt22.state.FindRelation(104).guanxiScore;
        Assert.AreEqual(15850, RouteNext(15833, rt22), "T22: GX104 < ambang ke cabang permen (15850).");
        rt22.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1453 && nid == 15831) ? 15831 : (int?)null;
        SimEventRunner.TryTrigger(rt22, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt22.flags.GetValueOrDefault("lb20_permen"), "T22: lb20_permen terset di cabang permen.");
        Assert.AreEqual(gxBeforeCandy + _cfg.LibCandyGx, rt22.state.FindRelation(104).guanxiScore,
            "T22: GX 104 bertambah sesuai @lib_candy_gx.");

        // T23: 1454 tanpa DONE:1130 tidak terpicu
        var rt23 = NewRuntime(day: 22, block: SimTimeBlock.Siang);
        Assert.IsFalse(SimEventRunner.TryTrigger(rt23, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1454),
            "T23: 1454 tanpa DONE:1130 tidak boleh terpicu.");

        // T24: 1455 FLAG:zq_tahu_minyak vs tidak -> 15886 (猪油) vs 15887 (tidak ada daging)
        var rt24 = NewRuntime(day: 24, block: SimTimeBlock.Malam);
        rt24.flags["zq_tahu_minyak"] = 1;
        Assert.AreEqual(15886, RouteNext(15885, rt24), "T24: zq_tahu_minyak=1 ke node 猪油 (15886).");
        StringAssert.Contains("猪油", _dataset.nodesById[15886].dialogueText);
        rt24.flags["zq_tahu_minyak"] = 0;
        Assert.AreEqual(15887, RouteNext(15885, rt24), "T24: zq_tahu_minyak=0 ke node 15887.");

        // T25: cal_uts_start = 25 -> 1420 terpicu Hari 25 (bukan Hari 24), pengali UTS Hari 24 = 1.0
        Assert.AreEqual(25, _cfg.CalUtsStart, "T25: cal_uts_start wajib 25.");
        Assert.AreEqual(1.0, CalendarModifiers.For(24, _cfg).mhAcadMult, 1e-6, "T25: Pengali UTS Hari 24 wajib 1.0.");
        Assert.AreEqual(1.3125, CalendarModifiers.For(25, _cfg).mhAcadMult, 1e-6, "T25: Pengali UTS Hari 25 wajib 1.3125.");
        var rt25 = NewRuntime(day: 24, block: SimTimeBlock.Pagi);
        Assert.IsFalse(SimEventRunner.TryTrigger(rt25, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1420),
            "T25: 1420 tidak boleh terpicu Hari 24.");
        rt25.state.day = 25;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt25, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1420),
            "T25: 1420 wajib terpicu Hari 25.");

        // T26: Kalender 40 hari kerja + DB tbl_npc_presence & lib_candy_gx selaras
        Assert.AreEqual(40, CalendarDays.CountWorkdays(1, 60), "T26: Jumlah hari kerja wajib 40.");
        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM tbl_npc_presence WHERE state = 'AWAY';";
                Assert.AreEqual(2L, Convert.ToInt64(cmd.ExecuteScalar()), "T26: tbl_npc_presence wajib memiliki 2 rentang AWAY.");
            }
        }
    }
}
#endif
