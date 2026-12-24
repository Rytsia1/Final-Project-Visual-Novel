#if UNITY_EDITOR
using System;
using System.Data.SQLite;
using System.IO;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// EditMode test untuk DatabaseManager.RefreshFromTemplate(): saat template di StreamingAssets
/// berubah, konten DB runtime harus mengikuti template sementara data pemain (slot save &
/// telemetry) bertahan. Bekerja pada salinan di folder temp; DB project tidak pernah ditulis.
/// </summary>
[TestFixture]
public class DatabaseRefreshTests
{
    private string _dir;

    [SetUp]
    public void CreateTempDir()
    {
        _dir = Path.Combine(Path.GetTempPath(), "db_refresh_test_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
    }

    [TearDown]
    public void DeleteTempDir()
    {
        SQLiteConnection.ClearAllPools();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        try { Directory.Delete(_dir, true); } catch (IOException) { }
    }

    private static void Exec(string dbPath, string sql)
    {
        using (var conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
        }
    }

    private static object Scalar(string dbPath, string sql)
    {
        using (var conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                return cmd.ExecuteScalar();
            }
        }
    }

    [Test]
    public void RefreshFromTemplate_ReplacesContent_KeepsSavesAndTelemetry()
    {
        string template = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        string runtime = Path.Combine(_dir, "game_database.db");
        File.Copy(template, runtime);

        // DB runtime "lama": konten basi (node pembuka prolog hilang), sesi berjalan di hari 12,
        // dan satu slot save + satu log telemetry milik pemain.
        Exec(runtime,
            "DELETE FROM tbl_dialogue_nodes WHERE node_id = 9001;" +
            "UPDATE tbl_player_profile SET current_day = 12;" +
            "DELETE FROM tbl_save_metadata;" +
            "INSERT INTO tbl_save_metadata (slot_id, slot_title, current_day, time_block, ph_snapshot, mh_snapshot) " +
            "VALUES (3, 'Slot Pemain', 12, 'Siang', 70, 60);" +
            "INSERT INTO tbl_telemetry_logs (player_id, in_game_day, time_block, event_type, details) " +
            "VALUES (1, 12, 'Siang', 'TEST', 'baris uji');");

        Assert.IsTrue(DatabaseManager.RefreshFromTemplate(template, runtime));

        Assert.AreEqual(1L, Scalar(runtime, "SELECT COUNT(*) FROM tbl_dialogue_nodes WHERE node_id = 9001;"),
            "Konten harus mengikuti template.");
        Assert.AreEqual(1L, Scalar(runtime, "SELECT current_day FROM tbl_player_profile WHERE player_id = 1;"),
            "State sesi berjalan kembali ke baseline template.");
        Assert.AreEqual("Slot Pemain", Scalar(runtime, "SELECT slot_title FROM tbl_save_metadata WHERE slot_id = 3;"),
            "Slot save pemain harus bertahan.");
        Assert.AreEqual(1L, Scalar(runtime, "SELECT COUNT(*) FROM tbl_save_metadata;"),
            "Slot bawaan template tidak boleh muncul kembali di samping slot pemain.");
        Assert.AreEqual(1L, Scalar(runtime, "SELECT COUNT(*) FROM tbl_telemetry_logs WHERE event_type = 'TEST';"),
            "Log telemetry harus bertahan.");
        Assert.IsTrue(File.Exists(runtime + ".bak"), "DB lama disimpan sebagai cadangan.");
    }

    [Test]
    public void ResetSessionFromTemplate_RestoresBaseline_KeepsSaveSlots()
    {
        string template = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        string runtime = Path.Combine(_dir, "game_database.db");
        File.Copy(template, runtime);

        // Sesi lama yang sudah jauh berjalan, plus satu slot save milik pemain.
        Exec(runtime,
            "UPDATE tbl_player_profile SET current_day = 12, current_weather = 'HujanBadai';" +
            "UPDATE tbl_player_stats SET physical_health = 3, is_burned_out = 1;" +
            "UPDATE tbl_npc_relations SET guanxi_score = 99;" +
            "UPDATE tbl_events SET is_completed = 1;" +
            "UPDATE tbl_character_events SET is_unlocked = 1, is_completed = 1;" +
            "INSERT OR REPLACE INTO tbl_story_flags (flag_name, flag_value, unlocked_day, description) VALUES ('flag_uji', 1, 12, 'uji');" +
            "INSERT OR REPLACE INTO tbl_save_metadata (slot_id, slot_title, current_day, time_block, ph_snapshot, mh_snapshot) " +
            "VALUES (3, 'Slot Pemain', 12, 'Siang', 70, 60);");

        DatabaseManager.ResetSessionFromTemplate(template, runtime);

        Assert.AreEqual(1L, Scalar(runtime, "SELECT current_day FROM tbl_player_profile WHERE player_id = 1;"));
        Assert.AreEqual(0L, Scalar(runtime, "SELECT is_burned_out FROM tbl_player_stats WHERE player_id = 1;"),
            "Status burnout tidak boleh terbawa ke permainan baru.");
        Assert.AreEqual(0L, Scalar(runtime, "SELECT COUNT(*) FROM tbl_npc_relations WHERE guanxi_score = 99;"));
        Assert.AreEqual(0L, Scalar(runtime, "SELECT COUNT(*) FROM tbl_events WHERE is_completed = 1;"));
        Assert.AreEqual(0L, Scalar(runtime, "SELECT COUNT(*) FROM tbl_character_events WHERE is_unlocked = 1 OR is_completed = 1;"),
            "Milestone karakter tidak boleh terbawa ke permainan baru.");
        Assert.AreEqual(0L, Scalar(runtime, "SELECT COUNT(*) FROM tbl_story_flags WHERE flag_name = 'flag_uji';"));
        Assert.AreEqual("Slot Pemain", Scalar(runtime, "SELECT slot_title FROM tbl_save_metadata WHERE slot_id = 3;"),
            "New Game tidak boleh menyentuh slot save.");
    }

    [Test]
    public void RefreshFromTemplate_WhenTemplateMissing_RestoresOldDatabase()
    {
        string template = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        string runtime = Path.Combine(_dir, "game_database.db");
        File.Copy(template, runtime);
        Exec(runtime, "UPDATE tbl_player_profile SET current_day = 12;");

        UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // kegagalan ini memang di-log sebagai error
        Assert.IsFalse(DatabaseManager.RefreshFromTemplate(Path.Combine(_dir, "tidak_ada.db"), runtime));

        Assert.AreEqual(12L, Scalar(runtime, "SELECT current_day FROM tbl_player_profile WHERE player_id = 1;"),
            "Jika penyegaran gagal, DB lama harus kembali utuh.");
    }

    [Test]
    public void LegacyCharacterMilestones_AreDisabled()
    {
        string template = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        Assert.AreEqual(5L, Scalar(template, "SELECT COUNT(*) FROM tbl_character_events;"));
        Assert.AreEqual(0L, Scalar(template, "SELECT COUNT(*) FROM tbl_character_events WHERE is_enabled = 1;"),
            "Milestone lama digantikan arc EA/YM/LH/XB.");
        Assert.AreEqual(2L, Scalar(template, "SELECT COUNT(*) FROM tbl_events WHERE event_id IN (1002, 1003) AND is_enabled = 1;"),
            "Event yang berbagi node 7201/7301 tetap aktif.");
    }

    [Test]
    public void ApplySaveSchema_LegacyColumns_FoldedThenDropped_Idempotent()
    {
        // Fase B: kolom ganda lama dilipat ke kolom yang dibaca runtime (hanya bila kolom itu kosong), lalu dibuang.
        string db = Path.Combine(_dir, "legacy.db");
        Exec(db, @"
            CREATE TABLE tbl_events (event_id INTEGER PRIMARY KEY, event_title TEXT, time_block TEXT, time_slot TEXT,
                req_flag_name TEXT, required_flag_key TEXT, min_day INTEGER, day_trigger INTEGER);
            INSERT INTO tbl_events VALUES (1, 'A', NULL, 'Morning', '', 'flag_x', 3, 9);
            CREATE TABLE tbl_dialogue_options (option_id INTEGER PRIMARY KEY, delta_ph INTEGER, effect_physical INTEGER,
                stat_cost_ph INTEGER, delta_mh INTEGER, effect_mental INTEGER, target_npc_id INTEGER, stat_gain_guanxi_npc_id INTEGER);
            INSERT INTO tbl_dialogue_options VALUES (1, NULL, NULL, 7, 4, 99, 0, 103);
            CREATE TABLE tbl_save_game_events (slot_id INTEGER NOT NULL, source_table TEXT NOT NULL DEFAULT 'tbl_events',
                event_id INTEGER NOT NULL, is_completed INTEGER DEFAULT 0, PRIMARY KEY (slot_id, source_table, event_id));
            INSERT INTO tbl_save_game_events VALUES (1, 'tbl_events', 1, 1), (1, 'tbl_game_events', 1, 1);");

        DatabaseManager.ApplySaveSchemaTo(db);
        DatabaseManager.ApplySaveSchemaTo(db); // kedua kali tanpa error

        Assert.AreEqual(0L, Scalar(db, "SELECT COUNT(*) FROM pragma_table_info('tbl_events') WHERE name IN ('time_slot','required_flag_key','day_trigger');"));
        Assert.AreEqual(0L, Scalar(db, "SELECT COUNT(*) FROM pragma_table_info('tbl_dialogue_options') WHERE name IN ('effect_physical','stat_cost_ph','effect_mental','stat_gain_guanxi_npc_id');"));
        Assert.AreEqual("Pagi", Scalar(db, "SELECT time_block FROM tbl_events;"), "time_block NULL -> fallback time_slot diterjemahkan.");
        Assert.AreEqual("flag_x", Scalar(db, "SELECT req_flag_name FROM tbl_events;"), "req_flag_name kosong -> fallback required_flag_key.");
        Assert.AreEqual(3L, Scalar(db, "SELECT min_day FROM tbl_events;"), "min_day terisi -> day_trigger diabaikan seperti runtime lama.");
        Assert.AreEqual(-7L, Scalar(db, "SELECT delta_ph FROM tbl_dialogue_options;"), "delta_ph NULL -> -stat_cost_ph.");
        Assert.AreEqual(4L, Scalar(db, "SELECT delta_mh FROM tbl_dialogue_options;"), "delta_mh terisi -> effect_mental diabaikan.");
        Assert.AreEqual(103L, Scalar(db, "SELECT target_npc_id FROM tbl_dialogue_options;"));
        Assert.AreEqual(0L, Scalar(db, "SELECT COUNT(*) FROM tbl_save_game_events WHERE source_table = 'tbl_game_events';"));
        Assert.AreEqual(1L, Scalar(db, "SELECT COUNT(*) FROM tbl_save_game_events WHERE source_table = 'tbl_events';"));
    }
}
#endif
