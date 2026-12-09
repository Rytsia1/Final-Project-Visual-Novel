using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Tokimemo.Simulation
{
    /// <summary>
    /// Titik cek (trigger point) pemicu event terkondisi (07_EVENT.md bagian 2).
    /// </summary>
    public enum EventTriggerPoint
    {
        BLOCK_START,
        AFTER_ACTIVITY,
        END_OF_DAY,
        STATUS_ONSET
    }

    /// <summary>
    /// Aturan pengulangan event terkondisi (07_EVENT.md bagian 4).
    /// </summary>
    public enum EventRepeatMode
    {
        ONCE,
        ONCE_PER_DAY,
        ONCE_PER_ONSET,
        FIRST_FULL_THEN_TOAST
    }

    /// <summary>
    /// Mode penayangan yang dicatat ke tbl_event_log & TelemetryLogger.
    /// </summary>
    public enum EventLogMode
    {
        FULL,
        TOAST,
        SKIPPED_CAP
    }

    /// <summary>
    /// Satu baris log riwayat pemicu event (cermin tbl_event_log).
    /// </summary>
    [Serializable]
    public struct EventLogEntry
    {
        public int logId;
        public int eventId;
        public int day;
        public string timeBlock;
        public string triggerPoint;
        public string modePlayed;
        public int startNodeId;
    }

    /// <summary>
    /// Ringkasan riwayat pemicu event murni C# untuk evaluasi repeat_mode & cooldown
    /// tanpa ketergantungan SQLite langsung (dipakai runtime & tes EditMode).
    /// </summary>
    public class EventHistorySnapshot
    {
        private readonly Dictionary<int, int> _lastPlayedDay = new Dictionary<int, int>();
        private readonly HashSet<int> _playedFullEvents = new HashSet<int>();
        private readonly HashSet<int> _playedAnyEvents = new HashSet<int>();
        private readonly HashSet<int> _onsetConditionWasTrue = new HashSet<int>();

        public void Record(int eventId, int day, string modePlayed)
        {
            if (string.Equals(modePlayed, "SKIPPED_CAP", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            _playedAnyEvents.Add(eventId);
            if (!_lastPlayedDay.TryGetValue(eventId, out int existing) || day > existing)
            {
                _lastPlayedDay[eventId] = day;
            }
            if (string.Equals(modePlayed, "FULL", StringComparison.OrdinalIgnoreCase))
            {
                _playedFullEvents.Add(eventId);
            }
        }

        public void SetOnsetActive(int eventId, bool isConditionTrue)
        {
            if (isConditionTrue) _onsetConditionWasTrue.Add(eventId);
            else _onsetConditionWasTrue.Remove(eventId);
        }

        public bool WasOnsetActive(int eventId) => _onsetConditionWasTrue.Contains(eventId);
        public bool HasPlayedFull(int eventId) => _playedFullEvents.Contains(eventId);
        public bool HasPlayedAny(int eventId) => _playedAnyEvents.Contains(eventId);

        public int GetLastPlayedDay(int eventId)
        {
            return _lastPlayedDay.TryGetValue(eventId, out int day) ? day : 0;
        }

        public bool HasPlayedEventInRangeOnDay(int minEventId, int maxEventId, int day)
        {
            foreach (var kv in _lastPlayedDay)
            {
                if (kv.Key >= minEventId && kv.Key <= maxEventId && kv.Value == day && _playedFullEvents.Contains(kv.Key))
                    return true;
            }
            return false;
        }

        public bool HasPlayedMainStoryOnDay(int day)
        {
            return HasPlayedEventInRangeOnDay(1500, 1509, day) || HasPlayedEventInRangeOnDay(1520, 1529, day);
        }

        public static bool IsMainStoryEvent(int eventId)
        {
            return (eventId >= 1500 && eventId <= 1509) || (eventId >= 1520 && eventId <= 1529);
        }

        public static bool IsCharacterArcEvent(int eventId)
        {
            return (eventId >= 1510 && eventId <= 1519) || (eventId >= 1530 && eventId <= 1549);
        }
    }

    /// <summary>
    /// Pencocokan trigger_point dan trigger_param murni C# (07_EVENT.md bagian 2).
    /// </summary>
    public static class EventTriggerMatcher
    {
        public static EventTriggerPoint ParseTriggerPoint(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return EventTriggerPoint.BLOCK_START;
            if (Enum.TryParse(raw.Trim(), true, out EventTriggerPoint parsed))
                return parsed;
            return EventTriggerPoint.BLOCK_START;
        }

        public static EventRepeatMode ParseRepeatMode(string raw, bool legacyIsRepeatable)
        {
            if (!string.IsNullOrWhiteSpace(raw) && Enum.TryParse(raw.Trim(), true, out EventRepeatMode parsed))
            {
                // Kompatibilitas lama: is_repeatable = 1 saat repeat_mode masih default ONCE => ONCE_PER_DAY
                if (parsed == EventRepeatMode.ONCE && legacyIsRepeatable)
                {
                    return EventRepeatMode.ONCE_PER_DAY;
                }
                return parsed;
            }
            return legacyIsRepeatable ? EventRepeatMode.ONCE_PER_DAY : EventRepeatMode.ONCE;
        }

        /// <summary>
        /// Mencocokkan trigger_point & trigger_param event terhadap titik cek aktual.
        /// Format trigger_param:
        /// - Kosong/null: cocok dengan semua parameter pada trigger_point yang sama.
        /// - Daftar dipisah koma, mis. "SO-01,UR-02" atau "UR-02:FAIL" atau "Sick,Burnout".
        /// - Untuk AFTER_ACTIVITY dengan actualParam "UR-02:FAIL":
        ///   * token "UR-02:FAIL" cocok persis;
        ///   * token "UR-02" (tanpa suffix outcome) cocok untuk baik "UR-02:OK" maupun "UR-02:FAIL".
        /// </summary>
        public static bool Matches(
            EventTriggerPoint eventTp,
            string eventTriggerParam,
            EventTriggerPoint actualTp,
            string actualParam)
        {
            if (eventTp != actualTp) return false;
            if (string.IsNullOrWhiteSpace(eventTriggerParam)) return true;
            if (string.IsNullOrWhiteSpace(actualParam)) return false;

            string[] actualTokens = actualParam.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            string[] eventTokens = eventTriggerParam.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < eventTokens.Length; i++)
            {
                string expected = eventTokens[i].Trim();
                if (string.IsNullOrEmpty(expected)) continue;

                for (int j = 0; j < actualTokens.Length; j++)
                {
                    string actual = actualTokens[j].Trim();
                    if (string.IsNullOrEmpty(actual)) continue;

                    if (string.Equals(expected, actual, StringComparison.OrdinalIgnoreCase))
                        return true;

                    // Untuk AFTER_ACTIVITY: token tanpa ':' (mis. "UR-01") cocok dengan "UR-01:OK" maupun "UR-01:FAIL"
                    if (actualTp == EventTriggerPoint.AFTER_ACTIVITY && expected.IndexOf(':') < 0)
                    {
                        int colonIdx = actual.IndexOf(':');
                        string actualBase = colonIdx > 0 ? actual.Substring(0, colonIdx).Trim() : actual;
                        if (string.Equals(expected, actualBase, StringComparison.OrdinalIgnoreCase))
                            return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Memeriksa apakah salah satu status pada blocked_by_status (dipisah koma) sedang aktif.
        /// </summary>
        public static bool IsBlockedByStatus(string blockedByStatus, StatusFlag activeStatuses)
        {
            if (string.IsNullOrWhiteSpace(blockedByStatus) || activeStatuses == StatusFlag.None)
                return false;

            string[] tokens = blockedByStatus.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < tokens.Length; i++)
            {
                if (TryParseStatusFlag(tokens[i], out StatusFlag flag) && (activeStatuses & flag) != 0)
                {
                    return true;
                }
            }
            return false;
        }

        public static bool TryParseStatusFlag(string raw, out StatusFlag flag)
        {
            flag = StatusFlag.None;
            if (string.IsNullOrWhiteSpace(raw)) return false;

            switch (raw.Trim().ToLowerInvariant())
            {
                case "burnout":
                    flag = StatusFlag.Burnout;
                    return true;
                case "sick":
                case "sakit":
                    flag = StatusFlag.Sick;
                    return true;
                case "homesick":
                    flag = StatusFlag.Homesick;
                    return true;
                case "withdrawn":
                case "menarik diri":
                case "menarik_diri":
                    flag = StatusFlag.Withdrawn;
                    return true;
                case "brainfog":
                case "brain fog":
                case "brain_fog":
                    flag = StatusFlag.BrainFog;
                    return true;
                default:
                    return false;
            }
        }

        public static string FormatStatusFlagsParam(StatusFlag flags)
        {
            if (flags == StatusFlag.None) return "";
            var names = new List<string>();
            if ((flags & StatusFlag.Burnout) != 0) names.Add("Burnout");
            if ((flags & StatusFlag.Sick) != 0) names.Add("Sick");
            if ((flags & StatusFlag.Homesick) != 0) names.Add("Homesick");
            if ((flags & StatusFlag.Withdrawn) != 0) names.Add("Withdrawn");
            if ((flags & StatusFlag.BrainFog) != 0) names.Add("BrainFog");
            return string.Join(",", names);
        }
    }

    /// <summary>
    /// Aturan kelayakan ulang event (ONCE, ONCE_PER_DAY, ONCE_PER_ONSET, FIRST_FULL_THEN_TOAST)
    /// & cooldown berbasis EventHistorySnapshot (murni C#).
    /// </summary>
    public static class EventRepeatRules
    {
        public static bool CanTrigger(
            int eventId,
            EventRepeatMode mode,
            bool isCompleted,
            EventTriggerPoint triggerPoint,
            int cooldownDays,
            int currentDay,
            EventHistorySnapshot history,
            BalanceConfig cfg,
            out EventLogMode modeToPlay)
        {
            modeToPlay = EventLogMode.FULL;
            history = history ?? new EventHistorySnapshot();
            cfg = cfg ?? BalanceConfig.CreateDefaults();

            int lastDay = history.GetLastPlayedDay(eventId);
            int effectiveCooldown = triggerPoint == EventTriggerPoint.STATUS_ONSET
                ? Math.Max(cooldownDays, cfg.EvStatusCooldownDays)
                : Math.Max(0, cooldownDays);

            switch (mode)
            {
                case EventRepeatMode.ONCE:
                    if (isCompleted || history.HasPlayedAny(eventId))
                        return false;
                    modeToPlay = EventLogMode.FULL;
                    return true;

                case EventRepeatMode.ONCE_PER_DAY:
                    if (lastDay > 0 && lastDay == currentDay)
                        return false;
                    if (effectiveCooldown > 0 && lastDay > 0 && (currentDay - lastDay) < effectiveCooldown)
                        return false;
                    modeToPlay = EventLogMode.FULL;
                    return true;

                case EventRepeatMode.ONCE_PER_ONSET:
                    if (history.WasOnsetActive(eventId))
                        return false;
                    if (effectiveCooldown > 0 && lastDay > 0 && (currentDay - lastDay) < effectiveCooldown)
                        return false;
                    modeToPlay = EventLogMode.FULL;
                    return true;

                case EventRepeatMode.FIRST_FULL_THEN_TOAST:
                    if (effectiveCooldown > 0 && lastDay > 0 && (currentDay - lastDay) < effectiveCooldown)
                        return false;
                    // Untuk titik cek berbasis blok (bukan transisi onset / bukan gagal aktivitas), cegah spam di hari sama
                    if ((triggerPoint == EventTriggerPoint.BLOCK_START || triggerPoint == EventTriggerPoint.END_OF_DAY)
                        && lastDay > 0 && lastDay == currentDay)
                    {
                        return false;
                    }
                    modeToPlay = history.HasPlayedFull(eventId) ? EventLogMode.TOAST : EventLogMode.FULL;
                    return true;

                default:
                    return !isCompleted;
            }
        }
    }

    public enum EventActionType
    {
        Unknown,
        PrepD4,
        SetBg,
        BgPrologue,
        BgBedroom,
        ApplyActivity,
        AdvanceTo,
        EvalWeekly,
        EvalMidterm,
        RumorReset,
        SetFlag,
        AddGx,
        AddStat,
        ForceActivityNextBlock,
        HudStatus,
        CreatePromise,
        SetPromiseDeadline,
        AddSnack,
        ResetDs,
        OpenWeChatComposer,
        InitNpc,
        DeferDialogueNextBlock,
        ConsumeSlotOnComplete,
        Ms3Jalur,
        Ms4Init,
        Ms4Hitung,
        Ms4Rencana,
        Ms5Init,
        Ms5JanjiTertulis,
        Ms5Hasil
    }

    /// <summary>
    /// Representasi satu aksi terurai dari kolom on_start_action / on_complete_action.
    /// </summary>
    public class ParsedEventAction
    {
        public EventActionType type;
        public string rawToken;
        public string conditionExpr; // opsional: IF:<condExpr> => <aksi>
        public string arg1;      // path / kode aktivitas / nama flag / nama stat / block / kode HUD / npcId
        public string arg2;      // nilai / @kunci / on|off / target stat / cancelNodeId
        public string arg3;      // mode opsional (mis. "sapa" / "SO-02" untuk WeChat composer non-izin)
        public string passFlagName; // opsional: flag yg diset saat cek composer lolos (OPEN_WECHAT_COMPOSER:...:SET_FLAG:<nama>)
        public int targetNpcId;  // untuk ADD_GX, APPLY_ACTIVITY:npc=, FORCE_ACTIVITY_NEXT_BLOCK:companion=
        public bool bypassReq;   // opsional: bypass=1 pada APPLY_ACTIVITY
        public bool choosePractical; // opsional: focus=AP pada APPLY_ACTIVITY ber-acad_choice
        public List<int> partyNpcIds = new List<int>();
    }

    /// <summary>
    /// Parser deklaratif murni C# untuk kolom on_start_action & on_complete_action (07_EVENT.md 5.2).
    /// </summary>
    public static class EventActionParser
    {
        private static readonly Regex ConfigKeyRegex = new Regex(@"@([A-Za-z0-9_]+)", RegexOptions.Compiled);

        public static List<ParsedEventAction> Parse(string actionExpr)
        {
            var result = new List<ParsedEventAction>();
            if (string.IsNullOrWhiteSpace(actionExpr)) return result;

            string[] parts = actionExpr.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string token = parts[i].Trim();
                if (string.IsNullOrEmpty(token)) continue;
                result.Add(ParseSingle(token));
            }
            return result;
        }

        private static ParsedEventAction ParseSingle(string token)
        {
            string condExpr = null;
            string effectiveToken = token;
            if (token.StartsWith("IF:", StringComparison.OrdinalIgnoreCase))
            {
                int arrowIdx = token.IndexOf("=>", StringComparison.Ordinal);
                if (arrowIdx > 3)
                {
                    condExpr = token.Substring(3, arrowIdx - 3).Trim();
                    effectiveToken = token.Substring(arrowIdx + 2).Trim();
                }
            }

            var action = new ParsedEventAction { rawToken = token, conditionExpr = condExpr, type = EventActionType.Unknown };

            if (string.Equals(effectiveToken, "PREP_D4", StringComparison.OrdinalIgnoreCase))
            {
                action.type = EventActionType.PrepD4;
                return action;
            }
            if (string.Equals(effectiveToken, "MS3_JALUR", StringComparison.OrdinalIgnoreCase))
            {
                action.type = EventActionType.Ms3Jalur;
                return action;
            }
            if (string.Equals(effectiveToken, "BG_PROLOGUE", StringComparison.OrdinalIgnoreCase))
            {
                action.type = EventActionType.BgPrologue;
                return action;
            }
            if (string.Equals(effectiveToken, "BG_BEDROOM", StringComparison.OrdinalIgnoreCase))
            {
                action.type = EventActionType.BgBedroom;
                return action;
            }
            if (string.Equals(effectiveToken, "EVAL_WEEKLY", StringComparison.OrdinalIgnoreCase))
            {
                action.type = EventActionType.EvalWeekly;
                return action;
            }
            if (string.Equals(effectiveToken, "EVAL_MIDTERM", StringComparison.OrdinalIgnoreCase))
            {
                action.type = EventActionType.EvalMidterm;
                return action;
            }
            if (string.Equals(effectiveToken, "CONSUME_SLOT_ON_COMPLETE", StringComparison.OrdinalIgnoreCase))
            {
                action.type = EventActionType.ConsumeSlotOnComplete;
                return action;
            }
            if (string.Equals(effectiveToken, "MS4_INIT", StringComparison.OrdinalIgnoreCase))
            {
                action.type = EventActionType.Ms4Init;
                return action;
            }
            if (string.Equals(effectiveToken, "MS4_HITUNG", StringComparison.OrdinalIgnoreCase))
            {
                action.type = EventActionType.Ms4Hitung;
                return action;
            }
            if (string.Equals(effectiveToken, "MS5_INIT", StringComparison.OrdinalIgnoreCase))
            {
                action.type = EventActionType.Ms5Init;
                return action;
            }
            if (string.Equals(effectiveToken, "MS5_JANJI_TERTULIS", StringComparison.OrdinalIgnoreCase))
            {
                action.type = EventActionType.Ms5JanjiTertulis;
                return action;
            }
            if (string.Equals(effectiveToken, "MS5_HASIL", StringComparison.OrdinalIgnoreCase))
            {
                action.type = EventActionType.Ms5Hasil;
                return action;
            }

            int firstColon = effectiveToken.IndexOf(':');
            if (firstColon <= 0) return action;

            string verb = effectiveToken.Substring(0, firstColon).Trim().ToUpperInvariant();
            string rest = effectiveToken.Substring(firstColon + 1).Trim();

            switch (verb)
            {
                case "SET_BG":
                    action.type = EventActionType.SetBg;
                    action.arg1 = rest;
                    break;

                case "ADVANCE_TO":
                    action.type = EventActionType.AdvanceTo;
                    action.arg1 = rest;
                    break;

                case "RUMOR_RESET":
                    action.type = EventActionType.RumorReset;
                    action.arg1 = rest;
                    break;

                case "SET_FLAG":
                {
                    action.type = EventActionType.SetFlag;
                    int eq = rest.IndexOf('=');
                    if (eq > 0)
                    {
                        action.arg1 = rest.Substring(0, eq).Trim();
                        action.arg2 = rest.Substring(eq + 1).Trim();
                    }
                    else
                    {
                        action.arg1 = rest;
                        action.arg2 = "1";
                    }
                    break;
                }

                case "ADD_GX":
                {
                    action.type = EventActionType.AddGx;
                    string[] sub = rest.Split(':');
                    if (sub.Length >= 2)
                    {
                        int.TryParse(sub[0].Trim(), out action.targetNpcId);
                        action.arg1 = sub[0].Trim();
                        action.arg2 = sub[1].Trim();
                    }
                    break;
                }

                case "ADD_STAT":
                {
                    action.type = EventActionType.AddStat;
                    string[] sub = rest.Split(':');
                    if (sub.Length >= 2)
                    {
                        action.arg1 = sub[0].Trim().ToUpperInvariant();
                        action.arg2 = sub[1].Trim();
                    }
                    break;
                }

                case "APPLY_ACTIVITY":
                {
                    action.type = EventActionType.ApplyActivity;
                    string[] sub = rest.Split(':');
                    if (sub.Length >= 1)
                    {
                        action.arg1 = sub[0].Trim().ToUpperInvariant();
                    }
                    for (int k = 1; k < sub.Length; k++)
                    {
                        string opt = sub[k].Trim();
                        if (opt.StartsWith("party=", StringComparison.OrdinalIgnoreCase))
                        {
                            string listStr = opt.Substring("party=".Length);
                            foreach (string idPart in listStr.Split(','))
                            {
                                if (int.TryParse(idPart.Trim(), out int pid))
                                    action.partyNpcIds.Add(pid);
                            }
                        }
                        else if (opt.StartsWith("npc=", StringComparison.OrdinalIgnoreCase))
                        {
                            string npcVal = opt.Substring("npc=".Length).Trim();
                            if (!int.TryParse(npcVal, out action.targetNpcId))
                            {
                                action.arg2 = npcVal;
                            }
                        }
                        else if (opt.StartsWith("late=", StringComparison.OrdinalIgnoreCase))
                        {
                            string lateVal = opt.Substring("late=".Length).Trim();
                            if (lateVal == "1" || string.Equals(lateVal, "true", StringComparison.OrdinalIgnoreCase))
                            {
                                action.arg2 = "LATE";
                            }
                        }
                        else if (opt.StartsWith("bypass=", StringComparison.OrdinalIgnoreCase))
                        {
                            string bv = opt.Substring("bypass=".Length).Trim();
                            action.bypassReq = bv == "1" || string.Equals(bv, "true", StringComparison.OrdinalIgnoreCase);
                        }
                        else if (opt.StartsWith("focus=", StringComparison.OrdinalIgnoreCase))
                        {
                            string fv = opt.Substring("focus=".Length).Trim();
                            action.choosePractical = string.Equals(fv, "AP", StringComparison.OrdinalIgnoreCase)
                                                  || string.Equals(fv, "practical", StringComparison.OrdinalIgnoreCase);
                        }
                        else if (action.targetNpcId <= 0 && int.TryParse(opt, out int bareNpc))
                        {
                            action.targetNpcId = bareNpc;
                        }
                    }
                    break;
                }

                case "FORCE_ACTIVITY_NEXT_BLOCK":
                {
                    action.type = EventActionType.ForceActivityNextBlock;
                    string[] sub = rest.Split(':');
                    if (sub.Length >= 1)
                    {
                        action.arg1 = sub[0].Trim().ToUpperInvariant();
                    }
                    for (int k = 1; k < sub.Length; k++)
                    {
                        string opt = sub[k].Trim();
                        if (opt.StartsWith("companion=", StringComparison.OrdinalIgnoreCase))
                        {
                            int.TryParse(opt.Substring("companion=".Length).Trim(), out action.targetNpcId);
                        }
                        else if (opt.StartsWith("npc=", StringComparison.OrdinalIgnoreCase))
                        {
                            int.TryParse(opt.Substring("npc=".Length).Trim(), out action.targetNpcId);
                        }
                        else if (opt.StartsWith("cancel=", StringComparison.OrdinalIgnoreCase))
                        {
                            action.arg2 = opt.Substring("cancel=".Length).Trim();
                        }
                    }
                    break;
                }

                case "INIT_NPC":
                {
                    action.type = EventActionType.InitNpc;
                    string[] sub = rest.Split(':');
                    if (sub.Length >= 1) int.TryParse(sub[0].Trim(), out action.targetNpcId);
                    if (sub.Length >= 2) action.arg1 = sub[1].Trim();
                    break;
                }

                case "DEFER_DIALOGUE_NEXT_BLOCK":
                {
                    action.type = EventActionType.DeferDialogueNextBlock;
                    action.arg1 = rest;
                    break;
                }

                case "HUD_STATUS":
                {
                    action.type = EventActionType.HudStatus;
                    string[] sub = rest.Split(':');
                    if (sub.Length >= 2)
                    {
                        action.arg1 = sub[0].Trim().ToUpperInvariant();
                        action.arg2 = sub[1].Trim().ToLowerInvariant();
                    }
                    break;
                }

                case "CREATE_PROMISE":
                {
                    action.type = EventActionType.CreatePromise;
                    int.TryParse(rest, out action.targetNpcId);
                    action.arg1 = rest;
                    break;
                }

                case "SET_PROMISE_DEADLINE":
                {
                    action.type = EventActionType.SetPromiseDeadline;
                    string[] sub = rest.Split(':');
                    if (sub.Length >= 2)
                    {
                        int.TryParse(sub[0].Trim(), out action.targetNpcId);
                        action.arg1 = sub[0].Trim();
                        action.arg2 = sub[1].Trim();
                    }
                    break;
                }

                case "ADD_SNACK":
                {
                    action.type = EventActionType.AddSnack;
                    action.arg1 = rest;
                    break;
                }

                case "RESET_DS":
                {
                    action.type = EventActionType.ResetDs;
                    action.arg1 = rest;
                    int.TryParse(rest, out action.targetNpcId);
                    break;
                }

                case "MS4_RENCANA":
                {
                    action.type = EventActionType.Ms4Rencana;
                    action.arg1 = rest.Trim().ToLowerInvariant();
                    break;
                }

                case "OPEN_WECHAT_COMPOSER":
                {
                    action.type = EventActionType.OpenWeChatComposer;
                    string[] sub = rest.Split(':');
                    if (sub.Length >= 1) int.TryParse(sub[0].Trim(), out action.targetNpcId);
                    if (sub.Length >= 2) action.arg1 = sub[1].Trim(); // passNodeId
                    if (sub.Length >= 3) action.arg2 = sub[2].Trim(); // failNodeId
                    if (sub.Length >= 4) action.arg3 = sub[3].Trim(); // mode ("izin" | "sapa")
                    if (sub.Length >= 6 && string.Equals(sub[4].Trim(), "SET_FLAG", StringComparison.OrdinalIgnoreCase))
                    {
                        action.passFlagName = sub[5].Trim();
                    }
                    break;
                }
            }

            return action;
        }

        /// <summary>
        /// Menyelesaikan angka literal atau referensi @kunci dari BalanceConfig.
        /// </summary>
        public static bool TryResolveIntOrConfig(string raw, BalanceConfig cfg, out int value, Action<string> warnLogger = null)
        {
            value = 0;
            if (string.IsNullOrWhiteSpace(raw)) return false;
            string trimmed = raw.Trim();

            if (trimmed.StartsWith("@"))
            {
                string key = trimmed.Substring(1).Trim();
                if (cfg != null && cfg.TryGetResolvedInt(key, out value))
                {
                    return true;
                }
                string msg = $"<color=orange>[ConfigRef Warning]</color> Kunci '@{key}' tidak ditemukan di BalanceConfig.";
                if (warnLogger != null) warnLogger(msg);
#if UNITY_5_3_OR_NEWER
                else UnityEngine.Debug.LogWarning(msg);
#endif
                return false;
            }

            return int.TryParse(trimmed, out value);
        }

        /// <summary>
        /// Mengekstrak seluruh nama kunci @kunci dari ekspresi kondisi maupun string aksi (untuk audit T7).
        /// </summary>
        public static List<string> ExtractConfigKeys(string text)
        {
            var keys = new List<string>();
            if (string.IsNullOrWhiteSpace(text)) return keys;

            MatchCollection matches = ConfigKeyRegex.Matches(text);
            for (int i = 0; i < matches.Count; i++)
            {
                string k = matches[i].Groups[1].Value;
                if (!string.IsNullOrEmpty(k)) keys.Add(k);
            }
            return keys;
        }
    }
}
