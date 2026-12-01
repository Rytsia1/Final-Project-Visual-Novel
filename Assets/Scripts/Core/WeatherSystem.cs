using System;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

/// <summary>
/// Sistem cuaca harian deterministik berbasis tabel tbl_weather_calendar (Fase 7c).
/// Proporsi tetap 60 hari: 36 Cerah (60%), 15 Berawan (25%), 9 HujanBadai (15%).
/// </summary>
public static class WeatherSystem
{
    private static Dictionary<int, WeatherState> _cachedCalendar;

    private static readonly HashSet<int> DefaultStormDays = new HashSet<int>
    {
        12, 19, 23, 33, 38, 44, 49, 53, 57
    };

    private static readonly HashSet<int> DefaultCloudyDays = new HashSet<int>
    {
        3, 6, 9, 14, 17, 21, 26, 28, 31, 35, 40, 42, 47, 51, 55
    };

    public static void InvalidateCache()
    {
        _cachedCalendar = null;
    }

    /// <summary>
    /// Membangun peta kalender default 60 hari murni C# (identik dengan weather_calendar_v1.sql).
    /// </summary>
    public static Dictionary<int, WeatherState> CreateDefaultCalendar()
    {
        var map = new Dictionary<int, WeatherState>(60);
        for (int day = 1; day <= 60; day++)
        {
            if (DefaultStormDays.Contains(day)) map[day] = WeatherState.HujanBadai;
            else if (DefaultCloudyDays.Contains(day)) map[day] = WeatherState.Berawan;
            else map[day] = WeatherState.Cerah;
        }
        return map;
    }

    /// <summary>
    /// Membaca cuaca deterministik untuk hari tertentu dari tbl_weather_calendar (dengan cache).
    /// Hari di luar tabel -> Cerah + warning.
    /// </summary>
    public static WeatherState GetWeatherForDay(int day)
    {
        var calendar = GetOrLoadCalendar();
        return GetWeatherForDay(day, calendar);
    }

    /// <summary>
    /// Evaluasi murni C# tanpa dependensi SQLite/MonoBehaviour (untuk EditMode test & simulator).
    /// </summary>
    public static WeatherState GetWeatherForDay(
        int day,
        IReadOnlyDictionary<int, WeatherState> calendar,
        Action<string> warnLogger = null)
    {
        if (calendar != null && calendar.TryGetValue(day, out WeatherState state))
        {
            return state;
        }

        string msg = $"<color=orange>[WeatherSystem Warning]</color> Hari {day} tidak ditemukan di tbl_weather_calendar; memakai fallback Cerah.";
        if (warnLogger != null) warnLogger(msg);
        else Debug.LogWarning(msg);
        return WeatherState.Cerah;
    }

    private static Dictionary<int, WeatherState> GetOrLoadCalendar()
    {
        if (_cachedCalendar != null && _cachedCalendar.Count > 0)
        {
            return _cachedCalendar;
        }

        var loaded = new Dictionary<int, WeatherState>();
        if (DatabaseManager.Instance != null)
        {
            try
            {
                DataTable dt = DatabaseManager.Instance.ExecuteQuery("SELECT day, weather FROM tbl_weather_calendar ORDER BY day ASC;");
                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["day"] == DBNull.Value || row["weather"] == DBNull.Value) continue;
                        int d = Convert.ToInt32(row["day"]);
                        string wStr = row["weather"].ToString().Trim();
                        if (Enum.TryParse(wStr, true, out WeatherState w))
                        {
                            loaded[d] = w;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"<color=orange>[WeatherSystem]</color> Gagal membaca tbl_weather_calendar ({ex.Message}); memakai kalender default 60 hari.");
            }
        }

        if (loaded.Count == 0)
        {
            loaded = CreateDefaultCalendar();
        }

        _cachedCalendar = loaded;
        return _cachedCalendar;
    }

    [Obsolete("Gunakan WeatherSystem.GetWeatherForDay(int day) berbasis tbl_weather_calendar (deterministik).")]
    public static WeatherState RollDailyWeather()
    {
        int day = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
        return GetWeatherForDay(day);
    }
}
