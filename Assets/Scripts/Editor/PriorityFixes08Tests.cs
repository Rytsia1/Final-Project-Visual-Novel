#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>
/// Suite tes EditMode eksplisit untuk seluruh langkah 8.0 sampai 8.6
/// dari Assets/AgentDocs/08_PERBAIKAN_PRIORITAS.md (P0, P1, P2, P3, P4, P5).
/// </summary>
[TestFixture]
public class PriorityFixes08Tests
{
    private string DbPath => Path.Combine(Application.streamingAssetsPath, "game_database.db");

    private static BalanceConfig CreateBoundConfig()
    {
        var cfg = BalanceConfig.CreateDefaults(suppressWarnings: true);
        cfg.BindActivityCatalog(ActivityDefinition.CreateDefaultV1Catalog());
        return cfg;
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

    // =========================================================================
    // 8.0 — EVALUATOR @kunci, ATOM DAY, & KUNCI HILANG -> GAGAL + WARNING
    // =========================================================================

    [Test]
    public void Evaluator_ConfigRef_BvaAndMissingKeyFailsWithWarning()
    {
        var cfg = CreateBoundConfig();
        int gate = cfg.GateD4Lp;
        var warnings = new List<string>();

        // BVA: gate - 1, gate, gate + 1
        var ctxLow = new DialogueConditionContext { lp = gate - 1, day = cfg.AdminDeadlineDay, config = cfg, warnLogger = w => warnings.Add(w) };
        var ctxEq  = new DialogueConditionContext { lp = gate,     day = cfg.AdminDeadlineDay + 1, config = cfg, warnLogger = w => warnings.Add(w) };
        var ctxHi  = new DialogueConditionContext { lp = gate + 1, day = cfg.AdminDeadlineDay + 2, config = cfg, warnLogger = w => warnings.Add(w) };

        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("LP >= @gate_d4_lp", ctxLow), "LP = gate - 1 harus gagal.");
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("LP >= @gate_d4_lp", ctxEq), "LP = gate harus lolos.");
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("LP >= @gate_d4_lp", ctxHi), "LP = gate + 1 harus lolos.");

        // Atom DAY vs @admin_deadline_day
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("DAY > @admin_deadline_day", ctxLow), "Hari == deadline tidak lolos DAY > @admin_deadline_day.");
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("DAY > @admin_deadline_day", ctxEq), "Hari == deadline + 1 wajib lolos DAY > @admin_deadline_day.");
        Assert.IsEmpty(warnings, "Tidak boleh ada warning untuk kunci config yang valid.");

        // Kunci hilang -> gagal + warning (termasuk saat dinegasikan '!')
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("LP >= @kunci_tidak_ada_p8", ctxEq), "Kunci hilang wajib gagal.");
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("!LP >= @kunci_tidak_ada_p8", ctxEq), "Negasi kunci hilang tetap wajib gagal.");
        Assert.GreaterOrEqual(warnings.Count, 2, "Kunci config yang hilang wajib mencatat warning.");
    }

    // =========================================================================
    // 8.1 (P5) — R01 -> R10
    // =========================================================================

    [Test]
    public void P5_NoRespondentR01ReferencesInDbOrCatalog()
    {
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();
        Assert.IsTrue(catalog["UR-02"].surveyRef.Contains("R10"), "Katalog fallback UR-02 wajib merujuk R10.");
        Assert.IsFalse(Regex.IsMatch(catalog["UR-02"].surveyRef, @"(?<![A-Za-z])R01"), "Katalog fallback UR-02 tidak boleh menyebut R01.");

        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT survey_ref FROM tbl_activities WHERE activity_code = 'UR-02';";
                string ur02Ref = cmd.ExecuteScalar()?.ToString() ?? "";
                Assert.IsTrue(ur02Ref.Contains("R10"), "tbl_activities UR-02 wajib menyebut R10.");
                Assert.IsFalse(ur02Ref.Contains("R01"), "tbl_activities UR-02 tidak boleh menyebut R01.");

                cmd.CommandText = "SELECT COUNT(*) FROM tbl_dialogue_nodes WHERE dialogue_text LIKE '%R01%';";
                Assert.AreEqual(0L, Convert.ToInt64(cmd.ExecuteScalar()), "tbl_dialogue_nodes tidak boleh menyebut R01.");
            }
        }
    }

    // =========================================================================
    // 8.2 (P1) — DETERMINISME, KALENDER CUACA 36/15/9, & SAPAAN PAGI TIE-BREAK
    // =========================================================================

    [Test]
    public void Determinism_SameArchetypeTwice_IdenticalTelemetry()
    {
        var cfg = CreateBoundConfig();
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();
        string tempDir = Path.Combine(Path.GetTempPath(), "p8_det_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        try
        {
            foreach (SurveyArchetype arch in Enum.GetValues(typeof(SurveyArchetype)))
            {
                var r1 = HeadlessSimulationRunner.Run60Days(arch, catalog, cfg, 60);
                var r2 = HeadlessSimulationRunner.Run60Days(arch, catalog, cfg, 60);

                string p1 = Path.Combine(tempDir, $"{arch}_1.csv");
                string p2 = Path.Combine(tempDir, $"{arch}_2.csv");
                HeadlessSimulationRunner.ExportReportToCsv(r1, p1);
                HeadlessSimulationRunner.ExportReportToCsv(r2, p2);

                Assert.AreEqual(File.ReadAllText(p1), File.ReadAllText(p2),
                    $"[P1] CSV telemetri 60 hari untuk arketipe {arch} harus identik baris per baris.");
            }
        }
        finally
        {
            try { Directory.Delete(tempDir, true); } catch (IOException) { }
        }
    }

    [Test]
    public void WeatherCalendar_ProportionAndCoverage()
    {
        int cerah = 0, berawan = 0, badai = 0;
        var days = new HashSet<int>();
        var stormDays = new HashSet<int>();

        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT day, weather FROM tbl_weather_calendar ORDER BY day ASC;";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int d = Convert.ToInt32(r["day"]);
                        string w = r["weather"].ToString();
                        days.Add(d);
                        if (w == "Cerah") cerah++;
                        else if (w == "Berawan") berawan++;
                        else if (w == "HujanBadai") { badai++; stormDays.Add(d); }
                        else Assert.Fail($"Cuaca tidak dikenal pada hari {d}: {w}");
                    }
                }
            }
        }

        Assert.AreEqual(60, days.Count, "tbl_weather_calendar wajib memiliki tepat 60 hari.");
        for (int d = 1; d <= 60; d++) Assert.IsTrue(days.Contains(d), $"Hari {d} hilang dari tbl_weather_calendar.");
        Assert.AreEqual(36, cerah, "Jumlah hari Cerah harus 36 (60%).");
        Assert.AreEqual(15, berawan, "Jumlah hari Berawan harus 15 (25%).");
        Assert.AreEqual(9, badai, "Jumlah hari HujanBadai harus 9 (15%).");

        int[] expectedStorms = { 11, 19, 23, 33, 38, 44, 49, 53, 57 };
        CollectionAssert.AreEquivalent(expectedStorms, stormDays, "Hari badai wajib cocok dengan daftar P1.1.");
    }

    [Test]
    public void MorningGreeting_TieBreak()
    {
        var candidates = new List<NPCRelationData>
        {
            new NPCRelationData { npcId = 104, guanxiScore = 65, affectionState = 2 },
            new NPCRelationData { npcId = 102, guanxiScore = 65, affectionState = 2 },
            new NPCRelationData { npcId = 103, guanxiScore = 90, affectionState = -1 }, // belum dikenal -> wajib dilewati
            new NPCRelationData { npcId = 101, guanxiScore = 50, affectionState = 1 }
        };

        var picked = MorningGreetingManager.SelectDeterministicNpc(candidates);
        Assert.IsNotNull(picked);
        Assert.AreEqual(102, picked.npcId, "Saat dua NPC punya Guanxi tertinggi sama (65), npc_id terkecil (102) wajib terpilih; NPC belum dikenal (-1) dilewati.");
    }

    // =========================================================================
    // 8.3 (P2) — GERBANG NASKAH DARI CONFIG (FORMULA & BVA)
    // =========================================================================

    [Test]
    public void Gate_D4_LP_FollowsFormula()
    {
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();
        var cfg = BalanceConfig.CreateDefaults(suppressWarnings: true);
        cfg.BindActivityCatalog(catalog);

        Assert.AreEqual(cfg.StartLp + 2 * catalog["AK-04"].deltaLang, cfg.GateD4Lp,
            "gate_d4_lp wajib sama dengan start_lp + 2 * AK-04.delta_lang.");

        // Ubah delta_lang AK-04 pada katalog uji -> gerbang ikut bergeser otomatis
        catalog["AK-04"].deltaLang = 4;
        cfg.BindActivityCatalog(catalog);
        Assert.AreEqual(cfg.StartLp + 8, cfg.GateD4Lp,
            "Ketika AK-04.delta_lang berubah menjadi 4, gate_d4_lp wajib ikut bergeser ke start_lp + 8.");
    }

    [Test]
    public void Gate_D4_LP_Boundary()
    {
        var cfg = CreateBoundConfig();
        int gate = cfg.GateD4Lp;

        string expr;
        int trueTarget, falseTarget;
        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT condition_expr, next_dialogue_id, alt_next_node_id FROM tbl_dialogue_nodes WHERE node_id = 12023;";
                using (var r = cmd.ExecuteReader())
                {
                    Assert.IsTrue(r.Read(), "Node router Hari 4 (12023) harus ada di DB.");
                    expr = r["condition_expr"].ToString();
                    trueTarget = Convert.ToInt32(r["next_dialogue_id"]);
                    falseTarget = Convert.ToInt32(r["alt_next_node_id"]);
                }
            }
        }

        Assert.AreEqual("LP >= @gate_d4_lp", expr);

        var ctxBelow = new DialogueConditionContext { lp = gate - 1, config = cfg };
        var ctxExact = new DialogueConditionContext { lp = gate,     config = cfg };
        var ctxAbove = new DialogueConditionContext { lp = gate + 1, config = cfg };

        int dstBelow = DialogueConditionEvaluator.Evaluate(expr, ctxBelow) ? trueTarget : falseTarget;
        int dstExact = DialogueConditionEvaluator.Evaluate(expr, ctxExact) ? trueTarget : falseTarget;
        int dstAbove = DialogueConditionEvaluator.Evaluate(expr, ctxAbove) ? trueTarget : falseTarget;

        Assert.AreEqual(12116, dstBelow, "LP = gate - 1 wajib masuk jalur Inggris (12116).");
        Assert.AreEqual(12111, dstExact, "LP = gate wajib masuk jalur Mandarin (12111).");
        Assert.AreEqual(12111, dstAbove, "LP = gate + 1 wajib masuk jalur Mandarin (12111).");
    }

    // =========================================================================
    // 8.4 (P3) — YANG MEI BELUM DIKENAL, EVENT 101/102/105 NONAKTIF, & EV-02g
    // =========================================================================

    [Test]
    public void YangMei_UnknownBeforeDay4()
    {
        var cfg = CreateBoundConfig();
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();
        var state = SimState.CreateNewGame(cfg);
        var ym = state.FindRelation(103);

        Assert.IsNotNull(ym);
        Assert.AreEqual(-1, ym.affectionState, "Hari 1: Yang Mei (103) wajib belum dikenal (affectionState = -1).");

        // Hari 1-3: ditolak di SO-01 & SO-02, dilewati sapaan pagi, dan tidak kena decay loneliness
        state.timeBlock = SimTimeBlock.Siang;
        Assert.IsFalse(ActivityRules.Check(catalog["SO-01"], state, cfg, 103).isAvailable, "SO-01 ke Yang Mei wajib terkunci sebelum Hari 4.");
        Assert.IsFalse(ActivityRules.Check(catalog["SO-02"], state, cfg, 103).isAvailable, "SO-02 ke Yang Mei wajib terkunci sebelum Hari 4.");

        for (int d = 1; d <= 3; d++)
        {
            state.day = d;
            ActivityRules.AdvanceEndOfDay(state, sleptEarly: true, cfg);
        }
        Assert.AreEqual(-1, ym.affectionState, "Decay Hari 1-3 tidak boleh mengubah affectionState -1.");
        Assert.AreEqual(0, ym.lonelinessMeter, "Yang Mei belum dikenal tidak boleh bertambah loneliness di Hari 1-3.");

        // Verifikasi round-trip affection_state = -1 di tbl_save_npc_relations (DB temp terisolasi)
        string tempDir = Path.Combine(Path.GetTempPath(), "p8_ym_save_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string testDb = Path.Combine(tempDir, "test_ym.db");
        try
        {
            File.Copy(DbPath, testDb, true);
            using (var conn = new SQLiteConnection("Data Source=" + testDb + ";Version=3;"))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        DELETE FROM tbl_save_npc_relations WHERE slot_id = 98;
                        INSERT INTO tbl_save_npc_relations
                            (slot_id, npc_id, guanxi_score, loneliness_meter, rumor_contribution, affection_state, days_since_last_interaction, interacted_today)
                        SELECT 98, npc_id, guanxi_score, loneliness_meter, rumor_contribution, affection_state, days_since_last_interaction, interacted_today
                        FROM tbl_npc_relations WHERE npc_id = 103;";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "SELECT affection_state, guanxi_score FROM tbl_save_npc_relations WHERE slot_id = 98 AND npc_id = 103;";
                    using (var r = cmd.ExecuteReader())
                    {
                        Assert.IsTrue(r.Read());
                        Assert.AreEqual(-1, Convert.ToInt32(r["affection_state"]), "affection_state = -1 wajib round-trip utuh di tbl_save_npc_relations.");
                        Assert.AreEqual(10, Convert.ToInt32(r["guanxi_score"]));
                    }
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

        // Setelah Hari 4 (simulasi PREP_D4): Yang Mei dikenal dengan Guanxi 10 dan bisa diajak SO-01/SO-02
        state.day = 4;
        state.timeBlock = SimTimeBlock.Siang;
        ym.guanxiScore = 10;
        ym.lonelinessMeter = 0;
        ym.daysSinceLastInteract = 0;
        ym.affectionState = 0;
        Assert.IsTrue(ActivityRules.Check(catalog["SO-02"], state, cfg, 103).isAvailable, "Setelah Hari 4, Yang Mei wajib dapat disapa via SO-02.");
    }

    [Test]
    public void Event101And105And102_Disabled()
    {
        var host = new GameObject("_P8_DisabledHost");
        host.SetActive(false);
        var em = host.AddComponent<EventManager>();
        try
        {
            foreach (int id in new[] { 101, 102, 105 })
            {
                var ev = LoadEvent(id);
                Assert.IsNotNull(ev, $"Event {id} harus tetap ada di DB (tidak dihapus).");
                Assert.IsFalse(ev.isEnabled, $"Event {id} wajib memiliki is_enabled = 0.");

                var wideCtx = new EventEvaluationContext
                {
                    currentDay = ev.minDay,
                    currentTimeBlock = TimeBlock.Pagi,
                    isWorkday = true,
                    languageProficiency = 100,
                    culturalEtiquette = 100,
                    mentalHealth = 80,
                    physicalHealth = 80,
                    npcRelations = new Dictionary<int, (int, int)> { { 103, (50, 1) }, { 104, (50, 1) } }
                };
                if (string.Equals(ev.timeBlock, "Siang", StringComparison.OrdinalIgnoreCase))
                    wideCtx.currentTimeBlock = TimeBlock.Siang;

                Assert.IsFalse(em.EvaluateConditions(ev, wideCtx),
                    $"Event nonaktif {id} tidak boleh pernah lolos EvaluateConditions.");
            }
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(host);
        }
    }

    [Test]
    public void EV02G_SetsOutingFlag()
    {
        var cfg = CreateBoundConfig();
        var options = new Dictionary<int, (string setFlag, string respCode, int targetNpc)>();
        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT option_id, set_flag_name, response_code, target_npc_id FROM tbl_dialogue_options WHERE node_id = 14563 ORDER BY option_id ASC;";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        options[Convert.ToInt32(r["option_id"])] = (
                            r["set_flag_name"]?.ToString() ?? "",
                            r["response_code"]?.ToString() ?? "",
                            r["target_npc_id"] != DBNull.Value ? Convert.ToInt32(r["target_npc_id"]) : 0
                        );
                    }
                }
            }
        }

        Assert.AreEqual(4, options.Count, "Node 14563 (EV-02g) wajib memiliki tepat 4 opsi (14601-14604).");
        Assert.AreEqual("d6_outing_accepted", options[14601].setFlag);
        Assert.AreEqual("DECLINE_SOFT_PROMISE", options[14602].respCode);
        Assert.AreEqual("DECLINE_BLUNT", options[14603].respCode);
        Assert.AreEqual("DECLINE_SILENT", options[14604].respCode);
        Assert.IsEmpty(options[14602].setFlag);
        Assert.IsEmpty(options[14603].setFlag);
        Assert.IsEmpty(options[14604].setFlag);

        // Verifikasi efek Q11 via EtiquetteRules (bukan delta mati di opsi)
        var soft = EtiquetteRules.EvaluateDeclineResponse("DECLINE_SOFT_PROMISE", isLaoshi: false, cfg);
        Assert.AreEqual(0, soft.deltaGuanxi);
        Assert.IsTrue(soft.createsPromise);

        var blunt = EtiquetteRules.EvaluateDeclineResponse("DECLINE_BLUNT", isLaoshi: false, cfg);
        Assert.AreEqual(-3, blunt.deltaGuanxi);

        var silent = EtiquetteRules.EvaluateDeclineResponse("DECLINE_SILENT", isLaoshi: false, cfg);
        Assert.AreEqual(-8, silent.deltaGuanxi);
        Assert.AreEqual(5, silent.deltaLoneliness);

        // Verifikasi keterkaitan ke Event 106 Hari 6 Pagi
        var ev106 = LoadEvent(106);
        var host = new GameObject("_P8_Ev106Host");
        host.SetActive(false);
        var em = host.AddComponent<EventManager>();
        try
        {
            var ctxD6 = new EventEvaluationContext { currentDay = 6, currentTimeBlock = TimeBlock.Pagi, isWorkday = false, config = cfg };
            Assert.IsFalse(em.EvaluateConditions(ev106, ctxD6), "Opsi 14602-14604 (tanpa flag) tidak boleh memicu Event 106.");

            ctxD6.flags[options[14601].setFlag] = 1;
            Assert.IsTrue(em.EvaluateConditions(ev106, ctxD6), "Opsi 14601 (d6_outing_accepted=1) wajib memicu Event 106 di Hari 6 Pagi.");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(host);
        }
    }

    [Test]
    public void EV02G_RouterByDitunda()
    {
        string expr;
        int trueTarget, falseTarget;
        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT condition_expr, next_dialogue_id, alt_next_node_id FROM tbl_dialogue_nodes WHERE node_id = 14560;";
                using (var r = cmd.ExecuteReader())
                {
                    Assert.IsTrue(r.Read(), "Node router 14560 wajib ada di DB.");
                    expr = r["condition_expr"].ToString();
                    trueTarget = Convert.ToInt32(r["next_dialogue_id"]);
                    falseTarget = Convert.ToInt32(r["alt_next_node_id"]);
                }
            }
        }

        Assert.AreEqual("FLAG:d4_ditunda", expr);

        var ctxDitunda = new DialogueConditionContext();
        ctxDitunda.flags["d4_ditunda"] = 1;
        Assert.AreEqual(14562, DialogueConditionEvaluator.Evaluate(expr, ctxDitunda) ? trueTarget : falseTarget,
            "Saat d4_ditunda = 1, node 14560 wajib mengarah ke 14562.");

        var ctxNormal = new DialogueConditionContext();
        Assert.AreEqual(14561, DialogueConditionEvaluator.Evaluate(expr, ctxNormal) ? trueTarget : falseTarget,
            "Saat d4_ditunda = 0, node 14560 wajib mengarah ke 14561.");
    }

    // =========================================================================
    // 8.5 (P4) — IZIN TINGGAL SELALU SELESAI (EV-01c)
    // =========================================================================

    [Test]
    public void Admin_AllArchetypesDoneByDay8()
    {
        var cfg = CreateBoundConfig();
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();

        foreach (SurveyArchetype arch in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var r = HeadlessSimulationRunner.Run60Days(arch, catalog, cfg, 60);
            Assert.Greater(r.ur01CompletedDay, 0, $"[P4/{arch}] UR-01 wajib selesai.");
            Assert.LessOrEqual(r.ur01CompletedDay, 8, $"[P4/{arch}] UR-01 wajib tuntas paling lambat akhir Hari 8.");
        }
    }

    [Test]
    public void Admin_PenaltyExactlyOnce()
    {
        var cfg = CreateBoundConfig();
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();

        var acad = HeadlessSimulationRunner.Run60Days(SurveyArchetype.PureAcademic, catalog, cfg, 60);
        var lone = HeadlessSimulationRunner.Run60Days(SurveyArchetype.Penyendiri, catalog, cfg, 60);
        var bal  = HeadlessSimulationRunner.Run60Days(SurveyArchetype.Balanced, catalog, cfg, 60);

        Assert.AreEqual(1, acad.ur01LatePenaltyCount, "PureAcademic wajib terkena penalti EV-01c tepat 1 kali.");
        Assert.AreEqual(1, lone.ur01LatePenaltyCount, "Penyendiri wajib terkena penalti EV-01c tepat 1 kali.");
        Assert.AreEqual(0, bal.ur01LatePenaltyCount, "Balanced (selesai tepat waktu) tidak boleh terkena penalti EV-01c.");
    }

    [Test]
    public void Admin_NoEventIfDoneOnTime()
    {
        var cfg = CreateBoundConfig();
        var ev1112 = LoadEvent(1112);
        Assert.IsNotNull(ev1112, "Event 1112 (EV-01c) wajib ada di DB.");

        var host = new GameObject("_P8_Ev1112Host");
        host.SetActive(false);
        var em = host.AddComponent<EventManager>();
        try
        {
            var ctxDay8Done = new EventEvaluationContext
            {
                currentDay = 8,
                currentTimeBlock = TimeBlock.Pagi,
                isWorkday = true,
                config = cfg,
                npcRelations = new Dictionary<int, (int, int)> { { 101, (15, 1) } }
            };
            ctxDay8Done.flags["ur01_admin_done"] = 1;
            Assert.IsFalse(em.EvaluateConditions(ev1112, ctxDay8Done),
                "Bila UR-01 selesai pada Hari 2 (ur01_admin_done=1), Event 1112 tidak boleh terpicu di Hari 8 Pagi.");

            ctxDay8Done.flags["ur01_admin_done"] = 0;
            Assert.IsTrue(em.EvaluateConditions(ev1112, ctxDay8Done),
                "Bila ur01_admin_done=0 pada Hari 8 Pagi, Event 1112 wajib terpicu.");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(host);
        }
    }

    [Test]
    public void Admin_DeferredWhenSiangLost()
    {
        var cfg = CreateBoundConfig();
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();
        var state = SimState.CreateNewGame(cfg);
        state.day = 8;
        state.timeBlock = SimTimeBlock.Siang;
        state.ur01Completed = false;
        state.forcedUr01Pending = true;
        state.ph = 0; // Burnout di Siang Hari 8 -> blok Siang hilang

        var blocked = ActivityRules.Resolve(catalog["UR-01"], state, cfg, new ActivityChoice { companionNpcId = 101, forceSuccess = true });
        Assert.IsFalse(blocked.valid, "Saat Burnout di Hari 8 Siang, UR-01 paksa harus tertunda.");
        Assert.IsFalse(state.ur01Completed);

        // Pulih dan masuk hari kerja berikutnya (Hari 9 Siang, Selasa — walau biasanya terkunci AK-02)
        state.day = 9;
        state.ph = 60;
        state.mh = 60;
        var okNextDay = ActivityRules.Resolve(catalog["UR-01"], state, cfg, new ActivityChoice { companionNpcId = 101, forceSuccess = true });
        Assert.IsTrue(okNextDay.valid && okNextDay.succeeded && okNextDay.marksUr01Done,
            "UR-01 paksa yang tertunda akibat Burnout wajib tetap berhasil pada Siang hari kerja berikutnya.");
        ActivityRules.ApplyOutcome(state, okNextDay, cfg);
        Assert.IsTrue(state.ur01Completed);
    }
}
#endif
