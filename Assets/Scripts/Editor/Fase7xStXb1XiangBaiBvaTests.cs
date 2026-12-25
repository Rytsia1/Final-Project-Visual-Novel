#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>Verifikasi Fase 7x: ST-XB1 Jam Konsultasi (1542, fallback 1547). Kasus T1-T14 Lampiran D st_xb1_jam_konsultasi.md.</summary>
[TestFixture]
public class Fase7xStXb1XiangBaiBvaTests : ArcBvaTestBase
{
    protected override int Npc => 101;

    /// <summary>Lampiran B: nilai Guanxi tiap opsi.</summary>
    private static readonly Dictionary<int, int> OptionGx = new Dictionary<int, int>
    {
        { 18701, 1 }, { 18702, 1 }, { 18703, -1 },
        { 18704, -1 }, { 18705, 2 }, { 18706, 1 },
        { 18707, 2 }, { 18708, 0 }, { 18709, 1 }
    };

    private SimEventRuntime Eligible(SimEventDataset ds, params string[] flags) =>
        NewRuntime(ds, 31, SimTimeBlock.Siang, _cfg.Xb1MinGx, flags);

    private List<int> Path(int[] picks, params string[] flags)
    {
        var rt = Eligible(Only(1542), flags);
        Pick(rt, picks);
        return PathOf(rt, Fire(rt, 31, SimTimeBlock.Siang).Single());
    }

    [Test]
    public void StXb1_Gates_T1ToT4_T6()
    {
        Assert.AreEqual(20, _cfg.Xb1MinGx);
        AssertGates(1542, 31, _cfg.Xb1MinGx);

        // T6: pesan sopan saja (batas GX SO-02) membuka XB1, tidak membuka XB2
        Assert.GreaterOrEqual(_cfg.So02GuanxiCap, _cfg.Xb1MinGx, "T6.");
        Assert.Less(_cfg.So02GuanxiCap, _cfg.Xb2MinGx, "T6.");
    }

    [Test]
    public void StXb1_WindowBurnoutAndFallback_T5_T8_T14()
    {
        var ds = Only(1542, 1547, 1543, 1548);
        var blocks = new[] { SimTimeBlock.Pagi, SimTimeBlock.Siang, SimTimeBlock.Malam };
        for (int day = 30; day <= 35; day++)
        {
            foreach (var block in blocks)
            {
                Assert.AreEqual(block == SimTimeBlock.Siang && day >= 31 && day <= 33, Fires(NewRuntime(ds, day, block, 60), 1542, day, block), $"T5: H{day} {block}.");
                bool fallback = (day == 33 && block == SimTimeBlock.Malam) || (day == 34 && block != SimTimeBlock.Malam);
                Assert.AreEqual(fallback, Fires(NewRuntime(ds, day, block, 0), 1547, day, block), $"T14: H{day} {block}.");
            }
        }

        // T8: Burnout H31 menunda ke H32, lalu tidak ada fallback
        var rt8 = Eligible(ds);
        rt8.state.isBurnedOut = true;
        Assert.IsFalse(Fires(rt8, 1542, 31, SimTimeBlock.Siang));
        rt8.state.isBurnedOut = false;
        Assert.IsTrue(Fires(rt8, 1542, 32, SimTimeBlock.Siang), "T8.");
        Assert.IsFalse(Fires(rt8, 1542, 33, SimTimeBlock.Siang), "ONCE.");
        Assert.IsFalse(Fires(rt8, 1547, 33, SimTimeBlock.Malam), "T8: tanpa fallback sesudah xb1_done.");

        // T14: jendela habis -> xb1_missed, XB2 dan fallback-nya tidak pernah muncul
        var rt14 = Eligible(ds);
        Assert.IsTrue(Fires(rt14, 1547, 33, SimTimeBlock.Malam));
        Assert.IsTrue(Has(rt14, "xb1_missed") && !Has(rt14, "xb1_done"));
        rt14.state.FindRelation(101).guanxiScore = 100;
        for (int day = 34; day <= 60; day++)
            foreach (var block in blocks)
                Assert.IsEmpty(Fire(rt14, day, block), $"T14: H{day} {block}.");
    }

    [Test]
    public void StXb1_YieldsToYm1Backup_T7()
    {
        var rt = NewRuntime(Only(1530, 1542), 31, SimTimeBlock.Siang, _cfg.Xb1MinGx);
        var ym = rt.state.FindRelation(103);
        ym.affectionState = 1;
        ym.guanxiScore = _cfg.Ym1MinGx;
        ym.lonelinessMeter = 10;
        CollectionAssert.AreEqual(new[] { 1530 }, Fire(rt, 31, SimTimeBlock.Siang).Select(x => x.eventId), "T7: YM1 (ID kecil) lebih dulu.");
        CollectionAssert.AreEqual(new[] { 1542 }, Fire(rt, 32, SimTimeBlock.Siang).Select(x => x.eventId), "T7: XB1 maju ke H32.");
    }

    [Test]
    public void StXb1_Variants_T9_T10()
    {
        // T9: baris nilai mengikuti ambang UTS
        foreach (var (at, ap, node) in new[] { (54, 52, 18702), (53, 52, 18703), (54, 51, 18703) })
        {
            var rt = Eligible(_dataset);
            rt.state.at = at;
            rt.state.ap = ap;
            Assert.AreEqual(node, RouteNext(18701, rt), $"T9: AT {at}, AP {ap}.");

            // Hasil UTS yang tercatat menang atas nilai saat ini; tanpa catatan (simpanan lama) nilai saat ini yang dibaca
            rt.flags["uts_gagal"] = 1;
            Assert.AreEqual(18703, RouteNext(18701, rt), $"T9: gagal UTS, AT {at}, AP {ap}.");
            rt.flags["uts_gagal"] = 0;
            rt.flags["uts_lulus"] = 1;
            Assert.AreEqual(18702, RouteNext(18701, rt), $"T9: lulus UTS, AT {at}, AP {ap}.");
        }

        // T10: tanpa flag pintu langsung ke sapaan; tiap flag menambah satu varian saja
        var plain = Path(new int[0]);
        Assert.AreEqual(18724, plain[plain.IndexOf(18722) + 1], "T10.");
        foreach (var (flag, node) in new[] { ("dr_xb1_catatan", 18717), ("dr_xb1_bangunkan", 18721), ("dr_xb1_pergi", 18723) })
        {
            var path = Path(new int[0], flag);
            foreach (int n in new[] { 18717, 18721, 18723 }) Assert.AreEqual(n == node, path.Contains(n), $"T10: {flag}, node {n}.");
            CollectionAssert.AreEqual(plain, path.Where(plain.Contains), $"T10: alur selebihnya utuh ({flag}).");
        }

        // Bantuan bahasa Inggris hanya di bawah lp_tier1
        var rtLp = Eligible(_dataset);
        rtLp.state.lp = _cfg.LpTier1 - 1;
        Assert.AreEqual(18752, RouteNext(18751, rtLp));
        rtLp.state.lp = _cfg.LpTier1;
        Assert.AreEqual(18753, RouteNext(18751, rtLp));
    }

    [Test]
    public void StXb1_AllCombinations_T11()
    {
        var ds = Only(1542);
        AssertRange(() => Eligible(ds), 1542, 27, -2, 5, "T11");
        foreach (var (rt, rec, delta) in AllPaths(() => Eligible(ds), 1542))
        {
            string id = string.Join(",", rec.chosenOptionIds);
            Assert.AreEqual(rec.chosenOptionIds.Sum(o => OptionGx[o]), delta, $"Lampiran B: {id}");
            foreach (var group in new[]
            {
                new[] { "xb1_pesan_lengkap", "xb1_langsung", "xb1_zaima" },
                new[] { "xb1_pura_paham", "xb1_tanya_langkah", "xb1_dari_awal" },
                new[] { "xb1_tutup_pintu", "xb1_tanya_kabar", "xb1_tidak_lihat" }
            })
                Assert.AreEqual(1, group.Count(f => Has(rt, f)), $"Lampiran A, flag eksklusif: {id}");
            Assert.IsTrue(Has(rt, "xb1_done") && Has(rt, "xb1_pensil") && !Has(rt, "xb1_missed") && rt.consumedSlotByEventAction, id);
        }
    }

    [Test]
    public void StXb1_FeedsMs3AndMs4_T12_T13()
    {
        var rt = NewRuntime(Only(1542, 1502, 1503), 31, SimTimeBlock.Siang, _cfg.Xb1MinGx, "ms2_selesai", "ms3_selesai");
        Pick(rt, 16902);
        Assert.IsTrue(Fires(rt, 1542, 31, SimTimeBlock.Siang));

        var ms3 = Fire(rt, 34, SimTimeBlock.Malam).Single(x => x.eventId == 1502);
        Assert.IsTrue(Has(rt, "ms3_ada_xb") && Has(rt, "ms3_lapor_jujur"), "T12.");
        Assert.IsTrue(PathOf(rt, ms3).Contains(16924), "T12: pesan kedua Xiang Bai.");

        var ms4 = Fire(rt, 45, SimTimeBlock.Pagi).Single(x => x.eventId == 1503);
        Assert.IsTrue(Has(rt, "ms4_ada_xb1"), "T13.");
        Assert.IsTrue(PathOf(rt, ms4).Contains(17165), "T13: Pilihan 4 MS4 muncul.");
    }

    [Test]
    public void StXb_Simulation60Days_AllArchetypes()
    {
        foreach (SurveyArchetype arc in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var res = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, _dataset);
            Assert.AreEqual(0, res.maxConsecutiveSoftlockDays, $"[{arc}]: softlock wajib 0.");
            bool F(string f) => res.finalFlags.TryGetValue(f, out int v) && v >= 1;
            Debug.Log($"[XB Audit] {arc}: " + string.Join(", ", new[] { "xb1", "xb2" }.Select(b => $"{b}={(F(b + "_done") ? "done" : F(b + "_missed") ? "missed" : "-")}")));
            Assert.IsTrue(F("xb1_done") ^ F("xb1_missed"), $"[{arc}]: tepat satu dari xb1_done / xb1_missed.");
            Assert.AreEqual(F("xb1_done"), F("xb2_done") ^ F("xb2_missed"), $"[{arc}]: XB2 hanya sesudah XB1.");
        }
    }
}
#endif
