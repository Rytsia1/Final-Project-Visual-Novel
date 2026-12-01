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
/// Pengujian T10 (07_EVENT.md Bagian 8): 25 Kasus Uji Black-Box (BVA) dari dokumen naskah:
/// - EV-01 Urus Izin Tinggal (15 kasus)
/// - EV-02 Minggu Culture Shock (10 kasus)
/// Seluruh ambang dan pengali dibaca dari BalanceConfig (bukan angka hardcoded naskah).
/// </summary>
[TestFixture]
public class Fase7fT10BvaTests
{
    private BalanceConfig _cfg;
    private Dictionary<string, ActivityDefinition> _catalog;
    private SimEventDataset _dataset;

    private static string DbPath => Path.Combine(Application.streamingAssetsPath, "game_database.db");

    [SetUp]
    public void SetUp()
    {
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
    }

    private SimEventRuntime NewRuntime(int day = 1, SimTimeBlock block = SimTimeBlock.Siang)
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
    // EV-01 URUS IZIN TINGGAL — 15 KASUS BVA (T10)
    // =========================================================================

    [Test]
    public void T10_EV01_All15BlackBoxCases_ReadFromBalanceConfig()
    {
        var s = SimState.CreateNewGame(_cfg);
        s.day = 5; // Jumat Siang (Workday)
        s.timeBlock = SimTimeBlock.Siang;

        // 1-3: Mandiri LP = @gate_lp_admin - 1 (Rute C gagal) vs @gate_lp_admin (Rute A) vs @gate_lp_admin + 1 (Rute A)
        s.lp = _cfg.GateLpAdmin - 1;
        Assert.IsFalse(ActivityRules.Resolve(_catalog["UR-01"], s, _cfg).succeeded, "EV01-1: LP < @gate_lp_admin gagal.");
        s.lp = _cfg.GateLpAdmin;
        Assert.IsTrue(ActivityRules.Resolve(_catalog["UR-01"], s, _cfg).succeeded, "EV01-2: LP == @gate_lp_admin berhasil.");
        s.lp = _cfg.GateLpAdmin + 1;
        Assert.IsTrue(ActivityRules.Resolve(_catalog["UR-01"], s, _cfg).succeeded, "EV01-3: LP > @gate_lp_admin berhasil.");

        // 4-6: Pendamping Edelweiss GX = @companion_min_guanxi - 1 (gagal) vs @companion_min_guanxi & +1 (Rute B berhasil)
        s.lp = _cfg.StartLp;
        var edel = s.FindRelation(104);
        edel.guanxiScore = _cfg.CompanionMinGuanxi - 1;
        Assert.IsFalse(ActivityRules.Resolve(_catalog["UR-01"], s, _cfg, new ActivityChoice { companionNpcId = 104 }).succeeded, "EV01-4");
        edel.guanxiScore = _cfg.CompanionMinGuanxi;
        Assert.IsTrue(ActivityRules.Resolve(_catalog["UR-01"], s, _cfg, new ActivityChoice { companionNpcId = 104 }).succeeded, "EV01-5");
        edel.guanxiScore = _cfg.CompanionMinGuanxi + 1;
        Assert.IsTrue(ActivityRules.Resolve(_catalog["UR-01"], s, _cfg, new ActivityChoice { companionNpcId = 104 }).succeeded, "EV01-6");

        // 7-8: Hari 5 Siang tersedia vs Hari 6 (Sabtu) terkunci
        s.day = 5; s.ur01Completed = false;
        Assert.IsTrue(ActivityRules.Check(_catalog["UR-01"], s, _cfg).isAvailable, "EV01-7");
        s.day = 6;
        Assert.IsFalse(ActivityRules.Check(_catalog["UR-01"], s, _cfg).isAvailable, "EV01-8");

        // 9-10: Hari = @admin_deadline_day + 1 Pagi: residence_done=0 memicu 1112 vs residence_done=1 tidak memicu 1112
        var rt09 = NewRuntime(day: _cfg.AdminDeadlineDay + 1, block: SimTimeBlock.Pagi);
        Assert.IsTrue(SimEventRunner.TryTrigger(rt09, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1112), "EV01-9");

        var rt10 = NewRuntime(day: _cfg.AdminDeadlineDay + 1, block: SimTimeBlock.Pagi);
        rt10.flags["ur01_admin_done"] = 1;
        rt10.state.ur01Completed = true;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt10, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1112), "EV01-10");

        // 11-12: UR-06 di card_due_day - 1 (tidak muncul) vs card_due_day Siang Workday (muncul)
        int dueDay = ActivityRules.ComputeCardDueDay(5, _cfg.CardDueOffsetDays);
        var sCard = SimState.CreateNewGame(_cfg);
        sCard.ur01Completed = true;
        sCard.cardDueDay = dueDay;
        sCard.cardCollected = false;
        sCard.timeBlock = SimTimeBlock.Siang;
        sCard.day = dueDay - 1;
        Assert.IsFalse(ActivityRules.Check(_catalog["UR-06"], sCard, _cfg).isAvailable, "EV01-11");
        sCard.day = dueDay;
        Assert.IsTrue(ActivityRules.Check(_catalog["UR-06"], sCard, _cfg).isAvailable, "EV01-12");

        // 13: EV-01d (1113) pilih dokumen salah dulu (14122: MH -5 sekali) lalu pilih 回执 (14124: card_collected = 1)
        var rt13 = NewRuntime(day: dueDay, block: SimTimeBlock.Siang);
        rt13.flags["ur01_admin_done"] = 1;
        rt13.state.ur01Completed = true;
        rt13.state.lp = _cfg.GateEv01dRead;
        int mhStart = rt13.state.mh;
        var optStepSeq = new Queue<int>(new[] { 14122, 14124 });
        rt13.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            (eid == 1113 && optStepSeq.Count > 0) ? optStepSeq.Dequeue() : (int?)null;
        SimEventRunner.TryTrigger(rt13, EventTriggerPoint.AFTER_ACTIVITY, "UR-06");
        Assert.AreEqual(mhStart - 5, rt13.state.mh, "EV01-13: Pilihan salah memberi MH -5 sekali.");
        Assert.AreEqual(1, rt13.flags["card_collected"], "EV01-13: 回执 menandai card_collected = 1.");

        // 14: LP = @gate_ev01d_read - 1 vs @gate_ev01d_read tanpa pendamping -> router 14121 (14123 vs 14122)
        var rt14 = NewRuntime(day: dueDay, block: SimTimeBlock.Siang);
        rt14.state.lp = _cfg.GateEv01dRead - 1;
        Assert.AreEqual(14123, RouteNext(14121, rt14), "EV01-14: Hanzi saja");
        rt14.state.lp = _cfg.GateEv01dRead;
        Assert.AreEqual(14122, RouteNext(14121, rt14), "EV01-14: Dengan terjemahan");

        // 15: Hari kerja ke-6 sejak card_due_day, card_collected=0 -> 1114 terpicu, GX 101 += @card_late_gx_penalty, FORCE_ACTIVITY_NEXT_BLOCK:UR-06
        int overdueDay = ActivityRules.ComputeCardOverdueDay(dueDay);
        var rt15 = NewRuntime(day: overdueDay, block: SimTimeBlock.Pagi);
        rt15.flags["ur01_admin_done"] = 1;
        rt15.flags["card_overdue"] = 1;
        rt15.state.ur01Completed = true;
        rt15.state.cardDueDay = dueDay;
        int gx101Before = rt15.state.FindRelation(101).guanxiScore;
        var f15 = SimEventRunner.TryTrigger(rt15, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(f15.Any(x => x.eventId == 1114), "EV01-15");
        Assert.AreEqual(gx101Before + _cfg.CardLateGxPenalty, rt15.state.FindRelation(101).guanxiScore, "EV01-15: GX Xiang Bai berkurang sesuai @card_late_gx_penalty.");
        Assert.AreEqual("UR-06", rt15.state.forcedActivityCode, "EV01-15: Slot Siang dipaksa ke UR-06.");
    }

    // =========================================================================
    // EV-02 MINGGU CULTURE SHOCK — 10 KASUS BVA (T10)
    // =========================================================================

    [Test]
    public void T10_EV02_All10BlackBoxCases_ReadFromBalanceConfig()
    {
        // 1-2: Hari = @cal_arrival_end vs @cal_arrival_end + 1, aktivitas MH -10 -> CeilCost(-10, CalArrivalMult) vs -10
        var sCal = SimState.CreateNewGame(_cfg);
        sCal.day = _cfg.CalArrivalEnd;
        sCal.timeBlock = SimTimeBlock.Malam;
        var akEnd = ActivityRules.Resolve(_catalog["AK-04"], sCal, _cfg);
        Assert.AreEqual(BalanceConfig.CeilCost(_catalog["AK-04"].deltaMh, _cfg.CalArrivalMult), akEnd.dMh, "EV02-1");

        sCal.day = _cfg.CalArrivalEnd + 1;
        var akAfter = ActivityRules.Resolve(_catalog["AK-04"], sCal, _cfg);
        Assert.AreEqual(_catalog["AK-04"].deltaMh, akAfter.dMh, "EV02-2");

        // 3-4: EV-02c (1122) LP = @gate_hanzi_read - 1 vs @gate_hanzi_read -> router 14521
        var rt3 = NewRuntime(day: 2, block: SimTimeBlock.Siang);
        rt3.state.lp = _cfg.GateHanziRead - 1;
        Assert.AreEqual(14523, RouteNext(14521, rt3), "EV02-3: Tanpa terjemahan");
        rt3.state.lp = _cfg.GateHanziRead;
        Assert.AreEqual(14522, RouteNext(14521, rt3), "EV02-4: Dengan terjemahan");

        // 5: EV-02d (1123) app_literacy 0 (gagal: router 14544) vs 1 (berhasil: router 14545 MH +3)
        rt3.state.appLiteracy = 0;
        Assert.AreEqual(14544, RouteNext(14543, rt3), "EV02-5: AL=0 ke cabang gagal");
        rt3.state.appLiteracy = 1;
        Assert.AreEqual(14545, RouteNext(14543, rt3), "EV02-5: AL=1 ke cabang berhasil (14545 MH+3)");
        Assert.AreEqual(3, _dataset.optionsByNode[14545][0].deltaMh);

        // 6: EV-02d (1123) Hari 3 tanpa makan/SO-01/UR-02 -> tidak terpicu saat AK-01, baru terpicu saat SO-01/UR-02 di Hari 4+
        var rt6 = NewRuntime(day: 3, block: SimTimeBlock.Siang);
        Assert.IsFalse(SimEventRunner.TryTrigger(rt6, EventTriggerPoint.AFTER_ACTIVITY, "AK-01").Any(x => x.eventId == 1123), "EV02-6");
        rt6.state.day = 4;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt6, EventTriggerPoint.AFTER_ACTIVITY, "SO-01").Any(x => x.eventId == 1123), "EV02-6");

        // 7: EV-02e (1124) kirim malam + ni (tanpa salam sopan lain) -> penalti sesuai WeChatLatePenalty + WeChatNiPenalty
        var rt7 = NewRuntime(day: 3, block: SimTimeBlock.Malam);
        int gxBefore7 = rt7.state.FindRelation(101).guanxiScore;
        rt7.policy.pickWeChatOverride = (npc, st) => new WeChatMessageChoices
        {
            sendLateAtNight = true,
            useCasualNi = true,
            skipGreetingAndIdentity = false,
            useVoiceNote = false
        };
        SimEventRunner.TryTrigger(rt7, EventTriggerPoint.BLOCK_START);
        int expectedWechatPen = _cfg.WeChatLatePenalty + _cfg.WeChatNiPenalty;
        Assert.AreEqual(gxBefore7 + expectedWechatPen, rt7.state.FindRelation(101).guanxiScore, "EV02-7: WeChat 22:00 + ni penalti sesuai config.");

        // 8: EV-02f (1125) MH = @homesick_mh_below - 1 vs @homesick_mh_below -> opsi video call (14593) muncul vs tidak
        var rt8 = NewRuntime(day: 5, block: SimTimeBlock.Malam);
        rt8.state.mh = _cfg.HomesickMhBelow - 1;
        Assert.IsTrue(_dataset.optionsByNode[14592].Any(o => o.optionId == 14593 && SimConditionEvaluator.Evaluate(o.conditionExpr, rt8.BuildConditionData())), "EV02-8: Video call muncul saat Homesick.");
        rt8.state.mh = _cfg.HomesickMhBelow;
        Assert.IsFalse(_dataset.optionsByNode[14592].Any(o => o.optionId == 14593 && SimConditionEvaluator.Evaluate(o.conditionExpr, rt8.BuildConditionData())), "EV02-8: Video call tersembunyi bila tidak Homesick.");

        // 9-10: EV-02h (1127) MH = @brainfog_mh_below - 1 vs @brainfog_mh_below (14613 vs 14611) & residence_done=0 memicu 14616 (14615)
        var rt9 = NewRuntime(day: _cfg.CalArrivalEnd, block: SimTimeBlock.Malam);
        rt9.state.mh = _cfg.BrainFogMhBelow - 1;
        Assert.AreEqual(14613, RouteNext(14610, rt9), "EV02-9: Cabang berat saat Brain Fog");
        rt9.state.mh = _cfg.BrainFogMhBelow;
        Assert.AreEqual(14611, RouteNext(14610, rt9), "EV02-9: Cabang ringan");
        rt9.flags["ur01_admin_done"] = 0;
        Assert.AreEqual(14616, RouteNext(14615, rt9), "EV02-10: Foreshadow EV-01c aktif saat ur01_admin_done = 0");
    }
}
#endif
