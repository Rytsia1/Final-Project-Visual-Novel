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
            ctx.isBurnedOut = PlayerStats.Instance.isBurnedOut;
            ctx.activeStatuses = PlayerStats.Instance.GetActiveStatuses();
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
            }
            catch { }
        }

        return ctx;
    }
}

/// <summary>
/// Evaluator deklaratif murni C# untuk kolom condition_expr pada tbl_dialogue_nodes,
/// tbl_dialogue_options, dan tbl_events (07_EVENT.md 5.1).
/// Mendukung:
/// - Logika: || (OR), && (AND), ! (NOT)
/// - Stat & variabel: LP, CE, MH, PH, AT, AP, AL, DAY, DS:<npcId>, GX:<npcId>, LN:<npcId>
/// - Operator perbandingan: >=, <=, >, <, ==, != dengan RHS angka literal atau @kunci (dari BalanceConfig)
/// - Atom boolean: FLAG:<nama>, PROMISE:<npcId>, BURNOUT, STATUS:<nama>, DONE:<eventId>
/// </summary>
public static class DialogueConditionEvaluator
{
    private static readonly string[] ComparisonOperators = { ">=", "<=", "==", "!=", ">", "<" };

    public static bool Evaluate(string expression, DialogueConditionContext ctx)
    {
        if (string.IsNullOrWhiteSpace(expression)) return true;
        if (ctx == null) ctx = new DialogueConditionContext();

        // Precedence: || (paling rendah) -> && -> atom (termasuk !)
        string[] orClauses = expression.Split(new[] { "||" }, StringSplitOptions.None);
        for (int i = 0; i < orClauses.Length; i++)
        {
            if (EvaluateAndClause(orClauses[i], ctx))
            {
                return true;
            }
        }
        return false;
    }

    private static bool EvaluateAndClause(string clause, DialogueConditionContext ctx)
    {
        string[] andParts = clause.Split(new[] { "&&" }, StringSplitOptions.None);
        for (int i = 0; i < andParts.Length; i++)
        {
            if (!EvaluateAtom(andParts[i], ctx))
            {
                return false;
            }
        }
        return true;
    }

    private static bool EvaluateAtom(string rawAtom, DialogueConditionContext ctx)
    {
        string token = rawAtom.Trim();
        if (string.IsNullOrEmpty(token)) return true;

        bool negate = false;
        while (token.StartsWith("!"))
        {
            negate = !negate;
            token = token.Substring(1).Trim();
        }

        bool result = EvaluatePositiveAtom(token, ctx, out bool configMissing);
        // Bila kunci @config hilang, selalu anggap gagal (jangan berbalik jadi true karena negasi)
        if (configMissing) return false;
        return negate ? !result : result;
    }

    private static bool EvaluatePositiveAtom(string token, DialogueConditionContext ctx, out bool configMissing)
    {
        configMissing = false;
        if (string.IsNullOrEmpty(token)) return true;

        // 1. FLAG:nama_flag
        if (token.StartsWith("FLAG:", StringComparison.OrdinalIgnoreCase))
        {
            string flagName = token.Substring(5).Trim();
            return ctx.HasFlag(flagName, 1);
        }

        // 2. PROMISE:npcId
        if (token.StartsWith("PROMISE:", StringComparison.OrdinalIgnoreCase))
        {
            string idStr = token.Substring(8).Trim();
            return int.TryParse(idStr, out int npcId) && ctx.HasActivePromise(npcId);
        }

        // 3. STATUS:nama (Sick, Homesick, Withdrawn, BrainFog, Burnout)
        if (token.StartsWith("STATUS:", StringComparison.OrdinalIgnoreCase))
        {
            string statusName = token.Substring(7).Trim();
            return ctx.HasStatus(statusName);
        }

        // 4. DONE:eventId
        if (token.StartsWith("DONE:", StringComparison.OrdinalIgnoreCase))
        {
            string idStr = token.Substring(5).Trim();
            return int.TryParse(idStr, out int eventId) && ctx.completedEvents.Contains(eventId);
        }

        // 4b. BLOCK:<Pagi|Siang|Malam>
        if (token.StartsWith("BLOCK:", StringComparison.OrdinalIgnoreCase))
        {
            string blockName = token.Substring(6).Trim();
            return string.Equals(ctx.timeBlock, blockName, StringComparison.OrdinalIgnoreCase);
        }

        // 4c. KNOWN:<npcId> (affection_state >= 0)
        if (token.StartsWith("KNOWN:", StringComparison.OrdinalIgnoreCase))
        {
            string idStr = token.Substring(6).Trim();
            return int.TryParse(idStr, out int npcId)
                && ctx.npcAffection.TryGetValue(npcId, out int aff)
                && aff >= 0;
        }

        // 5. BURNOUT
        if (string.Equals(token, "BURNOUT", StringComparison.OrdinalIgnoreCase))
        {
            return ctx.isBurnedOut || (ctx.activeStatuses & StatusFlag.Burnout) != 0;
        }

        // 6. Perbandingan numerik: LHS <op> (INT | @kunci)
        for (int i = 0; i < ComparisonOperators.Length; i++)
        {
            string op = ComparisonOperators[i];
            int idx = token.IndexOf(op, StringComparison.Ordinal);
            if (idx <= 0) continue;

            string lhs = token.Substring(0, idx).Trim();
            string rhsStr = token.Substring(idx + op.Length).Trim();

            if (!TryResolveRhs(rhsStr, ctx, out int rhsVal, out configMissing))
                return false;

            if (!TryResolveNumericLhs(lhs, ctx, out int lhsVal))
                return false;

            return Compare(lhsVal, op, rhsVal);
        }

        return false;
    }

    private static bool TryResolveRhs(string rhsStr, DialogueConditionContext ctx, out int value, out bool configMissing)
    {
        value = 0;
        configMissing = false;
        if (string.IsNullOrWhiteSpace(rhsStr)) return false;

        if (rhsStr.StartsWith("@"))
        {
            BalanceConfig cfg = ctx.config ?? BalanceConfig.CreateDefaults(suppressWarnings: true);
            bool ok = EventActionParser.TryResolveIntOrConfig(rhsStr, cfg, out value, ctx.warnLogger);
            if (!ok) configMissing = true;
            return ok;
        }

        if (int.TryParse(rhsStr, out value))
            return true;

        return TryResolveNumericLhs(rhsStr, ctx, out value);
    }

    private static bool TryResolveNumericLhs(string lhs, DialogueConditionContext ctx, out int value)
    {
        value = 0;
        if (lhs.StartsWith("DS:", StringComparison.OrdinalIgnoreCase))
        {
            string idStr = lhs.Substring(3).Trim();
            if (!int.TryParse(idStr, out int npcId)) return false;
            ctx.npcDaysSinceInteract.TryGetValue(npcId, out value);
            return true;
        }

        if (lhs.StartsWith("GX:", StringComparison.OrdinalIgnoreCase))
        {
            string idStr = lhs.Substring(3).Trim();
            if (!int.TryParse(idStr, out int npcId)) return false;
            ctx.npcGuanxi.TryGetValue(npcId, out value);
            return true;
        }

        if (lhs.StartsWith("LN:", StringComparison.OrdinalIgnoreCase))
        {
            string idStr = lhs.Substring(3).Trim();
            if (!int.TryParse(idStr, out int npcId)) return false;
            ctx.npcLoneliness.TryGetValue(npcId, out value);
            return true;
        }

        switch (lhs.ToUpperInvariant())
        {
            case "LP":  value = ctx.lp;  return true;
            case "CE":  value = ctx.ce;  return true;
            case "MH":  value = ctx.mh;  return true;
            case "PH":  value = ctx.ph;  return true;
            case "AT":  value = ctx.at;  return true;
            case "AP":  value = ctx.ap;  return true;
            case "AL":  value = ctx.al;  return true;
            case "DAY": value = ctx.day; return true;
            default: return false;
        }
    }

    private static bool Compare(int lhs, string op, int rhs)
    {
        switch (op)
        {
            case ">=": return lhs >= rhs;
            case "<=": return lhs <= rhs;
            case ">":  return lhs > rhs;
            case "<":  return lhs < rhs;
            case "==": return lhs == rhs;
            case "!=": return lhs != rhs;
            default:   return false;
        }
    }
}
