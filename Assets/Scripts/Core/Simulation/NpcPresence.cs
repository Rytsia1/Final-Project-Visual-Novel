using System;
using System.Collections.Generic;

namespace Tokimemo.Simulation
{
    public struct NpcAbsenceRange
    {
        public int npcId;
        public int dayFrom;
        public int dayTo;
        public string state;

        public bool Contains(int day) => day >= dayFrom && day <= dayTo;
    }

    /// <summary>
    /// Tabel kehadiran NPC deterministik berbasis tbl_npc_presence (ev145x_libur_nasional.md Bagian 0.1).
    /// Murni C# tanpa ketergantungan UnityEngine/SQLite agar dipakai bersama oleh runtime,
    /// SimConditionEvaluator, ActivityRules, SocialManager, UI, dan HeadlessSimulationRunner.
    /// </summary>
    public static class NpcPresence
    {
        private static readonly List<NpcAbsenceRange> DefaultRanges = new List<NpcAbsenceRange>
        {
            new NpcAbsenceRange { npcId = 103, dayFrom = 18, dayTo = 24, state = "AWAY" }, // Yang Mei pulang kampung
            new NpcAbsenceRange { npcId = 102, dayFrom = 18, dayTo = 21, state = "AWAY" }  // Li Haoran pulang kampung (kembali Hari 22)
        };

        private static List<NpcAbsenceRange> _overrideRanges;

        public static void SetOverride(IEnumerable<NpcAbsenceRange> ranges)
        {
            if (ranges == null)
            {
                _overrideRanges = null;
                return;
            }
            var list = new List<NpcAbsenceRange>();
            foreach (var r in ranges)
            {
                list.Add(r);
            }
            _overrideRanges = list;
        }

        public static void ResetToDefault()
        {
            _overrideRanges = null;
        }

        public static string GetPresenceState(int npcId, int day, IEnumerable<NpcAbsenceRange> customRanges = null)
        {
            if (npcId <= 0 || day <= 0) return "PRESENT";

            IEnumerable<NpcAbsenceRange> source = customRanges ?? _overrideRanges ?? DefaultRanges;
            foreach (var r in source)
            {
                if (r.npcId == npcId && r.Contains(day) && !string.IsNullOrEmpty(r.state))
                {
                    return r.state.Trim().ToUpperInvariant();
                }
            }
            return "PRESENT";
        }

        public static bool IsAway(int npcId, int day, IEnumerable<NpcAbsenceRange> customRanges = null)
        {
            return string.Equals(GetPresenceState(npcId, day, customRanges), "AWAY", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsPresent(int npcId, int day, IEnumerable<NpcAbsenceRange> customRanges = null)
        {
            return !IsAway(npcId, day, customRanges);
        }
    }
}
