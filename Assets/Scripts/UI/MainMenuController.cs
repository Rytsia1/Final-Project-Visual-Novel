using System;
using System.Data;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Menu Action Buttons")]
    public Button btnNewStory;
    public Button btnContinue;
    public TMPro.TextMeshProUGUI txtContinueHint; // "Belum ada data simpanan", tampil saat Lanjutkan nonaktif
    public Button btnLoadStory;
    public Button btnConfig;
    public Button btnExtras;
    public Button btnQuit;

    [Header("Modals Root")]
    public GameObject modalLoadStory;
    public GameObject modalConfig;
    public GameObject modalExtras;

    [Header("Load Story Modal")]
    public Transform slotsContainer;
    public GameObject slotItemPrefab;
    public Button btnCloseLoadStory;
    public TextMeshProUGUI txtEmptySaves;

    [Header("Config Modal")]
    public Button btnCloseConfig;
    public Slider sliderBgm;
    public Slider sliderSfx;
    public Slider sliderTextSpeed;

    [Header("Extras Modal")]
    public Button btnCloseExtras;

    [Header("Target Gameplay Scene")]
    public string gameplaySceneName = "SampleScene";

    void Awake()
    {
        // Pastikan DatabaseManager terinisialisasi
        if (DatabaseManager.Instance == null)
        {
            Debug.LogWarning("[MainMenuController] DatabaseManager instance null di Awake.");
        }
    }

    void Start()
    {
        // 1. Sambungkan listener tombol aksi utama
        if (btnNewStory != null) btnNewStory.onClick.AddListener(OnClick_NewStory);
        if (btnContinue != null) btnContinue.onClick.AddListener(OnClick_Continue);
        if (btnLoadStory != null) btnLoadStory.onClick.AddListener(OnClick_LoadStory);
        if (btnConfig != null) btnConfig.onClick.AddListener(OnClick_Config);
        if (btnExtras != null) btnExtras.onClick.AddListener(OnClick_Extras);
        if (btnQuit != null) btnQuit.onClick.AddListener(OnClick_Quit);

        // 2. Sambungkan listener penutup modal
        if (btnCloseLoadStory != null) btnCloseLoadStory.onClick.AddListener(CloseAllModals);
        if (btnCloseConfig != null) btnCloseConfig.onClick.AddListener(CloseAllModals);
        if (btnCloseExtras != null) btnCloseExtras.onClick.AddListener(CloseAllModals);

        // 3. Konfigurasi slider config
        InitConfigSliders();

        // 4. Tutup seluruh modal di awal
        CloseAllModals();

        // 5. Periksa ketersediaan save untuk tombol Continue
        UpdateContinueButtonState();
    }

    private void UpdateContinueButtonState()
    {
        if (btnContinue == null) return;
        try
        {
            if (DatabaseManager.Instance != null)
            {
                string query = "SELECT COUNT(*) as cnt FROM tbl_save_metadata;";
                DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);
                if (dt != null && dt.Rows.Count > 0)
                {
                    int count = Convert.ToInt32(dt.Rows[0]["cnt"]);
                    btnContinue.interactable = count > 0;
                    CanvasGroup cg = btnContinue.GetComponent<CanvasGroup>();
                    if (cg != null) cg.alpha = count > 0 ? 1f : 0.65f;
                    // Tombol nonaktif menyebut alasannya, bukan sekadar redup
                    if (txtContinueHint != null) txtContinueHint.gameObject.SetActive(count == 0);
                    return;
                }
            }
        }
        catch {}
        btnContinue.interactable = true;
    }

    // ==========================================
    // 1. NEW STORY & CONTINUE
    // ==========================================
    public void OnClick_NewStory()
    {
        Debug.Log("<color=cyan>[MAIN MENU]</color> Memulai Cerita Baru (New Story)...");

        ResetGameSessionData();

        // Set PlayerPrefs penanda sesi prolog baru
        PlayerPrefs.SetInt("IsNewGamePrologue", 1);
        PlayerPrefs.Save();

        // Pindah scene ke gameplay lewat layar loading
        LoadingScreen.Load(gameplaySceneName);
    }

    /// <summary>
    /// Alias fungsi pemanggilan New Game sesuai arsitektur tombol UI
    /// </summary>
    public void OnNewGameClicked()
    {
        OnClick_NewStory();
    }

    public void OnClick_Continue()
    {
        Debug.Log("<color=cyan>[MAIN MENU]</color> Melanjutkan Cerita Terakhir (Continue)...");
        try
        {
            if (DatabaseManager.Instance != null)
            {
                string query = "SELECT slot_id FROM tbl_save_metadata ORDER BY saved_at DESC LIMIT 1;";
                DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);
                if (dt != null && dt.Rows.Count > 0)
                {
                    int latestSlot = Convert.ToInt32(dt.Rows[0]["slot_id"]);
                    Debug.Log($"<color=yellow>[MAIN MENU]</color> Memuat slot simpanan #{latestSlot}...");
                    // Jika gagal dimuat, jangan masuk gameplay dengan state lama
                    if (SaveManager.Instance != null && SaveManager.Instance.LoadGame(latestSlot))
                    {
                        LoadingScreen.Load(gameplaySceneName);
                    }
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[MAIN MENU] Gagal memeriksa simpanan terakhir: {ex.Message}");
        }

        // Jika tidak ada save, arahkan ke Load Story modal
        OnClick_LoadStory();
    }

    /// <summary>
    /// Membersihkan data runtime dan tabel sesi permainan ke baseline awal.
    /// </summary>
    public void ResetGameSessionData()
    {
        try
        {
            // Seluruh state sesi (profil, stat, relasi NPC, flag, status event & milestone karakter)
            // disalin ulang dari template di StreamingAssets. Baseline tidak lagi ditulis tangan di
            // sini, jadi tidak bisa berbeda dari seed dan tidak ada state yang terlewat (dulu status
            // burnout, cuaca, dan milestone karakter terbawa dari permainan sebelumnya).
            // Cache manager tidak perlu disentuh: manager gameplay dibuat ulang saat scene dimuat.
            DatabaseManager.Instance.ResetSessionFromTemplate();

            // Terapkan nilai awal stat dari tbl_balance_config saat New Game (01_STAT.md: jangan ubah DEFAULT kolom lama)
            var cfg = ActivityCatalog.Instance != null
                ? ActivityCatalog.Instance.Config
                : Tokimemo.Simulation.BalanceConfig.CreateDefaults();

            DatabaseManager.Instance.ExecuteTransaction(cmd =>
            {
                cmd.CommandText = $"UPDATE tbl_player_stats SET " +
                    $"physical_health = {cfg.StartPh}, mental_health = {cfg.StartMh}, " +
                    $"language_proficiency = {cfg.StartLp}, cultural_etiquette = {cfg.StartCe}, " +
                    $"academic_theoretical = {cfg.StartAt}, academic_practical = {cfg.StartAp}, " +
                    $"app_literacy = 0, is_burned_out = 0 WHERE player_id = 1;";
                cmd.ExecuteNonQuery();

                cmd.CommandText = $"UPDATE tbl_player_profile SET " +
                    $"snack_stock = {cfg.StartSnackStock}, apps_learned = '' WHERE player_id = 1;";
                cmd.ExecuteNonQuery();

                cmd.CommandText = "DELETE FROM tbl_promises WHERE player_id = 1;";
                cmd.ExecuteNonQuery();
            });

            Debug.Log($"<color=green>[MAIN MENU]</color> Basis data di-reset ke baseline Hari 1 Pagi (PH:{cfg.StartPh}, MH:{cfg.StartMh}, LP:{cfg.StartLp}, CE:{cfg.StartCe}, AT:{cfg.StartAt}, AP:{cfg.StartAp}).");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[MAIN MENU ERROR] Gagal melakukan reset database: {ex.Message}");
        }

        // Reset riwayat backlog dialog untuk sesi baru
        if (DialogueBacklogManager.Instance != null)
        {
            DialogueBacklogManager.Instance.ClearHistory();
        }
    }

    // ==========================================
    // 2. LOAD STORY
    // ==========================================
    public void OnClick_LoadStory()
    {
        CloseAllModals();
        if (modalLoadStory != null)
        {
            modalLoadStory.SetActive(true);
            PopulateSaveSlots();
        }
    }

    public void PopulateSaveSlots()
    {
        if (slotsContainer == null) return;

        // Bersihkan item lama
        foreach (Transform child in slotsContainer)
        {
            Destroy(child.gameObject);
        }

        // Baca daftar snapshot dari tbl_save_metadata secara terurut (ORDER BY slot_id ASC)
        string query = "SELECT slot_id, slot_title, saved_at, current_day, time_block, ph_snapshot, mh_snapshot " +
                       "FROM tbl_save_metadata ORDER BY slot_id ASC;";
        DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);

        bool hasSaves = dt != null && dt.Rows.Count > 0;

        if (txtEmptySaves != null)
        {
            txtEmptySaves.gameObject.SetActive(!hasSaves);
        }

        if (hasSaves && slotItemPrefab != null)
        {
            foreach (DataRow row in dt.Rows)
            {
                int slotId = Convert.ToInt32(row["slot_id"]);
                string title = row["slot_title"]?.ToString() ?? "";
                string savedAt = row["saved_at"]?.ToString() ?? "";
                int day = Convert.ToInt32(row["current_day"]);
                string block = row["time_block"]?.ToString() ?? "Pagi";
                int ph = Convert.ToInt32(row["ph_snapshot"]);
                int mh = Convert.ToInt32(row["mh_snapshot"]);

                GameObject itemGO = Instantiate(slotItemPrefab, slotsContainer);
                LoadSlotItemUI itemUI = itemGO.GetComponent<LoadSlotItemUI>();
                if (itemUI != null)
                {
                    itemUI.Setup(slotId, title, day, block, savedAt, ph, mh, OnSlotSelectedForLoad);
                }
            }
        }
    }

    private void OnSlotSelectedForLoad(int slotId)
    {
        Debug.Log($"<color=yellow>[MAIN MENU]</color> Memuat file simpanan Slot {slotId}...");
        
        // Muat snapshot ke database & memori; jika gagal jangan masuk gameplay dengan state lama
        if (!SaveManager.Instance.LoadGame(slotId)) return;

        // Pindah scene ke gameplay lewat layar loading
        LoadingScreen.Load(gameplaySceneName);
    }

    // ==========================================
    // 3. CONFIG & EXTRAS
    // ==========================================
    public void OnClick_Config()
    {
        CloseAllModals();
        if (modalConfig != null) modalConfig.SetActive(true);
    }

    public void OnClick_Extras()
    {
        CloseAllModals();
        if (modalExtras != null) modalExtras.SetActive(true);
    }

    // ==========================================
    // 4. QUIT
    // ==========================================
    public void OnClick_Quit()
    {
        Debug.Log("[MAIN MENU] Keluar dari aplikasi...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void CloseAllModals()
    {
        if (modalLoadStory != null) modalLoadStory.SetActive(false);
        if (modalConfig != null) modalConfig.SetActive(false);
        if (modalExtras != null) modalExtras.SetActive(false);
    }

    private void InitConfigSliders()
    {
        if (sliderBgm != null)
        {
            sliderBgm.value = PlayerPrefs.GetFloat("Config_BGM", 0.8f);
            float bgm = PlayerPrefs.GetFloat("Config_BGM", 0.8f);
            sliderBgm.value = bgm;
            UpdateSliderValueLabel(sliderBgm, $"{Mathf.RoundToInt(bgm * 100f)}%");
            sliderBgm.onValueChanged.AddListener((v) =>
            {
                PlayerPrefs.SetFloat("Config_BGM", v);
                MusicPlayer.SetVolume(v);
                UpdateSliderValueLabel(sliderBgm, $"{Mathf.RoundToInt(v * 100f)}%");
            });
        }

        if (sliderSfx != null)
        {
            // Game belum punya efek suara, jadi barisnya disembunyikan. Hapus baris ini bila SFX sudah ada.
            sliderSfx.transform.parent.gameObject.SetActive(false);
            sliderSfx.value = PlayerPrefs.GetFloat("Config_SFX", 1.0f);
            sliderSfx.onValueChanged.AddListener((v) => PlayerPrefs.SetFloat("Config_SFX", v));
            float sfx = PlayerPrefs.GetFloat("Config_SFX", 1.0f);
            sliderSfx.value = sfx;
            UpdateSliderValueLabel(sliderSfx, $"{Mathf.RoundToInt(sfx * 100f)}%");
            sliderSfx.onValueChanged.AddListener((v) =>
            {
                PlayerPrefs.SetFloat("Config_SFX", v);
                UpdateSliderValueLabel(sliderSfx, $"{Mathf.RoundToInt(v * 100f)}%");
            });
        }

        if (sliderTextSpeed != null)
        {
            sliderTextSpeed.value = PlayerPrefs.GetFloat("Config_TextSpeed", 0.03f);
            sliderTextSpeed.onValueChanged.AddListener((v) => PlayerPrefs.SetFloat("Config_TextSpeed", v));
            float spd = PlayerPrefs.GetFloat("Config_TextSpeed", 0.03f);
            sliderTextSpeed.value = spd;
            UpdateSliderValueLabel(sliderTextSpeed, $"{spd:0.00} dtk");
            sliderTextSpeed.onValueChanged.AddListener((v) =>
            {
                PlayerPrefs.SetFloat("Config_TextSpeed", v);
                UpdateSliderValueLabel(sliderTextSpeed, $"{v:0.00} dtk");
            });
        }
    }

    private static void UpdateSliderValueLabel(Slider slider, string formatted)
    {
        if (slider == null || slider.transform.parent == null) return;
        Transform valT = slider.transform.parent.Find("Txt_Value");
        if (valT != null)
        {
            TextMeshProUGUI tmp = valT.GetComponent<TextMeshProUGUI>();
            if (tmp != null) tmp.text = formatted;
        }
    }
}
