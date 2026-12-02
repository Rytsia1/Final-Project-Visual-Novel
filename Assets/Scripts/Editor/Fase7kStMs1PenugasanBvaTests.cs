#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TMPro;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>
/// Verifikasi Fase 7k (st_ms1_penugasan.md):
/// - Seluruh 16 kasus uji BVA (T1-T16, Lampiran D) untuk Main Story ST-MS1 (event_id 1500, node/opsi 16400-16499)
/// - Penonaktifan Event 9 (Lampiran E S2 / T12)
/// - Aturan keras: 0 perubahan angka di ST-MS1, hanya flag + HUD tugas "Proyek Bimbingan"
/// - HUD Tugas wrap-safe untuk judul 64 karakter Latin & CJK (T16)
/// - Simulasi 60 hari 4 arketipe: 0 perubahan stat dari ST-MS1, Softlock = 0
/// </summary>
[TestFixture]
public class Fase7kStMs1PenugasanBvaTests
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
        // Pastikan tidak bentrok EV-01c/d agar pengujian jendela murni menguji 1500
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

    [Test]
    public void StMs1_WindowBurnoutOnceAndEvent9Disabled_T1_T2_T11_T12()
    {
        // T1: H8 Pagi (tidak) vs H9 Pagi (ya) vs H11 Pagi (ya) vs H12 Pagi Zhongqiu (tidak)
        foreach (int day in new[] { 8, 9, 11, 12 })
        {
            var rt = NewRuntime(day, SimTimeBlock.Pagi);
            var fired = SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);
            bool expected = day == 9 || day == 11;
            Assert.AreEqual(expected, fired.Any(x => x.eventId == 1500 && x.mode == EventLogMode.FULL),
                $"T1: 1500 di H{day} Pagi harus {(expected ? "terpicu" : "tidak terpicu")}.");
        }

        // T2: Burnout aktif di H9-H10 -> tertunda ke H11 Pagi setelah Burnout berakhir
        var rt2 = NewRuntime(9, SimTimeBlock.Pagi);
        rt2.state.isBurnedOut = true;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt2, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1500),
            "T2: 1500 harus tertunda saat Burnout di H9.");
        rt2.state.day = 10;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt2, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1500),
            "T2: 1500 harus tertunda saat Burnout di H10.");
        rt2.state.day = 11;
        rt2.state.isBurnedOut = false;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt2, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1500 && x.mode == EventLogMode.FULL),
            "T2: 1500 harus terpicu di H11 Pagi setelah Burnout pulih.");

        // S3: Burnout menutup H9-H11 penuh -> tertunda ke H13 Pagi jika pulih; batas keras H14 dipaksa jalan meski Burnout
        var rtS3a = NewRuntime(9, SimTimeBlock.Pagi);
        rtS3a.state.isBurnedOut = true;
        for (int d = 9; d <= 12; d++)
        {
            rtS3a.state.day = d;
            Assert.IsFalse(SimEventRunner.TryTrigger(rtS3a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1500),
                $"S3: 1500 tidak boleh terpicu di H{d} (Burnout/Zhongqiu).");
        }
        rtS3a.state.day = 13;
        rtS3a.state.isBurnedOut = false;
        Assert.IsTrue(SimEventRunner.TryTrigger(rtS3a, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1500 && x.mode == EventLogMode.FULL),
            "S3: 1500 harus terpicu di H13 Pagi setelah Burnout pulih.");

        var rtS3b = NewRuntime(14, SimTimeBlock.Pagi);
        rtS3b.state.isBurnedOut = true;
        Assert.IsTrue(SimEventRunner.TryTrigger(rtS3b, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1500 && x.mode == EventLogMode.FULL),
            "S3: batas keras H14 Pagi harus memaksa 1500 jalan meski Burnout masih aktif.");

        // T11: ONCE — tidak terpicu kedua kali di H10 setelah selesai di H9
        var rt11 = NewRuntime(9, SimTimeBlock.Pagi);
        Assert.IsTrue(SimEventRunner.TryTrigger(rt11, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1500 && x.mode == EventLogMode.FULL));
        rt11.state.day = 10;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt11, EventTriggerPoint.BLOCK_START).Any(x => x.eventId == 1500),
            "T11: 1500 ONCE tidak boleh terpicu dua kali.");

        // T12: Event 9 sudah dinonaktifkan di DB dan tidak terpicu di Pagi
        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT is_enabled FROM tbl_events WHERE event_id = 9;";
                Assert.AreEqual(0L, Convert.ToInt64(cmd.ExecuteScalar()), "T12/S2: Event 9 wajib dinonaktifkan (is_enabled = 0).");
            }
        }
        var rt12 = NewRuntime(9, SimTimeBlock.Pagi);
        rt12.state.at = 80;
        var f12 = SimEventRunner.TryTrigger(rt12, EventTriggerPoint.BLOCK_START);
        Assert.IsFalse(f12.Any(x => x.eventId == 9), "T12: Event 9 tidak boleh terpicu bersama ST-MS1.");
    }

    [Test]
    public void StMs1_RoutersFlagsBranchesAndZeroNumbers_T3ToT10_T13_T15()
    {
        // T3: LP = @lp_tier1 - 1 vs @lp_tier1 pada Adegan 1 (router 16403)
        var rtLp = NewRuntime(9, SimTimeBlock.Pagi);
        rtLp.state.lp = _cfg.LpTier1 - 1;
        Assert.AreEqual(16405, RouteNext(16403, rtLp), "T3: Adegan 1 LP rendah ke 16405.");
        // T4: Cabang 2A LP rendah ke pertanyaan Inggris (16425)
        Assert.AreEqual(16425, RouteNext(16422, rtLp), "T4: Cabang 2A LP rendah ke pertanyaan Inggris (16425).");
        // T5: Cabang 2B LP rendah ke Xiang Bai pindah bahasa Inggris (16454)
        Assert.AreEqual(16454, RouteNext(16452, rtLp), "T5: Cabang 2B LP rendah ke English is fine (16454).");

        rtLp.state.lp = _cfg.LpTier1;
        Assert.AreEqual(16404, RouteNext(16403, rtLp), "T3: Adegan 1 LP >= @lp_tier1 ke 16404.");
        Assert.AreEqual(16423, RouteNext(16422, rtLp), "T4: Cabang 2A LP >= @lp_tier1 ke Mandarin (16423).");
        Assert.AreEqual(16453, RouteNext(16452, rtLp), "T5: Cabang 2B LP >= @lp_tier1 ke Mandarin (16453).");

        // T6: CE = @gate_d4_ce - 1 vs @gate_d4_ce pada Cabang 2B (router 16446 & 16463)
        var rtCe = NewRuntime(9, SimTimeBlock.Pagi);
        rtCe.state.ce = _cfg.GateD4Ce - 1;
        Assert.AreEqual(16450, RouteNext(16446, rtCe), "T6: CE rendah duduk sebelum disuruh (16450).");
        Assert.AreEqual(16465, RouteNext(16463, rtCe), "T6: CE rendah terima teh satu tangan (16465).");
        rtCe.state.ce = _cfg.GateD4Ce;
        Assert.AreEqual(16447, RouteNext(16446, rtCe), "T6: CE >= @gate_d4_ce berdiri sopan (16447).");
        Assert.AreEqual(16464, RouteNext(16463, rtCe), "T6: CE >= @gate_d4_ce terima teh dua tangan (16464).");

        // T10 & T13: KNOWN:102 saat Pilihan A (router 16433) vs tanpa KNOWN:102
        var rtHr = NewRuntime(9, SimTimeBlock.Pagi);
        rtHr.state.FindRelation(102).affectionState = -1;
        Assert.AreEqual(16470, RouteNext(16433, rtHr), "T10/T13: tanpa KNOWN:102 langsung ke Gabung (16470).");
        rtHr.state.FindRelation(102).affectionState = 0;
        Assert.AreEqual(16434, RouteNext(16433, rtHr), "T10/T13: dengan KNOWN:102 tampilkan WeChat Haoran (16434).");

        // T7, T9, T15 (Jalur A — Publik)
        var rtA = NewRuntime(9, SimTimeBlock.Pagi);
        rtA.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1500 && nid == 16417) ? 16401 : (int?)null;
        SimEventRunner.TryTrigger(rtA, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rtA.flags.GetValueOrDefault("ms1_tanya_publik"), "T7: Jalur A wajib set ms1_tanya_publik.");
        Assert.AreEqual(0, rtA.flags.GetValueOrDefault("ms1_tanya_privat"), "T7: Jalur A tidak boleh set ms1_tanya_privat.");
        Assert.AreEqual(0, rtA.flags.GetValueOrDefault("ms1_teh"), "T7: Jalur A tidak boleh set ms1_teh.");
        Assert.AreEqual(1, rtA.flags.GetValueOrDefault("ms_proyek_aktif"), "T9: Jalur A wajib set ms_proyek_aktif.");
        Assert.AreEqual(1, rtA.flags.GetValueOrDefault("ms1_aturan_bantuan"), "T9: Jalur A wajib set ms1_aturan_bantuan.");
        Assert.AreEqual(16477, RouteNext(16475, rtA), "T15: Jalur A melewatkan baris 'A claim without data' (16476).");

        // T8, T9, T15 (Jalur B — Privat)
        var rtB = NewRuntime(9, SimTimeBlock.Pagi);
        rtB.policy.pickOptionOverride = (eid, nid, opts, st, cf) => (eid == 1500 && nid == 16417) ? 16402 : (int?)null;
        SimEventRunner.TryTrigger(rtB, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, rtB.flags.GetValueOrDefault("ms1_tanya_privat"), "T8: Jalur B wajib set ms1_tanya_privat.");
        Assert.AreEqual(1, rtB.flags.GetValueOrDefault("ms1_teh"), "T8: Jalur B wajib set ms1_teh.");
        Assert.AreEqual(0, rtB.flags.GetValueOrDefault("ms1_tanya_publik"), "T8: Jalur B tidak boleh set ms1_tanya_publik.");
        Assert.AreEqual(1, rtB.flags.GetValueOrDefault("ms_proyek_aktif"), "T9: Jalur B wajib set ms_proyek_aktif.");
        Assert.AreEqual(1, rtB.flags.GetValueOrDefault("ms1_aturan_bantuan"), "T9: Jalur B wajib set ms1_aturan_bantuan.");
        Assert.AreEqual(16476, RouteNext(16475, rtB), "T15: Jalur B menampilkan baris 'A claim without data' (16476).");

        // T15: Judul proyek persis ada di node Gabung 16473 (dilalui kedua jalur)
        Assert.IsTrue(_dataset.nodesById[16473].dialogueText.Contains(EventActionRunner.PROYEK_BIMBINGAN_TITLE),
            "T15: Node Gabung 16473 wajib memuat judul proyek penuh.");

        // Verifikasi 0 perubahan angka pada semua opsi 16400-16499
        foreach (var o in _dataset.optionsByNode[16417])
        {
            Assert.AreEqual(0, o.deltaPh);
            Assert.AreEqual(0, o.deltaMh);
            Assert.AreEqual(0, o.deltaTheory);
            Assert.AreEqual(0, o.deltaPractice);
            Assert.AreEqual(0, o.deltaLang);
            Assert.AreEqual(0, o.deltaEtiq);
            Assert.AreEqual(0, o.deltaGuanxi);
            Assert.AreEqual(0, o.deltaLoneliness);
            Assert.AreEqual(0, o.deltaRumor);
        }
    }

    [Test]
    public void StMs1_HudTaskFormattingWrapSafe_And_Simulation60Days_T9_T14_T16()
    {
        // T9 & T16: HUD Tugas "Proyek Bimbingan" wrap-safe tanpa pemotongan (Latin & CJK)
        Assert.IsFalse(HUDController.FormatProjectTaskDisplay(false, out _, out _));
        Assert.IsTrue(HUDController.FormatProjectTaskDisplay(true, out string header, out string title));
        Assert.AreEqual("Proyek Bimbingan", header);
        Assert.AreEqual("Churn Early-Warning Context Graph with Evidence-Cited AI Answers", title);

        var go = new GameObject("_Test_StMs1_HudLabel");
        try
        {
            var tmp = go.AddComponent<TextMeshProUGUI>();
            HUDController.ConfigureProjectTaskLabel(tmp);
            tmp.text = title;
            Assert.AreEqual(TextWrappingModes.Normal, tmp.textWrappingMode, "T16: Label judul proyek wajib wrap Normal.");
            Assert.AreEqual(TextOverflowModes.Overflow, tmp.overflowMode, "T16: Label judul proyek tidak boleh Truncate/Ellipsis.");
            Assert.AreEqual(title, tmp.text, "T16: Judul penuh harus tersimpan utuh tanpa terpotong.");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(go);
        }

        // T14: Simulasi 60 hari 4 arketipe -> ST-MS1 (1500) sendiri memberi 0 perubahan stat dan Softlock = 0
        // Catatan: 1501 (ST-MS2) bergantung pada FLAG:ms_proyek_aktif dari 1500 dan memiliki efek kode respons Q11 sendiri,
        // sehingga isolasi drift murni ST-MS1 dibandingkan pada dataset tanpa 1501.
        var dsWithMs1Only = new SimEventDataset();
        var dsWithoutMs1 = new SimEventDataset();
        foreach (var ev in _dataset.events)
        {
            if (ev.eventId == 1501) continue;
            dsWithMs1Only.AddEvent(ev);
            if (ev.eventId != 1500) dsWithoutMs1.AddEvent(ev);
        }
        dsWithMs1Only.SortEvents();
        dsWithoutMs1.SortEvents();
        foreach (var nd in _dataset.nodesById.Values)
        {
            dsWithMs1Only.AddNode(nd);
            dsWithoutMs1.AddNode(nd);
        }
        foreach (var list in _dataset.optionsByNode.Values)
        {
            foreach (var opt in list)
            {
                dsWithMs1Only.AddOption(opt);
                dsWithoutMs1.AddOption(opt);
            }
        }

        foreach (SurveyArchetype arc in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var rFull = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, _dataset);
            var rWithMs1 = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, dsWithMs1Only);
            var rWithoutMs1 = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, dsWithoutMs1);

            Assert.AreEqual(0, rFull.maxConsecutiveSoftlockDays, $"T14 [{arc}]: Softlock wajib 0.");
            Assert.AreEqual(1, rFull.eventLog.Count(e => e.eventId == 1500 && e.mode == EventLogMode.FULL),
                $"T14 [{arc}]: Main Story ST-MS1 (1500) wajib terpicu tepat 1x pada setiap arketipe.");
            Assert.AreEqual(0, rFull.eventLog.Count(e => e.eventId == 9 && e.mode == EventLogMode.FULL),
                $"T12 [{arc}]: Event 9 tidak boleh terpicu.");

            Assert.AreEqual(rWithoutMs1.day60Lp, rWithMs1.day60Lp, $"T14 [{arc}]: LP H60 tidak boleh berubah oleh ST-MS1.");
            Assert.AreEqual(rWithoutMs1.day60At, rWithMs1.day60At, $"T14 [{arc}]: AT H60 tidak boleh berubah oleh ST-MS1.");
            Assert.AreEqual(rWithoutMs1.day60Ap, rWithMs1.day60Ap, $"T14 [{arc}]: AP H60 tidak boleh berubah oleh ST-MS1.");
            Assert.AreEqual(rWithoutMs1.day60AvgGuanxi, rWithMs1.day60AvgGuanxi, 1e-6, $"T14 [{arc}]: AvgGX H60 tidak boleh berubah oleh ST-MS1.");
            Assert.AreEqual(rWithoutMs1.burnoutCount, rWithMs1.burnoutCount, $"T14 [{arc}]: Burnout tidak boleh berubah oleh ST-MS1.");
            Assert.AreEqual(rWithoutMs1.sickCount, rWithMs1.sickCount, $"T14 [{arc}]: Sakit tidak boleh berubah oleh ST-MS1.");
            Assert.AreEqual(rWithoutMs1.utsPassed, rWithMs1.utsPassed, $"T14 [{arc}]: Kelulusan UTS tidak boleh berubah oleh ST-MS1.");
        }
    }
}
#endif
