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
/// Verifikasi Fase 7p: Main Story ST-MS3: Krisis Tengah (Event 1502 Bab A, 1520 Bab B, 1521 Bab C).
/// Menutup seluruh 18 kasus uji BVA (T1-T18) dari Lampiran D st_ms3_krisis_tengah.md,
/// kartu status HUD proyek, integritas SQLite/nama fiksi, dan simulasi 60 hari 4 arketipe.
/// </summary>
[TestFixture]
public class Fase7pStMs3KrisisTengahBvaTests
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

    private SimEventRuntime NewRuntime(int day, SimTimeBlock block = SimTimeBlock.Malam, SurveyArchetype arch = SurveyArchetype.Balanced)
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

    private List<SimDialogueOptionDef> VisibleOptions(int nodeId, SimEventRuntime rt)
    {
        Assert.IsTrue(_dataset.optionsByNode.TryGetValue(nodeId, out var opts), $"Opsi untuk node {nodeId} harus ada.");
        var ctx = rt.BuildConditionData();
        return opts.Where(o => string.IsNullOrWhiteSpace(o.conditionExpr) || SimConditionEvaluator.Evaluate(o.conditionExpr, ctx)).ToList();
    }

    private static int GetFlag(SimEventRuntime rt, string key)
    {
        return rt.flags.TryGetValue(key, out int v) ? v : 0;
    }

    private static int GetGx(SimEventRuntime rt, int npcId)
    {
        var rel = rt.state.FindRelation(npcId);
        return rel != null ? rel.guanxiScore : 0;
    }

    private static void SetChoiceMap(SimEventRuntime rt, Dictionary<int, int> nodeToOption)
    {
        rt.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
        {
            if (nodeToOption != null && nodeToOption.TryGetValue(nid, out int want))
            {
                if (opts.Any(o => o.optionId == want)) return want;
            }
            return null;
        };
    }

    [Test]
    public void ConfigAndDatabase_Ms3EventsAndKeys_PresentAndClean()
    {
        Assert.AreEqual(-15, _cfg.Ms3MhSolo, "Config ms3_mh_solo harus -15.");
        Assert.AreEqual(-5, _cfg.Ms3MhDibantu, "Config ms3_mh_dibantu harus -5.");
        Assert.AreEqual(6, _cfg.Ms3MhBantu, "Config ms3_mh_bantu harus 6.");

        Assert.IsTrue(_dataset.eventsById.ContainsKey(1502), "Event 1502 (Bab A) harus terdaftar.");
        Assert.IsTrue(_dataset.eventsById.ContainsKey(1520), "Event 1520 (Bab B) harus terdaftar.");
        Assert.IsTrue(_dataset.eventsById.ContainsKey(1521), "Event 1521 (Bab C) harus terdaftar.");

        string[] forbidden = { "Qingdao", "WeChat", "Alipay", "Taobao", "Baidu", "Didi", "12306", "Xuexitong", "Honor of Kings", "WeTalk", "[TODO-NARASI]" };
        for (int nid = 16900; nid <= 17099; nid++)
        {
            if (_dataset.nodesById.TryGetValue(nid, out var node))
            {
                foreach (string bad in forbidden)
                {
                    Assert.IsFalse(node.dialogueText.IndexOf(bad, StringComparison.OrdinalIgnoreCase) >= 0,
                        $"Node {nid} tidak boleh memuat string terlarang '{bad}'.");
                    Assert.IsFalse(node.speakerName.IndexOf(bad, StringComparison.OrdinalIgnoreCase) >= 0,
                        $"Speaker node {nid} tidak boleh memuat string terlarang '{bad}'.");
                }
            }
            if (_dataset.optionsByNode.TryGetValue(nid, out var opts))
            {
                foreach (var opt in opts)
                {
                    foreach (string bad in forbidden)
                    {
                        Assert.IsFalse(opt.optionText.IndexOf(bad, StringComparison.OrdinalIgnoreCase) >= 0,
                            $"Option {opt.optionId} tidak boleh memuat string terlarang '{bad}'.");
                    }
                }
            }
        }
    }

    [Test]
    public void T1_Ms3JalurAction_ComputesNBeatAndBranchFor0_1_2_5()
    {
        int[] counts = { 0, 1, 2, 5 };
        string[] allBeats = { "ea1_done", "ea2_done", "ym1_done", "lh1_done", "xb1_done" };

        foreach (int target in counts)
        {
            var rt = NewRuntime(day: 34, block: SimTimeBlock.Malam);
            rt.flags["ms2_selesai"] = 1;
            for (int i = 0; i < target; i++) rt.flags[allBeats[i]] = 1;

            var fired = SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);
            Assert.IsTrue(fired.Any(f => f.eventId == 1502), $"T1(n={target}): Event 1502 harus terpicu.");
            Assert.AreEqual(target, GetFlag(rt, "ms3_n_beat"), $"T1(n={target}): ms3_n_beat harus {target}.");
            Assert.AreEqual(target >= 2 ? 1 : 0, GetFlag(rt, "ms3_jalur_dibantu"), $"T1(n={target}): ms3_jalur_dibantu salah.");
            Assert.AreEqual(target <= 1 ? 1 : 0, GetFlag(rt, "ms3_jalur_solo"), $"T1(n={target}): ms3_jalur_solo salah.");
            Assert.AreEqual(target >= 1 ? 1 : 0, GetFlag(rt, "ms3_ada_ea"), $"T1(n={target}): ms3_ada_ea salah.");
            Assert.AreEqual(target >= 3 ? 1 : 0, GetFlag(rt, "ms3_ada_ym"), $"T1(n={target}): ms3_ada_ym salah.");
            Assert.AreEqual(target >= 4 ? 1 : 0, GetFlag(rt, "ms3_ada_lh"), $"T1(n={target}): ms3_ada_lh salah.");
            Assert.AreEqual(target >= 5 ? 1 : 0, GetFlag(rt, "ms3_ada_xb"), $"T1(n={target}): ms3_ada_xb salah.");
        }
    }

    [Test]
    public void T2_T3_T4_SoloAndDibantuAvailabilityBranches()
    {
        // T2: Solo dengan ea1_done saja (n = 1)
        var rt2 = NewRuntime(day: 34, block: SimTimeBlock.Malam);
        rt2.flags["ms2_selesai"] = 1;
        rt2.flags["ea1_done"] = 1;
        int mhBefore2 = rt2.state.mh;
        SimEventRunner.TryTrigger(rt2, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt2, "ms3_jalur_solo"), "T2: Harus jalur solo.");
        Assert.AreEqual(1, GetFlag(rt2, "ms3_ada_ea"), "T2: ms3_ada_ea harus 1.");
        Assert.AreEqual(0, GetFlag(rt2, "ms3_ea_tolak1") + GetFlag(rt2, "ms3_ea_langsung") + GetFlag(rt2, "ms3_ea_diam"),
            "T2: Jalur solo tidak boleh memicu Pilihan 2 Edelweiss Sabtu malam.");
        Assert.AreEqual(mhBefore2 + _cfg.Ms3MhSolo, rt2.state.mh, "T2: Jalur solo MH -15.");

        rt2.state.day = 35;
        rt2.state.timeBlock = SimTimeBlock.Pagi;
        Assert.AreEqual(16969, RouteNext(16954, rt2), "T2: Bab B masuk cabang solo (16969).");
        Assert.AreEqual(16970, RouteNext(16969, rt2), "T2: Solo + ada_ea masuk kantong gagang pintu (16970).");
        SimEventRunner.TryTrigger(rt2, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(0, GetFlag(rt2, "ms3_hampir_meminta"), "T2: Solo + ada_ea tidak menyetel ms3_hampir_meminta.");
        Assert.AreEqual(0, GetFlag(rt2, "ms3_n_bantu"), "T2: Jalur solo ms3_n_bantu = 0.");

        // T3: Dibantu ea1 + ea2 saja (n = 2, hanya EA)
        var rt3 = NewRuntime(day: 34, block: SimTimeBlock.Malam);
        rt3.flags["ms2_selesai"] = 1;
        rt3.flags["ea1_done"] = 1;
        rt3.flags["ea2_done"] = 1;
        SimEventRunner.TryTrigger(rt3, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt3, "ms3_jalur_dibantu"), "T3: ea1+ea2 = n=2 -> dibantu.");
        var optsT3 = VisibleOptions(16964, rt3);
        Assert.AreEqual(1, optsT3.Count, "T3: Pilihan 4 hanya menampilkan opsi C bila hanya EA yang tersedia.");
        Assert.AreEqual(16933, optsT3[0].optionId, "T3: Opsi tunggal Pilihan 4 harus 16933 (C).");

        rt3.state.day = 35;
        rt3.state.timeBlock = SimTimeBlock.Pagi;
        SimEventRunner.TryTrigger(rt3, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt3, "ms3_bantu_ea"), "T3: Edelweiss datang.");
        Assert.AreEqual(1, GetFlag(rt3, "ms3_n_bantu"), "T3: ms3_n_bantu = 1.");
        Assert.AreEqual(0, GetFlag(rt3, "ms3_menolak_semua"), "T3: Tidak set ms3_menolak_semua karena EA hadir.");

        // T4: Dibantu ym1 + xb1 saja (n = 2, tanpa EA)
        var rt4 = NewRuntime(day: 34, block: SimTimeBlock.Malam);
        rt4.flags["ms2_selesai"] = 1;
        rt4.flags["ym1_done"] = 1;
        rt4.flags["xb1_done"] = 1;
        SimEventRunner.TryTrigger(rt4, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt4, "ms3_jalur_dibantu"), "T4: ym1+xb1 -> dibantu.");
        Assert.AreEqual(0, GetFlag(rt4, "ms3_ada_ea"), "T4: Tanpa EA.");
        Assert.AreEqual(16948, RouteNext(16939, rt4), "T4: Tanpa EA melewati pesan Sabtu malam Edelweiss.");
        Assert.AreEqual(16963, RouteNext(16955, rt4), "T4: Minggu tanpa EA langsung ke daftar kontak (16963).");
        var optsT4 = VisibleOptions(16964, rt4);
        CollectionAssert.AreEquivalent(new[] { 16931, 16933 }, optsT4.Select(o => o.optionId).ToArray(),
            "T4: Pilihan 4 menampilkan Yang Mei (16931) dan C (16933).");
    }

    [Test]
    public void T5_T6_T7_HelperPickingCapsAndRefusal()
    {
        // T5: Dibantu tanpa EA, YM & LH tersedia -> 2 pilihan berurutan (LH dulu, lalu YM)
        var rt5 = NewRuntime(day: 34, block: SimTimeBlock.Malam);
        rt5.flags["ms2_selesai"] = 1;
        rt5.flags["ym1_done"] = 1;
        rt5.flags["lh1_done"] = 1;
        SimEventRunner.TryTrigger(rt5, EventTriggerPoint.BLOCK_START);

        rt5.state.day = 35;
        rt5.state.timeBlock = SimTimeBlock.Pagi;
        int mhBefore5B = rt5.state.mh;
        SetChoiceMap(rt5, new Dictionary<int, int>
        {
            { 16964, 16932 }, // LH dulu
            { 16975, 16934 }  // lalu YM
        });
        SimEventRunner.TryTrigger(rt5, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt5, "ms3_bantu_lh"), "T5: ms3_bantu_lh harus 1.");
        Assert.AreEqual(1, GetFlag(rt5, "ms3_bantu_ym"), "T5: ms3_bantu_ym harus 1.");
        Assert.AreEqual(0, GetFlag(rt5, "ms3_bantu_ea"), "T5: ms3_bantu_ea harus 0.");
        Assert.AreEqual(2, GetFlag(rt5, "ms3_n_bantu"), "T5: ms3_n_bantu harus 2.");
        Assert.AreEqual(Math.Min(100, mhBefore5B + 2 * _cfg.Ms3MhBantu), rt5.state.mh, "T5: MH naik +12 (2x ms3_mh_bantu).");

        // T6: Dibantu dengan EA + YM + LH -> maks 1 pilihan (total 2 penolong), 16974 langsung ke 16976
        var rt6 = NewRuntime(day: 34, block: SimTimeBlock.Malam);
        rt6.flags["ms2_selesai"] = 1;
        rt6.flags["ea1_done"] = 1;
        rt6.flags["ym1_done"] = 1;
        rt6.flags["lh1_done"] = 1;
        SimEventRunner.TryTrigger(rt6, EventTriggerPoint.BLOCK_START);

        rt6.state.day = 35;
        rt6.state.timeBlock = SimTimeBlock.Pagi;
        int mhBefore6B = rt6.state.mh;
        bool prompted4b = false;
        rt6.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
        {
            if (nid == 16964) return 16931; // pilih YM
            if (nid == 16975) { prompted4b = true; return 16935; }
            return null;
        };
        SimEventRunner.TryTrigger(rt6, EventTriggerPoint.BLOCK_START);
        Assert.IsFalse(prompted4b, "T6: Dengan Edelweiss hadir, prompt kedua (16975) tidak boleh muncul.");
        Assert.AreEqual(1, GetFlag(rt6, "ms3_bantu_ea"), "T6: EA membantu.");
        Assert.AreEqual(1, GetFlag(rt6, "ms3_bantu_ym"), "T6: YM membantu.");
        Assert.AreEqual(0, GetFlag(rt6, "ms3_bantu_lh"), "T6: LH tidak ikut karena batas 2.");
        Assert.AreEqual(2, GetFlag(rt6, "ms3_n_bantu"), "T6: Total penolong tetap 2.");
        Assert.AreEqual(Math.Min(100, mhBefore6B + 2 * _cfg.Ms3MhBantu), rt6.state.mh, "T6: MH naik +12.");

        // T7: Dibantu tanpa EA, Pilihan 4 = C (menolak semua)
        var rt7 = NewRuntime(day: 34, block: SimTimeBlock.Malam);
        rt7.flags["ms2_selesai"] = 1;
        rt7.flags["ym1_done"] = 1;
        rt7.flags["lh1_done"] = 1;
        SimEventRunner.TryTrigger(rt7, EventTriggerPoint.BLOCK_START);

        rt7.state.day = 35;
        rt7.state.timeBlock = SimTimeBlock.Pagi;
        int mhBefore7B = rt7.state.mh;
        SetChoiceMap(rt7, new Dictionary<int, int> { { 16964, 16933 } });
        SimEventRunner.TryTrigger(rt7, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt7, "ms3_menolak_semua"), "T7: ms3_menolak_semua harus 1.");
        Assert.AreEqual(0, GetFlag(rt7, "ms3_n_bantu"), "T7: ms3_n_bantu harus 0.");
        Assert.AreEqual(mhBefore7B, rt7.state.mh, "T7: MH tidak bertambah saat menolak semua.");

        rt7.state.day = 36;
        rt7.state.timeBlock = SimTimeBlock.Siang;
        Assert.AreEqual(17033, RouteNext(17032, rt7), "T7: Bab C tanpa penolong melewati Pilihan 6 ke 17033.");
        SimEventRunner.TryTrigger(rt7, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt7, "ms3_nama_kosong"), "T7: ms3_nama_kosong harus 1.");
    }

    [Test]
    public void T8_T9_T10_EdelweissThreeCountRule()
    {
        // T8: Pilihan 2A (tolak1) -> Bab B Pilihan 3B (tiga)
        var rt8 = NewRuntime(day: 34, block: SimTimeBlock.Malam);
        rt8.flags["ms2_selesai"] = 1;
        rt8.flags["ea1_done"] = 1;
        rt8.flags["ea2_done"] = 1;
        SetChoiceMap(rt8, new Dictionary<int, int> { { 16941, 16911 } });
        SimEventRunner.TryTrigger(rt8, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt8, "ms3_ea_tolak1"), "T8: ms3_ea_tolak1 harus 1.");

        rt8.state.day = 35;
        rt8.state.timeBlock = SimTimeBlock.Pagi;
        Assert.AreEqual(16959, RouteNext(16958, rt8), "T8: Pilihan 2A masuk 'Dev. Itu satu.' (16959).");
        SetChoiceMap(rt8, new Dictionary<int, int> { { 16961, 16922 } });
        SimEventRunner.TryTrigger(rt8, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt8, "ms3_ea_tiga"), "T8: ms3_ea_tiga harus 1.");
        Assert.AreEqual(1, GetFlag(rt8, "ms3_bantu_ea"), "T8: Edelweiss tetap naik di hitungan ketiga.");
        Assert.AreEqual(16947, RouteNext(16980, rt8), "T8: Adegan 5 rute ke tiga jari (16947).");

        // T9: Pilihan 2B (langsung) -> Bab B melewati Pilihan 3
        var rt9 = NewRuntime(day: 34, block: SimTimeBlock.Malam);
        rt9.flags["ms2_selesai"] = 1;
        rt9.flags["ea1_done"] = 1;
        rt9.flags["ea2_done"] = 1;
        SetChoiceMap(rt9, new Dictionary<int, int> { { 16941, 16912 } });
        SimEventRunner.TryTrigger(rt9, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt9, "ms3_ea_langsung"), "T9: ms3_ea_langsung harus 1.");

        rt9.state.day = 35;
        rt9.state.timeBlock = SimTimeBlock.Pagi;
        Assert.AreEqual(16957, RouteNext(16956, rt9), "T9: Langsung ke 'Aku di bawah. Bubur.' (16957).");
        bool sawChoice3 = false;
        rt9.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
        {
            if (nid == 16961) { sawChoice3 = true; return 16921; }
            return null;
        };
        SimEventRunner.TryTrigger(rt9, EventTriggerPoint.BLOCK_START);
        Assert.IsFalse(sawChoice3, "T9: Pilihan 3 (16961) harus dilewati saat ms3_ea_langsung=1.");
        Assert.AreEqual(1, GetFlag(rt9, "ms3_bantu_ea"), "T9: Edelweiss tetap tercatat membantu.");

        // T10: Pilihan 2C (diam) -> Bab B "Aku anggap diam itu satu" (16960)
        var rt10 = NewRuntime(day: 34, block: SimTimeBlock.Malam);
        rt10.flags["ms2_selesai"] = 1;
        rt10.flags["ea1_done"] = 1;
        rt10.flags["ea2_done"] = 1;
        SetChoiceMap(rt10, new Dictionary<int, int> { { 16941, 16913 } });
        SimEventRunner.TryTrigger(rt10, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt10, "ms3_ea_diam"), "T10: ms3_ea_diam harus 1.");

        rt10.state.day = 35;
        rt10.state.timeBlock = SimTimeBlock.Pagi;
        Assert.AreEqual(16960, RouteNext(16958, rt10), "T10: Pilihan 2C masuk 'Aku anggap diam itu satu.' (16960).");
        SimEventRunner.TryTrigger(rt10, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt10, "ms3_bantu_ea"), "T10: Edelweiss tetap membantu.");
    }

    [Test]
    public void T11_AllEightResultCombinations_MatchTableB4AndS5NoGxPenalty()
    {
        // (n_bantu, ada_xb_and_jujur, pilihan5_tandai, expectedHasil)
        var cases = new (int nBantu, bool bonusXb, bool tandai, string expected)[]
        {
            (0, false, true,  "sebagian"), // s=0, A -> sebagian
            (0, false, false, "goyah"),    // s=0, B -> goyah
            (1, false, true,  "sebagian"), // s=1, A -> sebagian
            (1, false, false, "goyah"),    // s=1, B -> goyah
            (2, false, true,  "pulih"),    // s=2, A -> pulih
            (2, false, false, "sebagian"), // s=2, B -> sebagian
            (1, true,  true,  "pulih"),    // s=2 (1+bonus XB), A -> pulih
            (2, true,  false, "sebagian"), // s=3 (2+bonus XB), B -> sebagian
            (2, true,  true,  "pulih"),    // s=3, A -> pulih
        };

        foreach (var c in cases)
        {
            var rt = NewRuntime(day: 36, block: SimTimeBlock.Siang);
            rt.flags["ms3b_selesai"] = 1;
            rt.flags["ms3_n_bantu"] = c.nBantu;
            if (c.nBantu >= 1) rt.flags["ms3_bantu_ea"] = 1;
            if (c.nBantu >= 2) rt.flags["ms3_bantu_ym"] = 1;
            if (c.bonusXb)
            {
                rt.flags["ms3_ada_xb"] = 1;
                rt.flags["ms3_lapor_jujur"] = 1;
            }

            int gxXbBefore = GetGx(rt, 101);
            SetChoiceMap(rt, new Dictionary<int, int>
            {
                { 17026, c.tandai ? 17001 : 17002 },
                { 17034, 17011 }
            });

            var fired = SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);
            Assert.IsTrue(fired.Any(f => f.eventId == 1521), "T11: Event 1521 harus terpicu.");

            int p = GetFlag(rt, "ms3_hasil_pulih");
            int s = GetFlag(rt, "ms3_hasil_sebagian");
            int g = GetFlag(rt, "ms3_hasil_goyah");
            Assert.AreEqual(1, p + s + g, $"T11(n={c.nBantu},xb={c.bonusXb},A={c.tandai}): Tepat satu flag hasil harus aktif.");

            string actual = p == 1 ? "pulih" : (s == 1 ? "sebagian" : "goyah");
            Assert.AreEqual(c.expected, actual, $"T11(n={c.nBantu},xb={c.bonusXb},A={c.tandai}): hasil tidak sesuai Tabel B.4.");

            // Verifikasi S5: ms3_samarkan tidak memberi penalti GX ke Xiang Bai (101)
            Assert.AreEqual(gxXbBefore, GetGx(rt, 101), "T11/S5: Pilihan 5B tidak boleh mengubah Guanxi Xiang Bai (101).");
            if (!c.tandai)
            {
                Assert.AreEqual(17047, RouteNext(17046, rt), "T11/S5: ms3_samarkan merutekan Adegan 7 ke '去吃饭。' (17047).");
            }
            else
            {
                Assert.AreEqual(17048, RouteNext(17046, rt), "T11: ms3_tandai_abu merutekan Adegan 7 ke '你吃饭了吗？' (17048).");
            }
        }
    }

    [Test]
    public void T12_PromiseResolution_AllBranchesIncludingS8KeqiTrap()
    {
        // Helper setup: EA (104) + LH (102) membantu
        SimEventRuntime MakeBabCRuntime(int choice6, int? choice6b = null)
        {
            var rt = NewRuntime(day: 36, block: SimTimeBlock.Siang);
            rt.flags["ms3b_selesai"] = 1;
            rt.flags["ms3_bantu_ea"] = 1;
            rt.flags["ms3_bantu_lh"] = 1;
            rt.flags["ms3_n_bantu"] = 2;
            var rel104 = rt.state.FindRelation(104);
            rel104.guanxiScore = 40;
            rel104.affectionState = 1;
            var rel102 = rt.state.FindRelation(102);
            rel102.guanxiScore = 40;
            rel102.affectionState = 1;
            var map = new Dictionary<int, int>
            {
                { 17026, 17001 },
                { 17034, choice6 }
            };
            if (choice6b.HasValue) map[17038] = choice6b.Value;
            SetChoiceMap(rt, map);
            SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);
            return rt;
        }

        // 6A: Menulis semua nama
        var rt6a = MakeBabCRuntime(17011);
        Assert.AreEqual(40 + _cfg.PromiseKeptGx, GetGx(rt6a, 104), "T12(6A): GX Edelweiss +5.");
        Assert.AreEqual(40 + _cfg.PromiseKeptGx, GetGx(rt6a, 102), "T12(6A): GX Haoran +5.");
        Assert.AreEqual(1, GetFlag(rt6a, "ms3_janji_ea_ditepati"));
        Assert.AreEqual(1, GetFlag(rt6a, "ms3_janji_lh_ditepati"));

        // 6B: "teman-teman" tanpa nama
        var rt6b = MakeBabCRuntime(17012);
        Assert.AreEqual(40 + _cfg.PromiseBrokenGx, GetGx(rt6b, 104), "T12(6B): GX Edelweiss -10.");
        Assert.AreEqual(40 + _cfg.PromiseBrokenGx, GetGx(rt6b, 102), "T12(6B): GX Haoran -10.");
        Assert.AreEqual(1, GetFlag(rt6b, "ms3_janji_ea_ingkar"));
        Assert.AreEqual(1, GetFlag(rt6b, "ms3_janji_lh_ingkar"));
        Assert.IsTrue(_dataset.nodesById[17036].dialogueText.Contains("朋友不是名字"), "T12(6B): Node 17036 memuat '朋友不是名字'.");

        // 6C + 6b1: menambahkan Edelweiss setelah ditunjuk Xiang Bai
        var rt6c1 = MakeBabCRuntime(17013, 17014);
        Assert.AreEqual(40 + _cfg.PromiseKeptGx, GetGx(rt6c1, 104), "T12(6C+6b1): GX Edelweiss +5.");
        Assert.AreEqual(40 + _cfg.PromiseKeptGx, GetGx(rt6c1, 102), "T12(6C+6b1): GX Haoran +5.");
        Assert.AreEqual(1, GetFlag(rt6c1, "ms3_janji_ea_ditepati"));
        Assert.AreEqual(1, GetFlag(rt6c1, "ms3_janji_lh_ditepati"));

        // 6C + 6b2 (S8 dikunci): jebakan keqi -> Edelweiss ingkar (-10), LH tetap ditepati (+5)
        var rt6c2 = MakeBabCRuntime(17013, 17015);
        Assert.AreEqual(40 + _cfg.PromiseBrokenGx, GetGx(rt6c2, 104), "T12/S8(6C+6b2): GX Edelweiss -10 (ingkar janji).");
        Assert.AreEqual(40 + _cfg.PromiseKeptGx, GetGx(rt6c2, 102), "T12/S8(6C+6b2): GX Haoran tetap +5.");
        Assert.AreEqual(1, GetFlag(rt6c2, "ms3_janji_ea_ingkar"));
        Assert.AreEqual(1, GetFlag(rt6c2, "ms3_janji_lh_ditepati"));

        // n_bantu == 0: 0 perubahan GX
        var rt0 = NewRuntime(day: 36, block: SimTimeBlock.Siang);
        rt0.flags["ms3b_selesai"] = 1;
        rt0.flags["ms3_n_bantu"] = 0;
        rt0.state.FindRelation(104).guanxiScore = 40;
        rt0.state.FindRelation(102).guanxiScore = 40;
        SetChoiceMap(rt0, new Dictionary<int, int> { { 17026, 17001 } });
        SimEventRunner.TryTrigger(rt0, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(40, GetGx(rt0, 104), "T12(0): Tidak ada perubahan GX EA.");
        Assert.AreEqual(40, GetGx(rt0, 102), "T12(0): Tidak ada perubahan GX LH.");
        Assert.AreEqual(1, GetFlag(rt0, "ms3_nama_kosong"));
    }

    [Test]
    public void T13_T14_BurnoutDoesNotBlockAndMhClampsAtZero()
    {
        // T13: Burnout aktif sejak H34 tetap memicu 1502, 1520, 1521 dan baris status aktif
        var rt13 = NewRuntime(day: 34, block: SimTimeBlock.Malam);
        rt13.flags["ms2_selesai"] = 1;
        rt13.state.mh = 0;
        rt13.state.isBurnedOut = true;
        Assert.AreEqual(16902, RouteNext(16901, rt13), "T13: Burnout masuk baris status Bab A (16902).");
        Assert.IsTrue(SimEventRunner.TryTrigger(rt13, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1502), "T13: 1502 terpicu saat Burnout.");

        rt13.state.day = 35;
        rt13.state.timeBlock = SimTimeBlock.Pagi;
        Assert.AreEqual(16952, RouteNext(16951, rt13), "T13: Burnout masuk baris status Bab B (16952).");
        Assert.IsTrue(SimEventRunner.TryTrigger(rt13, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1520), "T13: 1520 terpicu saat Burnout.");

        rt13.state.day = 36;
        rt13.state.timeBlock = SimTimeBlock.Siang;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt13, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1521), "T13: 1521 terpicu saat Burnout.");

        // T14: MH = 10 pada jalur solo -> clamp di 0 (tidak negatif), picu Burnout, Bab B & C tetap berjalan
        var rt14 = NewRuntime(day: 34, block: SimTimeBlock.Malam);
        rt14.flags["ms2_selesai"] = 1;
        rt14.state.mh = 10;
        rt14.state.isBurnedOut = false;
        SimEventRunner.TryTrigger(rt14, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(0, rt14.state.mh, "T14: MH=10 + (-15) harus clamp ke 0.");
        Assert.IsTrue(rt14.state.isBurnedOut, "T14: MH mencapai 0 harus memicu Burnout.");

        rt14.state.day = 35;
        rt14.state.timeBlock = SimTimeBlock.Pagi;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt14, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1520), "T14: Bab B tetap jalan pasca Burnout.");

        rt14.state.day = 36;
        rt14.state.timeBlock = SimTimeBlock.Siang;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt14, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1521), "T14: Bab C tetap jalan pasca Burnout.");
    }

    /// <summary>Ledakan rumor (event 1, P=90) menunggu blok berikutnya di slot satu-kesempatan MS3 (keputusan Dio 24 Des 2026, pola S7 H58).</summary>
    [Test]
    public void RumorExplosion_DoesNotDisplaceMs3Slots()
    {
        foreach (var (day, block, eventId, flag) in new[]
        {
            (34, SimTimeBlock.Malam, 1502, "ms2_selesai"), (35, SimTimeBlock.Pagi, 1520, "ms3a_selesai"), (36, SimTimeBlock.Siang, 1521, "ms3b_selesai")
        })
        {
            var rt = NewRuntime(day, block);
            rt.flags[flag] = 1;
            rt.state.globalRumorLevel = 3;
            CollectionAssert.AreEqual(new[] { eventId }, SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START).Select(f => f.eventId).ToArray(),
                $"H{day} {block}: hanya {eventId} yang tayang.");
        }
        var later = NewRuntime(37, SimTimeBlock.Pagi);
        later.state.globalRumorLevel = 3;
        Assert.IsTrue(SimEventRunner.TryTrigger(later, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1), "Ledakan rumor tetap tayang di blok lain.");
    }

    [Test]
    public void T15_T16_FlagPersistenceAndEvent1478MovedToDay40()
    {
        // T15 & T16: Bab B ADVANCE_TO:Malam memakan H35 Siang; 1478 tidak terpicu di H35, terpicu di H40
        var rt = NewRuntime(day: 34, block: SimTimeBlock.Malam);
        rt.flags["ms2_selesai"] = 1;
        rt.flags["ea1_done"] = 1;
        rt.flags["ym1_done"] = 1;
        SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);

        rt.state.day = 35;
        rt.state.timeBlock = SimTimeBlock.Pagi;
        SetChoiceMap(rt, new Dictionary<int, int> { { 16964, 16931 } });
        var fired35 = SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(fired35.Any(f => f.eventId == 1520), "T16: 1520 terpicu H35 Pagi.");
        Assert.AreEqual(SimTimeBlock.Malam, rt.state.timeBlock, "T16: ADVANCE_TO:Malam melompati H35 Siang.");

        // Simpan snapshot flag layaknya save/load sebelum H36
        var savedFlags = new Dictionary<string, int>(rt.flags, StringComparer.OrdinalIgnoreCase);
        var rtReload = NewRuntime(day: 36, block: SimTimeBlock.Siang);
        foreach (var kv in savedFlags) rtReload.flags[kv.Key] = kv.Value;
        Assert.AreEqual(1, GetFlag(rtReload, "ms3_bantu_ea"), "T15: ms3_bantu_ea bertahan pasca muat ulang.");
        Assert.AreEqual(1, GetFlag(rtReload, "ms3_bantu_ym"), "T15: ms3_bantu_ym bertahan pasca muat ulang.");
        Assert.AreEqual(2, GetFlag(rtReload, "ms3_n_bantu"), "T15: ms3_n_bantu=2 bertahan pasca muat ulang.");

        // Event 1478 tidak terpicu pada H35 Siang, terpicu pada H40 Siang (Jumat)
        var rt35Siang = NewRuntime(day: 35, block: SimTimeBlock.Siang);
        var fired35Siang = SimEventRunner.TryTrigger(rt35Siang, EventTriggerPoint.BLOCK_START);
        Assert.IsFalse(fired35Siang.Any(f => f.eventId == 1478), "T16/S2: Event 1478 tidak boleh terpicu di H35 Siang.");

        var rt40Siang = NewRuntime(day: 40, block: SimTimeBlock.Siang);
        var fired40Siang = SimEventRunner.TryTrigger(rt40Siang, EventTriggerPoint.BLOCK_START);
        Assert.IsTrue(fired40Siang.Any(f => f.eventId == 1478), "T16/S2: Event 1478 harus terpicu di H40 Siang.");
        Assert.IsTrue(_dataset.nodesById[16120].dialogueText.Contains("Jumat siang."),
            "T16/S2: Node 16120 harus menyebut 'Jumat siang.' bukan 'Minggu siang.'.");
    }

    [Test]
    public void T17_T18_Xb1HonestBonusAndNoEveningEtiquettePenalty()
    {
        // T17: ms3_lapor_jujur + xb1_done -> pesan kedua 16924, s +1 (1 penolong -> pulih), catatan 17071
        var rt17 = NewRuntime(day: 34, block: SimTimeBlock.Malam);
        rt17.flags["ms2_selesai"] = 1;
        rt17.flags["xb1_done"] = 1;
        rt17.flags["ym1_done"] = 1;
        SetChoiceMap(rt17, new Dictionary<int, int> { { 16920, 16902 } });
        SimEventRunner.TryTrigger(rt17, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt17, "ms3_lapor_jujur"), "T17: ms3_lapor_jujur=1.");
        Assert.AreEqual(16924, RouteNext(16923, rt17), "T17: xb1_done merutekan ke pesan kedua 16924.");

        rt17.state.day = 35;
        rt17.state.timeBlock = SimTimeBlock.Pagi;
        SetChoiceMap(rt17, new Dictionary<int, int>
        {
            { 16964, 16931 }, // YM saja (1 penolong)
            { 16975, 16936 }
        });
        SimEventRunner.TryTrigger(rt17, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt17, "ms3_n_bantu"), "T17: Hanya 1 penolong.");

        rt17.state.day = 36;
        rt17.state.timeBlock = SimTimeBlock.Siang;
        Assert.AreEqual(17071, RouteNext(17028, rt17), "T17: Bab C merutekan ke baris catatan Xiang Bai (17071).");
        SetChoiceMap(rt17, new Dictionary<int, int>
        {
            { 17026, 17001 },
            { 17034, 17011 }
        });
        SimEventRunner.TryTrigger(rt17, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt17, "ms3_hasil_pulih"), "T17: 1 penolong + bonus xb1_done + tandai_abu -> pulih.");

        // T18: Pilihan 1 (16901/16902/16903) sebelum pukul 22.00 -> 0 penalti CE maupun GX Xiang Bai
        foreach (int optId in new[] { 16901, 16902, 16903 })
        {
            var rt18 = NewRuntime(day: 34, block: SimTimeBlock.Malam);
            rt18.flags["ms2_selesai"] = 1;
            int ceBefore = rt18.state.ce;
            int gxBefore = GetGx(rt18, 101);
            SetChoiceMap(rt18, new Dictionary<int, int> { { 16920, optId } });
            SimEventRunner.TryTrigger(rt18, EventTriggerPoint.BLOCK_START);
            Assert.AreEqual(ceBefore, rt18.state.ce, $"T18(opt={optId}): Tidak ada penalti CE.");
            Assert.AreEqual(gxBefore, GetGx(rt18, 101), $"T18(opt={optId}): Tidak ada penalti GX Xiang Bai.");
        }
    }

    [Test]
    public void HudStatusCard_ShowsMs3DeadlineAndDraft2Result()
    {
        Assert.AreEqual("Tenggat: Senin 12.30",
            HUDController.ResolveProjectProposalStatusLabel(false, false, false, true, false, false, false, false),
            "Saat ms3a_selesai aktif, kartu proyek harus menampilkan tenggat Senin 12.30.");

        Assert.AreEqual("Draf 2: Pulih",
            HUDController.ResolveProjectProposalStatusLabel(false, false, false, true, true, true, false, false));
        Assert.AreEqual("Draf 2: Sebagian",
            HUDController.ResolveProjectProposalStatusLabel(false, false, false, true, true, false, true, false));
        Assert.AreEqual("Draf 2: Goyah",
            HUDController.ResolveProjectProposalStatusLabel(false, false, false, true, true, false, false, true));
    }

    [Test]
    public void Simulation60Days_AllArchetypes_Ms3RunsWithoutSoftlock()
    {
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
            Assert.AreEqual(0, result.maxConsecutiveSoftlockDays, $"Simulasi 60 hari {arch} tidak boleh softlock setelah ST-MS3.");
            Assert.IsTrue(result.eventLog.Any(e => e.eventId == 1502), $"Simulasi 60 hari {arch} harus menuntaskan 1502 (MS3A).");
            Assert.IsTrue(result.eventLog.Any(e => e.eventId == 1520), $"Simulasi 60 hari {arch} harus menuntaskan 1520 (MS3B).");
            Assert.IsTrue(result.eventLog.Any(e => e.eventId == 1521), $"Simulasi 60 hari {arch} harus menuntaskan 1521 (MS3C).");
            Assert.AreEqual(1, result.finalFlags.TryGetValue("ms3_selesai", out int done) ? done : 0,
                $"Simulasi 60 hari {arch} harus menyetel ms3_selesai=1.");
        }
    }
}
#endif
