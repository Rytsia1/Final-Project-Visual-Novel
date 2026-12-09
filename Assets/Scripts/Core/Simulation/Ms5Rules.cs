using System;

namespace Tokimemo.Simulation
{
    /// <summary>
    /// Aturan murni C# untuk ST-MS5A: Presentasi Akhir (Event 1522, H58 Selasa Pagi).
    /// Dipakai bersama oleh runtime (EventActionRunner, ActivityExecutor) dan simulator
    /// (SimEventRunner, HeadlessSimulationRunner) agar rumus pemulihan, slide, & hasil identik.
    /// </summary>
    public static class Ms5Rules
    {
        public const int PRESENTATION_DAY = 58;
        public const int WRITTEN_PROMISE_DEADLINE_DAY = 59;
        public const int XIANG_BAI_NPC_ID = 101;

        /// <summary>
        /// Pemulihan gangguan listrik (Lampiran B.4):
        /// 2 = cepat (ms4_cadangan_dua), 1 = lambat (ms4_catatan_perubahan tanpa cadangan dua), 0 = gagal.
        /// </summary>
        public static int ComputeRecoveryMode(bool cadanganDua, bool catatanPerubahan)
        {
            if (cadanganDua) return 2;
            if (catatanPerubahan) return 1;
            return 0;
        }

        /// <summary>
        /// Definisi "slide lengkap" pada Pilihan 5B (Lampiran A.1):
        /// (ms3_nama_lengkap || (ms3_nama_samar && ms4_nama_diperbaiki)) && !ms3_ea_tak_ditulis.
        /// </summary>
        public static bool IsSlideComplete(
            bool ms3NamaLengkap,
            bool ms3NamaSamar,
            bool ms4NamaDiperbaiki,
            bool ms3EaTakDitulis)
        {
            return (ms3NamaLengkap || (ms3NamaSamar && ms4NamaDiperbaiki)) && !ms3EaTakDitulis;
        }

        /// <summary>
        /// Apakah sumber ketiga terbuka ke laporan tahunan palsu (Adegan 3):
        /// ms4_tautan_diam && !ms4_janji_ditepati && !ms5_tautan_dibereskan.
        /// </summary>
        public static bool IsSourceThreeExposed(
            bool ms4TautanDiam,
            bool ms4JanjiDitepati,
            bool ms5TautanDibereskan)
        {
            return ms4TautanDiam && !ms4JanjiDitepati && !ms5TautanDibereskan;
        }

        /// <summary>
        /// Menghitung tingkat hasil presentasi akhir (Lampiran B.2, B.3, B.6):
        /// 2 = baik, 1 = cukup, 0 = buruk.
        /// </summary>
        public static int ComputeResultTier(
            bool atOk,
            bool apOk,
            bool ceOk,
            bool grafOk,
            bool jujurOk,
            bool mianziOk,
            bool gangguanOk,
            bool hasCapPenalty,
            bool isRencanaTunda,
            out int points)
        {
            int prep = (atOk ? 1 : 0) + (apOk ? 1 : 0) + (ceOk ? 1 : 0) + (grafOk ? 1 : 0);
            int live = (jujurOk ? 1 : 0) + (mianziOk ? 1 : 0) + (gangguanOk ? 1 : 0);
            points = prep + live;

            int tier = points >= 6 ? 2 : (points >= 3 ? 1 : 0);
            if (hasCapPenalty)
            {
                tier = Math.Min(tier, 1);
            }
            if (isRencanaTunda)
            {
                tier = Math.Max(tier - 1, 0);
            }
            return tier;
        }
    }
}
