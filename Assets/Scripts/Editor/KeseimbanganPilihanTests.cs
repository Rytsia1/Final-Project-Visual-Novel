#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using Tokimemo.Simulation;

/// <summary>
/// Penjaga LAPORAN 39: titik pilihan yang hanya punya satu jawaban terbaik di semua angka tidak boleh bertambah.
/// Titik di <see cref="Disengaja"/> memang begitu karena jawabannya pelajaran adegan, punya akibat di luar angka,
/// atau hadiah pilihan sebelumnya.
/// </summary>
[TestFixture]
public class KeseimbanganPilihanTests : ArcBvaTestBase
{
    private static readonly HashSet<int> Disengaja = new HashSet<int>
    {
        10301, 12034, 12175, 13029, 13116, 13179, 14024, 14124, 14125, 15032, 15048, 15566, 15595, 15602, 16528,
        16615, 16714, 16717, 16846, 16848, 17671, 17693, 17717, 17829, 18079, 18104, 18186
    };

    [Test]
    public void SatuJawabanTerbaik_HanyaDiTitikYangDisengaja()
    {
        var nodes = NodeEventAktif().Where(_dataset.optionsByNode.ContainsKey).ToList();
        Assert.Greater(nodes.Count, 100, "Penelusuran event harus menemukan titik pilihan.");
        var satu = nodes.Where(n => HanyaSatuTerbaik(_dataset.optionsByNode[n])).OrderBy(n => n).ToList();
        CollectionAssert.IsEmpty(satu.Except(Disengaja), "Titik baru dengan satu jawaban terbaik. Seimbangkan, atau daftarkan bila disengaja.");
        CollectionAssert.IsEmpty(Disengaja.Except(satu), "Titik ini sudah seimbang; hapus dari daftar.");
    }

    private HashSet<int> NodeEventAktif()
    {
        var seen = new HashSet<int>();
        var stack = new Stack<int>(_dataset.eventsById.Values.Where(e => e.isEnabled).SelectMany(e => new[] { e.startNodeId, e.failLanguageNodeId, e.failMianziNodeId }));
        while (stack.Count > 0)
        {
            int id = stack.Pop();
            if (!_dataset.nodesById.TryGetValue(id, out var n) || !seen.Add(id)) continue;
            stack.Push(n.nextDialogueId);
            stack.Push(n.altNextNodeId);
            if (!_dataset.optionsByNode.TryGetValue(id, out var opts)) continue;
            foreach (var o in opts)
            {
                stack.Push(o.nextNodeId);
                stack.Push(o.failLanguageNodeId);
                stack.Push(o.failMianziNodeId);
            }
        }
        return seen;
    }

    /// <summary>Benar bila pada salah satu gabungan syarat, tepat satu opsi yang terlihat tidak kalah di angka mana pun.</summary>
    private bool HanyaSatuTerbaik(List<SimDialogueOptionDef> opts)
    {
        var keys = opts.Select(o => Syarat(o).key).Where(k => k != "").Distinct().ToList();
        for (int mask = 0; mask < 1 << keys.Count; mask++)
        {
            var v = opts.Where(o =>
            {
                var (key, val) = Syarat(o);
                return key == "" || ((mask >> keys.IndexOf(key)) & 1) == 1 == val;
            }).Select(Nilai).ToList();
            if (v.Count > 1 && v.Count(a => v.All(b => a.Zip(b, (x, y) => x >= y).All(ok => ok))) == 1) return true;
        }
        return false;
    }

    /// <summary>"X &lt; Y" dan "!X" dibaca sebagai kebalikan "X &gt;= Y" dan "X" supaya keduanya tidak tampil bersamaan.</summary>
    private static (string key, bool val) Syarat(SimDialogueOptionDef o)
    {
        string s = (o.conditionExpr ?? "").Trim();
        if (s.Contains("&&") || s.Contains("||")) return (s, true);
        if (s.StartsWith("!")) return (s.Substring(1), false);
        return s.Contains(" < ") ? (s.Replace(" < ", " >= "), false) : (s, true);
    }

    /// <summary>Semua angka langsung; makin besar makin baik. Waktu, janji, dan akibat tertunda tidak dihitung.</summary>
    private int[] Nilai(SimDialogueOptionDef o)
    {
        var tolak = EtiquetteRules.EvaluateDeclineResponse(o.responseCode, o.targetNpcId == 101, _cfg);
        string aksi = o.actionCode ?? "";
        var gx = Regex.Match(aksi, @"(?:^|; )ADD_GX:\d+:(-?\d+)");
        return new[]
        {
            o.deltaPh, o.deltaMh, o.deltaTheory, o.deltaPractice, o.deltaLang, o.deltaEtiq,
            o.deltaGuanxi + tolak.deltaGuanxi, -(o.deltaLoneliness + tolak.deltaLoneliness), -o.deltaRumor,
            gx.Success ? int.Parse(gx.Groups[1].Value) : 0,
            aksi.Contains("ADD_SNACK:-1") ? -1 : 0
        };
    }
}
#endif
