#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using Tokimemo.Simulation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Lompat ke cerita atau hari tertentu untuk tes cepat. Kondisi pemain (stat, relasi, flag, event
/// selesai) diisi dari simulasi headless sampai hari sebelumnya, lalu game masuk Play di event itu.
/// DB runtime dicadangkan sebelum lompatan pertama dan dikembalikan setelah Play berhenti.
/// Ada di folder Debug, bukan Editor, supaya GameManager bisa memanggil TryRunPendingJump.
/// </summary>
public class StoryJumpWindow : EditorWindow
{
    private const string GameScene = "SampleScene";
    private const string GameScenePath = "Assets/Scenes/SampleScene.unity";
    private const string KeyPending = "StoryJump.Pending";    // ada lompatan yang belum dijalankan GameManager
    private const string KeyEventId = "StoryJump.EventId";    // 0 = lompat ke hari saja
    private const string KeyOldPrologue = "StoryJump.OldPrologue";

    private static string RuntimeDb => Path.Combine(Application.persistentDataPath, "game_database.db");
    private static string BackupDb => RuntimeDb + ".jumpbak";
    private static string TemplateDb => SimEventDatasetLoader.DefaultDatabasePath;

    // =========================================================================
    // JENDELA
    // =========================================================================
    private int _day = 1;
    private TimeBlock _block = TimeBlock.Pagi;
    private string _search = "";
    private Vector2 _scroll;
    private List<GameEvent> _events = new List<GameEvent>();
    private Dictionary<int, string> _npcNames = new Dictionary<int, string>();

    [MenuItem("Game Debug/Lompat Cerita", false, 0)]
    public static void Open() => GetWindow<StoryJumpWindow>("Lompat Cerita");

    private void OnEnable()
    {
        minSize = new Vector2(330, 300);
        Reload();
    }

    private void OnFocus() => Reload();

    private void Reload()
    {
        try
        {
            _events = LoadEvents(TemplateDb);
            _npcNames = Query(TemplateDb, "SELECT npc_id, npc_name FROM tbl_npc_list;").Rows.Cast<DataRow>()
                .ToDictionary(r => Convert.ToInt32(r["npc_id"]), r => r["npc_name"].ToString());
        }
        catch (Exception ex)
        {
            Debug.LogError("[Lompat Cerita] Daftar event tidak bisa dibaca: " + ex.Message);
        }
    }

    private void OnGUI()
    {
        // Aksi ditunda ke luar OnGUI: masuk Play atau memuat scene di tengah layout memicu error GUI.
        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUIUtility.labelWidth = 36;
            _day = Mathf.Clamp(EditorGUILayout.IntField("Hari", _day, GUILayout.Width(80)), 1, 60);
            _block = (TimeBlock)EditorGUILayout.EnumPopup("Blok", _block, GUILayout.Width(120));
            EditorGUIUtility.labelWidth = 0;
            if (GUILayout.Button("Lompat ke hari ini")) EditorApplication.delayCall += () => JumpToDay(_day, _block);
        }

        using (new EditorGUILayout.HorizontalScope())
        {
            _search = EditorGUILayout.TextField(_search, EditorStyles.toolbarSearchField);
            if (GUILayout.Button("Prolog", GUILayout.Width(60))) EditorApplication.delayCall += JumpToPrologue;
        }
        GUILayout.Label("Cari judul, ID, nama NPC, atau H45. F5 selama sesi lompat tidak disimpan permanen.", EditorStyles.wordWrappedMiniLabel);

        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        foreach (GameEvent e in Filter(_events, _npcNames, _search))
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                int id = e.eventId;
                if (GUILayout.Button("▶", GUILayout.Width(26))) EditorApplication.delayCall += () => JumpToEvent(id);
                string days = e.minDay == e.maxDay ? $"H{e.minDay}" : $"H{e.minDay}-{e.maxDay}";
                GUILayout.Label($"{days} {e.timeBlock}", GUILayout.Width(100));
                GUILayout.Label($"{e.eventTitle}  #{id}  {NpcName(e, _npcNames)}");
            }
        }
        EditorGUILayout.EndScrollView();
    }

    private static string NpcName(GameEvent e, Dictionary<int, string> npcNames) =>
        e.npcId.HasValue && npcNames.TryGetValue(e.npcId.Value, out string name) ? name : "";

    internal static IEnumerable<GameEvent> Filter(List<GameEvent> events, Dictionary<int, string> npcNames, string search)
    {
        search = (search ?? "").Trim();
        if (search.Length == 0) return events;

        // "H45": event yang bisa muncul di hari itu, rentang tersempit (paling spesifik) dulu
        if (search.Length > 1 && char.ToUpperInvariant(search[0]) == 'H' && int.TryParse(search.Substring(1), out int day))
            return events.Where(e => day >= e.minDay && day <= e.maxDay).OrderBy(e => e.maxDay - e.minDay);

        return events.Where(e => $"{e.eventTitle} {e.eventId} {NpcName(e, npcNames)}".IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    // =========================================================================
    // LOMPATAN
    // =========================================================================
    public static void JumpToEvent(int eventId)
    {
        GameEvent evt = LoadEvents(TemplateDb).Find(e => e.eventId == eventId);
        if (evt == null)
        {
            Debug.LogError($"[Lompat Cerita] Event {eventId} tidak ada atau nonaktif.");
            return;
        }
        StartJump(eventId, false, () =>
        {
            var plan = PrepareEvent(TemplateDb, RuntimeDb, evt);
            Debug.Log($"<color=cyan>[Lompat Cerita]</color> {evt.eventTitle} (#{eventId}) di Hari {plan.day} {plan.block}.");
        });
    }

    public static void JumpToDay(int day, TimeBlock block) => StartJump(0, false, () =>
    {
        PrepareDay(TemplateDb, RuntimeDb, day, block);
        Debug.Log($"<color=cyan>[Lompat Cerita]</color> Hari {day} {block}.");
    });

    public static void JumpToPrologue() => StartJump(0, true, () => DatabaseManager.ResetSessionFromTemplate(TemplateDb, RuntimeDb));

    private static void StartJump(int eventId, bool prologue, Action prepare)
    {
        if (EditorApplication.isCompiling || EditorUtility.scriptCompilationFailed)
        {
            Debug.LogError("[Lompat Cerita] Script sedang dikompilasi atau masih error; perbaiki dulu lalu coba lagi.");
            return;
        }

        bool playing = EditorApplication.isPlaying;
        try
        {
            if (!playing)
            {
                // Template yang berubah disegarkan SEKARANG. Kalau baru saat Play dimulai, hasil lompatan ikut tertimpa.
                DatabaseManager.Instance.CloseConnection();
                DatabaseManager.Instance.InitializeDatabase();
            }
            if (!File.Exists(BackupDb))
            {
                // Lewat file sementara: cadangan setengah jadi tidak boleh pernah menimpa DB asli
                string temp = BackupDb + ".tmp";
                File.Delete(temp);
                Execute(RuntimeDb, $"VACUUM INTO '{temp.Replace("'", "''")}';");
                File.Move(temp, BackupDb);
                SessionState.SetInt(KeyOldPrologue, PlayerPrefs.GetInt("IsNewGamePrologue", 0));
            }
            prepare();
        }
        catch (Exception ex)
        {
            Debug.LogError("[Lompat Cerita] Gagal menyiapkan lompatan: " + ex);
            if (!playing) RestoreDatabase();
            return;
        }

        PlayerPrefs.DeleteKey("PENDING_LOAD_SLOT");
        PlayerPrefs.SetInt("IsNewGamePrologue", prologue ? 1 : 0);
        PlayerPrefs.Save();
        SessionState.SetBool(KeyPending, true);
        SessionState.SetInt(KeyEventId, eventId);

        if (playing)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(GameScene);
        }
        else
        {
            // playModeStartScene: scene yang sedang terbuka (dan belum disimpan) tidak disentuh
            EditorSceneManager.playModeStartScene = AssetDatabase.LoadAssetAtPath<SceneAsset>(GameScenePath);
            EditorApplication.isPlaying = true;
        }
    }

    /// <summary>
    /// Dipanggil GameManager.Start() setelah state dimuat dari DB. True = event pilihan sudah
    /// diputar, jadi MulaiHari() dilewati.
    /// </summary>
    public static bool TryRunPendingJump()
    {
        if (!SessionState.GetBool(KeyPending, false)) return false;
        int eventId = SessionState.GetInt(KeyEventId, 0);
        SessionState.EraseBool(KeyPending);
        SessionState.EraseInt(KeyEventId);

        GameManager.Instance.RollDailyWeather();
        if (eventId == 0) return false;

        GameEvent evt = LoadEvents(RuntimeDb).Find(e => e.eventId == eventId);
        if (evt == null || EventManager.Instance == null) return false;
        if (!EventManager.Instance.EvaluateConditions(evt))
            Debug.LogWarning($"[Lompat Cerita] Syarat asli {evt.eventTitle} belum terpenuhi oleh simulasi; event tetap diputar.");

        GameManager.Instance.SetBedroomBackground();
        if (HUDController.Instance != null) HUDController.Instance.UpdateHUD();
        EventManager.Instance.TriggerEvent(evt);
        return true;
    }

    // =========================================================================
    // KONDISI PEMAIN: simulasi -> tabel sesi
    // =========================================================================
    public static (int day, TimeBlock block) PrepareEvent(string templateDb, string targetDb, GameEvent evt)
    {
        var sim = new Sim(templateDb);
        var when = sim.FindDay(evt);
        DatabaseManager.ResetSessionFromTemplate(templateDb, targetDb);
        WriteSession(targetDb, sim.RunUntil(when.day, evt.npcId), sim.cfg, when.day, when.block, evt);
        return when;
    }

    internal static void PrepareDay(string templateDb, string targetDb, int day, TimeBlock block)
    {
        var sim = new Sim(templateDb);
        DatabaseManager.ResetSessionFromTemplate(templateDb, targetDb);
        WriteSession(targetDb, sim.RunUntil(day, null), sim.cfg, day, block, null);
    }

    /// <summary>Simulasi headless dengan katalog, config, kalender, dan event dari satu file DB.</summary>
    public class Sim
    {
        public readonly BalanceConfig cfg = new BalanceConfig();
        private readonly Dictionary<string, ActivityDefinition> _catalog = new Dictionary<string, ActivityDefinition>(StringComparer.OrdinalIgnoreCase);
        private readonly SimEventDataset _dataset;
        private readonly Dictionary<int, SimRunReport> _fullRuns = new Dictionary<int, SimRunReport>();

        public Sim(string dbPath)
        {
            cfg.LoadFromDataTable(Query(dbPath, "SELECT config_key, value FROM tbl_balance_config;"));
            foreach (DataRow row in Query(dbPath, "SELECT * FROM tbl_activities WHERE is_enabled = 1;").Rows)
            {
                var def = ActivityDefinition.FromDataRow(row);
                _catalog[def.activityCode] = def;
            }
            cfg.BindActivityCatalog(_catalog);
            SimEventDatasetLoader.SyncCalendarDaysFromSqliteFile(dbPath);
            SimEventDatasetLoader.SyncNpcPresenceFromSqliteFile(dbPath);
            _dataset = SimEventDatasetLoader.LoadFromSqliteFile(dbPath);
        }

        private SimRunReport Run(int days, int? npcId) => HeadlessSimulationRunner.Run60Days(
            SurveyArchetype.Balanced, _catalog, cfg, days, _dataset,
            npcId.HasValue ? SimDiagnosticProfile.FocusOneNpc(npcId.Value) : null);

        // ponytail: blok yang lebih awal di hari tujuan tidak disimulasikan (lompat ke Siang/Malam tidak
        // membawa efek event Pagi hari itu). Tambah batas per blok di Run60Days kalau itu mulai mengganggu.
        public SimRunReport RunUntil(int day, int? npcId) => day > 1 ? Run(day - 1, npcId) : null;

        /// <summary>Hari dan blok event muncul di simulasi; kalau tidak muncul, hari pertama yang cocok di rentangnya.</summary>
        public (int day, TimeBlock block) FindDay(GameEvent evt)
        {
            int key = evt.npcId ?? 0;
            if (!_fullRuns.TryGetValue(key, out SimRunReport full)) _fullRuns[key] = full = Run(60, evt.npcId);

            var hit = full.eventLog.Find(r => r.eventId == evt.eventId && r.mode == EventLogMode.FULL);
            if (hit != null) return (hit.day, (TimeBlock)(int)hit.block);

            int day = Mathf.Max(1, evt.minDay);
            for (int d = day; d <= evt.maxDay; d++)
            {
                bool workday = CalendarDays.IsWorkday(d);
                if (evt.dayType == "Workday" && !workday) continue;
                if (evt.dayType == "Weekend" && workday) continue;
                day = d;
                break;
            }
            if (!Enum.TryParse(evt.timeBlock, out TimeBlock block))
                block = evt.GetTriggerPoint() == EventTriggerPoint.END_OF_DAY ? TimeBlock.Malam : TimeBlock.Siang;
            return (day, block);
        }
    }

    private static void WriteSession(string dbPath, SimRunReport past, BalanceConfig cfg, int day, TimeBlock block, GameEvent evt)
    {
        SimState s = past != null ? past.finalState : SimState.CreateNewGame(cfg);
        var flags = past != null
            ? new Dictionary<string, int>(past.finalFlags, StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        flags["prologue_completed"] = 1;
        // Simulator menyimpan dua ini di SimState, runtime di flag
        if (s.rumorLevel3ExplodedOnce) flags[SocialManager.FlagRumorExploded] = 1;
        if (s.socialLockUntilDay > 0) flags[SocialManager.FlagRumorSocialLockUntil] = s.socialLockUntilDay;

        using (var conn = OpenConnection(dbPath))
        using (var tx = conn.BeginTransaction())
        {
            void Run(string sql, params object[] args)
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = sql;
                    for (int i = 0; i < args.Length; i++) cmd.Parameters.AddWithValue("@" + i, args[i]);
                    cmd.ExecuteNonQuery();
                }
            }

            Run("UPDATE tbl_player_profile SET current_day=@0, current_time_block=@1, global_rumor_level=@2, snack_stock=@3, " +
                "apps_learned=@4, greeting_triggered_today=0 WHERE player_id=1;",
                day, block.ToString(), s.globalRumorLevel, s.snackStock, string.Join(",", s.appsLearned));
            Run("UPDATE tbl_player_stats SET physical_health=@0, mental_health=@1, language_proficiency=@2, cultural_etiquette=@3, " +
                "academic_theoretical=@4, academic_practical=@5, is_burned_out=@6, app_literacy=@7 WHERE player_id=1;",
                s.ph, s.mh, s.lp, s.ce, s.at, s.ap, s.isBurnedOut ? 1 : 0, s.appLiteracy);

            foreach (SimNpcRelation r in s.relations)
            {
                // Event yang menuntut NPC sudah dikenal: anggap sudah dikenal walau simulasi belum bertemu
                int affection = evt != null && evt.npcId == r.npcId ? Mathf.Max(r.affectionState, evt.minAffectionState) : r.affectionState;
                Run("UPDATE tbl_npc_relations SET guanxi_score=@0, loneliness_meter=@1, rumor_contribution=@2, days_since_last_interaction=@3, " +
                    "affection_state=@4, interacted_today=0, indirect_contact_today=0 WHERE player_id=1 AND npc_id=@5;",
                    r.guanxiScore, r.lonelinessMeter, r.rumorContribution, r.daysSinceLastInteract, affection, r.npcId);
            }

            foreach (var kv in flags)
                Run("INSERT OR REPLACE INTO tbl_story_flags (flag_name, flag_value, unlocked_day, description) VALUES (@0, @1, @2, 'Lompat Cerita');",
                    kv.Key, kv.Value, day);

            foreach (SimPromise p in s.promises)
                Run("INSERT INTO tbl_promises (player_id, npc_id, created_day, deadline_day, status) VALUES (1, @0, @1, @2, @3);",
                    p.npcId, p.createdDay, p.deadlineDay, p.status);

            if (past != null)
            {
                foreach (SimEventLogRecord r in past.eventLog)
                    Run("INSERT INTO tbl_event_log (event_id, day, time_block, trigger_point, mode_played, start_node_id) VALUES (@0, @1, @2, @3, @4, @5);",
                        r.eventId, r.day, r.block.ToString(), r.triggerPoint.ToString(), r.mode.ToString(), r.startNodeId);
                // Aturan yang sama dengan EventManager.CompleteEvent
                Run("UPDATE tbl_events SET is_completed=1 WHERE repeat_mode='ONCE' AND is_repeatable=0 " +
                    "AND event_id IN (SELECT event_id FROM tbl_event_log WHERE mode_played='FULL');");
            }
            tx.Commit();
        }
    }

    // =========================================================================
    // PEMULIHAN DB SETELAH PLAY BERHENTI
    // =========================================================================
    [InitializeOnLoadMethod]
    private static void Init()
    {
        // Proses import worker juga menjalankan ini dan bisa memulihkan DB di tengah sesi lompat
        if (AssetDatabase.IsAssetImportWorkerProcess()) return;

        EditorApplication.playModeStateChanged += change =>
        {
            if (change == PlayModeStateChange.EnteredEditMode) RestoreDatabase();
        };
        // Editor sebelumnya crash di tengah sesi lompat
        if (!EditorApplication.isPlayingOrWillChangePlaymode) RestoreDatabase();
    }

    private static void RestoreDatabase()
    {
        if (!File.Exists(BackupDb)) return;

        SessionState.EraseBool(KeyPending);
        EditorSceneManager.playModeStartScene = null;
        PlayerPrefs.SetInt("IsNewGamePrologue", SessionState.GetInt(KeyOldPrologue, 0));
        PlayerPrefs.Save();
        try
        {
            foreach (var db in Resources.FindObjectsOfTypeAll<DatabaseManager>()) db.CloseConnection();
            SQLiteConnection.ClearAllPools();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            DatabaseManager.MoveDatabaseFiles(BackupDb, RuntimeDb);
            Debug.Log("<color=green>[Lompat Cerita]</color> Database dikembalikan seperti sebelum lompatan.");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[Lompat Cerita] Database belum bisa dikembalikan; cadangannya aman di {BackupDb} dan dicoba lagi saat script dimuat ulang. {ex.Message}");
        }
    }

    // =========================================================================
    // SQLITE
    // =========================================================================
    private static SQLiteConnection OpenConnection(string dbPath)
    {
        var conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;FailIfMissing=True;");
        conn.Open();
        return conn;
    }

    private static DataTable Query(string dbPath, string sql)
    {
        var table = new DataTable();
        using (var conn = OpenConnection(dbPath))
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = sql;
            using (var reader = cmd.ExecuteReader()) table.Load(reader);
        }
        return table;
    }

    private static void Execute(string dbPath, string sql)
    {
        using (var conn = OpenConnection(dbPath))
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }

    public static List<GameEvent> LoadEvents(string dbPath) =>
        Query(dbPath, "SELECT * FROM tbl_events WHERE is_enabled = 1 ORDER BY min_day, event_id;")
            .Rows.Cast<DataRow>().Select(GameEvent.FromDataRow).ToList();
}
#endif
