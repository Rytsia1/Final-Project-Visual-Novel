#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Tokimemo.Simulation;

/// <summary>Verifikasi Fase 7y: ST-XB2 Menjelang UAS (1543, fallback 1548). Kasus T1-T15 Lampiran D st_xb2_menjelang_uas.md.</summary>
[TestFixture]
public class Fase7yStXb2XiangBaiBvaTests : ArcBvaTestBase
{
    protected override int Npc => 101;

    /// <summary>Lampiran B: nilai Guanxi tiap opsi.</summary>
    private static readonly Dictionary<int, int> OptionGx = new Dictionary<int, int>
    {
        { 18901, 1 }, { 18902, 1 }, { 18903, -1 },
        { 18904, 2 }, { 18905, 0 }, { 18906, -1 },
        { 18907, 2 }, { 18908, 2 }, { 18909, 2 }
    };

    /// <summary>Baris buku catatan per kelompok minggu, dan empat kalimat formulir.</summary>
    private static readonly int[] BookNodes = { 18939, 18941, 18943, 18945, 18947, 18949, 18950, 18952, 18954, 18956, 18958, 18961, 18962 };
    private static readonly int[] FormNodes = { 19019, 19022, 19023, 19024 };

    private SimEventRuntime Eligible(SimEventDataset ds, int day = 50, params string[] flags) =>
        NewRuntime(ds, day, SimTimeBlock.Siang, _cfg.Xb2MinGx, flags.Append("xb1_done").ToArray());

    private List<int> Path(int[] picks, params string[] flags)
    {
        var rt = Eligible(Only(1543), 50, flags);
        Pick(rt, picks);
        return PathOf(rt, Fire(rt, 50, SimTimeBlock.Siang).Single());
    }

    [Test]
    public void StXb2_Gates_T1ToT4()
    {
        Assert.AreEqual(35, _cfg.Xb2MinGx);
        AssertGates(1543, 50, _cfg.Xb2MinGx, "xb1_done");
    }

    [Test]
    public void StXb2_WindowPrereqBurnoutAndFallback_T5_T6_T15()
    {
        var ds = Only(1543, 1548);
        for (int day = 49; day <= 55; day++)
        {
            foreach (var block in new[] { SimTimeBlock.Pagi, SimTimeBlock.Siang, SimTimeBlock.Malam })
            {
                Assert.AreEqual(block == SimTimeBlock.Siang && day >= 50 && day <= 52, Fires(NewRuntime(ds, day, block, 60, "xb1_done"), 1543, day, block), $"T5: H{day} {block}.");
                Assert.IsEmpty(Fire(NewRuntime(ds, day, block, 60), day, block), $"T6: tanpa xb1_done, H{day} {block}.");
                Assert.AreEqual(day == 54 && block != SimTimeBlock.Pagi, Fires(NewRuntime(ds, day, block, 0, "xb1_done"), 1548, day, block), $"T15: H{day} {block}.");
            }
        }

        // Burnout H50 menunda ke H51, lalu tidak ada fallback
        var rt = Eligible(ds);
        rt.state.isBurnedOut = true;
        Assert.IsFalse(Fires(rt, 1543, 50, SimTimeBlock.Siang));
        rt.state.isBurnedOut = false;
        Assert.IsTrue(Fires(rt, 1543, 51, SimTimeBlock.Siang));
        Assert.IsFalse(Fires(rt, 1548, 54, SimTimeBlock.Siang));

        // T15: fallback sekali, status arc sebagian
        var rt15 = Eligible(ds);
        Assert.IsTrue(Fires(rt15, 1548, 54, SimTimeBlock.Siang));
        Assert.IsFalse(Fires(rt15, 1548, 54, SimTimeBlock.Malam));
        Assert.IsTrue(Has(rt15, "xb2_missed") && !Has(rt15, "xb2_done"));
        Assert.AreEqual(EndingRules.ArcSebagian, EndingRules.ArcStatus(101, f => Has(rt15, f)));
    }

    [Test]
    public void StXb2_BeatsMinor1481_T7()
    {
        var rt = Eligible(_dataset, 51);
        CollectionAssert.AreEqual(new[] { 1543 }, Fire(rt, 51, SimTimeBlock.Siang).Select(x => x.eventId), "T7: XB2 memakan blok, jadi 1481 hilang.");
    }

    [Test]
    public void StXb2_NotebookFollowsFlags_T8ToT11()
    {
        // T9: hanya xb1_done -> minggu keempat selalu ada, alur utuh
        CollectionAssert.AreEqual(new[] { 18950 }, Path(new int[0]).Where(BookNodes.Contains), "T9.");

        // T8: satu flag menambah tepat satu baris, urut minggu
        foreach (var (flag, node) in new[]
        {
            ("residence_late", 18939), ("ms1_tanya_publik", 18941), ("ms1_tanya_privat", 18943),
            ("ms2_mianzi_terima", 18945), ("ms2_mianzi_janji", 18947), ("ms2_mianzi_bantah", 18949),
            ("xb1_pura_paham", 18952), ("xb1_tanya_langkah", 18954), ("xb1_dari_awal", 18956), ("ms3_tandai_abu", 18958)
        })
            CollectionAssert.AreEqual(new[] { node, 18950 }.OrderBy(n => n), Path(new int[0], flag).Where(BookNodes.Contains), $"T8: {flag}.");
        CollectionAssert.AreEqual(new[] { 18939, 18943, 18947, 18950, 18956, 18958 },
            Path(new int[0], "residence_late", "ms1_tanya_privat", "ms2_mianzi_janji", "xb1_dari_awal", "ms3_tandai_abu").Where(BookNodes.Contains), "T8: buku penuh.");

        // T10 + T11: baris minggu keenam, komentar "hanya dua karakter" (18967), dan kalimat formulir
        foreach (var (flags, book, form) in new[]
        {
            (new[] { "ms3_tandai_abu" }, 18958, 19019),
            (new[] { "ms3_samarkan", "ms4_tautan_diakui" }, 18961, 19022),
            (new[] { "ms3_samarkan" }, 18962, 19023),
            (new string[0], 0, 19024)
        })
        {
            var path = Path(new int[0], flags);
            string id = string.Join("+", flags);
            foreach (int n in new[] { 18958, 18961, 18962 }) Assert.AreEqual(n == book, path.Contains(n), $"T10: '{id}', node {n}.");
            Assert.AreEqual(book == 18962, path.Contains(18967), $"T10: '{id}'.");
            CollectionAssert.AreEqual(new[] { form }, path.Where(FormNodes.Contains), $"T10/T11: '{id}'.");
        }
        StringAssert.StartsWith("他会问。", _dataset.nodesById[19024].dialogueText, "T11.");
    }

    [Test]
    public void StXb2_NamesTranslationAndDoor_T12_T13()
    {
        // T12: jumlah nama = jumlah teman; "kadang-kadang" (19003) hanya pada 0
        var friends = new[] { ("ea1_done", 18998), ("ym1_done", 19000), ("lh1_done", 19002) };
        for (int mask = 0; mask < 8; mask++)
        {
            var on = friends.Where((f, i) => (mask & (1 << i)) != 0).ToList();
            var path = Path(new[] { 18907 }, on.Select(f => f.Item1).ToArray());
            CollectionAssert.AreEqual(on.Select(f => f.Item2), path.Where(n => friends.Any(f => f.Item2 == n)), $"T12: {mask}.");
            Assert.AreEqual(mask == 0, path.Contains(19003), $"T12: {mask}.");
        }

        // T13: terjemahan Inggris di bawah lp_tier2
        var rt = Eligible(_dataset);
        rt.state.lp = _cfg.LpTier2 - 1;
        Assert.AreEqual(18964, RouteNext(18963, rt), "T13.");
        rt.state.lp = _cfg.LpTier2;
        Assert.AreEqual(18965, RouteNext(18963, rt), "T13.");

        // Pintu 1495 dan pilihan MS4
        var plain = Path(new int[0]);
        foreach (var (flag, node) in new[] { ("dr_xb2_dengar", 18917), ("dr_xb2_sapa", 18920), ("ms4_konsultasi", 18924), ("ms4_tawaran_ditolak", 18928) })
        {
            Assert.IsFalse(plain.Contains(node), flag);
            var path = Path(new int[0], flag);
            Assert.IsTrue(path.Contains(node), flag);
            CollectionAssert.AreEqual(plain, path.Where(plain.Contains), $"Alur selebihnya utuh ({flag}).");
        }
    }

    [Test]
    public void StXb2_BukanSuratYangItu_HanyaBilaGagalUts()
    {
        Assert.IsFalse(Path(new int[0]).Contains(19041));
        Assert.IsFalse(Path(new int[0], "uts_lulus").Contains(19041));
        var path = Path(new int[0], "uts_gagal");
        Assert.AreEqual(path.IndexOf(19041) + 1, path.IndexOf(18934));

        foreach (bool gagal in new[] { false, true })
        {
            var rt = Eligible(Only(1548), 54);
            if (gagal) rt.flags["uts_gagal"] = 1;
            Assert.AreEqual(gagal, PathOf(rt, Fire(rt, 54, SimTimeBlock.Siang).Single()).Contains(19093));
        }
    }

    [Test]
    public void StXb2_AllCombinations_T14()
    {
        var ds = Only(1543);
        AssertRange(() => Eligible(ds), 1543, 27, 0, 5, "T14");
        foreach (var (rt, rec, delta) in AllPaths(() => Eligible(ds), 1543))
        {
            string id = string.Join(",", rec.chosenOptionIds);
            Assert.AreEqual(rec.chosenOptionIds.Sum(o => OptionGx[o]), delta, $"Lampiran B: {id}");
            foreach (var group in new[]
            {
                new[] { "xb2_mundur", "xb2_sapa_pelan", "xb2_duduk_dulu" },
                new[] { "xb2_koreksi", "xb2_minta_hapus", "xb2_semua_benar" },
                new[] { "xb2_ada_nama", "xb2_rindu", "xb2_tetap_pensil" }
            })
                Assert.AreEqual(1, group.Count(f => Has(rt, f)), $"Lampiran A, flag eksklusif: {id}");
            Assert.IsTrue(Has(rt, "xb2_done") && rt.consumedSlotByEventAction, id);
        }
    }

    [Test]
    public void StXb_FullChain_ArcTuntas()
    {
        var rt = NewRuntime(Only(1542, 1547, 1543, 1548), 31, SimTimeBlock.Siang, _cfg.Xb2MinGx);
        Pick(rt, 18704);
        Assert.IsTrue(Fires(rt, 1542, 31, SimTimeBlock.Siang));
        var xb2 = Fire(rt, 50, SimTimeBlock.Siang).Single(x => x.eventId == 1543);
        Assert.IsTrue(PathOf(rt, xb2).Contains(18952), "Pilihan 2 XB1 terbaca di buku catatan.");
        Assert.AreEqual(EndingRules.ArcTuntas, EndingRules.ArcStatus(101, f => Has(rt, f)));
        foreach (var e in new[] { 1547, 1548 }) Assert.IsFalse(rt.completedEvents.Contains(e));
    }
}
#endif
