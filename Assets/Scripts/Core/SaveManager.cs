using System;
using System.Data;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class SaveManager : MonoBehaviour
{
    private static SaveManager _instance;
    public static SaveManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<SaveManager>();
                if (_instance == null)
                {
                    GameObject core = GameObject.Find("GAME_CORE") ?? GameObject.Find("[GAME_CORE]");
                    if (core != null)
                    {
                        _instance = core.AddComponent<SaveManager>();
                    }
                    else
                    {
                        GameObject go = new GameObject("[SaveManager]");
                        _instance = go.AddComponent<SaveManager>();
                    }
                }
            }
            return _instance;
        }
        private set => _instance = value;
    }

    public const int QUICK_SAVE_SLOT = 0;
    private int _lastQuickSaveFrame = -1;
    private int _lastQuickLoadFrame = -1;

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this; // tanpa DontDestroyOnLoad: lihat GameManager.Awake
        }
        else if (_instance != this)
        {
            Destroy(this);
        }
    }

    void Update()
    {
        // Shortcut Keyboard: F5 untuk Quick Save, F6 untuk Quick Load
        if (IsKeyPressed(KeyCode.F5))
        {
            QuickSave();
        }
        else if (IsKeyPressed(KeyCode.F6))
        {
            QuickLoad();
        }
    }

    private bool IsKeyPressed(KeyCode key)
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            switch (key)
            {
                case KeyCode.F5: return kb.f5Key.wasPressedThisFrame;
                case KeyCode.F6: return kb.f6Key.wasPressedThisFrame;
            }
        }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(key);
#else
        return false;
#endif
    }

    // 1. QUICK SAVE (Slot 0)
    public bool QuickSave()
    {
        if (Time.frameCount == _lastQuickSaveFrame) return false;
        _lastQuickSaveFrame = Time.frameCount;

        bool saved = SaveGame(QUICK_SAVE_SLOT, "Quick Save");
        if (saved)
        {
            Debug.Log("<color=yellow>[SAVE SYSTEM]</color> Quick Save berhasil disimpan ke Slot 0 (Shortcut F5).");
        }
        if (HUDController.Instance != null)
        {
            HUDController.Instance.ShowToastNotification(
                saved ? "[F5] Quick Save Berhasil Disimpan (Slot 0)"
                : IsDialogueBusy() ? "[F5] Tidak bisa menyimpan saat dialog berlangsung"
                : "[F5] Quick Save gagal (lihat Console)");
        }
        return saved;
    }

    // 2. QUICK LOAD (Slot 0)
    public bool QuickLoad()
    {
        if (Time.frameCount == _lastQuickLoadFrame) return false;
        _lastQuickLoadFrame = Time.frameCount;

        bool loaded = false;
        string toast;
        if (!HasSaveData(QUICK_SAVE_SLOT))
        {
            Debug.LogWarning("[SAVE SYSTEM] Data Quick Save (Slot 0) tidak ditemukan!");
            toast = "[F6] Gagal: Belum Ada Data Quick Save";
        }
        else if (IsDialogueBusy())
        {
            toast = "[F6] Tidak bisa memuat saat dialog berlangsung";
        }
        else
        {
            loaded = LoadGame(QUICK_SAVE_SLOT);
            toast = loaded ? "[F6] Quick Save Berhasil Dimuat (Slot 0)" : "[F6] Quick Load gagal (lihat Console)";
            if (loaded) Debug.Log("<color=green>[SAVE SYSTEM]</color> Quick Save (Slot 0) berhasil dimuat (Shortcut F6).");
        }

        if (HUDController.Instance != null)
        {
            HUDController.Instance.ShowToastNotification(toast);
        }
        return loaded;
    }

    // Save/Load di tengah dialog meninggalkan callback dialog lama (penutup prolog/event) yang
    // kemudian berjalan di atas state hasil load — mis. F6 saat prolog mereset hari ke 1 —
    // dan menyimpan state tanpa posisi dialognya. Karena itu keduanya ditolak selama dialog.
    private static bool IsDialogueBusy()
    {
        DialogueUIController ui = DialogueUIController.Instance;
        bool panelOpen = ui != null && ui.dialoguePanel != null && ui.dialoguePanel.activeSelf;
        return panelOpen || (DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive);
    }

    // Meng-escape tanda kutip tunggal agar string yang disisipkan ke SQL literal
    // (mis. judul slot) tidak memutus statement dan membatalkan transaksi.
    private static string Esc(string s) => s?.Replace("'", "''") ?? "";

    // 3. Simpan Permainan ke Slot Tertentu (Slot 0: Quick Save, Slot 1-5: Manual Slot)
    /// <returns>True hanya jika transaksi simpan benar-benar commit.</returns>
    public bool SaveGame(int slotId, string slotTitle)
    {
        if (IsDialogueBusy())
        {
            Debug.LogWarning($"[SAVE] Slot {slotId} tidak disimpan: dialog sedang berlangsung.");
            return false;
        }

        if (PlayerStats.Instance == null || GameManager.Instance == null || SocialManager.Instance == null)
        {
            Debug.LogError("[SAVE ERROR] Komponen Core (PlayerStats / GameManager / SocialManager) belum siap!");
            return false;
        }

        int day = GameManager.Instance.currentDay;
        string block = GameManager.Instance.currentTimeBlock.ToString();
        string weather = GameManager.Instance.currentWeather.ToString();
        int greetingFlag = GameManager.Instance.greetingTriggeredToday ? 1 : 0;
        int ph = PlayerStats.Instance.physicalHealth;
        int mh = PlayerStats.Instance.mentalHealth;
        int lang = PlayerStats.Instance.languageProficiency;
        int etiq = PlayerStats.Instance.culturalEtiquette;
        int theo = PlayerStats.Instance.academicTheoretical;
        int prac = PlayerStats.Instance.academicPractical;
        int appLit = PlayerStats.Instance.appLiteracy;
        int snackStock = PlayerStats.Instance.snackStock;
        string appsLearned = Esc(PlayerStats.Instance.GetAppsLearnedCsv());
        string dailyActions = ActivityExecutor.Instance != null ? Esc(ActivityExecutor.Instance.GetDailyTrackingCsv()) : "";
        int burnedOut = PlayerStats.Instance.isBurnedOut ? 1 : 0;
        int rumorLevel = SocialManager.Instance.globalRumorLevel;
        string safeTitle = Esc(slotTitle);

        // Buka Transaksi SQL Atomik
        try
        {
            DatabaseManager.Instance.ExecuteTransaction(cmd =>
            {
                // A. Simpan Metadata Slot (termasuk rumor global, cuaca, sapaan pagi, snack_stock, apps_learned)
                cmd.CommandText = $"INSERT OR REPLACE INTO tbl_save_metadata " +
                                  $"(slot_id, slot_title, saved_at, current_day, time_block, ph_snapshot, mh_snapshot, " +
                                  $"global_rumor_level, current_weather, greeting_triggered_today, snack_stock, apps_learned, daily_actions) " +
                                  $"VALUES ({slotId}, '{safeTitle}', datetime('now', 'localtime'), {day}, '{block}', {ph}, {mh}, " +
                                  $"{rumorLevel}, '{weather}', {greetingFlag}, {snackStock}, '{appsLearned}', '{dailyActions}');";
                cmd.ExecuteNonQuery();

                // B. Simpan Stats Devano (termasuk app_literacy)
                cmd.CommandText = $"INSERT OR REPLACE INTO tbl_save_player_stats " +
                                  $"(slot_id, physical_health, mental_health, language_proficiency, cultural_etiquette, academic_theoretical, academic_practical, is_burned_out, app_literacy) " +
                                  $"VALUES ({slotId}, {ph}, {mh}, {lang}, {etiq}, {theo}, {prac}, {burnedOut}, {appLit});";
                cmd.ExecuteNonQuery();

                // C. Simpan Relasi Seluruh NPC (termasuk daysSinceLastInteract & interactedToday)
                cmd.CommandText = $"DELETE FROM tbl_save_npc_relations WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();

                foreach (var rel in SocialManager.Instance.relations)
                {
                    int interactedFlag = rel.interactedToday ? 1 : 0;
                    cmd.CommandText = $"INSERT INTO tbl_save_npc_relations " +
                                      $"(slot_id, npc_id, guanxi_score, loneliness_meter, rumor_contribution, affection_state, " +
                                      $"days_since_last_interaction, interacted_today, indirect_contact_today) " +
                                      $"VALUES ({slotId}, {rel.npcId}, {rel.guanxiScore}, {rel.lonelinessMeter}, {rel.rumorContribution}, {rel.affectionState}, " +
                                      $"{rel.daysSinceLastInteract}, {interactedFlag}, {rel.indirectContactToday});";
                    cmd.ExecuteNonQuery();
                }

                // D. Simpan Story Flags
                cmd.CommandText = $"DELETE FROM tbl_save_story_flags WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"INSERT INTO tbl_save_story_flags (slot_id, flag_name, flag_value, unlocked_day, description) " +
                                  $"SELECT {slotId}, flag_name, flag_value, unlocked_day, description FROM tbl_story_flags;";
                cmd.ExecuteNonQuery();

                // D2. Kompatibilitas tabel lama tbl_save_game_flags.
                // tbl_story_flags (above) is the authoritative source; tbl_game_flags/
                // tbl_save_game_flags are legacy mirrors kept for backward compatibility
                // with older save data and are never read back into gameplay state.
                cmd.CommandText = $"DELETE FROM tbl_save_game_flags WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"INSERT INTO tbl_save_game_flags (slot_id, flag_name, flag_value) " +
                                  $"SELECT {slotId}, flag_name, flag_value FROM tbl_story_flags;";
                cmd.ExecuteNonQuery();

                // E. Simpan Status Completion Events dari tbl_events (source_table = 'tbl_events').
                //    Cermin legacy tbl_game_events dipensiunkan (Fase B): tidak lagi disimpan/dipulihkan.
                cmd.CommandText = $"DELETE FROM tbl_save_game_events WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"INSERT INTO tbl_save_game_events (slot_id, source_table, event_id, is_completed) " +
                                  $"SELECT {slotId}, 'tbl_events', event_id, is_completed FROM tbl_events;";
                cmd.ExecuteNonQuery();

                // F. Simpan Status Milestone Karakter (unlock & completion)
                cmd.CommandText = $"DELETE FROM tbl_save_character_events WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"INSERT INTO tbl_save_character_events (slot_id, event_id, is_unlocked, is_completed) " +
                                  $"SELECT {slotId}, event_id, is_unlocked, is_completed FROM tbl_character_events;";
                cmd.ExecuteNonQuery();

                // G. Simpan Daftar Janji Q11 (tbl_promises -> tbl_save_promises)
                cmd.CommandText = $"DELETE FROM tbl_save_promises WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"INSERT INTO tbl_save_promises (slot_id, npc_id, created_day, deadline_day, status) " +
                                  $"SELECT {slotId}, npc_id, created_day, deadline_day, status FROM tbl_promises WHERE player_id = 1;";
                cmd.ExecuteNonQuery();

                // H. Simpan Riwayat Pemicu Event Persisten (tbl_event_log -> tbl_save_event_log)
                cmd.CommandText = $"DELETE FROM tbl_save_event_log WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"INSERT INTO tbl_save_event_log (slot_id, event_id, day, time_block, trigger_point, mode_played, start_node_id) " +
                                  $"SELECT {slotId}, event_id, day, time_block, trigger_point, mode_played, start_node_id FROM tbl_event_log ORDER BY log_id ASC;";
                cmd.ExecuteNonQuery();
            });

            if (TelemetryLogger.Instance != null)
            {
                TelemetryLogger.Instance.RecordCriticalEvent("GAME_SAVED", $"Pemain menyimpan game ke Slot {slotId} ({slotTitle}) | Hari {day} ({block})");
            }

            Debug.Log($"<color=green>[SAVE SUCCESS]</color> Permainan berhasil disimpan ke Slot {slotId} ({slotTitle}). Hari {day} [{block}].");
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"[SAVE ERROR] Gagal menyimpan ke slot {slotId}: {ex.Message}");
            return false;
        }
    }

    // Struct sementara untuk membawa satu baris relasi NPC dari fase baca ke fase tulis/sinkron.
    private struct SavedRelation
    {
        public int npcId, guanxiScore, lonelinessMeter, rumorContribution, affectionState, daysSinceLastInteract;
        public bool interactedToday;
        public int indirectContactToday;
    }

    // 4. Muat Permainan dari Slot Tertentu
    // Direstrukturisasi menjadi 3 fase: (1) BACA seluruh data slot ke memori lokal,
    // (2) TULIS seluruh state SQLite live dalam SATU transaksi atomik,
    // (3) SINKRON runtime singleton HANYA setelah transaksi commit sukses.
    // Ini menutup celah lama: kegagalan di tengah proses load (mis. saat DELETE tbl_story_flags)
    // tidak lagi meninggalkan database dalam keadaan setengah-pulih tanpa rollback.
    /// <returns>True hanya jika slot berhasil dipulihkan ke database & memori.</returns>
    public bool LoadGame(int slotId)
    {
        if (IsDialogueBusy())
        {
            Debug.LogWarning($"[LOAD] Slot {slotId} tidak dimuat: dialog sedang berlangsung.");
            return false;
        }

        if (!HasSaveData(slotId))
        {
            Debug.LogWarning($"[LOAD WARNING] Slot {slotId} kosong atau tidak ditemukan.");
            return false;
        }

        try
        {
            // Reset riwayat backlog saat memuat save game
            if (DialogueBacklogManager.Instance != null)
            {
                DialogueBacklogManager.Instance.ClearHistory();
            }

            // =====================================================================
            // FASE 1: BACA — seluruh query, tidak ada tulis di fase ini.
            // =====================================================================
            int day = 1;
            string block = "Pagi";
            string weather = "Cerah";
            int greetingFlag = 0;
            int rumorLevel = 0;
            int snackStock = 5;
            string appsLearned = "";
            string dailyActions = "";

            string qMeta = $"SELECT * FROM tbl_save_metadata WHERE slot_id = {slotId};";
            DataTable dtMeta = DatabaseManager.Instance.ExecuteQuery(qMeta);
            if (dtMeta == null || dtMeta.Rows.Count == 0)
            {
                Debug.LogError($"[LOAD ERROR] Metadata slot {slotId} tidak ditemukan.");
                return false;
            }

            DataRow metaRow = dtMeta.Rows[0];
            day = Convert.ToInt32(metaRow["current_day"]);
            block = metaRow["time_block"].ToString();
            if (dtMeta.Columns.Contains("global_rumor_level") && metaRow["global_rumor_level"] != DBNull.Value)
                rumorLevel = Convert.ToInt32(metaRow["global_rumor_level"]);
            if (dtMeta.Columns.Contains("current_weather") && metaRow["current_weather"] != DBNull.Value)
                weather = metaRow["current_weather"].ToString();
            if (dtMeta.Columns.Contains("greeting_triggered_today") && metaRow["greeting_triggered_today"] != DBNull.Value)
                greetingFlag = Convert.ToInt32(metaRow["greeting_triggered_today"]);
            if (dtMeta.Columns.Contains("snack_stock") && metaRow["snack_stock"] != DBNull.Value)
                snackStock = Convert.ToInt32(metaRow["snack_stock"]);
            if (dtMeta.Columns.Contains("apps_learned") && metaRow["apps_learned"] != DBNull.Value)
                appsLearned = metaRow["apps_learned"].ToString();
            if (dtMeta.Columns.Contains("daily_actions"))
                dailyActions = metaRow["daily_actions"].ToString();

            string qStats = $"SELECT * FROM tbl_save_player_stats WHERE slot_id = {slotId};";
            DataTable dtStats = DatabaseManager.Instance.ExecuteQuery(qStats);
            bool hasStats = dtStats != null && dtStats.Rows.Count > 0;
            int ph = 0, mh = 0, lang = 0, etiq = 0, theo = 0, prac = 0, burnedOut = 0, appLit = 0;
            if (hasStats)
            {
                DataRow row = dtStats.Rows[0];
                ph = Convert.ToInt32(row["physical_health"]);
                mh = Convert.ToInt32(row["mental_health"]);
                lang = Convert.ToInt32(row["language_proficiency"]);
                etiq = Convert.ToInt32(row["cultural_etiquette"]);
                theo = Convert.ToInt32(row["academic_theoretical"]);
                prac = Convert.ToInt32(row["academic_practical"]);
                burnedOut = Convert.ToInt32(row["is_burned_out"]);
                if (dtStats.Columns.Contains("app_literacy") && row["app_literacy"] != DBNull.Value)
                    appLit = Convert.ToInt32(row["app_literacy"]);
            }

            string qRel = $"SELECT * FROM tbl_save_npc_relations WHERE slot_id = {slotId};";
            DataTable dtRel = DatabaseManager.Instance.ExecuteQuery(qRel);
            var relations = new System.Collections.Generic.List<SavedRelation>();
            if (dtRel != null)
            {
                foreach (DataRow row in dtRel.Rows)
                {
                    var sr = new SavedRelation
                    {
                        npcId = Convert.ToInt32(row["npc_id"]),
                        guanxiScore = Convert.ToInt32(row["guanxi_score"]),
                        lonelinessMeter = Convert.ToInt32(row["loneliness_meter"]),
                        rumorContribution = Convert.ToInt32(row["rumor_contribution"]),
                        affectionState = Convert.ToInt32(row["affection_state"]),
                        daysSinceLastInteract = 0,
                        interactedToday = false
                    };
                    if (dtRel.Columns.Contains("days_since_last_interaction") && row["days_since_last_interaction"] != DBNull.Value)
                        sr.daysSinceLastInteract = Convert.ToInt32(row["days_since_last_interaction"]);
                    if (dtRel.Columns.Contains("interacted_today") && row["interacted_today"] != DBNull.Value)
                        sr.interactedToday = Convert.ToInt32(row["interacted_today"]) == 1;
                    if (dtRel.Columns.Contains("indirect_contact_today") && row["indirect_contact_today"] != DBNull.Value)
                        sr.indirectContactToday = Convert.ToInt32(row["indirect_contact_today"]);
                    relations.Add(sr);
                }
            }

            // =====================================================================
            // FASE 2: TULIS — satu transaksi atomik mencakup SELURUH tabel live.
            // =====================================================================
            DatabaseManager.Instance.ExecuteTransaction(cmd =>
            {
                // A. Kalender, cuaca, sapaan pagi, snack_stock & apps_learned
                cmd.CommandText = $"UPDATE tbl_player_profile SET current_day = {day}, current_time_block = '{block}', " +
                                  $"current_weather = '{weather}', greeting_triggered_today = {greetingFlag}, " +
                                  $"global_rumor_level = {rumorLevel}, snack_stock = {snackStock}, apps_learned = '{Esc(appsLearned)}' WHERE player_id = 1;";
                cmd.ExecuteNonQuery();

                // B. Parameter Devano (termasuk app_literacy)
                if (hasStats)
                {
                    cmd.CommandText = $"UPDATE tbl_player_stats SET physical_health = {ph}, mental_health = {mh}, " +
                        $"language_proficiency = {lang}, cultural_etiquette = {etiq}, " +
                        $"academic_theoretical = {theo}, academic_practical = {prac}, is_burned_out = {burnedOut}, app_literacy = {appLit} WHERE player_id = 1;";
                    cmd.ExecuteNonQuery();
                }

                // C. Relasi NPC
                foreach (var rel in relations)
                {
                    int interactedFlag = rel.interactedToday ? 1 : 0;
                    cmd.CommandText = $"UPDATE tbl_npc_relations SET guanxi_score = {rel.guanxiScore}, loneliness_meter = {rel.lonelinessMeter}, " +
                        $"rumor_contribution = {rel.rumorContribution}, affection_state = {rel.affectionState}, " +
                        $"days_since_last_interaction = {rel.daysSinceLastInteract}, interacted_today = {interactedFlag}, " +
                        $"indirect_contact_today = {rel.indirectContactToday} " +
                        $"WHERE player_id = 1 AND npc_id = {rel.npcId};";
                    cmd.ExecuteNonQuery();
                }

                // D. Story Flags & kompatibilitas tabel lama.
                // tbl_story_flags is restored first and is what FlagManager reads back into
                // its cache; tbl_game_flags below is the legacy backward-compat mirror,
                // rebuilt from tbl_story_flags and never read back into gameplay.
                cmd.CommandText = "DELETE FROM tbl_story_flags;";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"INSERT INTO tbl_story_flags (flag_name, flag_value, unlocked_day, description) " +
                                  $"SELECT flag_name, flag_value, unlocked_day, description FROM tbl_save_story_flags WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();

                // Menyimpan ditolak selama dialog, jadi setiap slot pasti dibuat setelah prolog.
                // Slot lama belum punya flag ini dan dulu memutar ulang prolog saat dimuat.
                cmd.CommandText = "INSERT OR REPLACE INTO tbl_story_flags (flag_name, flag_value, unlocked_day, description) " +
                                  "VALUES ('prologue_completed', 1, 1, 'Prolog kedatangan selesai');";
                cmd.ExecuteNonQuery();

                cmd.CommandText = "DELETE FROM tbl_game_flags;";
                cmd.ExecuteNonQuery();
                cmd.CommandText = "INSERT INTO tbl_game_flags (flag_name, flag_value) SELECT flag_name, flag_value FROM tbl_story_flags;";
                cmd.ExecuteNonQuery();

                // E. Status Completion Events (tbl_events, yang dibaca EventManager).
                cmd.CommandText = $"UPDATE tbl_events SET is_completed = (" +
                    $"SELECT IFNULL((SELECT is_completed FROM tbl_save_game_events " +
                    $"WHERE tbl_save_game_events.event_id = tbl_events.event_id AND tbl_save_game_events.source_table = 'tbl_events' AND slot_id = {slotId}), 0));";
                cmd.ExecuteNonQuery();

                // F. Status Milestone Karakter (is_unlocked & is_completed)
                cmd.CommandText = $"UPDATE tbl_character_events SET " +
                    $"is_unlocked = (SELECT IFNULL((SELECT is_unlocked FROM tbl_save_character_events " +
                    $"WHERE tbl_save_character_events.event_id = tbl_character_events.event_id AND slot_id = {slotId}), 0)), " +
                    $"is_completed = (SELECT IFNULL((SELECT is_completed FROM tbl_save_character_events " +
                    $"WHERE tbl_save_character_events.event_id = tbl_character_events.event_id AND slot_id = {slotId}), 0));";
                cmd.ExecuteNonQuery();

                // G. Daftar Janji Q11 (tbl_save_promises -> tbl_promises)
                cmd.CommandText = "DELETE FROM tbl_promises WHERE player_id = 1;";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"INSERT INTO tbl_promises (player_id, npc_id, created_day, deadline_day, status) " +
                                  $"SELECT 1, npc_id, created_day, deadline_day, status FROM tbl_save_promises WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();

                // H. Riwayat Pemicu Event Persisten (tbl_save_event_log -> tbl_event_log)
                cmd.CommandText = "DELETE FROM tbl_event_log;";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"INSERT INTO tbl_event_log (event_id, day, time_block, trigger_point, mode_played, start_node_id) " +
                                  $"SELECT event_id, day, time_block, trigger_point, mode_played, start_node_id FROM tbl_save_event_log WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
            });

            // =====================================================================
            // FASE 3: SINKRON RUNTIME — hanya dijalankan setelah transaksi commit sukses.
            // =====================================================================
            // Penanda "Cerita Baru" bisa tertinggal bila game ditutup di tengah prolog; tanpa ini GameManager
            // memutar prolog lalu melempar simpanan yang baru dimuat ke Hari 1.
            PlayerPrefs.SetInt("IsNewGamePrologue", 0);
            PlayerPrefs.Save();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.currentDay = day;
                GameManager.Instance.currentTimeBlock = (TimeBlock)Enum.Parse(typeof(TimeBlock), block);
                if (Enum.TryParse(weather, out WeatherState parsedWeather))
                {
                    GameManager.Instance.currentWeather = parsedWeather;
                }
                GameManager.Instance.greetingTriggeredToday = greetingFlag == 1;
            }

            if (hasStats && PlayerStats.Instance != null)
            {
                PlayerStats.Instance.physicalHealth = ph;
                PlayerStats.Instance.mentalHealth = mh;
                PlayerStats.Instance.languageProficiency = lang;
                PlayerStats.Instance.culturalEtiquette = etiq;
                PlayerStats.Instance.academicTheoretical = theo;
                PlayerStats.Instance.academicPractical = prac;
                PlayerStats.Instance.isBurnedOut = burnedOut == 1;
                PlayerStats.Instance.appLiteracy = appLit;
                PlayerStats.Instance.snackStock = snackStock;
                PlayerStats.Instance.SetAppsLearnedFromCsv(appsLearned);
            }

            if (PromiseManager.Instance != null)
            {
                PromiseManager.Instance.LoadPromisesFromDatabase();
            }

            if (SocialManager.Instance != null)
            {
                SocialManager.Instance.globalRumorLevel = rumorLevel;

                if (SocialManager.Instance.relations != null)
                {
                    foreach (var rel in relations)
                    {
                        var target = SocialManager.Instance.relations.Find(x => x.npcId == rel.npcId);
                        if (target != null)
                        {
                            // Ditugaskan langsung dari data slot (BUKAN via EvaluasiAffectionState),
                            // karena metode itu memicu CheckMilestoneUnlocks yang akan menimpa ulang
                            // is_unlocked milestone yang baru saja dipulihkan pada Fase 2.
                            target.guanxiScore = rel.guanxiScore;
                            target.lonelinessMeter = rel.lonelinessMeter;
                            target.rumorContribution = rel.rumorContribution;
                            target.affectionState = rel.affectionState;
                            target.daysSinceLastInteract = rel.daysSinceLastInteract;
                            target.interactedToday = rel.interactedToday;
                        }
                    }
                }
            }

            // Refresh cache memori FlagManager & reset state rangkaian sementara EventManager
            if (FlagManager.Instance != null)
            {
                FlagManager.Instance.LoadAllFlagsFromDatabase();
            }
            if (EventManager.Instance != null)
            {
                EventManager.Instance.ResetRuntimeSequenceState();
            }

            // Batas harian (sekali sapa per orang, UR-02, UR-03) ikut kembali ke keadaan saat disimpan
            if (ActivityExecutor.Instance != null) ActivityExecutor.Instance.SetDailyTrackingFromCsv(dailyActions);

            // Latar kamar mengikuti blok waktu hasil muat (Siang/Malam)
            if (GameManager.Instance != null) GameManager.Instance.SetBedroomBackground();

            // Sinkronkan Tampilan UI jika aktif
            if (HUDController.Instance != null)
            {
                HUDController.Instance.UpdateHUD();
            }

            if (TelemetryLogger.Instance != null)
            {
                TelemetryLogger.Instance.RecordCriticalEvent("GAME_LOADED", $"Pemain memuat permainan dari Slot {slotId}");
            }

            Debug.Log($"<color=green>[LOAD SUCCESS]</color> Sesi permainan dari Slot {slotId} siap dimainkan. Hari {day} [{block}].");
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"[LOAD ERROR] Gagal memuat data dari slot {slotId}: {ex.Message}");
            return false;
        }
    }

    public bool HasSaveData(int slotId)
    {
        string q = $"SELECT COUNT(*) as count FROM tbl_save_metadata WHERE slot_id = {slotId};";
        DataTable dt = DatabaseManager.Instance.ExecuteQuery(q);
        return dt != null && dt.Rows.Count > 0 && Convert.ToInt32(dt.Rows[0]["count"]) > 0;
    }

    public void DeleteSave(int slotId)
    {
        try
        {
            DatabaseManager.Instance.ExecuteTransaction(cmd =>
            {
                cmd.CommandText = $"DELETE FROM tbl_save_metadata WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"DELETE FROM tbl_save_player_stats WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"DELETE FROM tbl_save_npc_relations WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"DELETE FROM tbl_save_story_flags WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"DELETE FROM tbl_save_game_flags WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"DELETE FROM tbl_save_game_events WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"DELETE FROM tbl_save_character_events WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"DELETE FROM tbl_save_promises WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
                cmd.CommandText = $"DELETE FROM tbl_save_event_log WHERE slot_id = {slotId};";
                cmd.ExecuteNonQuery();
            });
            Debug.Log($"[SAVE SYSTEM] Slot {slotId} berhasil dihapus.");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[DELETE SAVE ERROR] Gagal menghapus slot {slotId}: {ex.Message}");
        }
    }
}
