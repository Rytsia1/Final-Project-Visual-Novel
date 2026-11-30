using UnityEngine;
using Tokimemo.Simulation;

/// <summary>
/// Menghitung & menerapkan pemulihan malam hari Devano dari BalanceConfig:
/// - Pemulihan darurat jika Burnout (burnout_recover_ph/mh + penalti CE/AT),
/// - Pemulihan tidur awal jika PU-01 (rest_recover_ph/mh),
/// - Pemulihan begadang jika blok Malam dipakai aktivitas lain (late_recover_ph/mh).
/// </summary>
public static class BurnoutSystem
{
    public static void ApplyOvernightRecovery(bool sleptEarly = true)
    {
        if (PlayerStats.Instance == null) return;

        BalanceConfig cfg = ActivityCatalog.Instance != null
            ? ActivityCatalog.Instance.Config
            : BalanceConfig.CreateDefaults();

        if (PlayerStats.Instance.isBurnedOut)
        {
            PlayerStats.Instance.isBurnedOut = false;

            PlayerStats.Instance.ModifyStats(
                dLanguage: 0,
                dEtiquette: cfg.BurnoutPenaltyCe,
                dMental: cfg.BurnoutRecoverMh,
                dPhysical: cfg.BurnoutRecoverPh,
                dTheoretical: cfg.BurnoutPenaltyAt,
                dPractical: 0
            );

            Debug.Log($"<color=green>[Recovery Burnout]</color> Devano pulih dari Burnout (PH +{cfg.BurnoutRecoverPh}, MH +{cfg.BurnoutRecoverMh}, CE {cfg.BurnoutPenaltyCe}, AT {cfg.BurnoutPenaltyAt}).");
        }
        else if (sleptEarly)
        {
            PlayerStats.Instance.ModifyStats(
                dLanguage: 0,
                dEtiquette: 0,
                dMental: cfg.RestRecoverMh,
                dPhysical: cfg.RestRecoverPh,
                dTheoretical: 0,
                dPractical: 0
            );
            Debug.Log($"<color=green>[Tidur Awal]</color> Pemulihan penuh (PH +{cfg.RestRecoverPh}, MH +{cfg.RestRecoverMh}).");
        }
        else
        {
            PlayerStats.Instance.ModifyStats(
                dLanguage: 0,
                dEtiquette: 0,
                dMental: cfg.LateRecoverMh,
                dPhysical: cfg.LateRecoverPh,
                dTheoretical: 0,
                dPractical: 0
            );
            Debug.Log($"<color=yellow>[Begadang]</color> Pemulihan larut malam (PH +{cfg.LateRecoverPh}, MH +{cfg.LateRecoverMh}).");
        }
    }
}
