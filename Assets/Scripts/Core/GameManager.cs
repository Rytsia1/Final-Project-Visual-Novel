using System;
using System.Data;
using System.IO;
using UnityEngine;

public enum TimeBlock
{
    Pagi,
    Siang,
    Malam
}

public enum WeatherState
{
    Cerah,
    Berawan,
    HujanBadai
}

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<GameManager>();
            }
            return _instance;
        }
        private set { _instance = value; }
    }

    [Header("Identitas Sesi")]
    public int playerId = 1;

    [Header("State Manajemen Waktu")]
    public int currentDay = 1;
    public TimeBlock currentTimeBlock = TimeBlock.Pagi;
    public WeatherState currentWeather = WeatherState.Cerah;
    public bool warningTriggeredToday = false;
    public bool greetingTriggeredToday = false;

    [Header("Milestone Akademik")]
    // Ambang batas kelulusan Evaluasi Tengah Semester (Hari ke-30) — dibaca dari BalanceConfig (fallback 50/45)
    public const int PASS_THEORETICAL = 50;
    public const int PASS_PRACTICAL   = 45;
    public static int PassTheoretical => ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config.PassTheory : PASS_THEORETICAL;
    public static int PassPractical   => ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config.PassPractice : PASS_PRACTICAL;
    // Flag pencegah double-trigger: evaluasi hanya berjalan sekali per playthrough
    [HideInInspector] public bool midtermEvaluasiSudahDijalankan = false;

    // Akses praktis status rumor global untuk evaluasi event
    public int globalRumorLevel => SocialManager.Instance != null ? SocialManager.Instance.globalRumorLevel : 0;

    void Awake()
    {
        if (_instance == null)
        {
            // Sengaja tanpa DontDestroyOnLoad: GAME_CORE hidup per-scene, sehingga Start() di bawah
            // selalu memuat ulang hari/stat/relasi dari SQLite setiap scene gameplay dibuka
            // (New Story / Load setelah kembali ke Main Menu tidak lagi memakai state sesi lama).
            _instance = this;
        }
        else if (_instance != this)
        {
            Destroy(this);
        }
    }

    void Start()
    {
        // 0a. Muat katalog aktivitas & konfigurasi balancing + daftar janji sebelum evaluasi hari
        if (ActivityCatalog.Instance != null)
        {
            ActivityCatalog.Instance.ReloadFromDatabase();
        }
        if (PromiseManager.Instance != null)
        {
            PromiseManager.Instance.LoadPromisesFromDatabase();
        }

        // Relasi NPC & rumor harus sudah ada di memori sebelum MulaiHari() mengevaluasi event
        // bersyarat NPC dan sapaan pagi. Urutan Start() antar komponen tidak dijamin, jadi
        // dimuat eksplisit di sini (sama seperti PlayerStats di langkah 2).
        if (SocialManager.Instance != null)
        {
            SocialManager.Instance.MuatRelasiDariDatabase();
            SocialManager.Instance.LoadGlobalRumorFromDatabase();
        }

        // 0. Cek jika ada permintaan load slot tertunda dari Main Menu
        if (PlayerPrefs.HasKey("PENDING_LOAD_SLOT"))
        {
            int pendingSlot = PlayerPrefs.GetInt("PENDING_LOAD_SLOT");
            PlayerPrefs.DeleteKey("PENDING_LOAD_SLOT");
            PlayerPrefs.Save();

            if (SaveManager.Instance != null && SaveManager.Instance.HasSaveData(pendingSlot))
            {
                SaveManager.Instance.LoadGame(pendingSlot);
                SetBedroomBackground();
                if (HUDController.Instance != null)
                {
                    HUDController.Instance.UpdateHUD();
                }
                return;
            }
        }

        // 1. Muat state kalender & waktu dari profil pemain
        LoadGameState();

        // 2. Cegah race condition: Sinkronkan data PlayerStats ke memori terlebih dahulu
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.LoadStatsFromDatabase();
        }
        else
        {
            Debug.LogError("<color=red>[GameManager Error]</color> Instance PlayerStats tidak ditemukan di scene!");
            return;
        }

#if UNITY_EDITOR
        if (StoryJumpWindow.TryRunPendingJump()) return; // putar event pilihan, lewati MulaiHari()
#endif

        // 3. Cek apakah ini sesi New Game atau prolog belum selesai
        bool isNewGamePrologue = PlayerPrefs.GetInt("IsNewGamePrologue", 0) == 1;
        int prologueCompleted = FlagManager.Instance != null ? FlagManager.Instance.GetFlag("prologue_completed", 0) : 0;

        if (isNewGamePrologue || (currentDay == 1 && prologueCompleted == 0))
        {
            MulaiPrologKedatangan();
        }
        else
        {
            // 4. Jalankan siklus hari setelah seluruh data di memori valid
            MulaiHari();
        }
    }

    /// <summary>
    /// Memulai alur dialog Prolog kedatangan mahasiswa internasional di Tiongkok (Day 0).
    /// Mengunci antarmuka Static HUD, mengganti latar suasana, dan memicu dialog Edelweiss.
    /// </summary>
    public void MulaiPrologKedatangan()
    {
        Debug.Log("<color=cyan>[PROLOG]</color> Memulai alur Prolog Kedatangan (Day 0)...");
        MusicPlayer.Play(MusicPlayer.TRACK_PROLOGUE);

        // 1. Kunci dan sembunyikan seluruh antarmuka Static HUD
        if (HUDController.Instance != null)
        {
            HUDController.Instance.SetHUDVisible(false);
        }

        // Direct fail-safe: pastikan panel HUD utama langsung nonaktif
        string[] directHudPanels = new string[] {
            "Panel_TopStats", "Panel_Calendar", "Panel_ActivityGrid", "Btn_OpenPhone", "Btn_Home"
        };
        foreach (string pName in directHudPanels)
        {
            GameObject pGo = GameObject.Find(pName);
            if (pGo != null) pGo.SetActive(false);
        }

        // 2. Tampilkan background latar kedatangan (Hallway Sunset)
        SetPrologueBackground();

        // 3. Jalankan dialog prolog pertama via DialogueManager
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue("D_PROLOGUE_01", OnPrologueCompleted);
        }
        else
        {
            Debug.LogWarning("[GameManager] DialogueManager.Instance tidak ditemukan saat memicu prolog.");
            OnPrologueCompleted();
        }
    }

    /// <summary>
    /// Callback saat seluruh dialog prolog kedatangan selesai.
    /// Menyimpan flag prologue_completed, mengembalikan background kamar, membuka Static HUD, dan memulai Hari 1 Pagi.
    /// </summary>
    public void OnPrologueCompleted()
    {
        Debug.Log("<color=green>[PROLOG SELESAI]</color> Transisi ke siklus resmi Hari 1 - Pagi...");
        MusicPlayer.Play(MusicPlayer.TRACK_GAMEPLAY);

        PlayerPrefs.SetInt("IsNewGamePrologue", 0);
        PlayerPrefs.Save();

        if (FlagManager.Instance != null)
        {
            FlagManager.Instance.SetFlag("prologue_completed", 1, "Prolog kedatangan selesai");
        }

        // Kembalikan background ke kamar asrama pemain
        SetBedroomBackground();

        if (HUDController.Instance != null)
        {
            HUDController.Instance.SetHUDVisible(true);
            HUDController.Instance.UpdateHUD();
        }

        StartDay(1);
    }

    /// <summary>
    /// Memulai hari kalender spesifik secara deterministik.
    /// </summary>
    public void StartDay(int day)
    {
        currentDay = day;
        currentTimeBlock = TimeBlock.Pagi;
        warningTriggeredToday = false;
        greetingTriggeredToday = false;

        // Pastikan background kembali ke suasana kamar saat memulai hari
        SetBedroomBackground();

        SaveGameState();
        MulaiHari();
    }

    private static readonly System.Collections.Generic.Dictionary<string, string> BackgroundFallbacks =
        new System.Collections.Generic.Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Textures/Backgrounds/bg_minimarket_evening",     "Textures/Backgrounds/bg_campus_walkway" },
            { "Textures/Backgrounds/bg_qingdao_oldtown_street", "Textures/Backgrounds/bg_campus_walkway" },
            { "Textures/Backgrounds/bg_qingdao_noodle_shop",    "Textures/Backgrounds/bg_campus_canteen" },
            { "Textures/Backgrounds/bg_qingdao_hill_stairs",    "Textures/Backgrounds/bg_campus_walkway" },
            { "Textures/Backgrounds/bg_teahouse_traditional",   "Textures/Backgrounds/bg_professor_office" },
            { "Textures/Backgrounds/bg_electronics_market",     "Textures/Backgrounds/bg_it_lab" },
            { "Textures/Backgrounds/bg_cafe_boba",              "Textures/Backgrounds/bg_campus_canteen" },
            { "Textures/Backgrounds/bg_art_studio",             "Textures/Backgrounds/bg_classroom_lecture" },
            { "Textures/Backgrounds/bg_campus_clinic",          "Textures/Backgrounds/bg_dorm_lobby" },
            { "Textures/Backgrounds/bg_campus_field_night",     "Textures/Backgrounds/bg_campus_walkway" },
            { "Textures/Backgrounds/bg_autumn_festival",        "Textures/Backgrounds/bg_campus_walkway" },
            { "Textures/Backgrounds/bg_airport_departure",      "Textures/campus_gate_bg" },
            { "Textures/Backgrounds/bg_highspeed_station",      "Textures/campus_gate_bg" },
            { "Textures/Backgrounds/bg_campus_auditorium",      "Textures/Backgrounds/bg_classroom_lecture" },
            { "Textures/Backgrounds/bg_campus_classroom",       "Textures/Backgrounds/bg_classroom_lecture" },
        };

    /// <summary>
    /// Menyelesaikan jalur Resources latar: mendukung peralihan kamar Siang/Malam otomatis
    /// serta fallback aman untuk aset opsional Batch 2/3 yang belum diimpor.
    /// </summary>
    public static string ResolveBackgroundResourcePath(string resPath, TimeBlock timeBlock = TimeBlock.Pagi)
    {
        if (string.IsNullOrWhiteSpace(resPath))
            return "Textures/ingame_bedroom_bg";

        string trimmed = resPath.Trim();

        if (string.Equals(trimmed, "Textures/ingame_bedroom_bg", StringComparison.OrdinalIgnoreCase) &&
            timeBlock == TimeBlock.Malam &&
            Resources.Load<Sprite>("Textures/Backgrounds/bg_dorm_room_night") != null)
        {
            return "Textures/Backgrounds/bg_dorm_room_night";
        }

        if (Resources.Load<Sprite>(trimmed) != null)
            return trimmed;

        if (BackgroundFallbacks.TryGetValue(trimmed, out string fallback) &&
            Resources.Load<Sprite>(fallback) != null)
        {
            return fallback;
        }

        if (Resources.Load<Sprite>("Textures/Backgrounds/bg_campus_walkway") != null)
            return "Textures/Backgrounds/bg_campus_walkway";

        return "Textures/ingame_bedroom_bg";
    }

    public void SetPrologueBackground()
    {
        SetCustomBackground("Textures/campus_gate_bg");
    }

    public void SetCampusBackground()
    {
        SetCustomBackground("Textures/Backgrounds/bg_campus_walkway");
    }

    public void SetBedroomBackground()
    {
        string path = currentTimeBlock == TimeBlock.Malam
            ? "Textures/Backgrounds/bg_dorm_room_night"
            : "Textures/ingame_bedroom_bg";
        SetBackgroundTexture(ResolveBackgroundResourcePath(path, currentTimeBlock));
    }

    public void SetCustomBackground(string resPath)
    {
        if (!string.IsNullOrEmpty(resPath))
        {
            SetBackgroundTexture(ResolveBackgroundResourcePath(resPath, currentTimeBlock));
        }
    }

    public void SetVenueBackground(int venueId)
    {
        string path;
        switch (venueId)
        {
            case 1: path = "Textures/Backgrounds/bg_campus_canteen"; break;
            case 2: path = "Textures/Backgrounds/bg_electronics_market"; break;
            case 3: path = "Textures/Backgrounds/bg_teahouse_traditional"; break;
            case 4: path = "Textures/Backgrounds/bg_library"; break;
            case 5: path = "Textures/Backgrounds/bg_cafe_boba"; break;
            default: path = "Textures/Backgrounds/bg_campus_walkway"; break;
        }
        SetCustomBackground(path);
    }

    public void SetActivityBackground(string activityCode)
    {
        if (string.IsNullOrEmpty(activityCode))
        {
            SetCampusBackground();
            return;
        }

        switch (activityCode.ToUpperInvariant())
        {
            case "SO-90": SetCustomBackground("Textures/Backgrounds/bg_professor_office"); break;
            case "SO-01": SetCustomBackground("Textures/Backgrounds/bg_campus_canteen"); break;
            case "AK-01":
            case "AK-02": SetCustomBackground("Textures/Backgrounds/bg_classroom_lecture"); break;
            case "AK-03":
            case "AK-04": SetCustomBackground("Textures/Backgrounds/bg_library"); break;
            case "AK-05":
            case "AK-06": SetCustomBackground("Textures/Backgrounds/bg_it_lab"); break;
            case "UR-01":
            case "UR-02":
            case "UR-03": SetCustomBackground("Textures/Backgrounds/bg_dorm_lobby"); break;
            case "UR-04": SetCustomBackground("Textures/Backgrounds/bg_campus_clinic"); break;
            case "PU-01":
            case "PU-02":
            case "PU-03": SetBedroomBackground(); break;
            default:      SetCampusBackground(); break;
        }
    }

    /// <summary>
    /// Menggeser blok waktu langsung ke Malam (dipakai event 2-slot seperti Hari 6 Kota Lama / SO-07)
    /// tanpa memicu evaluasi event ulang atau rutinitas pagi.
    /// </summary>
    public void AdvanceDirectlyToEvening()
    {
        currentTimeBlock = TimeBlock.Malam;
        SetBedroomBackground();
        SaveGameState();

        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.LogActionSnapshot("Transisi Waktu: Malam (Event 2-Slot)");
        }

        if (HUDController.Instance != null)
        {
            HUDController.Instance.SetHUDVisible(true);
            HUDController.Instance.UpdateHUD();
        }
    }

    /// <summary>
    /// Menutup hari langsung setelah event 2-blok (Siang + Malam, mis. ST-EA3) tanpa membuka blok Malam
    /// maupun memicu BLOCK_START Malam hari itu, lalu menjalankan evaluasi akhir hari menuju Pagi berikutnya.
    /// </summary>
    public void AdvanceDirectlyToEndOfDay()
    {
        currentTimeBlock = TimeBlock.Malam;
        EvaluasiAkhirHari(sleptEarly: false);
    }

    // Latar dimuat hanya lewat Resources (Assets/Resources/Textures) supaya jalurnya identik
    // di Editor dan di build; jalur AssetDatabase lama membuat latar hanya berganti di Editor.
    private void SetBackgroundTexture(string resPath)
    {
        GameObject bgObj = GameObject.Find("Img_Background");
        if (bgObj == null) return;

        UnityEngine.UI.Image bgImg = bgObj.GetComponent<UnityEngine.UI.Image>();
        Sprite spBg = Resources.Load<Sprite>(resPath);
        if (bgImg != null && spBg != null)
        {
            bgImg.sprite = spBg;
        }
        else
        {
            Debug.LogWarning($"[GameManager] Latar '{resPath}' tidak ditemukan di Resources atau Img_Background tanpa komponen Image.");
        }
    }

    // Membaca progres kalender dari tabel tbl_player_profile
    public void LoadGameState()
    {
        string query = $"SELECT current_day, current_time_block, current_weather, greeting_triggered_today " +
                       $"FROM tbl_player_profile WHERE player_id = {playerId};";
        DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);

        if (dt != null && dt.Rows.Count > 0)
        {
            DataRow row = dt.Rows[0];
            currentDay = Convert.ToInt32(row["current_day"]);
            string blockStr = row["current_time_block"].ToString();
            currentTimeBlock = (TimeBlock)Enum.Parse(typeof(TimeBlock), blockStr);

            if (dt.Columns.Contains("current_weather") && row["current_weather"] != DBNull.Value)
            {
                string weatherStr = row["current_weather"].ToString();
                if (Enum.TryParse(weatherStr, out WeatherState parsedWeather))
                {
                    currentWeather = parsedWeather;
                }
            }

            if (dt.Columns.Contains("greeting_triggered_today") && row["greeting_triggered_today"] != DBNull.Value)
            {
                greetingTriggeredToday = Convert.ToInt32(row["greeting_triggered_today"]) == 1;
            }
        }
        else
        {
            Debug.LogError($"<color=red>[GameManager Error]</color> Profil player_id {playerId} tidak ditemukan di tbl_player_profile!");
        }
    }

    // Konversi angka hari (1-60) ke nama hari (Hari 1 = Senin, Hari 7 = Minggu, berulang)
    public string GetDayName()
    {
        string[] namaHari = { "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu", "Minggu" };
        int index = (currentDay - 1) % 7;
        if (index < 0) index = 0;
        return namaHari[index];
    }

    // Format gabungan untuk HUD: "HARI 01 - SENIN"
    // Jam tampilan per blok waktu (HUD & ponsel)
    public string GetClockText()
    {
        switch (currentTimeBlock)
        {
            case TimeBlock.Pagi: return "08.30";
            case TimeBlock.Malam: return "20.15";
            default: return "11.30";
        }
    }

    // Hari 1 = Senin, 14 September 2026
    public DateTime GetCalendarDate()
    {
        return new DateTime(2026, 9, 14).AddDays(currentDay - 1);
    }

    // Nama bulan Indonesia ditulis langsung (tidak bergantung data kultur "id-ID" di build)
    private static readonly string[] NamaBulan = { "Januari", "Februari", "Maret", "April", "Mei", "Juni",
        "Juli", "Agustus", "September", "Oktober", "November", "Desember" };

    // "14 Sep" atau "14 September"
    public string GetDateText(bool fullMonth = false)
    {
        DateTime d = GetCalendarDate();
        string bulan = NamaBulan[d.Month - 1];
        return $"{d.Day} {(fullMonth ? bulan : bulan.Substring(0, 3))}";
    }

    public string GetFormattedDay()
    {
        string dayPadded = currentDay < 10 ? $"0{currentDay}" : $"{currentDay}";
        return $"HARI {dayPadded} - {GetDayName().ToUpper()}";
    }

    // Evaluasi kalender berdasarkan tbl_calendar_days (mencakup hari libur nasional & 调休)
    public bool IsWorkday()
    {
        return Tokimemo.Simulation.CalendarDays.IsWorkday(currentDay, warnLogger: msg => Debug.LogWarning(msg));
    }

    // Sistem cuaca harian deterministik berbasis tbl_weather_calendar (Fase 7c).
    // GameManager tetap memutuskan kapan cuaca diperbarui dan efek samping flag-nya.
    public void RollDailyWeather()
    {
        currentWeather = WeatherSystem.GetWeatherForDay(currentDay);

        if (FlagManager.Instance != null)
        {
            FlagManager.Instance.SetFlag("weather_thunderstorm", currentWeather == WeatherState.HujanBadai ? 1 : 0, "Kondisi badai petir");
        }

        Debug.Log($"<color=cyan>[CUACA HARIAN]</color> Hari {currentDay} ({GetDayName()}): <b>{currentWeather}</b>");
    }

    // Titik awal setiap hari baru
    public void MulaiHari()
    {
        Debug.Log($"<color=green>=== MEMULAI {GetFormattedDay()} ({currentTimeBlock}) ===</color>");

        // Roll cuaca harian jika di blok Pagi & cek jendela pengambilan kartu izin (UR-06 / EV-01d)
        if (currentTimeBlock == TimeBlock.Pagi)
        {
            RollDailyWeather();
            SyncCardCollectionFlagsForMorning();
            EventActionRunner.SyncCalendarHudBadgesForDay(currentDay);
        }

        // Sinkronkan latar kamar asrama dengan blok waktu aktif sebelum evaluasi event
        SetBedroomBackground();

        // 0. Prioritas Tertinggi: ST-MS5B, epilog dan ending (Hari ke-60); memakai seluruh hari
        if (currentDay == 60 && currentTimeBlock == TimeBlock.Pagi)
        {
            if (RelationshipProgressionManager.Instance != null)
            {
                RelationshipProgressionManager.Instance.OnEndingReached -= KembaliKeMenuSetelahEnding;
                RelationshipProgressionManager.Instance.OnEndingReached += KembaliKeMenuSetelahEnding;
                RelationshipProgressionManager.Instance.PlayEndingAtDay60();
            }
            return;
        }

        // 0b. Awal ST-MS5 (Hari 58 Pagi): ending sementara Tabel 3.11 (sekali)
        if (currentDay == Tokimemo.Simulation.Ms5Rules.PRESENTATION_DAY && currentTimeBlock == TimeBlock.Pagi &&
            RelationshipProgressionManager.Instance != null && FlagManager.Instance != null &&
            !FlagManager.Instance.GetAllFlags().ContainsKey(RelationshipProgressionManager.FlagEndingProvisional))
        {
            RelationshipProgressionManager.Instance.EvaluateProvisionalEndingAtDay58();
        }

        // 1. Evaluasi Data-Driven Event Condition Engine (tbl_events)
        if (EventManager.Instance != null && EventManager.Instance.TryTriggerEligibleEvent())
        {
            return; // Tahan aktivitas otonom hingga dialog event selesai
        }

        // 2. Pengecekan Dynamic Morning Greeting (Tokimeki Memorial Style) jika tidak ada interupsi event
        if (currentTimeBlock == TimeBlock.Pagi && !greetingTriggeredToday)
        {
            if (MorningGreetingManager.Instance != null && MorningGreetingManager.Instance.TryTriggerMorningGreeting())
            {
                greetingTriggeredToday = true;
                return; // Biarkan pemain membaca dialog sapaan sebelum masuk ke rutinitas harian
            }
        }

        // 3. Rutinitas Normal: Kelas Wajib di Hari Kerja / Otonomi Pemain di Akhir Pekan
        LanjutRutinitasPagi();
    }

    private static void KembaliKeMenuSetelahEnding(string code, string title) => LoadingScreen.Load("MainMenuScene");

    // Melanjutkan jadwal pagi setelah sapaan atau interupsi selesai
    public void LanjutRutinitasPagi()
    {
        if (IsWorkday() && currentTimeBlock == TimeBlock.Pagi)
        {
            EksekusiKelasWajib();
        }
        else
        {
            Debug.Log($"<color=cyan>[Otonomi Pemain]</color> Blok waktu aktif: {currentTimeBlock}. Silakan pilih aktivitas.");
        }

        if (HUDController.Instance != null)
        {
            HUDController.Instance.UpdateHUD();
        }
    }

    // Aktivitas Akademik Wajib Pagi (katalog AK-01 via locked_slot_rule, kecuali Sakit -> IZ-01/02/03)
    private void EksekusiKelasWajib()
    {
        var statuses = PlayerStats.Instance != null
            ? PlayerStats.Instance.GetActiveStatuses()
            : Tokimemo.Simulation.StatusFlag.None;

        if ((statuses & Tokimemo.Simulation.StatusFlag.Sick) != 0)
        {
            Debug.LogWarning("<color=orange>[Status Sakit]</color> Kondisi fisik kritis (PH < ambang Sakit). Kelas wajib pagi diganti pilihan izin (IZ-01 / IZ-02 / IZ-03).");
            if (HUDController.Instance != null)
            {
                HUDController.Instance.UpdateHUD();
                HUDController.Instance.ShowToastNotification("Kamu sedang Sakit! Pilih cara izin kuliah pagi.");
            }
            if (DynamicActivityMenuUI.Instance != null)
            {
                DynamicActivityMenuUI.Instance.ShowSickIzinPrompt();
            }
            return;
        }

        var lockedDef = ActivityCatalog.Instance != null
            ? ActivityCatalog.Instance.FindByLockedSlotRule("workday_pagi")
            : null;
        string code = lockedDef != null ? lockedDef.activityCode : "AK-01";

        Debug.Log($"<color=orange>[Jadwal Wajib]</color> Menjalankan jadwal pagi terkunci ({code}) melalui ActivityExecutor.");
        if (ActivityExecutor.Instance != null)
        {
            ActivityExecutor.Instance.TryExecute(code);
        }
    }

    // Perpindahan blok waktu sekuensial: Pagi -> Siang -> Malam -> Evaluasi Akhir Hari (begadang)
    public void GeserWaktu()
    {
        if (currentTimeBlock == TimeBlock.Pagi)
        {
            currentTimeBlock = TimeBlock.Siang;
            Debug.Log($"<color=yellow>[Waktu Bergeser]</color> Memasuki blok: {currentTimeBlock}");
        }
        else if (currentTimeBlock == TimeBlock.Siang)
        {
            currentTimeBlock = TimeBlock.Malam;
            Debug.Log($"<color=yellow>[Waktu Bergeser]</color> Memasuki blok: {currentTimeBlock}");
        }
        else if (currentTimeBlock == TimeBlock.Malam)
        {
            // Blok Malam dipakai aktivitas lain -> berakhir otomatis dengan pemulihan begadang (sleptEarly = false)
            EvaluasiAkhirHari(sleptEarly: false);
            return; // EvaluasiAkhirHari akan menangani reset blok waktu ke Pagi
        }

        // Perbarui latar kamar asrama mengikuti blok waktu baru (Siang vs Malam) jika dialog tidak sedang aktif
        if (DialogueManager.Instance == null || !DialogueManager.Instance.isDialogueActive)
        {
            SetBedroomBackground();
        }

        SaveGameState();

        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.LogActionSnapshot($"Transisi Waktu: {currentTimeBlock}");
        }

        if (HUDController.Instance != null)
        {
            HUDController.Instance.UpdateHUD();
        }

        // Aturan Burnout Hari 4 (day4_dua_wajah_v2.md): jika Burnout aktif saat transisi Siang -> Malam Hari 4,
        // pasang flag d4_ditunda agar event 104 mundur ke transisi Siang -> Malam non-Burnout berikutnya.
        if (currentDay == 4 && currentTimeBlock == TimeBlock.Malam &&
            PlayerStats.Instance != null && PlayerStats.Instance.isBurnedOut &&
            EventManager.Instance != null && !EventManager.Instance.IsEventCompleted(104))
        {
            if (FlagManager.Instance != null)
            {
                FlagManager.Instance.SetFlag("d4_ditunda", 1, "Event Hari 4 (Dua Wajah) ditunda karena status Burnout");
            }
        }

        // Evaluasi Data-Driven Event Condition Engine saat memasuki blok waktu baru
        if (EventManager.Instance != null && EventManager.Instance.TryTriggerEligibleEvent())
        {
            return;
        }

        // Eksekusi aktivitas paksa (FORCE_ACTIVITY_NEXT_BLOCK, mis. UR-01/UR-06 Siang atau SO-05/SO-06 Malam)
        if (EventActionRunner.TryExecutePendingForcedActivity())
        {
            return;
        }

        // Putar dialog tertunda blok berikutnya (DEFER_DIALOGUE_NEXT_BLOCK, mis. EV-1410c)
        if (EventActionRunner.TryExecutePendingDeferredDialogue())
        {
            return;
        }
    }

    // =========================================================
    // MILESTONE: EVALUASI TENGAH SEMESTER (HARI KE-30)
    // =========================================================
    /// <summary>
    /// Jalur manual/debug (alur normal: event 1001 lewat EventManager.ExecuteEvent). Membandingkan stat akademik
    /// Devano terhadap ambang batas kelulusan, lalu memulai dialog node 5001.
    /// Reward/penalti diproses dari tbl_dialogue_options melalui DialogueManager
    /// setelah pemain memilih opsi di node 5002 (lulus) atau 5003 (gagal).
    /// </summary>
    public void EksekusiEvaluasiTengahSemester()
    {
        if (!SiapkanEvaluasiTengahSemester()) return;

        if (DialogueManager.Instance != null)
            DialogueManager.Instance.StartDialogue(5001);
    }

    /// <summary>
    /// Menghitung hasil UTS, menerapkan reward/penalti (AcademicEvaluationSystem), lalu
    /// mengarahkan opsi 5011 di node 5001 ke node 5002 (lulus) atau 5003 (probation).
    /// Dipanggil EventManager tepat sebelum dialog event UTS (ID 1001) dibuka, dan oleh
    /// EksekusiEvaluasiTengahSemester() untuk jalur menu debug.
    /// </summary>
    /// <returns>False jika evaluasi dibatalkan (sudah di-log oleh AcademicEvaluationSystem).</returns>
    public bool SiapkanEvaluasiTengahSemester()
    {
        bool? lulus = AcademicEvaluationSystem.EvaluateMidterm();
        if (lulus == null) return false;

        int targetNode = lulus.Value ? 5002 : 5003;
        DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_dialogue_options SET next_node_id = {targetNode} WHERE option_id = 5011;");
        return true;
    }

    // Eksekusi penalti Burnout: Melewatkan seluruh blok waktu aktif hari ini
    public void EksekusiBurnoutLock()
    {
        Debug.LogWarning("<color=red>[BURNOUT LOCK]</color> Devano dipaksa istirahat di kamar asrama seharian penuh. Semua aktivitas terkunci.");

        // Pemberitahuan ke pemain datang dari event STATUS_ONSET 2 (PH habis) dan 3 (MH habis)

        // Kunci tombol aktivitas di HUD
        if (HUDController.Instance != null)
        {
            if (HUDController.Instance.btnStudyLanguage != null) HUDController.Instance.btnStudyLanguage.interactable = false;
            if (HUDController.Instance.btnLunchWithNPC != null) HUDController.Instance.btnLunchWithNPC.interactable = false;
            if (HUDController.Instance.btnMeetLecturer != null) HUDController.Instance.btnMeetLecturer.interactable = false;
            if (HUDController.Instance.btnSleep != null) HUDController.Instance.btnSleep.interactable = true;
        }
    }

    // Evaluasi Akhir Hari (Malam -> Tidur -> Pagi Hari Berikutnya)
    public void EvaluasiAkhirHari(bool sleptEarly = true)
    {
        // Bila PU-01 / Burnout mengakhiri hari sebelum Siang/Malam, picu Main Story wajib di blok tersisa terlebih dulu
        if (sleptEarly && currentTimeBlock != TimeBlock.Malam && EventManager.Instance != null &&
            EventManager.Instance.TryTriggerSkippedMainStoryBeforeSleep(() => EvaluasiAkhirHari(sleptEarly)))
        {
            return;
        }

        // Titik cek END_OF_DAY (07_EVENT.md bagian 2): sebelum ProsesAkhirHari dan pemulihan tidur
        if (EventManager.Instance != null &&
            EventManager.Instance.TryTriggerEligibleEvent(
                Tokimemo.Simulation.EventTriggerPoint.END_OF_DAY,
                null,
                () => ContinueEvaluasiAkhirHari(sleptEarly)))
        {
            return;
        }

        ContinueEvaluasiAkhirHari(sleptEarly);
    }

    private void ContinueEvaluasiAkhirHari(bool sleptEarly)
    {
        Debug.Log($"<color=purple>=== EVALUASI AKHIR HARI {currentDay} (Tidur Awal: {sleptEarly}) ===</color>");

        var cfg = ActivityCatalog.Instance != null
            ? ActivityCatalog.Instance.Config
            : Tokimemo.Simulation.BalanceConfig.CreateDefaults();

        // 0. Evaluasi kondisi sebelum SocialManager.ProsesAkhirHari() me-reset flag interactedToday:
        //    Jika Hari 4 berakhir sebelum Event 104 (Dua Wajah) sempat berjalan (mis. tidur darurat Burnout di Pagi/Siang),
        //    tandai d4_ditunda = 1 agar dipicu pada transisi Siang -> Malam non-Burnout berikutnya.
        if (currentDay == 4 && EventManager.Instance != null && !EventManager.Instance.IsEventCompleted(104))
        {
            if (FlagManager.Instance != null && !FlagManager.Instance.HasFlag("d4_ditunda", 1))
            {
                FlagManager.Instance.SetFlag("d4_ditunda", 1, "Event Hari 4 (Dua Wajah) ditunda karena hari berakhir sebelum transisi Siang->Malam");
            }
        }

        //    a) Hari tanpa interaksi sosial apa pun -> MH -5 (Q6 beban konstan)
        TahanDialogStatus();
        if (SocialManager.Instance != null && !SocialManager.Instance.HasInteractedTodayWithAnyone())
        {
            if (PlayerStats.Instance != null)
            {
                Debug.Log($"<color=yellow>[Beban Sosial]</color> Tidak ada interaksi sosial hari ini -> MH {cfg.NoSocialDayMhPenalty}.");
                PlayerStats.Instance.ModifyStats(dMental: cfg.NoSocialDayMhPenalty);
            }
        }
        LanjutSetelahDialogStatus(() => ProsesPenutupanHari(sleptEarly, cfg));
    }

    // Penurunan MH di akhir hari bisa memicu dialog status (Homesick, Menarik Diri, Burnout). Dialog itu harus
    // selesai dulu; kalau tidak, hari berganti di belakangnya dan event Pagi/Siang berikutnya terlewat.
    private static void TahanDialogStatus()
    {
        if (EventManager.Instance != null) EventManager.Instance.BeginActivityScope();
    }

    private static void LanjutSetelahDialogStatus(Action lanjut)
    {
        if (EventManager.Instance == null || !EventManager.Instance.ReleaseHeldStatusOnsets(lanjut)) lanjut();
    }

    private void ProsesPenutupanHari(bool sleptEarly, Tokimemo.Simulation.BalanceConfig cfg)
    {
        //    b) Status Menarik Diri (MH < 15) -> loneliness semua NPC +5 tambahan per hari
        if (PlayerStats.Instance != null && SocialManager.Instance != null)
        {
            var statuses = PlayerStats.Instance.GetActiveStatuses();
            if ((statuses & Tokimemo.Simulation.StatusFlag.Withdrawn) != 0)
            {
                SocialManager.Instance.ApplyWithdrawnExtraLoneliness(cfg.WithdrawnExtraLoneliness);
            }
        }

        //    c) Evaluasi tenggat janji Q11 (tbl_promises)
        if (PromiseManager.Instance != null)
        {
            PromiseManager.Instance.ProcessExpiredPromises(currentDay);
        }

        //    d) Evaluasi tenggat wajib minggu 1 (UR-01) kini ditangani oleh EV-01c (event 1112)
        //       lewat on_complete_action + FORCE_ACTIVITY_NEXT_BLOCK (07_EVENT.md 6.1 / 08 P4.4).
        //       Logika lama dipindahkan ke method [Obsolete] EvaluateLegacyUr01Deadline() di bawah.

        // Rekam status harian sebelum status di-reset untuk pemulihan malam
        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.RecordDailySnapshot($"Evaluasi penutupan Hari {currentDay}");
            TelemetryLogger.Instance.LogActionSnapshot($"Evaluasi Akhir Hari {currentDay}");
        }

        // 1. Eksekusi kalkulasi sosial (Guanxi Decay tetap berjalan meski sakit); ledakan rumor ikut memotong MH
        TahanDialogStatus();
        if (SocialManager.Instance != null)
        {
            SocialManager.Instance.ProsesAkhirHari();
        }
        LanjutSetelahDialogStatus(() => MasukiHariBerikutnya(sleptEarly));
    }

    private void MasukiHariBerikutnya(bool sleptEarly)
    {
        // 2. Pemulihan malam hari dari BalanceConfig: darurat jika Burnout, tidur awal (PU-01), atau begadang
        BurnoutSystem.ApplyOvernightRecovery(sleptEarly);

        // Kurangi sisa hari sakit paksa (dari gagal klinik UR-04)
        if (PlayerStats.Instance != null && PlayerStats.Instance.sickExtraDaysRemaining > 0)
        {
            PlayerStats.Instance.sickExtraDaysRemaining--;
        }

        // Reset pelacakan batas harian aksi cepat (SO-02, UR-02, UR-03)
        if (ActivityExecutor.Instance != null)
        {
            ActivityExecutor.Instance.ResetDailyTracking();
        }

        // 3. Inkrementasi hari kalender dan kembalikan siklus ke Pagi
        currentDay++;
        currentTimeBlock = TimeBlock.Pagi;
        warningTriggeredToday = false;
        greetingTriggeredToday = false;
        EventActionRunner.SyncCalendarHudBadgesForDay(currentDay);
        SaveGameState();

        Debug.Log($"<color=green>Devano telah tidur. Memasuki Hari ke-{currentDay}.</color>");
        MulaiHari();
    }

    private void SyncCardCollectionFlagsForMorning()
    {
        if (FlagManager.Instance == null) return;
        bool ur01Done = FlagManager.Instance.GetFlag("ur01_admin_done", 0) >= 1;
        bool cardCollected = FlagManager.Instance.GetFlag("card_collected", 0) >= 1;
        int cardDueDay = FlagManager.Instance.GetFlag("card_due_day", 0);

        if (!ur01Done || cardCollected || cardDueDay <= 0) return;

        if (currentDay == cardDueDay && HUDController.Instance != null)
        {
            HUDController.Instance.ShowToastNotification("Kartu izin tinggal sudah bisa diambil. Bawa tanda terima (回执).");
        }

        int overdueDay = Tokimemo.Simulation.ActivityRules.ComputeCardOverdueDay(cardDueDay);
        if (currentDay >= overdueDay && IsWorkday())
        {
            FlagManager.Instance.SetFlag("card_overdue", 1, "Jendela 5 hari kerja pengambilan kartu izin telah lewat (EV-01d terlambat)");
        }
    }

    [Obsolete("Digantikan oleh Event 1112 (EV-01c) di tbl_events agar penalti terjadi tepat sekali dan izin selalu selesai (07_EVENT.md 6.1).")]
    private void EvaluateLegacyUr01Deadline(Tokimemo.Simulation.BalanceConfig cfg)
    {
        bool ur01Done = FlagManager.Instance != null && FlagManager.Instance.GetFlag("ur01_admin_done", 0) >= 1;
        if (!ur01Done && currentDay >= cfg.AdminDeadlineDay)
        {
            if (currentDay == cfg.AdminDeadlineDay)
            {
                if (SocialManager.Instance != null) SocialManager.Instance.ModifyGuanxi(101, cfg.AdminLateGxPenalty);
            }
        }
    }

    // Menyimpan state waktu ke SQLite
    public void SaveGameState()
    {
        int greetingFlag = greetingTriggeredToday ? 1 : 0;
        string query = $"UPDATE tbl_player_profile SET " +
                       $"current_day = {currentDay}, " +
                       $"current_time_block = '{currentTimeBlock}', " +
                       $"current_weather = '{currentWeather}', " +
                       $"greeting_triggered_today = {greetingFlag} " +
                       $"WHERE player_id = {playerId};";

        DatabaseManager.Instance.ExecuteNonQuery(query);
    }
}