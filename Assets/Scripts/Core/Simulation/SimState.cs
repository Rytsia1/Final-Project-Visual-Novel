using System;
using System.Collections.Generic;

namespace Tokimemo.Simulation
{
    public enum SimTimeBlock
    {
        Pagi = 0,
        Siang = 1,
        Malam = 2
    }

    [Serializable]
    public class SimNpcRelation
    {
        public int npcId;
        public string npcName;
        public int baseDecayRate = 5;
        public int guanxiScore = 20;
        public int lonelinessMeter = 0;
        public int rumorContribution = 0;
        public int daysSinceLastInteract = 0;
        public bool interactedToday = false;           // tatap muka hari ini
        public int indirectContactToday = 0;           // IndirectContact.None / Lecture / So02
        public int affectionState = 0;

        public bool IsLecturer => npcId == 101;
        public bool IsPeer => npcId != 101;

        public SimNpcRelation Clone()
        {
            return (SimNpcRelation)MemberwiseClone();
        }
    }

    [Serializable]
    public class SimPromise
    {
        public int promiseId;
        public int npcId;
        public int createdDay;
        public int deadlineDay;
        public int status; // 0 = aktif, 1 = ditepati, 2 = diingkari

        public SimPromise Clone() => (SimPromise)MemberwiseClone();
    }

    /// <summary>
    /// Snapshot seluruh state simulasi yang dipakai bersama oleh gameplay runtime dan simulator headless.
    /// </summary>
    public class SimState
    {
        public static readonly string[] AllLocalApps = { "Tongxin Pay", "Huipay", "Xiaoshi", "Peta Dituyun" };

        public int day = 1;
        public SimTimeBlock timeBlock = SimTimeBlock.Pagi;

        public int ph = 100;
        public int mh = 70;
        public int lp = 5;
        public int ce = 10;
        public int at = 20;
        public int ap = 20;
        public int appLiteracy = 0;
        public bool isBurnedOut = false;

        // Flag status sementara
        public bool homesickSuppressed = false;
        public int sickExtraDaysRemaining = 0;

        // Inventori & progres
        public int snackStock = 5;
        public HashSet<string> appsLearned = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public HashSet<int> wechatGreetedNpcIdsToday = new HashSet<int>();
        public Dictionary<string, int> quickActionCountToday = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        public bool ur01Completed = false;
        public int ur01LastLatePenaltyDay = 0;
        public int cardDueDay = 0;
        public bool cardCollected = false;
        public bool ms4ProjectPromiseActive = false;
        public bool ms5WrittenPromiseActive = false;
        public bool forcedUr01Pending = false;
        public string forcedActivityCode = null;
        public int forcedNextBlockNpcId = 0;
        public int forcedActivityCancelNodeId = 0;
        public int deferredDialogueNodeId = 0;
        public HashSet<string> activeHudBadges = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        public int globalRumorLevel = 0;
        public bool rumorLevel3ExplodedOnce = false;   // flag rumor_exploded: ledakan hanya sekali per permainan
        public int socialLockUntilDay = 0;             // setelah ledakan: aktivitas sosial SO-01..SO-09 terkunci s.d. hari ini

        public List<SimNpcRelation> relations = new List<SimNpcRelation>();
        public List<SimPromise> promises = new List<SimPromise>();

        // 0 = Senin ... 4 = Jumat, 5 = Sabtu, 6 = Minggu
        public int DayOfWeekIndex => ((day - 1) % 7 + 7) % 7;
        public bool IsWorkday => CalendarDays.IsWorkday(day);
        public bool IsTuesdayOrThursday => DayOfWeekIndex == 1 || DayOfWeekIndex == 3;
        public string BlockName => timeBlock.ToString();

        public StatusFlag GetStatuses(BalanceConfig cfg)
        {
            return StatusEffects.Evaluate(ph, mh, isBurnedOut, cfg, homesickSuppressed, sickExtraDaysRemaining > 0);
        }

        public SimNpcRelation FindRelation(int npcId)
        {
            for (int i = 0; i < relations.Count; i++)
            {
                if (relations[i].npcId == npcId) return relations[i];
            }
            return null;
        }

        public bool HasInteractedTodayWithAnyone()
        {
            for (int i = 0; i < relations.Count; i++)
            {
                if (relations[i].affectionState >= 0 && relations[i].interactedToday) return true;
            }
            return false;
        }

        public bool HasLearnedApp(string appName)
        {
            if (appsLearned == null || appsLearned.Count == 0 || string.IsNullOrWhiteSpace(appName))
                return false;
            string canonical = SimConditionData.NormalizeAppName(appName);
            if (appsLearned.Contains(canonical) || appsLearned.Contains(appName.Trim()))
                return true;
            foreach (string learned in appsLearned)
            {
                if (string.Equals(SimConditionData.NormalizeAppName(learned), canonical, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        public string GetNextUnlearnedApp()
        {
            for (int i = 0; i < AllLocalApps.Length; i++)
            {
                if (!HasLearnedApp(AllLocalApps[i])) return AllLocalApps[i];
            }
            return null;
        }

        public List<string> GetUnlearnedApps()
        {
            var result = new List<string>();
            for (int i = 0; i < AllLocalApps.Length; i++)
            {
                if (!HasLearnedApp(AllLocalApps[i])) result.Add(AllLocalApps[i]);
            }
            return result;
        }

        public void ResetDailyTracking()
        {
            wechatGreetedNpcIdsToday.Clear();
            quickActionCountToday.Clear();
        }

        public static SimState CreateNewGame(BalanceConfig cfg)
        {
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();
            var state = new SimState
            {
                day = 1,
                timeBlock = SimTimeBlock.Pagi,
                ph = cfg.StartPh,
                mh = cfg.StartMh,
                lp = cfg.StartLp,
                ce = cfg.StartCe,
                at = cfg.StartAt,
                ap = cfg.StartAp,
                appLiteracy = 0,
                snackStock = cfg.StartSnackStock,
                isBurnedOut = false,
                globalRumorLevel = 0
            };

            state.relations.Add(new SimNpcRelation { npcId = 101, npcName = "Xiang Bai", baseDecayRate = 2, guanxiScore = 15, affectionState = 1 });
            // Li Haoran belum dikenal sebelum Event 1130 (Hari 8+ setelah AK-01 — 07_EVENT.md K8)
            state.relations.Add(new SimNpcRelation { npcId = 102, npcName = "Li Haoran", baseDecayRate = 5, guanxiScore = 10, affectionState = -1 });
            // Yang Mei belum dikenal sebelum Hari 4 (08 P3.2 & naskah day4_dua_wajah_v2.md)
            state.relations.Add(new SimNpcRelation { npcId = 103, npcName = "Yang Mei", baseDecayRate = 5, guanxiScore = 10, affectionState = -1 });
            state.relations.Add(new SimNpcRelation { npcId = 104, npcName = "Edelweiss", baseDecayRate = 3, guanxiScore = 20, affectionState = 0 });

            return state;
        }

        public SimState Clone()
        {
            var copy = new SimState
            {
                day = day,
                timeBlock = timeBlock,
                ph = ph,
                mh = mh,
                lp = lp,
                ce = ce,
                at = at,
                ap = ap,
                appLiteracy = appLiteracy,
                isBurnedOut = isBurnedOut,
                homesickSuppressed = homesickSuppressed,
                sickExtraDaysRemaining = sickExtraDaysRemaining,
                snackStock = snackStock,
                appsLearned = new HashSet<string>(appsLearned, StringComparer.OrdinalIgnoreCase),
                wechatGreetedNpcIdsToday = new HashSet<int>(wechatGreetedNpcIdsToday),
                quickActionCountToday = new Dictionary<string, int>(quickActionCountToday, StringComparer.OrdinalIgnoreCase),
                ur01Completed = ur01Completed,
                ur01LastLatePenaltyDay = ur01LastLatePenaltyDay,
                cardDueDay = cardDueDay,
                cardCollected = cardCollected,
                forcedUr01Pending = forcedUr01Pending,
                forcedActivityCode = forcedActivityCode,
                forcedNextBlockNpcId = forcedNextBlockNpcId,
                forcedActivityCancelNodeId = forcedActivityCancelNodeId,
                deferredDialogueNodeId = deferredDialogueNodeId,
                activeHudBadges = new HashSet<string>(activeHudBadges, StringComparer.OrdinalIgnoreCase),
                globalRumorLevel = globalRumorLevel,
                rumorLevel3ExplodedOnce = rumorLevel3ExplodedOnce,
                socialLockUntilDay = socialLockUntilDay
            };

            foreach (var r in relations) copy.relations.Add(r.Clone());
            foreach (var p in promises) copy.promises.Add(p.Clone());
            return copy;
        }
    }
}
