#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Text;
using Tokimemo.Simulation;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Simulasi 60 hari untuk revisi aturan sosial 15 Des 2026 + efek rumor 22 Des 2026. Output ke <see cref="OutFolder"/>:
///  - telemetry_survey_&lt;arketipe&gt;.csv + balancing_60d_summary.txt (4 arketipe, setup BalancingTargetVerificationTests: Run60Days tanpa argumen dataset -> di Editor tetap memuat dataset default DB; format sama dengan 9 Des)
///  - telemetry_dataset_event_&lt;profil&gt;.csv + arc_gate_and_e1_audit.txt (7 profil, setup ArcGateAndEndingE1ReachabilityTests: dataset dimuat eksplisit; tabel 1-2 format 9 Des, tabel 3 baru)
///  - metrics_revisi.csv (bahan perbandingan.md)
/// Batch: Unity.exe -batchmode -quit -projectPath . -executeMethod RevisiSosialSimulationExport.Run
/// </summary>
public static class RevisiSosialSimulationExport
{
    public const string OutFolder = "Analytics/2026-12-25-pilihan-dialog";

    [MenuItem("Game Debug/Simulasi/Simulasi 60 Hari Revisi Sosial (15 Des)")]
    public static void Run()
    {
        try
        {
            RunInternal();
        }
        catch (Exception ex)
        {
            Debug.LogError("[RevisiSosialSimulationExport] " + ex);
            if (Application.isBatchMode) EditorApplication.Exit(1);
        }
    }

    private static void RunInternal()
    {
        string dbPath = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        CalendarDays.ResetToDefault();
        NpcPresence.ResetToDefault();
        var cfg = new BalanceConfig();
        var catalog = new Dictionary<string, ActivityDefinition>(StringComparer.OrdinalIgnoreCase);
        using (var conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;"))
        {
            conn.Open();
            cfg.LoadFromDataTable(Query(conn, "SELECT config_key, value FROM tbl_balance_config;"));
            foreach (DataRow row in Query(conn, "SELECT * FROM tbl_activities WHERE is_enabled = 1;").Rows)
            {
                var def = ActivityDefinition.FromDataRow(row);
                catalog[def.activityCode] = def;
            }
        }
        cfg.BindActivityCatalog(catalog);
        SimEventDatasetLoader.SyncCalendarDaysFromSqliteFile(dbPath);
        SimEventDatasetLoader.SyncNpcPresenceFromSqliteFile(dbPath);
        var dataset = SimEventDatasetLoader.LoadFromSqliteFile(dbPath);

        string outDir = Path.Combine(Directory.GetCurrentDirectory(), OutFolder);
        Directory.CreateDirectory(outDir);
        var metrics = new StringBuilder();
        metrics.AppendLine("profile,run,avg_gx_h31,avg_gx_h60,min_mh,min_ph,burnout_first_day,burnout_count,max_rumor,max_rumor_first_day," +
                           "rumor_l1_day,rumor_l2_day,rumor_l3_day,uts,lp_h60,ce_h60,at_h60,ap_h60,softlock,ea_beats,ending,g,j,r,uas,exploded,days_l1,days_l2,days_l3,ym1_day,ym2_day,ym3_day,gx103_h60,lh1_day,lh2_day,gx102_h60,xb1_day,xb2_day,gx101_h60");

        // 1. Empat arketipe, setup BalancingTargetVerificationTests (dataset default dari SimEventDatasetEditorRegistrar)
        var summary = new StringBuilder();
        summary.AppendLine("=== HASIL SIMULASI BALANCING 60 HARI (4 ARKETIPE) — PILIHAN DIALOG 25 DES 2026 ===");
        foreach (var arc in new[] { SurveyArchetype.Balanced, SurveyArchetype.PureAcademic, SurveyArchetype.PureSocial, SurveyArchetype.Penyendiri })
        {
            var r = HeadlessSimulationRunner.Run60Days(arc, catalog, cfg, 60);
            HeadlessSimulationRunner.ExportReportToCsv(r, Path.Combine(outDir, $"telemetry_survey_{arc.ToString().ToLowerInvariant()}.csv"));
            var snap41 = r.GetSnapshotForDay(41);
            summary.AppendLine(
                $"[{arc}] Burnout={r.burnoutCount} (MH:{r.burnoutFromMhCount},PH:{r.burnoutFromPhCount}) | " +
                $"BrainFog={r.brainFogDays}d (win:{r.brainFogInArrivalOrExamDays}d) | Sakit={r.sickCount} | " +
                $"UTS={(r.utsPassed ? "LULUS" : "GAGAL")} (AT:{r.utsDay30At}/{r.utsPassTheoryThreshold}, AP:{r.utsDay30Ap}/{r.utsPassPracticeThreshold}) | " +
                $"H60 LP={r.day60Lp} ({r.day60HskTier}) | AT={r.day60At}, AP={r.day60Ap} | " +
                $"AvgGX={r.day60AvgGuanxi:F1} | H41_GX104={(snap41.HasValue ? snap41.Value.gx104 : 0)} | E1:G={r.day60NpcCountGxGe50}/4(P={r.day60PeerCountGxGe50}/3) | " +
                $"LN>=75={r.day60NpcsLonelinessGe75} | MaxRumor={r.maxGlobalRumorLevel} | " +
                $"UR01<=H7={r.ur01SucceededBeforeDay7} | Softlock={r.maxConsecutiveSoftlockDays} | " +
                $"Rumor L1/L2/L3={Day(r.firstDayRumorLevel[1])}/{Day(r.firstDayRumorLevel[2])}/{Day(r.firstDayRumorLevel[3])} | " +
                $"Ending={r.endingCode} (G={r.endingG}, J={r.endingJ}, R={r.endingR}, Meledak={Exploded(r)}, UAS={(r.uasPassed ? "LULUS" : "GAGAL")}) | "
                + $"Hari di L1/L2/L3={DaysAtLevel(r, 1)}/{DaysAtLevel(r, 2)}/{DaysAtLevel(r, 3)}");
            metrics.AppendLine(MetricsRow(arc.ToString(), "setup_balancing", r));
        }
        File.WriteAllText(Path.Combine(outDir, "balancing_60d_summary.txt"), summary.ToString(), new UTF8Encoding(false));

        // 2. Tujuh profil, dataset eksplisit (sama dengan ArcGateAndEndingE1ReachabilityTests / file 9 Des)
        var runs = new List<(string name, SurveyArchetype arc, SimDiagnosticProfile diag)>
        {
            ("Balanced", SurveyArchetype.Balanced, null),
            ("PureAcademic", SurveyArchetype.PureAcademic, null),
            ("PureSocial", SurveyArchetype.PureSocial, null),
            ("Penyendiri", SurveyArchetype.Penyendiri, null),
            ("CasualBalanced", SurveyArchetype.Balanced, SimDiagnosticProfile.CasualBalanced()),
            ("FocusNpc_104_Edelweiss", SurveyArchetype.Balanced, SimDiagnosticProfile.FocusOneNpc(104, "Edelweiss")),
            ("FocusNpc_102_Haoran", SurveyArchetype.Balanced, SimDiagnosticProfile.FocusOneNpc(102, "Haoran"))
        };
        var reports = new Dictionary<string, SimRunReport>();
        foreach (var item in runs)
        {
            var r = HeadlessSimulationRunner.Run60Days(item.arc, catalog, cfg, 60, dataset, item.diag);
            reports[item.name] = r;
            HeadlessSimulationRunner.ExportReportToCsv(r, Path.Combine(outDir, $"telemetry_dataset_event_{item.name.ToLowerInvariant()}.csv"));
            metrics.AppendLine(MetricsRow(item.name, "setup_arcgate", r));
        }
        File.WriteAllText(Path.Combine(outDir, "arc_gate_and_e1_audit.txt"), BuildAudit(runs.Select(x => x.name).ToList(), reports, cfg), new UTF8Encoding(false));
        File.WriteAllText(Path.Combine(outDir, "metrics_revisi.csv"), metrics.ToString(), new UTF8Encoding(false));
        Debug.Log($"<color=green>[RevisiSosialSimulationExport]</color> Selesai: {outDir}");
    }

    private static DataTable Query(SQLiteConnection conn, string sql)
    {
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = sql;
            var dt = new DataTable();
            using (var r = cmd.ExecuteReader()) dt.Load(r);
            return dt;
        }
    }

    private static string Day(int d) => d > 0 ? "H" + d : "-";

    private static string Exploded(SimRunReport r) => r.rumorExplosionDay > 0 ? "YA" : "TIDAK";

    private static int DaysAtLevel(SimRunReport r, int level) => r.dailyRecords.Count(x => x.globalRumorLevel == level);

    private static bool HasFlag(SimRunReport r, string flag) => r.finalFlags.TryGetValue(flag, out int v) && v >= 1;

    private static string BeatCell(SimRunReport r, string beat, int eventId) =>
        HasFlag(r, beat + "_done") ? $"OK({FindEventDay(r, eventId)})" : (HasFlag(r, beat + "_missed") ? "MISS" : "-");

    private static int FindEventDay(SimRunReport r, int eventId)
    {
        foreach (var e in r.eventLog)
            if (e.eventId == eventId && e.mode == EventLogMode.FULL) return e.day;
        return 0;
    }

    private static int GetDayGx(SimRunReport r, int day, int npcId)
    {
        var s = r.GetSnapshotForDay(day);
        if (!s.HasValue) return 0;
        switch (npcId)
        {
            case 101: return s.Value.gx101;
            case 102: return s.Value.gx102;
            case 103: return s.Value.gx103;
            default: return s.Value.gx104;
        }
    }

    private static string MetricsRow(string name, string run, SimRunReport r)
    {
        var recs = r.dailyRecords;
        var s31 = r.GetSnapshotForDay(31);
        var s60 = r.GetSnapshotForDay(60);
        var burn = recs.FirstOrDefault(x => x.isBurnedOut);
        int maxRumorDay = r.maxGlobalRumorLevel > 0 ? r.firstDayRumorLevel[r.maxGlobalRumorLevel] : 0;
        int eaBeats = new[] { "ea1_done", "ea2_done", "ea3_done" }.Count(f => HasFlag(r, f));
        return string.Join(",", new object[]
        {
            name, run,
            s31.HasValue ? s31.Value.avgGuanxi.ToString("F1", System.Globalization.CultureInfo.InvariantCulture) : "",
            s60.HasValue ? s60.Value.avgGuanxi.ToString("F1", System.Globalization.CultureInfo.InvariantCulture) : "",
            recs.Min(x => x.mh), recs.Min(x => x.ph),
            burn.day, r.burnoutCount, r.maxGlobalRumorLevel, maxRumorDay,
            r.firstDayRumorLevel[1], r.firstDayRumorLevel[2], r.firstDayRumorLevel[3],
            r.utsPassed ? "LULUS" : "GAGAL",
            s60.HasValue ? s60.Value.lp : 0, s60.HasValue ? s60.Value.ce : 0, s60.HasValue ? s60.Value.at : 0, s60.HasValue ? s60.Value.ap : 0,
            r.maxConsecutiveSoftlockDays, eaBeats, r.endingCode, r.endingG, r.endingJ, r.endingR, r.uasPassed ? "LULUS" : "GAGAL",
            Exploded(r), DaysAtLevel(r, 1), DaysAtLevel(r, 2), DaysAtLevel(r, 3),
            FindEventDay(r, 1530), FindEventDay(r, 1531), FindEventDay(r, 1532), GetDayGx(r, 60, 103),
            FindEventDay(r, 1540), FindEventDay(r, 1541), GetDayGx(r, 60, 102),
            FindEventDay(r, 1542), FindEventDay(r, 1543), GetDayGx(r, 60, 101)
        });
    }

    private static string BuildAudit(List<string> names, Dictionary<string, SimRunReport> reports, BalanceConfig cfg)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== AUDIT KETERCAPAIAN GATE EA3, ENDING E1 (G >= 2, GX >= 50), & JENDELA BEAT ARC MENDATANG — PILIHAN DIALOG 25 DES 2026 ===");
        sb.AppendLine($"Config aktif: ea1_min_gx={cfg.Ea1MinGx}, ea2_min_gx={cfg.Ea2MinGx}, ea3_min_gx={cfg.Ea3MinGx}, ym1_min_gx={cfg.Ym1MinGx}, ym2_min_gx={cfg.Ym2MinGx}, ym3_min_gx={cfg.Ym3MinGx}, lh1_min_gx={cfg.Lh1MinGx}, lh2_min_gx={cfg.Lh2MinGx}, xb1_min_gx={cfg.Xb1MinGx}, xb2_min_gx={cfg.Xb2MinGx}, ms2_at_min={cfg.Ms2AtMin}, ms2_ap_min={cfg.Ms2ApMin}");
        sb.AppendLine();
        sb.AppendLine("--- TABEL 1: STATUS ARC EDELWEISS (EA1/EA2/EA3), YANG MEI (YM1/YM2/YM3), LI HAORAN (LH1/LH2), XIANG BAI (XB1/XB2) & ENDING E1 (HARI 60) ---");
        sb.AppendLine("Profil                  | GX104 H13/H14 | H24/H28 | H41/H42/H48 | H60 | EA1(H) | EA2(H) | EA3(H) | Miss | E1 All(>=50) | E1 Peer(>=50) | UTS  | Burnout | Softlock | YM1(H) | YM2(H) | YM3(H) | LH1(H) | LH2(H) | XB1(H) | XB2(H)");
        sb.AppendLine("------------------------+---------------+---------+-------------+-----+--------+--------+--------+------+--------------+---------------+------+---------+----------+--------+--------+--------+--------+--------+--------+--------");
        foreach (var name in names)
        {
            var r = reports[name];
            string ea1 = HasFlag(r, "ea1_done") ? $"OK({FindEventDay(r, 1510)})" : (HasFlag(r, "ea1_missed") ? "MISS" : "-");
            string ea2 = HasFlag(r, "ea2_done") ? $"OK({FindEventDay(r, 1511)})" : (HasFlag(r, "ea2_missed") ? "MISS" : "-");
            string ea3 = HasFlag(r, "ea3_done") ? $"OK({FindEventDay(r, 1512)})" : (HasFlag(r, "ea3_missed") ? "MISS" : "-");
            string miss = HasFlag(r, "ea3_missed") ? "EA3" : (HasFlag(r, "ea2_missed") ? "EA2" : (HasFlag(r, "ea1_missed") ? "EA1" : "-"));
            string e1All = $"{(r.meetsEndingE1 ? "YA" : "TIDAK")} ({r.day60NpcCountGxGe50}/4)";
            string e1Peer = $"{(r.meetsEndingE1PeersOnly ? "YA" : "TIDAK")} ({r.day60PeerCountGxGe50}/3)";
            sb.AppendLine(
                $"{name,-23} | " +
                $"{GetDayGx(r, 13, 104),3}/{GetDayGx(r, 14, 104),-9} | " +
                $"{GetDayGx(r, 24, 104),3}/{GetDayGx(r, 28, 104),-3} | " +
                $"{GetDayGx(r, 41, 104),3}/{GetDayGx(r, 42, 104),3}/{GetDayGx(r, 48, 104),-3} | " +
                $"{GetDayGx(r, 60, 104),3} | " +
                $"{ea1,-6} | {ea2,-6} | {ea3,-6} | {miss,-4} | " +
                $"{e1All,-12} | {e1Peer,-13} | " +
                $"{(r.utsPassed ? "PASS" : "FAIL"),-4} | " +
                $"{r.burnoutCount,7} | {r.maxConsecutiveSoftlockDays,8} | {BeatCell(r, "ym1", 1530),-6} | {BeatCell(r, "ym2", 1531),-6} | {BeatCell(r, "ym3", 1532),-6} | {BeatCell(r, "lh1", 1540),-6} | {BeatCell(r, "lh2", 1541),-6} | {BeatCell(r, "xb1", 1542),-6} | {BeatCell(r, "xb2", 1543),-6}");
        }

        sb.AppendLine();
        sb.AppendLine("--- TABEL 2: KURVA GUANXI PER-NPC PADA JENDELA BEAT ARC MENDATANG (101 XB / 102 LH / 103 YM / 104 EA) ---");
        sb.AppendLine("Jendela acuan: H13(EA1), H24(EA2), H25(LH1), H26(YM1), H31(XB1), H38(YM2), H41(EA3), H43(LH2), H48(EA3 cad.), H50(XB2), H55(YM3), H60(E1)");
        int[] milestoneDays = { 13, 24, 25, 26, 31, 38, 41, 43, 48, 50, 55, 60 };
        foreach (var name in names)
        {
            var r = reports[name];
            sb.AppendLine();
            sb.AppendLine($"[{name}] UTS={(r.utsPassed ? "PASS" : "FAIL")} (AT:{r.utsDay30At}/AP:{r.utsDay30Ap}), H60 AT={r.day60At} AP={r.day60Ap} LP={r.day60Lp} AvgGX={r.day60AvgGuanxi:F1} MaxRumor={r.maxGlobalRumorLevel}");
            sb.AppendLine("  Hari | 101 Xiang Bai | 102 Li Haoran | 103 Yang Mei | 104 Edelweiss | AvgGX | MaxLN | Rumor");
            foreach (int d in milestoneDays)
            {
                var snap = r.GetSnapshotForDay(d);
                if (!snap.HasValue) continue;
                var s = snap.Value;
                sb.AppendLine($"  H{d:00}  | {s.gx101,13} | {s.gx102,13} | {s.gx103,12} | {s.gx104,13} | {s.avgGuanxi,5:F1} | {s.maxLoneliness,5} | {s.globalRumorLevel,5}");
            }
        }

        sb.AppendLine();
        sb.AppendLine("--- TABEL 3: RUMOR (RC TERTINGGI) & ENDING TABEL 3.11 ---");
        sb.AppendLine("Profil                  | L1   | L2   | L3/ledakan | Max | Hari L1/L2/L3 | G | J  | R | Meledak | UAS (AT/AP H60) | Ending sementara H58 | Ending H60");
        sb.AppendLine("------------------------+------+------+------------+-----+---------------+---+----+---+---------+-----------------+----------------------+-----------");
        foreach (var name in names)
        {
            var r = reports[name];
            sb.AppendLine(
                $"{name,-23} | {Day(r.firstDayRumorLevel[1]),-4} | {Day(r.firstDayRumorLevel[2]),-4} | {Day(r.rumorExplosionDay),-10} | {r.maxGlobalRumorLevel,3} | " +
                $"{$"{DaysAtLevel(r, 1)}/{DaysAtLevel(r, 2)}/{DaysAtLevel(r, 3)}",-13} | {r.endingG} | {r.endingJ,2} | {r.endingR} | {Exploded(r),-7} | {(r.uasPassed ? "LULUS" : "GAGAL"),-5} ({r.uasAt}/{r.uasAp}){"",-3} | " +
                $"{r.provisionalEndingCode,-20} | {r.endingCode}");
        }
        sb.AppendLine($"Aturan: E1 = G >= {cfg.EndingE1MinG} dan J >= {cfg.EndingE1MinJ} dan R <= {cfg.EndingE1MaxRumor} dan rumor tidak pernah meledak dan lulus UAS (AT >= {cfg.UasPassTheory}, AP >= {cfg.UasPassPractice}); " +
                      $"E3 = R >= {cfg.EndingE3MinRumor} atau G = 0; selain itu E2. G = NPC dengan GX >= {cfg.EndingGMinGuanxi}.");
        return sb.ToString();
    }
}
#endif
