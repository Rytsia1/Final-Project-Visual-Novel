using System;
using System.Collections.Generic;

namespace Tokimemo.Simulation
{
    public struct CalendarModifierSet
    {
        public double mhAcadMult;
        public double mhAllMult;
        public double phAllMult;
        public string activePeriods;

        /// <summary>
        /// Pengali biaya MH efektif untuk kategori aktivitas tertentu.
        /// Aturan tumpang tindih: ambil pengali terbesar, jangan dikalikan berantai.
        /// </summary>
        public double GetEffectiveMhMult(string category)
        {
            bool isAkademik = string.Equals(category, "Akademik", StringComparison.OrdinalIgnoreCase);
            return isAkademik ? Math.Max(mhAllMult, mhAcadMult) : mhAllMult;
        }
    }

    /// <summary>
    /// Modifier biaya berbasis jendela kalender 60 hari (Q6).
    /// </summary>
    public static class CalendarModifiers
    {
        public static CalendarModifierSet For(int day, BalanceConfig cfg)
        {
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();

            double mhAcad = 1.0;
            double mhAll = 1.0;
            double phAll = 1.0;
            var labels = new List<string>();

            if (day >= cfg.CalArrivalStart && day <= cfg.CalArrivalEnd)
            {
                mhAll = Math.Max(mhAll, cfg.CalArrivalMult);
                labels.Add($"Awal Kedatangan (MH semua x{cfg.CalArrivalMult:0.##})");
            }

            if (day >= cfg.CalUtsStart && day <= cfg.CalUtsEnd)
            {
                mhAcad = Math.Max(mhAcad, cfg.CalUtsMult);
                labels.Add($"Periode UTS (MH Akademik x{cfg.CalUtsMult:0.##})");
            }

            if (day >= cfg.CalWinterStart && day <= cfg.CalWinterEnd)
            {
                phAll = Math.Max(phAll, cfg.CalWinterMult);
                labels.Add($"Musim Dingin (PH semua x{cfg.CalWinterMult:0.##})");
            }

            if (day >= cfg.CalUasStart && day <= cfg.CalUasEnd)
            {
                mhAcad = Math.Max(mhAcad, cfg.CalUasMult);
                labels.Add($"Periode UAS (MH Akademik x{cfg.CalUasMult:0.##})");
            }

            return new CalendarModifierSet
            {
                mhAcadMult = mhAcad,
                mhAllMult = mhAll,
                phAllMult = phAll,
                activePeriods = labels.Count == 0 ? "Normal" : string.Join(" | ", labels)
            };
        }

        /// <summary>
        /// Teks tooltip badge penanda kalender dengan angka pengali hasil hitungan config (ev14xx_sosial_kalender.md).
        /// </summary>
        public static string GetHudBadgeTooltip(string badgeCode, BalanceConfig cfg)
        {
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();
            if (string.IsNullOrWhiteSpace(badgeCode)) return string.Empty;

            switch (badgeCode.Trim().ToUpperInvariant())
            {
                case "ADAPT":
                    string adaptMult = cfg.CalArrivalMult.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
                    return $"Masa Adaptasi. Biaya Mental semua aktivitas ×{adaptMult}.";
                case "UTS":
                    string utsMult = cfg.CalUtsMult.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
                    return $"Minggu UTS. Biaya Mental aktivitas akademik ×{utsMult}.";
                case "WINTER":
                    string winterMult = cfg.CalWinterMult.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
                    return $"Musim dingin. Biaya Fisik semua aktivitas ×{winterMult}.";
                case "UAS":
                    string uasMult = cfg.CalUasMult.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
                    return $"Minggu UAS. Biaya Mental aktivitas akademik ×{uasMult}.";
                default:
                    return badgeCode;
            }
        }
    }
}
