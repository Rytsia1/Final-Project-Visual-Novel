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
/// Tes EditMode menyeluruh untuk Event Cerita Hari 4 (Dua Wajah v2) dan Hari 6 (Kota Lama):
/// evaluator ekspresi kondisi murni C#, integritas graf SQLite, simulasi traversal penuh
/// (jalur terbaik/terburuk, cabang nama, janji traktir, galeri), aturan Burnout/pemicu EventManager,
/// serta idempotensi migrasi SQL.
/// </summary>
[TestFixture]
public class Day4AndDay6NarrativeTests
{
    private class GraphNode
    {
        public int nodeId;
        public string speaker;
        public string text;
        public int nextId;
        public int altNextId;
        public int hasOptions;
        public string condExpr;
        public string bgTexture;
    }

    private class GraphOption
    {
        public int optionId;
        public int nodeId;
        public string text;
        public int nextId;
        public int targetNpcId;
        public int deltaGuanxi;
        public int deltaEtiq;
        public int deltaLang;
        public string setFlagName;
        public string condExpr;
        public string actionCode;
    }

    private class TraversalResult
    {
        public List<int> visitedNodes = new List<int>();
        public List<string> visitedTexts = new List<string>();
        public List<string> visitedBgs = new List<string>();
        public Dictionary<int, List<GraphOption>> visibleOptionsAtChoiceNode = new Dictionary<int, List<GraphOption>>();
        public List<string> executedActions = new List<string>();
        public int deltaGxYangMei;
        public int deltaGxEdelweiss;
        public int deltaCe;
        public int deltaLp;
    }

    private string DbPath => Path.Combine(Application.streamingAssetsPath, "game_database.db");

    // =========================================================================
    // 1. EVALUATOR KONDISI MURNI C#
    // =========================================================================

    private static BalanceConfig CreateBoundConfig()
    {
        var cfg = BalanceConfig.CreateDefaults(suppressWarnings: true);
        cfg.BindActivityCatalog(ActivityDefinition.CreateDefaultV1Catalog());
        return cfg;
    }

    [Test]
    public void DialogueConditionEvaluator_StatsFlagsPromisesAndOperators()
    {
        var cfg = CreateBoundConfig();
        var ctx = new DialogueConditionContext
        {
            lp = cfg.GateD4Lp,
            ce = cfg.GateD4Ce,
            mh = cfg.BrainFogMhBelow - 1,
            ph = 80,
            isBurnedOut = false,
            config = cfg
        };
        ctx.flags["d0_sapa_formal"] = 1;
        ctx.flags["d6_foto_yangmei"] = 1;
        ctx.npcDaysSinceInteract[104] = 2;
        ctx.activePromiseNpcIds.Add(104);

        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("", ctx));
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("LP >= @gate_d4_lp", ctx));
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("LP < @gate_d4_lp", ctx));
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("LP >= @lp_tier1", ctx));
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("CE >= @gate_d4_ce", ctx));
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("CE >= @gate_d6_ce_high", ctx));
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("MH < @brainfog_mh_below", ctx));
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("MH >= @brainfog_mh_below", ctx));

        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("FLAG:d0_sapa_formal && !FLAG:d0_tolak_canda", ctx));
        ctx.flags["d0_tolak_canda"] = 1;
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("FLAG:d0_sapa_formal && !FLAG:d0_tolak_canda", ctx));

        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("FLAG:d4_nama_terima_langsung || FLAG:d6_foto_yangmei", ctx));
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("FLAG:d4_nama_terima_langsung || FLAG:d4_nama_terima_kedua", ctx));

        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("PROMISE:104", ctx));
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("PROMISE:103", ctx));
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("DS:104 < 4", ctx));
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("DS:104 >= 4", ctx));
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("!BURNOUT", ctx));

        // Fallback flag ev02d_traktir_aktif untuk PROMISE:104
        var ctxFallback = new DialogueConditionContext();
        ctxFallback.flags["ev02d_traktir_aktif"] = 1;
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("PROMISE:104", ctxFallback));
    }

    // =========================================================================
    // 2. INTEGRITAS GRAF SQLITE (HARI 4 & HARI 6)
    // =========================================================================

    [Test]
    public void Day4AndDay6_DatabaseGraphIntegrity_NoBrokenLinksAndAllFlagsPresent()
    {
        LoadGraph(12001, 12999, out var d4Nodes, out var d4Opts);
        LoadGraph(13001, 13999, out var d6Nodes, out var d6Opts);

        Assert.IsTrue(d4Nodes.ContainsKey(12001), "Node pembuka Hari 4 (12001) wajib ada.");
        Assert.IsTrue(d6Nodes.ContainsKey(13001), "Node pembuka Hari 6 (13001) wajib ada.");
        Assert.GreaterOrEqual(d4Nodes.Count, 150);
        Assert.GreaterOrEqual(d6Nodes.Count, 180);

        AssertNoBrokenLinks(d4Nodes, d4Opts, "Hari 4");
        AssertNoBrokenLinks(d6Nodes, d6Opts, "Hari 6");

        var d4Flags = new HashSet<string>(d4Opts.Values.SelectMany(l => l).Select(o => o.setFlagName).Where(s => !string.IsNullOrEmpty(s)));
        string[] expectedD4 = {
            "d4_sapa_jujur", "d4_sapa_canda", "d4_sapa_tanya",
            "d4_puji_kagum", "d4_puji_canda", "d4_puji_netral", "d4_puji_alih",
            "d4_nama_canda", "d4_nama_tanya", "d4_nama_ulang",
            "d4_pujian_terima", "d4_pujian_rendah", "d4_pujian_bangga",
            "d4_nama_terima_langsung", "d4_nama_terima_kedua", "d4_nama_tolak"
        };
        foreach (string f in expectedD4)
            Assert.IsTrue(d4Flags.Contains(f), $"Flag Hari 4 '{f}' hilang dari tbl_dialogue_options.");

        var d6Flags = new HashSet<string>(d6Opts.Values.SelectMany(l => l).Select(o => o.setFlagName).Where(s => !string.IsNullOrEmpty(s)));
        string[] expectedD6 = {
            "d6_sapa_mandarin", "d6_sapa_inggris", "d6_sapa_indo",
            "d6_foto_yangmei", "d6_biarkan_momen",
            "d6_catur_izin", "d6_catur_diam", "d6_catur_tangan",
            "d6_catur_hapus", "d6_catur_simpan",
            "d6_traktir_tepati", "d6_traktir_mengalah", "d6_traktir_diam",
            "d6_nama_ucap", "d6_nama_tanya", "d6_nama_canda", "d6_nama_duatangan",
            "d6_nama_perbaiki", "d6_nama_diam",
            "d6_maaf", "d6_tanya", "d6_foto_edelweiss",
            "d6_galeri_catur", "d6_galeri_yangmei", "d6_galeri_edelweiss", "d6_galeri_atap"
        };
        foreach (string f in expectedD6)
            Assert.IsTrue(d6Flags.Contains(f), $"Flag Hari 6 '{f}' hilang dari tbl_dialogue_options.");

        // Pastikan latar kamar yang direferensikan Adegan 7 Hari 6 dapat dimuat dari Resources
        bool hasBedroomBgNode = d6Nodes.Values.Any(n => n.bgTexture == "Textures/ingame_bedroom_bg");
        Assert.IsTrue(hasBedroomBgNode, "Adegan 7 Hari 6 harus memiliki transisi bg_texture ke Textures/ingame_bedroom_bg.");
        Assert.IsNotNull(Resources.Load<Sprite>("Textures/ingame_bedroom_bg"));
    }

    // =========================================================================
    // 3. TRAVERSAL PENUH HARI 4 (JALUR TERBURUK vs TERBAIK)
    // =========================================================================

    [Test]
    public void Day4_FullTraversal_BestAndWorstPaths_MatchEffectMatrix()
    {
        var cfg = CreateBoundConfig();
        LoadGraph(12001, 12999, out var nodes, out var opts);

        // Jalur Terburuk: d4_ditunda=1, MH < @brainfog_mh_below, LP < @gate_d4_lp, CE < @gate_d4_ce, tidak pernah chat Edelweiss
        var worstCtx = new DialogueConditionContext
        {
            lp = cfg.GateD4Lp - 1,
            ce = cfg.GateD4Ce - 1,
            mh = cfg.BrainFogMhBelow - 10,
            config = cfg
        };
        worstCtx.flags["d4_ditunda"] = 1;
        var worstPick = new Queue<string>(new[] {
            "d4_sapa_jujur", "d4_puji_kagum", "d4_nama_canda", "d4_pujian_bangga",
            "Menolak sopan", "d4_nama_tolak"
        });
        var worstRes = Traverse(12001, nodes, opts, worstCtx, worstPick);

        Assert.IsTrue(worstRes.visitedTexts.Any(t => t.Contains("Kemarin aku tidak keluar kamar sama sekali")), "Harus masuk narasi d4_ditunda.");
        Assert.IsTrue(worstRes.visitedTexts.Any(t => t.Contains("diisi kapas basah")), "Harus masuk narasi MH < @brainfog_mh_below.");
        Assert.IsTrue(worstRes.visitedTexts.Any(t => t.Contains("Kukira kamu udah pulang ke Indonesia")), "Harus masuk sapaan Edelweiss belum pernah chat.");
        Assert.IsTrue(worstRes.visitedTexts.Any(t => t.Contains("Aku menolak dua kali")), "Harus masuk penutup d4_nama_tolak.");
        Assert.AreEqual(-6, worstRes.deltaGxYangMei, "Delta GX Yang Mei jalur terburuk harus -6 (10 -> 4).");
        Assert.AreEqual(0, worstRes.deltaCe, "Delta CE jalur terburuk harus 0.");
        Assert.AreEqual(5, worstRes.deltaGxEdelweiss, "Delta GX Edelweiss harus +5.");

        // Jalur Terbaik: normal, MH >= @brainfog_mh_below, LP >= @gate_d4_lp, CE >= @gate_d4_ce, d0_tolak_canda=1, d0_excited_antusias=1, d4_edelweiss_chat=1
        var bestCtx = new DialogueConditionContext
        {
            lp = cfg.GateD4Lp,
            ce = cfg.GateD4Ce,
            mh = cfg.BrainFogMhBelow + 20,
            config = cfg
        };
        bestCtx.flags["d0_tolak_canda"] = 1;
        bestCtx.flags["d0_excited_antusias"] = 1;
        bestCtx.flags["d4_edelweiss_chat"] = 1;
        var bestPick = new Queue<string>(new[] {
            "d4_sapa_canda", "d4_puji_alih", "d4_nama_tanya", "d4_pujian_rendah",
            "Menolak sopan", "d4_nama_terima_kedua"
        });
        var bestRes = Traverse(12001, nodes, opts, bestCtx, bestPick);

        Assert.IsTrue(bestRes.visitedTexts.Any(t => t.Contains("Pak Apoteker")), "Callback d0_tolak_canda harus muncul.");
        Assert.IsTrue(bestRes.visitedTexts.Any(t => t.Contains("Akhirnya ketemu juga")), "Callback d4_edelweiss_chat harus muncul.");
        Assert.IsTrue(bestRes.visitedTexts.Any(t => t.Contains("daftar tempat foto")), "Callback d0_excited_antusias harus muncul.");
        Assert.IsTrue(bestRes.visitedTexts.Any(t => t.Contains("Seseorang akan memikirkan nama untukku")), "Penutup terima nama harus muncul.");
        Assert.AreEqual(12, bestRes.deltaGxYangMei, "Delta GX Yang Mei jalur terbaik harus +12 (10 -> 22).");
        Assert.AreEqual(3, bestRes.deltaCe, "Delta CE jalur terbaik harus +3.");
        Assert.AreEqual(5, bestRes.deltaGxEdelweiss, "Delta GX Edelweiss harus +5.");
    }

    // =========================================================================
    // 4. TRAVERSAL PENUH HARI 6 (CABANG TERIMA + JANJI vs CABANG TOLAK)
    // =========================================================================

    [Test]
    public void Day6_FullTraversal_AcceptedNameWithPromise_Vs_RejectedNameNoPromise()
    {
        var cfg = CreateBoundConfig();
        LoadGraph(13001, 13999, out var nodes, out var opts);

        // Jalur A: d4_nama_terima_kedua=1, PROMISE:104 aktif, LP=@lp_tier1, CE=@gate_d6_ce_high, MH >= @brainfog_mh_below
        var ctxA = new DialogueConditionContext
        {
            lp = cfg.LpTier1,
            ce = cfg.GateD4CeHigh,
            mh = cfg.BrainFogMhBelow + 20,
            config = cfg
        };
        ctxA.flags["d4_nama_terima_kedua"] = 1;
        ctxA.activePromiseNpcIds.Add(104);
        var picksA = new Queue<string>(new[] {
            "d6_sapa_mandarin",
            "d6_foto_yangmei",
            "d6_catur_izin",
            "Mendahului ke kasir",
            "d6_traktir_tepati",
            "d6_nama_duatangan",
            "d6_foto_edelweiss",
            "d6_galeri_edelweiss"
        });
        var resA = Traverse(13001, nodes, opts, ctxA, picksA);

        Assert.Contains("FULFILL_PROMISE:104", resA.executedActions, "Pilihan Bersikeras harus memicu action_code FULFILL_PROMISE:104.");
        Assert.Contains("Textures/ingame_bedroom_bg", resA.visitedBgs, "Adegan 7 Galeri harus mengganti latar ke kamar asrama.");
        Assert.IsTrue(resA.visitedTexts.Any(t => t.Contains("Dài Wénnuò. Seseorang yang kata-katanya bisa dipegang")), "Penutup nama Mandarin harus muncul.");
        Assert.AreEqual(8, resA.deltaGxYangMei, "Delta GX Yang Mei (P1 Mandarin +2, P3 Izin +2, P5 Dua Tangan +4) harus +8.");
        Assert.AreEqual(4, resA.deltaGxEdelweiss, "Delta GX Edelweiss dialog (P6 Foto +4; +5 janji lewat FULFILL_PROMISE) harus +4.");
        Assert.AreEqual(3, resA.deltaCe, "Delta CE (P3 Izin +1, P5 Dua Tangan +1, P6 Foto +1) harus +3.");
        Assert.AreEqual(1, resA.deltaLp, "Delta LP (P1 Mandarin +1) harus +1.");

        // Jalur B: d4_nama_tolak=1, tanpa janji, LP < @gate_d4_lp, CE < @gate_d4_ce, MH < @brainfog_mh_below
        var ctxB = new DialogueConditionContext
        {
            lp = cfg.GateD4Lp - 1,
            ce = cfg.GateD4Ce - 1,
            mh = cfg.BrainFogMhBelow - 10,
            config = cfg
        };
        ctxB.flags["d4_nama_tolak"] = 1;
        var picksB = new Queue<string>(new[] {
            "d6_sapa_inggris",
            "d6_biarkan_momen",
            "d6_catur_diam",
            "d6_catur_hapus",
            "d6_nama_diam",
            "d6_maaf",
            "d6_galeri_catur"
        });
        var resB = Traverse(13001, nodes, opts, ctxB, picksB);

        Assert.AreEqual(0, resB.executedActions.Count, "Cabang tagihan tidak boleh dijalankan tanpa janji aktif.");
        Assert.IsTrue(resB.visitedTexts.Any(t => t.Contains("berdiri di depan etalase toko")), "Harus masuk cabang d4_nama_tolak.");
        Assert.IsTrue(resB.visitedTexts.Any(t => t.Contains("Tidak ada foto kakek itu")), "Galeri catur harus membaca cabang d6_catur_hapus.");
        Assert.IsTrue(resB.visitedTexts.Any(t => t.Contains("Di luar, hujan makin deras")), "Penutup tanpa nama harus muncul.");
        Assert.AreEqual(1, resB.deltaGxYangMei, "Delta GX Yang Mei (P1 Inggris +1, P3 Diam -2, P3b Hapus +2, P5 Diam 0) harus +1.");
        Assert.AreEqual(5, resB.deltaGxEdelweiss, "Delta GX Edelweiss (P6 Maaf +5) harus +5.");
        Assert.AreEqual(2, resB.deltaCe, "Delta CE (P1 Inggris +1, P3b Hapus +1) harus +2.");

        // Verifikasi opsi Galeri Jalur B: d6_galeri_yangmei & d6_galeri_edelweiss tersembunyi, d6_galeri_atap tampil
        var lastChoiceOpts = resB.visibleOptionsAtChoiceNode.Last().Value;
        Assert.IsFalse(lastChoiceOpts.Any(o => o.setFlagName == "d6_galeri_yangmei"));
        Assert.IsFalse(lastChoiceOpts.Any(o => o.setFlagName == "d6_galeri_edelweiss"));
        Assert.IsTrue(lastChoiceOpts.Any(o => o.setFlagName == "d6_galeri_atap"));
    }

    // =========================================================================
    // 5. KONDISI PEMICU EVENTMANAGER (HARI 4 BURNOUT & HARI 6 EV-02g)
    // =========================================================================

    [Test]
    public void EventManager_Day4BurnoutDeferral_And_Day6OutingGate()
    {
        GameEvent ev104 = LoadEvent(104);
        GameEvent ev106 = LoadEvent(106);
        Assert.IsNotNull(ev104, "Event 104 harus ada di tbl_events.");
        Assert.IsNotNull(ev106, "Event 106 harus ada di tbl_events.");
        Assert.AreEqual(12001, ev104.startNodeId);
        Assert.AreEqual(13001, ev106.startNodeId);

        var go = new GameObject("_TestEventMgr");
        try
        {
            var em = go.AddComponent<EventManager>();

            // Hari 4 Malam saat Burnout -> ditunda (false); non-Burnout Hari 4 atau Hari 5 -> lolos (true)
            var ctxD4Burnout = new EventEvaluationContext
            {
                currentDay = 4,
                currentTimeBlock = TimeBlock.Malam,
                isWorkday = true,
                isBurnedOut = true
            };
            Assert.IsFalse(em.EvaluateConditions(ev104, ctxD4Burnout), "Event 104 wajib ditunda saat Burnout aktif.");

            ctxD4Burnout.isBurnedOut = false;
            Assert.IsTrue(em.EvaluateConditions(ev104, ctxD4Burnout), "Event 104 wajib lolos pada Hari 4 Malam non-Burnout.");

            ctxD4Burnout.currentDay = 5;
            Assert.IsTrue(em.EvaluateConditions(ev104, ctxD4Burnout), "Event 104 yang tertunda wajib bisa jalan di Hari 5 Malam.");

            // Hari 6 Pagi Weekend: tanpa flag -> false; dengan d6_outing_accepted atau weekend_outing_accepted -> true
            var ctxD6 = new EventEvaluationContext
            {
                currentDay = 6,
                currentTimeBlock = TimeBlock.Pagi,
                isWorkday = false
            };
            Assert.IsFalse(em.EvaluateConditions(ev106, ctxD6), "Event 106 tidak boleh terpicu bila tidak ikut ajakan.");

            ctxD6.flags["d6_outing_accepted"] = 1;
            Assert.IsTrue(em.EvaluateConditions(ev106, ctxD6), "Event 106 harus terpicu bila d6_outing_accepted = 1.");

            ctxD6.flags.Clear();
            ctxD6.flags["weekend_outing_accepted"] = 1;
            Assert.IsTrue(em.EvaluateConditions(ev106, ctxD6), "Event 106 harus menerima fallback flag weekend_outing_accepted = 1.");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(go);
        }
    }

    // =========================================================================
    // 6. IDEMPOTENSI MIGRASI SQL HARI 4 & HARI 6
    // =========================================================================

    [Test]
    public void Day4AndDay6_SqlMigration_IdempotentOnTempCopy()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "d4d6_mig_test_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string testDb = Path.Combine(tempDir, "test_game_database.db");

        try
        {
            File.Copy(DbPath, testDb, true);
            string seedsDir = Path.Combine(Application.dataPath, "Scripts", "Editor", "Seeds");
            string[] seedFiles = {
                Path.Combine(seedsDir, "day4_dua_wajah.sql"),
                Path.Combine(seedsDir, "day6_kota_lama.sql")
            };

            DatabaseMigrationEditor.ApplySurveyMigrationToDatabase(testDb, seedFiles);
            DatabaseMigrationEditor.ApplySurveyMigrationToDatabase(testDb, seedFiles);

            using (var conn = new SQLiteConnection("Data Source=" + testDb + ";Version=3;"))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM tbl_dialogue_nodes WHERE node_id BETWEEN 12001 AND 12999;";
                    Assert.AreEqual(197L, Convert.ToInt64(cmd.ExecuteScalar()));

                    cmd.CommandText = "SELECT COUNT(*) FROM tbl_dialogue_options WHERE option_id BETWEEN 12001 AND 12999;";
                    Assert.AreEqual(19L, Convert.ToInt64(cmd.ExecuteScalar()));

                    cmd.CommandText = "SELECT COUNT(*) FROM tbl_dialogue_nodes WHERE node_id BETWEEN 13001 AND 13999;";
                    Assert.AreEqual(220L, Convert.ToInt64(cmd.ExecuteScalar()));

                    cmd.CommandText = "SELECT COUNT(*) FROM tbl_dialogue_options WHERE option_id BETWEEN 13001 AND 13999;";
                    Assert.AreEqual(27L, Convert.ToInt64(cmd.ExecuteScalar()));
                }
            }
        }
        finally
        {
            SQLiteConnection.ClearAllPools();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            try { Directory.Delete(tempDir, true); } catch (IOException) { }
        }
    }

    // =========================================================================
    // HELPER LOADER & TRAVERSAL
    // =========================================================================

    private void LoadGraph(int minId, int maxId, out Dictionary<int, GraphNode> nodes, out Dictionary<int, List<GraphOption>> opts)
    {
        nodes = new Dictionary<int, GraphNode>();
        opts = new Dictionary<int, List<GraphOption>>();

        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"SELECT node_id, speaker_name, dialogue_text, next_dialogue_id, alt_next_node_id, has_options, condition_expr, bg_texture FROM tbl_dialogue_nodes WHERE node_id BETWEEN {minId} AND {maxId};";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        var gn = new GraphNode
                        {
                            nodeId = Convert.ToInt32(r["node_id"]),
                            speaker = r["speaker_name"]?.ToString() ?? "",
                            text = r["dialogue_text"]?.ToString() ?? "",
                            nextId = r["next_dialogue_id"] != DBNull.Value ? Convert.ToInt32(r["next_dialogue_id"]) : 0,
                            altNextId = r["alt_next_node_id"] != DBNull.Value ? Convert.ToInt32(r["alt_next_node_id"]) : 0,
                            hasOptions = r["has_options"] != DBNull.Value ? Convert.ToInt32(r["has_options"]) : 0,
                            condExpr = r["condition_expr"]?.ToString() ?? "",
                            bgTexture = r["bg_texture"]?.ToString() ?? ""
                        };
                        nodes[gn.nodeId] = gn;
                    }
                }
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"SELECT option_id, node_id, option_text, next_node_id, target_npc_id, delta_guanxi, delta_etiq, delta_lang, set_flag_name, condition_expr, action_code FROM tbl_dialogue_options WHERE node_id BETWEEN {minId} AND {maxId} ORDER BY option_id ASC;";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        var go = new GraphOption
                        {
                            optionId = Convert.ToInt32(r["option_id"]),
                            nodeId = Convert.ToInt32(r["node_id"]),
                            text = r["option_text"]?.ToString() ?? "",
                            nextId = r["next_node_id"] != DBNull.Value ? Convert.ToInt32(r["next_node_id"]) : 0,
                            targetNpcId = r["target_npc_id"] != DBNull.Value ? Convert.ToInt32(r["target_npc_id"]) : 0,
                            deltaGuanxi = r["delta_guanxi"] != DBNull.Value ? Convert.ToInt32(r["delta_guanxi"]) : 0,
                            deltaEtiq = r["delta_etiq"] != DBNull.Value ? Convert.ToInt32(r["delta_etiq"]) : 0,
                            deltaLang = r["delta_lang"] != DBNull.Value ? Convert.ToInt32(r["delta_lang"]) : 0,
                            setFlagName = r["set_flag_name"] != DBNull.Value ? r["set_flag_name"].ToString() : "",
                            condExpr = r["condition_expr"] != DBNull.Value ? r["condition_expr"].ToString() : "",
                            actionCode = r["action_code"] != DBNull.Value ? r["action_code"].ToString() : ""
                        };
                        if (!opts.ContainsKey(go.nodeId)) opts[go.nodeId] = new List<GraphOption>();
                        opts[go.nodeId].Add(go);
                    }
                }
            }
        }
    }

    private GameEvent LoadEvent(int eventId)
    {
        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"SELECT * FROM tbl_events WHERE event_id = {eventId};";
                var dt = new DataTable();
                using (var r = cmd.ExecuteReader()) dt.Load(r);
                return dt.Rows.Count > 0 ? GameEvent.FromDataRow(dt.Rows[0]) : null;
            }
        }
    }

    private static void AssertNoBrokenLinks(Dictionary<int, GraphNode> nodes, Dictionary<int, List<GraphOption>> opts, string label)
    {
        foreach (var n in nodes.Values)
        {
            Assert.IsTrue(n.nextId == 0 || nodes.ContainsKey(n.nextId), $"{label} node {n.nodeId} nextId {n.nextId} tidak ditemukan.");
            Assert.IsTrue(n.altNextId == 0 || nodes.ContainsKey(n.altNextId), $"{label} node {n.nodeId} altNextId {n.altNextId} tidak ditemukan.");
        }
        foreach (var list in opts.Values)
        {
            foreach (var o in list)
            {
                Assert.IsTrue(nodes.ContainsKey(o.nodeId), $"{label} option {o.optionId} nodeId {o.nodeId} tidak ditemukan.");
                Assert.IsTrue(o.nextId == 0 || nodes.ContainsKey(o.nextId), $"{label} option {o.optionId} nextId {o.nextId} tidak ditemukan.");
            }
        }
    }

    private static TraversalResult Traverse(
        int startNodeId,
        Dictionary<int, GraphNode> nodes,
        Dictionary<int, List<GraphOption>> opts,
        DialogueConditionContext ctx,
        Queue<string> pickHints)
    {
        var res = new TraversalResult();
        int cur = startNodeId;
        int guard = 0;

        while (cur > 0)
        {
            Assert.Less(++guard, 500, $"Terdeteksi infinite loop pada traversal mulai {startNodeId} (berhenti di {cur}).");
            Assert.IsTrue(nodes.TryGetValue(cur, out var node), $"Node {cur} tidak ditemukan.");

            if (!string.IsNullOrEmpty(node.condExpr))
            {
                bool pass = DialogueConditionEvaluator.Evaluate(node.condExpr, ctx);
                bool isRouter = string.IsNullOrEmpty(node.speaker) && string.IsNullOrEmpty(node.text) && node.hasOptions == 0;
                if (isRouter)
                {
                    cur = pass ? node.nextId : node.altNextId;
                    continue;
                }
                if (!pass)
                {
                    cur = node.altNextId > 0 ? node.altNextId : node.nextId;
                    continue;
                }
            }

            res.visitedNodes.Add(cur);
            if (!string.IsNullOrEmpty(node.text)) res.visitedTexts.Add(node.text);
            if (!string.IsNullOrEmpty(node.bgTexture)) res.visitedBgs.Add(node.bgTexture);

            if (node.hasOptions == 1 && opts.TryGetValue(cur, out var rawOpts))
            {
                var visible = rawOpts.Where(o => DialogueConditionEvaluator.Evaluate(o.condExpr, ctx)).ToList();
                Assert.Greater(visible.Count, 0, $"Choice node {cur} tidak memiliki satu pun opsi yang tampil.");
                res.visibleOptionsAtChoiceNode[cur] = visible;

                string hint = pickHints.Count > 0 ? pickHints.Dequeue() : "";
                GraphOption chosen = visible.FirstOrDefault(o =>
                    (!string.IsNullOrEmpty(hint) && string.Equals(o.setFlagName, hint, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(hint) && o.text.IndexOf(hint, StringComparison.OrdinalIgnoreCase) >= 0));

                Assert.IsNotNull(chosen, $"Opsi dengan hint '{hint}' tidak ditemukan di choice node {cur}. Opsi tampil: {string.Join(" | ", visible.Select(v => v.setFlagName + ":" + v.text))}");

                if (chosen.targetNpcId == 103) res.deltaGxYangMei += chosen.deltaGuanxi;
                if (chosen.targetNpcId == 104) res.deltaGxEdelweiss += chosen.deltaGuanxi;
                res.deltaCe += chosen.deltaEtiq;
                res.deltaLp += chosen.deltaLang;
                ctx.ce += chosen.deltaEtiq;
                ctx.lp += chosen.deltaLang;
                if (!string.IsNullOrEmpty(chosen.setFlagName)) ctx.flags[chosen.setFlagName] = 1;
                if (!string.IsNullOrEmpty(chosen.actionCode)) res.executedActions.Add(chosen.actionCode);

                cur = chosen.nextId;
            }
            else
            {
                cur = node.nextId;
            }
        }

        Assert.AreEqual(0, pickHints.Count, $"Masih ada {pickHints.Count} hint pilihan yang tidak terpakai: {string.Join(", ", pickHints)}");
        return res;
    }
}
#endif
