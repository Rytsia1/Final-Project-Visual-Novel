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
/// Tes EditMode untuk memverifikasi 7 Invarian Metodologis Survei dan
/// target simulasi 60 hari untuk keempat arketipe (Balanced, PureAcademic, PureSocial, Penyendiri)
/// berdasarkan Assets/AgentDocs/05_BALANCING_DAN_VERIFIKASI.md.
/// </summary>
[TestFixture]
public class BalancingTargetVerificationTests
{
    private BalanceConfig _cfg;
    private Dictionary<string, ActivityDefinition> _catalog;

    [SetUp]
    public void LoadFromStreamingAssetsDb()
    {
        string dbPath = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        _cfg = new BalanceConfig();
        _catalog = new Dictionary<string, ActivityDefinition>(StringComparer.OrdinalIgnoreCase);

        using (var conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;"))
        {
            conn.Open();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT config_key, value FROM tbl_balance_config;";
                var dtCfg = new DataTable();
                using (var r = cmd.ExecuteReader()) dtCfg.Load(r);
                _cfg.LoadFromDataTable(dtCfg);
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM tbl_activities WHERE is_enabled = 1;";
                var dtAct = new DataTable();
                using (var r = cmd.ExecuteReader()) dtAct.Load(r);
                foreach (DataRow row in dtAct.Rows)
                {
                    var def = ActivityDefinition.FromDataRow(row);
                    _catalog[def.activityCode] = def;
                }
            }
        }

        _cfg.BindActivityCatalog(_catalog);
    }

    [Test]
    public void Invariants_AllSevenSurveyInvariantsHold()
    {
        // Invarian 1: Rumus turunan Q6, Q10, Q11
        Assert.AreEqual(1.0 + _cfg.GetDouble("cal_uas_pct", 0), _cfg.CalUasMult, 1e-6);
        Assert.AreEqual(-BalanceConfig.RoundHalfAwayFromZero(10.0 * _cfg.GetDouble("wechat_late_pct", 0)), _cfg.WeChatLatePenalty);
        Assert.AreEqual(0, _cfg.GetDeclineGuanxiDelta("DECLINE_SOFT_PROMISE"));
        Assert.AreEqual(-3, _cfg.GetDeclineGuanxiDelta("DECLINE_BLUNT"));
        Assert.AreEqual(-4, _cfg.GetDeclineGuanxiDelta("DECLINE_PUBLIC_YES"));
        Assert.AreEqual(-8, _cfg.GetDeclineGuanxiDelta("DECLINE_SILENT"));

        // Invarian 2: Urutan GX sosial mengikuti Q12: SO-01 >= SO-03 >= SO-04 = SO-05 = SO-06 (SO-02 = setengah SO-01)
        int gx1 = _catalog["SO-01"].deltaGuanxi;
        int gx2 = _catalog["SO-02"].deltaGuanxi;
        int gx3 = _catalog["SO-03"].deltaGuanxi;
        int gx4 = _catalog["SO-04"].deltaGuanxi;
        int gx5 = _catalog["SO-05"].deltaGuanxi;
        int gx6 = _catalog["SO-06"].deltaGuanxi;
        Assert.GreaterOrEqual(gx1, gx3);
        Assert.GreaterOrEqual(gx3, gx4);
        Assert.AreEqual(gx4, gx5);
        Assert.AreEqual(gx5, gx6);
        Assert.AreEqual(gx1 / 2, gx2);

        // Invarian 3: Urutan ambang status efek Q7: BrainFog > Homesick > Withdrawn
        Assert.Greater(_cfg.BrainFogMhBelow, _cfg.HomesickMhBelow);
        Assert.Greater(_cfg.HomesickMhBelow, _cfg.WithdrawnMhBelow);

        // Invarian 4: Urutan ambang loneliness Q13: stop_invite < awkward < miss_info < rumor
        Assert.Less(_cfg.LnStopInvite, _cfg.LnAwkward);
        Assert.Less(_cfg.LnAwkward, _cfg.LnMissInfo);
        Assert.Less(_cfg.LnMissInfo, _cfg.LnRumor);

        // Invarian 5: Urutan gerbang LP: kuaidi < food < portal < lab < clinic < admin
        Assert.Less(_cfg.GateLpKuaidi, _cfg.GateLpFood);
        Assert.Less(_cfg.GateLpFood, _cfg.GateLpPortal);
        Assert.Less(_cfg.GateLpPortal, _cfg.GateLpLab);
        Assert.Less(_cfg.GateLpLab, _cfg.GateLpClinic);
        Assert.Less(_cfg.GateLpClinic, _cfg.GateLpAdmin);

        // Invarian 6: Rasio relatif biaya antaraktivitas di kategori sama
        Assert.Less(_catalog["AK-02"].deltaPh, _catalog["AK-01"].deltaPh, "AK-02 harus lebih berat PH daripada AK-01.");
        Assert.Less(_catalog["SO-06"].deltaPh, _catalog["SO-05"].deltaPh, "SO-06 olahraga harus lebih berat PH daripada SO-05 game.");

        // Invarian 7: Arah efek
        foreach (var def in _catalog.Values)
        {
            if (def.category == "Sosial" && def.activityCode != "SO-04")
                Assert.GreaterOrEqual(def.deltaMh, 0, $"{def.activityCode} tidak boleh menurunkan MH.");
            if (def.category == "Pemulihan")
            {
                Assert.AreEqual(0, def.deltaTheory, $"{def.activityCode} tidak boleh memberi gain AT.");
                Assert.AreEqual(0, def.deltaPractice, $"{def.activityCode} tidak boleh memberi gain AP.");
            }
        }

        // Invarian 8 (Fase 7a / 07_EVENT.md 5.1): Gerbang naskah mengikuti rumus sumbernya
        Assert.AreEqual(_cfg.StartLp + 2 * _catalog["AK-04"].deltaLang, _cfg.GateD4Lp,
            "gate_d4_lp wajib sama dengan start_lp + 2 * AK-04.delta_lang.");
        Assert.AreEqual(_cfg.StartCe + _catalog["SO-01"].deltaEtiq, _cfg.GateD4Ce,
            "gate_d4_ce wajib sama dengan start_ce + SO-01.delta_etiq.");
    }

    [Test]
    public void Balancing60Days_AllFourArchetypesMeetTargets_AndExportCsv()
    {
        var archetypes = new[]
        {
            SurveyArchetype.Balanced,
            SurveyArchetype.PureAcademic,
            SurveyArchetype.PureSocial,
            SurveyArchetype.Penyendiri
        };

        string analyticsDir = Path.Combine(Directory.GetCurrentDirectory(), "Analytics");
        var reports = new Dictionary<SurveyArchetype, SimRunReport>();
        var sb = new StringBuilder();
        sb.AppendLine("=== HASIL SIMULASI BALANCING 60 HARI (4 ARKETIPE) ===");

        foreach (var arc in archetypes)
        {
            var r = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60);
            reports[arc] = r;
            string csvPath = Path.Combine(analyticsDir, $"telemetry_survey_{arc.ToString().ToLowerInvariant()}.csv");
            HeadlessSimulationRunner.ExportReportToCsv(r, csvPath);

            var snap41 = r.GetSnapshotForDay(41);
            int h41Gx104 = snap41.HasValue ? snap41.Value.gx104 : 0;
            sb.AppendLine(
                $"[{arc}] Burnout={r.burnoutCount} (MH:{r.burnoutFromMhCount},PH:{r.burnoutFromPhCount}) | " +
                $"BrainFog={r.brainFogDays}d (win:{r.brainFogInArrivalOrExamDays}d) | Sakit={r.sickCount} | " +
                $"UTS={(r.utsPassed ? "LULUS" : "GAGAL")} (AT:{r.utsDay30At}/{r.utsPassTheoryThreshold}, AP:{r.utsDay30Ap}/{r.utsPassPracticeThreshold}) | " +
                $"H60 LP={r.day60Lp} ({r.day60HskTier}) | AT={r.day60At}, AP={r.day60Ap} | " +
                $"AvgGX={r.day60AvgGuanxi:F1} | H41_GX104={h41Gx104} | E1:G={r.day60NpcCountGxGe50}/4(P={r.day60PeerCountGxGe50}/3) | " +
                $"LN>=75={r.day60NpcsLonelinessGe75} | MaxRumor={r.maxGlobalRumorLevel} | " +
                $"UR01<=H7={r.ur01SucceededBeforeDay7} | Softlock={r.maxConsecutiveSoftlockDays}");
        }

        string summaryPath = Path.Combine(analyticsDir, "balancing_60d_summary.txt");
        File.WriteAllText(summaryPath, sb.ToString(), Encoding.UTF8);
        Debug.Log(sb.ToString());

        var bal = reports[SurveyArchetype.Balanced];
        var acad = reports[SurveyArchetype.PureAcademic];
        var soc = reports[SurveyArchetype.PureSocial];
        var lone = reports[SurveyArchetype.Penyendiri];

        // 1. Balanced targets
        Assert.AreEqual(0, bal.burnoutCount, "Balanced Burnout harus 0");
        Assert.LessOrEqual(bal.brainFogDays, 10, "Balanced BrainFog <= 10 hari");
        Assert.GreaterOrEqual(bal.brainFogInArrivalOrExamDays * 2, bal.brainFogDays, "Balanced BrainFog terutama di jendela awal/UTS/UAS");
        Assert.LessOrEqual(bal.sickCount, 1, "Balanced Sakit <= 1");
        Assert.IsTrue(bal.utsPassed, "Balanced harus lulus UTS");
        Assert.LessOrEqual(bal.utsDay30At - bal.utsPassTheoryThreshold, 15, "Balanced UTS AT lulus tipis (0-15 di atas ambang)");
        Assert.LessOrEqual(bal.utsDay30Ap - bal.utsPassPracticeThreshold, 15, "Balanced UTS AP lulus tipis (0-15 di atas ambang)");
        Assert.GreaterOrEqual(bal.day60Lp, 30, "Balanced LP H60 >= 30");
        Assert.LessOrEqual(bal.day60Lp, 45, "Balanced LP H60 <= 45");
        Assert.GreaterOrEqual(bal.day60AvgGuanxi, 50f, "Balanced Avg GX H60 >= 50");
        Assert.AreEqual(0, bal.day60NpcsLonelinessGe75, "Balanced NPC LN>=75 harus 0");
        Assert.LessOrEqual(bal.maxGlobalRumorLevel, 1, "Balanced max rumor <= 1");
        Assert.IsTrue(bal.ur01SucceededBeforeDay7, "Balanced UR-01 harus sukses <= Hari 7");
        Assert.Less(bal.maxConsecutiveSoftlockDays, 2, "Balanced tidak boleh softlock");

        // 2. PureAcademic targets
        Assert.GreaterOrEqual(acad.burnoutCount, 2, "PureAcademic Burnout >= 2");
        Assert.GreaterOrEqual(acad.brainFogDays, 24, "PureAcademic BrainFog >= 40% hari (24)");
        Assert.GreaterOrEqual(acad.sickCount, 2, "PureAcademic Sakit >= 2");
        Assert.IsTrue(acad.utsPassed, "PureAcademic harus lulus UTS jelas");
        Assert.GreaterOrEqual(acad.utsDay30At, acad.utsPassTheoryThreshold + 5, "PureAcademic UTS AT harus lulus jelas (>= ambang + 5)");
        Assert.GreaterOrEqual(acad.utsDay30Ap, acad.utsPassPracticeThreshold + 5, "PureAcademic UTS AP harus lulus jelas (>= ambang + 5)");
        Assert.GreaterOrEqual(acad.day60Lp, 50, "PureAcademic LP H60 >= 50");
        Assert.LessOrEqual(acad.day60AvgGuanxi, 25f, "PureAcademic Avg GX H60 <= 25");
        Assert.GreaterOrEqual(acad.day60NpcsLonelinessGe75, 1, "PureAcademic NPC LN>=75 >= 1");
        Assert.GreaterOrEqual(acad.maxGlobalRumorLevel, 2, "PureAcademic max rumor >= 2");
        Assert.IsFalse(acad.ur01SucceededBeforeDay7, "PureAcademic UR-01 <= Hari 7 harus tidak");
        Assert.Less(acad.maxConsecutiveSoftlockDays, 2, "PureAcademic tidak boleh softlock");

        // 3. PureSocial targets
        Assert.AreEqual(0, soc.burnoutFromMhCount, "PureSocial Burnout dari MH harus 0");
        Assert.LessOrEqual(soc.brainFogDays, 5, "PureSocial BrainFog <= 5 hari");
        Assert.GreaterOrEqual(soc.sickCount, 2, "PureSocial Sakit >= 2");
        Assert.IsFalse(soc.utsPassed, "PureSocial harus gagal UTS (probation)");
        Assert.GreaterOrEqual(soc.day60Lp, 25, "PureSocial LP H60 >= 25");
        Assert.LessOrEqual(soc.day60Lp, 40, "PureSocial LP H60 <= 40");
        Assert.GreaterOrEqual(soc.day60AvgGuanxi, 70f, "PureSocial Avg GX H60 >= 70");
        Assert.AreEqual(0, soc.day60NpcsLonelinessGe75, "PureSocial NPC LN>=75 harus 0");
        // Revisi 15 Des: level dari RC tertinggi (RC 1-39 = level 1). PureSocial membolos (IZ-03) di H16 -> RC +5 ke semua NPC,
        // dan RC hanya turun lewat aktivitas Tabel 3.7. Dulu (level dari LN) target ini 0.
        // Arc Yang Mei 24 Des (keputusan Dio): sesudah ST-YM2 H38, PureSocial membolos lagi di H39 -> RC Xiang Bai 40 = level 2.
        // Dulu batasnya 1. Ledakan (level 3) tetap dilarang.
        Assert.LessOrEqual(soc.maxGlobalRumorLevel, 2, "PureSocial max rumor <= 2 (tidak sampai meledak)");
        Assert.IsTrue(soc.ur01SucceededBeforeDay7, "PureSocial UR-01 <= Hari 7 harus ya");
        Assert.Less(soc.maxConsecutiveSoftlockDays, 2, "PureSocial tidak boleh softlock");

        // 4. Penyendiri targets
        Assert.LessOrEqual(lone.burnoutCount, 1, "Penyendiri Burnout 0-1");
        Assert.GreaterOrEqual(lone.brainFogDays, 18, "Penyendiri BrainFog >= 30% hari (18)");
        Assert.LessOrEqual(lone.sickCount, 1, "Penyendiri Sakit <= 1");
        Assert.IsTrue(lone.utsPassed, "Penyendiri harus lulus UTS");
        Assert.GreaterOrEqual(lone.day60Lp, 30, "Penyendiri LP H60 >= 30");
        Assert.LessOrEqual(lone.day60Lp, 45, "Penyendiri LP H60 <= 45");
        Assert.LessOrEqual(lone.day60AvgGuanxi, 20f, "Penyendiri Avg GX H60 <= 20");
        Assert.GreaterOrEqual(lone.day60NpcsLonelinessGe75, 2, "Penyendiri NPC LN>=75 >= 2");
        Assert.GreaterOrEqual(lone.maxGlobalRumorLevel, 2, "Penyendiri max rumor >= 2");
        Assert.IsFalse(lone.ur01SucceededBeforeDay7, "Penyendiri UR-01 <= Hari 7 harus tidak");
        Assert.Less(lone.maxConsecutiveSoftlockDays, 2, "Penyendiri tidak boleh softlock");
    }
}
#endif
