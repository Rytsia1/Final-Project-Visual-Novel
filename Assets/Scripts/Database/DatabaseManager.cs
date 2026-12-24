using System;
using System.Collections.Generic;
using System.IO;
using System.Data;
using System.Data.SQLite;
using UnityEngine;

public class DatabaseManager : MonoBehaviour
{
    private static DatabaseManager _instance;
    public static DatabaseManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<DatabaseManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("[DatabaseManager]");
                    if (!Application.isPlaying) go.hideFlags = HideFlags.HideAndDontSave;
                    _instance = go.AddComponent<DatabaseManager>();
                }
                if (_instance != null && string.IsNullOrEmpty(_instance.dbPath))
                {
                    _instance.InitializeDatabase();
                }
            }
            return _instance;
        }
        private set { _instance = value; }
    }

    private const string dbFileName = "game_database.db";
    private string dbPath;

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this; // tanpa DontDestroyOnLoad: lihat GameManager.Awake
            InitializeDatabase();
        }
        else if (_instance != this)
        {
            // Hanya komponen ini, bukan GameObject-nya: objek yang sama bisa memuat
            // komponen lain (mis. MainMenuController di scene Main Menu).
            Destroy(this);
        }
    }

    internal void InitializeDatabase()
    {
        dbPath = Path.Combine(Application.persistentDataPath, dbFileName);
        string sourcePath = Path.Combine(Application.streamingAssetsPath, dbFileName);
        string stampPath = dbPath + ".template";

        // Sidik jari template yang terakhir disalin. DB runtime hanyalah salinan, jadi tanpa
        // pembanding ini perubahan konten di StreamingAssets (dialog/event baru) tidak pernah
        // sampai ke DB yang sudah pernah disalin sampai "Reset Local Database" dijalankan manual.
        string templateHash = null;
        try
        {
            if (File.Exists(sourcePath)) templateHash = ComputeFileHash(sourcePath);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("<color=orange>[DatabaseManager]</color> Template tidak bisa dibaca; DB runtime dipakai apa adanya: " + ex.Message);
        }

        if (!File.Exists(dbPath))
        {
            if (File.Exists(sourcePath))
            {
                File.Copy(sourcePath, dbPath);
                if (templateHash != null) File.WriteAllText(stampPath, templateHash);
                Debug.Log("<color=green>[DatabaseManager]</color> Database disalin ke: " + dbPath);
            }
            else
            {
                Debug.LogError("<color=red>[DatabaseManager]</color> Database tidak ditemukan di StreamingAssets!");
            }
        }
        else if (templateHash != null && (!File.Exists(stampPath) || File.ReadAllText(stampPath) != templateHash))
        {
            // Gagal = DB lama tetap dipakai dan dicoba lagi pada start berikutnya (stamp tidak ditulis).
            if (RefreshFromTemplate(sourcePath, dbPath)) File.WriteAllText(stampPath, templateHash);
        }
        else
        {
            Debug.Log("<color=cyan>[DatabaseManager]</color> Database aktif: " + dbPath);
        }

        EnsureSaveSchema();
    }

    // =========================================================================
    // PENYEGARAN KONTEN: template baru -> DB runtime, data pemain dipertahankan
    // =========================================================================

    // Data pemain yang dibawa ke DB baru: slot save dan log telemetry (data eksperimen
    // balancing). Semua tabel lain dianggap konten atau state sesi berjalan milik template.
    private static readonly string[] PreservedTables =
    {
        "tbl_save_metadata", "tbl_save_player_stats", "tbl_save_npc_relations", "tbl_save_story_flags",
        "tbl_save_game_flags", "tbl_save_game_events", "tbl_save_character_events", "tbl_save_promises",
        "tbl_save_event_log",
        "tbl_telemetry_logs", "tbl_telemetry_snapshots"
    };

    private static readonly string[] DbFileSuffixes = { "", "-wal", "-shm" };

    private static string ComputeFileHash(string path)
    {
        using (var md5 = System.Security.Cryptography.MD5.Create())
        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
            return BitConverter.ToString(md5.ComputeHash(stream));
        }
    }

    private static void DeleteDatabaseFiles(string path)
    {
        foreach (string suffix in DbFileSuffixes) File.Delete(path + suffix);
    }

    internal static void MoveDatabaseFiles(string from, string to)
    {
        DeleteDatabaseFiles(to);
        foreach (string suffix in DbFileSuffixes)
        {
            if (File.Exists(from + suffix)) File.Move(from + suffix, to + suffix);
        }
    }

    /// <summary>
    /// Mengganti DB runtime dengan salinan template terbaru, lalu menyalin kembali
    /// <see cref="PreservedTables"/> dari DB lama. DB lama disimpan sebagai "*.bak" (satu generasi).
    /// Jika gagal di tengah jalan, DB lama dikembalikan sehingga tidak ada data pemain yang hilang.
    /// ponytail: state sesi berjalan yang belum disimpan ke slot (hari/stat/relasi live) ikut
    /// kembali ke baseline template. Pisahkan DB save dari DB konten bila itu tidak bisa diterima.
    /// </summary>
    public static bool RefreshFromTemplate(string templatePath, string runtimeDbPath)
    {
        string backupPath = runtimeDbPath + ".bak";
        try
        {
            MoveDatabaseFiles(runtimeDbPath, backupPath);
            File.Copy(templatePath, runtimeDbPath);
            ApplySaveSchemaTo(runtimeDbPath);
            CopyTables(backupPath, runtimeDbPath, PreservedTables);

            Debug.Log("<color=green>[DatabaseManager]</color> Konten database diperbarui dari template; slot save & telemetry dipertahankan. Cadangan: " + backupPath);
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError("<color=red>[DatabaseManager]</color> Gagal memperbarui konten database, DB lama dipertahankan: " + ex.Message);
            try
            {
                SQLiteConnection.ClearAllPools();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                if (File.Exists(backupPath))
                {
                    DeleteDatabaseFiles(runtimeDbPath);
                    MoveDatabaseFiles(backupPath, runtimeDbPath);
                }
            }
            catch (Exception restoreEx)
            {
                Debug.LogError("<color=red>[DatabaseManager]</color> DB lama tidak bisa dikembalikan otomatis; salinannya ada di " + backupPath + " (" + restoreEx.Message + ")");
            }
            return false;
        }
    }

    // State sesi berjalan (bukan konten dialog, bukan slot save). Saat New Game seluruhnya disalin
    // ulang dari template, sehingga baseline selalu sama dengan seed dan tidak ada yang terlewat.
    private static readonly string[] SessionTables =
    {
        "tbl_player_profile", "tbl_player_stats", "tbl_npc_relations", "tbl_story_flags",
        "tbl_game_flags", "tbl_events", "tbl_character_events", "tbl_promises",
        "tbl_event_log"
    };

    /// <summary>Mengembalikan state sesi DB runtime ke baseline template (dipakai New Game).</summary>
    public void ResetSessionFromTemplate()
    {
        ResetSessionFromTemplate(Path.Combine(Application.streamingAssetsPath, dbFileName), dbPath);
    }

    public static void ResetSessionFromTemplate(string templatePath, string runtimeDbPath)
    {
        if (!File.Exists(templatePath)) throw new FileNotFoundException("Template database tidak ditemukan.", templatePath);
        CopyTables(templatePath, runtimeDbPath, SessionTables);
    }

    /// <summary>
    /// Mengganti isi <paramref name="tables"/> di <paramref name="toDbPath"/> dengan isi tabel yang
    /// sama dari <paramref name="fromDbPath"/>, dalam satu transaksi.
    /// </summary>
    private static void CopyTables(string fromDbPath, string toDbPath, string[] tables)
    {
        using (var conn = new SQLiteConnection("Data Source=" + toDbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "ATTACH DATABASE '" + fromDbPath.Replace("'", "''") + "' AS src;";
                cmd.ExecuteNonQuery();

                using (var tx = conn.BeginTransaction())
                {
                    cmd.Transaction = tx;
                    foreach (string table in tables)
                    {
                        // Hanya kolom yang ada di kedua sisi, berdasarkan nama: urutan/kolom tabel
                        // bisa berbeda antara kedua DB. Tabel yang tidak ada di salah satu sisi dilewati.
                        List<string> srcCols = GetColumns(cmd, "src", table);
                        List<string> cols = GetColumns(cmd, "main", table).FindAll(srcCols.Contains);
                        if (cols.Count == 0) continue;

                        string list = string.Join(", ", cols);
                        // Kosongkan dulu supaya hasilnya persis isi sumber, bukan gabungan keduanya.
                        cmd.CommandText = $"DELETE FROM main.{table}; INSERT INTO main.{table} ({list}) SELECT {list} FROM src.{table};";
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }

                cmd.Transaction = null;
                cmd.CommandText = "DETACH DATABASE src;";
                cmd.ExecuteNonQuery();
            }
        }
    }

    private static List<string> GetColumns(SQLiteCommand cmd, string schema, string table)
    {
        var cols = new List<string>();
        cmd.CommandText = $"PRAGMA {schema}.table_info({table});";
        using (IDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read()) cols.Add(reader["name"].ToString());
        }
        return cols;
    }

    // =========================================================================
    // MIGRASI SKEMA SAVE/LOAD (Idempoten)
    // =========================================================================
    /// <summary>
    /// Memastikan seluruh tabel dan kolom yang dibutuhkan sistem Save/Load tersedia.
    /// Aman dipanggil berulang kali: CREATE TABLE IF NOT EXISTS untuk tabel baru dan
    /// ALTER TABLE ADD COLUMN di dalam try/catch untuk kolom yang mungkin sudah ada.
    /// </summary>
    private void EnsureSaveSchema()
    {
        try
        {
            ApplySaveSchemaTo(dbPath);
        }
        catch (Exception ex)
        {
            Debug.LogError("<color=red>[DatabaseManager]</color> Gagal memastikan skema Save/Load: " + ex.Message);
        }
    }

    // Seluruh DDL skema Save/Load dikumpulkan di satu tempat agar jalur runtime dan
    // jalur Editor (StreamingAssets) selalu menerapkan definisi yang identik.
    private static readonly string[] SaveSchemaTables = new string[]
    {
        @"CREATE TABLE IF NOT EXISTS tbl_save_metadata (
            slot_id INTEGER PRIMARY KEY,
            slot_title TEXT NOT NULL,
            saved_at DATETIME DEFAULT CURRENT_TIMESTAMP,
            current_day INTEGER NOT NULL,
            time_block TEXT NOT NULL,
            ph_snapshot INTEGER NOT NULL,
            mh_snapshot INTEGER NOT NULL
        );",
        @"CREATE TABLE IF NOT EXISTS tbl_save_player_stats (
            slot_id INTEGER PRIMARY KEY,
            physical_health INTEGER NOT NULL,
            mental_health INTEGER NOT NULL,
            language_proficiency INTEGER NOT NULL,
            cultural_etiquette INTEGER NOT NULL,
            academic_theoretical INTEGER NOT NULL,
            academic_practical INTEGER NOT NULL,
            is_burned_out INTEGER DEFAULT 0
        );",
        @"CREATE TABLE IF NOT EXISTS tbl_save_npc_relations (
            slot_id INTEGER NOT NULL,
            npc_id INTEGER NOT NULL,
            guanxi_score INTEGER NOT NULL,
            loneliness_meter INTEGER NOT NULL,
            rumor_contribution INTEGER NOT NULL,
            affection_state INTEGER NOT NULL,
            PRIMARY KEY (slot_id, npc_id)
        );",
        @"CREATE TABLE IF NOT EXISTS tbl_save_story_flags (
            slot_id INTEGER NOT NULL,
            flag_name TEXT NOT NULL,
            flag_value INTEGER DEFAULT 1,
            unlocked_day INTEGER DEFAULT 1,
            description TEXT,
            PRIMARY KEY (slot_id, flag_name)
        );",
        @"CREATE TABLE IF NOT EXISTS tbl_save_game_flags (
            slot_id INTEGER NOT NULL,
            flag_name TEXT NOT NULL,
            flag_value INTEGER DEFAULT 1,
            PRIMARY KEY (slot_id, flag_name)
        );",
        @"CREATE TABLE IF NOT EXISTS tbl_save_game_events (
            slot_id INTEGER NOT NULL,
            event_id INTEGER NOT NULL,
            is_completed INTEGER DEFAULT 0,
            PRIMARY KEY (slot_id, event_id)
        );",
        // Baru: snapshot status milestone karakter (is_unlocked & is_completed)
        @"CREATE TABLE IF NOT EXISTS tbl_save_character_events (
            slot_id INTEGER NOT NULL,
            event_id INTEGER NOT NULL,
            is_unlocked INTEGER DEFAULT 0,
            is_completed INTEGER DEFAULT 0,
            PRIMARY KEY (slot_id, event_id)
        );",
        // Katalog aktivitas berbasis data survei
        @"CREATE TABLE IF NOT EXISTS tbl_activities (
            activity_code TEXT PRIMARY KEY,
            activity_name TEXT NOT NULL,
            category TEXT NOT NULL,
            allowed_blocks TEXT NOT NULL,
            day_type TEXT DEFAULT 'Any',
            slots_used INTEGER DEFAULT 1,
            ends_day INTEGER DEFAULT 0,
            delta_ph INTEGER DEFAULT 0,
            delta_mh INTEGER DEFAULT 0,
            delta_lang INTEGER DEFAULT 0,
            delta_etiq INTEGER DEFAULT 0,
            delta_theory INTEGER DEFAULT 0,
            delta_practice INTEGER DEFAULT 0,
            acad_choice INTEGER DEFAULT 0,
            delta_guanxi INTEGER DEFAULT 0,
            guanxi_target TEXT DEFAULT 'none',
            loneliness_reduction INTEGER DEFAULT 0,
            req_min_lang INTEGER DEFAULT 0,
            req_min_etiq INTEGER DEFAULT 0,
            req_min_app INTEGER DEFAULT 0,
            req_alt TEXT DEFAULT NULL,
            req_status TEXT DEFAULT NULL,
            req_item TEXT DEFAULT NULL,
            fail_delta_ph INTEGER DEFAULT 0,
            fail_delta_mh INTEGER DEFAULT 0,
            fail_event_code TEXT DEFAULT NULL,
            daily_limit INTEGER DEFAULT 0,
            locked_slot_rule TEXT DEFAULT NULL,
            is_social INTEGER DEFAULT 0,
            is_survey_derived INTEGER DEFAULT 1,
            survey_ref TEXT,
            description TEXT,
            sort_order INTEGER DEFAULT 100,
            is_enabled INTEGER DEFAULT 1
        );",
        // Konfigurasi parameter balancing & rumus turunan survei
        @"CREATE TABLE IF NOT EXISTS tbl_balance_config (
            config_key TEXT PRIMARY KEY,
            value REAL NOT NULL,
            source TEXT,
            notes TEXT
        );",
        // Janji pengganti waktu (Q11 DECLINE_SOFT_PROMISE)
        @"CREATE TABLE IF NOT EXISTS tbl_promises (
            promise_id INTEGER PRIMARY KEY AUTOINCREMENT,
            player_id INTEGER NOT NULL,
            npc_id INTEGER NOT NULL,
            created_day INTEGER NOT NULL,
            deadline_day INTEGER NOT NULL,
            status INTEGER DEFAULT 0
        );",
        @"CREATE TABLE IF NOT EXISTS tbl_save_promises (
            slot_id INTEGER NOT NULL,
            npc_id INTEGER NOT NULL,
            created_day INTEGER NOT NULL,
            deadline_day INTEGER NOT NULL,
            status INTEGER DEFAULT 0
        );",
        // Riwayat pemicu event terkondisi persisten (Fase 7a)
        @"CREATE TABLE IF NOT EXISTS tbl_event_log (
            log_id INTEGER PRIMARY KEY AUTOINCREMENT,
            event_id INTEGER NOT NULL,
            day INTEGER NOT NULL,
            time_block TEXT NOT NULL,
            trigger_point TEXT NOT NULL,
            mode_played TEXT NOT NULL,
            start_node_id INTEGER
        );",
        @"CREATE TABLE IF NOT EXISTS tbl_save_event_log (
            slot_id INTEGER NOT NULL,
            event_id INTEGER NOT NULL,
            day INTEGER NOT NULL,
            time_block TEXT NOT NULL,
            trigger_point TEXT NOT NULL,
            mode_played TEXT NOT NULL,
            start_node_id INTEGER
        );",
        // Kalender cuaca tetap 60 hari deterministik (Fase 7a / 7c)
        @"CREATE TABLE IF NOT EXISTS tbl_weather_calendar (
            day INTEGER PRIMARY KEY,
            weather TEXT NOT NULL
        );",
        // Kalender hari kerja/libur nasional/masuk pengganti 60 hari (ev144x_tiaoxiu)
        @"CREATE TABLE IF NOT EXISTS tbl_calendar_days (
            day INTEGER PRIMARY KEY,
            date TEXT NOT NULL,
            weekday TEXT NOT NULL,
            is_workday INTEGER NOT NULL,
            day_kind TEXT NOT NULL,
            note TEXT
        );",
        // Kehadiran NPC (pulang kampung / AWAY) selama libur (ev145x_libur_nasional)
        @"CREATE TABLE IF NOT EXISTS tbl_npc_presence (
            npc_id INTEGER NOT NULL,
            day_from INTEGER NOT NULL,
            day_to INTEGER NOT NULL,
            state TEXT NOT NULL,
            note TEXT,
            PRIMARY KEY (npc_id, day_from)
        );"
    };

    // Pasangan "nama tabel" -> "definisi kolom" yang ditambahkan secara idempoten.
    private static readonly string[,] SaveSchemaColumns = new string[,]
    {
        // Tabel live: agar state bertahan pada cold boot & transisi scene, bukan hanya di slot save.
        { "tbl_player_stats",       "is_burned_out INTEGER DEFAULT 0" },
        { "tbl_player_stats",       "app_literacy INTEGER DEFAULT 0" },
        { "tbl_player_profile",     "current_weather TEXT DEFAULT 'Cerah'" },
        { "tbl_player_profile",     "greeting_triggered_today INTEGER DEFAULT 0" },
        { "tbl_player_profile",     "snack_stock INTEGER DEFAULT 5" },
        { "tbl_player_profile",     "apps_learned TEXT DEFAULT ''" },
        { "tbl_npc_relations",      "interacted_today INTEGER DEFAULT 0" },
        { "tbl_dialogue_nodes",     "condition_expr TEXT DEFAULT ''" },
        { "tbl_dialogue_nodes",     "alt_next_node_id INTEGER DEFAULT 0" },
        { "tbl_dialogue_nodes",     "bg_texture TEXT DEFAULT ''" },
        { "tbl_dialogue_options",   "response_code TEXT DEFAULT NULL" },
        { "tbl_dialogue_options",   "condition_expr TEXT DEFAULT ''" },
        { "tbl_dialogue_options",   "action_code TEXT DEFAULT ''" },
        { "tbl_telemetry_snapshots","active_statuses TEXT DEFAULT ''" },
        { "tbl_telemetry_snapshots","calendar_modifiers TEXT DEFAULT ''" },
        { "tbl_telemetry_snapshots","event_mode_played TEXT DEFAULT ''" },
        // Kolom sistem event terkondisi (Fase 7a) pada tbl_events dan cermin legacy tbl_game_events
        { "tbl_events",             "trigger_point TEXT NOT NULL DEFAULT 'BLOCK_START'" },
        { "tbl_events",             "trigger_param TEXT DEFAULT NULL" },
        { "tbl_events",             "repeat_mode TEXT NOT NULL DEFAULT 'ONCE'" },
        { "tbl_events",             "cooldown_days INTEGER NOT NULL DEFAULT 0" },
        { "tbl_events",             "toast_text TEXT DEFAULT NULL" },
        { "tbl_events",             "chain_after INTEGER DEFAULT NULL" },
        { "tbl_events",             "blocked_by_status TEXT DEFAULT NULL" },
        { "tbl_events",             "is_npc_initiative INTEGER NOT NULL DEFAULT 0" },
        { "tbl_events",             "condition_expr TEXT DEFAULT ''" },
        { "tbl_events",             "on_start_action TEXT DEFAULT ''" },
        { "tbl_events",             "on_complete_action TEXT DEFAULT ''" },
        { "tbl_events",             "is_enabled INTEGER NOT NULL DEFAULT 1" },
        { "tbl_game_events",        "trigger_point TEXT NOT NULL DEFAULT 'BLOCK_START'" },
        { "tbl_game_events",        "trigger_param TEXT DEFAULT NULL" },
        { "tbl_game_events",        "repeat_mode TEXT NOT NULL DEFAULT 'ONCE'" },
        { "tbl_game_events",        "cooldown_days INTEGER NOT NULL DEFAULT 0" },
        { "tbl_game_events",        "toast_text TEXT DEFAULT NULL" },
        { "tbl_game_events",        "chain_after INTEGER DEFAULT NULL" },
        { "tbl_game_events",        "blocked_by_status TEXT DEFAULT NULL" },
        { "tbl_game_events",        "is_npc_initiative INTEGER NOT NULL DEFAULT 0" },
        { "tbl_game_events",        "condition_expr TEXT DEFAULT ''" },
        { "tbl_game_events",        "on_start_action TEXT DEFAULT ''" },
        { "tbl_game_events",        "on_complete_action TEXT DEFAULT ''" },
        { "tbl_game_events",        "is_enabled INTEGER NOT NULL DEFAULT 1" },
        // Tabel slot save: state simulasi yang sebelumnya tidak ikut tersimpan.
        { "tbl_save_metadata",      "global_rumor_level INTEGER DEFAULT 0" },
        { "tbl_save_metadata",      "current_weather TEXT DEFAULT 'Cerah'" },
        { "tbl_save_metadata",      "greeting_triggered_today INTEGER DEFAULT 0" },
        { "tbl_save_metadata",      "snack_stock INTEGER DEFAULT 5" },
        { "tbl_save_metadata",      "apps_learned TEXT DEFAULT ''" },
        { "tbl_save_metadata",      "daily_actions TEXT DEFAULT ''" },
        { "tbl_save_player_stats",  "app_literacy INTEGER DEFAULT 0" },
        { "tbl_save_npc_relations", "days_since_last_interaction INTEGER DEFAULT 0" },
        { "tbl_save_npc_relations", "interacted_today INTEGER DEFAULT 0" },
        // Aturan sosial revisi 15 Des 2026: kontak tidak langsung hari ini (SO-02 efektif / hadir AK-01)
        { "tbl_npc_relations",      "indirect_contact_today INTEGER DEFAULT 0" },
        { "tbl_save_npc_relations", "indirect_contact_today INTEGER DEFAULT 0" },
        // Minor event tidak memakan jatah event_max_per_trigger (keputusan 20 Des 2026)
        { "tbl_events",             "counts_toward_cap INTEGER DEFAULT 1" },
        // Milestone lama bisa dimatikan tanpa menghapus barisnya (keputusan 24 Des 2026)
        { "tbl_character_events",   "is_enabled INTEGER NOT NULL DEFAULT 1" }
    };

    /// <summary>
    /// Menerapkan seluruh DDL skema Save/Load ke satu file database tertentu.
    /// Dipakai jalur runtime (persistentDataPath) maupun jalur Editor (StreamingAssets).
    /// </summary>
    public static void ApplySaveSchemaTo(string targetDbPath)
    {
        if (string.IsNullOrEmpty(targetDbPath) || !File.Exists(targetDbPath)) return;

        using (var conn = new SQLiteConnection("Data Source=" + targetDbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                foreach (string ddl in SaveSchemaTables)
                {
                    cmd.CommandText = ddl;
                    cmd.ExecuteNonQuery();
                }

                for (int i = 0; i < SaveSchemaColumns.GetLength(0); i++)
                {
                    string table = SaveSchemaColumns[i, 0];
                    string column = SaveSchemaColumns[i, 1];
                    // ALTER akan gagal jika kolom sudah ada; itu kondisi normal saat migrasi diulang.
                    try
                    {
                        cmd.CommandText = $"ALTER TABLE {table} ADD COLUMN {column};";
                        cmd.ExecuteNonQuery();
                    }
                    catch { }
                }

                MigrateSaveGameEventsSourceTable(cmd);
                CleanupLegacySchemaColumns(conn, cmd);
            }
        }
    }

    // Kolom ganda warisan penamaan lama (fase 7a-7i). Runtime (GameEvent/DialogueOption.FromDataRow)
    // selalu membaca kolom "dipertahankan" lebih dulu; kolom "dibuang" hanya dipakai bila kolom
    // dipertahankan bernilai NULL/kosong. Nilainya dilipat dulu dengan aturan yang sama, baru dibuang,
    // sehingga perilaku gameplay tidak berubah.
    // { tabel, kolom dibuang, kolom dipertahankan, ekspresi nilai, kondisi fallback dulu berlaku }
    private static readonly string[,] LegacyColumnDrops = new string[,]
    {
        { "tbl_events", "event_name", "event_title", "event_name", "(event_title IS NULL OR event_title = '') AND event_name IS NOT NULL" },
        { "tbl_events", "day_trigger", "min_day", "day_trigger", "min_day IS NULL AND day_trigger IS NOT NULL" },
        { "tbl_events", "day_end", "max_day", "day_end", "max_day IS NULL AND day_end IS NOT NULL" },
        { "tbl_events", "time_slot", "time_block", "CASE lower(time_slot) WHEN 'morning' THEN 'Pagi' WHEN 'afternoon' THEN 'Siang' WHEN 'night' THEN 'Malam' ELSE time_slot END", "time_block IS NULL AND time_slot IS NOT NULL" },
        { "tbl_events", "is_workday", "day_type", "CASE WHEN is_workday = 1 THEN 'Workday' ELSE 'Weekend' END", "day_type IS NULL AND is_workday IS NOT NULL" },
        { "tbl_events", "required_language", "min_lang", "required_language", "min_lang IS NULL AND required_language IS NOT NULL" },
        { "tbl_events", "required_etiquette", "min_etiq", "required_etiquette", "min_etiq IS NULL AND required_etiquette IS NOT NULL" },
        { "tbl_events", "required_flag_key", "req_flag_name", "required_flag_key", "(req_flag_name IS NULL OR req_flag_name = '') AND required_flag_key IS NOT NULL AND required_flag_key <> ''" },
        { "tbl_events", "required_flag_value", "req_flag_val", "required_flag_value", "req_flag_val IS NULL AND required_flag_value IS NOT NULL" },
        { "tbl_events", "start_dialogue_id", "start_node_id", "start_dialogue_id", "start_node_id IS NULL AND start_dialogue_id IS NOT NULL" },
        // Urutan effect_* sebelum stat_* = urutan fallback lama di DialogueOption.
        { "tbl_dialogue_options", "effect_physical", "delta_ph", "effect_physical", "delta_ph IS NULL AND effect_physical IS NOT NULL" },
        { "tbl_dialogue_options", "effect_mental", "delta_mh", "effect_mental", "delta_mh IS NULL AND effect_mental IS NOT NULL" },
        { "tbl_dialogue_options", "effect_theoretical", "delta_theory", "effect_theoretical", "delta_theory IS NULL AND effect_theoretical IS NOT NULL" },
        { "tbl_dialogue_options", "effect_practical", "delta_practice", "effect_practical", "delta_practice IS NULL AND effect_practical IS NOT NULL" },
        { "tbl_dialogue_options", "effect_language", "delta_lang", "effect_language", "delta_lang IS NULL AND effect_language IS NOT NULL" },
        { "tbl_dialogue_options", "effect_etiquette", "delta_etiq", "effect_etiquette", "delta_etiq IS NULL AND effect_etiquette IS NOT NULL" },
        { "tbl_dialogue_options", "effect_guanxi", "delta_guanxi", "effect_guanxi", "delta_guanxi IS NULL AND effect_guanxi IS NOT NULL" },
        { "tbl_dialogue_options", "effect_loneliness", "delta_loneliness", "effect_loneliness", "delta_loneliness IS NULL AND effect_loneliness IS NOT NULL" },
        { "tbl_dialogue_options", "effect_rumor", "delta_rumor", "effect_rumor", "delta_rumor IS NULL AND effect_rumor IS NOT NULL" },
        { "tbl_dialogue_options", "effect_mianzi_penalty", null, null, null }, // tidak pernah dibaca kode mana pun
        { "tbl_dialogue_options", "stat_cost_ph", "delta_ph", "-stat_cost_ph", "delta_ph IS NULL AND stat_cost_ph IS NOT NULL" },
        { "tbl_dialogue_options", "stat_cost_mh", "delta_mh", "-stat_cost_mh", "delta_mh IS NULL AND stat_cost_mh IS NOT NULL" },
        { "tbl_dialogue_options", "stat_gain_theory", "delta_theory", "stat_gain_theory", "delta_theory IS NULL AND stat_gain_theory IS NOT NULL" },
        { "tbl_dialogue_options", "stat_gain_practice", "delta_practice", "stat_gain_practice", "delta_practice IS NULL AND stat_gain_practice IS NOT NULL" },
        { "tbl_dialogue_options", "stat_gain_language", "delta_lang", "stat_gain_language", "delta_lang IS NULL AND stat_gain_language IS NOT NULL" },
        { "tbl_dialogue_options", "stat_gain_etiquette", "delta_etiq", "stat_gain_etiquette", "delta_etiq IS NULL AND stat_gain_etiquette IS NOT NULL" },
        { "tbl_dialogue_options", "stat_gain_guanxi_amount", "delta_guanxi", "stat_gain_guanxi_amount", "delta_guanxi IS NULL AND stat_gain_guanxi_amount IS NOT NULL" },
        { "tbl_dialogue_options", "stat_gain_guanxi_npc_id", "target_npc_id", "stat_gain_guanxi_npc_id", "(target_npc_id IS NULL OR target_npc_id <= 0) AND stat_gain_guanxi_npc_id > 0" }
    };

    /// <summary>
    /// Fase B: melipat lalu membuang kolom ganda di tbl_events / tbl_dialogue_options, dan membuang
    /// baris snapshot tbl_game_events (tabel cermin legacy yang dipensiunkan) dari slot save.
    /// Idempoten: kolom yang sudah tidak ada dilewati. Butuh SQLite >= 3.35 (DROP COLUMN).
    /// </summary>
    private static void CleanupLegacySchemaColumns(SQLiteConnection conn, SQLiteCommand cmd)
    {
        var colsByTable = new Dictionary<string, List<string>>();
        int dropped = 0;
        using (var tx = conn.BeginTransaction())
        {
            cmd.Transaction = tx;
            for (int i = 0; i < LegacyColumnDrops.GetLength(0); i++)
            {
                string table = LegacyColumnDrops[i, 0], legacy = LegacyColumnDrops[i, 1], kept = LegacyColumnDrops[i, 2];
                if (!colsByTable.TryGetValue(table, out List<string> cols))
                    colsByTable[table] = cols = GetColumns(cmd, "main", table);
                if (!cols.Contains(legacy)) continue;

                if (kept != null && cols.Contains(kept))
                {
                    cmd.CommandText = $"UPDATE {table} SET {kept} = {LegacyColumnDrops[i, 3]} WHERE {LegacyColumnDrops[i, 4]};";
                    cmd.ExecuteNonQuery();
                }
                cmd.CommandText = $"ALTER TABLE {table} DROP COLUMN {legacy};";
                cmd.ExecuteNonQuery();
                cols.Remove(legacy);
                dropped++;
            }

            cmd.CommandText = "DELETE FROM tbl_save_game_events WHERE source_table = 'tbl_game_events';";
            cmd.ExecuteNonQuery();
            tx.Commit();
        }
        cmd.Transaction = null;

        if (dropped > 0)
            Debug.Log($"<color=green>[DatabaseManager]</color> Skema dirapikan: {dropped} kolom ganda warisan dibuang dari tbl_events/tbl_dialogue_options.");
    }

    /// <summary>
    /// tbl_events dan tbl_game_events adalah dua tabel event berbeda yang berbagi rentang
    /// event_id (1-10). Tanpa kolom pembeda, snapshot salah satu tabel akan merusak tabel
    /// lainnya saat dipulihkan. Rebuild sekali agar primary key menyertakan source_table.
    /// </summary>
    private static void MigrateSaveGameEventsSourceTable(IDbCommand cmd)
    {
        // Deteksi apakah migrasi sudah pernah dijalankan.
        bool hasSourceColumn = false;
        cmd.CommandText = "PRAGMA table_info(tbl_save_game_events);";
        using (IDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                if (string.Equals(reader["name"].ToString(), "source_table", StringComparison.OrdinalIgnoreCase))
                {
                    hasSourceColumn = true;
                    break;
                }
            }
        }

        if (hasSourceColumn) return;

        // SQLite tidak mendukung perubahan PRIMARY KEY, jadi tabel dibangun ulang.
        cmd.CommandText = @"
            CREATE TABLE tbl_save_game_events_new (
                slot_id INTEGER NOT NULL,
                source_table TEXT NOT NULL DEFAULT 'tbl_events',
                event_id INTEGER NOT NULL,
                is_completed INTEGER DEFAULT 0,
                PRIMARY KEY (slot_id, source_table, event_id)
            );";
        cmd.ExecuteNonQuery();

        // Baris lama seluruhnya berasal dari tbl_events (lihat SaveManager langkah E sebelumnya).
        cmd.CommandText = @"
            INSERT OR IGNORE INTO tbl_save_game_events_new (slot_id, source_table, event_id, is_completed)
            SELECT slot_id, 'tbl_events', event_id, is_completed FROM tbl_save_game_events;";
        cmd.ExecuteNonQuery();

        cmd.CommandText = "DROP TABLE tbl_save_game_events;";
        cmd.ExecuteNonQuery();

        cmd.CommandText = "ALTER TABLE tbl_save_game_events_new RENAME TO tbl_save_game_events;";
        cmd.ExecuteNonQuery();

        Debug.Log("<color=green>[DatabaseManager]</color> tbl_save_game_events dimigrasi: kolom source_table ditambahkan.");
    }

    // Satu koneksi persisten: membuka file SQLite per query (dan fsync per autocommit)
    // menyebabkan hitch di main thread karena satu aksi pemain memicu 8-10 query.
    private SQLiteConnection _connection;

    private SQLiteConnection Connection
    {
        get
        {
            if (_connection == null)
            {
                _connection = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;");
                _connection.Open();
                using (var cmd = _connection.CreateCommand())
                {
                    // WAL + NORMAL: commit tidak lagi fsync setiap kali; aman dari korupsi,
                    // paling buruk kehilangan commit terakhir saat listrik padam.
                    cmd.CommandText = "PRAGMA journal_mode=WAL; PRAGMA synchronous=NORMAL;";
                    cmd.ExecuteNonQuery();
                }
            }
            return _connection;
        }
    }

    public void CloseConnection()
    {
        if (_connection == null) return;
        _connection.Dispose();
        _connection = null;
    }

    void OnApplicationQuit() => CloseConnection();
    void OnDestroy() => CloseConnection();

    public DataTable ExecuteQuery(string query)
    {
        DataTable dt = new DataTable();
        using (IDbCommand cmd = Connection.CreateCommand())
        {
            cmd.CommandText = query;
            using (IDataReader reader = cmd.ExecuteReader())
            {
                dt.Load(reader);
            }
        }
        return dt;
    }

    public int ExecuteNonQuery(string query)
    {
        using (IDbCommand cmd = Connection.CreateCommand())
        {
            cmd.CommandText = query;
            return cmd.ExecuteNonQuery();
        }
    }

    public void ExecuteTransaction(Action<IDbCommand> action)
    {
        using (IDbTransaction trans = Connection.BeginTransaction())
        {
            using (IDbCommand cmd = Connection.CreateCommand())
            {
                cmd.Transaction = trans;
                try
                {
                    action?.Invoke(cmd);
                    trans.Commit();
                }
                catch
                {
                    trans.Rollback();
                    throw;
                }
            }
        }
    }

#if UNITY_EDITOR
    [UnityEditor.MenuItem("Game Debug/Data/Reset Local Database")]
    public static void ResetDatabaseEditor()
    {
        string path = Path.Combine(Application.persistentDataPath, dbFileName);
        if (File.Exists(path))
        {
            try
            {
                if (_instance != null) _instance.CloseConnection();
                SQLiteConnection.ClearAllPools();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                File.Delete(path);
                // Sisa file WAL dari DB lama tidak boleh tertinggal di samping DB baru.
                File.Delete(path + "-wal");
                File.Delete(path + "-shm");
                Debug.Log("<color=yellow>[Reset DB]</color> File database runtime berhasil dihapus. Database baru akan disalin saat Play.");
            }
            catch (Exception ex)
            {
                Debug.LogError("<color=red>[Reset DB]</color> Gagal menghapus database: " + ex.Message);
            }
        }
        else
        {
            Debug.LogWarning("<color=orange>[Reset DB]</color> File database tidak ditemukan di: " + path);
        }
    }

    [UnityEditor.MenuItem("Game Debug/Data/Migrasi Skema Save-Load")]
    public static void ApplySaveSchemaMigrationEditor()
    {
        string[] dbPaths = new string[]
        {
            Path.Combine(Application.persistentDataPath, dbFileName),
            Path.Combine(Application.streamingAssetsPath, dbFileName)
        };

        foreach (string path in dbPaths)
        {
            if (!File.Exists(path))
            {
                Debug.LogWarning("<color=orange>[Migrasi Save/Load]</color> Tidak ditemukan: " + path);
                continue;
            }

            try
            {
                ApplySaveSchemaTo(path);
                Debug.Log("<color=green>[Migrasi Save/Load]</color> Skema diterapkan ke: " + path);
            }
            catch (Exception ex)
            {
                Debug.LogError($"<color=red>[Migrasi Save/Load]</color> Gagal pada {path}: {ex.Message}");
            }
        }
    }
#endif
}