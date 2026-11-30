using System;
using System.Collections.Generic;

/// <summary>
/// Snapshot kondisi terisolasi untuk evaluasi condition_expr pada node & opsi dialog.
/// Murni C# tanpa dependensi MonoBehaviour agar dapat dipakai bersama oleh DialogueManager
/// dan pengujian unit EditMode.
/// </summary>
public class DialogueConditionContext
{
    public int lp;
    public int ce;
    public int mh;
    public int ph;
    public int at;
    public int ap;
    public bool isBurnedOut;

    public Dictionary<string, int> flags = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
    public Dictionary<int, int> npcDaysSinceInteract = new Dictionary<int, int>();
    public HashSet<int> activePromiseNpcIds = new HashSet<int>();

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

    public static DialogueConditionContext CreateFromRuntime()
    {
        var ctx = new DialogueConditionContext();

        if (PlayerStats.Instance != null)
        {
            ctx.lp = PlayerStats.Instance.languageProficiency;
            ctx.ce = PlayerStats.Instance.culturalEtiquette;
            ctx.mh = PlayerStats.Instance.mentalHealth;
            ctx.ph = PlayerStats.Instance.physicalHealth;
            ctx.at = PlayerStats.Instance.academicTheoretical;
            ctx.ap = PlayerStats.Instance.academicPractical;
            ctx.isBurnedOut = PlayerStats.Instance.isBurnedOut;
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

        return ctx;
    }
}

/// <summary>
/// Evaluator deklaratif murni C# untuk kolom condition_expr pada tbl_dialogue_nodes dan tbl_dialogue_options.
/// Mendukung:
/// - Logika: || (OR), && (AND), ! (NOT)
/// - Stat: LP, CE, MH, PH, AT, AP dengan operator >=, <=, >, <, ==, != (mis. "LP >= 10", "MH < 40")
/// - Flag: "FLAG:nama_flag" atau "!FLAG:nama_flag"
/// - Janji aktif: "PROMISE:104" (mengecek tbl_promises aktif / fallback ev02d_traktir_aktif)
/// - Hari tanpa interaksi NPC: "DS:104 < 4", "DS:104 >= 4"
/// - Status burnout: "BURNOUT" / "!BURNOUT"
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

        bool result = EvaluatePositiveAtom(token, ctx);
        return negate ? !result : result;
    }

    private static bool EvaluatePositiveAtom(string token, DialogueConditionContext ctx)
    {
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

        // 3. BURNOUT
        if (string.Equals(token, "BURNOUT", StringComparison.OrdinalIgnoreCase))
        {
            return ctx.isBurnedOut;
        }

        // 4. Perbandingan numerik: STAT <op> INT atau DS:<npcId> <op> INT
        for (int i = 0; i < ComparisonOperators.Length; i++)
        {
            string op = ComparisonOperators[i];
            int idx = token.IndexOf(op, StringComparison.Ordinal);
            if (idx <= 0) continue;

            string lhs = token.Substring(0, idx).Trim();
            string rhsStr = token.Substring(idx + op.Length).Trim();
            if (!int.TryParse(rhsStr, out int rhsVal)) return false;

            if (!TryResolveNumericLhs(lhs, ctx, out int lhsVal)) return false;
            return Compare(lhsVal, op, rhsVal);
        }

        return false;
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

        switch (lhs.ToUpperInvariant())
        {
            case "LP": value = ctx.lp; return true;
            case "CE": value = ctx.ce; return true;
            case "MH": value = ctx.mh; return true;
            case "PH": value = ctx.ph; return true;
            case "AT": value = ctx.at; return true;
            case "AP": value = ctx.ap; return true;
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
