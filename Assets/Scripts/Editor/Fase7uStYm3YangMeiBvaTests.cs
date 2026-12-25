#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Tokimemo.Simulation;

/// <summary>
/// Verifikasi Fase 7u: ST-YM3 Pameran (1532, fallback 1537), tambal event 10 dan 1475, serta rantai YM1-YM2-YM3-MS5A.
/// Kasus T1-T20 Lampiran D st_ym3_pameran.md.
/// </summary>
[TestFixture]
public class Fase7uStYm3YangMeiBvaTests : ArcBvaTestBase
{
    private static readonly string[] FotoJanji = { "ym1_jalur_foto", "ym1_foto_janji" };
    private static readonly string[] FotoTanpaJanji = { "ym1_jalur_foto", "ym1_foto_tanpa_janji" };
    private static readonly string[] Sketsa = { "ym1_jalur_sketsa" };

    private SimEventRuntime Eligible(SimEventDataset ds, params string[] flags) =>
        NewRuntime(ds, 55, SimTimeBlock.Siang, _cfg.Ym3MinGx, flags.Concat(new[] { "ym1_done", "ym2_done" }).ToArray());

    private (SimEventRuntime rt, SimEventLogRecord rec, int delta, List<int> path) Play(int[] picks, params string[] flags)
    {
        var rt = Eligible(Only(1532), flags);
        Pick(rt, picks);
        int before = Gx(rt);
        var rec = Fire(rt, 55, SimTimeBlock.Siang).Single();
        return (rt, rec, Gx(rt) - before, PathOf(rt, rec));
    }

    [Test]
    public void StYm3_Gates_T1ToT4()
    {
        Assert.AreEqual(60, _cfg.Ym3MinGx);
        AssertGates(1532, 55, _cfg.Ym3MinGx, "ym1_done", "ym2_done");
    }

    [Test]
    public void StYm3_WindowPrereqAndFallback_T5_T6_T18()
    {
        var ds = Only(1532, 1537);
        for (int day = 53; day <= 59; day++)
        {
            foreach (SimTimeBlock block in new[] { SimTimeBlock.Pagi, SimTimeBlock.Siang, SimTimeBlock.Malam })
            {
                var rt = NewRuntime(ds, day, block, 60, "ym1_done", "ym2_done");
                var fired = Fire(rt, day, block).Select(x => x.eventId).ToList();
                bool main = block == SimTimeBlock.Siang && (day == 55 || day == 56);
                bool fallback = day == 57 && block != SimTimeBlock.Malam;
                Assert.AreEqual(main, fired.Contains(1532), $"T5: H{day} {block}.");
                Assert.AreEqual(fallback, fired.Contains(1537), $"T18: H{day} {block}.");
                Assert.AreEqual(fallback, Has(rt, "ym3_missed"), $"T18: H{day} {block}.");
                Assert.IsEmpty(Fire(NewRuntime(ds, day, block, 60, "ym1_done", "ym2_missed"), day, block), $"T6: H{day} {block}.");
            }
        }

        var rtBurn = Eligible(ds);
        rtBurn.state.isBurnedOut = true;
        Assert.IsFalse(Fires(rtBurn, 1532, 55, SimTimeBlock.Siang));
        rtBurn.state.isBurnedOut = false;
        Assert.IsTrue(Fires(rtBurn, 1532, 56, SimTimeBlock.Siang), "Burnout H55 menunda ke H56.");
        Assert.IsFalse(Fires(rtBurn, 1537, 57, SimTimeBlock.Pagi), "Tanpa fallback sesudah ym3_done.");
    }

    [Test]
    public void StYm3_FullDatasetPriority_AndEvent10StopsAtH54_T7_T8()
    {
        var rt = Eligible(_dataset);
        var siang = Fire(rt, 55, SimTimeBlock.Siang).Where(x => x.mode == EventLogMode.FULL).Select(x => x.eventId).ToList();
        UnityEngine.Debug.Log("[YM3 T7] H55 Siang: " + string.Join(",", siang));
        Assert.AreEqual(1532, siang.First(), "T7/T8: YM3 (P60) maju pertama di H55 Siang.");
        Assert.IsFalse(siang.Contains(10), "T8: event 10 tidak muncul sesudah H54.");
        var malam = Fire(rt, 55, SimTimeBlock.Malam).Where(x => x.mode == EventLogMode.FULL).Select(x => x.eventId);
        Assert.IsTrue(siang.Concat(malam).Contains(1482), "T7: 1482 tetap tayang di H55.");

        var ds10 = Only(10);
        Assert.IsTrue(Fires(NewRuntime(ds10, 54, SimTimeBlock.Siang, 45), 10, 54, SimTimeBlock.Siang), "T8: event 10 di H54.");
        for (int day = 55; day <= 60; day++)
            Assert.IsFalse(Fires(NewRuntime(ds10, day, SimTimeBlock.Siang, 45), 10, day, SimTimeBlock.Siang), $"T8: event 10 di H{day}.");
    }

    [Test]
    public void StYm3_PhotoPathAndPromise_T9ToT12()
    {
        // T9
        Assert.IsTrue(Play(new int[0], "ym1_jalur_foto").path.Contains(18079), "T9: jalur foto -> 3F.");
        Assert.IsTrue(Play(new int[0], "ym1_jalur_foto", "ym1_hapus").path.Contains(18104), "T9: foto dihapus -> 3S.");
        Assert.IsTrue(Play(new int[0], "ym1_jalur_sketsa").path.Contains(18104), "T9: sketsa -> 3S.");

        // T10-T12: jalur dasar 1A +1, 2B +1, 4B +2, 5B 0 = +4 (5X B = 0 bila foto ditunjukkan)
        int[] rest = { 18001, 18005, 18017, 18022, 18020 };
        foreach (var (opts, gxJanji, gxTanpa, flag) in new[]
        {
            (new[] { 18007, 18008 }, -10, -4, "ym3_foto_ditunjukkan"),
            (new[] { 18009, 18010 }, 5, 1, "ym3_foto_bohong"),
            (new[] { 18011, 18012 }, 5, 3, "ym3_foto_tanya")
        })
        {
            bool ingkar = gxJanji < 0;
            var j = Play(rest.Concat(opts).ToArray(), FotoJanji);
            Assert.AreEqual(4 + gxJanji, j.delta, $"T10/T11: {flag} dengan janji.");
            Assert.IsTrue(Has(j.rt, flag));
            Assert.AreEqual(ingkar, Has(j.rt, "ym3_janji_ingkar"));
            Assert.AreEqual(!ingkar, Has(j.rt, "ym3_janji_ditepati"));
            Assert.IsTrue(Has(j.rt, "ym3_done"), "ym3_done tetap terset walau janji diingkari (keputusan Dio).");

            foreach (var flags in new[] { FotoTanpaJanji, new[] { "ym1_jalur_foto" } })
            {
                var t = Play(rest.Concat(opts).ToArray(), flags);
                Assert.AreEqual(4 + gxTanpa, t.delta, $"T10-T12: {flag} tanpa janji.");
                Assert.IsTrue(Has(t.rt, flag));
                Assert.IsFalse(Has(t.rt, "ym3_janji_ingkar") || Has(t.rt, "ym3_janji_ditepati"), "T12: tanpa flag janji.");
            }
        }
    }

    [TestCase(18010, "d6_galeri_yangmei", "18233")]
    [TestCase(18008, "ym1_foto_tanpa_janji", "18235")]
    [TestCase(18010, "ym1_foto_tanpa_janji", "18243,18244,18245")]
    [TestCase(18012, "ym1_foto_tanpa_janji", "18237,18243,18244,18245")]
    [TestCase(18008, "ym1_foto_hak_dia", "")]
    [TestCase(18010, "ym1_foto_hak_dia", "18239,18240,18241")]
    [TestCase(18012, "ym1_foto_hak_dia", "18237,18239,18240,18241")]
    public void StYm3_PilihanDiingat_T20(int opsi, string flag, string nodes)
    {
        bool Baru(int id) => id >= 18232 && id <= 18289;
        bool Ingat(int id) => Baru(id) && string.IsNullOrWhiteSpace(_dataset.nodesById[id].conditionExpr); // PathOf ikut mencatat router
        var tanpa = Play(new[] { opsi }, "ym1_jalur_foto");
        var dengan = Play(new[] { opsi }, "ym1_jalur_foto", flag);
        CollectionAssert.IsEmpty(tanpa.path.Where(Ingat));
        CollectionAssert.AreEqual(nodes.Split(new[] { ',' }, System.StringSplitOptions.RemoveEmptyEntries).Select(int.Parse), dengan.path.Where(Ingat));
        CollectionAssert.AreEqual(tanpa.path.Where(id => !Baru(id)), dengan.path.Where(id => !Baru(id)), "Sisa adegan sama persis");
        Assert.AreEqual(tanpa.delta, dengan.delta);
        CollectionAssert.IsEmpty(Play(new int[0], "ym1_jalur_sketsa", flag).path.Where(Ingat), "Hanya jalur FOTO");
    }

    [Test]
    public void StYm3_EndingsNameAndEchoes_T13ToT16()
    {
        // T13
        var shown = Play(new[] { 18008 }, FotoTanpaJanji);
        Assert.IsTrue(shown.path.Contains(18186) && !shown.path.Contains(18198), "T13: 5X, bukan 5.");
        Assert.IsTrue(shown.path.Contains(18124) && shown.path.Contains(18228) && !shown.path.Contains(18230), "T13: pintu tertutup.");
        Assert.IsTrue(Has(shown.rt, "ym3_done"));
        var kept = Play(new[] { 18012 }, FotoTanpaJanji);
        Assert.IsTrue(kept.path.Contains(18198) && !kept.path.Contains(18186) && kept.path.Contains(18230));

        // T14
        var tolak = Play(new[] { 18003 }, Sketsa);
        Assert.IsTrue(tolak.path.Contains(18179) && tolak.path.Contains(18180) && tolak.path.Contains(18181), "T14.");
        StringAssert.Contains("Ini bukan untuk suaranya", _dataset.nodesById[18180].dialogueText);
        Assert.IsFalse(Play(new[] { 18001 }, Sketsa).path.Contains(18180), "T14: hanya bila ditolak.");

        // T15: tanpa flag nama (d6_nama_diam tidak dihitung) -> ruang kosong dan ym3_nama_baru, di Pilihan 5 dan 5X
        foreach (var flags in new[] { Sketsa, Sketsa.Append("d6_nama_diam").ToArray() })
        {
            foreach (int opt in new[] { 18021, 18022, 18023 })
            {
                var r = Play(new[] { opt }, flags);
                Assert.IsTrue(r.path.Contains(18169) && !r.path.Contains(18166) && Has(r.rt, "ym3_nama_baru"), $"T15: opsi {opt}.");
            }
        }
        foreach (int opt in new[] { 18019, 18020 })
            Assert.IsTrue(Has(Play(new[] { 18008, opt }, FotoTanpaJanji).rt, "ym3_nama_baru"), $"T15: opsi {opt}.");
        foreach (string n in NameFlags)
        {
            var r = Play(new int[0], "ym1_jalur_sketsa", n);
            Assert.IsTrue(r.path.Contains(18166) && !r.path.Contains(18169) && !Has(r.rt, "ym3_nama_baru"), $"T15: {n}.");
        }

        // T16: Pilihan 4 B
        foreach (var (flag, node) in new[] { ("ym2_ketukan", 18134), ("ym2_hitung", 18136), ("ym2_desak", 0) })
        {
            var path = Play(new[] { 18017 }, "ym1_jalur_sketsa", flag).path;
            foreach (int n in new[] { 18134, 18136 }) Assert.AreEqual(n == node, path.Contains(n), $"T16: {flag}, node {n}.");
        }

        // Callback lain
        var rt = Eligible(_dataset);
        foreach (var (router, flag, yes, no) in new[]
        {
            (18005, "ms4_cadangan_dua", 18006, 18007), (18019, "ym2_rekam_langkah", 18020, 18021), (18051, "helped_yang_mei_art", 18052, 18053),
            (18156, "ym1_tertawa", 18157, 18160), (18176, "ms3_bantu_ym", 18177, 18178)
        })
        {
            Assert.AreEqual(no, RouteNext(router, rt), flag);
            rt.flags[flag] = 1;
            Assert.AreEqual(yes, RouteNext(router, rt), flag);
        }
    }

    [Test]
    public void StYm3_AllCombinations_T17()
    {
        var ds = Only(1532);
        AssertRange(() => Eligible(ds, FotoJanji), 1532, 216, -12, 10, "T17: foto dengan janji");
        AssertRange(() => Eligible(ds, FotoTanpaJanji), 1532, 216, -6, 8, "T17: foto tanpa janji");
        AssertRange(() => Eligible(ds, Sketsa), 1532, 243, -4, 8, "T17: tanpa foto");

        foreach (var (rt, rec, _) in AllPaths(() => Eligible(ds, FotoJanji), 1532))
        {
            string id = string.Join(",", rec.chosenOptionIds);
            Assert.AreEqual(18231, PathOf(rt, rec).Last(), $"Semua jalur berakhir di 18231 ({id}).");
            Assert.IsTrue(Has(rt, "ym3_done"), id);
            Assert.IsTrue(Has(rt, "ym3_janji_ditepati") ^ Has(rt, "ym3_janji_ingkar"), id);
        }
    }

    [Test]
    public void YangMeiArc_FullChain_ToMs5a_T19()
    {
        var rt = NewRuntime(Only(1530, 1531, 1532, 1535, 1536, 1537, 1522), 26, SimTimeBlock.Siang, _cfg.Ym1MinGx, "d6_foto_yangmei", "ms4_selesai");
        Assert.AreEqual(EndingRules.ArcTerlewat, EndingRules.ArcStatus(Ym, f => Has(rt, f)));
        Assert.IsTrue(Fires(rt, 1530, 26, SimTimeBlock.Siang));
        rt.state.FindRelation(Ym).guanxiScore = _cfg.Ym2MinGx;
        Assert.IsTrue(Fires(rt, 1531, 38, SimTimeBlock.Siang));
        Assert.AreEqual(EndingRules.ArcSebagian, EndingRules.ArcStatus(Ym, f => Has(rt, f)));
        rt.state.FindRelation(Ym).guanxiScore = _cfg.Ym3MinGx;
        Assert.IsTrue(Fires(rt, 1532, 55, SimTimeBlock.Siang));
        Assert.AreEqual(EndingRules.ArcTuntas, EndingRules.ArcStatus(Ym, f => Has(rt, f)));
        Assert.IsFalse(Has(rt, "ym1_missed") || Has(rt, "ym2_missed") || Has(rt, "ym3_missed"));

        var ms5 = Fire(rt, 58, SimTimeBlock.Pagi).Single(x => x.eventId == 1522);
        Assert.IsTrue(Has(rt, "ms5_ada_ym3"), "T19: MS5_INIT membaca ym3_done.");
        var path = PathOf(rt, ms5);
        Assert.IsTrue(path.Contains(17221), "T19: pesan 'terbuka satu senti'.");
        Assert.IsTrue(path.Contains(17246), "T19: celah pintu satu senti.");
        StringAssert.Contains("terbuka satu senti", _dataset.nodesById[17221].dialogueText);

        // MS5_INIT dengan YM1 saja -> varian pesan YM1; MS3_JALUR membaca ym1_done
        var rtYm1 = NewRuntime(Only(1522), 58, SimTimeBlock.Pagi, 40, "ym1_done", "ms4_selesai");
        Fire(rtYm1, 58, SimTimeBlock.Pagi);
        Assert.IsTrue(Has(rtYm1, "ms5_ada_ym1") && !Has(rtYm1, "ms5_ada_ym3"));
        Assert.AreEqual(17223, RouteNext(17222, rtYm1));
        foreach (bool done in new[] { true, false })
        {
            var rtMs3 = NewRuntime(_dataset, 34, SimTimeBlock.Pagi, 50);
            if (done) rtMs3.flags["ym1_done"] = 1;
            SimEventRunner.ExecuteActions("MS3_JALUR", rtMs3);
            Assert.AreEqual(done, Has(rtMs3, "ms3_ada_ym"), $"MS3_JALUR dengan ym1_done={done}.");
        }
    }

    [Test]
    public void Event1475_UsesNewVariantOnlyAfterYm3()
    {
        int[] lama = { 16078, 16079 }, baru = { 16087, 16088, 16089 };
        foreach (var (ym3, gx) in new[] { (true, 60), (false, 60), (true, 10) })
        {
            var rt = NewRuntime(Only(1475), 57, SimTimeBlock.Malam, gx);
            if (ym3) rt.flags["ym3_done"] = 1;
            Pick(rt, 16076);
            var path = PathOf(rt, Fire(rt, 57, SimTimeBlock.Malam).Single());
            bool pesan = gx >= _cfg.CompanionMinGuanxi;
            foreach (int n in lama) Assert.AreEqual(pesan && !ym3, path.Contains(n), $"Node {n}, ym3={ym3}, gx={gx}.");
            foreach (int n in baru) Assert.AreEqual(pesan && ym3, path.Contains(n), $"Node {n}, ym3={ym3}, gx={gx}.");
            Assert.IsTrue(path.Contains(16080), "Selalu kembali ke pilihan 16080.");
        }
    }
}
#endif
