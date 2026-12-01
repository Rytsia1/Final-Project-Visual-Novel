using System;
using System.Collections.Generic;

namespace Tokimemo.Simulation
{
    /// <summary>
    /// Kalender hari kerja/libur nasional/masuk pengganti (调休) deterministik 60 hari
    /// berbasis tbl_calendar_days (ev144x_tiaoxiu.md Bagian 0).
    /// Murni C# tanpa ketergantungan UnityEngine/SQLite agar dipakai bersama oleh GameManager,
    /// SimState, ActivityRules, EventManager, dan HeadlessSimulationRunner.
    /// </summary>
    public static class CalendarDays
    {
        public const int TotalSeededDays = 60;

        // Libur nasional pada hari yang normalnya Senin-Jumat (Hari 12 = Zhongqiu 25 Sep;
        // Hari 18, 19, 22, 23, 24 = Libur Hari Nasional 1-7 Okt [20 & 21 sudah Sabtu-Minggu]).
        private static readonly HashSet<int> NationalHolidayDays = new HashSet<int>
        {
            12, 18, 19, 20, 21, 22, 23, 24
        };

        // Hari masuk pengganti (调休) di akhir pekan: Hari 7 (Minggu 20 Sep) & Hari 27 (Sabtu 10 Okt).
        private static readonly HashSet<int> MakeupWorkdays = new HashSet<int>
        {
            7, 27
        };

        private static Dictionary<int, bool> _overrideWorkdays;

        public static Dictionary<int, bool> CreateDefaultCalendar()
        {
            var map = new Dictionary<int, bool>(TotalSeededDays);
            for (int day = 1; day <= TotalSeededDays; day++)
            {
                map[day] = ComputeDefaultIsWorkday(day);
            }
            return map;
        }

        public static void SetCalendarOverride(IReadOnlyDictionary<int, bool> calendarMap)
        {
            if (calendarMap == null || calendarMap.Count == 0)
            {
                _overrideWorkdays = null;
                return;
            }
            var copy = new Dictionary<int, bool>(calendarMap.Count);
            foreach (var kv in calendarMap)
            {
                copy[kv.Key] = kv.Value;
            }
            _overrideWorkdays = copy;
        }

        public static void ResetToDefault()
        {
            _overrideWorkdays = null;
        }

        public static bool IsWorkday(
            int day,
            IReadOnlyDictionary<int, bool> calendar = null,
            Action<string> warnLogger = null)
        {
            if (calendar != null && calendar.TryGetValue(day, out bool customVal))
            {
                return customVal;
            }

            if (_overrideWorkdays != null && _overrideWorkdays.TryGetValue(day, out bool overrideVal))
            {
                return overrideVal;
            }

            if (day >= 1 && day <= TotalSeededDays)
            {
                return ComputeDefaultIsWorkday(day);
            }

            warnLogger?.Invoke($"[CalendarDays] Hari {day} di luar tbl_calendar_days (1..{TotalSeededDays}); memakai fallback siklus 7 hari.");
            int dow = ((day - 1) % 7 + 7) % 7;
            return dow < 5;
        }

        public static int CountWorkdays(int startDay = 1, int endDay = TotalSeededDays, IReadOnlyDictionary<int, bool> calendar = null)
        {
            int count = 0;
            for (int d = startDay; d <= endDay; d++)
            {
                if (IsWorkday(d, calendar)) count++;
            }
            return count;
        }

        private static bool ComputeDefaultIsWorkday(int day)
        {
            if (MakeupWorkdays.Contains(day)) return true;
            if (NationalHolidayDays.Contains(day)) return false;
            int dow = ((day - 1) % 7 + 7) % 7;
            return dow < 5;
        }
    }
}
