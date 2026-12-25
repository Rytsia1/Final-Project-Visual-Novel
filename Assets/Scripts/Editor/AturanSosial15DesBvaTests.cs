#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>
/// BVA aturan sosial Bab 3 revisi 15 Des 2026 (Persamaan 3.2, 3.3, Tabel 3.5-3.7, Tabel 3.11)
/// dan skenario regresi 60 hari (hasil ditulis ke folder RevisiSosialSimulationExport.OutFolder: regresi_skenario_60hari.txt).
/// Bagian 10: efek rumor Tabel 3.6 dan syarat E1, revisi 22 Des 2026.
/// Semua tes memakai SimState + ActivityRules/SocialRules, jalur yang sama dengan runtime (SocialManager mendelegasikan ke SocialRules).
/// </summary>
[TestFixture]
public class AturanSosial15DesBvaTests
{
    private BalanceConfig _cfg;
    private Dictionary<string, ActivityDefinition> _catalog;

    private const int XB = 101, LH = 102, YM = 103, EA = 104;
    private const int WednesdayDay = 31; // (31 - 1) % 7 == 2 -> Rabu; Siang Rabu tanpa slot terkunci

    [SetUp]
    public void SetUp()
    {
        _cfg = BalanceConfig.CreateDefaults(suppressWarnings: true);
        _catalog = ActivityDefinition.CreateDefaultV1Catalog();
        NpcPresence.ResetToDefault();
    }

    // ------------------------------------------------------------------
    // Helper
    // ------------------------------------------------------------------

    private SimState NewAllKnownState(int day)
    {
        var s = SimState.CreateNewGame(_cfg);
        foreach (var r in s.relations) if (r.affectionState < 0) r.affectionState = 0;
        s.day = day;
        s.timeBlock = SimTimeBlock.Siang;
        return s;
    }

    private ActivityOutcome Do(SimState s, string code, ActivityChoice ch = null)
    {
        var outc = ActivityRules.Resolve(_catalog[code], s, _cfg, ch);
        if (outc.valid) ActivityRules.ApplyOutcome(s, outc, _cfg);
        return outc;
    }

    private ActivityOutcome So02(SimState s, int npcId) =>
        Do(s, "SO-02", new ActivityChoice { targetNpcId = npcId, weChatChoices = WeChatMessageChoices.PoliteDefault });

    private static int FirstWorkdayFrom(int day)
    {
        while (!CalendarDays.IsWorkday(day)) day++;
        return day;
    }

    private SocialEndOfDayResult Eod(SimState s) =>
        SocialRules.ProcessEndOfDay(s.relations, s.day, s.rumorLevel3ExplodedOnce, _cfg);

    // ------------------------------------------------------------------
    // 1. SO-02: DS 2 / 3 / 4
    // ------------------------------------------------------------------

    [TestCase(2, false)]
    [TestCase(3, true)]
    [TestCase(4, true)]
    public void So02_DsBoundary_EffectiveAndDsReset(int ds, bool expectEffective)
    {
        var s = NewAllKnownState(WednesdayDay);
        var ea = s.FindRelation(EA);
        ea.guanxiScore = 10;
        ea.lonelinessMeter = 40;
        ea.daysSinceLastInteract = ds;

        var outc = So02(s, EA);
        Assert.IsTrue(outc.valid, outc.blockReason);
        Assert.AreEqual(!expectEffective, outc.so02Ineffective);
        Assert.AreEqual(expectEffective ? 15 : 10, ea.guanxiScore, "GX +5 hanya bila efektif");
        Assert.AreEqual(expectEffective ? 0 : ds, ea.daysSinceLastInteract, "DS direset hanya bila efektif");
        Assert.IsFalse(ea.interactedToday, "SO-02 bukan tatap muka");
        if (!expectEffective) StringAssert.Contains(SocialRules.So02IneffectiveNote, outc.summaryNote);

        Eod(s);
        Assert.AreEqual(expectEffective ? 35 : 45, ea.lonelinessMeter, "Efektif: LN -5; tidak efektif: NPC hadir tanpa kontak LN +5");
        Assert.AreEqual(expectEffective ? 0 : ds + 1, ea.daysSinceLastInteract);
    }

    // ------------------------------------------------------------------
    // 2. Batas Guanxi SO-02: 24 / 25 / 26
    // ------------------------------------------------------------------

    [TestCase(24, 25)]
    [TestCase(25, 25)]
    [TestCase(26, 26)]
    public void So02_GuanxiCap_NeverAbove25_NeverLowered(int gxBefore, int gxAfter)
    {
        var s = NewAllKnownState(WednesdayDay);
        var lh = s.FindRelation(LH);
        lh.guanxiScore = gxBefore;
        lh.daysSinceLastInteract = 3;

        var outc = So02(s, LH);
        Assert.IsTrue(outc.valid, outc.blockReason);
        Assert.IsFalse(outc.so02Ineffective);
        Assert.AreEqual(gxAfter, lh.guanxiScore);
        Assert.AreEqual(0, lh.daysSinceLastInteract, "Tetap efektif (DS reset) walau GX sudah di batas");
    }

    [Test]
    public void So02_ToXiangBai_EtiquettePenaltyAppliesEvenWhenIneffective()
    {
        var s = NewAllKnownState(WednesdayDay);
        var xb = s.FindRelation(XB);
        xb.guanxiScore = 20;
        xb.daysSinceLastInteract = 0; // tidak efektif
        int ceBefore = s.ce;

        var rude = new WeChatMessageChoices { useCasualNi = true };
        var outc = Do(s, "SO-02", new ActivityChoice { targetNpcId = XB, weChatChoices = rude });
        Assert.IsTrue(outc.valid, outc.blockReason);
        Assert.IsTrue(outc.so02Ineffective);
        Assert.AreEqual(20 + _cfg.WeChatNiPenalty, xb.guanxiScore, "Modifier D tetap berlaku pada pesan tidak efektif");
        Assert.AreEqual(ceBefore, s.ce, "Tidak ada bonus CE saat tidak efektif");

        // Pesan sopan & efektif ke Xiang Bai: GX +5 (dibatasi 25) dan CE +wechat_pass_ce_greet
        var s2 = NewAllKnownState(WednesdayDay);
        var xb2 = s2.FindRelation(XB);
        xb2.guanxiScore = 20;
        xb2.daysSinceLastInteract = 3;
        int ce2 = s2.ce;
        So02(s2, XB);
        Assert.AreEqual(25, xb2.guanxiScore);
        Assert.AreEqual(ce2 + _cfg.WeChatPassCeGreet, s2.ce);
    }

    [Test]
    public void So02AndLecture_DoNotCountAsSocialForNoSocialMhPenalty()
    {
        var s = NewAllKnownState(WednesdayDay);
        s.FindRelation(EA).daysSinceLastInteract = 5;
        So02(s, EA);
        var eod = ActivityRules.AdvanceEndOfDay(s, true, _cfg);
        Assert.IsTrue(eod.hadNoSocialToday, "SO-02 efektif tidak menghapus penalti hari tanpa sosial");

        int wd = FirstWorkdayFrom(29);
        var s2 = NewAllKnownState(wd);
        s2.timeBlock = SimTimeBlock.Pagi;
        Assert.IsTrue(Do(s2, "AK-01").valid);
        var eod2 = ActivityRules.AdvanceEndOfDay(s2, true, _cfg);
        Assert.IsTrue(eod2.hadNoSocialToday, "AK-01 tidak menghapus penalti hari tanpa sosial");
    }

    // ------------------------------------------------------------------
    // 3. NPC AWAY: LN tetap, DS tetap naik
    // ------------------------------------------------------------------

    [Test]
    public void Away_LonelinessFrozen_DaysSinceStillIncreases()
    {
        var s = NewAllKnownState(20); // Yang Mei AWAY Hari 18-24
        Assert.IsTrue(NpcPresence.IsAway(YM, 20));
        var ym = s.FindRelation(YM);
        ym.lonelinessMeter = 40;
        ym.daysSinceLastInteract = 5;

        Eod(s);
        Assert.AreEqual(40, ym.lonelinessMeter);
        Assert.AreEqual(6, ym.daysSinceLastInteract);
    }

    // ------------------------------------------------------------------
    // 4. AK-01: LN Xiang Bai turun tanpa reset DS; hari sakit / bolos tidak dihitung
    // ------------------------------------------------------------------

    [Test]
    public void Lecture_ReducesXiangBaiLoneliness_WithoutDsReset()
    {
        int wd = FirstWorkdayFrom(29);
        var s = NewAllKnownState(wd);
        s.timeBlock = SimTimeBlock.Pagi;
        var xb = s.FindRelation(XB);
        xb.lonelinessMeter = 30;
        xb.daysSinceLastInteract = 4;

        var outc = Do(s, "AK-01");
        Assert.IsTrue(outc.valid, outc.blockReason);
        Assert.AreEqual(IndirectContact.Lecture, xb.indirectContactToday);
        Assert.IsFalse(xb.interactedToday);

        Eod(s);
        Assert.AreEqual(25, xb.lonelinessMeter);
        Assert.AreEqual(5, xb.daysSinceLastInteract, "AK-01 tidak mereset DS");
    }

    [Test]
    public void Lecture_SickOrTruantDay_NotCounted()
    {
        int wd = FirstWorkdayFrom(29);
        var s = NewAllKnownState(wd);
        s.timeBlock = SimTimeBlock.Pagi;
        s.ph = _cfg.SickPhBelow - 5; // Sakit
        var xb = s.FindRelation(XB);
        xb.lonelinessMeter = 30;
        xb.daysSinceLastInteract = 4;

        Assert.IsFalse(ActivityRules.Check(_catalog["AK-01"], s, _cfg).isAvailable, "Saat sakit AK-01 diganti pilihan izin");
        var bolos = Do(s, "IZ-03");
        Assert.IsTrue(bolos.valid, bolos.blockReason);
        Assert.AreEqual(IndirectContact.None, xb.indirectContactToday);
        Assert.AreEqual(_cfg.BolosRumor, xb.rumorContribution, "IZ-03 menambah RC +bolos_rumor");

        Eod(s);
        Assert.AreEqual(35, xb.lonelinessMeter, "Bolos: Xiang Bai hadir tanpa kontak -> LN +5");
        Assert.AreEqual(5, xb.daysSinceLastInteract);
    }

    // ------------------------------------------------------------------
    // 5. RC mulai naik saat LN 89 / 90 / 91 (dicek setelah LN diperbarui)
    // ------------------------------------------------------------------

    [TestCase(89, 0)]
    [TestCase(90, 5)]
    [TestCase(91, 5)]
    public void RumorContribution_StartsAtLn90(int lnAfterUpdate, int expectedRc)
    {
        var s = NewAllKnownState(WednesdayDay);
        var ea = s.FindRelation(EA);
        ea.lonelinessMeter = lnAfterUpdate - _cfg.LnDailyChange; // hadir tanpa kontak -> +R
        Eod(s);
        Assert.AreEqual(lnAfterUpdate, ea.lonelinessMeter);
        Assert.AreEqual(expectedRc, ea.rumorContribution);
    }

    // ------------------------------------------------------------------
    // 6. Level rumor dari RC tertinggi: 0 / 1 / 39 / 40 / 99 / 100
    // ------------------------------------------------------------------

    [TestCase(0, 0)]
    [TestCase(1, 1)]
    [TestCase(39, 1)]
    [TestCase(40, 2)]
    [TestCase(99, 2)]
    [TestCase(100, 3)]
    public void RumorLevel_FromMaxRc(int maxRc, int expectedLevel)
    {
        Assert.AreEqual(expectedLevel, SocialRules.RumorLevelFromMaxRc(maxRc, false, _cfg));

        // Melalui akhir hari: RC tertinggi yang dihitung, bukan jumlahnya
        var s = NewAllKnownState(WednesdayDay);
        foreach (var r in s.relations) r.interactedToday = true; // LN 0, tidak ada RC baru
        s.FindRelation(LH).rumorContribution = maxRc;
        s.FindRelation(YM).rumorContribution = Math.Min(maxRc, 30);
        var res = Eod(s);
        Assert.AreEqual(expectedLevel, res.newRumorLevel);
    }

    // ------------------------------------------------------------------
    // 7. Ledakan hanya sekali; RC kembali ke 100 setelah ledakan -> level tetap 2
    // ------------------------------------------------------------------

    [Test]
    public void Explosion_OnlyOnce_ThenLevelCappedAt2()
    {
        var s = NewAllKnownState(WednesdayDay);
        foreach (var r in s.relations) { r.guanxiScore = 40; r.interactedToday = true; }
        s.FindRelation(EA).rumorContribution = 100;
        s.FindRelation(LH).rumorContribution = 30;
        int explosionDay = s.day;

        var eod = ActivityRules.AdvanceEndOfDay(s, true, _cfg);
        Assert.IsTrue(eod.rumorExplosionTriggered);
        Assert.AreEqual(3, s.globalRumorLevel);
        Assert.IsTrue(s.rumorLevel3ExplodedOnce);
        Assert.AreEqual(explosionDay + _cfg.RumorExplodeSocialLockDays, s.socialLockUntilDay);
        Assert.IsTrue(s.relations.All(r => r.rumorContribution == 0), "Semua RC = 0 setelah ledakan");
        Assert.IsTrue(s.relations.All(r => r.guanxiScore == 40 + _cfg.RumorExplodeGxPenalty), "Semua Guanxi -15");

        // Efek MH ledakan berasal dari fungsi bersama
        var probe = NewAllKnownState(WednesdayDay);
        probe.FindRelation(EA).rumorContribution = 100;
        Assert.AreEqual(_cfg.RumorExplodeMhPenalty, SocialRules.ProcessEndOfDay(probe.relations, probe.day, false, _cfg).dMh);

        // RC naik lagi ke 100: tidak ada ledakan kedua, level maksimal 2
        foreach (var r in s.relations) r.interactedToday = true;
        s.FindRelation(EA).rumorContribution = 100;
        var eod2 = ActivityRules.AdvanceEndOfDay(s, true, _cfg);
        Assert.IsFalse(eod2.rumorExplosionTriggered);
        Assert.AreEqual(2, s.globalRumorLevel);
        Assert.AreEqual(100, s.FindRelation(EA).rumorContribution, "RC boleh tetap 100 tanpa ledakan kedua");
    }

    [Test]
    public void Explosion_LocksSocialActivitiesForThreeDays()
    {
        var s = NewAllKnownState(WednesdayDay);
        s.FindRelation(EA).rumorContribution = 100;
        int explosionDay = s.day;
        ActivityRules.AdvanceEndOfDay(s, true, _cfg);

        for (int d = explosionDay + 1; d <= explosionDay + 4; d++)
        {
            s.day = d;
            s.timeBlock = SimTimeBlock.Malam;
            var so01 = ActivityRules.Check(_catalog["SO-01"], s, _cfg, EA);
            var so02 = ActivityRules.Check(_catalog["SO-02"], s, _cfg, EA);
            bool locked = d <= explosionDay + _cfg.RumorExplodeSocialLockDays;
            Assert.AreEqual(locked, (so01.reason ?? "").Contains("Rumor meledak"), $"SO-01 Hari {d}: {so01.reason}");
            Assert.AreEqual(locked, (so02.reason ?? "").Contains("Rumor meledak"), $"SO-02 Hari {d}: {so02.reason}");
        }
    }

    // ------------------------------------------------------------------
    // 8. Telepon malam: RC -20, LN dan DS tidak berubah (aturan; aktivitasnya SO-09, lihat bagian 11)
    // ------------------------------------------------------------------

    [Test]
    public void PhoneCall_ReducesRc20_LnAndDsUnchanged()
    {
        var s = NewAllKnownState(WednesdayDay);
        var lh = s.FindRelation(LH);
        lh.rumorContribution = 50;
        lh.lonelinessMeter = 40;
        lh.daysSinceLastInteract = 2;

        SocialRules.ApplyRelationDelta(lh, new NpcRelationDelta { npcId = LH, rumorReduction = _cfg.RcReducePhone });
        Assert.AreEqual(30, lh.rumorContribution);
        Assert.AreEqual(40, lh.lonelinessMeter);
        Assert.AreEqual(2, lh.daysSinceLastInteract);
        Assert.IsFalse(lh.interactedToday);
        Assert.AreEqual(IndirectContact.None, lh.indirectContactToday);

        Assert.AreEqual(0, SocialRules.ReduceRumor(10, _cfg.RcReducePhone), "RC tidak di bawah 0");
    }

    [Test]
    public void MealSo01_ReducesRc30_AndIsFaceToFace()
    {
        var s = NewAllKnownState(WednesdayDay);
        var ym = s.FindRelation(YM);
        ym.rumorContribution = 45;
        ym.lonelinessMeter = 70;
        ym.daysSinceLastInteract = 6;

        var outc = Do(s, "SO-01", new ActivityChoice { targetNpcId = YM });
        Assert.IsTrue(outc.valid, outc.blockReason);
        Assert.AreEqual(15, ym.rumorContribution);
        Assert.IsTrue(ym.interactedToday);
        Eod(s);
        Assert.AreEqual(0, ym.lonelinessMeter);
        Assert.AreEqual(0, ym.daysSinceLastInteract);
    }

    // ------------------------------------------------------------------
    // 9. Ending Tabel 3.11: batas G (1/2), J (2/3), R (1/2), lulus/gagal UAS
    // ------------------------------------------------------------------

    [TestCase(2, 3, 1, true, EndingRules.E1, TestName = "Ending_E1_AllBoundariesMet")]
    [TestCase(1, 3, 1, true, EndingRules.E2, TestName = "Ending_G1_IsE2")]
    [TestCase(2, 2, 1, true, EndingRules.E2, TestName = "Ending_J2_IsE2")]
    [TestCase(2, 3, 2, true, EndingRules.E3, TestName = "Ending_R2_IsE3")]
    [TestCase(2, 3, 1, false, EndingRules.E2, TestName = "Ending_UasFail_IsE2")]
    [TestCase(0, 5, 0, true, EndingRules.E3, TestName = "Ending_G0_IsE3")]
    [TestCase(1, 0, 0, false, EndingRules.E2, TestName = "Ending_G1_R0_IsE2")]
    public void Ending_Table311(int g, int j, int r, bool uas, string expected)
    {
        Assert.AreEqual(expected, EndingRules.Select(new EndingInputs { g = g, j = j, r = r, uasPassed = uas }, _cfg));
    }

    [Test]
    public void Ending_InputsFromState()
    {
        var s = NewAllKnownState(60);
        s.FindRelation(XB).guanxiScore = 49;
        s.FindRelation(LH).guanxiScore = 50;
        s.FindRelation(YM).guanxiScore = 80;
        s.FindRelation(EA).guanxiScore = 10;
        Assert.AreEqual(2, EndingRules.CountG(s.relations, _cfg));

        s.promises.Add(new SimPromise { status = 1 });
        s.promises.Add(new SimPromise { status = 1 });
        s.promises.Add(new SimPromise { status = 2 });
        s.promises.Add(new SimPromise { status = 0 });
        Assert.AreEqual(1, EndingRules.PromiseBalance(s.promises));

        Assert.IsTrue(EndingRules.IsUasPassed(_cfg.UasPassTheory, _cfg.UasPassPractice, _cfg));
        Assert.IsFalse(EndingRules.IsUasPassed(_cfg.UasPassTheory - 1, _cfg.UasPassPractice, _cfg));
        Assert.IsFalse(EndingRules.IsUasPassed(_cfg.UasPassTheory, _cfg.UasPassPractice - 1, _cfg));

        var flags = new HashSet<string> { "ea1_done", "ea2_done", "ea3_done", "lh1_done" };
        Assert.AreEqual(EndingRules.ArcTuntas, EndingRules.ArcStatus(EA, flags.Contains));
        Assert.AreEqual(EndingRules.ArcSebagian, EndingRules.ArcStatus(LH, flags.Contains));
        Assert.AreEqual(EndingRules.ArcTerlewat, EndingRules.ArcStatus(YM, flags.Contains));
    }

    // ------------------------------------------------------------------
    // 10. Efek rumor Tabel 3.6 & syarat E1 (revisi 22 Des 2026)
    // ------------------------------------------------------------------

    /// <summary>RC tertinggi yang menghasilkan level rumor 0..3 pada evaluasi akhir hari.</summary>
    private static int RcForLevel(int level) => new[] { 0, 1, 40, 100 }[level];

    [TestCase(0, 0, 0, 0)]
    [TestCase(1, -1, 0, 0)]
    [TestCase(2, -1, -1, -1)]
    [TestCase(3, -15, 0, -10)]
    public void Rumor_DailyEffectPerLevel_Table36(int level, int dGx, int dPh, int dMh)
    {
        var s = NewAllKnownState(WednesdayDay);
        foreach (var r in s.relations) { r.guanxiScore = 40; r.interactedToday = true; }
        s.FindRelation(LH).rumorContribution = RcForLevel(level);

        var res = Eod(s);
        Assert.AreEqual(level, res.newRumorLevel);
        foreach (var r in s.relations) Assert.AreEqual(40 + dGx, r.guanxiScore, $"Guanxi NPC {r.npcId}");
        Assert.AreEqual(dPh, res.dPh, "PH");
        Assert.AreEqual(dMh, res.dMh, "MH");
    }

    [Test]
    public void Rumor_Level1_GuanxiFloorZero_UnknownNpcUntouched()
    {
        var s = SimState.CreateNewGame(_cfg);
        s.day = WednesdayDay;
        var ea = s.FindRelation(EA);
        var ym = s.FindRelation(YM);
        ea.interactedToday = true;
        ea.guanxiScore = 0;
        ea.rumorContribution = 1;
        ym.affectionState = -1;
        ym.guanxiScore = 10;

        Assert.AreEqual(1, Eod(s).newRumorLevel);
        Assert.AreEqual(0, ea.guanxiScore, "Guanxi tidak di bawah 0");
        Assert.AreEqual(10, ym.guanxiScore, "NPC belum dikenal dilewati");
        Assert.Less(ym.affectionState, 0);
    }

    [TestCase("SO-01", 1, 5)]
    [TestCase("SO-01", 2, 2)] // floor(5 x 0,5)
    [TestCase("SO-03", 1, 3)]
    [TestCase("SO-03", 2, 1)]
    [TestCase("AK-03", 2, 5)] // nonsosial tidak terpengaruh
    public void Rumor_SocialCeGain_HalvedOnlyAtLevel2(string code, int level, int expectedCe)
    {
        _catalog["AK-03"].deltaEtiq = 5; // katalog v1 tidak punya aktivitas nonsosial dengan gain CE
        var s = NewAllKnownState(WednesdayDay);
        s.globalRumorLevel = level;
        var outc = ActivityRules.Resolve(_catalog[code], s, _cfg, new ActivityChoice { targetNpcId = EA });
        Assert.IsTrue(outc.valid, outc.blockReason);
        Assert.AreEqual(expectedCe, outc.dEtiq);
    }

    [TestCase(-3, -3)]
    [TestCase(0, 0)]
    [TestCase(1, 1)]
    public void Rumor_SocialCeGain_NonPositiveUnchanged_MinOne(int ce, int expected)
    {
        Assert.AreEqual(expected, SocialRules.SocialCeGain(ce, 2, _cfg));
    }

    [TestCase(9001, "Event Uji", 19, 1, true)]
    [TestCase(9001, "Event Uji", 20, 1, true)]
    [TestCase(9001, "Event Uji", 21, 1, true)]
    [TestCase(9001, "Event Uji", 19, 2, true)]
    [TestCase(9001, "Event Uji", 20, 2, false)]
    [TestCase(9001, "Event Uji", 21, 2, false)]
    [TestCase(1502, "ST-MS3A: Krisis Tengah", 21, 2, true)]
    [TestCase(1522, "ST-MS5A: Presentasi Akhir", 21, 2, true)]
    [TestCase(1515, "fb_ST-EA1: Yang Selalu Hadir (Terlewat)", 21, 2, true)]
    [TestCase(1535, "fb_ST-YM1: Ruang Latihan (Terlewat)", 21, 2, true)]
    public void Rumor_EventGuanxiLock_RuntimeAndSimulationAgree(int eventId, string title, int minGuanxi, int level, bool eligible)
    {
        var s = NewAllKnownState(WednesdayDay);
        s.globalRumorLevel = level;
        s.FindRelation(EA).guanxiScore = 90;
        var simEvent = new SimEventDef { eventId = eventId, eventTitle = title, npcId = EA, minGuanxi = minGuanxi };
        Assert.AreEqual(eligible, SimEventRunner.EvaluateEventConditions(simEvent, new SimEventRuntime { state = s, cfg = _cfg }), "Simulasi");

        var host = new GameObject("RumorLockTest_Host");
        try
        {
            host.SetActive(false);
            var ctx = new EventEvaluationContext { currentDay = WednesdayDay, globalRumorLevel = level, config = _cfg };
            ctx.npcRelations[EA] = (90, 3);
            var gameEvent = new GameEvent
            {
                eventId = eventId, eventTitle = title, npcId = EA, minDay = 1, maxDay = 60,
                timeBlock = "Any", dayType = "Any", minGuanxi = minGuanxi
            };
            Assert.AreEqual(eligible, host.AddComponent<EventManager>().EvaluateConditions(gameEvent, ctx), "Runtime");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(host);
        }
    }

    [TestCase(0, 1, "Kamu merasa ada yang membicarakanmu di belakang…")]
    [TestCase(1, 2, "Beberapa teman menghindarimu saat makan siang.")]
    [TestCase(0, 2, "Beberapa teman menghindarimu saat makan siang.")]
    [TestCase(1, 1, null)]
    [TestCase(2, 2, null)]
    [TestCase(2, 1, null)]
    [TestCase(1, 0, null)]
    [TestCase(2, 3, null)]
    public void Rumor_ToastOnlyWhenLevelRises(int before, int after, string expected)
    {
        Assert.AreEqual(expected, SocialRules.RumorRiseMessage(before, after));
    }

    // Event 4 (Peringatan Dini Edelweiss, NPC Pemandu): mengikuti rumor, bukan kedekatan. Baris dibaca dari DB gim.
    [TestCase(15, 0, 80, false, TestName = "EdelweissWarning_NoRumor_No")]
    [TestCase(15, 1, 80, true, TestName = "EdelweissWarning_Rumor1_Yes")]
    [TestCase(15, 2, 80, true, TestName = "EdelweissWarning_Rumor2_Yes")]
    [TestCase(15, 1, 0, true, TestName = "EdelweissWarning_Guanxi0_Yes")]
    [TestCase(15, 1, 29, true, TestName = "EdelweissWarning_Guanxi29_Yes")]
    [TestCase(1, 1, 0, true, TestName = "EdelweissWarning_Day1_Yes")]
    [TestCase(21, 1, 0, true, TestName = "EdelweissWarning_Day21_Yes")]
    [TestCase(60, 1, 0, true, TestName = "EdelweissWarning_Day60_Yes")]
    [TestCase(25, 1, 0, false, TestName = "EdelweissWarning_UtsMarkerDay_Waits")]
    [TestCase(26, 1, 0, true, TestName = "EdelweissWarning_DayAfterUtsMarker_Yes")]
    [TestCase(50, 1, 0, false, TestName = "EdelweissWarning_WinterMarkerDay_Waits")]
    [TestCase(54, 1, 0, false, TestName = "EdelweissWarning_UasMarkerDay_Waits")]
    public void EdelweissWarning_FollowsRumor_RuntimeAndSimulationAgree(int day, int rumor, int guanxi, bool eligible)
    {
        string db = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        int affection = guanxi >= 80 ? 3 : 0;

        var s = NewAllKnownState(day);
        s.timeBlock = SimTimeBlock.Pagi;
        s.globalRumorLevel = rumor;
        s.FindRelation(EA).guanxiScore = guanxi;
        s.FindRelation(EA).affectionState = affection;
        var simEvent = SimEventDatasetLoader.LoadFromSqliteFile(db).eventsById[4];
        Assert.AreEqual(eligible, SimEventRunner.EvaluateEventConditions(simEvent, new SimEventRuntime { state = s, cfg = _cfg }), "Simulasi");

        var dt = new DataTable();
        using (var conn = new SQLiteConnection("Data Source=" + db + ";Version=3;Read Only=True;"))
        using (var da = new SQLiteDataAdapter("SELECT * FROM tbl_events WHERE event_id = 4;", conn)) da.Fill(dt);
        var host = new GameObject("EdelweissWarningTest_Host");
        try
        {
            host.SetActive(false);
            var ctx = new EventEvaluationContext { currentDay = day, currentTimeBlock = TimeBlock.Pagi, globalRumorLevel = rumor, config = _cfg };
            ctx.npcRelations[EA] = (guanxi, affection);
            Assert.AreEqual(eligible, host.AddComponent<EventManager>().EvaluateConditions(GameEvent.FromDataRow(dt.Rows[0]), ctx), "Runtime");
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(host);
        }
    }

    [TestCase(SurveyArchetype.PureAcademic, true)]
    [TestCase(SurveyArchetype.Penyendiri, true)]
    [TestCase(SurveyArchetype.Balanced, false)]
    public void EdelweissWarning_60Days_OnceAfterRumorBeforeExplosion(SurveyArchetype arc, bool getsRumor)
    {
        var dataset = SimEventDatasetLoader.LoadFromSqliteFile(Path.Combine(Application.streamingAssetsPath, "game_database.db"));
        var r = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, dataset);
        var days = r.eventLog.Where(x => x.eventId == 4).Select(x => x.day).ToList();

        Assert.AreEqual(getsRumor, r.firstDayRumorLevel[1] > 0, "Prasyarat skenario: profil ini kena rumor atau tidak");
        Assert.AreEqual(getsRumor ? 1 : 0, days.Count, "Jumlah peringatan");
        if (!getsRumor) return;
        Assert.Greater(days[0], r.firstDayRumorLevel[1], "Level rumor dihitung di akhir hari, jadi peringatan paling cepat pagi berikutnya");
        Assert.Greater(r.rumorExplosionDay, days[0], "Peringatan harus datang sebelum ledakan");
    }

    [TestCase(false, 1, EndingRules.E1, TestName = "Ending_NeverExploded_IsE1")]
    [TestCase(true, 1, EndingRules.E2, TestName = "Ending_Exploded_IsE2NotE3")]
    [TestCase(true, 2, EndingRules.E3, TestName = "Ending_ExplodedAndR2_IsE3")]
    public void Ending_E1RequiresNoExplosion(bool exploded, int r, string expected)
    {
        var x = new EndingInputs { g = 2, j = 3, r = r, uasPassed = true, rumorExploded = exploded };
        Assert.AreEqual(expected, EndingRules.Select(x, _cfg));
    }

    /// <summary>
    /// SaveManager.SaveGame/LoadGame asli di atas salinan DB sementara. Semua singleton runtime diganti
    /// sementara lewat reflection supaya DB pemain di persistentDataPath tidak pernah disentuh.
    /// </summary>
    [Test]
    public void SaveLoad_KeepsRumorExplodedFlag_AndEndingReadsIt()
    {
        const BindingFlags StaticField = BindingFlags.Static | BindingFlags.NonPublic;
        const int Slot = 97;
        var types = new[]
        {
            typeof(DatabaseManager), typeof(GameManager), typeof(PlayerStats), typeof(SocialManager), typeof(FlagManager),
            typeof(EventManager), typeof(PromiseManager), typeof(TelemetryLogger), typeof(DialogueBacklogManager),
            typeof(ActivityCatalog), typeof(SaveManager), typeof(RelationshipProgressionManager)
        };
        string dir = Path.Combine(Path.GetTempPath(), "rumor_save_test_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        string db = Path.Combine(dir, "game_database.db");
        File.Copy(Path.Combine(Application.streamingAssetsPath, "game_database.db"), db);

        var previous = types.ToDictionary(t => t, t => t.GetField("_instance", StaticField).GetValue(null));
        var host = new GameObject("RumorSaveLoadTest_Host");
        host.SetActive(false); // Awake tidak berjalan
        try
        {
            foreach (var t in types)
            {
                var c = host.AddComponent(t);
                if (t == typeof(DatabaseManager)) t.GetField("dbPath", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(c, db);
                t.GetField("_instance", StaticField).SetValue(null, c);
            }
            var flags = host.GetComponent<FlagManager>();
            var save = host.GetComponent<SaveManager>();
            var endings = host.GetComponent<RelationshipProgressionManager>();

            Assert.IsFalse(endings.BuildEndingInputs().rumorExploded, "Permainan baru belum pernah meledak");
            flags.SetFlag(SocialManager.FlagRumorExploded, 1, "uji");
            Assert.IsTrue(save.SaveGame(Slot, "Uji Rumor"));

            flags.SetFlag(SocialManager.FlagRumorExploded, 0, "uji");
            Assert.IsFalse(endings.BuildEndingInputs().rumorExploded);

            Assert.IsTrue(save.LoadGame(Slot));
            Assert.IsTrue(flags.HasFlag(SocialManager.FlagRumorExploded, 1), "Flag rumor_exploded harus pulih dari slot");
            Assert.IsTrue(endings.BuildEndingInputs().rumorExploded, "Ending membaca flag hasil load");
        }
        finally
        {
            host.GetComponent<DatabaseManager>()?.CloseConnection();
            foreach (var kv in previous) kv.Key.GetField("_instance", StaticField).SetValue(null, kv.Value);
            UnityEngine.Object.DestroyImmediate(host);
            System.Data.SQLite.SQLiteConnection.ClearAllPools();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            try { Directory.Delete(dir, true); } catch (IOException) { }
        }
    }

    // ------------------------------------------------------------------
    // 11. SO-08 Berbicara Singkat & SO-09 Telepon Malam (Tabel 3.7, 22 Des 2026)
    // ------------------------------------------------------------------

    private SimState NewAllKnownAtNight(int day)
    {
        var s = NewAllKnownState(day);
        s.timeBlock = SimTimeBlock.Malam;
        return s;
    }

    private static ActivityChoice To(int npcId) => new ActivityChoice { targetNpcId = npcId };

    [TestCase(0, 0)]
    [TestCase(14, 0)]
    [TestCase(15, 0)]
    [TestCase(16, 1)]
    [TestCase(100, 85)]
    public void So08_ReducesRc15_AlsoForXiangBai(int rc, int expected)
    {
        foreach (int npc in new[] { XB, LH })
        {
            var s = NewAllKnownState(WednesdayDay);
            s.FindRelation(npc).rumorContribution = rc;
            var outc = Do(s, "SO-08", To(npc));
            Assert.IsTrue(outc.valid, outc.blockReason);
            Assert.AreEqual(1, outc.slotsUsed, "1 slot waktu (Siang)");
            Assert.AreEqual(expected, s.FindRelation(npc).rumorContribution, $"NPC {npc}");
        }
    }

    [Test]
    public void So08_XiangBai35_ThreeTalksClearRumorToLevel0()
    {
        var s = NewAllKnownState(WednesdayDay);
        s.FindRelation(XB).rumorContribution = 35; // PureSocial setelah gagal UTS
        foreach (int expected in new[] { 20, 5, 0 })
        {
            Do(s, "SO-08", To(XB));
            Assert.AreEqual(expected, s.FindRelation(XB).rumorContribution);
        }
        Assert.AreEqual(0, Eod(s).newRumorLevel);
    }

    [Test]
    public void So08_IsFaceToFace_LnZeroAndDsReset_OnlyRumorAndSlotCost()
    {
        var s = NewAllKnownState(WednesdayDay);
        var xb = s.FindRelation(XB);
        xb.lonelinessMeter = 70;
        xb.daysSinceLastInteract = 9;
        int ph = s.ph, mh = s.mh, ce = s.ce, gx = xb.guanxiScore;
        Do(s, "SO-08", To(XB));
        Assert.AreEqual(new[] { ph, mh, ce, gx }, new[] { s.ph, s.mh, s.ce, xb.guanxiScore }, "Buku tidak memberi delta stat/Guanxi");
        Eod(s);
        Assert.AreEqual(0, xb.lonelinessMeter);
        Assert.AreEqual(0, xb.daysSinceLastInteract);
    }

    [TestCase(0, 0)]
    [TestCase(19, 0)]
    [TestCase(20, 0)]
    [TestCase(21, 1)]
    [TestCase(100, 80)]
    public void So09_ReducesRc20(int rc, int expected)
    {
        var s = NewAllKnownAtNight(WednesdayDay);
        s.FindRelation(LH).rumorContribution = rc;
        var outc = Do(s, "SO-09", To(LH));
        Assert.IsTrue(outc.valid, outc.blockReason);
        Assert.AreEqual(1, outc.slotsUsed, "1 slot waktu (Malam)");
        Assert.AreEqual(expected, s.FindRelation(LH).rumorContribution);
    }

    [Test]
    public void So09_LnAndDsSameAsNoContact_AndRcRisesAgainAtLn90()
    {
        var called = NewAllKnownAtNight(WednesdayDay);
        var ignored = NewAllKnownAtNight(WednesdayDay);
        foreach (var s in new[] { called, ignored })
        {
            var r = s.FindRelation(LH);
            r.lonelinessMeter = 90;
            r.daysSinceLastInteract = 18;
            r.rumorContribution = 50;
        }
        Do(called, "SO-09", To(LH));
        Assert.AreEqual(90, called.FindRelation(LH).lonelinessMeter);
        Assert.AreEqual(18, called.FindRelation(LH).daysSinceLastInteract);

        Eod(called);
        Eod(ignored);
        Assert.AreEqual(ignored.FindRelation(LH).lonelinessMeter, called.FindRelation(LH).lonelinessMeter);
        Assert.AreEqual(ignored.FindRelation(LH).daysSinceLastInteract, called.FindRelation(LH).daysSinceLastInteract);
        Assert.AreEqual(50 - 20 + _cfg.RcDailyGain, called.FindRelation(LH).rumorContribution, "Selama LN >= 90 RC kembali naik");
    }

    [Test]
    public void So09_RejectedForLecturer_AllowedForEveryFriend()
    {
        var s = NewAllKnownAtNight(WednesdayDay);
        s.FindRelation(XB).rumorContribution = 50;
        var outc = Do(s, "SO-09", To(XB));
        Assert.IsFalse(outc.valid);
        StringAssert.Contains("dosen", outc.blockReason);
        Assert.AreEqual(50, s.FindRelation(XB).rumorContribution);
        foreach (int npc in new[] { LH, YM, EA })
            Assert.IsTrue(ActivityRules.Check(_catalog["SO-09"], s, _cfg, npc).isAvailable, $"NPC {npc}");
    }

    [TestCase("SO-08", SimTimeBlock.Pagi, false)]
    [TestCase("SO-08", SimTimeBlock.Siang, true)]
    [TestCase("SO-08", SimTimeBlock.Malam, false)]
    [TestCase("SO-09", SimTimeBlock.Pagi, false)]
    [TestCase("SO-09", SimTimeBlock.Siang, false)]
    [TestCase("SO-09", SimTimeBlock.Malam, true)]
    public void So08So09_TimeBlock(string code, SimTimeBlock block, bool available)
    {
        var s = NewAllKnownState(WednesdayDay + 3); // Sabtu: tidak ada slot wajib
        s.timeBlock = block;
        Assert.AreEqual(available, ActivityRules.Check(_catalog[code], s, _cfg, LH).isAvailable);
    }

    [Test]
    public void So08So09_AwayNpc_PhoneWorksTalkDoesNot()
    {
        var s = NewAllKnownState(20); // Yang Mei AWAY Hari 18-24
        Assert.IsTrue(NpcPresence.IsAway(YM, s.day), $"Hari {s.day}");
        Assert.AreEqual("Sedang pulang kampung.", ActivityRules.Check(_catalog["SO-08"], s, _cfg, YM).reason);
        s.timeBlock = SimTimeBlock.Malam;
        Assert.IsTrue(ActivityRules.Check(_catalog["SO-09"], s, _cfg, YM).isAvailable);
    }

    [TestCase("SO-08", SimTimeBlock.Siang)]
    [TestCase("SO-09", SimTimeBlock.Malam)]
    public void So08So09_LockedWhenUnknownWithdrawnOrExploded(string code, SimTimeBlock block)
    {
        var s = NewAllKnownState(WednesdayDay);
        s.timeBlock = block;
        s.FindRelation(LH).affectionState = -1;
        Assert.IsFalse(ActivityRules.Check(_catalog[code], s, _cfg, LH).isAvailable, "belum dikenal");
        s.FindRelation(LH).affectionState = 0;

        s.mh = 14;
        StringAssert.Contains("Menarik Diri", ActivityRules.Check(_catalog[code], s, _cfg, LH).reason);
        s.mh = 60;

        s.socialLockUntilDay = s.day;
        StringAssert.Contains("Rumor meledak", ActivityRules.Check(_catalog[code], s, _cfg, LH).reason);
        s.socialLockUntilDay = s.day - 1;
        Assert.IsTrue(ActivityRules.Check(_catalog[code], s, _cfg, LH).isAvailable);
    }

    [TestCase("SO-08", SimTimeBlock.Siang, 1)]
    [TestCase("SO-09", SimTimeBlock.Malam, 0)]
    public void So08FulfillsPromise_So09DoesNot(string code, SimTimeBlock block, int expectedStatus)
    {
        var s = NewAllKnownState(WednesdayDay);
        s.timeBlock = block;
        s.promises.Add(new SimPromise { npcId = LH, createdDay = s.day - 1, deadlineDay = s.day + 2, status = 0 });
        Assert.IsTrue(Do(s, code, To(LH)).valid);
        Assert.AreEqual(expectedStatus, s.promises[0].status);
    }

    [TestCase(0, null)]
    [TestCase(1, "Sumber rumor (1/100)")]
    [TestCase(100, "Sumber rumor (100/100)")]
    public void RumorBadge_OnlyWhenNpcContributes(int rc, string expected)
    {
        Assert.AreEqual(expected, NPCRelationCardUI.FormatRumorBadge(rc));
    }

    [Test]
    public void So08So09_DatabaseMatchesCodeCatalog()
    {
        string db = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        var dt = new DataTable();
        using (var conn = new SQLiteConnection("Data Source=" + db + ";Version=3;Read Only=True;"))
        using (var da = new SQLiteDataAdapter("SELECT * FROM tbl_activities WHERE activity_code IN ('SO-08','SO-09');", conn))
        {
            da.Fill(dt);
        }
        Assert.AreEqual(2, dt.Rows.Count);
        foreach (DataRow row in dt.Rows)
        {
            var actual = ActivityDefinition.FromDataRow(row);
            Assert.AreEqual(JsonUtility.ToJson(_catalog[actual.activityCode]), JsonUtility.ToJson(actual));
        }
    }

    // ------------------------------------------------------------------
    // 12. Skenario regresi 60 hari (perkiraan buku = model sederhana; hasil asli dilaporkan, bukan dipaksa)
    // ------------------------------------------------------------------

    private sealed class DayTrace
    {
        public int day;
        public int level;
        public Dictionary<int, (int gx, int ln, int ds, int rc)> npc = new Dictionary<int, (int, int, int, int)>();
    }

    private List<DayTrace> RunScenario(SimState s, Action<SimState> pagi, Action<SimState> siang)
    {
        var trace = new List<DayTrace>();
        for (int day = 1; day <= 60; day++)
        {
            s.day = day;
            s.timeBlock = SimTimeBlock.Pagi;
            pagi?.Invoke(s);
            s.timeBlock = SimTimeBlock.Siang;
            siang?.Invoke(s);
            ActivityRules.AdvanceEndOfDay(s, true, _cfg);
            var t = new DayTrace { day = day, level = s.globalRumorLevel };
            foreach (var r in s.relations) t.npc[r.npcId] = (r.guanxiScore, r.lonelinessMeter, r.daysSinceLastInteract, r.rumorContribution);
            trace.Add(t);
        }
        return trace;
    }

    private static int FirstDay(List<DayTrace> tr, Func<DayTrace, bool> pred)
    {
        var t = tr.FirstOrDefault(pred);
        return t != null ? t.day : 0;
    }

    private static string H(int day) => day > 0 ? $"H{day}" : "tidak pernah";

    private void AttendLecture(SimState st)
    {
        if (st.IsWorkday && !st.isBurnedOut) Do(st, "AK-01");
    }

    private static void FaceToFace(SimState st, int npcId)
    {
        if (NpcPresence.IsAway(npcId, st.day)) return;
        SocialRules.ApplyRelationDelta(st.FindRelation(npcId), new NpcRelationDelta { npcId = npcId, markInteractedToday = true });
    }

    [Test]
    public void Regression_60Day_Scenarios_ReportActuals()
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== SKENARIO REGRESI 60 HARI — ATURAN SOSIAL REVISI 15 DES 2026 + RUMOR 22 DES 2026 ===");
        sb.AppendLine("Perkiraan = model sederhana di luar game (prompt revisi). Aktual = SimState + ActivityRules/SocialRules (jalur yang sama dengan runtime).");
        sb.AppendLine("Driver minimal: tanpa dataset event, tanpa UTS, tanpa aktivitas lain selain yang disebut. AK-01 otomatis tiap Pagi hari kerja bila disebut.");
        sb.AppendLine();

        // A. Spam SO-02 ke semua NPC setiap hari (+ AK-01 otomatis)
        var sA = NewAllKnownState(1);
        var trA = RunScenario(sA, AttendLecture, st => { foreach (int id in new[] { XB, LH, YM, EA }) So02(st, id); });
        int maxGxA = trA.Max(t => t.npc.Values.Max(v => v.gx));
        int gateA = _cfg.Ea1MinGx;
        bool anyGateA = trA.Any(t => t.npc.Values.Any(v => v.gx >= gateA));
        int lvl1A = FirstDay(trA, t => t.level >= 1);
        sb.AppendLine("[A] Pemain hanya spam SO-02 ke semua NPC (AK-01 tetap otomatis)");
        sb.AppendLine($"    Perkiraan: tidak ada gate arc terbuka (Guanxi mentok 25), rumor level 1 sekitar H34.");
        sb.AppendLine($"    Aktual   : GX tertinggi = {maxGxA}; gate arc terendah (ea1_min_gx = {gateA}) {(anyGateA ? "TERBUKA" : "tidak terbuka")}; " +
                      $"level 1 = {H(lvl1A)}, level 2 = {H(FirstDay(trA, t => t.level >= 2))}, level 3 = {H(FirstDay(trA, t => t.level >= 3))}.");
        foreach (int id in new[] { XB, LH, YM, EA })
            sb.AppendLine($"    NPC {id}: RC>0 pertama {H(FirstDay(trA, t => t.npc[id].rc > 0))}, LN H60 = {trA[59].npc[id].ln}, GX H60 = {trA[59].npc[id].gx}");
        sb.AppendLine();
        Assert.LessOrEqual(maxGxA, _cfg.So02GuanxiCap, "SO-02 saja tidak boleh membawa Guanxi melewati so02_guanxi_cap");

        // B. NPC hadir terus tetapi tidak pernah dihubungi (state awal: hanya Xiang Bai & Edelweiss yang dikenal)
        var sB = SimState.CreateNewGame(_cfg);
        var trB = RunScenario(sB, null, null);
        int explB = FirstDay(trB, t => t.level >= 3);
        sb.AppendLine("[B] NPC hadir terus tetapi tidak pernah dihubungi (Edelweiss; tanpa AK-01)");
        sb.AppendLine("    Perkiraan: level 1 sekitar H18, level 2 sekitar H25, ledakan sekitar H37.");
        sb.AppendLine($"    Aktual   : level 1 = {H(FirstDay(trB, t => t.level >= 1))}, level 2 = {H(FirstDay(trB, t => t.level >= 2))}, " +
                      $"ledakan = {H(explB)}; LN Edelweiss 90 pertama {H(FirstDay(trB, t => t.npc[EA].ln >= 90))}.");
        sb.AppendLine($"    Sesudah ledakan level maksimal = {trB.Where(t => explB > 0 && t.day > explB).Select(t => t.level).DefaultIfEmpty(0).Max()} (harus <= 2).");
        sb.AppendLine();

        // C. Kontak terakhir dengan Yang Mei di H17
        var sC = NewAllKnownState(1);
        var trC = RunScenario(sC, null, st => { if (st.day == 17) FaceToFace(st, YM); });
        int ymLnStartH25 = trC[23].npc[YM].ln; // akhir H24 = awal H25
        sb.AppendLine("[C] Kontak terakhir (tatap muka) dengan Yang Mei di H17; Yang Mei AWAY H18-H24");
        sb.AppendLine("    Perkiraan: LN Yang Mei 0 di awal H25.");
        sb.AppendLine($"    Aktual   : LN awal H25 = {ymLnStartH25}; DS awal H25 = {trC[23].npc[YM].ds}; LN akhir H25 = {trC[24].npc[YM].ln}.");
        sb.AppendLine();
        Assert.AreEqual(0, ymLnStartH25, "LN tidak naik selama AWAY");

        // D. Tatap muka tiap hari dengan Yang Mei & Edelweiss, hanya chat Haoran & Xiang Bai, hadir kuliah
        var sD = NewAllKnownState(1);
        var trD = RunScenario(sD, AttendLecture, st =>
        {
            FaceToFace(st, YM);
            FaceToFace(st, EA);
            So02(st, LH);
            So02(st, XB);
        });
        sb.AppendLine("[D] Tatap muka tiap hari dengan Yang Mei & Edelweiss, chat (SO-02 tiap hari) Haoran & Xiang Bai, hadir kuliah");
        sb.AppendLine("    Perkiraan: Xiang Bai tidak menyumbang rumor; Haoran memicu level 1 sekitar H39 dan level 2 sekitar H47.");
        sb.AppendLine($"    Aktual   : RC Xiang Bai maks = {trD.Max(t => t.npc[XB].rc)} (LN maks {trD.Max(t => t.npc[XB].ln)}); " +
                      $"Haoran RC>0 pertama {H(FirstDay(trD, t => t.npc[LH].rc > 0))}, RC>=40 pertama {H(FirstDay(trD, t => t.npc[LH].rc >= _cfg.RumorLevel2Rc))}; " +
                      $"level global 1 = {H(FirstDay(trD, t => t.level >= 1))}, 2 = {H(FirstDay(trD, t => t.level >= 2))}, 3 = {H(FirstDay(trD, t => t.level >= 3))}.");
        sb.AppendLine($"    LN Haoran H20/H30/H40/H50/H60 = {trD[19].npc[LH].ln}/{trD[29].npc[LH].ln}/{trD[39].npc[LH].ln}/{trD[49].npc[LH].ln}/{trD[59].npc[LH].ln}");
        sb.AppendLine();

        sb.AppendLine("--- Jejak harian [D] (H, level, LN/DS/RC Haoran, LN/DS/RC Xiang Bai) ---");
        foreach (var t in trD)
            sb.AppendLine($"H{t.day:00} L{t.level} | LH {t.npc[LH].ln,3}/{t.npc[LH].ds,2}/{t.npc[LH].rc,3} | XB {t.npc[XB].ln,3}/{t.npc[XB].ds,2}/{t.npc[XB].rc,3}");

        string dir = Path.Combine(Application.dataPath, "..", RevisiSosialSimulationExport.OutFolder);
        Directory.CreateDirectory(dir);
        File.WriteAllText(Path.Combine(dir, "regresi_skenario_60hari.txt"), sb.ToString(), new UTF8Encoding(false));
        Debug.Log(sb.ToString());
    }
}
#endif
