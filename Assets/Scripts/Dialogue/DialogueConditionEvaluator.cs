using System;
using System.Collections.Generic;
using System.Data;
using Tokimemo.Simulation;

/// <summary>
/// Snapshot kondisi terisolasi untuk evaluasi condition_expr pada node, opsi dialog, dan tbl_events.
/// Murni C# tanpa dependensi MonoBehaviour agar dapat dipakai bersama oleh DialogueManager,
/// EventManager, simulator, dan pengujian unit EditMode.
/// </summary>
public class DialogueConditionContext
{
    public int lp;
    public int ce;
    public int mh;
    public int ph;
    public int at;
    public int ap;
    public int al;
    public int snackStock;
    public int globalRumorLevel;
    public int day = 1;
    public string timeBlock = "Pagi";
    public bool isBurnedOut;

    public StatusFlag activeStatuses = StatusFlag.None;
    public BalanceConfig config;
    public Action<string> warnLogger;

    public Dictionary<string, int> flags = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    public Dictionary<int, int> npcDaysSinceInteract = new Dictionary<int, int>();
    public Dictionary<int, int> npcGuanxi = new Dictionary<int, int>();
    public Dictionary<int, int> npcLoneliness = new Dictionary<int, int>();
    public Dictionary<int, int> npcAffection = new Dictionary<int, int>();
    public HashSet<int> activePromiseNpcIds = new HashSet<int>();
    public HashSet<int> completedEvents = new HashSet<int>();
    public Dictionary<int, int> eventTriggerCounts = new Dictionary<int, int>();
    public HashSet<string> appsLearned = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

    public SimConditionData ToSimConditionData()
    {
        var data = new SimConditionData
        {
            lp = lp,
            ce = ce,
            mh = mh,
            ph = ph,
            at = at,
            ap = ap,
            al = al,
            snackStock = snackStock,
            globalRumorLevel = globalRumorLevel,
            day = day,
            timeBlock = timeBlock,
            isBurnedOut = isBurnedOut,
            activeStatuses = activeStatuses,
            config = config,
            warnLogger = warnLogger
        };
        foreach (var kv in flags) data.flags[kv.Key] = kv.Value;
        foreach (var kv in npcDaysSinceInteract) data.npcDaysSinceInteract[kv.Key] = kv.Value;
        foreach (var kv in npcGuanxi) data.npcGuanxi[kv.Key] = kv.Value;
        foreach (var kv in npcLoneliness) data.npcLoneliness[kv.Key] = kv.Value;
        foreach (var kv in npcAffection) data.npcAffection[kv.Key] = kv.Value;
        foreach (int id in activePromiseNpcIds) data.activePromiseNpcIds.Add(id);
        foreach (int eid in completedEvents) data.completedEvents.Add(eid);
        foreach (var kv in eventTriggerCounts) data.eventTriggerCounts[kv.Key] = kv.Value;
        foreach (string app in appsLearned) data.appsLearned.Add(app);
        return data;
    }

    public bool HasFlag(string flagName, int minVal = 1)
    {
        if (string.IsNullOrEmpty(flagName)) return false;
        return flags.TryGetValue(flagName, out int v) && v >= minVal;
    }

    public bool HasActivePromise(int npcId)
    {
        if (activePromiseNpcIds.Contains(npcId)) return true;
        // Fallback kompatibilitas EV-02d (traktir Edelweiss 104) sebelum naskah Hari 3 ditambahkan
        if (npcId == 104 && HasFlag("ev02d_traktir_aktif", 1)) return true;
        return false;
    }

    public bool HasStatus(string statusName)
    {
        if (!EventTriggerMatcher.TryParseStatusFlag(statusName, out StatusFlag target))
            return false;

        StatusFlag effective = activeStatuses;
        if (isBurnedOut) effective |= StatusFlag.Burnout;
        return (effective & target) != 0;
    }

    public static DialogueConditionContext CreateFromRuntime()
    {
        var ctx = new DialogueConditionContext();
        BalanceConfig cfg = ActivityCatalog.Instance != null
            ? ActivityCatalog.Instance.Config
            : BalanceConfig.CreateDefaults();
        ctx.config = cfg;

        if (GameManager.Instance != null)
        {
            ctx.day = GameManager.Instance.currentDay;
            ctx.timeBlock = GameManager.Instance.currentTimeBlock.ToString();
            ctx.globalRumorLevel = GameManager.Instance.globalRumorLevel;
        }

        if (PlayerStats.Instance != null)
        {
            ctx.lp = PlayerStats.Instance.languageProficiency;
            ctx.ce = PlayerStats.Instance.culturalEtiquette;
            ctx.mh = PlayerStats.Instance.mentalHealth;
            ctx.ph = PlayerStats.Instance.physicalHealth;
            ctx.at = PlayerStats.Instance.academicTheoretical;
            ctx.ap = PlayerStats.Instance.academicPractical;
            ctx.al = PlayerStats.Instance.appLiteracy;
            ctx.snackStock = PlayerStats.Instance.snackStock;
            ctx.isBurnedOut = PlayerStats.Instance.isBurnedOut;
            ctx.activeStatuses = PlayerStats.Instance.GetActiveStatuses();
            if (PlayerStats.Instance.appsLearned != null)
            {
                foreach (string app in PlayerStats.Instance.appsLearned)
                {
                    if (!string.IsNullOrWhiteSpace(app)) ctx.appsLearned.Add(app);
                }
            }
        }

        if (FlagManager.Instance != null)
        {
            foreach (var kv in FlagManager.Instance.GetAllFlags())
            {
                ctx.flags[kv.Key] = kv.Value;
            }
        }

        if (SocialManager.Instance != null && SocialManager.Instance.relations != null)
        {
            foreach (var rel in SocialManager.Instance.relations)
            {
                ctx.npcDaysSinceInteract[rel.npcId] = rel.daysSinceLastInteract;
                ctx.npcGuanxi[rel.npcId] = rel.guanxiScore;
                ctx.npcLoneliness[rel.npcId] = rel.lonelinessMeter;
                ctx.npcAffection[rel.npcId] = rel.affectionState;
            }
        }

        if (PromiseManager.Instance != null && PromiseManager.Instance.promises != null)
        {
            foreach (var p in PromiseManager.Instance.promises)
            {
                if (p.status == 0)
                {
                    ctx.activePromiseNpcIds.Add(p.npcId);
                }
            }
        }

        if (DatabaseManager.Instance != null)
        {
            try
            {
                DataTable dtCompleted = DatabaseManager.Instance.ExecuteQuery("SELECT event_id FROM tbl_events WHERE is_completed = 1;");
                if (dtCompleted != null)
                {
                    foreach (DataRow row in dtCompleted.Rows)
                    {
                        ctx.completedEvents.Add(Convert.ToInt32(row["event_id"]));
                    }
                }
                DataTable dtLog = DatabaseManager.Instance.ExecuteQuery("SELECT event_id, COUNT(*) AS cnt FROM tbl_event_log WHERE mode_played != 'SKIPPED_CAP' GROUP BY event_id;");
                if (dtLog != null)
                {
                    foreach (DataRow row in dtLog.Rows)
                    {
                        ctx.eventTriggerCounts[Convert.ToInt32(row["event_id"])] = Convert.ToInt32(row["cnt"]);
                    }
                }
            }
            catch { }
        }

        return ctx;
    }
}

/// <summary>
/// Wrapper kompatibilitas menuju SimConditionEvaluator murni C# (tanpa duplikasi logika evaluasi).
/// </summary>
public static class DialogueConditionEvaluator
{
    public static bool Evaluate(string expression, DialogueConditionContext ctx)
    {
        if (string.IsNullOrWhiteSpace(expression)) return true;
        SimConditionData data = ctx != null ? ctx.ToSimConditionData() : new SimConditionData();
        return SimConditionEvaluator.Evaluate(expression, data);
    }

    /// <summary>
    /// Opsi berlabel "[Bahasa]" / "[Etika]" yang syaratnya belum terpenuhi tetap ditampilkan terkunci, supaya pemain
    /// tahu stat itu membuka sesuatu. Mengembalikan "Bahasa 20/25", atau null bila opsi harus disembunyikan.
    /// </summary>
    public static string StatLockLabel(string optionText, string expression, DialogueConditionContext ctx)
    {
        bool lang = optionText.StartsWith("[Bahasa]");
        if (!lang && !optionText.StartsWith("[Etika]")) return null;
        string[] parts = expression.Split(new[] { ">=" }, StringSplitOptions.None);
        if (parts.Length != 2 || parts[0].Trim() != (lang ? "LP" : "CE")) return null;
        BalanceConfig cfg = ctx.config ?? BalanceConfig.CreateDefaults(suppressWarnings: true);
        if (!EventActionParser.TryResolveIntOrConfig(parts[1].Trim(), cfg, out int need, ctx.warnLogger)) return null;
        return lang ? $"Bahasa {ctx.lp}/{need}" : $"Etika {ctx.ce}/{need}";
    }
}
