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
/// Tes EditMode menyeluruh untuk Fase 7a, 7b, dan 7c (Assets/AgentDocs/07_EVENT.md):
/// - 7a: Idempotensi migrasi 2x, 12 kolom baru tbl_events/tbl_game_events, tbl_event_log + save round-trip,
///       kalender cuaca 60 hari (36/15/9), dan kunci config baru.
/// - 7b: Evaluator @kunci & atom baru (GX, LN, AL, DAY, STATUS, DONE), rumus dinamis gate_d4_lp/ce,
///       EventTriggerMatcher, EventRepeatRules, EventActionParser, blocked_by_status, is_npc_initiative,
///       ActivityChoice.forceSuccess, serta T7 integritas referensi DB.
/// - 7c: Determinisme cuaca, sapaan pagi (tie-break npc_id terkecil & rotasi hari), dialog kasual,
///       dan T5 (HeadlessSimulationRunner 2x menghasilkan output identik baris per baris).
/// </summary>
[TestFixture]
public class EventEngineAndDeterminismTests
{
    private string StreamingDbPath => Path.Combine(Application.streamingAssetsPath, "game_database.db");

    // =========================================================================
    // FASE 7a: SKEMA, MIGRASI IDEMPOTEN 2x, SAVE ROUND-TRIP & KALENDER CUACA
    // =========================================================================

    [Test]
    public void Phase7a_MigrationIdempotentTwice_AllNewColumnsAndEventLogRoundTrip()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "phase7a_mig_test_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string testDb = Path.Combine(tempDir, "test_game_database.db");

        try
        {
            File.Copy(StreamingDbPath, testDb, true);
            string seedsDir = Path.Combine(Application.dataPath, "Scripts", "Editor", "Seeds");
            string[] seedFiles = {
                Path.Combine(seedsDir, "balance_config_v1.sql"),
                Path.Combine(seedsDir, "weather_calendar_v1.sql"),
                Path.Combine(seedsDir, "day4_dua_wajah.sql"),
                Path.Combine(seedsDir, "day6_kota_lama.sql"),
                Path.Combine(seedsDir, "event_engine_v1.sql")
            };

            // Jalankan migrasi 2x berturut-turut — wajib idempoten tanpa error
            DatabaseMigrationEditor.ApplySurveyMigrationToDatabase(testDb, seedFiles);
            DatabaseMigrationEditor.ApplySurveyMigrationToDatabase(testDb, seedFiles);

            using (var conn = new SQLiteConnection("Data Source=" + testDb + ";Version=3;"))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    string[] expectedEventCols = {
                        "trigger_point", "trigger_param", "repeat_mode", "cooldown_days",
                        "toast_text", "chain_after", "blocked_by_status", "is_npc_initiative",
                        "condition_expr", "on_start_action", "on_complete_action", "is_enabled"
                    };

                    foreach (string tbl in new[] { "tbl_events", "tbl_game_events" })
                    {
                        var actualCols = GetColumnNames(cmd, tbl);
                        foreach (string col in expectedEventCols)
                        {
                            Assert.IsTrue(actualCols.Contains(col), $"Kolom '{col}' hilang dari {tbl}.");
                        }
                    }

                    // Verifikasi kolom event_mode_played di tbl_telemetry_snapshots
                    Assert.IsTrue(GetColumnNames(cmd, "tbl_telemetry_snapshots").Contains("event_mode_played"));

                    // Verifikasi 9 kunci config baru di tbl_balance_config
                    string[] expectedConfigKeys = {
                        "gate_d4_lp", "gate_d4_ce", "gate_d4_ce_high", "gate_hanzi_read",
                        "gate_ev01d_read", "card_late_gx_penalty", "card_due_offset_days",
                        "event_max_per_trigger", "ev_status_cooldown_days"
                    };
                    foreach (string key in expectedConfigKeys)
                    {
                        cmd.CommandText = $"SELECT COUNT(*) FROM tbl_balance_config WHERE config_key = '{key}';";
                        Assert.AreEqual(1L, Convert.ToInt64(cmd.ExecuteScalar()), $"Kunci config '{key}' hilang.");
                    }

                    // Verifikasi round-trip tbl_event_log <-> tbl_save_event_log
                    cmd.CommandText = @"
                        DELETE FROM tbl_event_log;
                        DELETE FROM tbl_save_event_log WHERE slot_id = 77;
                        INSERT INTO tbl_event_log (event_id, day, time_block, trigger_point, mode_played, start_node_id)
                        VALUES (104, 4, 'Malam', 'BLOCK_START', 'FULL', 12001),
                               (1301, 5, 'Siang', 'AFTER_ACTIVITY', 'TOAST', 0);
                        INSERT INTO tbl_save_event_log (slot_id, event_id, day, time_block, trigger_point, mode_played, start_node_id)
                        SELECT 77, event_id, day, time_block, trigger_point, mode_played, start_node_id FROM tbl_event_log ORDER BY log_id ASC;";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "SELECT COUNT(*) FROM tbl_save_event_log WHERE slot_id = 77;";
                    Assert.AreEqual(2L, Convert.ToInt64(cmd.ExecuteScalar()));

                    cmd.CommandText = "SELECT mode_played FROM tbl_save_event_log WHERE slot_id = 77 AND event_id = 1301;";
                    Assert.AreEqual("TOAST", cmd.ExecuteScalar().ToString());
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

    [Test]
    public void Phase7a_WeatherCalendar_ProportionAndCoverage()
    {
        using (var conn = new SQLiteConnection("Data Source=" + StreamingDbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT day, weather FROM tbl_weather_calendar ORDER BY day ASC;";
                var map = new Dictionary<int, string>();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        map[Convert.ToInt32(r["day"])] = r["weather"].ToString();
                    }
                }

                Assert.AreEqual(60, map.Count, "tbl_weather_calendar harus berisi tepat 60 baris.");
                for (int d = 1; d <= 60; d++)
                {
                    Assert.IsTrue(map.ContainsKey(d), $"Hari {d} hilang dari tbl_weather_calendar.");
                }

                Assert.AreEqual(36, map.Values.Count(v => v == "Cerah"), "Proporsi Cerah harus 36 hari (60%).");
                Assert.AreEqual(15, map.Values.Count(v => v == "Berawan"), "Proporsi Berawan harus 15 hari (25%).");
                Assert.AreEqual(9, map.Values.Count(v => v == "HujanBadai"), "Proporsi HujanBadai harus 9 hari (15%).");

                // Penempatan khusus (ev145x 0.3a: badai Hari 12 dipindahkan ke Hari 11; Hari 1-10 bebas badai)
                for (int d = 1; d <= 10; d++)
                {
                    Assert.AreNotEqual("HujanBadai", map[d], $"Hari {d} tidak boleh HujanBadai.");
                }
                Assert.AreEqual("HujanBadai", map[11], "Hari 11 harus HujanBadai (dipindah dari Hari 12).");
                Assert.AreEqual("Cerah", map[12], "Hari 12 (Zhongqiu) harus Cerah.");
                Assert.AreEqual("HujanBadai", map[19], "Hari 19 harus HujanBadai (Event 1452).");
                Assert.AreEqual("Berawan", map[6], "Hari 6 (Kota Lama) harus Berawan.");
                Assert.AreEqual("Cerah", map[15], "Hari 15 (Festival) harus Cerah.");
                Assert.AreEqual("Cerah", map[45], "Hari 45 (Open House) harus Cerah.");
            }
        }
    }

    // =========================================================================
    // FASE 7b: EVALUATOR @kunci & ATOM BARU, RUMUS DINAMIS, MATCHER, REPEAT, ACTION
    // =========================================================================

    [Test]
    public void Phase7b_DialogueConditionEvaluator_ConfigRefAndNewAtoms()
    {
        var warnings = new List<string>();
        var cfg = BalanceConfig.CreateDefaults();
        var ctx = new DialogueConditionContext
        {
            lp = 9,
            ce = 15,
            al = 2,
            day = 8,
            activeStatuses = StatusFlag.Homesick | StatusFlag.Sick,
            config = cfg,
            warnLogger = msg => warnings.Add(msg)
        };
        ctx.npcGuanxi[104] = 35;
        ctx.npcLoneliness[103] = 40;
        ctx.completedEvents.Add(1120);

        // BVA @gate_d4_lp (9): 8 gagal, 9 lulus, 10 lulus
        ctx.lp = 8;
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("LP >= @gate_d4_lp", ctx));
        ctx.lp = 9;
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("LP >= @gate_d4_lp", ctx));
        ctx.lp = 10;
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("LP >= @gate_d4_lp", ctx));

        // DAY > @admin_deadline_day (7)
        ctx.day = 7;
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("DAY > @admin_deadline_day", ctx));
        ctx.day = 8;
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("DAY > @admin_deadline_day", ctx));

        // Atom baru: GX:, LN:, AL, STATUS:, DONE:
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("GX:104 >= @companion_min_guanxi", ctx));
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("GX:104 >= 36", ctx));
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("LN:103 >= @ln_stop_invite", ctx));
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("AL >= 2 && DAY == 8", ctx));
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("STATUS:Homesick && STATUS:Sick && !STATUS:Burnout", ctx));
        Assert.IsTrue(DialogueConditionEvaluator.Evaluate("DONE:1120 && !DONE:1110", ctx));

        // Kunci tidak ada -> wajib gagal (bahkan jika dinegasikan!) + menghasilkan warning
        warnings.Clear();
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("LP >= @kunci_tidak_ada", ctx));
        Assert.IsFalse(DialogueConditionEvaluator.Evaluate("!(LP >= @kunci_tidak_ada)", ctx));
        Assert.GreaterOrEqual(warnings.Count, 1, "Kunci @config yang hilang wajib memicu warning.");
    }

    [Test]
    public void Phase7b_BalanceConfig_GateD4LpFollowsFormulaWhenCatalogChanges()
    {
        var cfg = BalanceConfig.CreateDefaults();
        var cat = ActivityDefinition.CreateDefaultV1Catalog();

        cfg.BindActivityCatalog(cat);
        Assert.AreEqual(cfg.StartLp + 2 * cat["AK-04"].deltaLang, cfg.GateD4Lp);

        // Ubah delta_lang AK-04 menjadi 4 -> gate_d4_lp otomatis menjadi 5 + 2*4 = 13
        cat["AK-04"].deltaLang = 4;
        cfg.BindActivityCatalog(cat);
        Assert.AreEqual(13, cfg.GateD4Lp);
        Assert.IsTrue(cfg.TryGetResolvedInt("gate_d4_lp", out int resolved));
        Assert.AreEqual(13, resolved);
    }

    [Test]
    public void Phase7b_EventTriggerMatcher_And_RepeatRules()
    {
        // Trigger matcher
        Assert.IsTrue(EventTriggerMatcher.Matches(EventTriggerPoint.BLOCK_START, null, EventTriggerPoint.BLOCK_START, null));
        Assert.IsFalse(EventTriggerMatcher.Matches(EventTriggerPoint.BLOCK_START, null, EventTriggerPoint.END_OF_DAY, null));
        Assert.IsTrue(EventTriggerMatcher.Matches(EventTriggerPoint.AFTER_ACTIVITY, "UR-02:FAIL", EventTriggerPoint.AFTER_ACTIVITY, "UR-02:FAIL"));
        Assert.IsFalse(EventTriggerMatcher.Matches(EventTriggerPoint.AFTER_ACTIVITY, "UR-02:FAIL", EventTriggerPoint.AFTER_ACTIVITY, "UR-02:OK"));
        Assert.IsTrue(EventTriggerMatcher.Matches(EventTriggerPoint.AFTER_ACTIVITY, "SO-01,UR-02", EventTriggerPoint.AFTER_ACTIVITY, "UR-02:OK"));
        Assert.IsTrue(EventTriggerMatcher.Matches(EventTriggerPoint.AFTER_ACTIVITY, "UR-01", EventTriggerPoint.AFTER_ACTIVITY, "UR-01:FAIL"));
        Assert.IsTrue(EventTriggerMatcher.Matches(EventTriggerPoint.STATUS_ONSET, "Sick", EventTriggerPoint.STATUS_ONSET, "Burnout,Sick"));

        // blocked_by_status
        Assert.IsTrue(EventTriggerMatcher.IsBlockedByStatus("Burnout,Sick", StatusFlag.Sick));
        Assert.IsFalse(EventTriggerMatcher.IsBlockedByStatus("Burnout,Sick", StatusFlag.BrainFog));

        // Repeat rules
        var cfg = BalanceConfig.CreateDefaults();
        var hist = new EventHistorySnapshot();

        // FIRST_FULL_THEN_TOAST: kejadian 1 FULL, kejadian 2 TOAST
        Assert.IsTrue(EventRepeatRules.CanTrigger(1301, EventRepeatMode.FIRST_FULL_THEN_TOAST, false, EventTriggerPoint.AFTER_ACTIVITY, 0, 3, hist, cfg, out var m1));
        Assert.AreEqual(EventLogMode.FULL, m1);
        hist.Record(1301, 3, "FULL");

        Assert.IsTrue(EventRepeatRules.CanTrigger(1301, EventRepeatMode.FIRST_FULL_THEN_TOAST, false, EventTriggerPoint.AFTER_ACTIVITY, 0, 3, hist, cfg, out var m2));
        Assert.AreEqual(EventLogMode.TOAST, m2);

        // ONCE_PER_DAY + cooldown 7 hari (mis. ajakan NPC)
        Assert.IsTrue(EventRepeatRules.CanTrigger(1410, EventRepeatMode.ONCE_PER_DAY, false, EventTriggerPoint.BLOCK_START, 7, 10, hist, cfg, out _));
        hist.Record(1410, 10, "FULL");
        Assert.IsFalse(EventRepeatRules.CanTrigger(1410, EventRepeatMode.ONCE_PER_DAY, false, EventTriggerPoint.BLOCK_START, 7, 10, hist, cfg, out _));
        Assert.IsFalse(EventRepeatRules.CanTrigger(1410, EventRepeatMode.ONCE_PER_DAY, false, EventTriggerPoint.BLOCK_START, 7, 16, hist, cfg, out _));
        Assert.IsTrue(EventRepeatRules.CanTrigger(1410, EventRepeatMode.ONCE_PER_DAY, false, EventTriggerPoint.BLOCK_START, 7, 17, hist, cfg, out _));

        // ONCE_PER_ONSET: tidak ulang saat kondisi masih true; ulang lagi setelah false -> true
        Assert.IsTrue(EventRepeatRules.CanTrigger(1, EventRepeatMode.ONCE_PER_ONSET, false, EventTriggerPoint.BLOCK_START, 0, 15, hist, cfg, out _));
        hist.SetOnsetActive(1, true);
        Assert.IsFalse(EventRepeatRules.CanTrigger(1, EventRepeatMode.ONCE_PER_ONSET, false, EventTriggerPoint.BLOCK_START, 0, 16, hist, cfg, out _));
        hist.SetOnsetActive(1, false);
        Assert.IsTrue(EventRepeatRules.CanTrigger(1, EventRepeatMode.ONCE_PER_ONSET, false, EventTriggerPoint.BLOCK_START, 0, 17, hist, cfg, out _));

        // Legacy is_repeatable = 1 saat repeat_mode masih 'ONCE' -> ONCE_PER_DAY
        Assert.AreEqual(EventRepeatMode.ONCE_PER_DAY, EventTriggerMatcher.ParseRepeatMode("ONCE", legacyIsRepeatable: true));
    }

    [Test]
    public void Phase7b_EventActionParser_ParsesAllActionTypesAndConfigRefs()
    {
        string expr = "PREP_D4; SET_BG:Textures/Backgrounds/bg_minimarket_evening; BG_PROLOGUE; BG_BEDROOM; " +
                      "APPLY_ACTIVITY:SO-07:party=103,104; ADVANCE_TO:Malam; EVAL_WEEKLY; EVAL_MIDTERM; " +
                      "RUMOR_RESET:2; SET_FLAG:residence_late=1; ADD_GX:101:@admin_late_gx_penalty; " +
                      "ADD_STAT:MH:-10; FORCE_ACTIVITY_NEXT_BLOCK:UR-01:companion=101; HUD_STATUS:ADAPT:on";

        var parsed = EventActionParser.Parse(expr);
        Assert.AreEqual(14, parsed.Count);
        Assert.AreEqual(EventActionType.PrepD4, parsed[0].type);
        Assert.AreEqual(EventActionType.SetBg, parsed[1].type);
        Assert.AreEqual("Textures/Backgrounds/bg_minimarket_evening", parsed[1].arg1);
        Assert.AreEqual(EventActionType.ApplyActivity, parsed[4].type);
        Assert.AreEqual("SO-07", parsed[4].arg1);
        CollectionAssert.AreEqual(new[] { 103, 104 }, parsed[4].partyNpcIds);
        Assert.AreEqual(EventActionType.AdvanceTo, parsed[5].type);
        Assert.AreEqual("Malam", parsed[5].arg1);
        Assert.AreEqual(EventActionType.AddGx, parsed[10].type);
        Assert.AreEqual(101, parsed[10].targetNpcId);
        Assert.AreEqual("@admin_late_gx_penalty", parsed[10].arg2);
        Assert.AreEqual(EventActionType.ForceActivityNextBlock, parsed[12].type);
        Assert.AreEqual("UR-01", parsed[12].arg1);
        Assert.AreEqual(101, parsed[12].targetNpcId);
        Assert.AreEqual(EventActionType.HudStatus, parsed[13].type);
        Assert.AreEqual("ADAPT", parsed[13].arg1);
        Assert.AreEqual("on", parsed[13].arg2);

        var cfg = BalanceConfig.CreateDefaults();
        Assert.IsTrue(EventActionParser.TryResolveIntOrConfig(parsed[10].arg2, cfg, out int latePen));
        Assert.AreEqual(-5, latePen);

        var keys = EventActionParser.ExtractConfigKeys("DAY > @admin_deadline_day && LP >= @gate_d4_lp");
        CollectionAssert.AreEquivalent(new[] { "admin_deadline_day", "gate_d4_lp" }, keys);
    }

    [Test]
    public void Phase7b_EventManager_IsEnabled_NpcInitiative_And_ForceSuccessActivity()
    {
        var host = new GameObject("_Phase7bHost");
        host.SetActive(false);
        try
        {
            var em = host.AddComponent<EventManager>();
            var ctx = new EventEvaluationContext
            {
                currentDay = 10,
                currentTimeBlock = TimeBlock.Siang,
                isWorkday = true,
                config = BalanceConfig.CreateDefaults()
            };
            ctx.npcRelations[104] = (50, 2);
            ctx.npcLoneliness[104] = 45; // >= ln_stop_invite (40)

            // is_enabled = false -> wajib ditolak
            var disabledEvt = new GameEvent { eventId = 9901, minDay = 1, maxDay = 60, timeBlock = "Any", dayType = "Any", isEnabled = false };
            Assert.IsFalse(em.EvaluateConditions(disabledEvt, ctx));

            // Vinyet NPC dengan priority < 70 tetapi isNpcInitiative = false -> TIDAK diblokir Q13 (perbaikan M7)
            var vignette = new GameEvent { eventId = 9902, npcId = 104, minDay = 1, maxDay = 60, timeBlock = "Any", dayType = "Any", priority = 62, isNpcInitiative = false };
            Assert.IsTrue(em.EvaluateConditions(vignette, ctx), "Vinyet non-inisiatif tidak boleh diblokir oleh ln_stop_invite.");

            // Event inisiatif NPC (isNpcInitiative = true) -> diblokir Q13 saat loneliness >= 40
            var invite = new GameEvent { eventId = 9903, npcId = 104, minDay = 1, maxDay = 60, timeBlock = "Any", dayType = "Any", priority = 50, isNpcInitiative = true };
            Assert.IsFalse(em.EvaluateConditions(invite, ctx), "Event inisiatif NPC wajib diblokir saat loneliness >= 40.");

            // ActivityChoice.forceSuccess: UR-01 selalu berhasil meski LP rendah & tanpa pendamping >= 30
            var cfg = BalanceConfig.CreateDefaults();
            var catalog = ActivityDefinition.CreateDefaultV1Catalog();
            var state = SimState.CreateNewGame(cfg);
            state.day = 8;
            state.timeBlock = SimTimeBlock.Siang;
            state.lp = 5;
            var forced = ActivityRules.Resolve(catalog["UR-01"], state, cfg, new ActivityChoice { companionNpcId = 101, forceSuccess = true });
            Assert.IsTrue(forced.valid);
            Assert.IsTrue(forced.succeeded, "UR-01 dengan forceSuccess = true harus selalu berhasil.");
            Assert.IsTrue(forced.marksUr01Done);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(host);
        }
    }

    [Test]
    public void Phase7b_T7_DatabaseReferentialIntegrity_AllNodesChainsPrereqsAndConfigKeysExist()
    {
        using (var conn = new SQLiteConnection("Data Source=" + StreamingDbPath + ";Version=3;"))
        {
            conn.Open();
            var nodeIds = new HashSet<int>();
            var eventIds = new HashSet<int>();
            var cfg = new BalanceConfig();
            var catalog = new Dictionary<string, ActivityDefinition>(StringComparer.OrdinalIgnoreCase);

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT node_id FROM tbl_dialogue_nodes;";
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) nodeIds.Add(Convert.ToInt32(r["node_id"]));

                cmd.CommandText = "SELECT event_id FROM tbl_events;";
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) eventIds.Add(Convert.ToInt32(r["event_id"]));

                cmd.CommandText = "SELECT config_key, value FROM tbl_balance_config;";
                var dtCfg = new DataTable();
                using (var r = cmd.ExecuteReader()) dtCfg.Load(r);
                cfg.LoadFromDataTable(dtCfg);

                cmd.CommandText = "SELECT * FROM tbl_activities WHERE is_enabled = 1;";
                var dtAct = new DataTable();
                using (var r = cmd.ExecuteReader()) dtAct.Load(r);
                foreach (DataRow row in dtAct.Rows)
                {
                    var def = ActivityDefinition.FromDataRow(row);
                    catalog[def.activityCode] = def;
                }
                cfg.BindActivityCatalog(catalog);

                // Cek setiap baris tbl_events: start_node_id, prereq_event_id, chain_after, dan @kunci
                cmd.CommandText = "SELECT event_id, start_node_id, prereq_event_id, chain_after, condition_expr, on_start_action, on_complete_action FROM tbl_events;";
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int eid = Convert.ToInt32(r["event_id"]);
                        int startNode = r["start_node_id"] != DBNull.Value ? Convert.ToInt32(r["start_node_id"]) : 0;
                        Assert.IsTrue(startNode > 0 && nodeIds.Contains(startNode),
                            $"[T7] Event {eid} menunjuk start_node_id {startNode} yang tidak ada di tbl_dialogue_nodes.");

                        if (r["prereq_event_id"] != DBNull.Value && Convert.ToInt32(r["prereq_event_id"]) > 0)
                        {
                            int pre = Convert.ToInt32(r["prereq_event_id"]);
                            Assert.IsTrue(eventIds.Contains(pre),
                                $"[T7] Event {eid} menunjuk prereq_event_id {pre} yang tidak ada di tbl_events.");
                        }

                        if (r["chain_after"] != DBNull.Value && Convert.ToInt32(r["chain_after"]) > 0)
                        {
                            int chain = Convert.ToInt32(r["chain_after"]);
                            Assert.IsTrue(eventIds.Contains(chain),
                                $"[T7] Event {eid} menunjuk chain_after {chain} yang tidak ada di tbl_events.");
                        }

                        foreach (string col in new[] { "condition_expr", "on_start_action", "on_complete_action" })
                        {
                            string raw = r[col] != DBNull.Value ? r[col].ToString() : "";
                            foreach (string key in EventActionParser.ExtractConfigKeys(raw))
                            {
                                Assert.IsTrue(cfg.TryGetResolvedInt(key, out _),
                                    $"[T7] Event {eid} kolom {col} mereferensikan '@{key}' yang tidak ada di tbl_balance_config.");
                            }
                        }
                    }
                }

                // Cek setiap @kunci di tbl_dialogue_nodes & tbl_dialogue_options
                foreach (string q in new[] {
                    "SELECT condition_expr FROM tbl_dialogue_nodes WHERE condition_expr LIKE '%@%';",
                    "SELECT condition_expr FROM tbl_dialogue_options WHERE condition_expr LIKE '%@%';"
                })
                {
                    cmd.CommandText = q;
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string expr = r[0]?.ToString() ?? "";
                            foreach (string key in EventActionParser.ExtractConfigKeys(expr))
                            {
                                Assert.IsTrue(cfg.TryGetResolvedInt(key, out _),
                                    $"[T7] Ekspresi '{expr}' mereferensikan '@{key}' yang tidak ada di tbl_balance_config.");
                            }
                        }
                    }
                }
            }
        }
    }

    // =========================================================================
    // FASE 7c: DETERMINISME (T5, CUACA, SAPAAN PAGI, DIALOG KASUAL)
    // =========================================================================

    [Test]
    public void Phase7c_T5_Determinism_SameArchetypeTwice_IdenticalDailyOutput()
    {
        var cfg = BalanceConfig.CreateDefaults();
        var catalog = ActivityDefinition.CreateDefaultV1Catalog();
        cfg.BindActivityCatalog(catalog);

        foreach (SurveyArchetype arc in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var run1 = HeadlessSimulationRunner.Run60Days(arc, catalog, cfg, 60);
            var run2 = HeadlessSimulationRunner.Run60Days(arc, catalog, cfg, 60);

            Assert.AreEqual(run1.dailyRecords.Count, run2.dailyRecords.Count, $"[{arc}] Jumlah hari berbeda.");
            for (int i = 0; i < run1.dailyRecords.Count; i++)
            {
                var a = run1.dailyRecords[i];
                var b = run2.dailyRecords[i];
                Assert.AreEqual(a.day, b.day);
                Assert.AreEqual(a.ph, b.ph, $"[{arc}] Hari {a.day} PH tidak deterministik.");
                Assert.AreEqual(a.mh, b.mh, $"[{arc}] Hari {a.day} MH tidak deterministik.");
                Assert.AreEqual(a.lp, b.lp, $"[{arc}] Hari {a.day} LP tidak deterministik.");
                Assert.AreEqual(a.ce, b.ce, $"[{arc}] Hari {a.day} CE tidak deterministik.");
                Assert.AreEqual(a.at, b.at, $"[{arc}] Hari {a.day} AT tidak deterministik.");
                Assert.AreEqual(a.ap, b.ap, $"[{arc}] Hari {a.day} AP tidak deterministik.");
                Assert.AreEqual(a.avgGuanxi, b.avgGuanxi, 1e-4f, $"[{arc}] Hari {a.day} AvgGX tidak deterministik.");
                Assert.AreEqual(a.maxLoneliness, b.maxLoneliness, $"[{arc}] Hari {a.day} MaxLN tidak deterministik.");
                Assert.AreEqual(a.activeStatuses, b.activeStatuses, $"[{arc}] Hari {a.day} status tidak deterministik.");
                Assert.AreEqual(a.actionsSummary, b.actionsSummary, $"[{arc}] Hari {a.day} urutan aksi tidak deterministik.");
            }
        }
    }

    [Test]
    public void Phase7c_WeatherSystem_MorningGreeting_And_CasualDialogue_AreDeterministic()
    {
        // 1. WeatherSystem: deterministik untuk hari 1..60, fallback Cerah + warning di luar rentang
        var cal = WeatherSystem.CreateDefaultCalendar();
        var warnings = new List<string>();
        Assert.AreEqual(WeatherState.Berawan, WeatherSystem.GetWeatherForDay(6, cal, warnings.Add));
        Assert.AreEqual(WeatherState.HujanBadai, WeatherSystem.GetWeatherForDay(11, cal, warnings.Add));
        Assert.AreEqual(WeatherState.Cerah, WeatherSystem.GetWeatherForDay(12, cal, warnings.Add));
        Assert.AreEqual(WeatherState.Cerah, WeatherSystem.GetWeatherForDay(15, cal, warnings.Add));
        Assert.AreEqual(0, warnings.Count);

        Assert.AreEqual(WeatherState.Cerah, WeatherSystem.GetWeatherForDay(61, cal, warnings.Add));
        Assert.AreEqual(1, warnings.Count, "Hari di luar tabel cuaca harus memberi warning.");

        // 2. MorningGreetingManager: Guanxi tertinggi menang; seri -> npc_id terkecil
        var candidates = new List<NPCRelationData>
        {
            new NPCRelationData { npcId = 104, npcName = "Edelweiss", guanxiScore = 80 },
            new NPCRelationData { npcId = 102, npcName = "Li Haoran", guanxiScore = 80 },
            new NPCRelationData { npcId = 103, npcName = "Yang Mei",  guanxiScore = 75 }
        };
        var picked = MorningGreetingManager.SelectDeterministicNpc(candidates);
        Assert.AreEqual(102, picked.npcId, "Saat Guanxi seri (80 vs 80), npc_id terkecil (102) wajib terpilih.");

        // Rotasi baris sapaan: (currentDay - 1) mod count
        Assert.AreEqual(0, MorningGreetingManager.SelectDeterministicGreetingIndex(1, 3));
        Assert.AreEqual(1, MorningGreetingManager.SelectDeterministicGreetingIndex(2, 3));
        Assert.AreEqual(2, MorningGreetingManager.SelectDeterministicGreetingIndex(3, 3));
        Assert.AreEqual(0, MorningGreetingManager.SelectDeterministicGreetingIndex(4, 3));

        // 3. RelationshipProgressionManager: (currentDay + npcId) mod count
        Assert.AreEqual((5 + 104) % 4, RelationshipProgressionManager.SelectDeterministicCasualIndex(5, 104, 4));
        Assert.AreEqual((6 + 104) % 4, RelationshipProgressionManager.SelectDeterministicCasualIndex(6, 104, 4));
    }

    private static HashSet<string> GetColumnNames(SQLiteCommand cmd, string tableName)
    {
        var cols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        cmd.CommandText = $"PRAGMA table_info({tableName});";
        using (var r = cmd.ExecuteReader())
        {
            while (r.Read()) cols.Add(r["name"].ToString());
        }
        return cols;
    }
}
#endif
