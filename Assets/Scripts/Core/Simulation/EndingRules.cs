using System;
using System.Collections.Generic;

namespace Tokimemo.Simulation
{
    public struct EndingInputs
    {
        public int g;            // jumlah NPC dikenal dengan Guanxi >= ending_g_min_guanxi
        public int j;            // janji ditepati - janji diingkari
        public int r;            // global_rumor_level
        public bool rumorExploded; // ledakan rumor pernah terjadi (flag rumor_exploded), walau levelnya sudah turun lagi
        public bool uasPassed;   // AK-06 akhir: AT >= uas_pass_theory && AP >= uas_pass_practice (dihitung awal Hari 60)
    }

    /// <summary>
    /// Pemilihan ending Tabel 3.11 (E1/E2/E3) dan status arc per NPC untuk epilog (Opsi A).
    /// Dipakai bersama oleh RelationshipProgressionManager (runtime) dan HeadlessSimulationRunner.
    /// </summary>
    public static class EndingRules
    {
        public const string E1 = "END_E1";
        public const string E2 = "END_E2";
        public const string E3 = "END_E3";

        public const string ArcTuntas = "TUNTAS";
        public const string ArcSebagian = "SEBAGIAN";
        public const string ArcTerlewat = "TERLEWAT";

        /// <summary>Beat arc per NPC (flag &lt;beat&gt;_done), sesuai ST-XB/LH/YM/EA di 07_EVENT.md.</summary>
        public static readonly IReadOnlyDictionary<int, string[]> ArcBeatFlags = new Dictionary<int, string[]>
        {
            [101] = new[] { "xb1_done", "xb2_done" },
            [102] = new[] { "lh1_done", "lh2_done" },
            [103] = new[] { "ym1_done", "ym2_done", "ym3_done" },
            [104] = new[] { "ea1_done", "ea2_done", "ea3_done" }
        };

        public static string Select(EndingInputs x, BalanceConfig cfg)
        {
            if (cfg == null) cfg = BalanceConfig.CreateDefaults();
            if (x.r >= cfg.EndingE3MinRumor || x.g == 0) return E3;
            if (x.g >= cfg.EndingE1MinG && x.j >= cfg.EndingE1MinJ && x.r <= cfg.EndingE1MaxRumor && !x.rumorExploded && x.uasPassed) return E1;
            return E2;
        }

        public static bool IsUasPassed(int at, int ap, BalanceConfig cfg) => at >= cfg.UasPassTheory && ap >= cfg.UasPassPractice;

        public static int CountG(IEnumerable<SimNpcRelation> relations, BalanceConfig cfg)
        {
            int g = 0;
            foreach (var r in relations)
            {
                if (r.affectionState >= 0 && r.guanxiScore >= cfg.EndingGMinGuanxi) g++;
            }
            return g;
        }

        /// <summary>J = jumlah janji ditepati (status 1) dikurangi jumlah janji diingkari (status 2).</summary>
        public static int PromiseBalance(IEnumerable<SimPromise> promises)
        {
            int j = 0;
            foreach (var p in promises)
            {
                if (p.status == 1) j++;
                else if (p.status == 2) j--;
            }
            return j;
        }

        public static string ArcStatus(int npcId, Func<string, bool> hasFlag)
        {
            if (!ArcBeatFlags.TryGetValue(npcId, out var beats) || beats.Length == 0) return ArcTerlewat;
            int done = 0;
            foreach (var b in beats) if (hasFlag(b)) done++;
            if (done == beats.Length) return ArcTuntas;
            return done > 0 ? ArcSebagian : ArcTerlewat;
        }
    }
}
