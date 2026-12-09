using System;

namespace Tokimemo.Simulation
{
    /// <summary>
    /// Aturan murni C# untuk ST-MS4: Pemeriksaan II (Event 1503, H45-H47 Pagi).
    /// Dipakai bersama oleh runtime (EventActionRunner, ActivityExecutor) dan simulator
    /// (SimEventRunner, HeadlessSimulationRunner) agar rumus target & kualifikasi blok identik.
    /// </summary>
    public static class Ms4Rules
    {
        public const int DEADLINE_DAY = 53;
        public const int XIANG_BAI_NPC_ID = 101;

        /// <summary>
        /// Menghitung target blok kerja Rencana Lengkap (ms4_ta) dan Rencana Inti (ms4_ti)
        /// sesuai rumus Lampiran B.3 st_ms4_pemeriksaan_ii.md.
        /// </summary>
        public static void ComputeTargets(
            BalanceConfig cfg,
            bool ms2HasilBuruk,
            bool ms3HasilGoyah,
            bool ms4TautanDiam,
            bool ms4KlaimBerlebih,
            bool ms4KlaimTerbukti,
            bool ms4Konsultasi,
            bool ms4HaoranCatatan,
            out int ms4Ta,
            out int ms4Ti,
            out int rPosRaw)
        {
            rPosRaw = (ms2HasilBuruk ? 1 : 0)
                    + (ms3HasilGoyah ? 1 : 0)
                    + (ms4TautanDiam ? 1 : 0)
                    + (ms4KlaimBerlebih ? 1 : 0);

            int rPos = Math.Min(2, rPosRaw);
            int trust = ms4KlaimTerbukti ? 1 : 0;
            int mit = (ms4Konsultasi ? 1 : 0) + (ms4HaoranCatatan ? 1 : 0);

            int baseA = Math.Max(1, cfg != null ? cfg.Ms4SlotPenuh : 3);
            int baseB = Math.Max(1, cfg != null ? cfg.Ms4SlotInti : 1);

            ms4Ta = Math.Max(baseA - 1, Math.Min(baseA + 2, baseA + rPos - trust - mit));
            ms4Ti = Math.Max(baseB, Math.Min(baseB + 2, baseB + rPos - trust - mit));
        }

        /// <summary>
        /// Menentukan apakah aktivitas yang baru selesai menambah ms4_tb (Lampiran B.4):
        /// - AK-02 pada blok yang TIDAK terkunci (bukan tue_thu_siang)
        /// - AK-03 dengan pilihan AP (choosePractical == true)
        /// - AK-05 (lembur lab akhir pekan)
        /// Aktivitas lain (AK-01, AK-02 terkunci, AK-03 AT, SO-*, PU-*, UR-*, IZ-*) tidak dihitung.
        /// </summary>
        public static bool IsQualifyingActivity(string activityCode, string activeLockedSlotRule, bool choosePractical)
        {
            if (string.IsNullOrWhiteSpace(activityCode)) return false;
            string code = activityCode.Trim().ToUpperInvariant();

            if (code == "AK-05") return true;
            if (code == "AK-03") return choosePractical;
            if (code == "AK-02")
            {
                return !string.Equals(activeLockedSlotRule, "tue_thu_siang", StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }
    }
}
