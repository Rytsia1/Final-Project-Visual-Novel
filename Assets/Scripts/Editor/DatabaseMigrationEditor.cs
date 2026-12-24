#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;
using System.Data.SQLite;

public class DatabaseMigrationEditor : Editor
{
    [MenuItem("Game Database/Terapkan Migrasi Fitur Smartphone & Hangout")]
    public static void ApplyTokiMemoMigration()
    {
        string ddlVenues = @"
            CREATE TABLE IF NOT EXISTS tbl_venues (
                venue_id INTEGER PRIMARY KEY AUTOINCREMENT,
                venue_name TEXT NOT NULL,
                description TEXT,
                cost_ph INTEGER DEFAULT 10,
                cost_mh INTEGER DEFAULT 5,
                min_etiquette_req INTEGER DEFAULT 0
            );";

        string seedVenues = @"
            INSERT OR IGNORE INTO tbl_venues (venue_id, venue_name, description, cost_ph, cost_mh, min_etiquette_req) VALUES
            (1, 'Kantin Muslim / Halal Street', 'Kawasan kuliner halal dekat kampus.', 10, 0, 15),
            (2, 'Distrik Elektronik', 'Pusat komponen hardware dan gadget favorit mahasiswa IT.', 15, 5, 20),
            (3, 'Kedai Teh Tradisional', 'Tempat tenang sarat etika minum teh dan diskusi serius.', 10, -5, 45),
            (4, 'Perpustakaan Kota', 'Ruang baca modern dengan arsip riset lokal.', 10, -10, 30),
            (5, 'Kafe Dessert & Boba Tea', 'Kedai santai dengan menu aneka kue manis, pastry, dan boba brown sugar.', 10, -10, 15);";

        string ddlPreferences = @"
            CREATE TABLE IF NOT EXISTS tbl_npc_preferences (
                pref_id INTEGER PRIMARY KEY AUTOINCREMENT,
                npc_id INTEGER NOT NULL UNIQUE,
                favorite_venue_id INTEGER,
                hated_venue_id INTEGER,
                favorite_topic TEXT,
                sensitive_topic TEXT,
                intel_hint TEXT,
                FOREIGN KEY(npc_id) REFERENCES tbl_npc_list(npc_id),
                FOREIGN KEY(favorite_venue_id) REFERENCES tbl_venues(venue_id)
            );";

        string seedPreferences = @"
            DELETE FROM tbl_npc_preferences WHERE npc_id IN (101, 102, 103, 104);
            INSERT OR REPLACE INTO tbl_npc_preferences (pref_id, npc_id, favorite_venue_id, hated_venue_id, favorite_topic, sensitive_topic, intel_hint) VALUES
            (1, 101, 3, 2, 'Metodologi Riset, Arsitektur Data, Jazz Klasik', 'Debat Nilai Terbuka, Meremehkan Integritas Akademis', 'Dosen Xiang Bai sangat menghargai data dan etika formal. Hindari kegaduhan di dekatnya dan tuangkan teh Longjing dengan sopan.'),
            (2, 102, 2, 3, 'Optimasi Algoritma, Hardware PC, Kucing', 'Privasi Finansial, Menyudutkan Soal Asmara', 'Haoran jenius tapi linglung. Ajak jalan santai ke Distrik Elektronik sambil makan baozi hangat, hindari tempat formal kaku.'),
            (3, 103, 1, 2, 'Kuliner Asing Simpel, Kerajinan Tangan, Piano/Viola', 'Membandingkan Nilai di Depan Publik, Rumor Pribadi', 'Yang Mei menyukai kesederhanaan dan masakan rumahan. Jangan pernah menjadikannya tontonan publik atau membicarakan rumor.'),
            (4, 104, 5, 2, 'Rangkuman Materi Kuliah, Permen Karamel, Tren Kampus', 'Meremehkan Usaha Belajarnya, Suara Kejutan Keras', 'Edelweiss suka tempat santai yang manis. Bagikan camilan manis dengannya dan hargai catatan belajarnya.');";

        string ddlHangoutEvents = @"
            CREATE TABLE IF NOT EXISTS tbl_hangout_events (
                event_id INTEGER PRIMARY KEY AUTOINCREMENT,
                venue_id INTEGER NOT NULL,
                npc_id INTEGER NOT NULL,
                start_node_id INTEGER NOT NULL,
                FOREIGN KEY(venue_id) REFERENCES tbl_venues(venue_id),
                FOREIGN KEY(npc_id) REFERENCES tbl_npc_list(npc_id),
                FOREIGN KEY(start_node_id) REFERENCES tbl_dialogue_nodes(node_id)
            );";

        string seedHangoutEvents = @"
            INSERT OR REPLACE INTO tbl_hangout_events (event_id, venue_id, npc_id, start_node_id) VALUES
            (1, 3, 101, 6001),
            (2, 2, 102, 6101),
            (3, 1, 103, 6201);";

        string seedDilemmaNodes = @"
            INSERT OR REPLACE INTO tbl_dialogue_nodes (node_id, npc_id, speaker_name, dialogue_text, req_language, req_etiquette) VALUES
            (6001, 101, 'Xiang Bai', 'Pelayan kedai menyajikan teko teh panas di atas meja kayu. Teh baru saja diseduh dan uapnya mengepul wangi. Dosen Xiang Bai tersenyum dan mengamati gerak-gerikmu.', 0, 0),
            (6002, 101, 'Xiang Bai', 'Bagus sekali tata kramamu, Devano. Menghargai tradisi teh menunjukkan ketenangan dan rasa hormat yang mendalam. Obrolan riset kita sore ini sangat menyenangkan.', 0, 0),
            (6003, 101, 'Xiang Bai', 'Tehnya cukup harum. Mari kita nikmati sore ini sambil membahas sedikit ringkasan bahan kuliah minggu depan.', 0, 0),
            (6004, 101, 'Xiang Bai', 'Devano! Menyeruput langsung dari teko adalah pelanggaran etika yang memalukan di depan umum. Di mana kesopanan dan kendali dirimu sebagai mahasiswa akademisi?', 0, 0),

            (6101, 102, 'Li Haoran', 'Haoran sedang menawar periferal GPU bekas di salah satu kios elektronik, tetapi pemilik kios bersikeras mempertahankan harga tinggi dengan nada ketus.', 0, 0),
            (6102, 102, 'Li Haoran', 'Wah gila, analisismu tajam banget! Penjualnya langsung luluh dan kasih diskon mahasiswa. Kamu rekan berburu hardware terbaik, Devano!', 0, 0),
            (6103, 102, 'Li Haoran', 'Benar juga katamu, ngapain buang waktu di sini. Ayo kita coba cek toko komponen di blok seberang.', 0, 0),
            (6104, 102, 'Li Haoran', 'Waduh Devano, jangan teriak-teriak begitu dong... Penjualnya jadi marah dan kita diusir dari lorong ini. Malu-maluin banget didengar pengunjung lain.', 0, 0),

            (6201, 103, 'Yang Mei', 'Semangkuk mie tarik daging sapi hangat mengepul di meja. Yang Mei tampak memandangi botol sambal khas Indonesia yang kamu bawa dengan mata berbinar penasaran.', 0, 0),
            (6202, 103, 'Yang Mei', 'Enak banget! Pedas tapi ada aroma rempah yang gurih dan unik. Ceritamu tentang kuliner Nusantara seru sekali, Devano!', 0, 0),
            (6203, 103, 'Yang Mei', 'Mienya kenyal dan kuahnya gurih segar. Pembahasan agenda kampus tadi juga produktif. Kapan-kapan kita makan bareng lagi ya.', 0, 0),
            (6204, 103, 'Yang Mei', 'Uhuk! Uhuk... Pedas sekali! Air... tolong air! Kenapa kamu malah tertawa dan memaksaku makan sebanyak ini?!', 0, 0);";

        string seedDilemmaOptions = @"
            INSERT OR REPLACE INTO tbl_dialogue_options (option_id, node_id, option_text, next_node_id, delta_guanxi, delta_etiq, delta_loneliness, delta_rumor, delta_mh, delta_ph, delta_theory, delta_practice, delta_lang) VALUES
            (601, 6001, 'Tuangkan cangkir Dosen Xiang Bai terlebih dahulu dengan kedua tangan, lalu ketuk jari meja sebagai tanda hormat.', 6002, 25, 10, 50, 0, 5, 0, 0, 0, 0),
            (602, 6001, 'Tunggu dosen menuang sendiri, lalu isi cangkirmu sendiri dengan sopan.', 6003, 10, 0, 25, 0, 0, 0, 0, 0, 0),
            (603, 6001, 'Langsung seruput teh dari teko karena terburu-buru dan haus.', 6004, -20, -10, 0, 15, -10, 0, 0, 0, 0),

            (611, 6101, 'Bantu Haoran memeriksa spesifikasi chip dan dukung argumen teknisnya tanpa mempermalukan penjual.', 6102, 25, 0, 60, 0, 5, 0, 5, 0, 0),
            (612, 6101, 'Beri tahu Haoran untuk mencari perbandingan di kios sebelah saja.', 6103, 10, 0, 30, 0, 0, 0, 0, 0, 0),
            (613, 6101, 'Tertawa keras dan bilang barang itu rongsokan di depan muka penjual kios.', 6104, -15, -10, 0, 10, -5, 0, 0, 0, 0),

            (621, 6201, 'Tawarkan mencoba sambal Indonesia dengan sendok bersih sambil menceritakan latar belakang rempahnya.', 6202, 25, 0, 60, 0, 5, 0, 0, 0, 5),
            (622, 6201, 'Makan makanan masing-masing sambil membicarakan agenda kegiatan kampus minggu depan.', 6203, 10, 0, 30, 0, 0, 0, 0, 0, 0),
            (623, 6201, 'Memaksa Yang Mei mencicipi sambal dalam jumlah banyak hingga ia tersedak kepedasan.', 6204, -15, -10, 0, 0, -5, 0, 0, 0, 0);";

        string ddlMorningGreetings = @"
            CREATE TABLE IF NOT EXISTS tbl_morning_greetings (
                greeting_id INTEGER PRIMARY KEY AUTOINCREMENT,
                npc_id INTEGER NOT NULL,
                min_affection_state INTEGER DEFAULT 2,
                greeting_text TEXT NOT NULL,
                bonus_mh INTEGER DEFAULT 15,
                bonus_guanxi INTEGER DEFAULT 2,
                FOREIGN KEY(npc_id) REFERENCES tbl_npc_list(npc_id)
            );";

        string seedMorningGreetings = @"
            INSERT OR REPLACE INTO tbl_morning_greetings (greeting_id, npc_id, min_affection_state, greeting_text, bonus_mh, bonus_guanxi) VALUES
            (1, 102, 2, 'Pagi Devano! Semalam aku coba algoritma yang kita bahas, ternyata efisien sekali. Mau berangkat ke lab bareng?', 12, 2),
            (2, 102, 3, 'Devano! Pagi-pagi begini kebetulan sekali ketemu di lobi asrama. Ini, aku belikan sarapan baozi hangat lebihan dari kantin. Semangat kuliahnya ya!', 18, 3),
            (3, 103, 2, 'Zaoshang hao, Devano! Kulihat belakangan ini kamu makin lancar bicara dengan dosen. Bagus sekali progresmu!', 12, 2),
            (4, 103, 3, 'Devano! Tunggu sebentar! Tadi kulihat kamu tampak sedikit lelah. Jangan terlalu memaksakan begadang ya, ingat istirahat. Nanti siang mau makan bareng?', 20, 3),
            (5, 101, 2, 'Pagi, Devano. Progres revisi metodologimu kemarin menunjukkan etos kerja yang baik. Pertahankan fokusmu di kelas hari ini.', 10, 2),
            (6, 101, 3, 'Baskara, pagi. Saya baru saja membaca draf analisis datamu—interpretasinya sangat tajam untuk mahasiswa pertukaran. Jika ada kendala riset, pintu ruangan saya selalu terbuka.', 15, 3),
            (7, 104, 2, 'Hei Devano! Radar sosialmu akhir-akhir ini tampak sangat hijau dan tenang. Keren, adaptasimu sukses besar!', 10, 2),
            (8, 104, 3, 'Morning Devano! Senang rasanya melihatmu makin akrab dengan teman-teman lokal di sini. Kalau butuh info festival akhir pekan nanti, kabari aku ya!', 15, 2);";

        string sqlPlayerMetadata = @"
            UPDATE tbl_player_profile 
            SET player_name = 'Devano Baskara Pratama',
                major = 'Software Engineering / IT',
                theme_color = '#D36B3B',
                birthday = '15 Mei',
                zodiac = 'Taurus',
                phobia_trigger = 'Acrophobia / Takut Ketinggian',
                special_talent = 'Masakan Indonesia',
                favorite_gift = 'Kotak P3K'
            WHERE player_id = 1;";

        string sqlNpcMetadata = @"
            INSERT OR REPLACE INTO tbl_npc_list (npc_id, npc_name, npc_role, role, base_decay_rate, birthday, zodiac, blood_type, theme_color, phobia_trigger, favorite_gift, special_talent) VALUES
            (101, 'Xiang Bai (向白)', 'Dosen IT / Pembimbing Akademik', 'Dosen IT / Pembimbing Akademik', 2, '18 Januari', 'Capricorn', 'AB', '#1B2A47', 'Phonophobia / Suara Keras Mendadak', 'Teh Hijau Longjing Tradisional', 'Analisis Data & Riset'),
            (102, 'Li Haoran (李浩然)', 'Mahasiswa Senior Lab IT', 'Mahasiswa Senior Lab IT', 5, '11 Februari', 'Aquarius', 'B', '#16A085', 'Suasana Formal Kaku / Baterai Drop', 'Baozi Daging Hangat & Kopi', 'Modding Hardware & Algoritma'),
            (103, 'Yang Mei (杨梅)', 'Mahasiswi Berprestasi', 'Mahasiswi Berprestasi', 5, '19 September', 'Virgo', 'A', '#C0392B', 'Astraphobia / Badai Petir', 'Masakan Rumahan & Teh Krisan', 'Seni Musik (Piano/Viola) & Kerajinan'),
            (104, 'Edelweiss Mayori Lenathea', 'Senior Double Degree & Info Broker', 'Senior Double Degree & Info Broker', 3, '12 Juli', 'Cancer', 'O', '#E8A5B8', 'Phonophobia Ringan / Suara Pintu Banting', 'Permen Karamel Susu & Boba', 'Jaringan Informasi & Rangkuman Kuliah');";

        string[] playerCols = new string[] { "major TEXT DEFAULT 'Software Engineering / IT'", "theme_color TEXT DEFAULT '#D36B3B'", "birthday TEXT DEFAULT '15 Mei'", "zodiac TEXT DEFAULT 'Taurus'", "phobia_trigger TEXT DEFAULT 'Acrophobia / Takut Ketinggian'", "special_talent TEXT DEFAULT 'Masakan Indonesia'", "favorite_gift TEXT DEFAULT 'Kotak P3K'" };
        string[] npcCols = new string[] { "role TEXT DEFAULT ''", "birthday TEXT DEFAULT ''", "zodiac TEXT DEFAULT ''", "blood_type TEXT DEFAULT ''", "theme_color TEXT DEFAULT '#FFFFFF'", "phobia_trigger TEXT DEFAULT ''", "favorite_gift TEXT DEFAULT ''", "special_talent TEXT DEFAULT ''" };

        if (DatabaseManager.Instance != null)
        {
            DatabaseManager.Instance.ExecuteNonQuery(ddlVenues);
            DatabaseManager.Instance.ExecuteNonQuery(seedVenues);
            DatabaseManager.Instance.ExecuteNonQuery(ddlPreferences);
            DatabaseManager.Instance.ExecuteNonQuery(seedPreferences);
            DatabaseManager.Instance.ExecuteNonQuery(ddlHangoutEvents);
            DatabaseManager.Instance.ExecuteNonQuery(seedHangoutEvents);
            DatabaseManager.Instance.ExecuteNonQuery(seedDilemmaNodes);
            DatabaseManager.Instance.ExecuteNonQuery(seedDilemmaOptions);

            try
            {
                DatabaseManager.Instance.ExecuteNonQuery("ALTER TABLE tbl_npc_relations ADD COLUMN affection_state INTEGER DEFAULT 0;");
            }
            catch { }

            DatabaseManager.Instance.ExecuteNonQuery(ddlMorningGreetings);
            DatabaseManager.Instance.ExecuteNonQuery(seedMorningGreetings);

            foreach (var col in playerCols)
            {
                try { DatabaseManager.Instance.ExecuteNonQuery($"ALTER TABLE tbl_player_profile ADD COLUMN {col};"); } catch { }
            }
            DatabaseManager.Instance.ExecuteNonQuery(sqlPlayerMetadata);

            foreach (var col in npcCols)
            {
                try { DatabaseManager.Instance.ExecuteNonQuery($"ALTER TABLE tbl_npc_list ADD COLUMN {col};"); } catch { }
            }
            DatabaseManager.Instance.ExecuteNonQuery(sqlNpcMetadata);
        }
        
        // Selalu pastikan file database baik di PersistentDataPath maupun StreamingAssetsPath termigrasi
        string[] dbPaths = new string[]
        {
            Path.Combine(Application.persistentDataPath, "game_database.db"),
            Path.Combine(Application.streamingAssetsPath, "game_database.db")
        };

        foreach (string dbPath in dbPaths)
        {
            if (File.Exists(dbPath))
            {
                try
                {
                    using (var conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;"))
                    {
                        conn.Open();
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = ddlVenues; cmd.ExecuteNonQuery();
                            cmd.CommandText = seedVenues; cmd.ExecuteNonQuery();
                            cmd.CommandText = ddlPreferences; cmd.ExecuteNonQuery();
                            cmd.CommandText = seedPreferences; cmd.ExecuteNonQuery();
                            cmd.CommandText = ddlHangoutEvents; cmd.ExecuteNonQuery();
                            cmd.CommandText = seedHangoutEvents; cmd.ExecuteNonQuery();
                            cmd.CommandText = seedDilemmaNodes; cmd.ExecuteNonQuery();
                            cmd.CommandText = seedDilemmaOptions; cmd.ExecuteNonQuery();

                            try
                            {
                                cmd.CommandText = "ALTER TABLE tbl_npc_relations ADD COLUMN affection_state INTEGER DEFAULT 0;";
                                cmd.ExecuteNonQuery();
                            }
                            catch { }

                            cmd.CommandText = ddlMorningGreetings; cmd.ExecuteNonQuery();
                            cmd.CommandText = seedMorningGreetings; cmd.ExecuteNonQuery();

                            foreach (var col in playerCols)
                            {
                                try { cmd.CommandText = $"ALTER TABLE tbl_player_profile ADD COLUMN {col};"; cmd.ExecuteNonQuery(); } catch { }
                            }
                            cmd.CommandText = sqlPlayerMetadata; cmd.ExecuteNonQuery();

                            foreach (var col in npcCols)
                            {
                                try { cmd.CommandText = $"ALTER TABLE tbl_npc_list ADD COLUMN {col};"; cmd.ExecuteNonQuery(); } catch { }
                            }
                            cmd.CommandText = sqlNpcMetadata; cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    Debug.LogWarning($"[Migrasi Warning] Path {dbPath}: {ex.Message}");
                }
            }
        }

        Debug.Log("<color=green>[Migrasi Sukses]</color> Tabel tbl_venues, tbl_npc_preferences, tbl_hangout_events, dan tbl_morning_greetings berhasil disuntikkan ke SQLite!");
    }

    [MenuItem("Game Database/Terapkan Migrasi Dynamic Morning Greeting")]
    public static void ApplyMorningGreetingsMigrationOnly()
    {
        ApplyTokiMemoMigration();
    }

    [MenuItem("Game Database/Terapkan Migrasi Aktivitas Survei (v1)")]
    public static void ApplySurveyActivitiesMigrationV1()
    {
        string streamingDb = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        string persistentDb = Path.Combine(Application.persistentDataPath, "game_database.db");

        // 1. Cadangkan database StreamingAssets sebelum migrasi
        if (File.Exists(streamingDb))
        {
            string stamp = System.DateTime.Now.ToString("yyyyMMdd");
            string backupPath = Path.Combine(Directory.CreateDirectory(Path.Combine(Application.dataPath, "..", "DbBackups")).FullName, $"game_database.backup_{stamp}.db");
            if (!File.Exists(backupPath))
            {
                File.Copy(streamingDb, backupPath, false);
                Debug.Log($"<color=cyan>[Migrasi Aktivitas v1]</color> Cadangan DB dibuat di: {backupPath}");
            }
        }

        string seedsDir = Path.Combine(Application.dataPath, "Scripts", "Editor", "Seeds");
        string[] seedFiles = new string[]
        {
            Path.Combine(seedsDir, "activities_v1.sql"),
            Path.Combine(seedsDir, "balance_config_v1.sql"),
            Path.Combine(seedsDir, "weather_calendar_v1.sql"),
            Path.Combine(seedsDir, "calendar_days_v1.sql"),
            Path.Combine(seedsDir, "npc_presence_v1.sql"),
            Path.Combine(seedsDir, "survey_events_placeholders_v1.sql"),
            Path.Combine(seedsDir, "day4_dua_wajah.sql"),
            Path.Combine(seedsDir, "day6_kota_lama.sql"),
            Path.Combine(seedsDir, "ev01_izin_tinggal_v1.sql"),
            Path.Combine(seedsDir, "ev02_culture_shock_v1.sql"),
            Path.Combine(seedsDir, "ev1130_debut_haoran_v1.sql"),
            Path.Combine(seedsDir, "ev120x_status_onset_v1.sql"),
            Path.Combine(seedsDir, "ev130x_gagal_bahasa_v1.sql"),
            Path.Combine(seedsDir, "ev14xx_sosial_kalender_v1.sql"),
            Path.Combine(seedsDir, "ev143x_zhongqiu_v1.sql"),
            Path.Combine(seedsDir, "ev144x_tiaoxiu_v1.sql"),
            Path.Combine(seedsDir, "ev145x_libur_nasional_v1.sql"),
            Path.Combine(seedsDir, "ev146x_minor_hari01_30_v1.sql"),
            Path.Combine(seedsDir, "ev147x_minor_hari31_60_v1.sql"),
            Path.Combine(seedsDir, "ev148x_pintu_arc_v1.sql"),
            Path.Combine(seedsDir, "st_ms1_penugasan_v1.sql"),
            Path.Combine(seedsDir, "st_ms2_presentasi_proposal_v1.sql"),
            Path.Combine(seedsDir, "st_ms3_krisis_tengah_v1.sql"),
            Path.Combine(seedsDir, "st_ms4_pemeriksaan_ii_v1.sql"),
            Path.Combine(seedsDir, "st_ms5_presentasi_akhir_v1.sql"),
            Path.Combine(seedsDir, "st_ea1_yang_selalu_hadir_v1.sql"),
            Path.Combine(seedsDir, "st_ea2_kabar_dari_rumah_v1.sql"),
            Path.Combine(seedsDir, "st_ea3_dijemput_v1.sql"),
            Path.Combine(seedsDir, "st_ym1_ruang_latihan_v1.sql"),
            Path.Combine(seedsDir, "st_ym2_cuaca_v1.sql"),
            Path.Combine(seedsDir, "st_ym3_pameran_v1.sql"),
            Path.Combine(seedsDir, "st_lh1_grup_kelas_v1.sql"),
            Path.Combine(seedsDir, "st_lh2_malam_di_lab_v1.sql"),
            Path.Combine(seedsDir, "st_xb1_jam_konsultasi_v1.sql"),
            Path.Combine(seedsDir, "st_xb2_menjelang_uas_v1.sql"),
            Path.Combine(seedsDir, "st_ms5b_epilog_v1.sql"),
            Path.Combine(seedsDir, "event_engine_v1.sql"),
            Path.Combine(seedsDir, "balancing_60d_events_v1.sql"),
            Path.Combine(seedsDir, "background_textures_v1.sql"),
            Path.Combine(seedsDir, "character_sprites_v1.sql"),
            Path.Combine(seedsDir, "aturan_sosial_15des_v1.sql")
        };

        string[] dbPaths = new string[] { streamingDb, persistentDb };
        foreach (string dbPath in dbPaths)
        {
            if (!File.Exists(dbPath)) continue;

            try
            {
                ApplySurveyMigrationToDatabase(dbPath, seedFiles);
                Debug.Log($"<color=green>[Migrasi Aktivitas v1]</color> Skema & seed v1 berhasil diterapkan ke: {dbPath}");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"<color=red>[Migrasi Aktivitas v1 Error]</color> Gagal pada {dbPath}: {ex.Message}");
            }
        }

        if (ActivityCatalog.Instance != null)
        {
            ActivityCatalog.Instance.ReloadFromDatabase();
        }
    }

    /// <summary>
    /// Aturan sosial Bab 3 revisi 15 Des 2026: key config baru, deprecated, loneliness_reduction = 0,
    /// kolom indirect_contact_today, tbl_endings E1/E2/E3, tbl_epilogues. Bisa dipanggil lewat -executeMethod.
    /// </summary>
    [MenuItem("Game Database/Terapkan Migrasi Aturan Sosial (15 Des 2026)")]
    public static void ApplySocialRules15DesMigration()
    {
        string seedsDir = Path.Combine(Application.dataPath, "Scripts", "Editor", "Seeds");
        string[] seedFiles = { Path.Combine(seedsDir, "aturan_sosial_15des_v1.sql") };
        string streamingDb = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        string persistentDb = Path.Combine(Application.persistentDataPath, "game_database.db");

        foreach (string dbPath in new[] { streamingDb, persistentDb })
        {
            if (!File.Exists(dbPath)) continue;
            try
            {
                ApplySurveyMigrationToDatabase(dbPath, seedFiles);
                Debug.Log($"<color=green>[Migrasi Aturan Sosial 15 Des]</color> Berhasil diterapkan ke: {dbPath}");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"<color=red>[Migrasi Aturan Sosial 15 Des Error]</color> Gagal pada {dbPath}: {ex.Message}");
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        if (ActivityCatalog.Instance != null)
        {
            ActivityCatalog.Instance.ReloadFromDatabase();
        }
    }

    [MenuItem("Game Database/Terapkan Migrasi Event Engine (Fase 7a)")]
    public static void ApplyEventEngineMigrationPhase7a()
    {
        string streamingDb = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        string persistentDb = Path.Combine(Application.persistentDataPath, "game_database.db");

        if (File.Exists(streamingDb))
        {
            string stamp = System.DateTime.Now.ToString("yyyyMMdd");
            string backupPath = Path.Combine(Directory.CreateDirectory(Path.Combine(Application.dataPath, "..", "DbBackups")).FullName, $"game_database.backup_{stamp}.db");
            if (!File.Exists(backupPath))
            {
                File.Copy(streamingDb, backupPath, false);
                Debug.Log($"<color=cyan>[Migrasi Fase 7a]</color> Cadangan DB dibuat di: {backupPath}");
            }
        }

        string seedsDir = Path.Combine(Application.dataPath, "Scripts", "Editor", "Seeds");
        string[] seedFiles = new string[]
        {
            Path.Combine(seedsDir, "activities_v1.sql"),
            Path.Combine(seedsDir, "balance_config_v1.sql"),
            Path.Combine(seedsDir, "weather_calendar_v1.sql"),
            Path.Combine(seedsDir, "calendar_days_v1.sql"),
            Path.Combine(seedsDir, "npc_presence_v1.sql"),
            Path.Combine(seedsDir, "survey_events_placeholders_v1.sql"),
            Path.Combine(seedsDir, "day4_dua_wajah.sql"),
            Path.Combine(seedsDir, "day6_kota_lama.sql"),
            Path.Combine(seedsDir, "ev01_izin_tinggal_v1.sql"),
            Path.Combine(seedsDir, "ev02_culture_shock_v1.sql"),
            Path.Combine(seedsDir, "ev1130_debut_haoran_v1.sql"),
            Path.Combine(seedsDir, "ev120x_status_onset_v1.sql"),
            Path.Combine(seedsDir, "ev130x_gagal_bahasa_v1.sql"),
            Path.Combine(seedsDir, "ev14xx_sosial_kalender_v1.sql"),
            Path.Combine(seedsDir, "ev143x_zhongqiu_v1.sql"),
            Path.Combine(seedsDir, "ev144x_tiaoxiu_v1.sql"),
            Path.Combine(seedsDir, "ev145x_libur_nasional_v1.sql"),
            Path.Combine(seedsDir, "ev146x_minor_hari01_30_v1.sql"),
            Path.Combine(seedsDir, "ev147x_minor_hari31_60_v1.sql"),
            Path.Combine(seedsDir, "ev148x_pintu_arc_v1.sql"),
            Path.Combine(seedsDir, "st_ms1_penugasan_v1.sql"),
            Path.Combine(seedsDir, "st_ms2_presentasi_proposal_v1.sql"),
            Path.Combine(seedsDir, "st_ms3_krisis_tengah_v1.sql"),
            Path.Combine(seedsDir, "st_ms4_pemeriksaan_ii_v1.sql"),
            Path.Combine(seedsDir, "st_ms5_presentasi_akhir_v1.sql"),
            Path.Combine(seedsDir, "st_ea1_yang_selalu_hadir_v1.sql"),
            Path.Combine(seedsDir, "st_ea2_kabar_dari_rumah_v1.sql"),
            Path.Combine(seedsDir, "st_ea3_dijemput_v1.sql"),
            Path.Combine(seedsDir, "st_ym1_ruang_latihan_v1.sql"),
            Path.Combine(seedsDir, "st_ym2_cuaca_v1.sql"),
            Path.Combine(seedsDir, "st_ym3_pameran_v1.sql"),
            Path.Combine(seedsDir, "st_lh1_grup_kelas_v1.sql"),
            Path.Combine(seedsDir, "st_lh2_malam_di_lab_v1.sql"),
            Path.Combine(seedsDir, "st_xb1_jam_konsultasi_v1.sql"),
            Path.Combine(seedsDir, "st_xb2_menjelang_uas_v1.sql"),
            Path.Combine(seedsDir, "st_ms5b_epilog_v1.sql"),
            Path.Combine(seedsDir, "event_engine_v1.sql"),
            Path.Combine(seedsDir, "balancing_60d_events_v1.sql"),
            Path.Combine(seedsDir, "background_textures_v1.sql"),
            Path.Combine(seedsDir, "character_sprites_v1.sql"),
            Path.Combine(seedsDir, "aturan_sosial_15des_v1.sql")
        };

        foreach (string dbPath in new[] { streamingDb, persistentDb })
        {
            if (!File.Exists(dbPath)) continue;
            try
            {
                ApplySurveyMigrationToDatabase(dbPath, seedFiles);
                Debug.Log($"<color=green>[Migrasi Fase 7a]</color> Skema event engine, kalender cuaca, & config berhasil diterapkan ke: {dbPath}");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"<color=red>[Migrasi Fase 7a Error]</color> Gagal pada {dbPath}: {ex.Message}");
            }
        }

        if (ActivityCatalog.Instance != null)
        {
            ActivityCatalog.Instance.ReloadFromDatabase();
        }
    }

    [MenuItem("Game Database/Terapkan Seed Cerita Hari 4 & Hari 6")]
    public static void ApplyDay4AndDay6StorySeeds()
    {
        string streamingDb = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        string persistentDb = Path.Combine(Application.persistentDataPath, "game_database.db");
        string seedsDir = Path.Combine(Application.dataPath, "Scripts", "Editor", "Seeds");
        string[] seedFiles = new string[]
        {
            Path.Combine(seedsDir, "day4_dua_wajah.sql"),
            Path.Combine(seedsDir, "day6_kota_lama.sql"),
            Path.Combine(seedsDir, "background_textures_v1.sql"),
            Path.Combine(seedsDir, "character_sprites_v1.sql")
        };

        foreach (string dbPath in new[] { streamingDb, persistentDb })
        {
            if (!File.Exists(dbPath)) continue;
            try
            {
                ApplySurveyMigrationToDatabase(dbPath, seedFiles);
                Debug.Log($"<color=green>[Seed Cerita Hari 4 & 6]</color> Berhasil diterapkan ke: {dbPath}");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"<color=red>[Seed Cerita Hari 4 & 6 Error]</color> Gagal pada {dbPath}: {ex.Message}");
            }
        }
    }

    [MenuItem("Game Debug/Migrate Background Textures")]
    public static void MigrateBackgroundTextures()
    {
        string streamingDb = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        string persistentDb = Path.Combine(Application.persistentDataPath, "game_database.db");
        string sqlFile = Path.Combine(Application.dataPath, "Scripts", "Editor", "Seeds", "background_textures_v1.sql");

        foreach (string dbPath in new[] { streamingDb, persistentDb })
        {
            if (!File.Exists(dbPath)) continue;
            try
            {
                ApplySurveyMigrationToDatabase(dbPath, new[] { sqlFile });
                Debug.Log($"<color=green>[Migrasi Background Textures]</color> Berhasil diterapkan ke: {dbPath}");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"<color=red>[Migrasi Background Textures Error]</color> Gagal pada {dbPath}: {ex.Message}");
            }
        }
    }

    [MenuItem("Game Debug/Migrate Character Sprites")]
    public static void MigrateCharacterSprites()
    {
        string streamingDb = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        string persistentDb = Path.Combine(Application.persistentDataPath, "game_database.db");
        string sqlFile = Path.Combine(Application.dataPath, "Scripts", "Editor", "Seeds", "character_sprites_v1.sql");

        foreach (string dbPath in new[] { streamingDb, persistentDb })
        {
            if (!File.Exists(dbPath)) continue;
            try
            {
                ApplySurveyMigrationToDatabase(dbPath, new[] { sqlFile });
                Debug.Log($"<color=green>[Migrasi Character Sprites]</color> Berhasil diterapkan ke: {dbPath}");
            }
            catch (System.Exception ex)
            {
                Debug.LogError($"<color=red>[Migrasi Character Sprites Error]</color> Gagal pada {dbPath}: {ex.Message}");
            }
        }
    }

    public static void ApplySurveyMigrationToDatabase(string dbPath, string[] seedFiles)
    {
        // Terapkan DDL tabel baru & ALTER TABLE kolom baru secara idempoten
        DatabaseManager.ApplySaveSchemaTo(dbPath);

        using (var conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;"))
        {
            conn.Open();
            using (var tx = conn.BeginTransaction())
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                foreach (string sqlPath in seedFiles)
                {
                    if (!File.Exists(sqlPath))
                    {
                        Debug.LogWarning($"<color=orange>[Migrasi Aktivitas v1]</color> File seed tidak ditemukan: {sqlPath}");
                        continue;
                    }
                    string sql = File.ReadAllText(sqlPath);
                    if (string.IsNullOrWhiteSpace(sql)) continue;
                    cmd.CommandText = sql;
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
            }
        }
    }
}
#endif
