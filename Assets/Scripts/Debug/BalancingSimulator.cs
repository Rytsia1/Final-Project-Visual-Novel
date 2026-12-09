using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Tokimemo.Simulation;

public enum PlayerArchetype
{
    PureAcademic,   // Fokus belajar, mengabaikan sosial (Menguji Ledakan Rumor & Burnout)
    PureSocial,     // Nongkrong terus, abai belajar (Menguji Probation Akademik)
    Balanced,       // Menjaga ritme belajar, sosialisasi, dan istirahat
    Penyendiri      // Seperti Balanced tanpa aktivitas sosial apa pun (Menguji Q13)
}

/// <summary>
/// Simulator balancing 60 hari di runtime — seluruh kalkulasi didelegasikan ke
/// HeadlessSimulationRunner + ActivityRules (satu sumber logika dengan gameplay, tanpa angka ganda).
/// </summary>
public class BalancingSimulator : MonoBehaviour
{
    private static BalancingSimulator _instance;
    public static BalancingSimulator Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<BalancingSimulator>();
                if (_instance == null)
                {
                    GameObject core = GameObject.Find("GAME_CORE");
                    if (core != null)
                        _instance = core.AddComponent<BalancingSimulator>();
                    else
                    {
                        GameObject go = new GameObject("[BalancingSimulator]");
                        _instance = go.AddComponent<BalancingSimulator>();
                    }
                }
            }
            return _instance;
        }
        private set => _instance = value;
    }

    [Header("Parameter Simulasi")]
    public int totalSimulationDays = 60;
    public bool isSimulating = false;

    void Awake()
    {
        Application.runInBackground = true;
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(this);
    }

    public void JalankanSimulasi(PlayerArchetype archetype, bool instant = false)
    {
        if (isSimulating)
        {
            Debug.LogWarning("[BalancingSimulator] Simulasi sedang berjalan. Tunggu hingga selesai.");
            return;
        }
        StartCoroutine(RoutineSimulasi(archetype, instant));
    }

    private IEnumerator RoutineSimulasi(PlayerArchetype archetype, bool instant = false)
    {
        isSimulating = true;
        Debug.Log($"<color=magenta>=== MEMULAI HEADLESS SIMULATION (ActivityRules): {archetype} (1 - {totalSimulationDays} HARI) ===</color>");

        SurveyArchetype mapped = MapArchetype(archetype);
        var catalog = new Dictionary<string, ActivityDefinition>(ActivityCatalog.Instance.Activities);
        var cfg = ActivityCatalog.Instance.Config;

        SimRunReport report = HeadlessSimulationRunner.Run60Days(mapped, catalog, cfg, totalSimulationDays);

        if (!instant) yield return null;

        string analyticsDir = Path.Combine(Directory.GetCurrentDirectory(), "Analytics");
        string csvPath = Path.Combine(analyticsDir, $"telemetry_survey_{mapped.ToString().ToLowerInvariant()}.csv");
        HeadlessSimulationRunner.ExportReportToCsv(report, csvPath);

        var snap41 = report.GetSnapshotForDay(41);
        int h41Gx104 = snap41.HasValue ? snap41.Value.gx104 : 0;
        bool ea1Done = report.finalFlags.TryGetValue("ea1_done", out int fEa1) && fEa1 >= 1;
        bool ea2Done = report.finalFlags.TryGetValue("ea2_done", out int fEa2) && fEa2 >= 1;
        bool ea3Done = report.finalFlags.TryGetValue("ea3_done", out int fEa3) && fEa3 >= 1;

        Debug.Log(
            $"<color=green>=== SIMULASI {mapped} SELESAI ===</color>\n" +
            $"Burnout: {report.burnoutCount} (MH:{report.burnoutFromMhCount}, PH:{report.burnoutFromPhCount}) | BrainFog: {report.brainFogDays} hari | Sakit: {report.sickCount}\n" +
            $"UTS H30: {(report.utsPassed ? "LULUS" : "GAGAL")} (AT {report.utsDay30At}/{report.utsPassTheoryThreshold}, AP {report.utsDay30Ap}/{report.utsPassPracticeThreshold})\n" +
            $"H60: LP {report.day60Lp} ({report.day60HskTier}) | AvgGX {report.day60AvgGuanxi:F1} | LN>=75: {report.day60NpcsLonelinessGe75} NPC | MaxRumor: {report.maxGlobalRumorLevel} | UR-01<=H7: {report.ur01SucceededBeforeDay7}\n" +
            $"Arc EA & Ending E1: H41 GX104={h41Gx104} (EA1:{ea1Done}, EA2:{ea2Done}, EA3:{ea3Done}) | E1 (G>=2, GX>=50): {(report.meetsEndingE1 ? "LOLOS" : "BELUM")} (All:{report.day60NpcCountGxGe50}/4, Peer:{report.day60PeerCountGxGe50}/3)\n" +
            $"CSV: {csvPath}");

        isSimulating = false;
    }

    private static SurveyArchetype MapArchetype(PlayerArchetype archetype)
    {
        switch (archetype)
        {
            case PlayerArchetype.PureAcademic: return SurveyArchetype.PureAcademic;
            case PlayerArchetype.PureSocial: return SurveyArchetype.PureSocial;
            case PlayerArchetype.Penyendiri: return SurveyArchetype.Penyendiri;
            default: return SurveyArchetype.Balanced;
        }
    }
}
