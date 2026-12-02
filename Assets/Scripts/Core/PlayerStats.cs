using System;
using System.Collections.Generic;
using System.Data;
using UnityEngine;
using Tokimemo.Simulation;

public class PlayerStats : MonoBehaviour
{
    private static PlayerStats _instance;
    public static PlayerStats Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<PlayerStats>();
            }
            return _instance;
        }
        private set { _instance = value; }
    }

    [Header("Identitas Pemain")]
    public int playerId = 1;
    public string playerName = "Devano Baskara Pratama";

    [Header("Parameter Status (Runtime Memory)")]
    public int languageProficiency;
    public int culturalEtiquette;
    public int mentalHealth;
    public int physicalHealth;
    public int academicTheoretical;
    public int academicPractical;
    public int appLiteracy;

    [Header("Inventori & Progres Adaptasi")]
    public int snackStock = 5;
    public List<string> appsLearned = new List<string>();

    // Batas konstan parameter (06_KEPUTUSAN_TERBUKA.md #4: AT/AP dibatasi 0-100 seragam dengan stat lain)
    public const int MAX_HEALTH = 100;
    public const int MIN_HEALTH = 0;
    public const int MAX_STAT = 100;
    public const int MAX_APP_LITERACY = 4;

    [Header("Status Khusus")]
    public bool isBurnedOut = false;
    [HideInInspector] public bool homesickSuppressed = false;
    [HideInInspector] public int sickExtraDaysRemaining = 0;

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            Destroy(this);
        }
    }

    void Start()
    {
        // Dikosongkan agar pemuatan data dipanggil secara eksplisit oleh GameManager.Start()
    }

    public StatusFlag GetActiveStatuses()
    {
        BalanceConfig cfg = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config : BalanceConfig.CreateDefaults();
        return StatusEffects.Evaluate(physicalHealth, mentalHealth, isBurnedOut, cfg, homesickSuppressed, sickExtraDaysRemaining > 0);
    }

    public string GetHskTierLabel()
    {
        BalanceConfig cfg = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config : BalanceConfig.CreateDefaults();
        return StatusEffects.GetHskTier(languageProficiency, cfg);
    }

    public bool HasLearnedApp(string appName)
    {
        string canonical = SimConditionData.NormalizeAppName(appName);
        if (string.IsNullOrEmpty(canonical)) return false;
        for (int i = 0; i < appsLearned.Count; i++)
        {
            if (string.Equals(SimConditionData.NormalizeAppName(appsLearned[i]), canonical, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    public void MarkAppLearned(string appName)
    {
        string canonical = SimConditionData.NormalizeAppName(appName);
        if (string.IsNullOrEmpty(canonical) || HasLearnedApp(canonical)) return;
        appsLearned.Add(canonical);
        appLiteracy = Mathf.Clamp(appsLearned.Count, 0, MAX_APP_LITERACY);
    }

    public string GetAppsLearnedCsv()
    {
        return appsLearned == null || appsLearned.Count == 0 ? "" : string.Join(",", appsLearned);
    }

    public void SetAppsLearnedFromCsv(string csv)
    {
        appsLearned.Clear();
        if (string.IsNullOrWhiteSpace(csv)) return;
        string[] parts = csv.Split(',');
        for (int i = 0; i < parts.Length; i++)
        {
            string canonical = SimConditionData.NormalizeAppName(parts[i]);
            if (!string.IsNullOrEmpty(canonical) && !HasLearnedApp(canonical))
            {
                appsLearned.Add(canonical);
            }
        }
    }

    // Memuat parameter status dari tabel SQLite ke memori RAM
    public void LoadStatsFromDatabase()
    {
        string query = $"SELECT * FROM tbl_player_stats WHERE player_id = {playerId};";
        DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);

        if (dt != null && dt.Rows.Count > 0)
        {
            DataRow row = dt.Rows[0];
            languageProficiency = Convert.ToInt32(row["language_proficiency"]);
            culturalEtiquette = Convert.ToInt32(row["cultural_etiquette"]);
            mentalHealth = Convert.ToInt32(row["mental_health"]);
            physicalHealth = Convert.ToInt32(row["physical_health"]);
            academicTheoretical = Convert.ToInt32(row["academic_theoretical"]);
            academicPractical = Convert.ToInt32(row["academic_practical"]);

            if (dt.Columns.Contains("is_burned_out") && row["is_burned_out"] != DBNull.Value)
            {
                isBurnedOut = Convert.ToInt32(row["is_burned_out"]) == 1;
            }
            if (dt.Columns.Contains("app_literacy") && row["app_literacy"] != DBNull.Value)
            {
                appLiteracy = Mathf.Clamp(Convert.ToInt32(row["app_literacy"]), 0, MAX_APP_LITERACY);
            }

            Debug.Log($"<color=cyan>[PlayerStats]</color> Data status {playerName} berhasil disinkronkan dari SQLite.");
        }
        else
        {
            Debug.LogError($"<color=red>[PlayerStats Error]</color> Baris data tidak ditemukan di tbl_player_stats untuk player_id: {playerId}");
        }

        LoadProfileInventoryFromDatabase();
    }

    public void LoadProfileInventoryFromDatabase()
    {
        if (DatabaseManager.Instance == null) return;
        string q = $"SELECT * FROM tbl_player_profile WHERE player_id = {playerId};";
        DataTable dt = DatabaseManager.Instance.ExecuteQuery(q);
        if (dt == null || dt.Rows.Count == 0) return;

        DataRow row = dt.Rows[0];
        if (dt.Columns.Contains("snack_stock") && row["snack_stock"] != DBNull.Value)
        {
            snackStock = Convert.ToInt32(row["snack_stock"]);
        }
        if (dt.Columns.Contains("apps_learned") && row["apps_learned"] != DBNull.Value)
        {
            SetAppsLearnedFromCsv(row["apps_learned"].ToString());
        }
    }

    public void SaveProfileInventoryToDatabase()
    {
        if (DatabaseManager.Instance == null) return;
        string escapedApps = GetAppsLearnedCsv().Replace("'", "''");
        string q = $"UPDATE tbl_player_profile SET snack_stock = {snackStock}, apps_learned = '{escapedApps}' WHERE player_id = {playerId};";
        try
        {
            DatabaseManager.Instance.ExecuteNonQuery(q);
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"<color=orange>[PlayerStats]</color> Gagal menyimpan snack_stock/apps_learned: {ex.Message}");
        }
    }

    // Fungsi mutasi status berdasarkan Opportunity Cost aktivitas maupun multi-payload dialog
    public void ModifyStats(
        int dLanguage = 0,
        int dEtiquette = 0,
        int dMental = 0,
        int dPhysical = 0,
        int dTheoretical = 0,
        int dPractical = 0,
        int dAppLiteracy = 0)
    {
        StatusFlag prevStatuses = GetActiveStatuses();
        int prevMh = mentalHealth;

        languageProficiency = Mathf.Clamp(languageProficiency + dLanguage, 0, MAX_STAT);
        culturalEtiquette = Mathf.Clamp(culturalEtiquette + dEtiquette, 0, MAX_STAT);
        academicTheoretical = Mathf.Clamp(academicTheoretical + dTheoretical, 0, MAX_STAT);
        academicPractical = Mathf.Clamp(academicPractical + dPractical, 0, MAX_STAT);
        appLiteracy = Mathf.Clamp(appLiteracy + dAppLiteracy, 0, MAX_APP_LITERACY);

        // Eksekusi Persamaan 3.1: Clamp batas nilai PH dan MH (0 - 100)
        physicalHealth = Mathf.Clamp(physicalHealth + dPhysical, MIN_HEALTH, MAX_HEALTH);
        mentalHealth = Mathf.Clamp(mentalHealth + dMental, MIN_HEALTH, MAX_HEALTH);

        // Homesick yang sempat diredakan PU-04 kembali aktif jika MH turun lagi
        if (homesickSuppressed && mentalHealth < prevMh)
        {
            homesickSuppressed = false;
        }

        Debug.Log($"<color=yellow>[Stat Update]</color> PH: {physicalHealth} | MH: {mentalHealth} | Bahasa: {languageProficiency} ({GetHskTierLabel()}) | Etika: {culturalEtiquette} | Teori: {academicTheoretical} | Praktis: {academicPractical} | AL: {appLiteracy}/4");

        // Evaluasi kondisi kritis Burnout
        if ((physicalHealth <= MIN_HEALTH || mentalHealth <= MIN_HEALTH) && !isBurnedOut)
        {
            TriggerBurnoutState();
        }

        SaveStatsToDatabase();

        if (HUDController.Instance != null)
        {
            HUDController.Instance.UpdateHUD();
        }

        // Titik cek STATUS_ONSET (07_EVENT.md bagian 2): hanya terpicu pada transisi tidak aktif -> aktif
        StatusFlag nowStatuses = GetActiveStatuses();
        StatusFlag newlyOnset = nowStatuses & ~prevStatuses;
        if (newlyOnset != StatusFlag.None && EventManager.Instance != null)
        {
            EventManager.Instance.NotifyStatusOnset(newlyOnset);
        }
    }

    private void TriggerBurnoutState()
    {
        isBurnedOut = true;
        Debug.LogWarning("<color=red>[CRITICAL EVENT]</color> Devano tumbang karena kelelahan fisik/mental ekstrem!");

        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.RecordCriticalEvent("BURNOUT", $"Devano mengalami Burnout (PH: {physicalHealth}, MH: {mentalHealth})");
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.EksekusiBurnoutLock();
        }
    }

    // Menyimpan kembali perubahan data status runtime ke database SQLite
    public void SaveStatsToDatabase()
    {
        int burnedOutFlag = isBurnedOut ? 1 : 0;
        string updateQuery = $"UPDATE tbl_player_stats SET " +
                             $"language_proficiency = {languageProficiency}, " +
                             $"cultural_etiquette = {culturalEtiquette}, " +
                             $"mental_health = {mentalHealth}, " +
                             $"physical_health = {physicalHealth}, " +
                             $"academic_theoretical = {academicTheoretical}, " +
                             $"academic_practical = {academicPractical}, " +
                             $"is_burned_out = {burnedOutFlag}, " +
                             $"app_literacy = {appLiteracy} " +
                             $"WHERE player_id = {playerId};";

        DatabaseManager.Instance.ExecuteNonQuery(updateQuery);
    }
}
