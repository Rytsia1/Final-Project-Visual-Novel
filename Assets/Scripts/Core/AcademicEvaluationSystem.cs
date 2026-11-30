using UnityEngine;

/// <summary>
/// Menghitung & menerapkan hasil Evaluasi Tengah Semester (Hari ke-30): membandingkan
/// parameter akademik Devano terhadap ambang kelulusan (GameManager.PASS_THEORETICAL /
/// PASS_PRACTICAL), lalu menerapkan reward/penalti terkait (stat, guanxi, rumor, telemetry).
/// Diekstraksi dari GameManager.EksekusiEvaluasiTengahSemester(): GameManager tetap yang
/// memutuskan alur dialog berikutnya (node 5001/5002/5003); kelas ini hanya menjawab
/// "bagaimana hasil evaluasi akademik dihitung".
/// </summary>
public static class AcademicEvaluationSystem
{
    /// <summary>
    /// Mengevaluasi & menerapkan hasil UTS. Mengembalikan null jika evaluasi tidak dapat
    /// dijalankan (PlayerStats.Instance tidak tersedia) — caller harus membatalkan alur
    /// dialog/DB berikutnya pada kasus ini, persis seperti perilaku sebelum refaktor.
    /// </summary>
    public static bool? EvaluateMidterm()
    {
        if (PlayerStats.Instance == null)
        {
            Debug.LogError("[Midterm] PlayerStats.Instance null — evaluasi dibatalkan.");
            return null;
        }

        var cfg = ActivityCatalog.Instance != null
            ? ActivityCatalog.Instance.Config
            : Tokimemo.Simulation.BalanceConfig.CreateDefaults();

        // 1. Terapkan beban ujian AK-06 (terkena modifier kalender periode UTS)
        int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 30;
        var ak06 = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Get("AK-06") : null;
        var cal = Tokimemo.Simulation.CalendarModifiers.For(curDay, cfg);
        int examPh = Tokimemo.Simulation.BalanceConfig.CeilCost(ak06 != null ? ak06.deltaPh : -15, cal.phAllMult);
        int examMh = Tokimemo.Simulation.BalanceConfig.CeilCost(ak06 != null ? ak06.deltaMh : -20, cal.GetEffectiveMhMult("Akademik"));

        // 2. Q13 Ketinggalan info tugas/lab (loneliness >= 75): AT & AP -3 per rekan sekelas di ambang ini
        int missInfoPeers = SocialManager.Instance != null ? SocialManager.Instance.CountPeersMissingInfo() : 0;
        int missInfoPenalty = missInfoPeers * cfg.LnMissInfoAcadPenalty; // bernilai negatif (-3 * count)

        if (examPh != 0 || examMh != 0 || missInfoPenalty != 0)
        {
            Debug.Log($"<color=orange>[UTS Biaya & Q13]</color> Beban AK-06: PH {examPh}, MH {examMh} | Ketinggalan info ({missInfoPeers} rekan >= {cfg.LnMissInfo}): AT {missInfoPenalty}, AP {missInfoPenalty}.");
            PlayerStats.Instance.ModifyStats(
                dMental: examMh,
                dPhysical: examPh,
                dTheoretical: missInfoPenalty,
                dPractical: missInfoPenalty
            );
        }

        int passTheory = GameManager.PassTheoretical;
        int passPractice = GameManager.PassPractical;
        int teori = PlayerStats.Instance.academicTheoretical;
        int praktis = PlayerStats.Instance.academicPractical;
        bool lulus = (teori >= passTheory) && (praktis >= passPractice);

        Debug.Log($"<color=cyan>[MIDTERM EVAL]</color> Hari {curDay} — Teori: {teori}/{passTheory}, Praktis: {praktis}/{passPractice} → {(lulus ? "<color=green>LULUS</color>" : "<color=red>PROBATION</color>")}");

        if (TelemetryLogger.Instance != null)
        {
            string detail = lulus
                ? $"MIDTERM LULUS — Teori:{teori}/{passTheory}, Praktis:{praktis}/{passPractice}, MissInfoPeers:{missInfoPeers}"
                : $"MIDTERM PROBATION — Teori:{teori}/{passTheory}, Praktis:{praktis}/{passPractice}, MissInfoPeers:{missInfoPeers}";
            TelemetryLogger.Instance.RecordEvent("MIDTERM_EVALUATION", detail);
        }

        // Terapkan reward / penalti langsung sebelum dialog
        if (lulus)
        {
            // Reward: Guanxi naik (diwakili MH+15 karena rasa percaya diri) + kepercayaan dosen
            PlayerStats.Instance.ModifyStats(
                dLanguage: 0, dEtiquette: 0,
                dMental: 15, dPhysical: 0,
                dTheoretical: 0, dPractical: 0
            );
            if (SocialManager.Instance != null)
                SocialManager.Instance.TambahGuanxi(npcId: 101, penambahanGuanxi: 20, reduksiLoneliness: 10);
        }
        else
        {
            // Penalti: Academic Probation — MH turun, rumor bertambah, guanxi dosen turun
            PlayerStats.Instance.ModifyStats(
                dLanguage: 0, dEtiquette: 0,
                dMental: -25, dPhysical: 0,
                dTheoretical: 0, dPractical: 0
            );
            if (SocialManager.Instance != null)
            {
                SocialManager.Instance.TambahGuanxi(npcId: 101, penambahanGuanxi: -20, reduksiLoneliness: 0);
                SocialManager.Instance.TambahRumor(20);
            }
        }

        return lulus;
    }

    /// <summary>
    /// Evaluasi Kuis/Ujian Mingguan Hari 7 (Vertical Slice).
    /// Memeriksa akumulasi stat academic_theoretical dan academic_practical.
    /// Jika lulus: Mental Health +15.
    /// Jika gagal: pemicu status Academic Warning.
    /// </summary>
    public static bool EvaluateWeeklyExam(int minTheory = 35, int minPractice = 45)
    {
        if (PlayerStats.Instance == null)
        {
            Debug.LogWarning("[WeeklyExam] PlayerStats.Instance null — fallback default lulus.");
            return true;
        }

        int teori = PlayerStats.Instance.academicTheoretical;
        int praktis = PlayerStats.Instance.academicPractical;
        bool lulus = (teori >= minTheory) && (praktis >= minPractice);

        Debug.Log($"<color=cyan>[WEEKLY EXAM EVAL]</color> Hari 7 — Teori: {teori}/{minTheory}, Praktis: {praktis}/{minPractice} → {(lulus ? "<color=green>LULUS</color>" : "<color=red>ACADEMIC WARNING</color>")}");

        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.RecordCriticalEvent("WEEKLY_EXAM", 
                $"Review Mingguan Hari 7: {(lulus ? "LULUS" : "GAGAL (WARNING)")} — Teori:{teori}/{minTheory}, Praktik:{praktis}/{minPractice}");
        }

        if (lulus)
        {
            PlayerStats.Instance.ModifyStats(
                dLanguage: 0, dEtiquette: 0,
                dMental: 15, dPhysical: 0,
                dTheoretical: 0, dPractical: 0
            );
            if (FlagManager.Instance != null)
            {
                FlagManager.Instance.SetFlag("academic_warning", 0, "Lulus evaluasi mingguan");
                FlagManager.Instance.SetFlag("weekly_exam_passed", 1, "Hasil evaluasi mingguan");
            }
        }
        else
        {
            PlayerStats.Instance.ModifyStats(
                dLanguage: 0, dEtiquette: 0,
                dMental: -15, dPhysical: 0,
                dTheoretical: 0, dPractical: 0
            );
            if (FlagManager.Instance != null)
            {
                FlagManager.Instance.SetFlag("academic_warning", 1, "Peringatan akademik minggu 1");
                FlagManager.Instance.SetFlag("weekly_exam_passed", 0, "Hasil evaluasi mingguan");
            }
            if (SocialManager.Instance != null)
            {
                SocialManager.Instance.ModifyGuanxi(101, -5);
            }
        }

        return lulus;
    }
}
