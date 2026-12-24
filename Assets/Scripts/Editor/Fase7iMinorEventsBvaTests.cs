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
/// Verifikasi Fase 7i:
/// - Atom evaluator APP:<kode> (WECHATPAY, ALIPAY, TAOBAO, BAIDUMAP) + penyimpanan UR-05 per aplikasi
/// - Prasyarat ev145x (tbl_npc_presence, AWAY/PRESENT, badai 12->11, cal_uts_start=25, T27-T29 1463->1450/1451)
/// - Seluruh 15 kasus uji BVA ev146x_minor_hari01_30 (1460-1466, node 15900-15999)
/// - Seluruh 18 kasus uji BVA ev147x_minor_hari31_60 (1470-1483, node 16000-16209), termasuk T1 cuaca HujanBadai
/// - Invarian simulasi 60 hari 4 arketipe (0 perubahan stat dari minor event, Softlock 0)
/// </summary>
[TestFixture]
public class Fase7iMinorEventsBvaTests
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
        return new SimEventRuntime
        {
            state = state,
            cfg = _cfg,
            catalog = _catalog,
            dataset = _dataset,
            policy = new SimEventPolicy { archetype = arch },
            completedEvents = { 104, 1050, 1112 } // event awal sudah lewat; satu titik cek = satu event cerita
        };
    }

    private int RouteNext(int routerNodeId, SimEventRuntime rt)
    {
        Assert.IsTrue(_dataset.nodesById.TryGetValue(routerNodeId, out var node), $"Node router {routerNodeId} harus ada.");
        return SimConditionEvaluator.Evaluate(node.conditionExpr, rt.BuildConditionData())
            ? node.nextDialogueId
            : node.altNextNodeId;
    }

    [Test]
    public void Prerequisite_AppAtomAndPerAppStorage_WorksInSimAndRuntimeContexts()
    {
        var rt = NewRuntime(day: 15, block: SimTimeBlock.Siang);
        Assert.IsFalse(SimConditionEvaluator.Evaluate("APP:WECHATPAY", rt.BuildConditionData()));
        Assert.IsFalse(SimConditionEvaluator.Evaluate("APP:ALIPAY", rt.BuildConditionData()));
        Assert.IsFalse(SimConditionEvaluator.Evaluate("APP:TAOBAO", rt.BuildConditionData()));
        Assert.IsFalse(SimConditionEvaluator.Evaluate("APP:BAIDUMAP", rt.BuildConditionData()));
        Assert.IsTrue(SimConditionEvaluator.Evaluate("!APP:BAIDUMAP", rt.BuildConditionData()));

        // Simulasi belajar UR-05 memilih aplikasi spesifik (mis. Taobao saja -> hanya APP:TAOBAO true)
        var outcome = ActivityRules.Resolve(_catalog["UR-05"], rt.state, _cfg, new ActivityChoice { appNameToLearn = "Taobao" });
        ActivityRules.ApplyOutcome(rt.state, outcome, _cfg);
        Assert.AreEqual(1, rt.state.appLiteracy);
        Assert.IsTrue(SimConditionEvaluator.Evaluate("APP:TAOBAO", rt.BuildConditionData()));
        Assert.IsFalse(SimConditionEvaluator.Evaluate("APP:ALIPAY", rt.BuildConditionData()));

        // Context dialog runtime
        var dlgCtx = new DialogueConditionContext();
        dlgCtx.appsLearned.Add("Alipay");
        dlgCtx.appsLearned.Add("Baidu Maps");
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("APP:ALIPAY && APP:BAIDUMAP", dlgCtx));
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("APP:WECHATPAY", dlgCtx));

        // Context EventManager runtime
        var evCtx = new EventEvaluationContext();
        evCtx.appsLearned.Add("WeChat Pay");
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("APP:WECHATPAY || APP:ALIPAY", evCtx.ToDialogueConditionContext()));
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("APP:TAOBAO", evCtx.ToDialogueConditionContext()));
    }

    [Test]
    public void FictionalAppNames_AndLegacySaveAliases_MapToCanonicalAppCodes()
    {
        CollectionAssert.AreEquivalent(
            new[] { "Tongxin Pay", "Huipay", "Xiaoshi", "Peta Dituyun" },
            SimState.AllLocalApps,
            "Daftar 4 aplikasi lokal harus memakai nama fiksi kanonik.");

        var rt = NewRuntime(day: 15, block: SimTimeBlock.Siang);
        var outcome = ActivityRules.Resolve(_catalog["UR-05"], rt.state, _cfg, new ActivityChoice { appNameToLearn = "Xiaoshi" });
        ActivityRules.ApplyOutcome(rt.state, outcome, _cfg);

        Assert.AreEqual("Xiaoshi", outcome.learnedAppName);
        Assert.IsTrue(SimConditionEvaluator.Evaluate("APP:TAOBAO", rt.BuildConditionData()));
        Assert.IsFalse(rt.state.GetUnlearnedApps().Contains("Xiaoshi"));

        // Save lama memakai nama nyata ("WeChat Pay", "Alipay", "Baidu Maps") -> tetap dikenali dan tidak ditawarkan ulang
        rt.state.appsLearned.Add("WeChat Pay");
        rt.state.appsLearned.Add("Alipay");
        rt.state.appsLearned.Add("Baidu Maps");
        Assert.IsTrue(SimConditionEvaluator.Evaluate("APP:WECHATPAY && APP:ALIPAY && APP:BAIDUMAP", rt.BuildConditionData()));
        Assert.IsEmpty(rt.state.GetUnlearnedApps(), "Keempat aplikasi harus dianggap sudah dikuasai meski sebagian berasal dari alias save lama.");
    }

    [Test]
    public void Ev145xCallbacks_And_Ev146x_AllFifteenBvaCases_Pass()
    {
        // Kasus 1: 1460 LP = @lp_tier1 - 1 vs @lp_tier1
        var rt1 = NewRuntime(day: 9, block: SimTimeBlock.Malam);
        rt1.state.lp = _cfg.LpTier1 - 1;
        Assert.AreEqual(15904, RouteNext(15902, rt1), "1460 Kasus 1: LP rendah ke baris angka saja (15904).");
        rt1.state.lp = _cfg.LpTier1;
        Assert.AreEqual(15903, RouteNext(15902, rt1), "1460 Kasus 1: LP >= @lp_tier1 ke baris membaca (15903).");

        // Kasus 2: 1460 KNOWN:104 -> pesan Edelweiss (15906)
        Assert.AreEqual(15906, RouteNext(15905, rt1), "1460 Kasus 2: KNOWN:104 tampilkan pesan Edelweiss.");
        rt1.state.FindRelation(104).affectionState = -1;
        Assert.AreEqual(15907, RouteNext(15905, rt1), "1460 Kasus 2: tanpa KNOWN:104 lewati pesan Edelweiss.");

        // Kasus 3 & 4: 1461 PU-02 di Hari 7 tidak terpicu; Hari 8-40 2x PU-02 hanya terpicu sekali (ONCE)
        var rt3 = NewRuntime(day: 7, block: SimTimeBlock.Siang);
        Assert.IsFalse(SimEventRunner.TryTrigger(rt3, EventTriggerPoint.AFTER_ACTIVITY, "PU-02:OK").Any(x => x.eventId == 1461),
            "1461 Kasus 3: Hari 7 tidak boleh memicu 1461.");
        rt3.state.day = 8;
        var f4a = SimEventRunner.TryTrigger(rt3, EventTriggerPoint.AFTER_ACTIVITY, "PU-02:OK");
        Assert.IsTrue(f4a.Any(x => x.eventId == 1461), "1461 Kasus 4: PU-02 di Hari 8 memicu 1461.");
        rt3.state.day = 9;
        var f4b = SimEventRunner.TryTrigger(rt3, EventTriggerPoint.AFTER_ACTIVITY, "PU-02:OK");
        Assert.IsFalse(f4b.Any(x => x.eventId == 1461), "1461 Kasus 4: PU-02 kedua tidak memicu 1461 lagi (ONCE).");

        // Kasus 5 & 6: 1462 tanpa aplikasi vs APP:ALIPAY
        var rt5 = NewRuntime(day: 16, block: SimTimeBlock.Siang);
        rt5.completedEvents.Add(1400); // pastikan 1462 berdiri sendiri
        Assert.AreEqual(15924, RouteNext(15922, rt5), "1462 Kasus 5: tanpa aplikasi ke cabang [SELAIN ITU].");
        var f5 = SimEventRunner.TryTrigger(rt5, EventTriggerPoint.BLOCK_START);
        var e5 = f5.FirstOrDefault(x => x.eventId == 1462);
        Assert.IsNotNull(e5);
        Assert.AreEqual(0, e5.chosenOptionIds.Count, "1462 Kasus 5: cabang [SELAIN ITU] tanpa pilihan.");
        Assert.AreEqual(1, rt5.flags.GetValueOrDefault("mn16_jalan"), "1462 Kasus 5: mn16_jalan diset otomatis.");

        var rt6 = NewRuntime(day: 16, block: SimTimeBlock.Siang);
        rt6.state.appsLearned.Add("Alipay");
        Assert.AreEqual(15923, RouteNext(15922, rt6), "1462 Kasus 6: APP:ALIPAY membuka Pilihan 1 (15923).");
        Assert.AreEqual(2, _dataset.optionsByNode[15923].Count, "1462 Kasus 6: opsi A dan B muncul.");

        // Kasus 7 & 8 + ev145x T27-T29: 1463 -> lb17_edel & lb17_bekal -> 1450 & 1451-B tanpa snack_stock berkurang
        var rt7 = NewRuntime(day: 17, block: SimTimeBlock.Siang);
        rt7.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1463 && nid == 15941) ? 15931 : (int?)null;
        SimEventRunner.TryTrigger(rt7, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt7.flags.GetValueOrDefault("lb17_edel"), "1463 Kasus 7: KNOWN:104 menyetel lb17_edel.");
        Assert.AreEqual(1, rt7.flags.GetValueOrDefault("lb17_bekal"), "1463 Kasus 8: Opsi A menyetel lb17_bekal.");

        // ev145x T29: 1450 dengan & tanpa lb17_edel
        rt7.state.day = 18;
        rt7.state.timeBlock = SimTimeBlock.Pagi;
        Assert.AreEqual(15778, RouteNext(15762, rt7), "T29: 1450 dengan lb17_edel lewat 15778 (versi singkat).");
        Assert.AreEqual(15779, RouteNext(15778, rt7), "T29: 1450 node 15779 tampil dengan lb17_edel.");
        var rtT29No = NewRuntime(day: 18, block: SimTimeBlock.Pagi);
        Assert.AreEqual(15763, RouteNext(15762, rtT29No), "T29: 1450 tanpa lb17_edel ke 15763 (versi penuh).");

        // ev145x T27 & Kasus 8: 1451 dengan snack_stock=0 & lb17_bekal=1 -> Opsi B muncul & dijalankan, stok tetap 0
        rt7.state.timeBlock = SimTimeBlock.Siang;
        rt7.state.snackStock = 0;
        var opt15782 = _dataset.optionsByNode[15786].Find(o => o.optionId == 15782);
        Assert.IsTrue(SimConditionEvaluator.Evaluate(opt15782.conditionExpr, rt7.BuildConditionData()), "T27/K8: 1451-B tersedia walau snack=0 jika lb17_bekal.");
        Assert.AreEqual(15794, RouteNext(15788, rt7), "T27: node teks bekal minimarket (15794) dipilih.");
        rt7.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1451 && nid == 15786) ? 15782 : (int?)null;
        SimEventRunner.TryTrigger(rt7, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(0, rt7.state.snackStock, "T27: stok camilan tetap 0.");

        // ev145x T28: snack_stock=2 & lb17_bekal=1 -> memakai bekal, stok tetap 2
        var rtT28 = NewRuntime(day: 18, block: SimTimeBlock.Siang);
        rtT28.state.snackStock = 2;
        rtT28.flags["lb17_bekal"] = 1;
        rtT28.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1451 && nid == 15786) ? 15782 : (int?)null;
        SimEventRunner.TryTrigger(rtT28, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(2, rtT28.state.snackStock, "T28: stok camilan tetap 2 karena memakai bekal 1463.");

        // Kasus 9, 10, 11: 1464 di Hari 25 Pagi (bersama 1420 prioritas 66 > 60)
        var rt9 = NewRuntime(day: 25, block: SimTimeBlock.Pagi);
        rt9.flags["ur01_admin_done"] = 1;
        rt9.completedEvents.Add(1112);
        rt9.completedEvents.Add(1050);
        rt9.state.lp = _cfg.LpTier1;
        var f9 = SimEventRunner.TryTrigger(rt9, EventTriggerPoint.BLOCK_START);
        int idx1420 = f9.FindIndex(x => x.eventId == 1420);
        int idx1464 = f9.FindIndex(x => x.eventId == 1464);
        Assert.IsTrue(idx1420 >= 0 && idx1464 >= 0 && idx1420 < idx1464, "1464 Kasus 11: 1420 (P=66) jalan lebih dulu daripada 1464 (P=60).");
        Assert.AreEqual(EventLogMode.FULL, f9[idx1464].mode, "1464 Kasus 11: 1464 wajib berjalan FULL.");
        Assert.AreEqual(0, f9[idx1464].chosenOptionIds.Count, "1464 Kasus 9: LP >= @lp_tier1 tanpa pilihan.");
        Assert.AreEqual(1, rt9.flags.GetValueOrDefault("uts_info_lengkap"), "1464 Kasus 9: langsung set uts_info_lengkap.");

        var rt10 = NewRuntime(day: 25, block: SimTimeBlock.Pagi);
        rt10.state.lp = _cfg.LpTier1 - 1;
        rt10.state.FindRelation(104).affectionState = -1;
        rt10.state.FindRelation(102).affectionState = -1;
        var opt15951 = _dataset.optionsByNode[15955].Find(o => o.optionId == 15951);
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt15951.conditionExpr, rt10.BuildConditionData()),
            "1464 Kasus 10: Opsi A sembunyi jika LP rendah dan tidak kenal 104 maupun 102.");

        // Kasus 12: 1465 GX:104 < ambang + verifikasi AK-03 Pagi single-focus AT
        var rt12 = NewRuntime(day: 28, block: SimTimeBlock.Pagi);
        rt12.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        Assert.AreEqual(15974, RouteNext(15972, rt12), "1465 Kasus 12: GX < ambang lewati pesan Edelweiss.");
        Assert.AreEqual(15977, RouteNext(15975, rt12), "1465 Kasus 12: GX < ambang ke cabang [SELAIN ITU] (15977).");
        int atBefore = rt12.state.at;
        int apBefore = rt12.state.ap;
        rt12.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1465 && nid == 15974) ? 15971 : (int?)null;
        SimEventRunner.TryTrigger(rt12, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(rt12.state.at > atBefore, "1465-A: AK-03 memberi gain AT.");
        Assert.AreEqual(apBefore, rt12.state.ap, "1465-A: AK-03 Pagi harus single-focus (AP tidak ikut naik ganda).");
        Assert.IsTrue(rt12.consumedSlotByEventAction, "1465-A: AK-03 Pagi menandai konsumsi blok.");

        // Kasus 13 & 14: 1466 Malam sebelum UTS
        var rt13 = NewRuntime(day: 29, block: SimTimeBlock.Malam);
        rt13.state.FindRelation(104).guanxiScore = _cfg.CompanionMinGuanxi;
        Assert.AreEqual(15993, RouteNext(15992, rt13), "1466 Kasus 13: !uts_info_lengkap tampilkan pengingat kartu (15993).");
        rt13.flags["uts_info_lengkap"] = 1;
        Assert.AreEqual(15994, RouteNext(15992, rt13), "1466 Kasus 13: jika sudah uts_info_lengkap lewati 15993.");

        var rt14 = NewRuntime(day: 29, block: SimTimeBlock.Malam);
        foreach (var r in rt14.state.relations) r.guanxiScore = _cfg.CompanionMinGuanxi - 1;
        var opt15981 = _dataset.optionsByNode[15994].Find(o => o.optionId == 15981);
        var opt15982 = _dataset.optionsByNode[15994].Find(o => o.optionId == 15982);
        var opt15983 = _dataset.optionsByNode[15994].Find(o => o.optionId == 15983);
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt15981.conditionExpr, rt14.BuildConditionData()), "1466 Kasus 14: A sembunyi.");
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt15982.conditionExpr, rt14.BuildConditionData()), "1466 Kasus 14: B sembunyi.");
        Assert.IsTrue(SimConditionEvaluator.Evaluate(opt15983.conditionExpr, rt14.BuildConditionData()), "1466 Kasus 14: hanya C muncul.");
    }

    [Test]
    public void Ev147x_T1WeatherMatch_And_AllEighteenBvaCases_Pass()
    {
        // T1: Cocokkan event hujan 1470-1475 dengan tbl_weather_calendar (HujanBadai hari >= 30: 33, 38, 44, 49, 53, 57)
        var stormDaysFromDb = new List<int>();
        var minorRainDays = new List<int>();
        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT day FROM tbl_weather_calendar WHERE day >= 30 AND weather = 'HujanBadai' ORDER BY day;";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) stormDaysFromDb.Add(Convert.ToInt32(r[0]));
                }
            }
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT min_day FROM tbl_events WHERE event_id BETWEEN 1470 AND 1475 ORDER BY event_id;";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) minorRainDays.Add(Convert.ToInt32(r[0]));
                }
            }
        }
        CollectionAssert.AreEqual(new[] { 33, 38, 44, 49, 53, 57 }, stormDaysFromDb, "T1: tbl_weather_calendar paruh kedua.");
        CollectionAssert.AreEqual(stormDaysFromDb, minorRainDays, "T1: min_day event 1470-1475 wajib cocok 1:1 dengan HujanBadai.");

        // T2: 1470 tanpa KNOWN:104 -> Opsi B (16002) tidak muncul
        var rt2 = NewRuntime(day: 33, block: SimTimeBlock.Pagi);
        rt2.state.FindRelation(104).affectionState = -1;
        var opt16002 = _dataset.optionsByNode[16002].Find(o => o.optionId == 16002);
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt16002.conditionExpr, rt2.BuildConditionData()), "T2: 1470 tanpa KNOWN:104 sembunyikan B.");

        // T3 & T4: 1471 LP >= @lp_tier1 vs LP rendah tanpa teman dikenal
        var rt3 = NewRuntime(day: 38, block: SimTimeBlock.Siang);
        rt3.state.lp = _cfg.LpTier1;
        var f3 = SimEventRunner.TryTrigger(rt3, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(0, f3.First(x => x.eventId == 1471).chosenOptionIds.Count, "T3: LP >= @lp_tier1 tanpa pilihan.");
        Assert.AreEqual(1, rt3.flags.GetValueOrDefault("mn38_lancar"), "T3: mn38_lancar diset otomatis.");

        var rt4 = NewRuntime(day: 38, block: SimTimeBlock.Siang);
        rt4.state.lp = _cfg.LpTier1 - 1;
        rt4.state.FindRelation(104).affectionState = -1;
        rt4.state.FindRelation(102).affectionState = -1;
        Assert.AreEqual(16019, RouteNext(16017, rt4), "T4: LP rendah menuju pilihan.");
        var opt16016 = _dataset.optionsByNode[16019].Find(o => o.optionId == 16016);
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt16016.conditionExpr, rt4.BuildConditionData()), "T4: hanya A dan C tanpa 104/102.");

        // T5: 1473 Hari 49 (Minggu) tidak menyebut kuliah
        var rt5 = NewRuntime(day: 49, block: SimTimeBlock.Pagi);
        Assert.IsFalse(rt5.state.IsWorkday, "T5: Hari 49 adalah akhir pekan.");
        Assert.IsFalse(_dataset.nodesById[16045].dialogueText.ToLowerInvariant().Contains("kuliah"), "T5: teks 1473 tidak menyebut kuliah.");

        // T6: 1474 tanpa DONE:1130 -> Opsi A (16061) tersembunyi
        var rt6 = NewRuntime(day: 53, block: SimTimeBlock.Siang);
        rt6.state.FindRelation(102).affectionState = 0;
        var opt16061 = _dataset.optionsByNode[16065].Find(o => o.optionId == 16061);
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt16061.conditionExpr, rt6.BuildConditionData()), "T6: 1474-A butuh DONE:1130.");

        // T7 & T8: 1475 Petir malam Hari 57
        var rt7 = NewRuntime(day: 57, block: SimTimeBlock.Malam);
        rt7.state.FindRelation(103).guanxiScore = _cfg.CompanionMinGuanxi - 1;
        Assert.AreEqual(16080, RouteNext(16076, rt7), "T7: GX:103 rendah melewati pesan Yang Mei.");
        var opt16075 = _dataset.optionsByNode[16080].Find(o => o.optionId == 16075);
        var opt16077 = _dataset.optionsByNode[16080].Find(o => o.optionId == 16077);
        Assert.IsFalse(SimConditionEvaluator.Evaluate(opt16075.conditionExpr, rt7.BuildConditionData()), "T7: Opsi A tersembunyi.");
        Assert.IsTrue(SimConditionEvaluator.Evaluate(opt16077.conditionExpr, rt7.BuildConditionData()), "T7: Opsi C tersedia.");

        var rt8 = NewRuntime(day: 57, block: SimTimeBlock.Malam);
        rt8.state.FindRelation(103).guanxiScore = _cfg.CompanionMinGuanxi;
        rt8.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1475 && nid == 16080) ? 16075 : (int?)null;
        rt8.policy.pickWeChatOverride = (npc, st) => new WeChatMessageChoices
        {
            sendLateAtNight = true,
            useCasualNi = true,
            skipGreetingAndIdentity = true,
            useVoiceNote = true
        };
        SimEventRunner.TryTrigger(rt8, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(0, rt8.flags.GetValueOrDefault("mn57_balas_yangmei"), "T8: pesan melanggar etika tidak menyetel mn57_balas_yangmei.");
        Assert.IsTrue(_dataset.nodesById[16083].dialogueText.Contains("好。"), "T8: node fail berisi balasan singkat '好。'.");

        // T9 & T10: 1476 & 1477 tidak menyebut 16 November + STATUS:Sakit memunculkan baris tambahan tanpa ubah PH/status
        for (int nid = 16090; nid <= 16110; nid++)
        {
            if (_dataset.nodesById.TryGetValue(nid, out var nd))
                Assert.IsFalse(nd.dialogueText.Contains("16 November"), $"T9: Node {nid} tidak boleh menyebut 16 November.");
        }
        var rt10 = NewRuntime(day: 56, block: SimTimeBlock.Malam);
        rt10.state.ph = _cfg.SickPhBelow - 5; // STATUS:Sakit aktif
        int phBefore = rt10.state.ph;
        Assert.AreEqual(16107, RouteNext(16106, rt10), "T10: STATUS:Sakit masuk baris tambahan 16107.");
        rt10.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1477 && nid == 16108) ? 16105 : (int?)null;
        SimEventRunner.TryTrigger(rt10, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(phBefore, rt10.state.ph, "T10: 1477 tidak mengubah PH.");
        Assert.IsTrue((rt10.state.GetStatuses(_cfg) & StatusFlag.Sick) != 0, "T10: Status Sakit tidak berubah.");

        // T11: 1478 (dipindah ke H40 Siang per keputusan S2 ST-MS3) dengan & tanpa APP:BAIDUMAP
        var rt11No = NewRuntime(day: 40, block: SimTimeBlock.Siang);
        Assert.AreEqual(16123, RouteNext(16121, rt11No), "T11: tanpa BAIDUMAP ke pilihan.");
        var rt11Yes = NewRuntime(day: 40, block: SimTimeBlock.Siang);
        rt11Yes.state.appsLearned.Add("Baidu Maps");
        Assert.AreEqual(16122, RouteNext(16121, rt11Yes), "T11: dengan BAIDUMAP ke node peta baidu.");
        SimEventRunner.TryTrigger(rt11Yes, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt11Yes.flags.GetValueOrDefault("mn35_peta_baidu"), "T11: mn35_peta_baidu diset.");

        // T12: 1479 tanpa APP:ALIPAY & WECHATPAY -> [SELAIN ITU] & mn41_batal
        var rt12 = NewRuntime(day: 41, block: SimTimeBlock.Siang);
        Assert.AreEqual(16141, RouteNext(16136, rt12), "T12: tanpa app bayar ke [SELAIN ITU].");
        var f12 = SimEventRunner.TryTrigger(rt12, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(f12.Any(x => x.eventId == 1479));
        Assert.AreEqual(1, rt12.flags.GetValueOrDefault("mn41_batal"), "T12: mn41_batal diset.");

        // T13: 1480 dengan & tanpa APP:TAOBAO
        var rt13No = NewRuntime(day: 47, block: SimTimeBlock.Siang);
        Assert.AreEqual(16153, RouteNext(16151, rt13No), "T13: tanpa Taobao paket rumah (16153).");
        SimEventRunner.TryTrigger(rt13No, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt13No.flags.GetValueOrDefault("mn47_paket"), "T13: mn47_paket tetap set tanpa Taobao.");
        var rt13Yes = NewRuntime(day: 47, block: SimTimeBlock.Siang);
        rt13Yes.state.appsLearned.Add("Taobao");
        Assert.AreEqual(16152, RouteNext(16151, rt13Yes), "T13: dengan Taobao paket Taobao (16152).");
        SimEventRunner.TryTrigger(rt13Yes, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rt13Yes.flags.GetValueOrDefault("mn47_paket"), "T13: mn47_paket diset.");

        // T14: 1481 tanpa aplikasi bayar -> mn51_dibayari tanpa pilihan
        var rt14 = NewRuntime(day: 51, block: SimTimeBlock.Siang);
        var f14 = SimEventRunner.TryTrigger(rt14, EventTriggerPoint.BLOCK_START);
        var e14 = f14.FirstOrDefault(x => x.eventId == 1481);
        Assert.IsNotNull(e14);
        Assert.AreEqual(0, e14.chosenOptionIds.Count, "T14: tanpa aplikasi bayar tanpa pilihan.");
        Assert.AreEqual(1, rt14.flags.GetValueOrDefault("mn51_dibayari"), "T14: mn51_dibayari diset.");

        // T15: 1483 tanpa 1480 -> cabang [SELAIN ITU] (16198)
        var rt15 = NewRuntime(day: 59, block: SimTimeBlock.Siang);
        Assert.AreEqual(16198, RouteNext(16196, rt15), "T15: tanpa mn47_paket ke 16198.");
        rt15.flags["mn47_paket"] = 1;
        Assert.AreEqual(16197, RouteNext(16196, rt15), "T15: dengan mn47_paket ke 16197.");
    }

    /// <summary>Kesetaraan SimEventRunner dengan EventManager: jatah satu titik cek (07_EVENT.md 3.2).</summary>
    [Test]
    public void TriggerPoint_PlaysOneCappedEvent_PlusMinorsAndChain()
    {
        SimEventDef Ev(int id, int prio, bool counts = true, int? chain = null, string onComplete = "") => new SimEventDef
        {
            eventId = id, priority = prio, minDay = 1, maxDay = 60, timeBlock = "Any", dayType = "Any", maxMh = 100, maxPh = 100,
            triggerPoint = "BLOCK_START", repeatMode = "ONCE", conditionExpr = "DAY == 40", onCompleteAction = onComplete, isEnabled = true, countsTowardCap = counts, chainAfter = chain
        };
        int[] Run(params SimEventDef[] defs)
        {
            var ds = new SimEventDataset();
            foreach (var d in defs) ds.AddEvent(d);
            ds.SortEvents();
            var rt = NewRuntime(day: 40, block: SimTimeBlock.Siang);
            rt.dataset = ds;
            return SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START).Where(x => x.mode == EventLogMode.FULL).Select(x => x.eventId).ToArray();
        }

        CollectionAssert.AreEqual(new[] { 9901 }, Run(Ev(9901, 60), Ev(9902, 50)), "Dua event cerita: hanya prioritas tertinggi.");
        CollectionAssert.AreEqual(new[] { 9901, 9903 }, Run(Ev(9901, 60), Ev(9902, 55), Ev(9903, 50, counts: false)), "Minor menyusul event cerita yang tidak memakan blok.");
        CollectionAssert.AreEqual(new[] { 9901 }, Run(Ev(9901, 60, onComplete: "CONSUME_SLOT_ON_COMPLETE"), Ev(9902, 50, counts: false)), "Minor tidak menyusul bila blok dimakan event cerita.");
        CollectionAssert.AreEqual(new[] { 9901 }, Run(Ev(9901, 60, onComplete: "ADVANCE_TO:Malam"), Ev(9902, 50, counts: false)), "Minor tidak menyusul bila waktu sudah digeser.");
        CollectionAssert.AreEqual(new[] { 1503 }, Run(Ev(1503, 60), Ev(9902, 50, counts: false)), "Minor tidak menyusul bab cerita utama.");
        CollectionAssert.AreEqual(new[] { 9902, 9901 }, Run(Ev(9901, 50), Ev(9902, 60, counts: false), Ev(9903, 40)), "Minor tidak memakan jatah.");
        CollectionAssert.AreEqual(new[] { 9901, 9902 }, Run(Ev(9901, 60), Ev(9902, 50, chain: 9901), Ev(9903, 55)), "Event berantai menyusul induknya.");
        CollectionAssert.AreEqual(new[] { 9901, 9902 }, Run(Ev(9901, 60), Ev(9902, 50, chain: 9901), Ev(9903, 50, chain: 9902)), "Rantai dibatasi event_max_per_trigger = 2.");
    }

    [Test]
    public void Ev146xCase15_And_Ev147x_T16_T17_T18_Full60DaySimulation_Pass()
    {
        var minorIds = new HashSet<int>(Enumerable.Range(1460, 8).Concat(Enumerable.Range(1470, 18)));
        Assert.AreEqual(26, minorIds.Count);
        Assert.IsTrue(minorIds.All(_dataset.eventsById.ContainsKey), "Semua minor event ada di dataset.");

        // T16 terisolasi: Hari 54-59 dengan UAS (1422 P=66) + cap blok Siang penuh -> 1482 & 1483 tertunda ke Malam, 0 event dibuang, 0 duplikat
        Assert.Greater(_dataset.eventsById[1422].priority, _dataset.eventsById[1482].priority, "T16: Prioritas UAS 1422 > 1482.");
        Assert.Greater(_dataset.eventsById[1422].priority, _dataset.eventsById[1483].priority, "T16: Prioritas UAS 1422 > 1483.");
        var rtT16 = NewRuntime(day: 55, block: SimTimeBlock.Siang);
        rtT16.completedEvents.Add(1410);
        rtT16.completedEvents.Add(1411);
        rtT16.completedEvents.Add(1412);
        // Tambahkan 2 event sementara P=80 pada Hari 55 Siang; yang pertama memakan blok -> 1482 tertunda ke Malam
        var dsCap = new SimEventDataset();
        foreach (var ev in _dataset.events) dsCap.AddEvent(ev);
        foreach (var nd in _dataset.nodesById.Values) dsCap.AddNode(nd);
        foreach (var list in _dataset.optionsByNode.Values)
        {
            foreach (var opt in list) dsCap.AddOption(opt);
        }
        dsCap.AddEvent(new SimEventDef { eventId = 9901, priority = 80, minDay = 55, maxDay = 55, timeBlock = "Siang", dayType = "Any", minMh = 0, maxMh = 100, minPh = 0, maxPh = 100, triggerPoint = "BLOCK_START", repeatMode = "ONCE", conditionExpr = "DAY == 55", onCompleteAction = "CONSUME_SLOT_ON_COMPLETE", isEnabled = true });
        dsCap.AddEvent(new SimEventDef { eventId = 9902, priority = 80, minDay = 55, maxDay = 55, timeBlock = "Siang", dayType = "Any", minMh = 0, maxMh = 100, minPh = 0, maxPh = 100, triggerPoint = "BLOCK_START", repeatMode = "ONCE", conditionExpr = "DAY == 55", isEnabled = true });
        dsCap.SortEvents();
        rtT16.dataset = dsCap;
        var f16Siang = SimEventRunner.TryTrigger(rtT16, EventTriggerPoint.BLOCK_START);
        // Satu titik cek = satu event cerita (07_EVENT.md 3.2); 9901 memakan blok Siang, jadi 1482 menunggu Malam
        CollectionAssert.AreEqual(new[] { 9901 }, f16Siang.Select(x => x.eventId).ToArray(), "T16: 1482 ditunda saat blok Siang dimakan event cerita.");
        rtT16.state.timeBlock = SimTimeBlock.Malam;
        var f16Malam = SimEventRunner.TryTrigger(rtT16, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(f16Malam.Any(x => x.eventId == 1482 && x.mode == EventLogMode.FULL), "T16: 1482 tetap jalan FULL di Malam tanpa dibuang.");

        foreach (SurveyArchetype arc in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var rFull = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, _dataset);

            // Softlock 0
            Assert.AreEqual(0, rFull.maxConsecutiveSoftlockDays, $"[{arc}] Softlock wajib 0.");

            // T18: Setiap minor event (ONCE) maksimal terpicu 1x
            foreach (int mid in minorIds)
            {
                int count = rFull.eventLog.Count(e => e.eventId == mid && e.mode != EventLogMode.SKIPPED_CAP);
                Assert.LessOrEqual(count, 1, $"T18 [{arc}]: Minor event {mid} terpicu {count}x.");
            }

            // T16 (arketipe sehat non-Burnout di Hari 55-59): 1482 & 1483 masing-masing berjalan tepat 1x tanpa duplikat
            if (arc == SurveyArchetype.Balanced || arc == SurveyArchetype.Penyendiri)
            {
                Assert.AreEqual(1, rFull.eventLog.Count(e => e.eventId == 1482 && e.mode == EventLogMode.FULL), $"T16 [{arc}]: 1482 wajib berjalan 1x.");
                Assert.AreEqual(1, rFull.eventLog.Count(e => e.eventId == 1483 && e.mode == EventLogMode.FULL), $"T16 [{arc}]: 1483 wajib berjalan 1x.");
            }

            // Bandingkan dengan dataset tanpa minor events 1460-1467 & 1470-1487: 0 perubahan stat
            var filteredDataset = new SimEventDataset();
            foreach (var ev in _dataset.events)
            {
                if (!minorIds.Contains(ev.eventId)) filteredDataset.AddEvent(ev);
            }
            filteredDataset.SortEvents();
            foreach (var nd in _dataset.nodesById.Values) filteredDataset.AddNode(nd);
            foreach (var list in _dataset.optionsByNode.Values)
            {
                foreach (var opt in list) filteredDataset.AddOption(opt);
            }
            var rWithoutMinor = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, filteredDataset);

            Assert.AreEqual(rWithoutMinor.day60Lp, rFull.day60Lp, $"T17 [{arc}]: LP H60 tidak boleh berubah karena minor event.");
            Assert.AreEqual(rWithoutMinor.day60At, rFull.day60At, $"T17 [{arc}]: AT H60 tidak boleh berubah karena minor event.");
            Assert.AreEqual(rWithoutMinor.day60Ap, rFull.day60Ap, $"T17 [{arc}]: AP H60 tidak boleh berubah karena minor event.");
            Assert.AreEqual(rWithoutMinor.day60AvgGuanxi, rFull.day60AvgGuanxi, 1e-6, $"T17 [{arc}]: AvgGX tidak boleh berubah karena minor event.");
            Assert.AreEqual(rWithoutMinor.burnoutCount, rFull.burnoutCount, $"T17 [{arc}]: Burnout tidak boleh berubah.");
            Assert.AreEqual(rWithoutMinor.sickCount, rFull.sickCount, $"T17 [{arc}]: Sakit tidak boleh berubah.");
            Assert.AreEqual(rWithoutMinor.utsPassed, rFull.utsPassed, $"T17 [{arc}]: Status kelulusan UTS tidak boleh berubah.");
        }
    }
}
#endif
