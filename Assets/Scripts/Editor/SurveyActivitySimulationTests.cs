#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>
/// Tes EditMode menyeluruh untuk seluruh logika murni C# berbasis data survei
/// (StatusEffects, CalendarModifiers, EtiquetteRules, ActivityRules, rumus turunan,
/// pembulatan, gerbang bahasa, tidur, hari tanpa sosial, janji Q11, dan skema DB).
/// Mengacu pada daftar tes minimum di Assets/AgentDocs/05_BALANCING_DAN_VERIFIKASI.md.
/// </summary>
[TestFixture]
public class SurveyActivitySimulationTests
{
    private BalanceConfig _cfg;
    private Dictionary<string, ActivityDefinition> _catalog;

    [SetUp]
    public void SetUp()
    {
        _cfg = BalanceConfig.CreateDefaults(suppressWarnings: true);
        _catalog = ActivityDefinition.CreateDefaultV1Catalog();
    }

    // =====================================================================
    // 1. STATUS EFFECTS (batas tepat & tumpukan status)
    // =====================================================================

    [Test]
    public void StatusEffects_ExactThresholds_BrainFogHomesickWithdrawnSick()
    {
        Assert.AreEqual(StatusFlag.None, StatusEffects.Evaluate(100, 40, false, _cfg));
        Assert.AreEqual(StatusFlag.BrainFog, StatusEffects.Evaluate(100, 39, false, _cfg));

        Assert.AreEqual(StatusFlag.BrainFog, StatusEffects.Evaluate(100, 25, false, _cfg));
        Assert.AreEqual(StatusFlag.BrainFog | StatusFlag.Homesick, StatusEffects.Evaluate(100, 24, false, _cfg));

        Assert.AreEqual(StatusFlag.BrainFog | StatusFlag.Homesick, StatusEffects.Evaluate(100, 15, false, _cfg));
        Assert.AreEqual(StatusFlag.BrainFog | StatusFlag.Homesick | StatusFlag.Withdrawn, StatusEffects.Evaluate(100, 14, false, _cfg));

        Assert.AreEqual(StatusFlag.None, StatusEffects.Evaluate(15, 50, false, _cfg));
        Assert.AreEqual(StatusFlag.Sick, StatusEffects.Evaluate(14, 50, false, _cfg));

        // Tumpukan status: PH 14, MH 20 -> Sick + BrainFog + Homesick
        StatusFlag stacked = StatusEffects.Evaluate(14, 20, false, _cfg);
        Assert.IsTrue((stacked & StatusFlag.BrainFog) != 0);
        Assert.IsTrue((stacked & StatusFlag.Homesick) != 0);
        Assert.IsTrue((stacked & StatusFlag.Sick) != 0);
        Assert.IsTrue((stacked & StatusFlag.Withdrawn) == 0);
        Assert.IsTrue((stacked & StatusFlag.Burnout) == 0);

        // Burnout di PH = 0 atau MH = 0
        Assert.IsTrue((StatusEffects.Evaluate(0, 50, false, _cfg) & StatusFlag.Burnout) != 0);
        Assert.IsTrue((StatusEffects.Evaluate(50, 0, false, _cfg) & StatusFlag.Burnout) != 0);
    }

    // =====================================================================
    // 2. CALENDAR MODIFIERS (jendela hari & aturan tumpang tindih terbesar)
    // =====================================================================

    [Test]
    public void CalendarModifiers_WindowsAndMaxOverlap()
    {
        // Hari 1 & 7: Awal kedatangan (MH semua x1.46875)
        var d1 = CalendarModifiers.For(1, _cfg);
        Assert.AreEqual(1.46875, d1.mhAllMult, 1e-6);
        Assert.AreEqual(1.0, d1.phAllMult, 1e-6);

        var d7 = CalendarModifiers.For(7, _cfg);
        Assert.AreEqual(1.46875, d7.mhAllMult, 1e-6);

        // Hari 8: normal
        var d8 = CalendarModifiers.For(8, _cfg);
        Assert.AreEqual(1.0, d8.mhAllMult, 1e-6);
        Assert.AreEqual(1.0, d8.mhAcadMult, 1e-6);
        Assert.AreEqual(1.0, d8.phAllMult, 1e-6);

        // Hari 24 (libur nasional terakhir, sebelum cal_uts_start=25): Normal (1.0)
        var d24 = CalendarModifiers.For(24, _cfg);
        Assert.AreEqual(1.0, d24.mhAcadMult, 1e-6);
        Assert.AreEqual(1.0, d24.mhAllMult, 1e-6);

        // Hari 25 & 30: UTS (MH Akademik x1.3125)
        var d25 = CalendarModifiers.For(25, _cfg);
        Assert.AreEqual(1.3125, d25.mhAcadMult, 1e-6);
        Assert.AreEqual(1.0, d25.mhAllMult, 1e-6);

        var d30 = CalendarModifiers.For(30, _cfg);
        Assert.AreEqual(1.3125, d30.mhAcadMult, 1e-6);

        // Hari 50: Musim dingin (PH semua x1.21875)
        var d50 = CalendarModifiers.For(50, _cfg);
        Assert.AreEqual(1.21875, d50.phAllMult, 1e-6);
        Assert.AreEqual(1.0, d50.mhAcadMult, 1e-6);

        // Hari 54 & 60: Tumpang tindih Musim Dingin (PH) + UAS (MH Akademik)
        var d54 = CalendarModifiers.For(54, _cfg);
        Assert.AreEqual(1.21875, d54.phAllMult, 1e-6);
        Assert.AreEqual(1.6875, d54.mhAcadMult, 1e-6);

        var d60 = CalendarModifiers.For(60, _cfg);
        Assert.AreEqual(1.6875, d60.GetEffectiveMhMult("Akademik"), 1e-6);
        Assert.AreEqual(1.0, d60.GetEffectiveMhMult("Sosial"), 1e-6);

        // Uji tumpang tindih pada stat yang sama: ambil terbesar, bukan dikalikan berantai
        var customCfg = BalanceConfig.CreateDefaults();
        customCfg.Set("cal_arrival_start", 54);
        customCfg.Set("cal_arrival_end", 60);
        var overlap = CalendarModifiers.For(55, customCfg);
        Assert.AreEqual(1.6875, overlap.GetEffectiveMhMult("Akademik"), 1e-6,
            "Tumpang tindih Arrival (1.46875) & UAS (1.6875) pada Akademik harus mengambil terbesar (1.6875).");
    }

    // =====================================================================
    // 3. RUMUS TURUNAN SURVEI (Q6, Q10, Q11)
    // =====================================================================

    [Test]
    public void DerivedFormulas_WeChatDeclineCalendar()
    {
        // Q10: -round(10 * pct)
        Assert.AreEqual(-6, _cfg.WeChatLatePenalty);
        Assert.AreEqual(-5, _cfg.WeChatNiPenalty);
        Assert.AreEqual(-4, _cfg.WeChatNoGreetingPenalty);
        Assert.AreEqual(-3, _cfg.WeChatVoicePenalty);
        Assert.AreEqual(-4, _cfg.WeChatGroupArguePenalty);

        // Q11: -round(10 * (1 - pct / pct_maks))
        Assert.AreEqual(0, _cfg.GetDeclineGuanxiDelta("DECLINE_SOFT_PROMISE"));
        Assert.AreEqual(-3, _cfg.GetDeclineGuanxiDelta("DECLINE_BLUNT"));
        Assert.AreEqual(-4, _cfg.GetDeclineGuanxiDelta("DECLINE_PUBLIC_YES"));
        Assert.AreEqual(-8, _cfg.GetDeclineGuanxiDelta("DECLINE_SILENT"));

        // Q6: 1 + pct
        Assert.AreEqual(1.6875, _cfg.CalUasMult, 1e-6);
    }

    // =====================================================================
    // 4. PEMBULATAN EKSPLISIT (ceil cost, floor gain min 1, half-away-from-zero)
    // =====================================================================

    [Test]
    public void RoundingRules_CeilCost_FloorGainMin1()
    {
        Assert.AreEqual(-15, BalanceConfig.CeilCost(-10, 1.47));
        Assert.AreEqual(-15, BalanceConfig.CeilCost(-10, 1.46875));
        Assert.AreEqual(-10, BalanceConfig.CeilCost(-10, 1.0));

        Assert.AreEqual(2, BalanceConfig.FloorGainMin1(5, 0.5));
        Assert.AreEqual(1, BalanceConfig.FloorGainMin1(1, 0.5));
        Assert.AreEqual(0, BalanceConfig.FloorGainMin1(0, 0.5));

        // Half away from zero (bukan banker's rounding)
        Assert.AreEqual(3, BalanceConfig.RoundHalfAwayFromZero(2.5));
        Assert.AreEqual(2, BalanceConfig.RoundHalfAwayFromZero(1.5));
    }

    // =====================================================================
    // 5. GERBANG BAHASA UR-* (termasuk pendamping GX 29/30 & UR-03 dua syarat)
    // =====================================================================

    [Test]
    public void LanguageGates_UR01ToUR04_AndCompanionBypass()
    {
        var state = SimState.CreateNewGame(_cfg);
        state.day = 8; // Senin di luar minggu kedatangan
        state.timeBlock = SimTimeBlock.Siang;
        state.mh = 80;

        // UR-01: LP 44 gagal, LP 45 lolos
        state.lp = 44;
        var ur01Fail = ActivityRules.Resolve(_catalog["UR-01"], state, _cfg);
        Assert.IsFalse(ur01Fail.succeeded);
        Assert.AreEqual(-20, ur01Fail.dMh);

        state.lp = 45;
        var ur01Pass = ActivityRules.Resolve(_catalog["UR-01"], state, _cfg);
        Assert.IsTrue(ur01Pass.succeeded);
        Assert.IsTrue(ur01Pass.marksUr01Done);

        // UR-01 jalur pendamping: LP 5, GX 29 gagal vs GX 30 lolos (Haoran sudah dikenal setelah Hari 8)
        state.lp = 5;
        state.FindRelation(102).affectionState = 0;
        state.FindRelation(102).guanxiScore = 29;
        var compFail = ActivityRules.Resolve(_catalog["UR-01"], state, _cfg, new ActivityChoice { companionNpcId = 102 });
        Assert.IsFalse(compFail.succeeded);

        state.FindRelation(102).guanxiScore = 30;
        var compPass = ActivityRules.Resolve(_catalog["UR-01"], state, _cfg, new ActivityChoice { companionNpcId = 102 });
        Assert.IsTrue(compPass.succeeded);

        // UR-02: LP 19 gagal (EVT_SALAH_MENU, MH -5), LP 20 lolos
        state.lp = 19;
        var ur02Fail = ActivityRules.Resolve(_catalog["UR-02"], state, _cfg);
        Assert.IsFalse(ur02Fail.succeeded);
        Assert.AreEqual("EVT_SALAH_MENU", ur02Fail.failEventCode);
        Assert.AreEqual(-5, ur02Fail.dMh);

        state.lp = 20;
        var ur02Pass = ActivityRules.Resolve(_catalog["UR-02"], state, _cfg);
        Assert.IsTrue(ur02Pass.succeeded);
        Assert.AreEqual(2, ur02Pass.dLang);

        // UR-03: butuh DUA syarat (LP >= 15 DAN AL >= 1)
        state.lp = 15;
        state.appLiteracy = 0;
        Assert.IsFalse(ActivityRules.Resolve(_catalog["UR-03"], state, _cfg).succeeded);

        state.lp = 14;
        state.appLiteracy = 1;
        Assert.IsFalse(ActivityRules.Resolve(_catalog["UR-03"], state, _cfg).succeeded);

        state.lp = 15;
        state.appLiteracy = 1;
        Assert.IsTrue(ActivityRules.Resolve(_catalog["UR-03"], state, _cfg).succeeded);

        // UR-04: saat Sakit, LP 34 gagal (PH +10, tambah hari sakit) vs LP 35 atau pendamping GX 30 lolos (PH +30)
        state.ph = 10; // Sakit
        state.lp = 34;
        state.FindRelation(102).guanxiScore = 29;
        var ur04Fail = ActivityRules.Resolve(_catalog["UR-04"], state, _cfg, new ActivityChoice { companionNpcId = 102 });
        Assert.IsFalse(ur04Fail.succeeded);
        Assert.AreEqual(10, ur04Fail.dPh);
        Assert.IsTrue(ur04Fail.addsSickExtraDay);

        state.FindRelation(102).guanxiScore = 30;
        var ur04CompPass = ActivityRules.Resolve(_catalog["UR-04"], state, _cfg, new ActivityChoice { companionNpcId = 102 });
        Assert.IsTrue(ur04CompPass.succeeded);
        Assert.AreEqual(30, ur04CompPass.dPh);
    }

    // =====================================================================
    // 6. AK-02 LP 29 vs 30 & SO-04 CE 39 vs 40
    // =====================================================================

    [Test]
    public void ActivityModifiers_AK02LowLp_And_SO04HighCe()
    {
        var state = SimState.CreateNewGame(_cfg);
        state.day = 9; // Selasa (hari kerja, luar kedatangan)
        state.timeBlock = SimTimeBlock.Siang;
        state.mh = 80;

        // AK-02 di LP 29 -> AP x0.5 (floor min 1 dari deltaPractice); LP 30 -> penuh
        int baseAk02Ap = _catalog["AK-02"].deltaPractice;
        state.lp = 29;
        var ak02Low = ActivityRules.Resolve(_catalog["AK-02"], state, _cfg);
        Assert.AreEqual(BalanceConfig.FloorGainMin1(baseAk02Ap, _cfg.LabLowLpApMult), ak02Low.dPractice);

        state.lp = 30;
        var ak02Full = ActivityRules.Resolve(_catalog["AK-02"], state, _cfg);
        Assert.AreEqual(baseAk02Ap, ak02Full.dPractice);

        // SO-04 di CE 39 vs 40 -> reduksi Rumor Contribution 0 vs rc_reduce_help (Tabel 3.7, revisi 15 Des;
        // sebelumnya LN reduction 30 vs 50, kini LN tatap muka = 0 di akhir hari)
        state.day = 8; // Senin Siang (bebas, setelah debut Haoran)
        state.FindRelation(102).affectionState = 0;
        state.ce = 39;
        var so04Low = ActivityRules.Resolve(_catalog["SO-04"], state, _cfg, new ActivityChoice { targetNpcId = 102 });
        Assert.AreEqual(0, so04Low.npcDeltas[0].rumorReduction);
        Assert.IsTrue(so04Low.npcDeltas[0].markInteractedToday, "SO-04 adalah tatap muka");

        state.ce = 40;
        var so04High = ActivityRules.Resolve(_catalog["SO-04"], state, _cfg, new ActivityChoice { targetNpcId = 102 });
        Assert.AreEqual(_cfg.RcReduceHelp, so04High.npcDeltas[0].rumorReduction);
    }

    // =====================================================================
    // 7. KETERSEDIAAN (locked slots, weekend, SO-02 limit, Withdrawn, SO-03 stok)
    // =====================================================================

    [Test]
    public void AvailabilityRules_LocksAndLimits()
    {
        var state = SimState.CreateNewGame(_cfg);
        state.mh = 80;

        // Pagi hari kerja (Senin = hari 1): AK-01 terkunci wajib, AK-04 terkunci
        state.day = 1;
        state.timeBlock = SimTimeBlock.Pagi;
        Assert.IsTrue(ActivityRules.Check(_catalog["AK-01"], state, _cfg).isAvailable);
        Assert.IsTrue(ActivityRules.Check(_catalog["AK-01"], state, _cfg).isForcedSlot);
        Assert.IsFalse(ActivityRules.Check(_catalog["AK-04"], state, _cfg).isAvailable);

        // Siang Selasa (hari 2) & Kamis (hari 4): AK-02 terkunci wajib; slot lain terkunci, aksi cepat SO-02 tetap boleh untuk NPC dikenal (104)
        state.day = 2;
        state.timeBlock = SimTimeBlock.Siang;
        Assert.IsTrue(ActivityRules.Check(_catalog["AK-02"], state, _cfg).isForcedSlot);
        Assert.IsFalse(ActivityRules.Check(_catalog["AK-03"], state, _cfg).isAvailable);
        Assert.IsFalse(ActivityRules.Check(_catalog["SO-02"], state, _cfg, 102).isAvailable, "Li Haoran belum dikenal sebelum Hari 8.");
        Assert.IsTrue(ActivityRules.Check(_catalog["SO-02"], state, _cfg, 104).isAvailable);

        // SO-07 hanya akhir pekan Pagi
        state.day = 8; // Senin
        state.timeBlock = SimTimeBlock.Pagi;
        Assert.IsFalse(ActivityRules.Check(_catalog["SO-07"], state, _cfg).isAvailable);
        state.day = 6; // Sabtu
        state.timeBlock = SimTimeBlock.Pagi;
        Assert.IsTrue(ActivityRules.Check(_catalog["SO-07"], state, _cfg).isAvailable);

        // SO-02: 1x/NPC/hari (NPC belum dikenal affection_state < 0 terkunci)
        state.day = 8;
        state.timeBlock = SimTimeBlock.Siang;
        Assert.IsFalse(ActivityRules.Check(_catalog["SO-02"], state, _cfg, 103).isAvailable, "Yang Mei belum dikenal tidak bisa disapa sebelum Hari 4.");
        state.FindRelation(103).affectionState = 0; // Setelah Hari 4 dikenal
        state.FindRelation(102).affectionState = 0; // Setelah Hari 8 debut Haoran dikenal
        Assert.IsTrue(ActivityRules.Check(_catalog["SO-02"], state, _cfg, 102).isAvailable);
        var greetOut = ActivityRules.Resolve(_catalog["SO-02"], state, _cfg, new ActivityChoice { targetNpcId = 102 });
        ActivityRules.ApplyOutcome(state, greetOut, _cfg);
        Assert.IsFalse(ActivityRules.Check(_catalog["SO-02"], state, _cfg, 102).isAvailable);
        Assert.IsTrue(ActivityRules.Check(_catalog["SO-02"], state, _cfg, 103).isAvailable);

        // Menarik Diri (MH < 15): sosial terkunci kecuali SO-02
        state.mh = 14;
        Assert.IsFalse(ActivityRules.Check(_catalog["SO-01"], state, _cfg, 103).isAvailable);
        Assert.IsFalse(ActivityRules.Check(_catalog["SO-03"], state, _cfg, 103).isAvailable);
        Assert.IsTrue(ActivityRules.Check(_catalog["SO-02"], state, _cfg, 103).isAvailable);

        // SO-03 butuh stok camilan >= 1
        state.mh = 80;
        state.snackStock = 1;
        Assert.IsTrue(ActivityRules.Check(_catalog["SO-03"], state, _cfg, 102).isAvailable);
        state.snackStock = 0;
        Assert.IsFalse(ActivityRules.Check(_catalog["SO-03"], state, _cfg, 102).isAvailable);
    }

    // =====================================================================
    // 8. TIDUR AWAL vs BEGADANG & HARI TANPA SOSIAL
    // =====================================================================

    [Test]
    public void EndOfDay_EarlySleepVsLateNight_And_NoSocialPenalty()
    {
        // Tidur awal (PU-01) -> +RestRecoverPh/+RestRecoverMh; dengan interaksi sosial -> tidak kena MH -5
        var sEarly = SimState.CreateNewGame(_cfg);
        sEarly.ph = 50;
        sEarly.mh = 50;
        sEarly.FindRelation(104).interactedToday = true;
        var eodEarly = ActivityRules.AdvanceEndOfDay(sEarly, sleptEarly: true, _cfg);
        Assert.IsFalse(eodEarly.hadNoSocialToday);
        Assert.AreEqual(50 + _cfg.RestRecoverPh, sEarly.ph);
        Assert.AreEqual(50 + _cfg.RestRecoverMh, sEarly.mh);

        // Begadang (Malam dipakai aktivitas) -> +LateRecoverPh/+LateRecoverMh; tanpa sosial -> kena MH -5
        var sLate = SimState.CreateNewGame(_cfg);
        sLate.ph = 50;
        sLate.mh = 50;
        var eodLate = ActivityRules.AdvanceEndOfDay(sLate, sleptEarly: false, _cfg);
        Assert.IsTrue(eodLate.hadNoSocialToday);
        Assert.AreEqual(_cfg.NoSocialDayMhPenalty, eodLate.noSocialMhPenalty);
        Assert.AreEqual(50 + _cfg.LateRecoverPh, sLate.ph);
        Assert.AreEqual(50 + _cfg.NoSocialDayMhPenalty + _cfg.LateRecoverMh, sLate.mh);
        Assert.Greater(_cfg.RestRecoverPh, _cfg.LateRecoverPh, "Tidur awal harus memulihkan PH lebih besar daripada begadang.");
        Assert.Greater(_cfg.RestRecoverMh, _cfg.LateRecoverMh, "Tidur awal harus memulihkan MH lebih besar daripada begadang.");
    }

    [Test]
    public void EndOfDay_SleepRecoveryStopsAtCap_AndNeverLowersStats()
    {
        int cap = _cfg.SleepRecoverCap;
        foreach (bool early in new[] { true, false })
        {
            foreach (int start in new[] { 10, cap - 1, cap, cap + 1, 100 })
            {
                var s = SimState.CreateNewGame(_cfg);
                s.ph = s.mh = start;
                s.FindRelation(104).interactedToday = true;
                var preview = ActivityRules.Resolve(_catalog["PU-01"], s, _cfg);
                ActivityRules.AdvanceEndOfDay(s, early, _cfg);

                int ph = start + (early ? _cfg.RestRecoverPh : _cfg.LateRecoverPh);
                int mh = start + (early ? _cfg.RestRecoverMh : _cfg.LateRecoverMh);
                Assert.AreEqual(System.Math.Max(start, System.Math.Min(cap, ph)), s.ph, $"PH {start}, awal={early}");
                Assert.AreEqual(System.Math.Max(start, System.Math.Min(cap, mh)), s.mh, $"MH {start}, awal={early}");
                if (early) Assert.AreEqual(s.ph - start, preview.dPh, $"Pratinjau PU-01 harus sama dengan hasilnya (PH {start})");
            }
        }

        // Burnout: pemulihan darurat tidak dibatasi, dan pratinjaunya menampilkan angka darurat itu
        var b = SimState.CreateNewGame(_cfg);
        b.ph = 70; b.mh = 0; b.ce = b.at = 50; b.isBurnedOut = true;
        b.FindRelation(104).interactedToday = true;
        var pb = ActivityRules.Resolve(_catalog["PU-01"], b, _cfg);
        ActivityRules.AdvanceEndOfDay(b, true, _cfg);
        Assert.AreEqual((70 + pb.dPh, pb.dMh, 50 + pb.dEtiq, 50 + pb.dTheory), (b.ph, b.mh, b.ce, b.at), "Pratinjau Burnout");
        Assert.Greater(b.ph, cap);
    }

    // =====================================================================
    // 9. JANJI Q11 (ditepati di hari ke-3 -> +5; lewat -> -10)
    // =====================================================================

    [Test]
    public void Promises_KeptWithinDeadline_Vs_BrokenAfterDeadline()
    {
        var state = SimState.CreateNewGame(_cfg);
        state.day = 8;
        state.timeBlock = SimTimeBlock.Malam;
        state.mh = 80;
        var li = state.FindRelation(102);
        li.affectionState = 0;
        li.guanxiScore = 30;

        // Buat janji hari 8 -> tenggat hari 11 (3 hari)
        state.promises.Add(new SimPromise { promiseId = 1, npcId = 102, createdDay = 8, deadlineDay = 11, status = 0 });

        // Ditepati di hari ke-3 (hari 11 Malam agar tidak bentrok kunci AK-02 Kamis Siang) lewat SO-01 (GX +10 + 5 janji = 45)
        state.day = 11;
        state.timeBlock = SimTimeBlock.Malam;
        var so01 = ActivityRules.Resolve(_catalog["SO-01"], state, _cfg, new ActivityChoice { targetNpcId = 102 });
        Assert.IsTrue(so01.valid, "SO-01 pada hari 11 Malam harus valid.");
        ActivityRules.ApplyOutcome(state, so01, _cfg);
        Assert.AreEqual(1, state.promises[0].status);
        Assert.AreEqual(45, li.guanxiScore);

        // Janji kedua: tidak ditepati sampai akhir hari tenggat -> -10 GX
        state.promises.Add(new SimPromise { promiseId = 2, npcId = 103, createdDay = 11, deadlineDay = 14, status = 0 });
        var ym = state.FindRelation(103);
        ym.affectionState = 0;
        ym.guanxiScore = 40;
        ym.interactedToday = true; // agar tidak kena rumor/no-social
        state.day = 14;
        var eod = ActivityRules.AdvanceEndOfDay(state, sleptEarly: true, _cfg);
        Assert.AreEqual(2, state.promises[1].status);
        Assert.Contains(103, eod.brokenPromiseNpcIds);
        Assert.AreEqual(30, ym.guanxiScore);
    }

    // =====================================================================
    // 10. SKEMA DATABASE & SAVE/LOAD KOLOM BARU (terisolasi pada DB temp)
    // =====================================================================

    [Test]
    public void DatabaseMigration_IdempotentAndNewSaveColumnsRoundTrip()
    {
        string tempDir = Path.Combine(Path.GetTempPath(), "survey_mig_test_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);
        string srcDb = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        string testDb = Path.Combine(tempDir, "test_game_database.db");

        try
        {
            File.Copy(srcDb, testDb, true);
            string seedsDir = Path.Combine(Application.dataPath, "Scripts", "Editor", "Seeds");
            string[] seedFiles = {
                Path.Combine(seedsDir, "activities_v1.sql"),
                Path.Combine(seedsDir, "balance_config_v1.sql"),
                Path.Combine(seedsDir, "survey_events_placeholders_v1.sql")
            };

            // Jalankan migrasi 2 kali berturut-turut (harus idempoten tanpa error)
            DatabaseMigrationEditor.ApplySurveyMigrationToDatabase(testDb, seedFiles);
            DatabaseMigrationEditor.ApplySurveyMigrationToDatabase(testDb, seedFiles);

            using (var conn = new SQLiteConnection("Data Source=" + testDb + ";Version=3;"))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM tbl_activities;";
                    // 22 Des 2026: 27 -> 29 karena SO-08 & SO-09 (Tabel 3.7) masuk katalog
                    Assert.AreEqual(29L, Convert.ToInt64(cmd.ExecuteScalar()), "Harus ada 25 aktivitas survei + SO-90 + UR-06 + SO-08 + SO-09 = 29 baris.");

                    cmd.CommandText = "SELECT COUNT(*) FROM tbl_activities WHERE is_survey_derived = 1;";
                    Assert.AreEqual(25L, Convert.ToInt64(cmd.ExecuteScalar()), "Aktivitas turunan survei (is_survey_derived = 1) harus tetap tepat 25 baris.");

                    cmd.CommandText = "SELECT COUNT(*) FROM tbl_balance_config;";
                    Assert.GreaterOrEqual(Convert.ToInt64(cmd.ExecuteScalar()), 60L, "Kunci tbl_balance_config harus terisi.");

                    // Simulasi tulis & baca ulang kolom baru pada tabel save paralel
                    cmd.CommandText = @"
                        INSERT OR REPLACE INTO tbl_save_metadata
                        (slot_id, slot_title, current_day, time_block, ph_snapshot, mh_snapshot, snack_stock, apps_learned)
                        VALUES (99, 'TestSlot', 5, 'Siang', 80, 60, 3, 'WeChat Pay,Alipay');
                        INSERT OR REPLACE INTO tbl_save_player_stats
                        (slot_id, physical_health, mental_health, language_proficiency, cultural_etiquette, academic_theoretical, academic_practical, is_burned_out, app_literacy)
                        VALUES (99, 80, 60, 22, 18, 35, 28, 0, 2);
                        INSERT INTO tbl_save_promises (slot_id, npc_id, created_day, deadline_day, status)
                        VALUES (99, 102, 5, 8, 0);";
                    cmd.ExecuteNonQuery();

                    cmd.CommandText = "SELECT app_literacy FROM tbl_save_player_stats WHERE slot_id = 99;";
                    Assert.AreEqual(2L, Convert.ToInt64(cmd.ExecuteScalar()));

                    cmd.CommandText = "SELECT snack_stock FROM tbl_save_metadata WHERE slot_id = 99;";
                    Assert.AreEqual(3L, Convert.ToInt64(cmd.ExecuteScalar()));

                    cmd.CommandText = "SELECT apps_learned FROM tbl_save_metadata WHERE slot_id = 99;";
                    Assert.AreEqual("WeChat Pay,Alipay", cmd.ExecuteScalar().ToString());

                    cmd.CommandText = "SELECT COUNT(*) FROM tbl_save_promises WHERE slot_id = 99 AND npc_id = 102 AND deadline_day = 8;";
                    Assert.AreEqual(1L, Convert.ToInt64(cmd.ExecuteScalar()));
                }
            }
        }
        finally
        {
            SQLiteConnection.ClearAllPools();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            try { Directory.Delete(tempDir, true); } catch (IOException) { }
        }
    }
}
#endif
