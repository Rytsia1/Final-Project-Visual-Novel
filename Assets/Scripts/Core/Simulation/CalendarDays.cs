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

        // Libur tersembunyi Zhongqiu (Hari 12) agar tidak tertukar dengan lencana HUD Hari Nasional (Hari 18-24)
        private const int ZhongqiuHolidayDay = 12;

        // Hari Libur Nasional (1-7 Okt) yang tampil dengan lencana HUD 'Libur Hari Nasional'
        private static readonly HashSet<int> NationalHolidayDays = new HashSet<int>
        {
            18, 19, 20, 21, 22, 23, 24
        };

        // Hari masuk pengganti (调休) di akhir pekan: Hari 7 (Minggu 20 Sep) & Hari 27 (Sabtu 10 Okt).
        private static readonly HashSet<int> MakeupWorkdays = new HashSet<int>
        {
            7, 27
        };

        private static Dictionary<int, bool> _overrideWorkdays;
        private static Dictionary<int, string> _overrideDayKinds;

        public static Dictionary<int, bool> CreateDefaultCalendar()
        {
            var map = new Dictionary<int, bool>(TotalSeededDays);
            for (int day = 1; day <= TotalSeededDays; day++)
            {
                map[day] = ComputeDefaultIsWorkday(day);
            }
            return map;
        }

        public static void SetCalendarOverride(IReadOnlyDictionary<int, bool> calendarMap, IReadOnlyDictionary<int, string> dayKindMap = null)
        {
            if (calendarMap == null || calendarMap.Count == 0)
            {
                _overrideWorkdays = null;
            }
            else
            {
                var copy = new Dictionary<int, bool>(calendarMap.Count);
                foreach (var kv in calendarMap)
                {
                    copy[kv.Key] = kv.Value;
                }
                _overrideWorkdays = copy;
            }

            if (dayKindMap == null || dayKindMap.Count == 0)
            {
                _overrideDayKinds = null;
            }
            else
            {
                var kindsCopy = new Dictionary<int, string>(dayKindMap.Count);
                foreach (var kv in dayKindMap)
                {
                    kindsCopy[kv.Key] = kv.Value ?? "normal";
                }
                _overrideDayKinds = kindsCopy;
            }
        }

        public static void ResetToDefault()
        {
            _overrideWorkdays = null;
            _overrideDayKinds = null;
        }

        public static string GetDayKind(int day)
        {
            if (_overrideDayKinds != null && _overrideDayKinds.TryGetValue(day, out string kind) && !string.IsNullOrEmpty(kind))
            {
                return kind;
            }
            if (MakeupWorkdays.Contains(day)) return "masuk_pengganti";
            if (NationalHolidayDays.Contains(day)) return "libur_nasional";
            if (day == ZhongqiuHolidayDay) return "libur_zhongqiu";
            return "normal";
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
            if (day == ZhongqiuHolidayDay || NationalHolidayDays.Contains(day)) return false;
            int dow = ((day - 1) % 7 + 7) % 7;
            return dow < 5;
        }
    }
}
