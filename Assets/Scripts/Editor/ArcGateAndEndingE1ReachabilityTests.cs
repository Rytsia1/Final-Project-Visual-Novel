#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Text;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>
/// Audit ketercapaian Gate EA3 (GX >= 60 pada H41-48), Ending E1 (G >= 2 NPC dengan GX >= 50 pada H60),
/// serta kurva Guanxi per-NPC untuk jendela beat arc mendatang (ST-YM1/2/3, ST-LH1/2, ST-XB1/2)
/// pada 4 arketipe baku + 3 profil diagnostik realistis (CasualBalanced, FocusNpc_104, FocusNpc_102).
/// </summary>
[TestFixture]
public class ArcGateAndEndingE1ReachabilityTests
{
    private BalanceConfig _cfg;
    private Dictionary<string, ActivityDefinition> _catalog;
    private SimEventDataset _dataset;

    private static string DbPath => Path.Combine(Application.streamingAssetsPath, "game_database.db");

    [SetUp]
    public void SetUp()
    {
        CalendarDays.ResetToDefault();
        NpcPresence.ResetToDefault();
        _cfg = new BalanceConfig();
        _catalog = new Dictionary<string, ActivityDefinition>(StringComparer.OrdinalIgnoreCase);

        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT config_key, value FROM tbl_balance_config;";
                var dt = new DataTable();
                using (var r = cmd.ExecuteReader()) dt.Load(r);
                _cfg.LoadFromDataTable(dt);
            }
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM tbl_activities WHERE is_enabled = 1;";
                var dt = new DataTable();
                using (var r = cmd.ExecuteReader()) dt.Load(r);
                foreach (DataRow row in dt.Rows)
                {
                    var def = ActivityDefinition.FromDataRow(row);
                    _catalog[def.activityCode] = def;
                }
            }
        }

        _cfg.BindActivityCatalog(_catalog);
        SimEventDatasetLoader.SyncCalendarDaysFromSqliteFile(DbPath);
        SimEventDatasetLoader.SyncNpcPresenceFromSqliteFile(DbPath);
        _dataset = SimEventDatasetLoader.LoadFromSqliteFile(DbPath);
    }

    private static int GetDayGx(SimRunReport report, int day, int npcId)
    {
        var snap = report.GetSnapshotForDay(day);
        if (!snap.HasValue) return 0;
        switch (npcId)
        {
            case 101: return snap.Value.gx101;
            case 102: return snap.Value.gx102;
            case 103: return snap.Value.gx103;
            case 104: return snap.Value.gx104;
            default: return 0;
        }
    }

    private static bool HasFlag(SimRunReport report, string flag)
    {
        return report.finalFlags.TryGetValue(flag, out int v) && v >= 1;
    }

    private static string BeatCell(SimRunReport r, string beat, int eventId) =>
        HasFlag(r, beat + "_done") ? $"OK({FindEventDay(r, eventId)})" : (HasFlag(r, beat + "_missed") ? "MISS" : "-");

    private static int FindEventDay(SimRunReport report, int eventId)
    {
        for (int i = 0; i < report.eventLog.Count; i++)
        {
            if (report.eventLog[i].eventId == eventId && report.eventLog[i].mode == EventLogMode.FULL)
                return report.eventLog[i].day;
        }
        return 0;
    }

    [Test]
    public void Audit_EA3Gate_EndingE1_And_UpcomingArcWindows_AllProfiles_ExportReport()
    {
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
            var r = HeadlessSimulationRunner.Run60Days(item.arc, _catalog, _cfg, 60, _dataset, item.diag);
            reports[item.name] = r;

            // Invarian dasar untuk seluruh 7 profil
            Assert.AreEqual(0, r.maxConsecutiveSoftlockDays, $"[{item.name}] Softlock wajib 0.");
            Assert.AreEqual(60, r.dailyRecords.Count, $"[{item.name}] Wajib menghasilkan 60 snapshot harian.");

            // Konsistensi GX harian pada H60 dengan finalGuanxi (untuk NPC yang sudah dikenal)
            var snap60 = r.GetSnapshotForDay(60);
            Assert.IsTrue(snap60.HasValue, $"[{item.name}] Snapshot H60 harus ada.");
            int[] expectedByNpcId = { snap60.Value.gx101, snap60.Value.gx102, snap60.Value.gx103, snap60.Value.gx104 };
            for (int i = 0; i < 4; i++)
            {
                if (r.npcNames[i] != null && r.finalGuanxi[i] > 0)
                {
                    Assert.AreEqual(r.finalGuanxi[i], expectedByNpcId[i],
                        $"[{item.name}] Snapshot H60 GX untuk {r.npcNames[i]} harus cocok dengan finalGuanxi.");
                }
            }
        }

        // Assertion ketercapaian EA1/EA2/EA3 & Ending E1 pada 4 arketipe baku
        foreach (string socialArc in new[] { "Balanced", "PureSocial" })
        {
            var r = reports[socialArc];
            Assert.IsTrue(HasFlag(r, "ea1_done"), $"[{socialArc}] wajib menyelesaikan ST-EA1.");
            Assert.IsTrue(HasFlag(r, "ea2_done"), $"[{socialArc}] wajib menyelesaikan ST-EA2.");
            // Arc Yang Mei 24 Des (keputusan Dio): PureSocial boleh melewatkan EA3, hanya bila gate RUMOR < 2 yang menutupnya.
            bool ea3BlockedByRumor = socialArc == "PureSocial" && r.maxGlobalRumorLevel >= 2;
            Assert.IsTrue(HasFlag(r, "ea3_done") || ea3BlockedByRumor, $"[{socialArc}] wajib menyelesaikan ST-EA3 (gate {_cfg.Ea3MinGx}).");
            Assert.IsTrue(r.meetsEndingE1, $"[{socialArc}] wajib memenuhi Ending E1 (G >= 2 dengan GX >= 50).");
            Assert.IsTrue(r.meetsEndingE1PeersOnly, $"[{socialArc}] wajib memenuhi Ending E1 peer-only (G_peer >= 2).");
        }

        foreach (string nonSocialArc in new[] { "PureAcademic", "Penyendiri" })
        {
            var r = reports[nonSocialArc];
            Assert.IsFalse(HasFlag(r, "ea3_done"), $"[{nonSocialArc}] tidak boleh menyelesaikan ST-EA3.");
            Assert.IsFalse(r.meetsEndingE1, $"[{nonSocialArc}] tidak boleh memenuhi Ending E1 (G >= 2).");
        }

        // Susun laporan audit terstruktur
        var sb = new StringBuilder();
        sb.AppendLine("=== AUDIT KETERCAPAIAN GATE EA3, ENDING E1 (G >= 2, GX >= 50), & JENDELA BEAT ARC MENDATANG ===");
        sb.AppendLine($"Config aktif: ea1_min_gx={_cfg.Ea1MinGx}, ea2_min_gx={_cfg.Ea2MinGx}, ea3_min_gx={_cfg.Ea3MinGx}, ym1_min_gx={_cfg.Ym1MinGx}, ym2_min_gx={_cfg.Ym2MinGx}, ym3_min_gx={_cfg.Ym3MinGx}, lh1_min_gx={_cfg.Lh1MinGx}, lh2_min_gx={_cfg.Lh2MinGx}, xb1_min_gx={_cfg.Xb1MinGx}, xb2_min_gx={_cfg.Xb2MinGx}, ms2_at_min={_cfg.Ms2AtMin}, ms2_ap_min={_cfg.Ms2ApMin}");
        sb.AppendLine();

        sb.AppendLine("--- TABEL 1: STATUS ARC EDELWEISS (EA1/EA2/EA3), YANG MEI (YM1/YM2/YM3), LI HAORAN (LH1/LH2), XIANG BAI (XB1/XB2) & ENDING E1 (HARI 60) ---");
        sb.AppendLine("Profil                  | GX104 H13/H14 | H24/H28 | H41/H42/H48 | H60 | EA1(H) | EA2(H) | EA3(H) | Miss | E1 All(>=50) | E1 Peer(>=50) | UTS  | Burnout | Softlock | YM1(H) | YM2(H) | YM3(H) | LH1(H) | LH2(H) | XB1(H) | XB2(H)");
        sb.AppendLine("------------------------+---------------+---------+-------------+-----+--------+--------+--------+------+--------------+---------------+------+---------+----------+--------+--------+--------+--------+--------+--------+--------");

        foreach (var item in runs)
        {
            var r = reports[item.name];
            string ea1 = HasFlag(r, "ea1_done") ? $"OK({FindEventDay(r, 1510)})" : (HasFlag(r, "ea1_missed") ? "MISS" : "-");
            string ea2 = HasFlag(r, "ea2_done") ? $"OK({FindEventDay(r, 1511)})" : (HasFlag(r, "ea2_missed") ? "MISS" : "-");
            string ea3 = HasFlag(r, "ea3_done") ? $"OK({FindEventDay(r, 1512)})" : (HasFlag(r, "ea3_missed") ? "MISS" : "-");
            string miss = HasFlag(r, "ea3_missed") ? "EA3" : (HasFlag(r, "ea2_missed") ? "EA2" : (HasFlag(r, "ea1_missed") ? "EA1" : "-"));
            string e1All = $"{(r.meetsEndingE1 ? "YA" : "TIDAK")} ({r.day60NpcCountGxGe50}/4)";
            string e1Peer = $"{(r.meetsEndingE1PeersOnly ? "YA" : "TIDAK")} ({r.day60PeerCountGxGe50}/3)";

            sb.AppendLine(
                $"{item.name,-23} | " +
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

        foreach (var item in runs)
        {
            var r = reports[item.name];
            sb.AppendLine();
            sb.AppendLine($"[{item.name}] UTS={(r.utsPassed ? "PASS" : "FAIL")} (AT:{r.utsDay30At}/AP:{r.utsDay30Ap}), H60 AT={r.day60At} AP={r.day60Ap} LP={r.day60Lp} AvgGX={r.day60AvgGuanxi:F1} MaxRumor={r.maxGlobalRumorLevel}");
            sb.AppendLine("  Hari | 101 Xiang Bai | 102 Li Haoran | 103 Yang Mei | 104 Edelweiss | AvgGX | MaxLN | Rumor");
            foreach (int d in milestoneDays)
            {
                var snap = r.GetSnapshotForDay(d);
                if (!snap.HasValue) continue;
                var s = snap.Value;
                sb.AppendLine($"  H{d:00}  | {s.gx101,13} | {s.gx102,13} | {s.gx103,12} | {s.gx104,13} | {s.avgGuanxi,5:F1} | {s.maxLoneliness,5} | {s.globalRumorLevel,5}");
            }
        }

        string analyticsDir = Path.Combine(Directory.GetCurrentDirectory(), "Analytics");
        if (!Directory.Exists(analyticsDir)) Directory.CreateDirectory(analyticsDir);
        string auditPath = Path.Combine(analyticsDir, "arc_gate_and_e1_audit.txt");
        File.WriteAllText(auditPath, sb.ToString(), Encoding.UTF8);
        Debug.Log(sb.ToString());
    }

    [Test]
    public void CasualAndFocusProfiles_AreDeterministic_AndDoNotAlterCanonicalArchetypes()
    {
        var c1 = HeadlessSimulationRunner.Run60Days(SurveyArchetype.Balanced, _catalog, _cfg, 60, _dataset, SimDiagnosticProfile.CasualBalanced());
        var c2 = HeadlessSimulationRunner.Run60Days(SurveyArchetype.Balanced, _catalog, _cfg, 60, _dataset, SimDiagnosticProfile.CasualBalanced());

        Assert.AreEqual(c1.day60At, c2.day60At);
        Assert.AreEqual(c1.day60Ap, c2.day60Ap);
        Assert.AreEqual(c1.day60Lp, c2.day60Lp);
        Assert.AreEqual(c1.day60AvgGuanxi, c2.day60AvgGuanxi, 1e-4f);
        Assert.AreEqual(c1.day60NpcCountGxGe50, c2.day60NpcCountGxGe50);
        Assert.AreEqual(c1.eventLog.Count, c2.eventLog.Count);
        for (int i = 0; i < 4; i++)
        {
            Assert.AreEqual(c1.finalGuanxi[i], c2.finalGuanxi[i]);
        }

        // Pastikan profil default (null) identik dengan pemanggilan 5-argumen lama
        var bDefault = HeadlessSimulationRunner.Run60Days(SurveyArchetype.Balanced, _catalog, _cfg, 60, _dataset);
        var bExplicitNull = HeadlessSimulationRunner.Run60Days(SurveyArchetype.Balanced, _catalog, _cfg, 60, _dataset, null);
        Assert.AreEqual(bDefault.day60AvgGuanxi, bExplicitNull.day60AvgGuanxi, 1e-4f);
        Assert.AreEqual(bDefault.day60At, bExplicitNull.day60At);
        Assert.AreEqual(bDefault.day60Ap, bExplicitNull.day60Ap);
        Assert.AreEqual(bDefault.eventLog.Count, bExplicitNull.eventLog.Count);
    }
}
#endif
