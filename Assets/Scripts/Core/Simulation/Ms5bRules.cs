using System;
using System.Collections.Generic;
using System.Linq;

namespace Tokimemo.Simulation
{
    /// <summary>Urutan putar ST-MS5B (H60): Adegan 1-3, empat epilog, pembuka ending, lalu E1/E2/E3 beserta judulnya.</summary>
    public static class Ms5bRules
    {
        public const int SCENES_START_NODE = 17400;
        public const int ENDING_OPENER_NODE = 17500;

        public const string FlagSelesai = "ms5b_selesai";       // Adegan 1-3 sudah diputar
        public const string FlagTtdPaspor = "ms5b_ttd_paspor";
        public const string FlagNamaTitip = "ms5b_nama_titip";  // E1 tanpa PUNYA NAMA: kertas titipan sampai

        /// <summary>PUNYA NAMA: salah satu flag ini. Harus sama dengan syarat router di st_ms5b_epilog_v1.sql.</summary>
        public static readonly string[] NameFlags =
            { "d6_nama_ucap", "d6_nama_tanya", "d6_nama_canda", "d6_nama_duatangan", "d6_nama_perbaiki", "ym3_nama_baru" };

        public static bool HasName(Func<string, bool> hasFlag) => NameFlags.Any(hasFlag);

        /// <summary>
        /// Adegan 1-3 dilewati bila sudah diputar, atau bila MS5A belum pernah terjadi (simpanan lama):
        /// kolom nama dan tanda tangan bergantung pada pilihan MS5A, sedangkan ending tetap harus tercapai.
        /// </summary>
        public static List<int> BuildSequence(Func<string, bool> hasFlag, Func<int, string, int> epilogueStart, int endingStart)
        {
            var nodes = new List<int>();
            if (hasFlag("ms5a_selesai") && !hasFlag(FlagSelesai)) nodes.Add(SCENES_START_NODE);
            foreach (int npcId in EndingRules.ArcBeatFlags.Keys) nodes.Add(epilogueStart(npcId, EndingRules.ArcStatus(npcId, hasFlag)));
            nodes.Add(ENDING_OPENER_NODE);
            nodes.Add(endingStart);
            nodes.RemoveAll(n => n <= 0);
            return nodes;
        }
    }
}
