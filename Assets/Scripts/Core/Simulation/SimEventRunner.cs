using System;
using System.Collections.Generic;

namespace Tokimemo.Simulation
{
    public class SimEventDef
    {
        public int eventId;
        public string eventTitle = "";
        public int? npcId;
        public int minDay = 1;
        public int maxDay = 60;
        public string timeBlock = "Any";
        public string dayType = "Any";
        public int minLang;
        public int minEtiq;
        public int minMh;
        public int maxMh = 100;
        public int minPh;
        public int maxPh = 100;
        public int minTheory;
        public int minPractice;
        public int minGuanxi;
        public int minAffectionState;
        public int minRumorLevel;
        public int? prereqEventId;
        public string reqFlagName;
        public int reqFlagVal = 1;
        public int priority = 10;
        public int startNodeId;
        public int failLanguageNodeId;
        public int failMianziNodeId;
        public bool isRepeatable;
        public string triggerPoint = "BLOCK_START";
        public string triggerParam;
        public string repeatMode = "ONCE";
        public int cooldownDays;
        public string toastText;
        public int? chainAfter;
        public string blockedByStatus;
        public bool isNpcInitiative;
        public bool countsTowardCap = true; // false = minor event: tidak memakan jatah event_max_per_trigger
        public string conditionExpr = "";
        public string onStartAction = "";
        public string onCompleteAction = "";
        public bool isEnabled = true;

        public EventTriggerPoint GetTriggerPoint() => EventTriggerMatcher.ParseTriggerPoint(triggerPoint);
        public EventRepeatMode GetEffectiveRepeatMode() => EventTriggerMatcher.ParseRepeatMode(repeatMode, isRepeatable);
    }

    public class SimDialogueNodeDef
    {
        public int nodeId;
        public int npcId;
        public string speakerName = "";
        public string dialogueText = "";
        public int nextDialogueId;
        public int altNextNodeId;
        public bool hasOptions;
        public string conditionExpr = "";
    }

    public class SimDialogueOptionDef
    {
        public int optionId;
        public int nodeId;
        public string optionText = "";
        public int nextNodeId;
        public int minLang;
        public int minEtiq;
        public int failMianziNodeId;
        public int failLanguageNodeId;
        public int deltaPh;
        public int deltaMh;
        public int deltaTheory;
        public int deltaPractice;
        public int deltaLang;
        public int deltaEtiq;
        public int? targetNpcId;
        public int deltaGuanxi;
        public int deltaLoneliness;
        public int deltaRumor;
        public string setFlagName;
        public int setFlagVal = 1;
        public string responseCode = "";
        public string conditionExpr = "";
        public string actionCode = "";
    }

    public class SimEventDataset
    {
        public readonly List<SimEventDef> events = new List<SimEventDef>();
        public readonly Dictionary<int, SimEventDef> eventsById = new Dictionary<int, SimEventDef>();
        public readonly Dictionary<int, SimDialogueNodeDef> nodesById = new Dictionary<int, SimDialogueNodeDef>();
        public readonly Dictionary<int, List<SimDialogueOptionDef>> optionsByNode = new Dictionary<int, List<SimDialogueOptionDef>>();

        public void AddEvent(SimEventDef ev)
        {
            if (ev == null) return;
            eventsById[ev.eventId] = ev;
            int idx = events.FindIndex(x => x.eventId == ev.eventId);
            if (idx >= 0) events[idx] = ev;
            else events.Add(ev);
        }

        public void SortEvents()
        {
            events.Sort((a, b) =>
            {
                int cmp = b.priority.CompareTo(a.priority);
                return cmp != 0 ? cmp : a.eventId.CompareTo(b.eventId);
            });
        }

        public void AddNode(SimDialogueNodeDef n)
        {
            if (n != null) nodesById[n.nodeId] = n;
        }

        public void AddOption(SimDialogueOptionDef o)
        {
            if (o == null) return;
            if (!optionsByNode.TryGetValue(o.nodeId, out var list))
            {
                list = new List<SimDialogueOptionDef>();
                optionsByNode[o.nodeId] = list;
            }
            list.Add(o);
            list.Sort((a, b) => a.optionId.CompareTo(b.optionId));
        }
    }

    public class SimEventLogRecord
    {
        public int day;
        public SimTimeBlock block;
        public EventTriggerPoint triggerPoint;
        public int eventId;
        public EventLogMode mode;
        public int startNodeId;
        public List<int> chosenOptionIds = new List<int>();
    }

    public class SimEventPolicy
    {
        public SurveyArchetype archetype;
        public Func<int, int, List<SimDialogueOptionDef>, SimState, BalanceConfig, int?> pickOptionOverride;
        public Func<int, SimState, WeChatMessageChoices> pickWeChatOverride;
    }

    public class SimEventRuntime
    {
        public SimState state;
        public Dictionary<string, ActivityDefinition> catalog;
        public BalanceConfig cfg;
        public SimEventDataset dataset;
        public SimEventPolicy policy;
        public Dictionary<string, int> flags = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        public HashSet<int> completedEvents = new HashSet<int>();
        public Dictionary<int, int> eventTriggerCounts = new Dictionary<int, int>();
        public EventHistorySnapshot history = new EventHistorySnapshot();
        public List<SimEventLogRecord> log = new List<SimEventLogRecord>();
        public bool pendingConsumeSlotOnComplete;
        public bool consumedSlotByEventAction;
        public bool consumedEveningByEventAction;

        public SimConditionData BuildConditionData()
        {
            var data = new SimConditionData
            {
                lp = state.lp,
                ce = state.ce,
                mh = state.mh,
                ph = state.ph,
                at = state.at,
                ap = state.ap,
                al = state.appLiteracy,
                snackStock = state.snackStock,
                globalRumorLevel = state.globalRumorLevel,
                day = state.day,
                timeBlock = state.timeBlock.ToString(),
                isBurnedOut = state.isBurnedOut,
                activeStatuses = state.GetStatuses(cfg),
                config = cfg
            };

            foreach (var kv in flags) data.flags[kv.Key] = kv.Value;
            // Di game, ajakan yang sudah diterima disimpan sebagai flag forced_activity_<kode>
            if (!string.IsNullOrEmpty(state.forcedActivityCode)) data.flags["forced_activity_" + state.forcedActivityCode] = 1;
            foreach (var r in state.relations)
            {
                data.npcDaysSinceInteract[r.npcId] = r.daysSinceLastInteract;
                data.npcGuanxi[r.npcId] = r.guanxiScore;
                data.npcLoneliness[r.npcId] = r.lonelinessMeter;
                data.npcAffection[r.npcId] = r.affectionState;
            }
            foreach (var p in state.promises)
            {
                if (p.status == 0) data.activePromiseNpcIds.Add(p.npcId);
            }
            foreach (int eid in completedEvents) data.completedEvents.Add(eid);
            foreach (var kv in eventTriggerCounts) data.eventTriggerCounts[kv.Key] = kv.Value;
            if (state.appsLearned != null)
            {
                foreach (string app in state.appsLearned) data.appsLearned.Add(app);
            }
            return data;
        }
    }

    /// <summary>
    /// Evaluator & eksekutor event + graf dialog murni C# yang dipakai bersama oleh
    /// HeadlessSimulationRunner (60 hari) dan pengujian EditMode tanpa ketergantungan Scene/MonoBehaviour.
    /// </summary>
    public static class SimEventRunner
    {
        public static bool EvaluateEventConditions(SimEventDef e, SimEventRuntime rt)
        {
            if (e == null || rt == null || rt.state == null || !e.isEnabled) return false;
            var s = rt.state;
            var cfg = rt.cfg;

            if (s.day < e.minDay || s.day > e.maxDay) return false;
            if (!string.IsNullOrEmpty(e.timeBlock) && !string.Equals(e.timeBlock, "Any", StringComparison.OrdinalIgnoreCase))
            {
                if (!string.Equals(e.timeBlock, s.timeBlock.ToString(), StringComparison.OrdinalIgnoreCase))
                    return false;
            }
            if (!string.IsNullOrEmpty(e.dayType) && !string.Equals(e.dayType, "Any", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(e.dayType, "Workday", StringComparison.OrdinalIgnoreCase) && !s.IsWorkday) return false;
                if (string.Equals(e.dayType, "Weekend", StringComparison.OrdinalIgnoreCase) && s.IsWorkday) return false;
            }

            if (s.lp < e.minLang) return false;
            if (s.ce < e.minEtiq) return false;
            if (s.mh < e.minMh || s.mh > e.maxMh) return false;
            if (s.ph < e.minPh || s.ph > e.maxPh) return false;
            if (s.at < e.minTheory) return false;
            if (s.ap < e.minPractice) return false;

            if (e.npcId.HasValue && e.npcId.Value > 0)
            {
                var rel = s.FindRelation(e.npcId.Value);
                if (rel == null || rel.affectionState < 0 || rel.guanxiScore < e.minGuanxi || rel.affectionState < e.minAffectionState)
                    return false;

                if (e.isNpcInitiative && rel.lonelinessMeter >= cfg.LnStopInvite)
                    return false;
            }

            if (s.globalRumorLevel < e.minRumorLevel) return false;
            if (SocialRules.IsEventLockedByRumor(e.eventId, e.eventTitle, e.minGuanxi, s.globalRumorLevel, cfg)) return false;
            if (e.prereqEventId.HasValue && e.prereqEventId.Value > 0 && !rt.completedEvents.Contains(e.prereqEventId.Value))
                return false;

            if (!string.IsNullOrEmpty(e.reqFlagName))
            {
                if (!rt.flags.TryGetValue(e.reqFlagName, out int fVal) || fVal < e.reqFlagVal)
                    return false;
            }

            StatusFlag statuses = s.GetStatuses(cfg);
            if (!string.IsNullOrEmpty(e.blockedByStatus) && EventTriggerMatcher.IsBlockedByStatus(e.blockedByStatus, statuses))
                return false;

            if (!string.IsNullOrWhiteSpace(e.conditionExpr))
            {
                if (!SimConditionEvaluator.Evaluate(e.conditionExpr, rt.BuildConditionData()))
                    return false;
            }

            return true;
        }

        public static List<SimEventLogRecord> TryTrigger(SimEventRuntime rt, EventTriggerPoint tp, string param = null, bool mainStoryOnly = false)
        {
            var fired = new List<SimEventLogRecord>();
            if (rt == null || rt.dataset == null) return fired;

            var checks = new[] { (tp, param) };
            return TryTriggerMulti(rt, checks, tp, mainStoryOnly);
        }

        public static List<SimEventLogRecord> TryTriggerMulti(
            SimEventRuntime rt,
            IList<(EventTriggerPoint tp, string param)> checks,
            EventTriggerPoint primaryTp,
            bool mainStoryOnly = false)
        {
            var fired = new List<SimEventLogRecord>();
            if (rt == null || rt.dataset == null) return fired;

            // ST-MS2 (Lampiran B): pemenuhan janji ms2_janji_sumber lewat AK-03 sebelum akhir H17
            if (checks != null && rt.state != null && rt.flags.TryGetValue("ms2_janji_sumber", out int ms2PromiseFlag) && ms2PromiseFlag >= 1)
            {
                for (int i = 0; i < checks.Count; i++)
                {
                    if (checks[i].tp == EventTriggerPoint.AFTER_ACTIVITY &&
                        !string.IsNullOrEmpty(checks[i].param) &&
                        checks[i].param.StartsWith("AK-03", StringComparison.OrdinalIgnoreCase) &&
                        rt.state.day <= 17)
                    {
                        ActivityRules.FulfillPromisesForNpc(rt.state, 101, rt.cfg);
                        rt.flags["ms2_janji_sumber"] = 0;
                        rt.flags["ms2_janji_ditepati"] = 1;
                        break;
                    }
                    if (checks[i].tp == EventTriggerPoint.END_OF_DAY && rt.state.day >= 17)
                    {
                        bool anyBroken = rt.state.promises.Exists(p => p.npcId == 101 && p.status == 2);
                        if (anyBroken)
                        {
                            rt.flags["ms2_janji_sumber"] = 0;
                            rt.flags["ms2_janji_ingkar"] = 1;
                        }
                    }
                }
            }

            int cap = Math.Max(1, rt.cfg.EventMaxPerTrigger);
            int playedFullHere = 0;
            int lastFiredInChain = 0;
            bool slotFree = true;
            SimTimeBlock blockAtStart = rt.state.timeBlock;

            for (int guard = 0; guard < 12; guard++)
            {
                SimEventDef chosen = null;
                EventLogMode chosenMode = EventLogMode.FULL;
                EventTriggerPoint matchedTp = primaryTp;

                if (lastFiredInChain > 0)
                {
                    foreach (var e in rt.dataset.events)
                    {
                        if (!e.isEnabled || e.chainAfter != lastFiredInChain) continue;
                        if (!MatchesAnyCheck(e, checks, out matchedTp)) continue;
                        if (!CheckCandidateEligibility(e, matchedTp, rt, out chosenMode)) continue;
                        chosen = e;
                        break;
                    }
                }

                // Sama dengan EventManager (07_EVENT.md 3.2): sesudah satu event cerita hanya event berantai yang menyusul,
                // atau minor event selama bloknya tidak dimakan event cerita itu dan event itu bukan bab cerita utama (S2 ST-MS4)
                if (chosen == null && slotFree)
                {
                    foreach (var e in rt.dataset.events)
                    {
                        if (!e.isEnabled || (e.chainAfter.HasValue && e.chainAfter.Value > 0)) continue;
                        if (playedFullHere > 0 && e.countsTowardCap) continue;
                        if (mainStoryOnly && !EventHistorySnapshot.IsMainStoryEvent(e.eventId)) continue;
                        if (!MatchesAnyCheck(e, checks, out matchedTp)) continue;
                        if (!CheckCandidateEligibility(e, matchedTp, rt, out chosenMode)) continue;
                        chosen = e;
                        break;
                    }
                }

                if (chosen == null) break;

                if (chosenMode == EventLogMode.FULL && chosen.countsTowardCap && playedFullHere >= cap)
                {
                    var skipped = new SimEventLogRecord
                    {
                        day = rt.state.day,
                        block = rt.state.timeBlock,
                        triggerPoint = matchedTp,
                        eventId = chosen.eventId,
                        mode = EventLogMode.SKIPPED_CAP,
                        startNodeId = chosen.startNodeId
                    };
                    rt.log.Add(skipped);
                    fired.Add(skipped);
                    break;
                }

                if (chosenMode == EventLogMode.TOAST)
                {
                    var recToast = new SimEventLogRecord
                    {
                        day = rt.state.day,
                        block = rt.state.timeBlock,
                        triggerPoint = matchedTp,
                        eventId = chosen.eventId,
                        mode = EventLogMode.TOAST,
                        startNodeId = 0
                    };
                    rt.log.Add(recToast);
                    fired.Add(recToast);
                    rt.history.Record(chosen.eventId, rt.state.day, "TOAST");
                    rt.eventTriggerCounts[chosen.eventId] = (rt.eventTriggerCounts.TryGetValue(chosen.eventId, out int tc) ? tc : 0) + 1;
                    ExecuteActions(chosen.onStartAction, rt);
                    ExecuteActions(chosen.onCompleteAction, rt);
                    break; // EventManager: TOAST mengakhiri titik cek
                }

                int startNode = ResolveStartNode(chosen, rt.state);
                var rec = new SimEventLogRecord
                {
                    day = rt.state.day,
                    block = rt.state.timeBlock,
                    triggerPoint = matchedTp,
                    eventId = chosen.eventId,
                    mode = EventLogMode.FULL,
                    startNodeId = startNode
                };
                rt.log.Add(rec);
                fired.Add(rec);
                rt.history.Record(chosen.eventId, rt.state.day, "FULL");
                rt.eventTriggerCounts[chosen.eventId] = (rt.eventTriggerCounts.TryGetValue(chosen.eventId, out int fCnt) ? fCnt : 0) + 1;
                if (chosen.GetEffectiveRepeatMode() == EventRepeatMode.ONCE)
                {
                    rt.completedEvents.Add(chosen.eventId);
                }

                if (chosen.countsTowardCap) playedFullHere++;
                lastFiredInChain = chosen.eventId;

                ExecuteActions(chosen.onStartAction, rt);
                if (startNode > 0 && rt.dataset.nodesById.Count > 0)
                {
                    TraverseDialogue(chosen.eventId, startNode, rt, rec.chosenOptionIds);
                }
                ExecuteActions(chosen.onCompleteAction, rt);

                if (rt.pendingConsumeSlotOnComplete)
                {
                    rt.pendingConsumeSlotOnComplete = false;
                    rt.consumedSlotByEventAction = true;
                }

                slotFree = !rt.consumedSlotByEventAction && rt.state.timeBlock == blockAtStart && !EventHistorySnapshot.IsMainStoryEvent(chosen.eventId);

                // Jika event menutup sisa hari (ADVANCE_TO:EndOfDay, mis. ST-EA3 2-blok), hentikan evaluasi titik cek ini
                if (rt.consumedEveningByEventAction)
                {
                    break;
                }

                bool hasChainCandidate = rt.dataset.events.Exists(x => x.isEnabled && x.chainAfter == chosen.eventId);
                if (!hasChainCandidate)
                {
                    lastFiredInChain = 0;
                }
            }

            return fired;
        }

        private static bool MatchesAnyCheck(SimEventDef e, IList<(EventTriggerPoint tp, string param)> checks, out EventTriggerPoint matchedTp)
        {
            EventTriggerPoint candTp = e.GetTriggerPoint();
            for (int i = 0; i < checks.Count; i++)
            {
                if (EventTriggerMatcher.Matches(candTp, e.triggerParam, checks[i].tp, checks[i].param))
                {
                    matchedTp = candTp;
                    return true;
                }
            }
            matchedTp = candTp;
            return false;
        }

        private static bool CheckCandidateEligibility(SimEventDef cand, EventTriggerPoint candTp, SimEventRuntime rt, out EventLogMode modeToPlay)
        {
            modeToPlay = EventLogMode.FULL;
            // Maksimal 1 story event per hari: jika main story (1500-1509 / 1520-1529) sudah tayang FULL hari ini,
            // event arc karakter (1510-1519 / 1530-1549, prioritas >= 60) mundur ke hari cadangan berikutnya.
            if (EventHistorySnapshot.IsCharacterArcEvent(cand.eventId) && cand.priority >= 60 &&
                rt.history.HasPlayedMainStoryOnDay(rt.state.day))
            {
                return false;
            }
            bool condPassed = EvaluateEventConditions(cand, rt);
            EventRepeatMode rep = cand.GetEffectiveRepeatMode();
            if (rep == EventRepeatMode.ONCE_PER_ONSET)
            {
                if (!condPassed)
                {
                    rt.history.SetOnsetActive(cand.eventId, false);
                    return false;
                }
            }
            else if (!condPassed)
            {
                return false;
            }

            bool ok = EventRepeatRules.CanTrigger(
                cand.eventId,
                rep,
                rt.completedEvents.Contains(cand.eventId),
                candTp,
                cand.cooldownDays,
                rt.state.day,
                rt.history,
                rt.cfg,
                out modeToPlay);

            if (ok && rep == EventRepeatMode.ONCE_PER_ONSET)
            {
                rt.history.SetOnsetActive(cand.eventId, true);
            }
            return ok;
        }

        private static int ResolveStartNode(SimEventDef e, SimState state)
        {
            int start = e.startNodeId;
            if (e.minLang > 0 && state.lp < e.minLang && e.failLanguageNodeId > 0) start = e.failLanguageNodeId;
            else if (e.minEtiq > 0 && state.ce < e.minEtiq && e.failMianziNodeId > 0) start = e.failMianziNodeId;
            return start;
        }

        public static void TraverseDialogue(int eventId, int startNodeId, SimEventRuntime rt, List<int> chosenOptionIds = null)
        {
            int currentNodeId = startNodeId;
            for (int hop = 0; hop < 256 && currentNodeId > 0; hop++)
            {
                if (!rt.dataset.nodesById.TryGetValue(currentNodeId, out var node))
                    break;

                if (!string.IsNullOrWhiteSpace(node.conditionExpr))
                {
                    bool passed = SimConditionEvaluator.Evaluate(node.conditionExpr, rt.BuildConditionData());
                    bool isRouter = string.IsNullOrEmpty(node.speakerName) && string.IsNullOrEmpty(node.dialogueText) && !node.hasOptions;
                    if (isRouter)
                    {
                        currentNodeId = passed ? node.nextDialogueId : node.altNextNodeId;
                        continue;
                    }
                    if (!passed)
                    {
                        currentNodeId = node.altNextNodeId > 0 ? node.altNextNodeId : node.nextDialogueId;
                        continue;
                    }
                }

                List<SimDialogueOptionDef> visible = null;
                if (rt.dataset.optionsByNode.TryGetValue(currentNodeId, out var allOpts) && allOpts.Count > 0)
                {
                    visible = new List<SimDialogueOptionDef>();
                    var condData = rt.BuildConditionData();
                    for (int i = 0; i < allOpts.Count; i++)
                    {
                        if (string.IsNullOrWhiteSpace(allOpts[i].conditionExpr) || SimConditionEvaluator.Evaluate(allOpts[i].conditionExpr, condData))
                        {
                            visible.Add(allOpts[i]);
                        }
                    }
                }

                if (visible != null && visible.Count > 0)
                {
                    SimDialogueOptionDef picked = ChooseOption(eventId, currentNodeId, visible, rt);
                    chosenOptionIds?.Add(picked.optionId);
                    currentNodeId = ApplyOptionAndAdvance(eventId, node, picked, rt);
                }
                else
                {
                    currentNodeId = node.nextDialogueId;
                }
            }
        }

        private static SimDialogueOptionDef ChooseOption(int eventId, int nodeId, List<SimDialogueOptionDef> visible, SimEventRuntime rt)
        {
            if (rt.policy?.pickOptionOverride != null)
            {
                int? customId = rt.policy.pickOptionOverride(eventId, nodeId, visible, rt.state, rt.cfg);
                if (customId.HasValue)
                {
                    var found = visible.Find(o => o.optionId == customId.Value);
                    if (found != null) return found;
                }
            }

            // ST-MS2 (1501): pada Pilihan 2 (node 16528), default arketipe menerima di depan & tanya setelah kelas (16522)
            if (eventId == 1501 && nodeId == 16528)
            {
                var optB = FindFirstId(visible, 16522);
                if (optB != null) return optB;
            }
            // ST-EA2 (1511): pada Pilihan 1 (node 16714), default arketipe duduk tanpa menawar (16702)
            if (eventId == 1511 && nodeId == 16714)
            {
                var optB = FindFirstId(visible, 16702);
                if (optB != null) return optB;
            }
            // ST-EA3 (1512): default arketipe menempuh jalur datang (1A -> 3D/3B -> 4A -> 5A)
            if (eventId == 1512)
            {
                if (nodeId == 16819) { var pick = FindFirstId(visible, 16801); if (pick != null) return pick; }
                if (nodeId == 16846) { var pick = FindFirstId(visible, 16814, 16812); if (pick != null) return pick; }
                if (nodeId == 16873) { var pick = FindFirstId(visible, 16821); if (pick != null) return pick; }
                if (nodeId == 16877) { var pick = FindFirstId(visible, 16831); if (pick != null) return pick; }
            }
            // Arc Yang Mei: YM1 1C/2A/3A (sketsa 1S B), YM2 1A/2A/3B/4C, YM3 1A/2C/3F C atau 3S C/4C/5A
            if (eventId == 1530) { var pick = FindFirstId(visible, 17603, 17604, 17608, 17610); if (pick != null) return pick; }
            if (eventId == 1531) { var pick = FindFirstId(visible, 17801, 17804, 17808, 17812); if (pick != null) return pick; }
            if (eventId == 1532) { var pick = FindFirstId(visible, 18001, 18006, 18011, 18012, 18015, 18018, 18021); if (pick != null) return pick; }
            // Arc Li Haoran, pola Q11 terbanyak (halus): LH1 1C/2A/3A, LH2 1A/2B/3A
            if (eventId == 1540) { var pick = FindFirstId(visible, 18303, 18305, 18308); if (pick != null) return pick; }
            if (eventId == 1541) { var pick = FindFirstId(visible, 18501, 18505, 18508); if (pick != null) return pick; }
            // Arc Xiang Bai: pesan sopan (Q10), mengaku tertinggal (Q9), membahas secara privat (Q11): XB1 1A/2C/3C, XB2 1B/2A/3A
            if (eventId == 1542) { var pick = FindFirstId(visible, 18701, 18706, 18709); if (pick != null) return pick; }
            if (eventId == 1543) { var pick = FindFirstId(visible, 18902, 18904, 18907); if (pick != null) return pick; }
            // ST-MS3 (1502/1520/1521, Lampiran E S14): 1B (jujur), 2A, 3B, 4=penolong pertama tersedia, 5A, 6A
            if (eventId == 1502)
            {
                if (nodeId == 16920) { var pick = FindFirstId(visible, 16902); if (pick != null) return pick; }
                if (nodeId == 16941) { var pick = FindFirstId(visible, 16911); if (pick != null) return pick; }
            }
            if (eventId == 1520)
            {
                if (nodeId == 16961) { var pick = FindFirstId(visible, 16922); if (pick != null) return pick; }
                if (nodeId == 16964) { var pick = FindFirstId(visible, 16931, 16932, 16933); if (pick != null) return pick; }
                if (nodeId == 16975) { var pick = FindFirstId(visible, 16934, 16935, 16936); if (pick != null) return pick; }
            }
            if (eventId == 1521)
            {
                if (nodeId == 17026) { var pick = FindFirstId(visible, 17001); if (pick != null) return pick; }
                if (nodeId == 17034) { var pick = FindFirstId(visible, 17011); if (pick != null) return pick; }
            }
            // ST-MS4 (1503, keputusan Dio S7): Pilihan 1=A (17101), 2=A (17105), 3=C (17113), 4=A (17121);
            // Pilihan 5 (17185): PureAcademic -> A Lengkap (17131), Balanced/Penyendiri -> B Inti (17132), PureSocial -> C Tunda (17133)
            if (eventId == 1503)
            {
                if (nodeId == 17104) { var pick = FindFirstId(visible, 17101); if (pick != null) return pick; }
                if (nodeId == 17112) { var pick = FindFirstId(visible, 17105); if (pick != null) return pick; }
                if (nodeId == 17125) { var pick = FindFirstId(visible, 17113); if (pick != null) return pick; }
                if (nodeId == 17165) { var pick = FindFirstId(visible, 17121); if (pick != null) return pick; }
                if (nodeId == 17185)
                {
                    SurveyArchetype ms4Arch = rt.policy != null ? rt.policy.archetype : SurveyArchetype.Balanced;
                    int wantOpt = ms4Arch == SurveyArchetype.PureAcademic ? 17131
                        : (ms4Arch == SurveyArchetype.PureSocial ? 17133 : 17132);
                    var pick = FindFirstId(visible, wantOpt);
                    if (pick != null) return pick;
                }
            }
            // ST-MS5A (1522): Pilihan 1A (cek tautan), 2A (tenang), 3B (jujur, 0 GX), 4B (terima), 5A (lisan)
            if (eventId == 1522)
            {
                if (nodeId == 17210) { var pick = FindFirstId(visible, 17201); if (pick != null) return pick; }
                if (nodeId == 17285) { var pick = FindFirstId(visible, 17211); if (pick != null) return pick; }
                if (nodeId == 17325) { var pick = FindFirstId(visible, 17222); if (pick != null) return pick; }
                if (nodeId == 17345) { var pick = FindFirstId(visible, 17232); if (pick != null) return pick; }
                if (nodeId == 17365) { var pick = FindFirstId(visible, 17241); if (pick != null) return pick; }
            }

            SurveyArchetype arch = rt.policy != null ? rt.policy.archetype : SurveyArchetype.Balanced;

            // Kebijakan per arketipe & node khusus agar konsisten dengan perilaku masing-masing
            switch (arch)
            {
                case SurveyArchetype.PureAcademic:
                    return PickForPureAcademic(eventId, nodeId, visible, rt);
                case SurveyArchetype.PureSocial:
                    return PickForPureSocial(eventId, nodeId, visible, rt);
                case SurveyArchetype.Penyendiri:
                    return PickForPenyendiri(eventId, nodeId, visible, rt);
                default:
                    return PickForBalanced(eventId, nodeId, visible, rt);
            }
        }

        private static SimDialogueOptionDef PickForBalanced(int eventId, int nodeId, List<SimDialogueOptionDef> visible, SimEventRuntime rt)
        {
            // EV-02c (14524): hindari 'missed_lab_report' (14523)
            if (eventId == 1122 && nodeId == 14524)
                return FindFirstId(visible, 14521, 14522) ?? visible[0];
            // EV-02f (14592): simpan camilan (14592) kecuali Homesick & video call tersedia
            if (eventId == 1125 && nodeId == 14592)
                return FindFirstId(visible, 14592, 14591) ?? visible[0];
            // EV-02g (14563): Ikut (14601)
            if (eventId == 1126 && nodeId == 14563)
                return FindFirstId(visible, 14601) ?? visible[0];
            // Event 1401: perbaiki diam-diam (flag e1401_diam_perbaiki) agar GX Xiang Bai aman 0 penalti
            if (eventId == 1401)
            {
                var opt = FindByFlag(visible, "e1401_diam_perbaiki");
                if (opt != null) return opt;
            }
            // Ajakan NPC 1410-1412: tolak halus + janji (agar jadwal Balanced tetap stabil, janji segera ditepati di rotasi sosial)
            if (eventId == 1410 || eventId == 1411 || eventId == 1412)
            {
                var opt = visible.Find(o => string.Equals(o.responseCode, "DECLINE_SOFT_PROMISE", StringComparison.OrdinalIgnoreCase));
                if (opt != null) return opt;
            }
            // Onset Sakit 1203: cari tahu cara izin (s1203_cari_izin)
            if (eventId == 1203)
                return FindByFlag(visible, "s1203_cari_izin") ?? visible[0];
            // Menarik Diri 1202: balas satu pesan
            if (eventId == 1202)
                return FindByFlag(visible, "s1202_balas") ?? visible[0];
            // 1431 Zhongqiu Kue Bulan
            if (eventId == 1431)
            {
                if (nodeId == 15566) return FindFirstId(visible, 15563, 15562) ?? visible[0];
                if (nodeId == 15586) return FindFirstId(visible, 15571) ?? visible[0];
                if (nodeId == 15595 || nodeId == 15602)
                    return visible.Find(o => string.Equals(o.responseCode, "DECLINE_SOFT_PROMISE", StringComparison.OrdinalIgnoreCase)) ?? visible[0];
                if (nodeId == 15621) return FindFirstId(visible, 15601, 15602) ?? visible[0];
            }
            // 1432 Zhongqiu Bulan
            if (eventId == 1432)
                return FindFirstId(visible, 15631, 15632) ?? visible[0];
            // 1440 & 1441 调休
            if (eventId == 1440)
            {
                if (nodeId == 15666) return FindFirstId(visible, 15661, 15662) ?? visible[0];
                if (nodeId == 15673) return FindFirstId(visible, 15671) ?? visible[0];
            }
            if (eventId == 1441 && nodeId == 15713)
                return FindFirstId(visible, 15711, 15712) ?? visible[0];
            // 1450-1454 Libur Hari Nasional
            if (eventId == 1450)
                return FindFirstId(visible, 15771) ?? visible[0];
            if (eventId == 1451)
                return FindFirstId(visible, 15783, 15781, 15782) ?? visible[0];
            if (eventId == 1452)
                return FindFirstId(visible, 15801, 15802, 15803) ?? visible[0];
            if (eventId == 1453)
            {
                if (nodeId == 15831) return FindFirstId(visible, 15831) ?? visible[0];
                if (nodeId == 15838) return FindFirstId(visible, 15841, 15842) ?? visible[0];
            }
            if (eventId == 1454)
            {
                if (nodeId == 15862) return FindFirstId(visible, 15861) ?? visible[0];
                if (nodeId == 15867) return FindFirstId(visible, 15871, 15872) ?? visible[0];
            }
            if (TryPickMinorEventOption(eventId, SurveyArchetype.Balanced, visible, out var minorBal))
                return minorBal;
            // Event 107 / 6 / 7 / 8 / 9 / 10 / 104 / 106 / 1130: pilih opsi pertama (aman & kooperatif)
            return visible[0];
        }

        private static SimDialogueOptionDef PickForPureAcademic(int eventId, int nodeId, List<SimDialogueOptionDef> visible, SimEventRuntime rt)
        {
            if (eventId == 1122 && nodeId == 14524) // abai laporan praktikum
                return FindFirstId(visible, 14523) ?? visible[visible.Count - 1];
            if (eventId == 1126 && nodeId == 14563) // tolak outing Sabtu (tetap di lab AK-05)
                return visible.Find(o => string.Equals(o.responseCode, "DECLINE_BLUNT", StringComparison.OrdinalIgnoreCase)) ?? visible[visible.Count - 1];
            if (eventId == 1125 && nodeId == 14592) // simpan camilan
                return FindFirstId(visible, 14592) ?? visible[0];
            if (eventId == 1111 && nodeId == 14046) // terima kasih tanpa janji bila terpaksa
                return visible[visible.Count - 1];
            if (eventId == 1130) // pilihan sopan tapi menolak belajar bareng (tolak di P3)
                return visible.Find(o => string.Equals(o.setFlagName, "d8_hr_tawaran_tolak", StringComparison.OrdinalIgnoreCase))
                    ?? FindLastIfMatch(visible, "d8_hr_angguk", "d8_hr_kancing_diam")
                    ?? visible[0];
            if (eventId == 1203) // Sakit: minum obat rumah saja
                return FindByFlag(visible, "s1203_obat_rumah") ?? visible[0];
            if (eventId == 1201) // Homesick: taruh ponsel (non-sosial)
                return FindByFlag(visible, "s1201_diam") ?? visible[visible.Count - 1];
            if (eventId == 1202) // Withdrawn: balikkan ponsel (tidak kontak sosial)
                return FindByFlag(visible, "s1202_balik") ?? visible[visible.Count - 1];
            if (eventId == 1401)
                return FindByFlag(visible, "e1401_diam_perbaiki") ?? visible[0];
            // PureAcademic menerima tawaran riset akademik Dosen Xiang Bai (9), menolak ajakan non-riset lama (8, 10, 1050)
            if (eventId == 8 || eventId == 10 || eventId == 1050)
                return visible[visible.Count - 1];
            if (eventId == 1410 || eventId == 1411 || eventId == 1412)
                return visible.Find(o => string.Equals(o.responseCode, "DECLINE_BLUNT", StringComparison.OrdinalIgnoreCase)) ?? visible[visible.Count - 1];
            if (eventId == 1431)
            {
                if (nodeId == 15566) return FindFirstId(visible, 15562, 15563) ?? visible[0];
                if (nodeId == 15586) return FindFirstId(visible, 15572) ?? visible[visible.Count - 1];
                if (nodeId == 15595 || nodeId == 15602)
                    return visible.Find(o => string.Equals(o.responseCode, "DECLINE_BLUNT", StringComparison.OrdinalIgnoreCase)) ?? visible[0];
                if (nodeId == 15621) return FindFirstId(visible, 15602, 15603) ?? visible[0];
            }
            if (eventId == 1432)
                return FindFirstId(visible, 15632) ?? visible[0];
            if (eventId == 1440)
            {
                if (nodeId == 15666) return FindFirstId(visible, 15661) ?? visible[0];
                if (nodeId == 15673) return FindFirstId(visible, 15671) ?? visible[0];
            }
            if (eventId == 1441 && nodeId == 15713)
                return FindFirstId(visible, 15711) ?? visible[0];
            if (eventId == 1450)
                return FindFirstId(visible, 15771) ?? visible[0];
            if (eventId == 1451)
                return FindFirstId(visible, 15781, 15782, 15784) ?? visible[0];
            if (eventId == 1452)
                return FindFirstId(visible, 15803) ?? visible[visible.Count - 1];
            if (eventId == 1453 && nodeId == 15831)
                return FindFirstId(visible, 15832) ?? visible[visible.Count - 1];
            if (eventId == 1454 && nodeId == 15862)
                return FindFirstId(visible, 15862) ?? visible[visible.Count - 1];
            if (TryPickMinorEventOption(eventId, SurveyArchetype.PureAcademic, visible, out var minorAcad))
                return minorAcad;
            return visible[0];
        }

        private static SimDialogueOptionDef PickForPureSocial(int eventId, int nodeId, List<SimDialogueOptionDef> visible, SimEventRuntime rt)
        {
            if (eventId == 1122 && nodeId == 14524) // Tanya Edelweiss (SO-02)
                return FindFirstId(visible, 14521) ?? visible[0];
            if (eventId == 1126 && nodeId == 14563) // Ikut outing
                return FindFirstId(visible, 14601) ?? visible[0];
            if (eventId == 1125 && nodeId == 14592) // video call bila tersedia, atau buka camilan
                return FindFirstId(visible, 14593, 14591) ?? visible[0];
            if (eventId == 1203)
                return FindByFlag(visible, "s1203_kabari_edelweiss") ?? visible[0];
            if (eventId == 1201)
                return FindByFlag(visible, "s1201_videocall") ?? visible[0];
            if (eventId == 1202)
                return FindByFlag(visible, "s1202_balas") ?? visible[0];
            if (eventId == 1401)
                return FindByFlag(visible, "e1401_lewat_haoran") ?? visible[0];
            if (eventId == 1410) // Edelweiss Siang (SO-01): terima di hari bebas; bila hari Selasa/Kamis praktikum, tolak halus+janji agar tidak menumpuk LP
            {
                if (rt?.state != null && rt.state.IsWorkday && (rt.state.DayOfWeekIndex == 1 || rt.state.DayOfWeekIndex == 3))
                    return visible.Find(o => string.Equals(o.responseCode, "DECLINE_SOFT_PROMISE", StringComparison.OrdinalIgnoreCase)) ?? visible[0];
                return visible[0];
            }
            if (eventId == 1411 || eventId == 1412) // Malam sudah ada rotasi SO-05/06 -> terima
                return visible[0];
            if (eventId == 1431)
            {
                if (nodeId == 15566) return FindFirstId(visible, 15563, 15562) ?? visible[0];
                if (nodeId == 15586) return FindFirstId(visible, 15571) ?? visible[0];
                if (nodeId == 15595 || nodeId == 15602)
                    return visible.Find(o => string.Equals(o.responseCode, "DECLINE_SOFT_PROMISE", StringComparison.OrdinalIgnoreCase)) ?? visible[0];
                if (nodeId == 15621) return FindFirstId(visible, 15601, 15602) ?? visible[0];
            }
            if (eventId == 1432)
                return FindFirstId(visible, 15631, 15633, 15632) ?? visible[0];
            if (eventId == 1440)
            {
                if (nodeId == 15666) return FindFirstId(visible, 15661, 15662) ?? visible[0];
                if (nodeId == 15673) return FindFirstId(visible, 15671) ?? visible[0];
            }
            if (eventId == 1441 && nodeId == 15713)
                return FindFirstId(visible, 15711, 15712) ?? visible[0];
            if (eventId == 1450)
                return FindFirstId(visible, 15771) ?? visible[0];
            if (eventId == 1451)
                return FindFirstId(visible, 15783, 15782, 15781) ?? visible[0];
            if (eventId == 1452)
                return FindFirstId(visible, 15801, 15802, 15803) ?? visible[0];
            if (eventId == 1453)
            {
                if (nodeId == 15831) return FindFirstId(visible, 15831) ?? visible[0];
                if (nodeId == 15838) return FindFirstId(visible, 15841, 15842) ?? visible[0];
            }
            if (eventId == 1454)
            {
                if (nodeId == 15862) return FindFirstId(visible, 15861) ?? visible[0];
                if (nodeId == 15867) return FindFirstId(visible, 15871, 15872) ?? visible[0];
            }
            if (TryPickMinorEventOption(eventId, SurveyArchetype.PureSocial, visible, out var minorSoc))
                return minorSoc;
            return visible[0];
        }

        private static SimDialogueOptionDef PickForPenyendiri(int eventId, int nodeId, List<SimDialogueOptionDef> visible, SimEventRuntime rt)
        {
            if (eventId == 1122 && nodeId == 14524) // abai laporan praktikum (tanpa kontak teman)
                return FindFirstId(visible, 14523) ?? visible[visible.Count - 1];
            if (eventId == 1126 && nodeId == 14563) // Penyendiri menolak ajakan dengan DECLINE_SILENT (07 bagian 8)
                return visible.Find(o => string.Equals(o.responseCode, "DECLINE_SILENT", StringComparison.OrdinalIgnoreCase)) ?? visible[visible.Count - 1];
            if (eventId == 1410 || eventId == 1411 || eventId == 1412)
                return visible.Find(o => string.Equals(o.responseCode, "DECLINE_SILENT", StringComparison.OrdinalIgnoreCase)) ?? visible[visible.Count - 1];
            if (eventId == 1125 && nodeId == 14592)
                return FindFirstId(visible, 14592) ?? visible[0];
            if (eventId == 1203)
                return FindByFlag(visible, "s1203_obat_rumah") ?? visible[0];
            if (eventId == 1201)
                return FindByFlag(visible, "s1201_diam") ?? visible[visible.Count - 1];
            if (eventId == 1202)
                return FindByFlag(visible, "s1202_balik") ?? visible[visible.Count - 1];
            if (eventId == 1130)
                return visible.Find(o => string.Equals(o.setFlagName, "d8_hr_tawaran_tolak", StringComparison.OrdinalIgnoreCase))
                    ?? FindLastIfMatch(visible, "d8_hr_angguk", "d8_hr_kancing_diam")
                    ?? visible[0];
            if (eventId == 1401)
                return FindByFlag(visible, "e1401_diam_perbaiki") ?? visible[0];
            if (eventId == 8 || eventId == 9 || eventId == 10 || eventId == 1050)
                return visible[visible.Count - 1];
            if (eventId == 1431)
            {
                if (nodeId == 15566) return FindFirstId(visible, 15561) ?? visible[0];
                if (nodeId == 15586) return FindFirstId(visible, 15572) ?? visible[visible.Count - 1];
                if (nodeId == 15595 || nodeId == 15602)
                    return visible.Find(o => string.Equals(o.responseCode, "DECLINE_BLUNT", StringComparison.OrdinalIgnoreCase)) ?? visible[0];
                if (nodeId == 15621) return FindFirstId(visible, 15603, 15602) ?? visible[visible.Count - 1];
            }
            if (eventId == 1432)
                return FindFirstId(visible, 15632) ?? visible[0];
            if (eventId == 1440)
            {
                if (nodeId == 15666) return FindFirstId(visible, 15661) ?? visible[0];
                if (nodeId == 15673) return FindFirstId(visible, 15672) ?? visible[visible.Count - 1];
            }
            if (eventId == 1441 && nodeId == 15713)
                return FindFirstId(visible, 15711) ?? visible[0];
            if (eventId == 1450)
                return FindFirstId(visible, 15772) ?? visible[visible.Count - 1];
            if (eventId == 1451)
                return FindFirstId(visible, 15782, 15784, 15781) ?? visible[0];
            if (eventId == 1452)
                return FindFirstId(visible, 15803) ?? visible[visible.Count - 1];
            if (eventId == 1453 && nodeId == 15831)
                return FindFirstId(visible, 15832) ?? visible[visible.Count - 1];
            if (eventId == 1454 && nodeId == 15862)
                return FindFirstId(visible, 15862) ?? visible[visible.Count - 1];
            if (TryPickMinorEventOption(eventId, SurveyArchetype.Penyendiri, visible, out var minorLone))
                return minorLone;
            // Di Hari 4 (104), opsi netral / tidak menerima pujian berlebih: tetap aman & tidak merusak CE/MH
            return visible[0];
        }

        /// <summary>
        /// Pemetaan seragam opsi minor event 1460-1467 & 1470-1487 agar 0 perubahan stat pada simulasi 60 hari
        /// (1465/1466/1467/1475/1484-1487 memilih opsi flag-only netral; event lain memilih flag sesuai kepribadian arketipe).
        /// </summary>
        private static bool TryPickMinorEventOption(
            int eventId,
            SurveyArchetype arch,
            List<SimDialogueOptionDef> visible,
            out SimDialogueOptionDef picked)
        {
            picked = null;
            if ((eventId < 1460 || eventId > 1467) && (eventId < 1470 || eventId > 1487))
                return false;

            bool isSolitary = arch == SurveyArchetype.PureAcademic || arch == SurveyArchetype.Penyendiri;
            switch (eventId)
            {
                case 1465: picked = FindFirstId(visible, 15972) ?? visible[visible.Count - 1]; break;
                case 1466: picked = FindFirstId(visible, 15983) ?? visible[visible.Count - 1]; break;
                case 1467: picked = FindByFlag(visible, "lb21_lewat"); break;
                case 1484: picked = FindByFlag(visible, "mn42_lewat"); break;
                case 1485: picked = FindByFlag(visible, "mn43_tunda"); break;
                case 1486: picked = FindByFlag(visible, "mn48_senyap"); break;
                case 1487: picked = FindByFlag(visible, "mn52_tutup"); break;
                case 1475: picked = FindFirstId(visible, 16076) ?? visible[visible.Count - 1]; break;
                case 1460: picked = isSolitary ? FindFirstId(visible, 15901, 15902) : FindFirstId(visible, 15902, 15901); break;
                case 1461: picked = isSolitary ? FindFirstId(visible, 15912, 15911) : FindFirstId(visible, 15911, 15912); break;
                case 1463: picked = isSolitary ? FindFirstId(visible, 15932, 15931) : FindFirstId(visible, 15931, 15932); break;
                case 1464: picked = isSolitary ? FindFirstId(visible, 15953, 15952) : FindFirstId(visible, 15951, 15952, 15953); break;
                case 1470: picked = isSolitary ? FindFirstId(visible, 16001, 16003) : FindFirstId(visible, 16002, 16001); break;
                case 1471: picked = isSolitary ? FindFirstId(visible, 16017, 16015) : FindFirstId(visible, 16016, 16015); break;
                case 1474: picked = isSolitary ? FindFirstId(visible, 16063, 16062) : FindFirstId(visible, 16061, 16062); break;
                case 1477: picked = isSolitary ? FindFirstId(visible, 16105) : FindFirstId(visible, 16106, 16105); break;
                case 1482: picked = arch == SurveyArchetype.PureSocial ? FindFirstId(visible, 16181, 16182) : FindFirstId(visible, 16182, 16181); break;
                case 1483: picked = isSolitary ? FindFirstId(visible, 16197, 16196) : FindFirstId(visible, 16195, 16196); break;
                default: picked = visible[0]; break;
            }
            if (picked == null && visible.Count > 0) picked = visible[0];
            return picked != null;
        }

        private static SimDialogueOptionDef FindFirstId(List<SimDialogueOptionDef> list, params int[] ids)
        {
            for (int i = 0; i < ids.Length; i++)
            {
                int id = ids[i];
                var found = list.Find(o => o.optionId == id);
                if (found != null) return found;
            }
            return null;
        }

        private static SimDialogueOptionDef FindByFlag(List<SimDialogueOptionDef> list, string flagName)
        {
            return list.Find(o => string.Equals(o.setFlagName, flagName, StringComparison.OrdinalIgnoreCase));
        }

        private static SimDialogueOptionDef FindByFlagOrDefault(List<SimDialogueOptionDef> list, string flagName)
        {
            return FindByFlag(list, flagName) ?? list[0];
        }

        private static SimDialogueOptionDef FindLastIfMatch(List<SimDialogueOptionDef> list, params string[] flags)
        {
            foreach (string f in flags)
            {
                var found = FindByFlag(list, f);
                if (found != null) return found;
            }
            return null;
        }

        private static int ApplyOptionAndAdvance(int eventId, SimDialogueNodeDef currentNode, SimDialogueOptionDef opt, SimEventRuntime rt)
        {
            var s = rt.state;
            var cfg = rt.cfg;

            if (s.lp < opt.minLang && opt.failLanguageNodeId > 0) return opt.failLanguageNodeId;
            if (s.ce < opt.minEtiq && opt.failMianziNodeId > 0) return opt.failMianziNodeId;

            if (opt.deltaPh != 0 || opt.deltaMh != 0 || opt.deltaTheory != 0 || opt.deltaPractice != 0 || opt.deltaLang != 0 || opt.deltaEtiq != 0)
            {
                ActivityRules.ApplyStatsDelta(s, opt.deltaPh, opt.deltaMh, opt.deltaLang, opt.deltaEtiq, opt.deltaTheory, opt.deltaPractice);
            }

            int npcId = opt.targetNpcId ?? currentNode.npcId;
            if (npcId > 0)
            {
                var rel = s.FindRelation(npcId);
                if (rel != null)
                {
                    if (opt.deltaGuanxi != 0)
                    {
                        rel.guanxiScore = Math.Max(0, Math.Min(100, rel.guanxiScore + opt.deltaGuanxi));
                        rel.interactedToday = true;
                        ActivityRules.UpdateAffectionState(rel);
                    }
                    if (opt.deltaLoneliness != 0)
                    {
                        rel.lonelinessMeter = Math.Max(0, Math.Min(100, rel.lonelinessMeter + opt.deltaLoneliness));
                    }
                    if (!string.IsNullOrEmpty(opt.responseCode))
                    {
                        var decl = EtiquetteRules.EvaluateDeclineResponse(opt.responseCode, npcId == 101, cfg);
                        if (decl.deltaGuanxi != 0)
                        {
                            rel.guanxiScore = Math.Max(0, Math.Min(100, rel.guanxiScore + decl.deltaGuanxi));
                            if (decl.deltaGuanxi > 0) rel.interactedToday = true;
                            ActivityRules.UpdateAffectionState(rel);
                        }
                        if (decl.deltaLoneliness != 0)
                        {
                            rel.lonelinessMeter = Math.Max(0, Math.Min(100, rel.lonelinessMeter + decl.deltaLoneliness));
                        }
                        if (decl.createsPromise)
                        {
                            AddOrRenewPromise(s, npcId, cfg);
                        }
                    }
                }
            }

            if (opt.deltaRumor != 0)
            {
                foreach (var r in s.relations)
                {
                    r.rumorContribution = Math.Max(0, Math.Min(100, r.rumorContribution + opt.deltaRumor));
                }
            }

            if (!string.IsNullOrEmpty(opt.setFlagName))
            {
                rt.flags[opt.setFlagName] = opt.setFlagVal;
                if (string.Equals(opt.setFlagName, "card_collected", StringComparison.OrdinalIgnoreCase) && opt.setFlagVal >= 1)
                {
                    s.cardCollected = true;
                }
            }

            int? navOverride = ExecuteOptionActions(opt.actionCode, rt);
            return navOverride ?? opt.nextNodeId;
        }

        private static int? ExecuteOptionActions(string actionCode, SimEventRuntime rt)
        {
            if (string.IsNullOrWhiteSpace(actionCode)) return null;
            int? navOverride = null;

            string[] parts = actionCode.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string raw in parts)
            {
                string cmd = raw.Trim();
                if (string.IsNullOrEmpty(cmd)) continue;

                if (cmd.StartsWith("FULFILL_PROMISE:", StringComparison.OrdinalIgnoreCase))
                {
                    if (int.TryParse(cmd.Substring("FULFILL_PROMISE:".Length).Trim(), out int npcId))
                    {
                        bool anyFulfilled = false;
                        foreach (var p in rt.state.promises)
                        {
                            if (p.npcId == npcId && p.status == 0 && rt.state.day <= p.deadlineDay)
                            {
                                p.status = 1;
                                var rel = rt.state.FindRelation(npcId);
                                if (rel != null)
                                {
                                    rel.guanxiScore = Math.Max(0, Math.Min(100, rel.guanxiScore + rt.cfg.PromiseKeptGx));
                                    ActivityRules.UpdateAffectionState(rel);
                                }
                                anyFulfilled = true;
                            }
                        }
                        if (!anyFulfilled && npcId == 104 && rt.flags.TryGetValue("ev02d_traktir_aktif", out int fv) && fv >= 1)
                        {
                            var rel = rt.state.FindRelation(104);
                            if (rel != null)
                            {
                                rel.guanxiScore = Math.Max(0, Math.Min(100, rel.guanxiScore + rt.cfg.PromiseKeptGx));
                                ActivityRules.UpdateAffectionState(rel);
                            }
                        }
                        if (npcId == 104) rt.flags["ev02d_traktir_aktif"] = 0;
                    }
                }
                else
                {
                    var parsed = EventActionParser.Parse(cmd);
                    foreach (var a in parsed)
                    {
                        if (!string.IsNullOrWhiteSpace(a.conditionExpr) &&
                            !SimConditionEvaluator.Evaluate(a.conditionExpr, rt.BuildConditionData()))
                        {
                            continue;
                        }
                        if (a.type == EventActionType.OpenWeChatComposer)
                        {
                            int npcId = a.targetNpcId > 0 ? a.targetNpcId : 101;
                            bool isNight = rt.state.timeBlock == SimTimeBlock.Malam;
                            bool isIzin = !string.Equals(a.arg3, "sapa", StringComparison.OrdinalIgnoreCase) &&
                                          !string.Equals(a.arg3, "SO-02", StringComparison.OrdinalIgnoreCase);
                            WeChatMessageChoices wc = rt.policy?.pickWeChatOverride != null
                                ? rt.policy.pickWeChatOverride(npcId, rt.state)
                                : WeChatMessageChoices.PoliteDefault;
                            var eval = EtiquetteRules.EvaluateWeChat(wc, isNight, isIzin, rt.cfg, npcId == 101);
                            var rel = rt.state.FindRelation(npcId);
                            if (rel != null && eval.totalGuanxiPenalty != 0)
                            {
                                rel.guanxiScore = Math.Max(0, Math.Min(100, rel.guanxiScore + eval.totalGuanxiPenalty));
                                rel.interactedToday = true;
                                ActivityRules.UpdateAffectionState(rel);
                            }
                            if (eval.bonusEtiquette != 0)
                            {
                                ActivityRules.ApplyStatsDelta(rt.state, dEtiq: eval.bonusEtiquette);
                            }
                            if (eval.passedAll && !string.IsNullOrEmpty(a.passFlagName))
                            {
                                rt.flags[a.passFlagName] = 1;
                            }
                            if (int.TryParse(eval.passedAll ? a.arg1 : a.arg2, out int dstNode) && dstNode > 0)
                            {
                                navOverride = dstNode;
                            }
                        }
                        else
                        {
                            ExecuteParsedAction(a, rt);
                        }
                    }
                }
            }
            return navOverride;
        }

        public static void ExecuteActions(string actionExpr, SimEventRuntime rt)
        {
            if (string.IsNullOrWhiteSpace(actionExpr) || rt == null) return;
            var actions = EventActionParser.Parse(actionExpr);
            for (int i = 0; i < actions.Count; i++)
            {
                var a = actions[i];
                if (!string.IsNullOrWhiteSpace(a.conditionExpr) &&
                    !SimConditionEvaluator.Evaluate(a.conditionExpr, rt.BuildConditionData()))
                {
                    continue;
                }
                ExecuteParsedAction(a, rt);
            }
        }

        private static void ExecuteParsedAction(ParsedEventAction a, SimEventRuntime rt)
        {
            var s = rt.state;
            var cfg = rt.cfg;

            switch (a.type)
            {
                case EventActionType.PrepD4:
                {
                    var edel = s.FindRelation(104);
                    bool greeted = (rt.flags.TryGetValue("d1_3_greeted_edelweiss", out int gv) && gv >= 1)
                                || (edel != null && edel.interactedToday);
                    rt.flags["d4_edelweiss_chat"] = greeted ? 1 : 0;
                    if (edel != null)
                    {
                        edel.daysSinceLastInteract = 0;
                        edel.interactedToday = true;
                        ActivityRules.UpdateAffectionState(edel);
                    }
                    if (!rt.flags.TryGetValue("d4_yangmei_met", out int mv) || mv == 0)
                    {
                        var ym = s.FindRelation(103);
                        if (ym != null)
                        {
                            ym.guanxiScore = 10;
                            ym.lonelinessMeter = 0;
                            ym.daysSinceLastInteract = 0;
                            ym.affectionState = 0;
                        }
                        rt.flags["d4_yangmei_met"] = 1;
                    }
                    break;
                }

                case EventActionType.InitNpc:
                {
                    if (a.targetNpcId > 0)
                    {
                        int gx = 10;
                        if (!string.IsNullOrEmpty(a.arg1)) EventActionParser.TryResolveIntOrConfig(a.arg1, cfg, out gx);
                        var rel = s.FindRelation(a.targetNpcId);
                        if (rel != null)
                        {
                            rel.guanxiScore = gx;
                            rel.lonelinessMeter = 0;
                            rel.daysSinceLastInteract = 0;
                            rel.interactedToday = true;
                            rel.affectionState = gx >= 80 ? 3 : (gx >= 60 ? 2 : (gx >= 30 ? 1 : 0));
                        }
                    }
                    break;
                }

                case EventActionType.ApplyActivity:
                    ExecuteApplyActivity(a, rt);
                    break;

                case EventActionType.AdvanceTo:
                    if (string.Equals(a.arg1, "EndOfDay", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(a.arg1, "NextDay", StringComparison.OrdinalIgnoreCase))
                    {
                        s.timeBlock = SimTimeBlock.Malam;
                        rt.consumedSlotByEventAction = true;
                        rt.consumedEveningByEventAction = true;
                    }
                    else if (Enum.TryParse(a.arg1, true, out SimTimeBlock targetBlock))
                    {
                        s.timeBlock = targetBlock;
                        rt.consumedSlotByEventAction = true;
                    }
                    break;

                case EventActionType.RumorReset:
                    if (int.TryParse(a.arg1, out int lvl) && s.globalRumorLevel > lvl)
                    {
                        s.globalRumorLevel = lvl;
                    }
                    break;

                case EventActionType.SetFlag:
                    if (!string.IsNullOrEmpty(a.arg1) && EventActionParser.TryResolveIntOrConfig(a.arg2, cfg, out int fVal))
                    {
                        rt.flags[a.arg1] = fVal;
                        if (string.Equals(a.arg1, "card_collected", StringComparison.OrdinalIgnoreCase) && fVal >= 1)
                            s.cardCollected = true;
                    }
                    break;

                case EventActionType.AddGx:
                    if (a.targetNpcId > 0 && EventActionParser.TryResolveIntOrConfig(a.arg2, cfg, out int dGx))
                    {
                        var rel = s.FindRelation(a.targetNpcId);
                        if (rel != null && rel.affectionState >= 0)
                        {
                            rel.guanxiScore = Math.Max(0, Math.Min(100, rel.guanxiScore + dGx));
                            rel.interactedToday = true;
                            ActivityRules.UpdateAffectionState(rel);
                        }
                    }
                    break;

                case EventActionType.AddStat:
                    if (!string.IsNullOrEmpty(a.arg1) && EventActionParser.TryResolveIntOrConfig(a.arg2, cfg, out int dStat))
                    {
                        switch (a.arg1.ToUpperInvariant())
                        {
                            case "MH": ActivityRules.ApplyStatsDelta(s, dMh: dStat); break;
                            case "PH": ActivityRules.ApplyStatsDelta(s, dPh: dStat); break;
                            case "LP": ActivityRules.ApplyStatsDelta(s, dLang: dStat); break;
                            case "CE": ActivityRules.ApplyStatsDelta(s, dEtiq: dStat); break;
                            case "AT": ActivityRules.ApplyStatsDelta(s, dTheory: dStat); break;
                            case "AP": ActivityRules.ApplyStatsDelta(s, dPractice: dStat); break;
                            case "AL": ActivityRules.ApplyStatsDelta(s, dApp: dStat); break;
                        }
                    }
                    break;

                case EventActionType.ForceActivityNextBlock:
                    if (!string.IsNullOrEmpty(a.arg1))
                    {
                        string code = a.arg1.ToUpperInvariant();
                        s.forcedActivityCode = code;
                        s.forcedNextBlockNpcId = a.targetNpcId;
                        int.TryParse(a.arg2 ?? "0", out s.forcedActivityCancelNodeId);
                        if (code == "UR-01") s.forcedUr01Pending = true;
                    }
                    break;

                case EventActionType.HudStatus:
                    if (!string.IsNullOrEmpty(a.arg1))
                    {
                        bool on = string.Equals(a.arg2, "on", StringComparison.OrdinalIgnoreCase) || string.Equals(a.arg2, "1", StringComparison.OrdinalIgnoreCase);
                        string badgeKey = a.arg1.ToUpperInvariant();
                        rt.flags["hud_badge_" + badgeKey] = on ? 1 : 0;
                        if (on) s.activeHudBadges.Add(badgeKey);
                        else s.activeHudBadges.Remove(badgeKey);
                    }
                    break;

                case EventActionType.CreatePromise:
                    if (a.targetNpcId > 0) AddOrRenewPromise(s, a.targetNpcId, cfg);
                    break;

                case EventActionType.SetPromiseDeadline:
                    if (a.targetNpcId > 0 && int.TryParse(a.arg2, out int deadlineDay) && deadlineDay > 0)
                    {
                        foreach (var p in s.promises)
                        {
                            if (p.status == 0 && p.npcId == a.targetNpcId)
                                p.deadlineDay = deadlineDay;
                        }
                    }
                    break;

                case EventActionType.AddSnack:
                    if (EventActionParser.TryResolveIntOrConfig(a.arg1, cfg, out int dSnack))
                    {
                        s.snackStock = Math.Max(0, s.snackStock + dSnack);
                    }
                    break;

                case EventActionType.ResetDs:
                {
                    int targetId = a.targetNpcId;
                    if (targetId <= 0 && string.Equals(a.arg1, "TOP_KNOWN_PEER", StringComparison.OrdinalIgnoreCase))
                    {
                        targetId = PickTopKnownPeerId(s);
                    }
                    var rel = s.FindRelation(targetId);
                    if (rel != null && rel.affectionState >= 0)
                    {
                        rel.daysSinceLastInteract = 0;
                        rel.interactedToday = true;
                    }
                    break;
                }

                case EventActionType.DeferDialogueNextBlock:
                    if (int.TryParse(a.arg1, out int deferNodeId) && deferNodeId > 0)
                    {
                        s.deferredDialogueNodeId = deferNodeId;
                    }
                    break;

                case EventActionType.ConsumeSlotOnComplete:
                    rt.pendingConsumeSlotOnComplete = true;
                    break;

                case EventActionType.Ms3Jalur:
                {
                    bool ea1 = rt.flags.TryGetValue("ea1_done", out int fEa1) && fEa1 >= 1;
                    bool ea2 = rt.flags.TryGetValue("ea2_done", out int fEa2) && fEa2 >= 1;
                    bool ym1 = rt.flags.TryGetValue("ym1_done", out int fYm1) && fYm1 >= 1;
                    bool lh1 = rt.flags.TryGetValue("lh1_done", out int fLh1) && fLh1 >= 1;
                    bool xb1 = rt.flags.TryGetValue("xb1_done", out int fXb1) && fXb1 >= 1;

                    int n = (ea1 ? 1 : 0) + (ea2 ? 1 : 0) + (ym1 ? 1 : 0) + (lh1 ? 1 : 0) + (xb1 ? 1 : 0);
                    rt.flags["ms3_n_beat"] = n;
                    rt.flags["ms3_ada_ea"] = (ea1 || ea2) ? 1 : 0;
                    rt.flags["ms3_ada_ym"] = ym1 ? 1 : 0;
                    rt.flags["ms3_ada_lh"] = lh1 ? 1 : 0;
                    rt.flags["ms3_ada_xb"] = xb1 ? 1 : 0;
                    rt.flags["ms3_jalur_dibantu"] = n >= 2 ? 1 : 0;
                    rt.flags["ms3_jalur_solo"] = n < 2 ? 1 : 0;
                    break;
                }

                case EventActionType.Ms4Init:
                {
                    bool adaLh2 = rt.flags.TryGetValue("lh2_done", out int fLh2) && fLh2 >= 1;
                    bool adaXb1 = rt.flags.TryGetValue("xb1_done", out int fXb1) && fXb1 >= 1;
                    rt.flags["ms4_ada_lh2"] = adaLh2 ? 1 : 0;
                    rt.flags["ms4_ada_xb1"] = adaXb1 ? 1 : 0;
                    rt.flags["ms4_start_day"] = s.day;
                    break;
                }

                case EventActionType.Ms4Hitung:
                {
                    Ms4Rules.ComputeTargets(
                        cfg,
                        ms2HasilBuruk: rt.flags.TryGetValue("ms2_hasil_buruk", out int fM2) && fM2 >= 1,
                        ms3HasilGoyah: rt.flags.TryGetValue("ms3_hasil_goyah", out int fM3) && fM3 >= 1,
                        ms4TautanDiam: rt.flags.TryGetValue("ms4_tautan_diam", out int fTd) && fTd >= 1,
                        ms4KlaimBerlebih: rt.flags.TryGetValue("ms4_klaim_berlebih", out int fKb) && fKb >= 1,
                        ms4KlaimTerbukti: rt.flags.TryGetValue("ms4_klaim_terbukti", out int fKt) && fKt >= 1,
                        ms4Konsultasi: rt.flags.TryGetValue("ms4_konsultasi", out int fKs) && fKs >= 1,
                        ms4HaoranCatatan: rt.flags.TryGetValue("ms4_haoran_catatan", out int fHc) && fHc >= 1,
                        out int ta, out int ti, out int rPosRaw);

                    rt.flags["ms4_ta"] = ta;
                    rt.flags["ms4_ti"] = ti;
                    rt.flags["ms4_rpos_ge3"] = rPosRaw >= 3 ? 1 : 0;
                    break;
                }

                case EventActionType.Ms4Rencana:
                {
                    string mode = string.IsNullOrWhiteSpace(a.arg1) ? "tunda" : a.arg1.Trim().ToLowerInvariant();
                    if (mode == "penuh" || mode == "inti")
                    {
                        bool isPenuh = mode == "penuh";
                        int tp = isPenuh
                            ? (rt.flags.TryGetValue("ms4_ta", out int vTa) ? vTa : cfg.Ms4SlotPenuh)
                            : (rt.flags.TryGetValue("ms4_ti", out int vTi) ? vTi : cfg.Ms4SlotInti);
                        rt.flags["ms4_rencana_penuh"] = isPenuh ? 1 : 0;
                        rt.flags["ms4_rencana_inti"] = isPenuh ? 0 : 1;
                        rt.flags["ms4_rencana_tunda"] = 0;
                        rt.flags["ms4_tp"] = tp;
                        rt.flags["ms4_tb"] = 0;
                        rt.flags["ms4_promise_active"] = 1;
                        s.ms4ProjectPromiseActive = true;

                        AddOrRenewPromise(s, Ms4Rules.XIANG_BAI_NPC_ID, cfg);
                        foreach (var p in s.promises)
                        {
                            if (p.status == 0 && p.npcId == Ms4Rules.XIANG_BAI_NPC_ID)
                                p.deadlineDay = Ms4Rules.DEADLINE_DAY;
                        }
                    }
                    else
                    {
                        rt.flags["ms4_rencana_penuh"] = 0;
                        rt.flags["ms4_rencana_inti"] = 0;
                        rt.flags["ms4_rencana_tunda"] = 1;
                        rt.flags["ms4_tp"] = 0;
                        rt.flags["ms4_tb"] = 0;
                        rt.flags["ms4_promise_active"] = 0;
                        rt.flags["ms4_telat"] = 1;
                        s.ms4ProjectPromiseActive = false;
                    }
                    break;
                }

                case EventActionType.Ms5Init:
                {
                    int at0 = s.at;
                    int ap0 = s.ap;
                    int ce0 = s.ce;
                    rt.flags["ms5_at0"] = at0;
                    rt.flags["ms5_ap0"] = ap0;
                    rt.flags["ms5_ce0"] = ce0;
                    rt.flags["ms5_at_ok"] = at0 >= cfg.Ms5AtMin ? 1 : 0;
                    rt.flags["ms5_ap_ok"] = ap0 >= cfg.Ms5ApMin ? 1 : 0;
                    rt.flags["ms5_ce_ok"] = ce0 >= cfg.GateD4CeHigh ? 1 : 0;

                    int recMode = Ms5Rules.ComputeRecoveryMode(
                        cadanganDua: rt.flags.TryGetValue("ms4_cadangan_dua", out int fC2) && fC2 >= 1,
                        catatanPerubahan: rt.flags.TryGetValue("ms4_catatan_perubahan", out int fCp) && fCp >= 1);
                    rt.flags["ms5_pulih_cepat"] = recMode == 2 ? 1 : 0;
                    rt.flags["ms5_pulih_lambat"] = recMode == 1 ? 1 : 0;
                    rt.flags["ms5_pulih_gagal"] = recMode == 0 ? 1 : 0;

                    bool slideOk = Ms5Rules.IsSlideComplete(
                        ms3NamaLengkap: rt.flags.TryGetValue("ms3_nama_lengkap", out int fNl) && fNl >= 1,
                        ms3NamaSamar: rt.flags.TryGetValue("ms3_nama_samar", out int fNs) && fNs >= 1,
                        ms4NamaDiperbaiki: rt.flags.TryGetValue("ms4_nama_diperbaiki", out int fNd) && fNd >= 1,
                        ms3EaTakDitulis: rt.flags.TryGetValue("ms3_ea_tak_ditulis", out int fEt) && fEt >= 1);
                    rt.flags["ms5_slide_lengkap"] = slideOk ? 1 : 0;

                    bool ea1 = rt.flags.TryGetValue("ea1_done", out int fE1) && fE1 >= 1;
                    bool ea3 = rt.flags.TryGetValue("ea3_done", out int fE3) && fE3 >= 1;
                    bool ym1 = rt.flags.TryGetValue("ym1_done", out int fY1) && fY1 >= 1;
                    bool ym3 = rt.flags.TryGetValue("ym3_done", out int fY3) && fY3 >= 1;
                    bool lh1 = rt.flags.TryGetValue("lh1_done", out int fL1) && fL1 >= 1;
                    bool lh2 = rt.flags.TryGetValue("lh2_done", out int fL2) && fL2 >= 1;
                    rt.flags["ms5_ada_ea1"] = ea1 ? 1 : 0;
                    rt.flags["ms5_ada_ea3"] = ea3 ? 1 : 0;
                    rt.flags["ms5_ada_ym1"] = ym1 ? 1 : 0;
                    rt.flags["ms5_ada_ym3"] = ym3 ? 1 : 0;
                    rt.flags["ms5_ada_lh1"] = lh1 ? 1 : 0;
                    rt.flags["ms5_ada_lh2"] = lh2 ? 1 : 0;
                    rt.flags["ms5_ada_pesan"] = (ea1 || ea3 || ym1 || ym3 || lh1 || lh2) ? 1 : 0;
                    break;
                }

                case EventActionType.Ms5JanjiTertulis:
                {
                    rt.flags["ms5_janji_tertulis"] = 1;
                    rt.flags["ms5_promise_active"] = 1;
                    s.ms5WrittenPromiseActive = true;
                    AddOrRenewPromise(s, Ms5Rules.XIANG_BAI_NPC_ID, cfg);
                    foreach (var p in s.promises)
                    {
                        if (p.status == 0 && p.npcId == Ms5Rules.XIANG_BAI_NPC_ID)
                            p.deadlineDay = Ms5Rules.WRITTEN_PROMISE_DEADLINE_DAY;
                    }
                    break;
                }

                case EventActionType.Ms5Hasil:
                {
                    bool HasF(string k) => rt.flags.TryGetValue(k, out int v) && v >= 1;
                    bool exposed = Ms5Rules.IsSourceThreeExposed(
                        ms4TautanDiam: HasF("ms4_tautan_diam"),
                        ms4JanjiDitepati: HasF("ms4_janji_ditepati"),
                        ms5TautanDibereskan: HasF("ms5_tautan_dibereskan"));
                    rt.flags["ms5_tautan_terbuka"] = exposed ? 1 : 0;

                    bool jujurOk = HasF("ms5_jujur") || HasF("ms5_janji_tertulis");
                    bool mianziOk = HasF("ms5_mianzi_terima") || HasF("ms5_mianzi_tanya");
                    bool gangguanOk = HasF("ms5_tenang") || (HasF("ms5_langsung") && HasF("ms5_pulih_cepat"));
                    bool hasCap = HasF("ms5_bluff") || exposed || HasF("ms5_mianzi_bantah");

                    int tier = Ms5Rules.ComputeResultTier(
                        atOk: HasF("ms5_at_ok"),
                        apOk: HasF("ms5_ap_ok"),
                        ceOk: HasF("ms5_ce_ok"),
                        grafOk: HasF("ms4_on_track"),
                        jujurOk: jujurOk,
                        mianziOk: mianziOk,
                        gangguanOk: gangguanOk,
                        hasCapPenalty: hasCap,
                        isRencanaTunda: HasF("ms4_rencana_tunda"),
                        out _);

                    rt.flags["ms5_hasil_baik"] = tier == 2 ? 1 : 0;
                    rt.flags["ms5_hasil_cukup"] = tier == 1 ? 1 : 0;
                    rt.flags["ms5_hasil_buruk"] = tier == 0 ? 1 : 0;
                    break;
                }
            }
        }

        /// <summary>
        /// Hook pemenuhan janji tertulis ST-MS5A (Pilihan 3D, Lampiran B.5) lewat AK-03 sebelum akhir H59.
        /// </summary>
        public static bool TryFulfillMs5WrittenPromise(SimEventRuntime rt, string activityCode)
        {
            if (rt == null || rt.state == null) return false;
            if (!string.Equals(activityCode, "AK-03", StringComparison.OrdinalIgnoreCase)) return false;
            if (rt.state.day < Ms5Rules.PRESENTATION_DAY || rt.state.day > Ms5Rules.WRITTEN_PROMISE_DEADLINE_DAY) return false;
            if (!rt.flags.TryGetValue("ms5_promise_active", out int active) || active < 1) return false;
            if (rt.flags.TryGetValue("ms5_janji_ditepati", out int kept) && kept >= 1) return false;
            if (rt.flags.TryGetValue("ms5_janji_ingkar", out int broken) && broken >= 1) return false;

            rt.flags["ms5_promise_active"] = 0;
            rt.flags["ms5_janji_ditepati"] = 1;
            rt.state.ms5WrittenPromiseActive = false;
            ActivityRules.FulfillPromisesForNpc(rt.state, Ms5Rules.XIANG_BAI_NPC_ID, rt.cfg, allowMs4ProjectFulfill: true);
            return true;
        }

        /// <summary>
        /// Menyelaraskan flag ms5_janji_ingkar saat janji tertulis NPC 101 kadaluwarsa di END_OF_DAY H59.
        /// </summary>
        public static void ResolveMs5ExpiredPromise(SimEventRuntime rt, int evaluatedDay, List<int> brokenPromiseNpcIds)
        {
            if (rt == null || rt.state == null) return;
            if (evaluatedDay < Ms5Rules.WRITTEN_PROMISE_DEADLINE_DAY) return;
            if (!rt.flags.TryGetValue("ms5_promise_active", out int active) || active < 1) return;
            if (rt.flags.TryGetValue("ms5_janji_ditepati", out int kept) && kept >= 1) return;

            bool broken101 = brokenPromiseNpcIds != null && brokenPromiseNpcIds.Contains(Ms5Rules.XIANG_BAI_NPC_ID);
            if (!broken101)
            {
                broken101 = rt.state.promises.Exists(p => p.npcId == Ms5Rules.XIANG_BAI_NPC_ID && p.status == 2);
            }
            if (broken101)
            {
                rt.flags["ms5_promise_active"] = 0;
                rt.flags["ms5_janji_ingkar"] = 1;
                rt.state.ms5WrittenPromiseActive = false;
            }
        }

        /// <summary>
        /// Hook hitung blok kualifikasi ST-MS4 (Lampiran B.4) untuk simulator & tes BVA.
        /// Mengembalikan true bila blok menambah ms4_tb.
        /// </summary>
        public static bool TryRecordMs4QualifyingBlock(
            SimEventRuntime rt,
            string activityCode,
            string activeLockedSlotRule,
            bool choosePractical)
        {
            if (rt == null || rt.state == null) return false;
            if (!rt.flags.TryGetValue("ms4_promise_active", out int active) || active < 1) return false;
            if (rt.flags.TryGetValue("ms4_janji_ditepati", out int kept) && kept >= 1) return false;
            if (rt.flags.TryGetValue("ms4_janji_ingkar", out int broken) && broken >= 1) return false;

            int startDay = rt.flags.TryGetValue("ms4_start_day", out int sd) ? sd : 45;
            if (rt.state.day < startDay || rt.state.day > Ms4Rules.DEADLINE_DAY) return false;
            if (!Ms4Rules.IsQualifyingActivity(activityCode, activeLockedSlotRule, choosePractical)) return false;

            int tb = (rt.flags.TryGetValue("ms4_tb", out int curTb) ? curTb : 0) + 1;
            int tp = rt.flags.TryGetValue("ms4_tp", out int curTp) ? curTp : 0;
            rt.flags["ms4_tb"] = tb;

            if (tp > 0 && tb >= tp)
            {
                rt.flags["ms4_janji_ditepati"] = 1;
                rt.flags["ms4_on_track"] = 1;
                rt.flags["ms4_promise_active"] = 0;
                rt.state.ms4ProjectPromiseActive = false;
                if (rt.flags.TryGetValue("ms4_rencana_penuh", out int isPenuh) && isPenuh >= 1)
                {
                    rt.flags["ms4_demo_siap"] = 1;
                }
                ActivityRules.FulfillPromisesForNpc(rt.state, Ms4Rules.XIANG_BAI_NPC_ID, rt.cfg, allowMs4ProjectFulfill: true);
            }
            return true;
        }

        /// <summary>
        /// Menyelaraskan flag ms4_janji_ingkar & ms4_telat saat janji NPC 101 kadaluwarsa di END_OF_DAY H53
        /// (penalti -10 GX sudah diterapkan tepat 1x oleh ActivityRules.AdvanceEndOfDay).
        /// </summary>
        public static void ResolveMs4ExpiredPromise(SimEventRuntime rt, int evaluatedDay, List<int> brokenPromiseNpcIds)
        {
            if (rt == null || rt.state == null) return;
            if (evaluatedDay < Ms4Rules.DEADLINE_DAY) return;
            if (!rt.flags.TryGetValue("ms4_promise_active", out int active) || active < 1) return;
            if (rt.flags.TryGetValue("ms4_janji_ditepati", out int kept) && kept >= 1) return;

            bool broken101 = brokenPromiseNpcIds != null && brokenPromiseNpcIds.Contains(Ms4Rules.XIANG_BAI_NPC_ID);
            if (!broken101)
            {
                broken101 = rt.state.promises.Exists(p => p.npcId == Ms4Rules.XIANG_BAI_NPC_ID && p.status == 2);
            }
            if (broken101)
            {
                rt.flags["ms4_promise_active"] = 0;
                rt.flags["ms4_janji_ingkar"] = 1;
                rt.flags["ms4_telat"] = 1;
                rt.state.ms4ProjectPromiseActive = false;
            }
        }

        private static void ExecuteApplyActivity(ParsedEventAction a, SimEventRuntime rt)
        {
            if (rt.catalog == null || !rt.catalog.TryGetValue(a.arg1, out var def)) return;
            var s = rt.state;
            var cfg = rt.cfg;

            int resolvedNpcId = a.targetNpcId;
            if (resolvedNpcId <= 0 && string.Equals(a.arg2, "TOP_KNOWN_PEER", StringComparison.OrdinalIgnoreCase))
            {
                resolvedNpcId = PickTopKnownPeerId(s);
            }

            bool isSo02 = string.Equals(a.arg1, "SO-02", StringComparison.OrdinalIgnoreCase);
            // SO-02 maksimal 1x per NPC per hari: pesan kedua tidak berefek (revisi 15 Des; dulu mereset DS)
            if (isSo02 && resolvedNpcId > 0 && s.wechatGreetedNpcIdsToday.Contains(resolvedNpcId)) return;

            bool isLateClass = string.Equals(a.arg2, "LATE", StringComparison.OrdinalIgnoreCase);
            bool bypassReq = a.bypassReq
                || isLateClass
                || string.Equals(a.arg1, "IZ-01", StringComparison.OrdinalIgnoreCase)
                || string.Equals(a.arg1, "IZ-03", StringComparison.OrdinalIgnoreCase);

            var ch = new ActivityChoice
            {
                targetNpcId = resolvedNpcId,
                partyNpcIds = a.partyNpcIds != null && a.partyNpcIds.Count > 0 ? new List<int>(a.partyNpcIds) : null,
                bypassReqChecks = bypassReq,
                isLateClass = isLateClass,
                choosePractical = a.choosePractical
            };
            var outcome = ActivityRules.Resolve(def, s, cfg, ch);
            if (outcome.valid)
            {
                ActivityRules.ApplyOutcome(s, outcome, cfg);
                if (outcome.marksUr01Done)
                {
                    rt.flags["ur01_admin_done"] = 1;
                    rt.flags["card_due_day"] = s.cardDueDay;
                }
                if (outcome.marksCardCollected)
                {
                    rt.flags["card_collected"] = 1;
                    rt.flags["card_overdue"] = 0;
                }
            }
            else
            {
                // Fallback seperti EventActionRunner jika blok sementara berbeda
                if (outcome.isSocialSlot)
                {
                    if (resolvedNpcId > 0) ActivityRules.FulfillPromisesForNpc(s, resolvedNpcId, cfg);
                    if (a.partyNpcIds != null)
                        foreach (int pid in a.partyNpcIds) ActivityRules.FulfillPromisesForNpc(s, pid, cfg);
                }
                var cal = CalendarModifiers.For(s.day, cfg);
                int dPh = def.deltaPh < 0 ? BalanceConfig.CeilCost(def.deltaPh, cal.phAllMult) : def.deltaPh;
                int dMh = def.deltaMh < 0 ? BalanceConfig.CeilCost(def.deltaMh, cal.GetEffectiveMhMult(def.category)) : def.deltaMh;
                if (string.Equals(a.arg1, "PU-04", StringComparison.OrdinalIgnoreCase) && (s.GetStatuses(cfg) & StatusFlag.Homesick) != 0)
                {
                    dMh = cfg.Pu04HomesickMh;
                    s.homesickSuppressed = true;
                }
                int fbTheory = def.acadChoice && a.choosePractical ? 0 : def.deltaTheory;
                int fbPractice = def.acadChoice && !a.choosePractical ? 0 : def.deltaPractice;
                int fbEtiq = def.isSocial ? SocialRules.SocialCeGain(def.deltaEtiq, s.globalRumorLevel, cfg) : def.deltaEtiq;
                ActivityRules.ApplyStatsDelta(s, dPh, dMh, def.deltaLang, fbEtiq, fbTheory, fbPractice);
                if (isSo02 && resolvedNpcId > 0)
                {
                    var rel = s.FindRelation(resolvedNpcId);
                    if (rel != null && rel.affectionState >= 0)
                        SocialRules.ApplyRelationDelta(rel, SocialRules.So02Delta(rel.npcId, rel.daysSinceLastInteract, rel.guanxiScore, def.deltaGuanxi, cfg));
                }
                else if (resolvedNpcId > 0 && def.deltaGuanxi != 0)
                {
                    var rel = s.FindRelation(resolvedNpcId);
                    if (rel != null && rel.affectionState >= 0)
                    {
                        rel.guanxiScore = Math.Max(0, Math.Min(100, rel.guanxiScore + def.deltaGuanxi));
                        rel.interactedToday = true;
                        rel.daysSinceLastInteract = 0;
                        ActivityRules.UpdateAffectionState(rel);
                    }
                }
                if (string.Equals(a.arg1, "SO-02", StringComparison.OrdinalIgnoreCase) && resolvedNpcId > 0)
                {
                    s.wechatGreetedNpcIdsToday.Add(resolvedNpcId);
                }
            }
        }

        private static int PickTopKnownPeerId(SimState s)
        {
            SimNpcRelation best = null;
            foreach (var r in s.relations)
            {
                if (r.IsLecturer || r.affectionState < 0) continue;
                if (best == null || r.guanxiScore > best.guanxiScore || (r.guanxiScore == best.guanxiScore && r.npcId < best.npcId))
                    best = r;
            }
            return best != null ? best.npcId : 104;
        }

        internal static void AddOrRenewPromise(SimState s, int npcId, BalanceConfig cfg)
        {
            int nextId = 1;
            foreach (var p in s.promises)
            {
                if (p.promiseId >= nextId) nextId = p.promiseId + 1;
                if (p.npcId == npcId && p.status == 0)
                {
                    p.deadlineDay = s.day + cfg.PromiseWindowDays;
                    return;
                }
            }
            s.promises.Add(new SimPromise
            {
                promiseId = nextId,
                npcId = npcId,
                createdDay = s.day,
                deadlineDay = s.day + cfg.PromiseWindowDays,
                status = 0
            });
        }
    }
}
