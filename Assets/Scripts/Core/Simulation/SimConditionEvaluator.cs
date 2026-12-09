using System;
using System.Collections.Generic;

namespace Tokimemo.Simulation
{
    /// <summary>
    /// Snapshot kondisi murni C# untuk evaluasi condition_expr secara tunggal baik di runtime
    /// maupun di simulator headless / pengujian EditMode.
    /// </summary>
    public class SimConditionData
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

        public static string NormalizeAppName(string rawCodeOrName)
        {
            if (string.IsNullOrWhiteSpace(rawCodeOrName)) return string.Empty;
            string compact = rawCodeOrName.Trim().Replace(" ", "").Replace("_", "").ToUpperInvariant();
            switch (compact)
            {
                case "WECHATPAY":
                case "TONGXINPAY": return "Tongxin Pay";
                case "ALIPAY":
                case "HUIPAY": return "Huipay";
                case "TAOBAO":
                case "XIAOSHI": return "Xiaoshi";
                case "BAIDUMAP":
                case "BAIDUMAPS":
                case "PETADITUYUN":
                case "DITUYUN": return "Peta Dituyun";
                default: return rawCodeOrName.Trim();
            }
        }

        public bool HasApp(string appCodeOrName)
        {
            if (appsLearned == null || appsLearned.Count == 0 || string.IsNullOrWhiteSpace(appCodeOrName))
                return false;

            string trimmed = appCodeOrName.Trim();
            if (appsLearned.Contains(trimmed)) return true;

            string canonical = NormalizeAppName(trimmed);
            if (!string.IsNullOrEmpty(canonical) && appsLearned.Contains(canonical))
                return true;

            foreach (string learned in appsLearned)
            {
                if (string.Equals(NormalizeAppName(learned), canonical, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public bool HasFlag(string flagName, int minVal = 1)
        {
            if (string.IsNullOrEmpty(flagName)) return false;
            return flags.TryGetValue(flagName, out int v) && v >= minVal;
        }

        public bool HasActivePromise(int npcId)
        {
            if (activePromiseNpcIds.Contains(npcId)) return true;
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
    }

    /// <summary>
    /// Evaluator deklaratif murni C# untuk seluruh ekspresi condition_expr:
    /// - Logika: || (OR), && (AND), ! (NOT)
    /// - Stat & variabel: LP, CE, MH, PH, AT, AP, AL, DAY, DS:<npc>, GX:<npc>, LN:<npc>, AFF:<npc>, EVTVAR:<eventId>:<mod>
    /// - Operator perbandingan: >=, <=, ==, !=, >, < dengan RHS literal, variabel lain, atau @kunci
    /// - Atom boolean: FLAG:<nama>, PROMISE:<npcId>, STATUS:<nama>, DONE:<eventId>, BLOCK:<blok>, KNOWN:<npcId>, BURNOUT
    /// </summary>
    public static class SimConditionEvaluator
    {
        private static readonly string[] ComparisonOperators = { ">=", "<=", "==", "!=", ">", "<" };

        public static bool Evaluate(string expression, SimConditionData ctx)
        {
            if (string.IsNullOrWhiteSpace(expression)) return true;
            if (ctx == null) ctx = new SimConditionData();
            return EvaluateOrClause(expression, ctx, out _);
        }

        private static bool EvaluateOrClause(string expression, SimConditionData ctx, out bool configMissing)
        {
            configMissing = false;
            List<string> orClauses = SplitTopLevel(expression, "||");
            for (int i = 0; i < orClauses.Count; i++)
            {
                bool clauseOk = EvaluateAndClause(orClauses[i], ctx, out bool clauseMissing);
                if (clauseMissing) configMissing = true;
                if (!clauseMissing && clauseOk)
                {
                    return true;
                }
            }
            return false;
        }

        private static bool EvaluateAndClause(string clause, SimConditionData ctx, out bool configMissing)
        {
            configMissing = false;
            List<string> andParts = SplitTopLevel(clause, "&&");
            for (int i = 0; i < andParts.Count; i++)
            {
                bool atomOk = EvaluateAtom(andParts[i], ctx, out bool atomMissing);
                if (atomMissing)
                {
                    configMissing = true;
                    return false;
                }
                if (!atomOk)
                {
                    return false;
                }
            }
            return true;
        }

        private static List<string> SplitTopLevel(string input, string op)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(input))
            {
                result.Add(string.Empty);
                return result;
            }

            int depth = 0;
            int lastStart = 0;
            for (int i = 0; i <= input.Length - op.Length; i++)
            {
                char c = input[i];
                if (c == '(') depth++;
                else if (c == ')' && depth > 0) depth--;
                else if (depth == 0 && string.Compare(input, i, op, 0, op.Length, StringComparison.Ordinal) == 0)
                {
                    result.Add(input.Substring(lastStart, i - lastStart));
                    lastStart = i + op.Length;
                    i += op.Length - 1;
                }
            }
            result.Add(input.Substring(lastStart));
            return result;
        }

        private static bool EvaluateAtom(string rawAtom, SimConditionData ctx, out bool configMissing)
        {
            configMissing = false;
            string token = rawAtom.Trim();
            if (string.IsNullOrEmpty(token)) return true;

            bool negate = false;
            while (token.StartsWith("!"))
            {
                negate = !negate;
                token = token.Substring(1).Trim();
            }

            bool result;
            if (IsWrappedInBalancedParens(token))
            {
                string inner = token.Substring(1, token.Length - 2);
                result = EvaluateOrClause(inner, ctx, out configMissing);
            }
            else
            {
                result = EvaluatePositiveAtom(token, ctx, out configMissing);
            }

            if (configMissing) return false;
            return negate ? !result : result;
        }

        private static bool IsWrappedInBalancedParens(string s)
        {
            if (string.IsNullOrEmpty(s) || s.Length < 2 || s[0] != '(' || s[s.Length - 1] != ')')
                return false;

            int depth = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == '(') depth++;
                else if (s[i] == ')')
                {
                    depth--;
                    if (depth == 0 && i < s.Length - 1)
                        return false;
                    if (depth < 0)
                        return false;
                }
            }
            return depth == 0;
        }

        private static bool EvaluatePositiveAtom(string token, SimConditionData ctx, out bool configMissing)
        {
            configMissing = false;
            if (string.IsNullOrEmpty(token)) return true;

            if (token.StartsWith("FLAG:", StringComparison.OrdinalIgnoreCase) && !ContainsComparisonOperator(token))
            {
                string flagName = token.Substring(5).Trim();
                return ctx.HasFlag(flagName, 1);
            }

            if (token.StartsWith("PROMISE:", StringComparison.OrdinalIgnoreCase))
            {
                string idStr = token.Substring(8).Trim();
                return int.TryParse(idStr, out int npcId) && ctx.HasActivePromise(npcId);
            }

            if (token.StartsWith("STATUS:", StringComparison.OrdinalIgnoreCase))
            {
                string statusName = token.Substring(7).Trim();
                return ctx.HasStatus(statusName);
            }

            if (token.StartsWith("DONE:", StringComparison.OrdinalIgnoreCase))
            {
                string idStr = token.Substring(5).Trim();
                return int.TryParse(idStr, out int eventId) && ctx.completedEvents.Contains(eventId);
            }

            if (token.StartsWith("BLOCK:", StringComparison.OrdinalIgnoreCase))
            {
                string blockName = token.Substring(6).Trim();
                return string.Equals(ctx.timeBlock, blockName, StringComparison.OrdinalIgnoreCase);
            }

            if (token.StartsWith("KNOWN:", StringComparison.OrdinalIgnoreCase))
            {
                string idStr = token.Substring(6).Trim();
                return int.TryParse(idStr, out int npcId)
                    && ctx.npcAffection.TryGetValue(npcId, out int aff)
                    && aff >= 0;
            }

            if (token.StartsWith("AWAY:", StringComparison.OrdinalIgnoreCase))
            {
                string idStr = token.Substring(5).Trim();
                return int.TryParse(idStr, out int npcId) && NpcPresence.IsAway(npcId, ctx.day);
            }

            if (token.StartsWith("PRESENT:", StringComparison.OrdinalIgnoreCase))
            {
                string idStr = token.Substring(8).Trim();
                return int.TryParse(idStr, out int npcId) && NpcPresence.IsPresent(npcId, ctx.day);
            }

            if (token.StartsWith("APP:", StringComparison.OrdinalIgnoreCase))
            {
                string appCode = token.Substring(4).Trim();
                return ctx.HasApp(appCode);
            }

            if (string.Equals(token, "BURNOUT", StringComparison.OrdinalIgnoreCase))
            {
                return ctx.isBurnedOut || (ctx.activeStatuses & StatusFlag.Burnout) != 0;
            }

            if (string.Equals(token, "TAHU_INFO_GRUP", StringComparison.OrdinalIgnoreCase))
            {
                return Evaluate("LP >= @lp_tier1 || AL >= 1 || FLAG:tx_cek_grup || GX:104 >= @companion_min_guanxi", ctx);
            }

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

        private static bool TryResolveRhs(string rhsStr, SimConditionData ctx, out int value, out bool configMissing)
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

        private static bool ContainsComparisonOperator(string token)
        {
            for (int i = 0; i < ComparisonOperators.Length; i++)
            {
                if (token.IndexOf(ComparisonOperators[i], StringComparison.Ordinal) > 0)
                    return true;
            }
            return false;
        }

        private static bool TryResolveNumericLhs(string lhs, SimConditionData ctx, out int value)
        {
            value = 0;
            if (lhs.StartsWith("FLAG:", StringComparison.OrdinalIgnoreCase))
            {
                string flagName = lhs.Substring(5).Trim();
                if (string.IsNullOrEmpty(flagName)) return false;
                ctx.flags.TryGetValue(flagName, out value);
                return true;
            }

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

            if (lhs.StartsWith("AFF:", StringComparison.OrdinalIgnoreCase))
            {
                string idStr = lhs.Substring(4).Trim();
                if (!int.TryParse(idStr, out int npcId)) return false;
                if (!ctx.npcAffection.TryGetValue(npcId, out value)) value = -1;
                return true;
            }

            if (lhs.StartsWith("EVTVAR:", StringComparison.OrdinalIgnoreCase))
            {
                string rest = lhs.Substring(7).Trim();
                string[] parts = rest.Split(':');
                if (parts.Length < 1 || !int.TryParse(parts[0].Trim(), out int eventId)) return false;
                int mod = 2;
                if (parts.Length >= 2 && int.TryParse(parts[1].Trim(), out int parsedMod) && parsedMod > 0)
                {
                    mod = parsedMod;
                }
                ctx.eventTriggerCounts.TryGetValue(eventId, out int count);
                value = Math.Max(0, count - 1) % mod;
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
                case "SNACK":
                case "SNACK_STOCK": value = ctx.snackStock; return true;
                case "RUMOR":
                case "RUMOR_LEVEL": value = ctx.globalRumorLevel; return true;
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
}
