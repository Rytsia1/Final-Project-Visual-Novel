#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>Verifikasi Fase 7w: ST-LH2 Malam di Lab (1541, fallback 1546). Kasus T1-T16 Lampiran D st_lh2_malam_di_lab.md.</summary>
[TestFixture]
public class Fase7wStLh2LiHaoranBvaTests : ArcBvaTestBase
{
    protected override int Npc => 102;
    protected override SimTimeBlock Block => SimTimeBlock.Malam;

    /// <summary>Lampiran B: nilai Guanxi tiap opsi.</summary>
    private static readonly Dictionary<int, int> OptionGx = new Dictionary<int, int>
    {
        { 18501, 1 }, { 18502, 1 }, { 18503, 2 },
        { 18504, 0 }, { 18505, 2 }, { 18506, 0 }, { 18507, 2 },
        { 18508, 1 }, { 18509, 0 }, { 18510, -1 }
    };

    private SimEventRuntime Eligible(SimEventDataset ds, int day = 43, params string[] flags) =>
        NewRuntime(ds, day, SimTimeBlock.Malam, _cfg.Lh2MinGx, flags.Append("lh1_done").ToArray());

    private List<int> Path(int day, int[] picks, params string[] flags)
    {
        var rt = Eligible(Only(1541), day, flags);
        Pick(rt, picks);
        return PathOf(rt, Fire(rt, day, SimTimeBlock.Malam).Single());
    }

    [Test]
    public void StLh2_Gates_T1ToT4()
    {
        Assert.AreEqual(45, _cfg.Lh2MinGx);
        AssertGates(1541, 43, _cfg.Lh2MinGx, "lh1_done");
    }

    [Test]
    public void StLh2_WindowPrereqBurnoutAndFallback_T5_T6_T16()
    {
        var ds = Only(1541, 1546);
        for (int day = 41; day <= 50; day++)
        {
            foreach (var block in new[] { SimTimeBlock.Pagi, SimTimeBlock.Siang, SimTimeBlock.Malam })
            {
                bool malam = block == SimTimeBlock.Malam;
                Assert.AreEqual(malam && (day == 43 || day == 46), Fires(NewRuntime(ds, day, block, 60, "lh1_done"), 1541, day, block), $"T5: H{day} {block}.");
                Assert.IsEmpty(Fire(NewRuntime(ds, day, block, 60), day, block), $"T6: tanpa lh1_done, H{day} {block}.");
                Assert.AreEqual(malam && (day == 47 || day == 49), Fires(NewRuntime(ds, day, block, 0, "lh1_done"), 1546, day, block), $"T16: H{day} {block}.");
            }
        }

        // Burnout H43 menunda ke H46, lalu tidak ada fallback
        var rt = Eligible(ds);
        rt.state.isBurnedOut = true;
        Assert.IsFalse(Fires(rt, 1541, 43, SimTimeBlock.Malam));
        rt.state.isBurnedOut = false;
        Assert.IsTrue(Fires(rt, 1541, 46, SimTimeBlock.Malam));
        Assert.IsFalse(Fires(rt, 1546, 47, SimTimeBlock.Malam));

        // T16: fallback sekali, status arc sebagian
        var rt16 = Eligible(ds);
        Assert.IsTrue(Fires(rt16, 1546, 47, SimTimeBlock.Malam));
        Assert.IsFalse(Fires(rt16, 1546, 49, SimTimeBlock.Malam));
        Assert.IsTrue(Has(rt16, "lh2_missed") && !Has(rt16, "lh2_done"));
        Assert.AreEqual(EndingRules.ArcSebagian, EndingRules.ArcStatus(102, f => Has(rt16, f)));
    }

    [Test]
    public void StLh2_FullDataset_PriorityOverDoorAndFallback_T7_T8()
    {
        List<int> Fired(int day, params string[] flags)
        {
            var rt = Eligible(_dataset, day, flags);
            rt.state.FindRelation(101).affectionState = 1;
            rt.state.FindRelation(103).affectionState = 1;
            return Fire(rt, day, SimTimeBlock.Malam).Where(x => x.mode == EventLogMode.FULL).Select(x => x.eventId).ToList();
        }
        var h43 = Fired(43);
        Assert.AreEqual(1541, h43.First(), "T7: LH2 (P60) mendahului pintu 1495 (P50).");
        var h46 = Fired(46, "ym1_done");
        Assert.AreEqual(1541, h46.First(), "T8: LH2 (P60) mendahului fallback YM2 (P55).");
        Debug.Log($"[LH2 T7/T8] simulator: H43 {string.Join(",", h43)} | H46 {string.Join(",", h46)}");

        var rt45 = NewRuntime(Only(1536), 45, SimTimeBlock.Malam, 45, "ym1_done");
        rt45.state.FindRelation(103).affectionState = 1;
        Assert.IsTrue(Fires(rt45, 1536, 45, SimTimeBlock.Malam), "T8: 1536 punya kesempatan di H45.");
    }

    [Test]
    public void StLh2_FeedsMs4OnlyWhenDoneBefore_T9_T10()
    {
        var ds = Only(1541, 1503);

        // T9: LH2 H43 -> tawaran catatan (17104) muncul di MS4 H45
        var rt9 = Eligible(ds, 43, "ms3_selesai");
        Assert.IsTrue(Fires(rt9, 1541, 43, SimTimeBlock.Malam));
        var ms4 = Fire(rt9, 45, SimTimeBlock.Pagi).Single(x => x.eventId == 1503);
        Assert.IsTrue(Has(rt9, "ms4_ada_lh2") && ms4.chosenOptionIds.Any(o => o == 17101 || o == 17102), "T9.");

        // T10: LH2 H46 sesudah MS4 -> tawaran tidak pernah ada dan ms4_ta tidak dihitung ulang
        var rt10 = Eligible(ds, 45, "ms3_selesai");
        var ms4b = Fire(rt10, 45, SimTimeBlock.Pagi).Single(x => x.eventId == 1503);
        Assert.IsFalse(Has(rt10, "ms4_ada_lh2") || ms4b.chosenOptionIds.Any(o => o == 17101 || o == 17102), "T10.");
        int ta = rt10.flags["ms4_ta"];
        Assert.IsFalse(Fires(rt10, 1541, 45, SimTimeBlock.Malam), "Arc tidak berbagi hari dengan main story.");
        Assert.IsTrue(Fires(rt10, 1541, 46, SimTimeBlock.Malam));
        Assert.AreEqual(ta, rt10.flags["ms4_ta"], "T10.");
        Assert.IsFalse(Has(rt10, "ms4_ada_lh2"), "T10.");
    }

    [Test]
    public void StLh2_Variants_T11ToT14()
    {
        // T11: gate_lp_lab
        var rt = Eligible(_dataset);
        rt.state.lp = _cfg.GateLpLab - 1;
        Assert.AreEqual(18509, RouteNext(18508, rt));
        rt.state.lp = _cfg.GateLpLab;
        Assert.AreEqual(18510, RouteNext(18508, rt));

        // T12: proyek pribadinya, dengan atau tanpa bantuan di MS3
        var plain = Path(43, new int[0]);
        var ms3 = Path(43, new int[0], "ms3_bantu_lh");
        Assert.IsTrue(plain.Contains(18590) && !plain.Contains(18584) && !plain.Contains(18516), "T12.");
        Assert.IsTrue(ms3.Contains(18584) && ms3.Contains(18516) && !ms3.Contains(18590), "T12.");

        // T13: spanduk dan Open House menurut hari
        var h46 = Path(46, new int[0]);
        Assert.IsTrue(plain.Contains(18504) && plain.Contains(18603) && !plain.Contains(18505) && !plain.Contains(18605), "T13: H43.");
        Assert.IsTrue(h46.Contains(18505) && h46.Contains(18605) && !h46.Contains(18504) && !h46.Contains(18603), "T13: H46.");

        // T14: "Whose name?" hanya bila ada flag nama
        Assert.AreEqual(18614, plain[plain.IndexOf(18608) + 1], "T14.");
        foreach (string f in new[] { "ms2_haoran_dicantumkan", "ms3_nama_lengkap", "ms4_nama_diperbaiki" })
        {
            var path = Path(43, new int[0], f);
            Assert.IsTrue(path.Contains(18609), $"T14: {f}.");
            CollectionAssert.AreEqual(plain, path.Where(plain.Contains), $"T14: alur selebihnya utuh ({f}).");
        }

        // Callback lain
        Assert.IsFalse(plain.Contains(18520) || plain.Contains(18543) || plain.Contains(18545));
        Assert.IsTrue(Path(43, new int[0], "lh1_pribadi").Contains(18520));
        Assert.IsTrue(Path(43, new int[0], "dr_lh2_tanya").Contains(18543));
        Assert.IsTrue(Path(43, new int[0], "dr_lh2_ambil").Contains(18545));
        Assert.IsTrue(Path(43, new[] { 18505 }, "lh1_satu_baris").Contains(18557));
        Assert.IsFalse(Path(43, new[] { 18505 }).Contains(18557));

        // Pesan pagi mengikuti Pilihan 3; tabel penutup empat baris (Lampiran E, S5)
        foreach (var (opt, node) in new[] { (18508, 18637), (18509, 18640), (18510, 18631) })
        {
            var path = Path(43, new[] { opt });
            foreach (int n in new[] { 18631, 18637, 18640 }) Assert.AreEqual(n == node, path.Contains(n), $"Opsi {opt}, node {n}.");
            Assert.IsTrue(path.Contains(18644));
        }
        Assert.AreEqual(4, _dataset.nodesById[18644].dialogueText.Split('\n').Length);
    }

    [Test]
    public void StLh2_AllCombinations_T15()
    {
        var ds = Only(1541);
        AssertRange(() => Eligible(ds), 1541, 36, 0, 5, "T15");
        foreach (var (rt, rec, delta) in AllPaths(() => Eligible(ds), 1541))
        {
            string id = string.Join(",", rec.chosenOptionIds);
            Assert.AreEqual(rec.chosenOptionIds.Sum(o => OptionGx[o]), delta, $"Lampiran B: {id}");
            foreach (var group in new[]
            {
                new[] { "lh2_minta_satu", "lh2_baozi", "lh2_punya_siapa" },
                new[] { "lh2_lugas", "lh2_halus", "lh2_jangan_jawab", "lh2_tidak_pertama" },
                new[] { "lh2_balik_ponsel", "lh2_bangunkan", "lh2_balas_untuknya" }
            })
                Assert.AreEqual(1, group.Count(f => Has(rt, f)), $"Lampiran A, flag eksklusif: {id}");
            Assert.IsTrue(Has(rt, "lh2_done") && rt.consumedSlotByEventAction, id);
        }
    }

    [Test]
    public void StLh_FullChain_ReachesMs5()
    {
        var rt = NewRuntime(Only(1540, 1545, 1541, 1546, 1522), 25, SimTimeBlock.Malam, _cfg.Lh2MinGx, "ms4_selesai");
        Assert.IsTrue(Fires(rt, 1540, 25, SimTimeBlock.Malam));
        Assert.IsTrue(Fires(rt, 1541, 43, SimTimeBlock.Malam));
        Assert.AreEqual(EndingRules.ArcTuntas, EndingRules.ArcStatus(102, f => Has(rt, f)));
        var ms5 = Fire(rt, 58, SimTimeBlock.Pagi).Single(x => x.eventId == 1522);
        Assert.IsTrue(Has(rt, "ms5_ada_lh1") && Has(rt, "ms5_ada_lh2"));
        var path = PathOf(rt, ms5);
        Assert.IsTrue(path.Contains(17225) && path.Contains(17242), "Pesan dan kursi kedua dari lorong.");
        foreach (var e in new[] { 1545, 1546 }) Assert.IsFalse(rt.completedEvents.Contains(e));
    }
}
#endif
