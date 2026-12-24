#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Tokimemo.Simulation;

/// <summary>Verifikasi Fase 7t: ST-YM2 Cuaca (1531, fallback 1536) dan tambal 1003. Kasus T1-T16 Lampiran D st_ym2_cuaca.md.</summary>
[TestFixture]
public class Fase7tStYm2YangMeiBvaTests : YangMeiArcTestBase
{
    private SimEventRuntime Eligible(SimEventDataset ds, params string[] flags) =>
        NewRuntime(ds, 38, SimTimeBlock.Siang, _cfg.Ym2MinGx, flags.Append("ym1_done").ToArray());

    private (SimEventRuntime rt, int delta, List<int> path) Play(int[] picks, params string[] flags)
    {
        var rt = Eligible(Only(1531), flags);
        Pick(rt, picks);
        int before = Gx(rt);
        var rec = Fire(rt, 38, SimTimeBlock.Siang).Single();
        return (rt, Gx(rt) - before, PathOf(rt, rec));
    }

    private static void SetStorm(SimEventRuntime rt, int day)
    {
        bool storm = WeatherSystem.GetWeatherForDay(day, WeatherSystem.CreateDefaultCalendar()) == WeatherState.HujanBadai;
        Assert.IsTrue(storm, $"H{day} harus hari badai.");
        rt.flags["weather_thunderstorm"] = 1;
    }

    [Test]
    public void StYm2_Gates_T1ToT4()
    {
        Assert.AreEqual(45, _cfg.Ym2MinGx);
        AssertGates(1531, 38, _cfg.Ym2MinGx, "ym1_done");
    }

    [Test]
    public void StYm2_WindowPrereqBurnoutAndFallback_T5ToT8_T16()
    {
        var ds = Only(1531, 1536);

        // T5 + T6: hanya Siang H38 dan H44
        for (int day = 36; day <= 46; day++)
        {
            foreach (SimTimeBlock block in new[] { SimTimeBlock.Pagi, SimTimeBlock.Siang, SimTimeBlock.Malam })
            {
                bool expected = block == SimTimeBlock.Siang && (day == 38 || day == 44);
                Assert.AreEqual(expected, Fires(NewRuntime(ds, day, block, 60, "ym1_done"), 1531, day, block), $"T5/T6: H{day} {block}.");
                // T7: tanpa ym1_done tidak ada YM2 maupun fallback
                Assert.IsEmpty(Fire(NewRuntime(ds, day, block, 60), day, block), $"T7: H{day} {block}.");
            }
        }

        // T8: Burnout H38 menunda ke H44
        var rt8 = Eligible(ds);
        rt8.state.isBurnedOut = true;
        Assert.IsFalse(Fires(rt8, 1531, 38, SimTimeBlock.Siang));
        rt8.state.isBurnedOut = false;
        Assert.IsTrue(Fires(rt8, 1531, 44, SimTimeBlock.Siang), "T8: maju di H44.");
        Assert.IsFalse(Fires(rt8, 1536, 45, SimTimeBlock.Malam), "T8: tanpa fallback sesudah ym2_done.");

        // T16: fallback H45 Malam, cadangan H46 Malam, sekali saja
        foreach (int day in new[] { 45, 46 })
        {
            var rt = Eligible(ds);
            Assert.IsFalse(Fires(rt, 1536, day, SimTimeBlock.Siang), "T16: bukan Siang.");
            Assert.IsTrue(Fires(rt, 1536, day, SimTimeBlock.Malam), $"T16: fallback H{day} Malam.");
            Assert.IsTrue(Has(rt, "ym2_missed") && !Has(rt, "ym2_done"));
            Assert.IsFalse(Fires(rt, 1536, 46, SimTimeBlock.Malam), "T16: fallback sekali.");
        }
    }

    [Test]
    public void StYm2_FullDataset_PriorityOverMinorAndDoors_T9_T10()
    {
        var rt = Eligible(_dataset);
        rt.state.FindRelation(102).affectionState = 1;
        rt.state.FindRelation(104).affectionState = 1;
        var fired = Fire(rt, 38, SimTimeBlock.Siang).Where(x => x.mode == EventLogMode.FULL).Select(x => x.eventId).ToList();
        Assert.AreEqual(1531, fired.First(), "T9/T10: YM2 (P60) maju pertama di H38 Siang.");
        UnityEngine.Debug.Log("[YM2 T9/T10] H38 Siang: " + string.Join(",", fired));

        // Pintu yang belum terpicu di H38 masih punya jendela sesudahnya
        foreach (int door in new[] { 1492, 1493 })
        {
            Assert.GreaterOrEqual(_dataset.eventsById[door].maxDay, 40, $"T10: jendela {door}.");
            var ds = Only(door);
            var rtDoor = NewRuntime(ds, 39, SimTimeBlock.Siang, 45);
            rtDoor.state.FindRelation(102).affectionState = 1;
            rtDoor.state.FindRelation(104).affectionState = 1;
            Assert.IsTrue(Fires(rtDoor, door, 39, SimTimeBlock.Siang), $"T10: {door} masih bisa di H39.");
        }
    }

    [Test]
    public void Event1003_StopsAtH33_T11()
    {
        var ds = Only(1003);
        foreach (SimTimeBlock block in new[] { SimTimeBlock.Pagi, SimTimeBlock.Siang, SimTimeBlock.Malam })
        {
            var rt33 = NewRuntime(ds, 33, block, 30);
            SetStorm(rt33, 33);
            Assert.IsTrue(Fires(rt33, 1003, 33, block), $"T11: 1003 terpicu di H33 {block}.");
            foreach (int day in new[] { 38, 44, 49, 53, 57 })
            {
                var rt = NewRuntime(ds, day, block, 30);
                SetStorm(rt, day);
                Assert.IsFalse(Fires(rt, 1003, day, block), $"T11: 1003 tidak terpicu di H{day} {block}.");
            }
        }
        StringAssert.StartsWith("Dia tidak mengatakan apa-apa sampai lagunya hampir habis.", _dataset.nodesById[7302].dialogueText);
    }

    [Test]
    public void StYm2_OpeningsAndCallbacks_T12_T13()
    {
        // T12: tanpa dr_ym2_* langsung ke Pilihan 3; dengan keduanya, headphone lalu genggam
        var plain = Play(new int[0]).path;
        Assert.AreEqual(17882, plain[plain.IndexOf(17874) + 1], "T12.");
        Assert.IsFalse(plain.Contains(17869) || plain.Contains(17875), "T12.");
        var both = Play(new int[0], "dr_ym2_headphone", "dr_ym2_genggam").path;
        Assert.Less(both.IndexOf(17869), both.IndexOf(17875), "T12: headphone lebih dulu.");
        Assert.Greater(both.IndexOf(17869), 0);
        CollectionAssert.AreEqual(plain, both.Where(plain.Contains), "T12: alur selebihnya utuh.");

        // T13: empat pembuka; hapus/sketsa_tutup menang atas flag pamit
        foreach (var (flags, head) in new[]
        {
            (new[] { "ym1_hapus", "ym1_minta" }, 17803), (new[] { "ym1_sketsa_tutup", "ym1_mundur" }, 17803),
            (new[] { "ym1_minta" }, 17806), (new[] { "ym1_mundur" }, 17809), (new[] { "ym1_pamit_diam" }, 17811)
        })
        {
            var path = Play(new int[0], flags).path;
            foreach (int h in new[] { 17803, 17806, 17809, 17811 })
                Assert.AreEqual(h == head, path.Contains(h), $"T13: {string.Join("+", flags)}, node {h}.");
        }

        // Callback lain: MS3, celah pintu YM1, lelucon viola, desakan Pilihan 3 A
        Assert.IsFalse(plain.Contains(17814) || plain.Contains(17839) || plain.Contains(17928) || plain.Contains(17951));
        var echo = Play(new[] { 17807 }, "ms3_bantu_ym", "ym1_pintu_celah", "ym1_tertawa").path;
        Assert.IsTrue(echo.Contains(17814) && echo.Contains(17839) && echo.Contains(17928) && echo.Contains(17951));

        var rt = Eligible(_dataset);
        rt.state.lp = _cfg.LpTier1 - 1;
        Assert.AreEqual(17823, RouteNext(17821, rt));
        rt.state.lp = _cfg.LpTier1;
        Assert.AreEqual(17822, RouteNext(17821, rt));
    }

    [Test]
    public void StYm2_AllCombinations_T14_T15()
    {
        var ds = Only(1531);
        AssertRange(() => Eligible(ds), 1531, 81, -2, 5, "T14");
        foreach (var (rt, rec, _) in AllPaths(() => Eligible(ds), 1531))
        {
            string id = string.Join(",", rec.chosenOptionIds);
            bool langkah = rec.chosenOptionIds.Contains(17810);
            Assert.AreEqual(langkah, Has(rt, "ym2_rekam_langkah"), $"T15: {id}");
            Assert.AreEqual(!langkah, Has(rt, "ym2_rekam_sesudah"), $"T15: {id}");
            Assert.AreEqual(langkah, PathOf(rt, rec).Contains(17937), $"T15: {id}");
            Assert.IsTrue(Has(rt, "ym2_done") && Has(rt, "ym2_satu_senti") && rt.consumedSlotByEventAction, id);
        }

        // Nilai tiap opsi (Lampiran B), diukur terhadap jalur nol 1B/2C/3C/4B = +3
        int[] zero = { 17802, 17806, 17809, 17811 };
        Assert.AreEqual(3, Play(zero).delta);
        foreach (var (slot, opt, gx) in new[]
        {
            (0, 17801, 1), (0, 17803, 0), (1, 17804, 1), (1, 17805, -1), (2, 17807, -1), (2, 17808, 2), (3, 17810, 1), (3, 17812, 1)
        })
        {
            var picks = (int[])zero.Clone();
            picks[slot] = opt;
            Assert.AreEqual(3 - new[] { 0, 1, 2, 0 }[slot] + gx, Play(picks).delta, $"Lampiran B: opsi {opt}.");
        }
    }
}
#endif
