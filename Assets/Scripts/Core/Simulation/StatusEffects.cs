using System;
using System.Collections.Generic;

namespace Tokimemo.Simulation
{
    [Flags]
    public enum StatusFlag
    {
        None = 0,
        BrainFog = 1 << 0,
        Homesick = 1 << 1,
        Sick = 1 << 2,
        Withdrawn = 1 << 3,
        Burnout = 1 << 4
    }

    /// <summary>
    /// Evaluasi status efek turunan dari PH/MH (tidak disimpan sebagai kolom terpisah).
    /// Urutan ambang mengikuti frekuensi Q7: Brain Fog -> Homesick -> Sakit -> Menarik Diri -> Burnout.
    /// </summary>
    public static class StatusEffects
    {
        public static StatusFlag Evaluate(
            int ph,
            int mh,
            bool isBurnedOut,
            BalanceConfig cfg,
            bool homesickSuppressed = false,
            bool sickForcedExtraDay = false)
        {
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();

            StatusFlag flags = StatusFlag.None;

            if (mh < cfg.BrainFogMhBelow)
                flags |= StatusFlag.BrainFog;

            if (!homesickSuppressed && mh < cfg.HomesickMhBelow)
                flags |= StatusFlag.Homesick;

            if (ph < cfg.SickPhBelow || sickForcedExtraDay)
                flags |= StatusFlag.Sick;

            if (mh < cfg.WithdrawnMhBelow)
                flags |= StatusFlag.Withdrawn;

            if (isBurnedOut || ph <= 0 || mh <= 0)
                flags |= StatusFlag.Burnout;

            return flags;
        }

        public static string GetHskTier(int lp, BalanceConfig cfg)
        {
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();
            if (lp >= cfg.LpTier3) return "HSK 5-6";
            if (lp >= cfg.LpTier2) return "HSK 3-4";
            if (lp >= cfg.LpTier1) return "HSK 1-2";
            return "HSK 0";
        }

        public static List<string> GetActiveNames(StatusFlag flags)
        {
            var list = new List<string>();
            if ((flags & StatusFlag.Burnout) != 0) list.Add("Burnout");
            if ((flags & StatusFlag.Sick) != 0) list.Add("Sakit");
            if ((flags & StatusFlag.Withdrawn) != 0) list.Add("Menarik Diri");
            if ((flags & StatusFlag.Homesick) != 0) list.Add("Homesick");
            if ((flags & StatusFlag.BrainFog) != 0) list.Add("Brain Fog");
            return list;
        }

        public static string FormatActiveCsv(StatusFlag flags)
        {
            var names = GetActiveNames(flags);
            return names.Count == 0 ? "Normal" : string.Join("|", names);
        }

        public static string GetTooltipDescription(StatusFlag flags, BalanceConfig cfg)
        {
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();
            if (flags == StatusFlag.None) return "Kondisi stabil. Tidak ada penalti status aktif.";

            var lines = new List<string>();
            if ((flags & StatusFlag.BrainFog) != 0)
                lines.Add($"Brain Fog (MH < {cfg.BrainFogMhBelow}): Semua gain positif LP/CE/AT/AP/Guanxi x{cfg.BrainFogGainMult:0.##}.");
            if ((flags & StatusFlag.Homesick) != 0)
                lines.Add($"Homesick (MH < {cfg.HomesickMhBelow}): Gain MH aktivitas sosial x{cfg.HomesickSocialMhMult:0.##}. Video Call Keluarga (PU-04) memberi bonus +{cfg.Pu04HomesickMh} MH.");
            if ((flags & StatusFlag.Sick) != 0)
                lines.Add($"Sakit (PH < {cfg.SickPhBelow}): Pagi hari kerja kelas wajib diganti pilihan izin (IZ-01/02/03). Berobat ke Klinik (UR-04) terbuka.");
            if ((flags & StatusFlag.Withdrawn) != 0)
                lines.Add($"Menarik Diri (MH < {cfg.WithdrawnMhBelow}): Aktivitas Sosial terkunci kecuali Sapa Tongxin (SO-02). Loneliness semua NPC +{cfg.WithdrawnExtraLoneliness}/hari.");
            if ((flags & StatusFlag.Burnout) != 0)
                lines.Add("Burnout (PH/MH = 0): Seluruh aktivitas terkunci; wajib tidur untuk pemulihan darurat.");

            return string.Join("\n", lines);
        }
    }
}
