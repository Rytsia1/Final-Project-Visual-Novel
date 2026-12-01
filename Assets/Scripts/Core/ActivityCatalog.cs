using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UnityEngine;
using Tokimemo.Simulation;

/// <summary>
/// Singleton pemuat katalog aktivitas (tbl_activities) dan konfigurasi balancing (tbl_balance_config)
/// dari SQLite sekali saat startup atau lazy-load saat pertama kali diakses.
/// </summary>
public class ActivityCatalog : MonoBehaviour
{
    private static ActivityCatalog _instance;
    public static ActivityCatalog Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<ActivityCatalog>();
                if (_instance == null)
                {
                    GameObject core = GameObject.Find("GAME_CORE") ?? GameObject.Find("[GAME_CORE]");
                    if (core != null)
                    {
                        _instance = core.AddComponent<ActivityCatalog>();
                    }
                    else
                    {
                        GameObject go = new GameObject("[ActivityCatalog]");
                        if (!Application.isPlaying) go.hideFlags = HideFlags.HideAndDontSave;
                        _instance = go.AddComponent<ActivityCatalog>();
                    }
                }
            }
            if (!_instance.isLoaded)
            {
                _instance.ReloadFromDatabase();
            }
            return _instance;
        }
        private set => _instance = value;
    }

    public bool isLoaded { get; private set; }
    public BalanceConfig Config { get; private set; } = BalanceConfig.CreateDefaults(suppressWarnings: false);

    private readonly Dictionary<string, ActivityDefinition> _activities = new Dictionary<string, ActivityDefinition>(StringComparer.OrdinalIgnoreCase);
    private readonly List<ActivityDefinition> _orderedActivities = new List<ActivityDefinition>();

    public IReadOnlyDictionary<string, ActivityDefinition> Activities => _activities;
    public IReadOnlyList<ActivityDefinition> OrderedActivities => _orderedActivities;

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            Destroy(this);
            return;
        }
    }

    public void ReloadFromDatabase()
    {
        _activities.Clear();
        _orderedActivities.Clear();
        Config = new BalanceConfig();

        if (DatabaseManager.Instance != null)
        {
            try
            {
                DataTable dtCfg = DatabaseManager.Instance.ExecuteQuery("SELECT config_key, value FROM tbl_balance_config;");
                if (dtCfg != null && dtCfg.Rows.Count > 0)
                {
                    Config.LoadFromDataTable(dtCfg);
                }
                else
                {
                    Debug.LogWarning("<color=orange>[ActivityCatalog]</color> tbl_balance_config kosong; memakai nilai fallback v1.");
                    Config = BalanceConfig.CreateDefaults(suppressWarnings: false);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"<color=orange>[ActivityCatalog]</color> Gagal membaca tbl_balance_config ({ex.Message}); memakai fallback v1.");
                Config = BalanceConfig.CreateDefaults(suppressWarnings: false);
            }

            try
            {
                DataTable dtAct = DatabaseManager.Instance.ExecuteQuery("SELECT * FROM tbl_activities WHERE is_enabled = 1 ORDER BY sort_order ASC, activity_code ASC;");
                if (dtAct != null && dtAct.Rows.Count > 0)
                {
                    foreach (DataRow row in dtAct.Rows)
                    {
                        ActivityDefinition def = ActivityDefinition.FromDataRow(row);
                        if (def != null && !string.IsNullOrEmpty(def.activityCode))
                        {
                            _activities[def.activityCode] = def;
                            _orderedActivities.Add(def);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"<color=orange>[ActivityCatalog]</color> Gagal membaca tbl_activities ({ex.Message}); memakai katalog default v1.");
            }
        }

        if (_activities.Count == 0)
        {
            var fallback = ActivityDefinition.CreateDefaultV1Catalog();
            foreach (var kv in fallback)
            {
                _activities[kv.Key] = kv.Value;
            }
            _orderedActivities.AddRange(_activities.Values.OrderBy(a => a.sortOrder).ThenBy(a => a.activityCode));
        }

        // Ikat katalog ke BalanceConfig agar gerbang turunan (gate_d4_lp, gate_d4_ce) dihitung dari rumus
        Config.BindActivityCatalog(_activities);
        SimEventDatasetLoader.SyncCalendarDaysFromDefault();
        SimEventDatasetLoader.SyncNpcPresenceFromDefault();
        if (HeadlessSimulationRunner.DefaultEventDatasetProvider == null)
        {
            HeadlessSimulationRunner.DefaultEventDatasetProvider = () => SimEventDatasetLoader.LoadDefault();
        }

        isLoaded = true;
        Debug.Log($"<color=cyan>[ActivityCatalog]</color> Memuat {_activities.Count} aktivitas dan konfigurasi balancing dari SQLite.");
    }

    public ActivityDefinition Get(string activityCode)
    {
        if (string.IsNullOrEmpty(activityCode)) return null;
        if (!isLoaded) ReloadFromDatabase();
        return _activities.TryGetValue(activityCode, out var def) ? def : null;
    }

    public ActivityDefinition FindByLockedSlotRule(string ruleName)
    {
        if (string.IsNullOrEmpty(ruleName)) return null;
        if (!isLoaded) ReloadFromDatabase();
        for (int i = 0; i < _orderedActivities.Count; i++)
        {
            if (string.Equals(_orderedActivities[i].lockedSlotRule, ruleName, StringComparison.OrdinalIgnoreCase))
            {
                return _orderedActivities[i];
            }
        }
        return null;
    }

    public List<ActivityDefinition> GetByCategory(string category)
    {
        if (!isLoaded) ReloadFromDatabase();
        if (string.IsNullOrEmpty(category) || string.Equals(category, "Semua", StringComparison.OrdinalIgnoreCase))
        {
            return _orderedActivities.Where(a => !string.Equals(a.allowedBlocks, "Event", StringComparison.OrdinalIgnoreCase)).ToList();
        }
        return _orderedActivities
            .Where(a => string.Equals(a.category, category, StringComparison.OrdinalIgnoreCase)
                     && !string.Equals(a.allowedBlocks, "Event", StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}
