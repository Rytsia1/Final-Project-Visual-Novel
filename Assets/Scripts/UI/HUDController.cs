using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Tokimemo.Simulation;

public class HUDController : MonoBehaviour
{
    private static HUDController _instance;
    public static HUDController Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<HUDController>();
            }
            return _instance;
        }
        private set { _instance = value; }
    }

    // Urutan indeks stat dipakai di semua array per-stat di bawah.
    public const int STAT_PH = 0, STAT_MH = 1, STAT_LP = 2, STAT_CE = 3, STAT_AT = 4, STAT_AP = 5;
    private const int FINAL_EVAL_DAY = 60; // ponytail: hari evaluasi akhir masih literal di GameManager.AdvanceTime

    [Header("Top Stat Displays")]
    public TextMeshProUGUI txtPhysicalHealth;
    public TextMeshProUGUI txtMentalHealth;
    public TextMeshProUGUI txtLanguage;
    public TextMeshProUGUI txtEtiquette;
    public TextMeshProUGUI txtTheoretical;
    public TextMeshProUGUI txtPractical;

    [Header("Stat Bars (isi lebar via anchorMax.x, 0-100)")]
    public RectTransform barPhysical;
    public RectTransform barMental;
    public RectTransform barLanguage;
    public RectTransform barEtiquette;
    public RectTransform barTheoretical;
    public RectTransform barPractical;

    [Header("Remodel: pratinjau delta, caption status & penanda target UTS (urutan PH, MH, LP, CE, AT, AP)")]
    public TextMeshProUGUI[] statDeltaTexts = new TextMeshProUGUI[6];
    public TextMeshProUGUI[] statStatusTexts = new TextMeshProUGUI[6];
    public RectTransform targetTheory;
    public RectTransform targetPractice;

    [Header("Remodel: chip blok waktu (Pagi, Siang, Malam) & judul panel aktivitas")]
    public Image[] timeChips = new Image[3];
    public TextMeshProUGUI[] timeChipLabels = new TextMeshProUGUI[3];
    public TextMeshProUGUI txtActivityTitle;
    public TextMeshProUGUI txtActivitySub;
    public Sprite roundedSprite;

    [Header("Calendar & Time Block")]
    public TextMeshProUGUI txtDayNumber;
    public TextMeshProUGUI txtTimeBlock;
    public TextMeshProUGUI txtWeather;

    [Header("Predictive Tooltip Display")]
    public GameObject panelTooltip;
    public TextMeshProUGUI txtActivityDesc;
    public TextMeshProUGUI txtCostGainPreview;

    [Header("Activity Buttons (lama; daftar aktivitas kini dirender DynamicActivityMenuUI)")]
    public Button btnStudyLanguage;
    public Button btnLunchWithNPC;
    public Button btnMeetLecturer;
    public Button btnSleep;

    [Header("Smartphone & Social Window")]
    public Button btnOpenPhone;
    public Button btnOpenSocialWindow;

    [Header("Model Ingame Home Ver 1")]
    public Button btnHome;
    public TextMeshProUGUI txtDayBadge;
    public TextMeshProUGUI txtDateBadge;
    public TextMeshProUGUI txtPhoneClock;
    public TextMeshProUGUI txtPhoneDate;

    [Header("HUD Panels")]
    public GameObject panelTopStats;
    public GameObject panelCalendar;
    public GameObject panelActivityGrid;

    [Header("Status Efek & Tier HSK (Survey v1)")]
    public TextMeshProUGUI txtStatusBadges;
    public TextMeshProUGUI txtInventoryMeta;

    [Header("HUD Tugas Proyek Bimbingan (ST-MS1)")]
    public GameObject panelProjectTaskCard;
    public TextMeshProUGUI txtProjectTaskHeader;
    public TextMeshProUGUI txtProjectTaskTitle;

    private bool _isHUDLockedHidden = false;

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            EnsureEventSystem();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
        if (roundedSprite != null) UITheme.RoundedSprite = roundedSprite;
    }

    void Start()
    {
        if (btnHome != null)
        {
            btnHome.onClick.RemoveAllListeners();
            btnHome.onClick.AddListener(OnClick_Home);
        }
        if (btnOpenPhone != null)
        {
            btnOpenPhone.onClick.RemoveAllListeners();
            btnOpenPhone.onClick.AddListener(OnClick_OpenPhone);
        }
        if (btnOpenSocialWindow != null)
        {
            btnOpenSocialWindow.onClick.RemoveAllListeners();
            btnOpenSocialWindow.onClick.AddListener(OnClick_OpenSocialWindow);
        }

        // Cek jika sesi saat ini adalah Prolog yang membutuhkan HUD terkunci
        bool isNewGamePrologue = PlayerPrefs.GetInt("IsNewGamePrologue", 0) == 1;
        int prologueCompleted = FlagManager.Instance != null ? FlagManager.Instance.GetFlag("prologue_completed", 0) : 0;
        int currentDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;

        if (isNewGamePrologue || (currentDay == 1 && prologueCompleted == 0))
        {
            SetHUDVisible(false);
        }
        else
        {
            UpdateHUD();
            HidePredictiveTooltip();
        }
    }

    // Memastikan EventSystem ada dan aktif di scene
    private void EnsureEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            GameObject esGO = new GameObject("EventSystem");
            esGO.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            esGO.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#elif ENABLE_LEGACY_INPUT_MANAGER
            esGO.AddComponent<StandaloneInputModule>();
#endif
            Debug.Log("<color=green>[EventSystem]</color> EventSystem berhasil diinisialisasi otomatis.");
        }
    }

    // Memperbarui seluruh indikator angka di layar Static HUD
    public void UpdateHUD()
    {
        if (_isHUDLockedHidden) return;
        if (PlayerStats.Instance == null || GameManager.Instance == null) return;

        PlayerStats ps = PlayerStats.Instance;
        BalanceConfig cfg = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config : BalanceConfig.CreateDefaults();
        StatusFlag flags = ps.GetActiveStatuses();

        RenderStat(txtPhysicalHealth, barPhysical, ps.physicalHealth, null, Has(flags, StatusFlag.Sick | StatusFlag.Burnout));
        RenderStat(txtMentalHealth, barMental, ps.mentalHealth, null,
            Has(flags, StatusFlag.BrainFog | StatusFlag.Homesick | StatusFlag.Withdrawn | StatusFlag.Burnout));
        RenderStat(txtLanguage, barLanguage, ps.languageProficiency, $"{ps.languageProficiency} · {ps.GetHskTierLabel()}", false);
        RenderStat(txtEtiquette, barEtiquette, ps.culturalEtiquette, null, false);
        RenderStat(txtTheoretical, barTheoretical, ps.academicTheoretical, null, false);
        RenderStat(txtPractical, barPractical, ps.academicPractical, null, false);

        // Caption status per baris: hanya muncul bila ada status yang menimpa stat itu
        SetCaption(STAT_PH, StatusCaption(flags, StatusFlag.Burnout, StatusFlag.Sick), true);
        SetCaption(STAT_MH, StatusCaption(flags, StatusFlag.Burnout, StatusFlag.Withdrawn, StatusFlag.Homesick, StatusFlag.BrainFog), true);

        // Penanda ambang ujian berikutnya (UTS, lalu evaluasi akhir yang lebih tinggi)
        string examName = GameManager.Instance.currentDay <= cfg.CalUtsEnd ? "UTS" : "Evaluasi akhir";
        var pass = cfg.NextExamPass(GameManager.Instance.currentDay);
        RenderTarget(targetTheory, pass.theory);
        RenderTarget(targetPractice, pass.practice);
        SetCaption(STAT_AT, $"Target {examName} {pass.theory}", false);
        SetCaption(STAT_AP, $"Target {examName} {pass.practice}", false);

        ClearStatPreview();
        UpdateStatusAndMetaBadges(ps, flags, cfg);

        // Tanggal, hitung mundur ujian, dan blok waktu
        System.DateTime date = GameManager.Instance.GetCalendarDate();
        if (txtDayBadge != null) txtDayBadge.text = $"{GameManager.Instance.GetDayName()}, {GameManager.Instance.GetDateText()} {date.Year}";
        if (txtDateBadge != null) txtDateBadge.text = $"Hari {GameManager.Instance.currentDay} dari {FINAL_EVAL_DAY} · {ExamCountdown(GameManager.Instance.currentDay, cfg.CalUtsEnd)}";
        if (txtDayNumber != null) txtDayNumber.text = GameManager.Instance.GetFormattedDay();
        if (txtTimeBlock != null) txtTimeBlock.text = GameManager.Instance.currentTimeBlock.ToString();
        if (txtWeather != null) txtWeather.text = $"Cuaca: {GameManager.Instance.currentWeather}";
        if (txtPhoneClock != null) txtPhoneClock.text = GameManager.Instance.GetClockText();
        if (txtPhoneDate != null) txtPhoneDate.text = $"{GameManager.Instance.GetDayName()}, {GameManager.Instance.GetDateText()}";
        RenderTimeChips(timeChips, timeChipLabels, (int)GameManager.Instance.currentTimeBlock);

        if (txtActivityTitle != null) txtActivityTitle.text = $"{GameManager.Instance.currentTimeBlock} ini mau ngapain?";
        if (txtActivitySub != null)
        {
            txtActivitySub.text = ps.isBurnedOut
                ? "Sedang burnout: istirahat dulu sebelum memaksa belajar."
                : "Pilih satu. Aksi cepat tidak memakai blok waktu.";
        }

        bool isBurnout = ps.isBurnedOut;
        if (btnOpenPhone != null) btnOpenPhone.interactable = !isBurnout;
        if (btnOpenSocialWindow != null) btnOpenSocialWindow.interactable = !isBurnout;

        if (DynamicActivityMenuUI.Instance != null)
        {
            DynamicActivityMenuUI.Instance.RefreshIfOpen();
        }
    }

    // =========================================================
    // RENDER HELPER (statis: dipakai juga oleh IngameSceneBuilder untuk render pratinjau)
    // =========================================================
    // ponytail: bar diskalakan ke 0-100 untuk semua stat; Bahasa/Etika/Teori/Praktik tidak punya batas atas,
    // jadi bar penuh di atas 100 — tambahkan maks per-stat bila skala berubah.
    public static void RenderStat(TextMeshProUGUI txt, RectTransform bar, int value, string display, bool critical)
    {
        Color c = critical ? UITheme.Danger : UITheme.Text;
        if (txt != null)
        {
            txt.text = display ?? value.ToString();
            txt.color = c;
        }
        if (bar != null)
        {
            bar.anchorMax = new Vector2(Mathf.Clamp01(value / 100f), 1f);
            Image img = bar.GetComponent<Image>();
            if (img != null) img.color = c;
        }
    }

    public static void RenderTarget(RectTransform marker, int threshold)
    {
        if (marker == null) return;
        float x = Mathf.Clamp01(threshold / 100f);
        marker.anchorMin = new Vector2(x, 0.5f);
        marker.anchorMax = new Vector2(x, 0.5f);
        marker.gameObject.SetActive(true);
    }

    public static void RenderDelta(TextMeshProUGUI txt, int delta)
    {
        if (txt == null) return;
        txt.text = UITheme.Signed(delta);
        txt.gameObject.SetActive(delta != 0);
    }

    /// <summary>Blok lewat & berikutnya = chip garis redup; blok kini = isi terang dengan teks navy.</summary>
    public static void RenderTimeChips(Image[] chips, TextMeshProUGUI[] labels, int current)
    {
        if (chips == null) return;
        for (int i = 0; i < chips.Length; i++)
        {
            if (chips[i] == null) continue;
            bool now = i == current;
            chips[i].color = now ? UITheme.Text : UITheme.Line;
            if (labels != null && i < labels.Length && labels[i] != null)
            {
                labels[i].color = now ? UITheme.OnAccent : UITheme.TextDim;
                labels[i].fontStyle = now ? FontStyles.Bold : FontStyles.Normal;
            }
        }
    }

    public static string ExamCountdown(int day, int utsDay)
    {
        if (day < utsDay) return $"UTS {utsDay - day} hari lagi";
        if (day == utsDay) return "UTS hari ini";
        if (day < FINAL_EVAL_DAY) return $"Evaluasi akhir {FINAL_EVAL_DAY - day} hari lagi";
        return "Evaluasi akhir hari ini";
    }

    private static bool Has(StatusFlag flags, StatusFlag any) => (flags & any) != 0;

    // Nama status pertama (urutan prioritas) yang aktif, atau null
    private static string StatusCaption(StatusFlag flags, params StatusFlag[] order)
    {
        foreach (StatusFlag f in order)
        {
            if ((flags & f) != 0) return StatusEffects.GetActiveNames(f)[0];
        }
        return null;
    }

    private void SetCaption(int stat, string text, bool critical)
    {
        TextMeshProUGUI t = statStatusTexts != null && stat < statStatusTexts.Length ? statStatusTexts[stat] : null;
        if (t == null) return;
        t.gameObject.SetActive(!string.IsNullOrEmpty(text));
        if (string.IsNullOrEmpty(text)) return;
        t.text = text;
        t.color = critical ? UITheme.Danger : UITheme.TextDim;
    }

    /// <summary>Tampilkan efek aktivitas yang sedang difokus sebagai delta di samping nilai stat.</summary>
    public void ShowStatPreview(ActivityOutcome o)
    {
        if (o == null || statDeltaTexts == null || statDeltaTexts.Length < 6) return;
        RenderDelta(statDeltaTexts[STAT_PH], o.dPh);
        RenderDelta(statDeltaTexts[STAT_MH], o.dMh);
        RenderDelta(statDeltaTexts[STAT_LP], o.dLang);
        RenderDelta(statDeltaTexts[STAT_CE], o.dEtiq);
        RenderDelta(statDeltaTexts[STAT_AT], o.dTheory);
        RenderDelta(statDeltaTexts[STAT_AP], o.dPractice);
    }

    public void ClearStatPreview()
    {
        if (statDeltaTexts == null) return;
        foreach (TextMeshProUGUI t in statDeltaTexts)
        {
            if (t != null) t.gameObject.SetActive(false);
        }
    }

    private void UpdateStatusAndMetaBadges(PlayerStats ps, StatusFlag flags, BalanceConfig cfg)
    {
        var cal = CalendarModifiers.For(GameManager.Instance.currentDay, cfg);

        if (txtStatusBadges != null)
        {
            var customBadges = EventActionRunner.GetActiveHudStatusBadges();
            if (string.Equals(CalendarDays.GetDayKind(GameManager.Instance.currentDay), "libur_nasional", System.StringComparison.OrdinalIgnoreCase) &&
                !customBadges.Contains("Libur Hari Nasional"))
            {
                customBadges.Add("Libur Hari Nasional");
            }
            string customSuffix = customBadges.Count > 0 ? $" · {string.Join(" · ", customBadges)}" : "";

            // Status yang menimpa Fisik/Mental sudah tampil di barisnya; di sini cukup ringkasan + periode kalender + HUD_STATUS
            txtStatusBadges.text = flags == StatusFlag.None
                ? (cal.activePeriods == "Normal"
                    ? (customBadges.Count > 0 ? string.Join(" · ", customBadges) : "Kondisi stabil")
                    : $"Periode: {cal.activePeriods}{customSuffix}")
                : $"Status: {string.Join(" · ", StatusEffects.GetActiveNames(flags))}{customSuffix}";
            txtStatusBadges.textWrappingMode = TextWrappingModes.Normal; // banyak status = turun baris, panel ikut memanjang
            txtStatusBadges.color = flags == StatusFlag.None ? UITheme.TextDim : UITheme.Danger;
        }

        if (txtInventoryMeta != null)
        {
            txtInventoryMeta.text = $"Aplikasi lokal {ps.appLiteracy}/4 · Camilan {ps.snackStock}";
        }

        UpdateProjectTaskCard();
    }

    public static bool FormatProjectTaskDisplay(bool isProjectActive, out string header, out string title)
    {
        return FormatProjectTaskDisplay(isProjectActive, null, out header, out title);
    }

    public static bool FormatProjectTaskDisplay(bool isProjectActive, string proposalResult, out string header, out string title)
    {
        if (!isProjectActive)
        {
            header = string.Empty;
            title = string.Empty;
            return false;
        }
        header = string.IsNullOrEmpty(proposalResult)
            ? EventActionRunner.PROYEK_BIMBINGAN_LABEL
            : $"{EventActionRunner.PROYEK_BIMBINGAN_LABEL} ({proposalResult})";
        title = EventActionRunner.PROYEK_BIMBINGAN_TITLE;
        return true;
    }

    public static string ResolveProjectProposalStatusLabel(bool hasilBaik, bool hasilCukup, bool hasilBuruk)
    {
        return ResolveProjectProposalStatusLabel(hasilBaik, hasilCukup, hasilBuruk, false, false, false, false, false);
    }

    public static string ResolveProjectProposalStatusLabel(
        bool hasilBaik, bool hasilCukup, bool hasilBuruk,
        bool ms3aSelesai, bool ms3Selesai,
        bool ms3Pulih, bool ms3Sebagian, bool ms3Goyah)
    {
        return ResolveProjectProposalStatusLabel(
            hasilBaik, hasilCukup, hasilBuruk,
            ms3aSelesai, ms3Selesai, ms3Pulih, ms3Sebagian, ms3Goyah,
            false, false, false, false, 0, 0);
    }

    public static string ResolveProjectProposalStatusLabel(
        bool hasilBaik, bool hasilCukup, bool hasilBuruk,
        bool ms3aSelesai, bool ms3Selesai,
        bool ms3Pulih, bool ms3Sebagian, bool ms3Goyah,
        bool ms4PromiseActive, bool ms4JanjiDitepati, bool ms4JanjiIngkar, bool ms4RencanaTunda,
        int ms4Tb, int ms4Tp)
    {
        return ResolveProjectProposalStatusLabel(
            hasilBaik, hasilCukup, hasilBuruk,
            ms3aSelesai, ms3Selesai, ms3Pulih, ms3Sebagian, ms3Goyah,
            ms4PromiseActive, ms4JanjiDitepati, ms4JanjiIngkar, ms4RencanaTunda, ms4Tb, ms4Tp,
            false, false, false);
    }

    public static string ResolveProjectProposalStatusLabel(
        bool hasilBaik, bool hasilCukup, bool hasilBuruk,
        bool ms3aSelesai, bool ms3Selesai,
        bool ms3Pulih, bool ms3Sebagian, bool ms3Goyah,
        bool ms4PromiseActive, bool ms4JanjiDitepati, bool ms4JanjiIngkar, bool ms4RencanaTunda,
        int ms4Tb, int ms4Tp,
        bool ms5Baik, bool ms5Cukup, bool ms5Buruk)
    {
        if (ms5Baik) return "Presentasi Akhir: Baik";
        if (ms5Cukup) return "Presentasi Akhir: Cukup";
        if (ms5Buruk) return "Presentasi Akhir: Perlu Revisi";
        if (ms4JanjiDitepati) return "Pemeriksaan II: siap";
        if (ms4JanjiIngkar || ms4RencanaTunda) return "Pemeriksaan II: terlambat";
        if (ms4PromiseActive && ms4Tp > 0) return $"Blok kerja {ms4Tb}/{ms4Tp} · Tenggat Kamis (H53)";
        if (ms3Pulih) return "Draf 2: Pulih";
        if (ms3Sebagian) return "Draf 2: Sebagian";
        if (ms3Goyah) return "Draf 2: Goyah";
        if (ms3aSelesai && !ms3Selesai) return "Tenggat: Senin 12.30";
        if (hasilBaik) return "Proposal: Baik";
        if (hasilCukup) return "Proposal: Cukup";
        if (hasilBuruk) return "Proposal: Perlu Revisi";
        return null;
    }

    public static void ConfigureProjectTaskLabel(TextMeshProUGUI tmp)
    {
        if (tmp == null) return;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.overflowMode = TextOverflowModes.Overflow;
        tmp.enableAutoSizing = false;
    }

    /// <summary>Petunjuk singkat Hari 1-3, memakai kartu tugas yang baru terisi proyek sejak Hari 9.</summary>
    public static bool FormatEarlyHint(int day, out string header, out string text)
    {
        switch (day)
        {
            case 1:
                header = "Blok waktu";
                text = "Sehari ada tiga blok: Pagi, Siang, dan Malam. Kebanyakan aktivitas memakai satu blok. Hasil dan biayanya tertulis di sebelah kanan.";
                return true;
            case 2:
                header = "Istirahat";
                text = "Saat lelah, Tidur Lebih Awal memulihkan jauh lebih banyak daripada begadang. Saat bugar, malam lebih berguna untuk hal lain.";
                return true;
            case 3:
                header = "Burnout";
                text = "Kalau Fisik atau Mental habis, Devano ambruk dan hanya bisa beristirahat. Minggu pertama lebih menguras Mental, jadi cek angkanya sebelum memilih.";
                return true;
            default:
                header = text = null;
                return false;
        }
    }

    private void UpdateProjectTaskCard()
    {
        bool isActive = FlagManager.Instance != null &&
            (FlagManager.Instance.GetFlag("ms_proyek_aktif", 0) >= 1 ||
             FlagManager.Instance.GetFlag(EventActionRunner.HUD_BADGE_FLAG_PREFIX + "PROYEK", 0) >= 1);

        string hintHeader = null, hintText = null;
        bool hasHint = !isActive && GameManager.Instance != null &&
            FormatEarlyHint(GameManager.Instance.currentDay, out hintHeader, out hintText);

        if ((!isActive && !hasHint) || _isHUDLockedHidden)
        {
            if (panelProjectTaskCard != null) panelProjectTaskCard.SetActive(false);
            return;
        }

        if (panelProjectTaskCard == null)
        {
            EnsureProjectTaskCard();
        }

        if (hasHint)
        {
            if (panelProjectTaskCard == null) return;
            if (txtProjectTaskHeader != null) txtProjectTaskHeader.text = $"Petunjuk · {hintHeader}";
            if (txtProjectTaskTitle != null)
            {
                ConfigureProjectTaskLabel(txtProjectTaskTitle);
                txtProjectTaskTitle.text = hintText;
            }
            panelProjectTaskCard.SetActive(true);
            return;
        }

        string proposalStatus = FlagManager.Instance != null
            ? ResolveProjectProposalStatusLabel(
                FlagManager.Instance.GetFlag("ms2_hasil_baik", 0) >= 1,
                FlagManager.Instance.GetFlag("ms2_hasil_cukup", 0) >= 1,
                FlagManager.Instance.GetFlag("ms2_hasil_buruk", 0) >= 1,
                FlagManager.Instance.GetFlag("ms3a_selesai", 0) >= 1,
                FlagManager.Instance.GetFlag("ms3_selesai", 0) >= 1,
                FlagManager.Instance.GetFlag("ms3_hasil_pulih", 0) >= 1,
                FlagManager.Instance.GetFlag("ms3_hasil_sebagian", 0) >= 1,
                FlagManager.Instance.GetFlag("ms3_hasil_goyah", 0) >= 1,
                FlagManager.Instance.GetFlag("ms4_promise_active", 0) >= 1,
                FlagManager.Instance.GetFlag("ms4_janji_ditepati", 0) >= 1,
                FlagManager.Instance.GetFlag("ms4_janji_ingkar", 0) >= 1,
                FlagManager.Instance.GetFlag("ms4_rencana_tunda", 0) >= 1,
                FlagManager.Instance.GetFlag("ms4_tb", 0),
                FlagManager.Instance.GetFlag("ms4_tp", 0),
                FlagManager.Instance.GetFlag("ms5_hasil_baik", 0) >= 1,
                FlagManager.Instance.GetFlag("ms5_hasil_cukup", 0) >= 1,
                FlagManager.Instance.GetFlag("ms5_hasil_buruk", 0) >= 1)
            : null;

        if (panelProjectTaskCard != null && FormatProjectTaskDisplay(true, proposalStatus, out string header, out string title))
        {
            if (txtProjectTaskHeader != null) txtProjectTaskHeader.text = $"Tugas · {header}";
            if (txtProjectTaskTitle != null)
            {
                ConfigureProjectTaskLabel(txtProjectTaskTitle);
                txtProjectTaskTitle.text = title;
            }
            panelProjectTaskCard.SetActive(true);
        }
    }

    private void EnsureProjectTaskCard()
    {
        Transform existing = transform.Find("Panel_ProjectTaskCard");
        if (existing != null)
        {
            panelProjectTaskCard = existing.gameObject;
            var texts = panelProjectTaskCard.GetComponentsInChildren<TextMeshProUGUI>(true);
            if (texts.Length > 0) txtProjectTaskHeader = texts[0];
            if (texts.Length > 1) txtProjectTaskTitle = texts[1];
            return;
        }

        GameObject card = new GameObject("Panel_ProjectTaskCard", typeof(RectTransform));
        card.transform.SetParent(transform, false);

        RectTransform rt = (RectTransform)card.transform;
        // Di celah kiri panel aktivitas, rata bawah: bagian atas celah dipakai tooltip dan toast
        RectTransform grid = (RectTransform)panelActivityGrid.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(1f, 0f);
        rt.anchoredPosition = new Vector2(grid.anchoredPosition.x - grid.rect.width - 24f, 48f);
        rt.sizeDelta = new Vector2(360f, 0f);
        // Tepat di depan panel aktivitas agar tidak menutupi popup, ponsel, atau jendela Relasi
        card.transform.SetSiblingIndex(grid.GetSiblingIndex() + 1);

        Image bg = UITheme.StyleRounded(card.AddComponent<Image>(), UITheme.Base, 0.92f);
        bg.raycastTarget = false;
        UITheme.SetOutline(card, UITheme.Line, 1f);

        VerticalLayoutGroup vlg = card.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(14, 14, 10, 10);
        vlg.spacing = 4f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        ContentSizeFitter csf = card.AddComponent<ContentSizeFitter>();
        csf.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        GameObject headerObj = new GameObject("Txt_ProjectTaskHeader", typeof(RectTransform));
        headerObj.transform.SetParent(card.transform, false);
        TextMeshProUGUI tmpHeader = UITheme.Label(headerObj.AddComponent<TextMeshProUGUI>(), UITheme.SizeCaption, UITheme.Accent, true);
        ConfigureProjectTaskLabel(tmpHeader);

        GameObject titleObj = new GameObject("Txt_ProjectTaskTitle", typeof(RectTransform));
        titleObj.transform.SetParent(card.transform, false);
        TextMeshProUGUI tmpTitle = UITheme.Label(titleObj.AddComponent<TextMeshProUGUI>(), UITheme.SizeCaption, UITheme.Text, false);
        ConfigureProjectTaskLabel(tmpTitle);

        panelProjectTaskCard = card;
        txtProjectTaskHeader = tmpHeader;
        txtProjectTaskTitle = tmpTitle;
        panelProjectTaskCard.SetActive(false);
    }

    /// <summary>
    /// Mengembalikan teks tooltip deskriptif untuk badge status/kalender aktif (mis. "Minggu UTS · Nilai Akademik ×1,31").
    /// </summary>
    public string GetActiveBadgeTooltip()
    {
        BalanceConfig cfg = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config : BalanceConfig.CreateDefaults();
        int day = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
        var tips = new System.Collections.Generic.List<string>();

        bool isUtsWeek = day >= cfg.CalUtsStart && day <= cfg.CalUtsEnd;
        if (string.Equals(CalendarDays.GetDayKind(day), "libur_nasional", System.StringComparison.OrdinalIgnoreCase))
            tips.Add("Libur Hari Nasional (1–7 Okt): tidak ada kuliah wajib; sebagian NPC lokal pulang kampung.");
        if (day >= cfg.CalArrivalStart && day <= cfg.CalArrivalEnd) tips.Add(CalendarModifiers.GetHudBadgeTooltip("ADAPT", cfg));
        if (isUtsWeek) tips.Add(CalendarModifiers.GetHudBadgeTooltip("UTS", cfg));
        if (day >= cfg.CalUasStart && day <= cfg.CalUasEnd) tips.Add(CalendarModifiers.GetHudBadgeTooltip("UAS", cfg));
        if (day >= cfg.CalWinterStart && day <= cfg.CalWinterEnd) tips.Add(CalendarModifiers.GetHudBadgeTooltip("WINTER", cfg));

        if (!isUtsWeek && FlagManager.Instance != null && FlagManager.Instance.GetFlag(EventActionRunner.HUD_BADGE_FLAG_PREFIX + "UTS", 0) >= 1)
        {
            tips.Add(CalendarModifiers.GetHudBadgeTooltip("UTS", cfg));
        }

        if (FlagManager.Instance != null && FlagManager.Instance.GetFlag("ms_proyek_aktif", 0) >= 1)
        {
            tips.Add($"{EventActionRunner.PROYEK_BIMBINGAN_LABEL}: {EventActionRunner.PROYEK_BIMBINGAN_TITLE}");
        }

        return tips.Count > 0 ? string.Join(" | ", tips) : string.Empty;
    }

    private const float HOME_CONFIRM_WINDOW = 4f;
    private float _homeWarnedAt = -100f;

    // Pola yang sama dengan menimpa slot simpanan (PhoneUIController.HandleSaveSlot): tekan sekali lagi untuk lanjut.
    // Jeda 0,5 detik supaya klik ganda tidak langsung keluar.
    public void OnClick_Home()
    {
        float elapsed = Time.unscaledTime - _homeWarnedAt;
        if (elapsed < 0.5f) return;
        if (elapsed > HOME_CONFIRM_WINDOW)
        {
            _homeWarnedAt = Time.unscaledTime;
            ShowToastNotification("Progres sejak simpanan terakhir akan hilang. Simpan dulu lewat Ponsel, atau tekan Menu sekali lagi untuk keluar.", HOME_CONFIRM_WINDOW);
            return;
        }
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenuScene");
    }

    public void OnClick_OpenPhone()
    {
        if (PhoneUIController.Instance != null)
        {
            PhoneUIController.Instance.BukaPhone();
        }
        else
        {
            Debug.LogWarning("<color=yellow>[HUDController]</color> PhoneUIController.Instance belum tersedia!");
        }
    }

    public void OnClick_OpenSocialWindow()
    {
        HidePredictiveTooltip();
        if (SocialStatusWindowUI.Instance != null)
        {
            SocialStatusWindowUI.Instance.OpenWindow();
        }
        else
        {
            Debug.LogWarning("<color=yellow>[HUDController]</color> SocialStatusWindowUI.Instance belum tersedia!");
        }
    }

    // Menampilkan kalkulasi Opportunity Cost sebelum dieksekusi (Bab 3.3.1)
    public void ShowPredictiveTooltip(string description, string costGain)
    {
        if (panelTooltip != null) panelTooltip.SetActive(true);
        if (txtActivityDesc != null) txtActivityDesc.text = description;
        if (txtCostGainPreview != null) txtCostGainPreview.text = costGain;
    }

    public void HidePredictiveTooltip()
    {
        if (panelTooltip != null) panelTooltip.SetActive(false);
        ClearStatPreview();
    }

    /// <summary>
    /// Menampilkan atau menyembunyikan antarmuka Static HUD (panel waktu & status, panel aktivitas, tombol utilitas).
    /// Dipanggil saat dialog/cutscene agar HUD dan kotak dialog tidak tampil bersamaan.
    /// </summary>
    public void SetHUDVisible(bool visible)
    {
        _isHUDLockedHidden = !visible;

        if (panelTopStats != null) panelTopStats.SetActive(visible);
        if (panelCalendar != null) panelCalendar.SetActive(visible);
        if (panelActivityGrid != null) panelActivityGrid.SetActive(visible);
        if (panelProjectTaskCard != null && !visible) panelProjectTaskCard.SetActive(false);
        if (btnHome != null) btnHome.gameObject.SetActive(visible);
        if (btnOpenPhone != null) btnOpenPhone.gameObject.SetActive(visible);
        if (btnOpenSocialWindow != null) btnOpenSocialWindow.gameObject.SetActive(visible);
        if (!visible && DynamicActivityMenuUI.Instance != null) DynamicActivityMenuUI.Instance.ClosePickers();

        // Jendela sekunder hanya ditutup saat HUD disembunyikan. Dulu juga diaktifkan saat visible=true,
        // sehingga jendela Status Sosial terbuka sendiri setelah prolog selesai.
        if (!visible)
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindFirstObjectByType<Canvas>();
            foreach (string name in new[] { "Panel_PhoneScreen", "Panel_SocialStatusWindow" })
            {
                Transform t = canvas != null ? canvas.transform.Find(name) : null;
                if (t != null) t.gameObject.SetActive(false);
            }
            HidePredictiveTooltip();
        }
        else
        {
            UpdateHUD();
        }
    }

    [Header("Toast Notification")]
    public GameObject panelToast;
    public TextMeshProUGUI txtToastMessage;
    private Coroutine _toastCoroutine;

    public void ShowToastNotification(string message, float duration = 2.5f)
    {
        if (_toastCoroutine != null)
        {
            StopCoroutine(_toastCoroutine);
        }
        _toastCoroutine = StartCoroutine(RoutineShowToast(message, duration));
    }

    /// <summary>
    /// Toast yang menunggu giliran: dipakai saat akhir hari, karena MulaiHari() langsung menampilkan toast lain
    /// (judul event, Sakit, kartu izin) yang akan menimpa ShowToastNotification biasa di frame yang sama.
    /// </summary>
    public void ShowToastAfterCurrent(string message)
    {
        StartCoroutine(RoutineToastAfterCurrent(message));
    }

    private System.Collections.IEnumerator RoutineToastAfterCurrent(string message)
    {
        yield return null;
        while (panelToast != null && panelToast.activeSelf) yield return null;
        ShowToastNotification(message);
    }

    private System.Collections.IEnumerator RoutineShowToast(string message, float duration)
    {
        if (panelToast == null)
        {
            EnsureToastPanel();
        }

        if (panelToast != null)
        {
            if (txtToastMessage != null)
            {
                txtToastMessage.text = message;
                FitToastWidth();
            }
            panelToast.transform.SetAsLastSibling();
            panelToast.SetActive(true);
            yield return new WaitForSeconds(duration);
            panelToast.SetActive(false);
        }
    }

    // Toast di tengah layar tidak boleh melewati tepi kiri panel aktivitas; pesan panjang turun baris
    private void FitToastWidth()
    {
        LayoutElement le = txtToastMessage.GetComponent<LayoutElement>();
        if (le == null) le = txtToastMessage.gameObject.AddComponent<LayoutElement>();
        float max = 800f;
        if (panelActivityGrid != null)
        {
            RectTransform grid = (RectTransform)panelActivityGrid.transform;
            float gridLeft = ((RectTransform)transform).rect.width * 0.5f + grid.anchoredPosition.x - grid.rect.width;
            max = Mathf.Max(240f, 2f * (gridLeft - 24f - 24f)); // jarak ke panel + padding toast
        }
        txtToastMessage.textWrappingMode = TextWrappingModes.Normal;
        le.preferredWidth = Mathf.Min(max, Mathf.Ceil(txtToastMessage.GetPreferredValues(txtToastMessage.text, Mathf.Infinity, Mathf.Infinity).x) + 1f);
    }

    private void EnsureToastPanel()
    {
        Transform t = transform.Find("Panel_ToastNotification");
        if (t != null)
        {
            panelToast = t.gameObject;
            txtToastMessage = panelToast.GetComponentInChildren<TextMeshProUGUI>();
            return;
        }

        GameObject toast = new GameObject("Panel_ToastNotification", typeof(RectTransform));
        toast.transform.SetParent(transform, false);

        RectTransform rt = (RectTransform)toast.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, -48f);

        Image img = UITheme.StyleRounded(toast.AddComponent<Image>(), UITheme.Base, 0.4f);
        img.raycastTarget = false;
        UITheme.SetOutline(toast, UITheme.Line, 1f);

        HorizontalLayoutGroup hlg = toast.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(24, 24, 12, 12);
        hlg.childControlWidth = hlg.childControlHeight = true;
        ContentSizeFitter csf = toast.AddComponent<ContentSizeFitter>();
        csf.horizontalFit = csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        GameObject txtObj = new GameObject("Txt_Toast", typeof(RectTransform));
        txtObj.transform.SetParent(toast.transform, false);
        TextMeshProUGUI tmp = UITheme.Label(txtObj.AddComponent<TextMeshProUGUI>(), UITheme.SizeBody, UITheme.Text, false);
        tmp.alignment = TextAlignmentOptions.Center;

        panelToast = toast;
        txtToastMessage = tmp;
        panelToast.SetActive(false);
    }
}
