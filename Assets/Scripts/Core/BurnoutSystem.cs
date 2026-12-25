using UnityEngine;
using Tokimemo.Simulation;

/// <summary>
/// Menghitung & menerapkan pemulihan malam hari Devano dari BalanceConfig:
/// - Pemulihan darurat jika Burnout (burnout_recover_ph/mh + penalti CE/AT),
/// - Pemulihan tidur awal jika PU-01 (rest_recover_ph/mh),
/// - Pemulihan begadang jika blok Malam dipakai aktivitas lain (late_recover_ph/mh).
/// Kedua pemulihan tidur berhenti di sleep_recover_cap (ActivityRules.SleepGain).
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
        else
        {
            int ph = ActivityRules.SleepGain(PlayerStats.Instance.physicalHealth, sleptEarly ? cfg.RestRecoverPh : cfg.LateRecoverPh, cfg);
            int mh = ActivityRules.SleepGain(PlayerStats.Instance.mentalHealth, sleptEarly ? cfg.RestRecoverMh : cfg.LateRecoverMh, cfg);
            PlayerStats.Instance.ModifyStats(dMental: mh, dPhysical: ph);
            Debug.Log($"{(sleptEarly ? "<color=green>[Tidur Awal]" : "<color=yellow>[Begadang]")}</color> Pemulihan tidur (PH +{ph}, MH +{mh}).");
        }
    }
}
