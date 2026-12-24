#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>Verifikasi Fase 7s: ST-YM1 Ruang Latihan (1530, fallback 1535). Kasus T1-T25 Lampiran D st_ym1_ruang_latihan.md.</summary>
[TestFixture]
public class Fase7sStYm1YangMeiBvaTests : ArcBvaTestBase
{
    private SimEventRuntime Eligible(SimEventDataset ds, params string[] flags) =>
        NewRuntime(ds, 26, SimTimeBlock.Siang, _cfg.Ym1MinGx, flags);

    private (SimEventRuntime rt, SimEventLogRecord rec, int delta, List<int> path) Play(int[] picks, params string[] flags)
    {
        var rt = Eligible(Only(1530), flags);
        Pick(rt, picks);
        int before = Gx(rt);
        var rec = Fire(rt, 26, SimTimeBlock.Siang).Single();
        return (rt, rec, Gx(rt) - before, PathOf(rt, rec));
    }

    [Test]
    public void StYm1_Gates_T1ToT4()
    {
        Assert.AreEqual(30, _cfg.Ym1MinGx);
        AssertGates(1530, 26, _cfg.Ym1MinGx);
    }

    [Test]
    public void StYm1_WindowBurnoutOnceAndFallback_T5_T6_T22_T23()
    {
        var ds = Only(1530, 1535, 1531, 1536, 1532, 1537);

        // T5: hanya Siang H26, H28, H29, H31, H32
        for (int day = 24; day <= 34; day++)
        {
            foreach (SimTimeBlock block in new[] { SimTimeBlock.Pagi, SimTimeBlock.Siang, SimTimeBlock.Malam })
            {
                bool expected = block == SimTimeBlock.Siang && new[] { 26, 28, 29, 31, 32 }.Contains(day);
                Assert.AreEqual(expected, Fires(NewRuntime(ds, day, block, 60), 1530, day, block), $"T5: H{day} {block}.");
            }
        }

        // T6: Burnout H26 menunda ke H28; Burnout sampai jendela habis berakhir di fallback H32 Malam
        var rt6 = Eligible(ds);
        rt6.state.isBurnedOut = true;
        Assert.IsFalse(Fires(rt6, 1530, 26, SimTimeBlock.Siang), "T6: Burnout menahan H26.");
        rt6.state.isBurnedOut = false;
        Assert.IsTrue(Fires(rt6, 1530, 28, SimTimeBlock.Siang), "T6: maju di H28 Siang.");

        // T22: ONCE
        Assert.IsFalse(Fires(rt6, 1530, 29, SimTimeBlock.Siang), "T22: tidak terpicu dua kali.");
        Assert.IsFalse(Fires(rt6, 1535, 32, SimTimeBlock.Malam), "T22: tidak ada fallback sesudah ym1_done.");

        // T23: fallback H32 Malam, lalu YM2, YM3, dan kedua fallback-nya tertutup
        var rt23 = Eligible(ds);
        rt23.state.isBurnedOut = true;
        Assert.IsFalse(Fires(rt23, 1530, 32, SimTimeBlock.Siang));
        Assert.IsTrue(Fires(rt23, 1535, 32, SimTimeBlock.Malam), "T23: fallback 1535 di H32 Malam, juga saat Burnout.");
        Assert.IsTrue(Has(rt23, "ym1_missed"));
        Assert.IsFalse(Has(rt23, "ym1_done"));
        rt23.state.isBurnedOut = false;
        rt23.state.FindRelation(Ym).guanxiScore = 100;
        for (int day = 33; day <= 60; day++)
            foreach (SimTimeBlock block in new[] { SimTimeBlock.Pagi, SimTimeBlock.Siang, SimTimeBlock.Malam })
                Assert.IsEmpty(Fire(rt23, day, block), $"T23: tidak ada beat atau fallback lain di H{day} {block}.");

        // Fallback cadangan H34 bila H32 Malam tidak sempat dievaluasi
        Assert.IsTrue(Fires(Eligible(ds), 1535, 34, SimTimeBlock.Pagi));
    }

    /// <summary>
    /// T7/T8: naskah meminta satu story event per hari untuk dua arc. Engine hanya memisahkan arc dari main story,
    /// jadi YM1 (Siang) dan EA2 (Malam) sama-sama maju di H28. LH1 (Malam H25/H27/H28) tidak pernah berebut blok dengan YM1. Tes ini mengunci perilaku yang ada.
    /// </summary>
    [Test]
    public void StYm1_SharingADayWithOtherStoryEvents_T7_T8()
    {
        var ds = Only(1530, 1511);
        var rt = NewRuntime(ds, 28, SimTimeBlock.Siang, _cfg.Ym1MinGx, "ea1_done");
        var ed = rt.state.FindRelation(104);
        ed.affectionState = 1;
        ed.guanxiScore = _cfg.Ea2MinGx;
        ed.lonelinessMeter = 10;
        Assert.IsTrue(Fires(rt, 1530, 28, SimTimeBlock.Siang), "T7: YM1 maju di H28 Siang.");
        Assert.IsTrue(Fires(rt, 1511, 28, SimTimeBlock.Malam), "T7: EA2 tetap maju di H28 Malam (perilaku engine sekarang).");

        var lh1 = _dataset.eventsById[1540];
        Assert.AreEqual("Malam", lh1.timeBlock.ToString(), "T8: LH1 di Malam, YM1 di Siang.");
        Assert.IsFalse(Fires(NewRuntime(Only(1540), 29, SimTimeBlock.Malam, 60), 1540, 29, SimTimeBlock.Malam), "T8: LH1 tidak punya jendela H29.");
        Assert.IsTrue(Fires(NewRuntime(ds, 29, SimTimeBlock.Siang, _cfg.Ym1MinGx), 1530, 29, SimTimeBlock.Siang));

        // Aturan yang memang ada: main story di hari yang sama menunda arc
        var rtMain = Eligible(ds);
        rtMain.history.Record(1501, 26, "FULL");
        Assert.IsFalse(Fires(rtMain, 1530, 26, SimTimeBlock.Siang), "Main story H26 menunda YM1.");
        Assert.IsTrue(Fires(rtMain, 1530, 28, SimTimeBlock.Siang));
    }

    [Test]
    public void StYm1_FullDataset_FiresAtH26Siang()
    {
        var f = Fire(Eligible(_dataset), 26, SimTimeBlock.Siang);
        Assert.AreEqual(1530, f.First(x => x.mode == EventLogMode.FULL).eventId);
    }

    [Test]
    public void StYm1_OpeningsCallbacksAndPathSelection_T9_T10_T16ToT18()
    {
        // T9: empat pembuka berbeda, alur sesudah GABUNG (17627) sama
        var openings = new[] { new[] { "dr_ym1_diam" }, new[] { "dr_ym1_pujian_keras" }, new[] { "dr_ym1_pergi" }, new string[0] };
        int[] heads = { 17605, 17611, 17617, 17619 };
        var tails = new List<string>();
        for (int i = 0; i < openings.Length; i++)
        {
            var path = Play(new int[0], openings[i]).path;
            foreach (int h in heads) Assert.AreEqual(h == heads[i], path.Contains(h), $"T9: pembuka {i}, node {h}.");
            tails.Add(string.Join(",", path.Skip(path.IndexOf(17627))));
        }
        Assert.AreEqual(1, tails.Distinct().Count(), "T9: alur sesudah GABUNG harus sama.");

        // T10: 3A atau 3B, tidak pernah keduanya
        var foto = Play(new int[0], "d6_foto_yangmei");
        Assert.IsTrue(foto.path.Contains(17657) && !foto.path.Contains(17711), "T10: Adegan 3A.");
        Assert.IsTrue(Has(foto.rt, "ym1_jalur_foto") && !Has(foto.rt, "ym1_jalur_sketsa"));
        var sketsa = Play(new int[0]);
        Assert.IsTrue(sketsa.path.Contains(17711) && !sketsa.path.Contains(17657), "T10: Adegan 3B.");
        Assert.IsTrue(Has(sketsa.rt, "ym1_jalur_sketsa") && !Has(sketsa.rt, "ym1_jalur_foto"));

        // T16: baris 诺 hanya pada Pilihan 2 A dan hanya bila salah satu flag nama ada
        StringAssert.Contains("诺", _dataset.nodesById[17697].dialogueText);
        foreach (string n in NameFlags)
            Assert.IsTrue(Play(new[] { 17603, 17604 }, "d6_foto_yangmei", n).path.Contains(17697), $"T16: {n}.");
        Assert.IsFalse(Play(new[] { 17603, 17604 }, "d6_foto_yangmei").path.Contains(17697), "T16: tanpa flag nama.");
        foreach (int other in new[] { 17605, 17606 })
            Assert.IsFalse(Play(new[] { 17603, other }, "d6_foto_yangmei", "d6_nama_ucap").path.Contains(17697), $"T16: opsi {other}.");

        // T17: ambang LP lewat @lp_tier1; hanya bahasa barisnya yang berbeda
        var rt = Eligible(_dataset);
        foreach (var (router, zh, en) in new[] { (17606, 17607, 17608), (17667, 17668, 17669) })
        {
            rt.state.lp = _cfg.LpTier1 - 1;
            Assert.AreEqual(en, RouteNext(router, rt), "T17: LP di bawah ambang memakai bahasa Inggris.");
            rt.state.lp = _cfg.LpTier1;
            Assert.AreEqual(zh, RouteNext(router, rt), "T17: LP di ambang memakai Mandarin.");
            Assert.AreEqual(_dataset.nodesById[zh].nextDialogueId, _dataset.nodesById[en].nextDialogueId, "T17: alur sama.");
        }

        // T18: masing-masing menambah satu pertukaran, tidak mengubah sisanya
        var plain = Play(new int[0]).path;
        foreach (var (flag, from, to) in new[] { ("lb24_oleh_yangmei", 17634, 17638), ("helped_yang_mei_art", 17640, 17643) })
        {
            var path = Play(new int[0], flag).path;
            CollectionAssert.AreEqual(Enumerable.Range(from, to - from + 1), path.Except(plain), $"T18: {flag}.");
            CollectionAssert.AreEqual(plain, path.Where(plain.Contains), $"T18: sisa alur {flag}.");
        }
    }

    [Test]
    public void StYm1_ChoicesFlagsAndEndings_T11_T12_T14_T19ToT21()
    {
        // T11 + T19: Pilihan 1 (Pilihan 3 B = 0, jadi selisih = pilihan yang diuji)
        var a = Play(new[] { 17601, 17606, 17611 }, "d6_foto_yangmei");
        Assert.AreEqual(1 + 1, a.delta, "T11: 1A +1 (ditambah 2C +1).");
        Assert.IsTrue(Has(a.rt, "ym1_foto_serah"));
        var b = Play(new[] { 17602, 17611 }, "d6_foto_yangmei");
        Assert.AreEqual(-2, b.delta, "T11: 1B -2.");
        Assert.IsTrue(Has(b.rt, "ym1_hapus"));
        Assert.IsFalse(b.path.Contains(17693), "T11: 1B melewati Pilihan 2.");
        var c = Play(new[] { 17603, 17606, 17611 }, "d6_foto_yangmei");
        Assert.AreEqual(2 + 1, c.delta, "T11: 1C +2 (ditambah 2C +1).");
        Assert.IsTrue(Has(c.rt, "ym1_foto_tawar") && c.path.Contains(17689));

        // T19: ym1_hapus -> tanpa frasa viola, baris "peraturan gedung", Lorong tanpa nada tambahan
        Assert.IsTrue(b.path.Contains(17739) && b.path.Contains(17751) && b.path.Contains(17756), "T19.");
        Assert.IsFalse(b.path.Contains(17740) || b.path.Contains(17757), "T19.");

        // T12: Pilihan 2
        foreach (var (opt, gx, janji, hak, tanpa) in new[] { (17604, 1, true, false, false), (17605, 2, true, true, false), (17606, 1, false, false, true) })
        {
            var r = Play(new[] { 17603, opt, 17611 }, "d6_foto_yangmei");
            Assert.AreEqual(2 + gx, r.delta, $"T12: opsi {opt}.");
            Assert.AreEqual(janji, Has(r.rt, "ym1_foto_janji"), $"T12: ym1_foto_janji {opt}.");
            Assert.AreEqual(hak, Has(r.rt, "ym1_foto_hak_dia"), $"T12: ym1_foto_hak_dia {opt}.");
            Assert.AreEqual(tanpa, Has(r.rt, "ym1_foto_tanpa_janji"), $"T12: ym1_foto_tanpa_janji {opt}.");
        }

        // T14 + T20: jalur sketsa
        foreach (var (opt, gx, flag) in new[] { (17607, 2, "ym1_sketsa_tanya"), (17608, 4, "ym1_sketsa_biar"), (17609, -1, "ym1_sketsa_tutup") })
        {
            var r = Play(new[] { opt, 17611 });
            bool tutup = opt == 17609;
            Assert.AreEqual(gx, r.delta, $"T14: opsi {opt}.");
            Assert.IsTrue(Has(r.rt, flag));
            Assert.AreEqual(!tutup, r.path.Contains(17732), "T14: 1S C berhenti sebelum 'Kereta. Di terowongan.'");
            Assert.AreEqual(tutup, r.path.Contains(17739) && r.path.Contains(17756), "T20: tanpa viola.");
            Assert.IsFalse(r.path.Contains(17751), "T20: tanpa baris 'peraturan gedung'.");
        }

        // T21: Pilihan 3, kalimat penutup identik dengan ST-MS3
        foreach (var (opt, gx, flag, line) in new[] { (17610, 1, "ym1_minta", 17745), (17611, 0, "ym1_pamit_diam", 17747), (17612, 0, "ym1_mundur", 17749) })
        {
            var r = Play(new[] { 17608, opt });
            Assert.AreEqual(4 + gx, r.delta, $"T21: opsi {opt}.");
            Assert.IsTrue(Has(r.rt, flag) && r.path.Contains(line));
            StringAssert.Contains("Kamu bisa ke sini lagi.", _dataset.nodesById[line].dialogueText);
            StringAssert.Contains("Kalau minta dulu.", _dataset.nodesById[line].dialogueText);
            Assert.IsTrue(Has(r.rt, "ym1_done") && Has(r.rt, "ym1_pintu_celah") && Has(r.rt, "ym1_tertawa"));
            Assert.IsTrue(r.rt.consumedSlotByEventAction, "YM1 memakai blok Siang.");
        }
        StringAssert.Contains("Kalau minta dulu.", _dataset.nodesById[17061].dialogueText);
    }

    [Test]
    public void StYm1_AllCombinations_T13_T15_T24()
    {
        var ds = Only(1530);
        AssertRange(() => Eligible(ds, "d6_foto_yangmei"), 1530, 21, -2, 5, "T13: jalur foto");
        AssertRange(() => Eligible(ds), 1530, 9, -1, 5, "T15: jalur sketsa");

        foreach (bool foto in new[] { true, false })
        {
            foreach (var (rt, rec, delta) in AllPaths(() => foto ? Eligible(ds, "d6_foto_yangmei") : Eligible(ds), 1530))
            {
                string id = string.Join(",", rec.chosenOptionIds);
                Assert.IsTrue(Has(rt, "ym1_jalur_foto") ^ Has(rt, "ym1_jalur_sketsa"), $"T24: tepat satu jalur ({id}).");
                Assert.IsFalse(Has(rt, "ym1_foto_janji") && Has(rt, "ym1_foto_tanpa_janji"), $"T24: janji eksklusif ({id}).");
                Assert.IsTrue(Has(rt, "ym1_done"), id);
                if (!Has(rt, "ym1_hapus")) continue;
                Assert.IsTrue(delta == -2 || delta == -1, $"T13: 1B + 3 mana pun = -2 atau -1 ({id}).");
                Assert.IsFalse(Has(rt, "ym1_foto_janji") || Has(rt, "ym1_foto_tanpa_janji") || Has(rt, "ym1_foto_hak_dia"), $"T24: ({id}).");
            }
        }
    }

    [Test]
    public void StYm_Simulation60Days_AllArchetypes_T25()
    {
        foreach (SurveyArchetype arc in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var res = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, _dataset);
            Assert.AreEqual(0, res.maxConsecutiveSoftlockDays, $"T25 [{arc}]: softlock wajib 0.");
            bool F(string f) => res.finalFlags.TryGetValue(f, out int v) && v >= 1;
            Debug.Log($"[T25 Audit] {arc}: " + string.Join(", ", new[] { "ym1", "ym2", "ym3" }.Select(b => $"{b}={(F(b + "_done") ? "done" : F(b + "_missed") ? "missed" : "-")}")));

            Assert.IsTrue(F("ym1_done") ^ F("ym1_missed"), $"T25 [{arc}]: tepat satu dari ym1_done / ym1_missed.");
            Assert.AreEqual(F("ym1_done"), F("ym2_done") ^ F("ym2_missed"), $"T25 [{arc}]: YM2 hanya sesudah YM1.");
            Assert.AreEqual(F("ym2_done"), F("ym3_done") ^ F("ym3_missed"), $"T25 [{arc}]: YM3 hanya sesudah YM2.");
            if (arc == SurveyArchetype.Balanced || arc == SurveyArchetype.PureSocial)
                Assert.IsTrue(F("ym1_done"), $"T25 [{arc}]: arketipe sosial/seimbang wajib mencapai Guanxi {_cfg.Ym1MinGx}.");
        }
    }

    [Test]
    public void ArcBadge_CoversYangMei_AndOtherNpcsStayNull()
    {
        foreach (int npc in new[] { 103, 104 })
        {
            Assert.AreEqual("Arc 1/3", NPCRelationCardUI.FormatArcBadge(npc, true, false));
            Assert.AreEqual("Arc: Terlewat", NPCRelationCardUI.FormatArcBadge(npc, false, true));
            Assert.AreEqual("Arc 1/3 (Terlewat)", NPCRelationCardUI.FormatArcBadge(npc, true, false, false, true));
            Assert.AreEqual("Arc 2/3", NPCRelationCardUI.FormatArcBadge(npc, true, false, true, false));
            Assert.AreEqual("Arc 2/3 (Sebagian)", NPCRelationCardUI.FormatArcBadge(npc, true, false, true, false, false, true));
            Assert.AreEqual("Arc 3/3", NPCRelationCardUI.FormatArcBadge(npc, true, false, true, false, true, false));
        }
        foreach (int npc in new[] { 101, 102 })
            Assert.IsNull(NPCRelationCardUI.FormatArcBadge(npc, true, false, true, false, true, false));
    }
}
#endif
