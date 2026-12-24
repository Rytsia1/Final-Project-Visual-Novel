#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>Verifikasi Fase 7v: ST-LH1 Grup Kelas (1540, fallback 1545). Kasus T1-T15 Lampiran D st_lh1_grup_kelas.md.</summary>
[TestFixture]
public class Fase7vStLh1LiHaoranBvaTests : ArcBvaTestBase
{
    protected override int Npc => 102;
    protected override SimTimeBlock Block => SimTimeBlock.Malam;

    /// <summary>Lampiran B: nilai Guanxi tiap opsi.</summary>
    private static readonly Dictionary<int, int> OptionGx = new Dictionary<int, int>
    {
        { 18301, -1 }, { 18302, 1 }, { 18303, 1 }, { 18304, 0 },
        { 18305, 2 }, { 18306, -1 }, { 18307, 2 },
        { 18308, 1 }, { 18309, 2 }, { 18310, 0 }
    };

    private SimEventRuntime Eligible(SimEventDataset ds, params string[] flags) =>
        NewRuntime(ds, 25, SimTimeBlock.Malam, _cfg.Lh1MinGx, flags);

    private List<int> Path(int[] picks, params string[] flags)
    {
        var rt = Eligible(Only(1540), flags);
        Pick(rt, picks);
        return PathOf(rt, Fire(rt, 25, SimTimeBlock.Malam).Single());
    }

    [Test]
    public void StLh1_Gates_T1ToT4()
    {
        Assert.AreEqual(30, _cfg.Lh1MinGx);
        AssertGates(1540, 25, _cfg.Lh1MinGx);
    }

    [Test]
    public void StLh1_WindowKnownBurnoutAndFallback_T5ToT7_T10_T15()
    {
        var ds = Only(1540, 1545, 1541, 1546);
        var blocks = new[] { SimTimeBlock.Pagi, SimTimeBlock.Siang, SimTimeBlock.Malam };
        for (int day = 24; day <= 30; day++)
        {
            foreach (var block in blocks)
            {
                // T5 + T6: hanya Malam H25, H27, H28
                bool expected = block == SimTimeBlock.Malam && (day == 25 || day == 27 || day == 28);
                Assert.AreEqual(expected, Fires(NewRuntime(ds, day, block, 60), 1540, day, block), $"T5/T6: H{day} {block}.");

                // T7: belum kenal Haoran -> tidak ada LH1 maupun fallback
                var stranger = NewRuntime(ds, day, block, 60);
                stranger.state.FindRelation(102).affectionState = -1;
                Assert.IsEmpty(Fire(stranger, day, block), $"T7: H{day} {block}.");

                // T15: fallback hanya H29, bukan Malam (Malam H29 milik event 1466)
                Assert.AreEqual(day == 29 && block != SimTimeBlock.Malam, Fires(NewRuntime(ds, day, block, 0), 1545, day, block), $"T15: H{day} {block}.");
            }
        }

        // T10: Burnout H25 menunda ke H27, lalu tidak ada fallback
        var rt10 = Eligible(ds);
        rt10.state.isBurnedOut = true;
        Assert.IsFalse(Fires(rt10, 1540, 25, SimTimeBlock.Malam));
        rt10.state.isBurnedOut = false;
        Assert.IsTrue(Fires(rt10, 1540, 27, SimTimeBlock.Malam), "T10: maju di H27.");
        Assert.IsFalse(Fires(rt10, 1540, 28, SimTimeBlock.Malam), "ONCE.");
        Assert.IsFalse(Fires(rt10, 1545, 29, SimTimeBlock.Pagi), "T10: tanpa fallback sesudah lh1_done.");

        // T15: jendela habis -> lh1_missed, LH2 dan fallback-nya tidak pernah muncul
        var rt15 = Eligible(ds);
        Assert.IsTrue(Fires(rt15, 1545, 29, SimTimeBlock.Pagi));
        Assert.IsTrue(Has(rt15, "lh1_missed") && !Has(rt15, "lh1_done"));
        rt15.state.FindRelation(102).guanxiScore = 100;
        for (int day = 30; day <= 60; day++)
            foreach (var block in blocks)
                Assert.IsEmpty(Fire(rt15, day, block), $"T15: H{day} {block}.");
    }

    [Test]
    public void StLh1_SharingADayWithOtherArcs_T8_T9()
    {
        SimEventRuntime WithEa(int day, SimTimeBlock block)
        {
            var rt = NewRuntime(Only(1511, 1530, 1540), day, block, _cfg.Lh1MinGx, "ea1_done");
            foreach (var (npc, gx) in new[] { (104, _cfg.Ea2MinGx), (103, _cfg.Ym1MinGx) })
            {
                var rel = rt.state.FindRelation(npc);
                rel.affectionState = 1;
                rel.guanxiScore = gx;
                rel.lonelinessMeter = 10;
            }
            return rt;
        }

        // T8: prioritas sama, ID kecil dulu. EventManager (game) berhenti sesudah satu event cerita, jadi LH1 mundur ke H27;
        // SimEventRunner masih bisa memutar event kedua di pemicu yang sama. Yang dikunci di sini hanya urutannya.
        var fired = Fire(WithEa(25, SimTimeBlock.Malam), 25, SimTimeBlock.Malam).Select(x => x.eventId).ToList();
        Assert.AreEqual(1511, fired.First(), "T8: EA2 lebih dulu.");
        Debug.Log("[LH1 T8] H25 Malam (simulator): " + string.Join(",", fired));
        Assert.IsTrue(Fires(Eligible(Only(1540)), 1540, 27, SimTimeBlock.Malam), "T8: LH1 masih bisa di H27.");

        // T9: YM1 Siang dan LH1 Malam boleh jatuh di hari yang sama
        var rt9 = WithEa(28, SimTimeBlock.Siang);
        rt9.flags["ea2_done"] = 1;
        rt9.completedEvents.Add(1511);
        Assert.IsTrue(Fires(rt9, 1530, 28, SimTimeBlock.Siang));
        Assert.IsTrue(Fires(rt9, 1540, 28, SimTimeBlock.Malam));

        // Aturan yang memang ada: main story di hari yang sama menunda arc
        var rtMain = Eligible(Only(1540));
        rtMain.history.Record(1501, 25, "FULL");
        Assert.IsFalse(Fires(rtMain, 1540, 25, SimTimeBlock.Malam));
        Assert.IsTrue(Fires(rtMain, 1540, 27, SimTimeBlock.Malam));
    }

    [Test]
    public void StLh1_VariantsAndCallbacks_T11_T12()
    {
        // T11: varian Adegan 3 per Pilihan 1; "Zhang Yue menarik satu pesan" (18402) hanya pada A
        var scene3 = new Dictionary<int, int> { { 18301, 18364 }, { 18302, 18369 }, { 18303, 18374 }, { 18304, 18379 } };
        foreach (int opt in scene3.Keys)
        {
            var path = Path(new[] { opt });
            foreach (var kv in scene3) Assert.AreEqual(kv.Key == opt, path.Contains(kv.Value), $"T11: opsi {opt}, node {kv.Value}.");
            Assert.AreEqual(opt == 18301, path.Contains(18402), $"T11: opsi {opt}.");
            Assert.AreEqual(opt == 18301, path.Contains(18331), "Pesan Wang Siyuan varian A.");
            Assert.AreEqual(opt != 18301, path.Contains(18333), "Pesan Wang Siyuan varian lain.");
        }
        StringAssert.Contains("张悦撤回了一条消息", _dataset.nodesById[18402].dialogueText);

        // T12: tanpa e1401_* langsung ke kertas tempel; tiap flag menambah satu varian saja
        var plain = Path(new int[0]);
        Assert.AreEqual(18424, plain[plain.IndexOf(18420) + 1], "T12.");
        foreach (var (flag, node) in new[]
        {
            ("", 0), ("e1401_bantah_grup", 18413), ("e1401_iyakan_privat", 18417), ("e1401_diam_perbaiki", 18417), ("e1401_lewat_haoran", 18421)
        })
        {
            var path = flag == "" ? plain : Path(new int[0], flag);
            foreach (int n in new[] { 18413, 18417, 18421 }) Assert.AreEqual(n == node, path.Contains(n), $"T12: '{flag}', node {n}.");
            CollectionAssert.AreEqual(plain, path.Where(plain.Contains), $"T12: alur selebihnya utuh ('{flag}').");
        }

        // Callback lain: kancing (hanya di 2C) dan dua menit MS2
        foreach (string f in new[] { "d8_hr_kancing_pelan", "d8_hr_kancing_keras" })
            Assert.IsTrue(Path(new[] { 18307 }, f).Contains(18352), f);
        Assert.IsFalse(Path(new[] { 18307 }).Contains(18352));
        Assert.IsTrue(Path(new int[0], "ms2_haoran_cek").Contains(18428));
        Assert.IsFalse(plain.Contains(18428));

        var rt = Eligible(_dataset);
        rt.state.lp = _cfg.LpTier1 - 1;
        Assert.AreEqual(18308, RouteNext(18306, rt));
        rt.state.lp = _cfg.LpTier1;
        Assert.AreEqual(18307, RouteNext(18306, rt));
    }

    [Test]
    public void StLh1_AllCombinations_T13()
    {
        var ds = Only(1540);
        AssertRange(() => Eligible(ds), 1540, 36, -2, 5, "T13");
        foreach (var (rt, rec, delta) in AllPaths(() => Eligible(ds), 1540))
        {
            string id = string.Join(",", rec.chosenOptionIds);
            Assert.AreEqual(rec.chosenOptionIds.Sum(o => OptionGx[o]), delta, $"Lampiran B: {id}");
            foreach (var group in new[]
            {
                new[] { "lh1_koreksi_grup", "lh1_pribadi", "lh1_tanya_grup", "lh1_diam" },
                new[] { "lh1_tunjuk_foto", "lh1_tegur_keras", "lh1_ajak_keluar" },
                new[] { "lh1_satu_baris", "lh1_nama_devano", "lh1_maaf_panjang" }
            })
                Assert.AreEqual(1, group.Count(f => Has(rt, f)), $"Lampiran A, flag eksklusif: {id}");
            Assert.IsTrue(Has(rt, "lh1_done") && !Has(rt, "lh1_missed") && rt.consumedSlotByEventAction, id);
        }
    }

    [Test]
    public void StLh1_CountsAsMs3Helper_T14()
    {
        var rt = NewRuntime(Only(1540, 1502), 25, SimTimeBlock.Malam, _cfg.Lh1MinGx, "ms2_selesai");
        Assert.IsTrue(Fires(rt, 1540, 25, SimTimeBlock.Malam));
        Assert.IsTrue(Fires(rt, 1502, 34, SimTimeBlock.Malam));
        Assert.IsTrue(Has(rt, "ms3_ada_lh"), "T14.");
        Assert.AreEqual(1, rt.flags["ms3_n_beat"], "T14.");
    }

    [Test]
    public void StLh_Simulation60Days_AllArchetypes()
    {
        foreach (SurveyArchetype arc in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var res = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, _dataset);
            Assert.AreEqual(0, res.maxConsecutiveSoftlockDays, $"[{arc}]: softlock wajib 0.");
            bool F(string f) => res.finalFlags.TryGetValue(f, out int v) && v >= 1;
            Debug.Log($"[LH Audit] {arc}: " + string.Join(", ", new[] { "lh1", "lh2" }.Select(b => $"{b}={(F(b + "_done") ? "done" : F(b + "_missed") ? "missed" : "-")}")));
            Assert.IsTrue(F("lh1_done") ^ F("lh1_missed"), $"[{arc}]: tepat satu dari lh1_done / lh1_missed.");
            Assert.AreEqual(F("lh1_done"), F("lh2_done") ^ F("lh2_missed"), $"[{arc}]: LH2 hanya sesudah LH1.");
        }
    }
}
#endif
