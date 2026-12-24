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
/// Pengujian Black-Box / BVA untuk seluruh 42 kasus uji dari keempat dokumen naskah Fase 7e:
/// ev1130_debut_haoran (10), ev120x_status_onset (10), ev130x_gagal_bahasa (10), ev14xx_sosial_kalender (12).
/// Seluruh ambang dibaca dari BalanceConfig, tidak ada angka hardcoded.
/// </summary>
[TestFixture]
public class Fase7eScriptBvaTests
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

    private SimEventRuntime NewRuntime(int day = 8, SimTimeBlock block = SimTimeBlock.Pagi, SurveyArchetype arc = SurveyArchetype.Balanced)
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
            policy = new SimEventPolicy { archetype = arc }
        };
    }

    private int RouteNext(int routerNodeId, SimEventRuntime rt)
    {
        var node = _dataset.nodesById[routerNodeId];
        bool ok = SimConditionEvaluator.Evaluate(node.conditionExpr, rt.BuildConditionData());
        return ok ? node.nextDialogueId : node.altNextNodeId;
    }

    private List<SimDialogueOptionDef> GetVisibleOptions(int nodeId, SimEventRuntime rt)
    {
        var cond = rt.BuildConditionData();
        return _dataset.optionsByNode[nodeId]
            .Where(o => string.IsNullOrWhiteSpace(o.conditionExpr) || SimConditionEvaluator.Evaluate(o.conditionExpr, cond))
            .ToList();
    }

    // =========================================================================
    // 1. ev1130_debut_haoran.md — 10 Kasus Uji BVA
    // =========================================================================

    [Test]
    public void Ev1130_Bva10Cases_DebutHaoran()
    {
        // Kasus 9: Sebelum event, Li Haoran (102) tidak dikenal (affectionState = -1) -> terkunci dari SO-02
        var rtPre = NewRuntime(day: 7, block: SimTimeBlock.Siang);
        Assert.AreEqual(-1, rtPre.state.FindRelation(102).affectionState);
        Assert.IsFalse(ActivityRules.Check(_catalog["SO-02"], rtPre.state, _cfg, 102).isAvailable);

        // Kasus 1: Hari 8, residence_late = 1 -> cabang singkat; d8_wechat_haoran = 1; GX Haoran 10
        var rtLate = NewRuntime(day: 8, block: SimTimeBlock.Pagi);
        rtLate.flags["residence_late"] = 1;
        var firedLate = SimEventRunner.TryTrigger(rtLate, EventTriggerPoint.AFTER_ACTIVITY, "AK-01");
        Assert.IsTrue(firedLate.Any(x => x.eventId == 1130 && x.mode == EventLogMode.FULL));
        Assert.AreEqual(1, rtLate.flags["d8_wechat_haoran"]);
        Assert.AreEqual(1, rtLate.flags["d8_hr_singkat"]);
        Assert.AreEqual(15009, RouteNext(15008, rtLate), "residence_late=1 menuju cabang singkat 15009.");
        Assert.AreEqual(10, rtLate.state.FindRelation(102).guanxiScore);

        // Kasus 2 & 10: Hari 8, residence_late = 0 -> Adegan 2-4 penuh (15020), Haoran kini dikenal & SO-02 tersedia
        var rtFull = NewRuntime(day: 8, block: SimTimeBlock.Pagi);
        rtFull.flags["residence_late"] = 0;
        var firedFull = SimEventRunner.TryTrigger(rtFull, EventTriggerPoint.AFTER_ACTIVITY, "AK-01");
        Assert.IsTrue(firedFull.Any(x => x.eventId == 1130));
        Assert.AreEqual(15020, RouteNext(15008, rtFull), "residence_late=0 menuju Adegan 2 penuh 15020.");
        Assert.GreaterOrEqual(rtFull.state.FindRelation(102).affectionState, 0);
        Assert.AreEqual(1, rtFull.flags["npc_known_102"]);
        rtFull.state.timeBlock = SimTimeBlock.Siang;
        Assert.IsTrue(ActivityRules.Check(_catalog["SO-02"], rtFull.state, _cfg, 102).isAvailable);

        // Kasus 3 & 4: LP = @gate_d4_lp - 1 vs @gate_d4_lp -> opsi P1-C (15003) & router 15021
        var rtGate = NewRuntime(day: 8, block: SimTimeBlock.Pagi);
        rtGate.state.lp = _cfg.GateD4Lp - 1;
        Assert.AreEqual(15025, RouteNext(15021, rtGate));
        Assert.IsFalse(GetVisibleOptions(15032, rtGate).Any(o => o.optionId == 15003));
        rtGate.state.lp = _cfg.GateD4Lp;
        Assert.AreEqual(15022, RouteNext(15021, rtGate));
        Assert.IsTrue(GetVisibleOptions(15032, rtGate).Any(o => o.optionId == 15003));

        // Kasus 5: LP = @lp_tier1 - 1 vs @lp_tier1 -> router 15002 (15004 vs 15003)
        rtGate.state.lp = _cfg.LpTier1 - 1;
        Assert.AreEqual(15004, RouteNext(15002, rtGate));
        rtGate.state.lp = _cfg.LpTier1;
        Assert.AreEqual(15003, RouteNext(15002, rtGate));

        // Kasus 6: missed_lab_report = 1 -> router 15027
        rtGate.flags["missed_lab_report"] = 0;
        Assert.AreEqual(15031, RouteNext(15027, rtGate));
        rtGate.flags["missed_lab_report"] = 1;
        Assert.AreEqual(15028, RouteNext(15027, rtGate));

        // Kasus 7: CE = @gate_d4_ce - 1 vs @gate_d4_ce -> router 15045
        rtGate.state.ce = _cfg.GateD4Ce - 1;
        Assert.AreEqual(15047, RouteNext(15045, rtGate));
        rtGate.state.ce = _cfg.GateD4Ce;
        Assert.AreEqual(15046, RouteNext(15045, rtGate));

        // Kasus 8: Hari 8 izin sakit (tanpa AK-01), lalu AK-01 pada Hari 9 -> 1130 tidak terpicu saat IZ-01, baru terpicu saat AK-01
        var rtSick = NewRuntime(day: 8, block: SimTimeBlock.Pagi);
        var firedIzin = SimEventRunner.TryTrigger(rtSick, EventTriggerPoint.AFTER_ACTIVITY, "IZ-01");
        Assert.IsFalse(firedIzin.Any(x => x.eventId == 1130));
        rtSick.state.day = 9;
        var firedNextAk01 = SimEventRunner.TryTrigger(rtSick, EventTriggerPoint.AFTER_ACTIVITY, "AK-01");
        Assert.IsTrue(firedNextAk01.Any(x => x.eventId == 1130 && x.mode == EventLogMode.FULL));
    }

    // =========================================================================
    // 2. ev120x_status_onset.md — 10 Kasus Uji BVA
    // =========================================================================

    [Test]
    public void Ev120x_Bva10Cases_StatusOnset()
    {
        // Kasus 1 & 2: PH = @sick_ph_below vs @sick_ph_below - 1
        var rt1 = NewRuntime(day: 10, block: SimTimeBlock.Siang);
        rt1.state.ph = _cfg.SickPhBelow;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt1, EventTriggerPoint.STATUS_ONSET, "Sick").Any(x => x.eventId == 1203));
        rt1.state.ph = _cfg.SickPhBelow - 1;
        var f1 = SimEventRunner.TryTrigger(rt1, EventTriggerPoint.STATUS_ONSET, "Sick");
        Assert.IsTrue(f1.Any(x => x.eventId == 1203 && x.mode == EventLogMode.FULL));

        // Kasus 3: Onset Sakit kedua kalinya -> TOAST
        rt1.state.ph = 50;
        Assert.IsEmpty(SimEventRunner.TryTrigger(rt1, EventTriggerPoint.STATUS_ONSET, "Sick")); // lepas onset
        rt1.state.day = 15;
        rt1.state.ph = _cfg.SickPhBelow - 1;
        var f2 = SimEventRunner.TryTrigger(rt1, EventTriggerPoint.STATUS_ONSET, "Sick");
        Assert.IsTrue(f2.Any(x => x.eventId == 1203 && x.mode == EventLogMode.TOAST));

        // Kasus 4: Onset Sakit di blok Malam (15102) vs Siang (15101)
        var rtMalam = NewRuntime(day: 10, block: SimTimeBlock.Malam);
        Assert.AreEqual(15102, RouteNext(15100, rtMalam));
        rtMalam.state.timeBlock = SimTimeBlock.Siang;
        Assert.AreEqual(15101, RouteNext(15100, rtMalam));

        // Kasus 5: 1203 opsi C (15103) dengan GX:104 = @companion_min_guanxi - 1 vs >= @companion_min_guanxi
        rtMalam.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        Assert.IsFalse(GetVisibleOptions(15105, rtMalam).Any(o => o.optionId == 15103));
        rtMalam.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi;
        Assert.IsTrue(GetVisibleOptions(15105, rtMalam).Any(o => o.optionId == 15103));

        // Kasus 6 & 7: MH < @homesick_mh_below Hari 5 Malam (tidak terpicu) vs Hari 9 Malam (1201 penuh)
        var rtHs = NewRuntime(day: 5, block: SimTimeBlock.Malam);
        rtHs.state.mh = _cfg.HomesickMhBelow - 1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rtHs, EventTriggerPoint.STATUS_ONSET, "Homesick").Any(x => x.eventId == 1201));
        rtHs.state.day = 9;
        var fHs = SimEventRunner.TryTrigger(rtHs, EventTriggerPoint.STATUS_ONSET, "Homesick");
        Assert.IsTrue(fHs.Any(x => x.eventId == 1201 && x.mode == EventLogMode.FULL));

        // Kasus 8: 1201 opsi A (15121 -> APPLY_ACTIVITY:PU-04) menghilangkan Homesick & memulihkan MH
        var rtHsOpt = NewRuntime(day: 9, block: SimTimeBlock.Malam);
        rtHsOpt.state.mh = _cfg.HomesickMhBelow - 1;
        rtHsOpt.policy.pickOptionOverride = (eid, nid, opts, s, c) => eid == 1201 ? 15121 : (int?)null;
        SimEventRunner.TryTrigger(rtHsOpt, EventTriggerPoint.STATUS_ONSET, "Homesick");
        Assert.IsTrue(rtHsOpt.state.homesickSuppressed);
        Assert.AreEqual(_cfg.HomesickMhBelow - 1 + _cfg.Pu04HomesickMh, rtHsOpt.state.mh);

        // Kasus 9 & 10: 1202 hanya Edelweiss dikenal (router 15149 -> 15150) & opsi A mereset DS top known peer tanpa ubah GX
        var rtWd = NewRuntime(day: 10, block: SimTimeBlock.Malam);
        rtWd.state.mh = _cfg.WithdrawnMhBelow - 1;
        var edel = rtWd.state.FindRelation(104);
        edel.daysSinceLastInteract = 4;
        edel.guanxiScore = 22;
        // Revisi 15 Des: SO-02 maksimal 1x per NPC per hari -> pesan kedua tanpa efek (dulu: DS direset tanpa GX)
        rtWd.state.wechatGreetedNpcIdsToday.Add(104);
        Assert.AreEqual(15150, RouteNext(15149, rtWd));
        rtWd.policy.pickOptionOverride = (eid, nid, opts, s, c) => eid == 1202 ? 15141 : (int?)null;
        SimEventRunner.TryTrigger(rtWd, EventTriggerPoint.STATUS_ONSET, "Withdrawn");
        Assert.AreEqual(4, edel.daysSinceLastInteract, "SO-02 kedua di hari yang sama tidak mereset DS");
        Assert.AreEqual(22, edel.guanxiScore);
        Assert.IsFalse(edel.interactedToday, "SO-02 bukan tatap muka");
    }

    // =========================================================================
    // 3. ev130x_gagal_bahasa.md — 10 Kasus Uji BVA
    // =========================================================================

    [Test]
    public void Ev130x_Bva10Cases_LanguageFail()
    {
        // Kasus 1, 2, 3, 4: UR-02 gagal di LP = @gate_lp_food - 1 (1301 FULL, opsi C LP+1), tidak gagal di @gate_lp_food, ulang -> TOAST
        var rt = NewRuntime(day: 6, block: SimTimeBlock.Siang);
        rt.state.lp = _cfg.GateLpFood - 1;
        var ur02Fail = ActivityRules.Resolve(_catalog["UR-02"], rt.state, _cfg);
        Assert.IsFalse(ur02Fail.succeeded);
        rt.policy.pickOptionOverride = (eid, nid, opts, s, c) => eid == 1301 ? 15203 : (int?)null;
        var f1301 = SimEventRunner.TryTrigger(rt, EventTriggerPoint.AFTER_ACTIVITY, "UR-02:FAIL");
        Assert.IsTrue(f1301.Any(x => x.eventId == 1301 && x.mode == EventLogMode.FULL));
        Assert.AreEqual(_cfg.GateLpFood, rt.state.lp, "Opsi C (15203) menambah LP +1 sekali.");

        Assert.IsTrue(ActivityRules.Resolve(_catalog["UR-02"], rt.state, _cfg).succeeded, "Pada LP = @gate_lp_food, UR-02 sukses.");
        rt.state.lp = _cfg.GateLpFood - 1;
        var f1301Toast = SimEventRunner.TryTrigger(rt, EventTriggerPoint.AFTER_ACTIVITY, "UR-02:FAIL");
        Assert.IsTrue(f1301Toast.Any(x => x.eventId == 1301 && x.mode == EventLogMode.TOAST));
        Assert.AreEqual(_cfg.GateLpFood - 1, rt.state.lp, "Mode TOAST tidak memutar opsi LP +1 lagi.");

        // Kasus 5 & 6: 1302 router 15230 membedakan AL < 1 (varian app 15231) vs LP < @gate_lp_kuaidi & AL >= 1 (varian SMS 15232)
        rt.state.appLiteracy = 0;
        Assert.AreEqual(15231, RouteNext(15230, rt));
        rt.state.appLiteracy = 1;
        Assert.AreEqual(15232, RouteNext(15230, rt));

        // Kasus 7: 1302 opsi B (15232), hanya Edelweiss dikenal -> router 15242/15243 ke Edelweiss (15244)
        Assert.AreEqual(15243, RouteNext(15242, rt));
        Assert.AreEqual(15244, RouteNext(15243, rt));

        // Kasus 8, 9, 10: 1303 s1203_kabari_edelweiss=1 (15266), GX:104 < @companion_min_guanxi sembunyikan opsi C (15263), opsi A (15261) CE+1
        rt.flags["s1203_kabari_edelweiss"] = 1;
        Assert.AreEqual(15266, RouteNext(15265, rt));
        rt.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        Assert.IsFalse(GetVisibleOptions(15268, rt).Any(o => o.optionId == 15263));
        int startCe = rt.state.ce;
        rt.policy.pickOptionOverride = (eid, nid, opts, s, c) => eid == 1303 ? 15261 : (int?)null;
        SimEventRunner.TryTrigger(rt, EventTriggerPoint.AFTER_ACTIVITY, "UR-04:FAIL");
        Assert.AreEqual(startCe + 1, rt.state.ce);
    }

    // =========================================================================
    // 4. ev14xx_sosial_kalender.md — 12 Kasus Uji BVA
    // =========================================================================

    [Test]
    public void Ev14xx_Bva12Cases_SocialAndCalendar()
    {
        // Kasus 1 & 2: Hari 10 Malam, DONE:1130 = 0 tidak memicu 1401 vs DONE:1130 = 1 memicu 1401
        var rt1401 = NewRuntime(day: 10, block: SimTimeBlock.Malam);
        Assert.IsFalse(SimEventRunner.TryTrigger(rt1401, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1401));
        rt1401.completedEvents.Add(1130);
        rt1401.state.FindRelation(102).affectionState = 0;

        // Kasus 3: 1401 opsi A (15301) -> GROUP_ARGUE_PUBLIC ke 101 & GX 102 -2
        int gx101Before = rt1401.state.FindRelation(101).guanxiScore;
        int gx102Before = rt1401.state.FindRelation(102).guanxiScore;
        rt1401.policy.pickOptionOverride = (eid, nid, opts, s, c) => eid == 1401 ? 15301 : (int?)null;
        var f1401 = SimEventRunner.TryTrigger(rt1401, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(f1401.Any(x => x.eventId == 1401));
        Assert.AreEqual(gx101Before + _cfg.GetDeclineGuanxiDelta("GROUP_ARGUE_PUBLIC"), rt1401.state.FindRelation(101).guanxiScore);
        Assert.AreEqual(gx102Before - 2, rt1401.state.FindRelation(102).guanxiScore);

        // Kasus 4: 1401 opsi B (15302) kirim malam ("sekarang") -> DECLINE_PUBLIC_YES + penalti larut malam
        var rt1401B = NewRuntime(day: 10, block: SimTimeBlock.Malam);
        rt1401B.completedEvents.Add(1130);
        rt1401B.completedEvents.Add(104); // Hari 4 sudah lewat; satu titik cek = satu event cerita
        rt1401B.state.FindRelation(102).affectionState = 0;
        int gx101StartB = rt1401B.state.FindRelation(101).guanxiScore;
        rt1401B.policy.pickOptionOverride = (eid, nid, opts, s, c) => eid == 1401 ? 15302 : (int?)null;
        rt1401B.policy.pickWeChatOverride = (npc, s) => new WeChatMessageChoices
        {
            sendLateAtNight = true,
            useCasualNi = false,
            skipGreetingAndIdentity = false,
            useVoiceNote = false
        }; // Malam: -6 larut malam
        SimEventRunner.TryTrigger(rt1401B, EventTriggerPoint.BLOCK_START);
        int expectedPenB = _cfg.GetDeclineGuanxiDelta("DECLINE_PUBLIC_YES") + _cfg.WeChatLatePenalty;
        Assert.AreEqual(gx101StartB + expectedPenB, rt1401B.state.FindRelation(101).guanxiScore);

        // Kasus 5 & 6: 1410 pada GX:104 = @companion_min_guanxi - 1 & pada LN:104 = @ln_stop_invite
        var rt1410 = NewRuntime(day: 9, block: SimTimeBlock.Siang);
        rt1410.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt1410, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1410));

        rt1410.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi;
        rt1410.state.FindRelation(104).lonelinessMeter = _cfg.LnStopInvite;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt1410, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1410));

        // Kasus 7 & 8: 1410 terpicu Hari 9 (pemicu 1), dicek Hari 15 (terblokir cooldown 7) vs Hari 16 (terpicu lagi varian ke-2)
        rt1410.state.FindRelation(104).lonelinessMeter = 0;
        rt1410.policy.pickOptionOverride = (eid, nid, opts, s, c) => eid == 1410 ? 15352 : (int?)null;
        var fDay9 = SimEventRunner.TryTrigger(rt1410, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(fDay9.Any(x => x.eventId == 1410));
        // Varian ke-1 (count=1 -> EVTVAR:1410:2==0 true -> 15355)
        Assert.AreEqual(1, rt1410.eventTriggerCounts[1410]);
        Assert.AreEqual(15355, RouteNext(15351, rt1410));

        rt1410.state.day = 15;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt1410, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1410));
        rt1410.state.day = 16;
        var fDay16 = SimEventRunner.TryTrigger(rt1410, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(fDay16.Any(x => x.eventId == 1410));
        // Varian ke-2 (count=2 -> EVTVAR:1410:2==0 false -> 15356)
        Assert.AreEqual(2, rt1410.eventTriggerCounts[1410]);
        Assert.AreEqual(15356, RouteNext(15351, rt1410));

        // Kasus 9: 1411 diterima (FORCE_ACTIVITY_NEXT_BLOCK:SO-06:npc=103:cancel=15418), pemain Sakit di Malam -> batal tanpa penalti & node 15418 "Please rest well"
        var rt1411 = NewRuntime(day: 10, block: SimTimeBlock.Siang);
        rt1411.completedEvents.Add(1490); // pintu arc (P=51) sudah tayang di H9
        rt1411.state.FindRelation(103).affectionState = 0;
        rt1411.state.FindRelation(103).guanxiScore = _cfg.CompanionMinGuanxi;
        rt1411.policy.pickOptionOverride = (eid, nid, opts, s, c) => eid == 1411 ? 15401 : (int?)null;
        SimEventRunner.TryTrigger(rt1411, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual("SO-06", rt1411.state.forcedActivityCode);
        Assert.AreEqual(15418, rt1411.state.forcedActivityCancelNodeId);
        Assert.IsTrue(_dataset.nodesById[15418].dialogueText.Contains("Please rest well"));

        // Kasus 10: 1412 dengan janji kopi aktif -> router 15459 memilih node 15460 ("u still owe me")
        var rt1412 = NewRuntime(day: 11, block: SimTimeBlock.Siang);
        rt1412.flags["d8_hr_tawaran_kopi"] = 1;
        rt1412.state.promises.Add(new SimPromise { promiseId = 1, npcId = 102, createdDay = 8, deadlineDay = 11, status = 0 });
        Assert.AreEqual(15460, RouteNext(15459, rt1412));
        Assert.IsTrue(_dataset.nodesById[15460].dialogueText.Contains("u still owe me"));

        // Kasus 11 & 12: Hari @cal_uts_start Pagi -> 1420 menyalakan badge UTS; Hari @cal_uts_end + 1 -> badge UTS mati
        var report = HeadlessSimulationRunner.Run60Days(SurveyArchetype.Balanced, _catalog, _cfg, _cfg.CalUtsEnd + 1, _dataset);
        Assert.IsTrue(report.eventLog.Any(r => r.eventId == 1420 && r.day == _cfg.CalUtsStart), "1420 harus terpicu pada @cal_uts_start.");
        Assert.AreEqual(0, report.finalFlags.TryGetValue("hud_badge_UTS", out int badgeVal) ? badgeVal : 0, "Badge UTS wajib mati setelah @cal_uts_end.");
        Assert.IsTrue(CalendarModifiers.GetHudBadgeTooltip("UTS", _cfg).Contains("×"));
    }
}
#endif
