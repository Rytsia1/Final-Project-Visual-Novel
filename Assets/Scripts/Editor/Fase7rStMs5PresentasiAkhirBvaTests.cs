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
/// Verifikasi Fase 7r: Main Story ST-MS5A: Presentasi Akhir (Event 1522, H58 Selasa Pagi, node 17200-17399).
/// Menutup seluruh 36 kasus uji (T1-T36) dari Lampiran D st_ms5_presentasi_akhir.md,
/// pengaman janji tertulis H59, pencadangan slot H58 Pagi terhadap Event 1 (Rumor), HUD, nama fiksi,
/// dan simulasi 60 hari 4 arketipe.
/// </summary>
[TestFixture]
public class Fase7rStMs5PresentasiAkhirBvaTests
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

    private SimEventRuntime NewRuntime(int day = 58, SimTimeBlock block = SimTimeBlock.Pagi, SurveyArchetype arch = SurveyArchetype.Balanced)
    {
        var state = SimState.CreateNewGame(_cfg);
        state.day = day;
        state.timeBlock = block;
        state.ur01Completed = true;
        state.cardCollected = true;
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
        return rt;
    }

    private int RouteNext(int routerNodeId, SimEventRuntime rt)
    {
        Assert.IsTrue(_dataset.nodesById.TryGetValue(routerNodeId, out var node), $"Node router {routerNodeId} harus ada.");
        return SimConditionEvaluator.Evaluate(node.conditionExpr, rt.BuildConditionData())
            ? node.nextDialogueId
            : node.altNextNodeId;
    }

    private List<SimDialogueOptionDef> VisibleOptions(int nodeId, SimEventRuntime rt)
    {
        Assert.IsTrue(_dataset.optionsByNode.TryGetValue(nodeId, out var opts), $"Opsi untuk node {nodeId} harus ada.");
        var ctx = rt.BuildConditionData();
        return opts.Where(o => string.IsNullOrWhiteSpace(o.conditionExpr) || SimConditionEvaluator.Evaluate(o.conditionExpr, ctx)).ToList();
    }

    private static int GetFlag(SimEventRuntime rt, string key) => rt.flags.TryGetValue(key, out int v) ? v : 0;

    private static int GetGx(SimEventRuntime rt, int npcId)
    {
        var rel = rt.state.FindRelation(npcId);
        return rel != null ? rel.guanxiScore : 0;
    }

    private static void SetChoiceMap(SimEventRuntime rt, Dictionary<int, int> map)
    {
        rt.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
        {
            if (map != null && map.TryGetValue(nid, out int want) && opts.Any(o => o.optionId == want))
                return want;
            return null;
        };
    }

    private SimEventRuntime RunMs5Scenario(
        int at, int ap, int ce,
        bool onTrack = true, bool tunda = false, bool cadanganDua = true, bool catatanPerubahan = false,
        bool tautanDiam = false, bool ms4JanjiDitepati = false,
        int ch1 = 17201, int ch2 = 17211, int ch3 = 17222, int ch4 = 17232, int ch5 = 17241,
        int nBantu = 1)
    {
        var rt = NewRuntime(day: 58, block: SimTimeBlock.Pagi);
        rt.state.at = at;
        rt.state.ap = ap;
        rt.state.ce = ce;
        rt.state.FindRelation(101).guanxiScore = 50;
        rt.flags["ms4_selesai"] = 1;
        rt.flags["ms4_on_track"] = onTrack ? 1 : 0;
        rt.flags["ms4_rencana_tunda"] = tunda ? 1 : 0;
        rt.flags["ms4_cadangan_dua"] = cadanganDua ? 1 : 0;
        rt.flags["ms4_catatan_perubahan"] = catatanPerubahan ? 1 : 0;
        rt.flags["ms4_tautan_diam"] = tautanDiam ? 1 : 0;
        rt.flags["ms4_janji_ditepati"] = ms4JanjiDitepati ? 1 : 0;
        rt.flags["ms3_n_bantu"] = nBantu;
        if (nBantu >= 1) rt.flags["ms3_bantu_ym"] = 1;

        SetChoiceMap(rt, new Dictionary<int, int>
        {
            { 17210, ch1 },
            { 17285, ch2 },
            { 17325, ch3 },
            { 17345, ch4 },
            { 17365, ch5 }
        });
        var fired = SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(fired.Any(f => f.eventId == 1522 && f.mode == EventLogMode.FULL), "Event 1522 harus terpicu.");
        return rt;
    }

    private static string HasilLabel(SimEventRuntime rt)
    {
        int b = GetFlag(rt, "ms5_hasil_baik");
        int c = GetFlag(rt, "ms5_hasil_cukup");
        int k = GetFlag(rt, "ms5_hasil_buruk");
        Assert.AreEqual(1, b + c + k, "Tepat satu flag ms5_hasil_* harus aktif.");
        return b == 1 ? "baik" : (c == 1 ? "cukup" : "buruk");
    }

    [Test]
    public void ConfigDatabaseAndFictionalNames_AreCleanAndInRange()
    {
        Assert.AreEqual(70, _cfg.Ms5AtMin, "S2: ms5_at_min harus 70.");
        Assert.AreEqual(70, _cfg.Ms5ApMin, "S2: ms5_ap_min harus 70.");
        Assert.IsTrue(_dataset.eventsById.ContainsKey(1522), "Event 1522 (ST-MS5A) harus terdaftar.");

        string[] forbidden = { "Qingdao", "WeChat", "Alipay", "Taobao", "Baidu", "Didi", "12306", "Xuexitong", "Honor of Kings", "WeTalk", "[TODO-NARASI]" };
        int nodeCount = 0;
        int optCount = 0;
        for (int nid = 17200; nid <= 17399; nid++)
        {
            if (_dataset.nodesById.TryGetValue(nid, out var node))
            {
                nodeCount++;
                foreach (string bad in forbidden)
                {
                    Assert.IsFalse(node.dialogueText.IndexOf(bad, StringComparison.OrdinalIgnoreCase) >= 0, $"Node {nid} tidak boleh memuat '{bad}'.");
                    Assert.IsFalse(node.speakerName.IndexOf(bad, StringComparison.OrdinalIgnoreCase) >= 0, $"Speaker {nid} tidak boleh memuat '{bad}'.");
                }
            }
            if (_dataset.optionsByNode.TryGetValue(nid, out var opts))
            {
                foreach (var opt in opts)
                {
                    optCount++;
                    Assert.IsTrue(opt.optionId >= 17200 && opt.optionId <= 17399);
                    foreach (string bad in forbidden)
                    {
                        Assert.IsFalse(opt.optionText.IndexOf(bad, StringComparison.OrdinalIgnoreCase) >= 0, $"Option {opt.optionId} tidak boleh memuat '{bad}'.");
                    }
                }
            }
        }
        Assert.GreaterOrEqual(nodeCount, 120, "ST-MS5A harus memuat seluruh node adegan 1-6 di 17200-17399.");
        Assert.AreEqual(16, optCount, "ST-MS5A harus memuat 16 opsi (Pilihan 1-5).");
    }

    [Test]
    public void T1_To_T16_ResultFormulaCapsTundaRecoveryAndSourceThree()
    {
        // T1: AT=80 AP=80 CE=30, on_track, cadangan_dua, 2A/3B/4B -> baik
        Assert.AreEqual("baik", HasilLabel(RunMs5Scenario(80, 80, 30)));

        // T2: bluff (3A) -> di-cap ke cukup
        Assert.AreEqual("cukup", HasilLabel(RunMs5Scenario(80, 80, 30, ch3: 17221)));

        // T3 & T21: bantah (4A) -> di-cap ke cukup + GROUP_ARGUE_PUBLIC ke 101 tepat 1x
        var rt3 = RunMs5Scenario(80, 80, 30, ch4: 17231);
        Assert.AreEqual("cukup", HasilLabel(rt3), "T3: 4A bantah di-cap ke cukup.");
        Assert.AreEqual(50 + _cfg.WeChatGroupArguePenalty, GetGx(rt3, 101), "T3/T21: GROUP_ARGUE_PUBLIC ke 101 tepat 1x.");

        // T4: Tunda (bukan on_track, prep=3, live=3 -> 6 -> baik -> turun 1 -> cukup)
        Assert.AreEqual("cukup", HasilLabel(RunMs5Scenario(80, 80, 30, onTrack: false, tunda: true)), "T4/S3: Balanced + Tunda turun dari baik ke cukup.");

        // T5-T8: Batas bawah AT=70/69, AP=70/69, CE=25/24
        Assert.AreEqual("baik", HasilLabel(RunMs5Scenario(70, 70, 25)), "T5: 70/70/25 -> prep=4, points=7 -> baik.");
        Assert.AreEqual("baik", HasilLabel(RunMs5Scenario(69, 70, 25)), "T6: 69/70/25 -> prep=3, points=6 -> baik.");
        Assert.AreEqual("cukup", HasilLabel(RunMs5Scenario(69, 69, 25)), "T7: 69/69/25 -> prep=2, points=5 -> cukup.");
        Assert.AreEqual("cukup", HasilLabel(RunMs5Scenario(69, 69, 24)), "T8: 69/69/24 -> prep=1, points=4 -> cukup.");

        // T9-T11: PureSocial (AT=0, AP=61, CE=10, bukan on_track)
        Assert.AreEqual("cukup", HasilLabel(RunMs5Scenario(0, 61, 10, onTrack: false)), "T9: PureSocial 2A/3B/4B -> points=3 -> cukup.");
        Assert.AreEqual("buruk", HasilLabel(RunMs5Scenario(0, 61, 10, onTrack: false, ch2: 17213, ch3: 17223)), "T10: PureSocial 2C/3C/4B -> points=1 -> buruk.");
        Assert.AreEqual("buruk", HasilLabel(RunMs5Scenario(0, 61, 10, onTrack: false, tunda: true)), "T11: PureSocial + Tunda -> turun ke buruk.");

        // T12-T13: Tanpa YM & LH -> pulih_gagal; 2B -> gangguan_ok=0 (points=6 -> baik); 2A -> gangguan_ok=1 (points=7 -> baik)
        var rt12 = RunMs5Scenario(80, 80, 30, cadanganDua: false, catatanPerubahan: false, ch2: 17212);
        Assert.AreEqual(1, GetFlag(rt12, "ms5_pulih_gagal"), "T12: Tanpa YM/LH -> ms5_pulih_gagal=1.");
        Assert.AreEqual("baik", HasilLabel(rt12), "T12: prep=4 + live=2 = 6 -> baik.");
        var rt13 = RunMs5Scenario(80, 80, 30, cadanganDua: false, catatanPerubahan: false, ch2: 17211);
        Assert.AreEqual(1, GetFlag(rt13, "ms5_pulih_gagal"));
        Assert.AreEqual("baik", HasilLabel(rt13), "T13/S5: Pilihan 2A tetap sah meski pulih_gagal.");

        // T14: ms4_tautan_diam & !ms4_janji_ditepati, Pilihan 1B (tidak membereskan) -> ms5_tautan_terbuka -> cap cukup
        var rt14 = RunMs5Scenario(80, 80, 30, tautanDiam: true, ms4JanjiDitepati: false, ch1: 17202);
        Assert.AreEqual(1, GetFlag(rt14, "ms5_tautan_terbuka"), "T14: ms5_tautan_terbuka=1.");
        Assert.AreEqual("cukup", HasilLabel(rt14), "T14: Di-cap ke cukup.");

        // T15: Sama seperti T14 tapi Pilihan 1A membereskan -> ms5_tautan_dibereskan=1, tidak terpapar -> baik
        var rt15 = RunMs5Scenario(80, 80, 30, tautanDiam: true, ms4JanjiDitepati: false, ch1: 17201);
        Assert.AreEqual(1, GetFlag(rt15, "ms5_tautan_dibereskan"), "T15: Pilihan 1A set ms5_tautan_dibereskan.");
        Assert.AreEqual(0, GetFlag(rt15, "ms5_tautan_terbuka"), "T15: Tidak terpapar.");
        Assert.AreEqual("baik", HasilLabel(rt15), "T15: Tetap baik.");

        // T16: Pilihan 3D (janji tertulis) -> jujur_ok=1 -> baik
        var rt16 = RunMs5Scenario(80, 80, 30, ch3: 17224);
        Assert.AreEqual(1, GetFlag(rt16, "ms5_janji_tertulis"), "T16: ms5_janji_tertulis=1.");
        Assert.AreEqual("baik", HasilLabel(rt16), "T16: 3D memberi jujur_ok=1 -> baik.");
    }

    [Test]
    public void T17_To_T20_WrittenPromiseFulfillmentExpiryGuardAndBurnout()
    {
        // T17: Pilihan 3D + AK-03 sebelum akhir H59 -> ms5_janji_ditepati, +5 GX tepat 1x; sosial biasa tidak melunasi
        var rt17 = RunMs5Scenario(80, 80, 30, ch3: 17224);
        Assert.AreEqual(0, ActivityRules.FulfillPromisesForNpc(rt17.state, 101, _cfg),
            "Pengaman janji: aktivitas sosial biasa tidak boleh melunasi janji tertulis MS5A.");
        Assert.AreEqual(50, GetGx(rt17, 101));

        rt17.state.day = 59;
        Assert.IsTrue(SimEventRunner.TryFulfillMs5WrittenPromise(rt17, "AK-03"), "T17: AK-03 di H59 melunasi janji tertulis.");
        Assert.AreEqual(1, GetFlag(rt17, "ms5_janji_ditepati"), "T17: ms5_janji_ditepati=1.");
        Assert.AreEqual(50 + _cfg.PromiseKeptGx, GetGx(rt17, 101), "T17: GX 101 +5 tepat sekali.");

        // T18 & T19: Tanpa AK-03 (termasuk bila Burnout di H58 Siang/Malam) -> kadaluwarsa di END_OF_DAY H59 -> -10 GX, ms5_janji_ingkar=1
        var rt18 = RunMs5Scenario(80, 80, 30, ch3: 17224);
        rt18.state.isBurnedOut = true;
        rt18.state.day = 59;
        var eod59 = ActivityRules.AdvanceEndOfDay(rt18.state, sleptEarly: true, _cfg);
        SimEventRunner.ResolveMs5ExpiredPromise(rt18, 59, eod59.brokenPromiseNpcIds);
        Assert.AreEqual(1, GetFlag(rt18, "ms5_janji_ingkar"), "T18/T19: ms5_janji_ingkar=1 pada akhir H59.");
        Assert.AreEqual(50 + _cfg.PromiseBrokenGx, GetGx(rt18, 101), "T18/T19: GX 101 -10 tepat sekali.");

        // T20: Pilihan 3B -> tanpa janji & 0 perubahan GX
        var rt20 = RunMs5Scenario(80, 80, 30, ch3: 17222);
        Assert.AreEqual(50, GetGx(rt20, 101), "T20: Pilihan 3B tidak mengubah GX 101.");
        Assert.IsFalse(rt20.state.promises.Any(p => p.npcId == 101 && p.status == 0), "T20: Pilihan 3B tidak membuka janji.");
    }

    [Test]
    public void T22_To_T36_BranchesThresholdsBurnoutAndReservedDay58Morning()
    {
        // T22: ms3_n_bantu = 0 -> lewati Pilihan 5, ms5_nama_kosong=1
        var rt22 = RunMs5Scenario(80, 80, 30, nBantu: 0);
        Assert.AreEqual(17363, RouteNext(17362, rt22), "T22: ms3_n_bantu=0 masuk node 17363.");
        Assert.AreEqual(1, GetFlag(rt22, "ms5_nama_kosong"), "T22: ms5_nama_kosong=1.");

        // T23: ms3_nama_samar tanpa ms4_nama_diperbaiki, Pilihan 5B -> ms5_nama_slide + ms5_nama_belum
        var rt23 = NewRuntime(58, SimTimeBlock.Pagi);
        rt23.flags["ms4_selesai"] = 1;
        rt23.flags["ms4_cadangan_dua"] = 1;
        rt23.flags["ms3_n_bantu"] = 1;
        rt23.flags["ms3_nama_samar"] = 1;
        SetChoiceMap(rt23, new Dictionary<int, int> { { 17365, 17242 } });
        SimEventRunner.TryTrigger(rt23, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt23, "ms5_nama_slide"), "T23: ms5_nama_slide=1.");
        Assert.AreEqual(1, GetFlag(rt23, "ms5_nama_belum"), "T23: Slide berlubang -> ms5_nama_belum=1.");

        // T24: ms3_nama_lengkap, Pilihan 5B -> ms5_nama_slide saja (ms5_nama_belum=0)
        var rt24 = NewRuntime(58, SimTimeBlock.Pagi);
        rt24.flags["ms4_selesai"] = 1;
        rt24.flags["ms4_cadangan_dua"] = 1;
        rt24.flags["ms3_n_bantu"] = 1;
        rt24.flags["ms3_nama_lengkap"] = 1;
        SetChoiceMap(rt24, new Dictionary<int, int> { { 17365, 17242 } });
        SimEventRunner.TryTrigger(rt24, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt24, "ms5_nama_slide"), "T24: ms5_nama_slide=1.");
        Assert.AreEqual(0, GetFlag(rt24, "ms5_nama_belum"), "T24: Slide lengkap -> ms5_nama_belum=0.");

        // T25: ms3_ea_tak_ditulis + Pilihan 5A -> node 17374 ("这次说出来了。")
        var rt25 = NewRuntime(58, SimTimeBlock.Pagi);
        rt25.flags["ms3_bantu_ea"] = 1;
        rt25.flags["ms3_ea_tak_ditulis"] = 1;
        Assert.AreEqual(17374, RouteNext(17373, rt25), "T25: ms3_ea_tak_ditulis merutekan ke '这次说出来了。' (17374).");

        // T26: ms5_pulih_gagal -> Pilihan 5B (17242) disembunyikan
        var rt26 = NewRuntime(58, SimTimeBlock.Pagi);
        rt26.flags["ms5_pulih_gagal"] = 1;
        var vis5 = VisibleOptions(17365, rt26);
        Assert.IsFalse(vis5.Any(o => o.optionId == 17242), "T26: Pilihan 5B disembunyikan saat ms5_pulih_gagal=1.");
        CollectionAssert.AreEquivalent(new[] { 17241, 17243 }, vis5.Select(o => o.optionId).ToArray());

        // T27: Pilihan 2C -> ms5_maaf_berulang + catatan waktu terpotong (17295)
        var rt27 = RunMs5Scenario(80, 80, 30, ch2: 17213);
        Assert.AreEqual(1, GetFlag(rt27, "ms5_maaf_berulang"));
        Assert.AreEqual(17295, RouteNext(17294, rt27), "T27: ms5_maaf_berulang masuk catatan pemulihan tertunda (17295).");

        // T28-T29: Pilihan 3A dengan & tanpa ms4_demo_siap
        var rt28 = NewRuntime(58, SimTimeBlock.Pagi);
        rt28.flags["ms4_demo_siap"] = 1;
        Assert.AreEqual(17327, RouteNext(17326, rt28), "T28: ms4_demo_siap masuk cabang 'That sentence is gray' (17327).");
        rt28.flags["ms4_demo_siap"] = 0;
        Assert.AreEqual(17328, RouteNext(17326, rt28), "T29: Tanpa ms4_demo_siap masuk cabang 'What is the source?' (17328).");

        // T30: LP batas lp_tier1 - 1 vs lp_tier1 (Adegan 2 & 4)
        var rt30 = NewRuntime(58, SimTimeBlock.Pagi);
        rt30.state.lp = _cfg.LpTier1 - 1;
        Assert.AreEqual(17270, RouteNext(17255, rt30), "T30: LP < lp_tier1 melewati pengulangan Mandarin Adegan 2.");
        Assert.AreEqual(17322, RouteNext(17320, rt30), "T30: LP < lp_tier1 melewati pengulangan Mandarin Adegan 4.");
        rt30.state.lp = _cfg.LpTier1;
        Assert.AreEqual(17256, RouteNext(17255, rt30), "T30: LP == lp_tier1 menampilkan pengulangan Mandarin Adegan 2.");
        Assert.AreEqual(17321, RouteNext(17320, rt30), "T30: LP == lp_tier1 menampilkan pengulangan Mandarin Adegan 4.");

        // T31: CE batas gate_d4_ce_high - 1 vs gate_d4_ce_high
        var rt31Low = RunMs5Scenario(80, 80, _cfg.GateD4CeHigh - 1);
        Assert.AreEqual(17249, RouteNext(17247, rt31Low), "T31: CE < gate_d4_ce_high masuk cabang informal (17249).");
        var rt31Hi = RunMs5Scenario(80, 80, _cfg.GateD4CeHigh);
        Assert.AreEqual(17248, RouteNext(17247, rt31Hi), "T31: CE == gate_d4_ce_high masuk sapaan formal 您 (17248).");

        // T32 & T33: ea3_done & ym3_done + ms5_nama_lisan
        var rt32 = NewRuntime(58, SimTimeBlock.Pagi);
        rt32.flags["ms5_ada_ea3"] = 1;
        rt32.flags["ms5_ada_ym3"] = 1;
        rt32.flags["ms3_bantu_ym"] = 1;
        rt32.flags["ms5_nama_lisan"] = 1;
        Assert.AreEqual(17217, RouteNext(17216, rt32), "T32: ea3_done -> Edelweiss di ujung lorong (17217).");
        Assert.AreEqual(17351, RouteNext(17398, rt32), "T32: ea3_done -> Edelweiss di depan Devano (17351).");
        Assert.AreEqual(17246, RouteNext(17245, rt32), "T33: ym3_done -> celah pintu satu senti (17246).");
        Assert.AreEqual(17355, RouteNext(17354, rt32), "T33: ym3_done + ms3_bantu_ym + ms5_nama_lisan -> 'Aku dengar' (17355).");

        // T34: Burnout aktif H58 Pagi -> tetap berjalan, baris keadaan (17205) aktif
        var rt34 = NewRuntime(58, SimTimeBlock.Pagi);
        rt34.flags["ms4_selesai"] = 1;
        rt34.state.mh = 0;
        rt34.state.isBurnedOut = true;
        Assert.AreEqual(17205, RouteNext(17204, rt34), "T34: Burnout masuk baris keadaan Adegan 1 (17205).");
        Assert.IsTrue(SimEventRunner.TryTrigger(rt34, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1522), "T34: Burnout tidak menghalangi 1522.");

        // T35: Tanpa ms4_selesai -> tidak terpicu
        var rt35 = NewRuntime(58, SimTimeBlock.Pagi);
        Assert.IsFalse(SimEventRunner.TryTrigger(rt35, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1522), "T35: Tanpa ms4_selesai, 1522 tidak terpicu.");

        // T36/S7: Slot H58 Pagi tercadang mutlak terhadap Event 1 (Rumor Level 3, prio 90) bahkan saat cap = 1
        var rt36 = NewRuntime(58, SimTimeBlock.Pagi);
        rt36.flags["ms4_selesai"] = 1;
        rt36.state.globalRumorLevel = 3;
        int prevCap = rt36.cfg.EventMaxPerTrigger;
        rt36.cfg.Set("event_max_per_trigger", 1);
        var fired36 = SimEventRunner.TryTrigger(rt36, EventTriggerPoint.BLOCK_START);
        rt36.cfg.Set("event_max_per_trigger", prevCap);
        Assert.IsTrue(fired36.Any(f => f.eventId == 1522 && f.mode == EventLogMode.FULL), "T36/S7: 1522 wajib terpicu di H58 Pagi meski Rumor = 3 & cap = 1.");
        Assert.IsFalse(fired36.Any(f => f.eventId == 1), "T36/S7: Event 1 tidak boleh mengambil slot H58 Pagi.");
    }

    [Test]
    public void HudAndSimulation60Days_AllArchetypes_Ms5aRunsCleanly()
    {
        Assert.AreEqual("Presentasi Akhir: Baik",
            HUDController.ResolveProjectProposalStatusLabel(false, false, false, true, true, true, false, false, false, true, false, false, 1, 1, true, false, false));
        Assert.AreEqual("Presentasi Akhir: Cukup",
            HUDController.ResolveProjectProposalStatusLabel(false, false, false, true, true, false, true, false, false, true, false, false, 1, 1, false, true, false));
        Assert.AreEqual("Presentasi Akhir: Perlu Revisi",
            HUDController.ResolveProjectProposalStatusLabel(false, false, false, true, true, false, false, true, false, false, false, true, 0, 0, false, false, true));

        SurveyArchetype[] archetypes =
        {
            SurveyArchetype.Balanced,
            SurveyArchetype.PureAcademic,
            SurveyArchetype.PureSocial,
            SurveyArchetype.Penyendiri
        };

        foreach (var arch in archetypes)
        {
            var result = HeadlessSimulationRunner.Run60Days(arch, _catalog, _cfg, 60, _dataset);
            Assert.AreEqual(0, result.maxConsecutiveSoftlockDays, $"Simulasi 60 hari {arch} tidak boleh softlock pasca ST-MS5A.");
            Assert.IsTrue(result.eventLog.Any(e => e.eventId == 1522 && e.mode == EventLogMode.FULL),
                $"Simulasi 60 hari {arch} harus menuntaskan 1522 (ST-MS5A).");
            int done = result.finalFlags.TryGetValue("ms5a_selesai", out int d) ? d : 0;
            Assert.AreEqual(1, done, $"Simulasi 60 hari {arch} harus menyetel ms5a_selesai=1.");

            int b = result.finalFlags.TryGetValue("ms5_hasil_baik", out int vb) ? vb : 0;
            int c = result.finalFlags.TryGetValue("ms5_hasil_cukup", out int vc) ? vc : 0;
            int k = result.finalFlags.TryGetValue("ms5_hasil_buruk", out int vk) ? vk : 0;
            Assert.AreEqual(1, b + c + k, $"Simulasi 60 hari {arch}: tepat satu ms5_hasil_* harus menyala.");
        }
    }
}
#endif
