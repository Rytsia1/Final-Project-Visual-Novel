#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>
/// Fase 7z: ST-MS5B, epilog dan tiga ending (alias 1523, H60, node 17400-17599 dan 19100-19399).
/// T1-T25 dari Lampiran D events/st_ms5b_epilog.md. T21-T22 menjalankan DialogueManager, FlagManager, dan SaveManager asli.
/// </summary>
[TestFixture]
public class Fase7zStMs5bEpilogBvaTests : ArcBvaTestBase
{
    private const int Xb = 101, Lh = 102, Ea = 104;
    private const int Opener = Ms5bRules.ENDING_OPENER_NODE, E1Start = 17507, E2Start = 17553, E3Start = 17573;

    // ---- Alat ----

    private SimEventRuntime New(params string[] flags)
    {
        var rt = NewRuntime(Only(), 60, SimTimeBlock.Pagi, 0, flags);
        foreach (int id in new[] { Xb, Lh, Ym, Ea }) Near(rt, id, 0);
        return rt;
    }

    private static void Near(SimEventRuntime rt, int npcId, int gx)
    {
        var rel = rt.state.FindRelation(npcId);
        rel.affectionState = 1;
        rel.guanxiScore = gx;
    }

    /// <summary>Node bertampilan yang dilewati; opsi mengikuti picks, selain itu opsi pertama. Flag opsi ikut disetel.</summary>
    private List<int> Walk(int start, SimEventRuntime rt, params int[] picks)
    {
        var path = new List<int>();
        for (int cur = start, hop = 0; cur > 0; hop++)
        {
            Assert.Less(hop, 512, "Graf berputar.");
            var node = _dataset.nodesById[cur];
            if (!string.IsNullOrWhiteSpace(node.conditionExpr)) { cur = RouteNext(cur, rt); continue; }
            path.Add(cur);
            if (_dataset.optionsByNode.TryGetValue(cur, out var opts))
            {
                var o = opts.FirstOrDefault(x => picks.Contains(x.optionId)) ?? opts[0];
                rt.flags[o.setFlagName] = 1;
                cur = o.nextNodeId;
            }
            else cur = node.nextDialogueId;
        }
        return path;
    }

    private string Text(IEnumerable<int> path) => string.Join("\n", path.Select(id => _dataset.nodesById[id].dialogueText));
    private List<string> Speakers(IEnumerable<int> path) => path.Select(id => _dataset.nodesById[id].speakerName).ToList();

    private static List<T> Starts<T>(string sql, Func<DataRow, T> map)
    {
        using (var conn = new System.Data.SQLite.SQLiteConnection("Data Source=" + Path.Combine(Application.streamingAssetsPath, "game_database.db") + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                var dt = new DataTable();
                using (var r = cmd.ExecuteReader()) dt.Load(r);
                return dt.Rows.Cast<DataRow>().Select(map).ToList();
            }
        }
    }

    private static int Epilogue(int npcId, string status) =>
        Starts($"SELECT start_node_id FROM tbl_epilogues WHERE npc_id = {npcId} AND arc_status = '{status}';", r => Convert.ToInt32(r[0])).Single();

    // ---- T1-T7: pemilihan ending ----

    [TestCase(2, 3, 1, false, true, EndingRules.E1, TestName = "T1_SemuaBatasTerpenuhi_E1")]
    [TestCase(1, 3, 1, false, true, EndingRules.E2, TestName = "T2_G1_E2")]
    [TestCase(2, 2, 1, false, true, EndingRules.E2, TestName = "T3_J2_E2")]
    [TestCase(2, 3, 2, false, true, EndingRules.E3, TestName = "T4_R2_E3")]
    [TestCase(0, 3, 0, false, true, EndingRules.E3, TestName = "T5_G0_E3")]
    [TestCase(4, 10, 0, true, true, EndingRules.E2, TestName = "T6_PernahMeledak_E2")]
    [TestCase(2, 3, 1, false, false, EndingRules.E2, TestName = "T7_GagalUas_E2")]
    public void T1_T7_Select(int g, int j, int r, bool exploded, bool uas, string expected) =>
        Assert.AreEqual(expected, EndingRules.Select(new EndingInputs { g = g, j = j, r = r, rumorExploded = exploded, uasPassed = uas }, _cfg));

    [Test]
    public void T4_T5_E3_VarianLobiDanTangga()
    {
        var rt = New();
        string sepi = Text(Walk(E3Start, rt));
        StringAssert.Contains("bergeser untuk pintu", sepi);
        StringAssert.DoesNotContain("Kok nggak bilang?", sepi);

        rt.state.globalRumorLevel = _cfg.EndingE3MinRumor;
        Near(rt, Ym, _cfg.EndingGMinGuanxi);
        string rumor = Text(Walk(E3Start, rt));
        StringAssert.Contains("setengah nada", rumor);
        StringAssert.DoesNotContain("bergeser untuk pintu", rumor);
        StringAssert.Contains("Kok nggak bilang?", rumor);
    }

    [Test]
    public void T7_Adegan2_HasilUasMengikutiFlag()
    {
        StringAssert.Contains("未通过", Text(Walk(Ms5bRules.SCENES_START_NODE, New())));
        string lulus = Text(Walk(Ms5bRules.SCENES_START_NODE, New("uas_passed")));
        StringAssert.Contains("<b>通过</b>", lulus);
        StringAssert.DoesNotContain("未通过", lulus);
    }

    // ---- Usulan nomor 4: surat ke kampus asal ----

    private const string SuratBatal = "信，不用发了。", TanyaMinggu = "从哪一周开始？", SuratTerkirim = "已发送 16:11", BalasanKampus = "balasan dari kampusku", KolomAlasan = "Di bawahnya ada kolom alasan";

    [TestCase("uts_lulus,uas_passed", "")]
    [TestCase("uts_gagal,uas_passed", SuratBatal)]
    [TestCase("uts_lulus", TanyaMinggu + "|" + BalasanKampus + "|" + KolomAlasan)]
    [TestCase("uts_gagal", SuratTerkirim + "|" + BalasanKampus)]
    [TestCase("uas_passed", "")] // simpanan lama tanpa catatan UTS
    [TestCase("", "")]
    public void Surat_KombinasiUtsUas(string flags, string muncul)
    {
        string[] f = flags.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        var rt = New(f);
        var adegan = Walk(Ms5bRules.SCENES_START_NODE, rt);
        CollectionAssert.Contains(adegan, 17429, "Komentar Dr. Shen tetap tayang");
        string t = Text(adegan) + "\n" + Text(Walk(Opener, rt));
        string[] harus = muncul.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string s in new[] { SuratBatal, TanyaMinggu, SuratTerkirim, BalasanKampus, KolomAlasan })
            Assert.AreEqual(harus.Contains(s), t.Contains(s), $"[{flags}] {s}");
        Assert.AreEqual(flags == "uts_gagal", Has(rt, "ms5b_surat_dibaca"));

        // Epilog Jumat yang terlewat: 19321 dan 19323 hanya bila gagal UAS dan hasil UTS tercatat
        bool gagal = !f.Contains("uas_passed") && f.Length > 0;
        CollectionAssert.AreEqual(new[] { gagal ? 19321 : 19137 }, Walk(Epilogue(Xb, EndingRules.ArcTerlewat), rt).Intersect(new[] { 19137, 19321 }));
        CollectionAssert.AreEqual(new[] { gagal ? 19323 : 19169 }, Walk(Epilogue(Lh, EndingRules.ArcTerlewat), rt).Intersect(new[] { 19169, 19323 }));
    }

    [TestCase(5002, "uts_lulus", 19313)]
    [TestCase(5003, "uts_gagal", 19317)]
    public void Surat_RuntimeAsli_HasilUtsIkutSimpananSampaiH60(int nodeUts, string flag, int node) => WithRuntime(rt =>
    {
        Prepare(rt, EndingRules.E2);
        rt.game.currentDay = 30;
        rt.dialogue.StartDialogue(nodeUts);
        rt.Play();
        Assert.IsTrue(rt.flags.HasFlag(flag));
        Assert.IsTrue(rt.save.SaveGame(97, "Uji surat"));
        rt.flags.SetFlag(flag, 0, "uji");
        Assert.IsTrue(rt.save.LoadGame(97));
        Assert.IsTrue(rt.flags.HasFlag(flag), "Hasil UTS ikut simpanan");

        rt.dialogue.isDialogueActive = false;
        rt.game.currentDay = 60;
        rt.stats.academicTheoretical = 0;
        rt.endings.PlayEndingAtDay60();
        var path = rt.Play();
        CollectionAssert.Contains(path, node);
        CollectionAssert.Contains(path, 19325);
        Assert.AreEqual(nodeUts == 5002, path.Contains(19327));
        Assert.AreEqual(nodeUts == 5003, rt.flags.HasFlag("ms5b_surat_dibaca"));
        Assert.AreEqual(17572, path.Last(), "Judul E2 tetap paling akhir");
    });

    // ---- T25, usulan nomor 7: pilihan yang diingat lagi ----

    private static bool Ingat(int id) => id >= 19328 && id <= 19399;

    [TestCase("EA", "", "d0_permen_tulus", "19329,19330", "Kantin yang di sana buka sampai malam.")]
    [TestCase("EA", "", "d0_permen_goda", "19332,19333", "Pokoknya terima aja.")]
    [TestCase("EA", "", "d0_permen_singkat", "19335", "Yang ini kubuka di situ juga.")]
    [TestCase("EA", "", "d6_maaf", "19337", "Bukan karena nggak butuh. Aku inget.")]
    [TestCase("LH", "", "lh2_lugas", "19339", "Checked by: nobody yet")]
    [TestCase("LH", "", "lh2_halus", "19341", "EVERYBODY SAYS OK")]
    [TestCase("LH", "", "lh2_jangan_jawab", "19343", "face down for an HOUR")]
    [TestCase("LH", "", "lh2_tidak_pertama", "19345", "the no is mine too")]
    [TestCase("LH-", "", "mn53_payung_haoran", "19347,19348,19349,19350", "payung hitam besar")]
    [TestCase("YM", "", "ym1_sketsa_tanya", "19352,19354,19356", "Satu halaman lagi saja.")]
    [TestCase("YM", "ym3_foto_dibalik", "ym1_sketsa_tanya", "19352,19354,19356", "Satu halaman lagi saja.")]
    [TestCase("YM", "ym3_foto_izin", "ym1_sketsa_biar", "19352,19355,19356", "Kali ini kubilang duluan.")]
    [TestCase("XB", "", "xb1_zaima", "19358", "butuh empat menit")]
    [TestCase("XB", "", "xb2_semua_benar", "19364,19365,19366", "都对吗？")]
    [TestCase("XB", "", "xb2_minta_hapus", "19368", "kuminta tidak dikirim")]
    [TestCase("XB", "", "xb2_koreksi", "19370", "留校")]
    [TestCase("XB-", "", "xb1_pesan_lengkap", "19360", "juga dibuka dengan *nín hǎo*")]
    [TestCase("XB-", "", "xb1_zaima", "19362", "Tidak memakai nama juga.")]
    [TestCase("END0", "uts_lulus,uas_passed", "mn48_keluarga", "19372,19373", "tudung saji")]
    [TestCase("END0", "uts_lulus", "mn48_keluarga", "19372,19373", "tudung saji")]
    [TestCase("END0", "uts_gagal", "mn48_keluarga", "19372,19373", "tudung saji")]
    [TestCase("E2", "", "mn49_bantu", "19375", "Waktu sampai di ember")]
    [TestCase("E2", "", "lb21_pangsit", "19379,19380", "没有猪油。")]
    [TestCase("E3", "", "mn49_bantu", "19377", "sejak ember itu")]
    [TestCase("E3", "", "d0_reg_lugas", "19382", "不对")]
    [TestCase("E3", "", "d0_reg_beri_muka", "19384", "不好意思. Sisanya kertas.")]
    [TestCase("E3", "", "d0_reg_diam", "19386", "ada yang membetulkannya untukku")]
    [TestCase("E3", "", "d0_reg_perantara", "19386", "ada yang membetulkannya untukku")]
    public void T25_PilihanDiingat_DenganDanTanpaCatatan(string adegan, string dasar, string flag, string nodes, string cuplikan)
    {
        int start = adegan switch
        {
            "EA" => Epilogue(Ea, EndingRules.ArcTuntas),
            "LH" => Epilogue(Lh, EndingRules.ArcTuntas), "LH-" => Epilogue(Lh, EndingRules.ArcSebagian),
            "YM" => Epilogue(Ym, EndingRules.ArcTuntas),
            "XB" => Epilogue(Xb, EndingRules.ArcTuntas), "XB-" => Epilogue(Xb, EndingRules.ArcSebagian),
            "E2" => E2Start, "E3" => E3Start, _ => Opener
        };
        string[] f = dasar.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
        var tanpa = Walk(start, New(f));
        var dengan = Walk(start, New(f.Append(flag).ToArray()));

        CollectionAssert.IsEmpty(tanpa.Where(Ingat));
        CollectionAssert.AreEqual(nodes.Split(',').Select(int.Parse), dengan.Where(Ingat));
        CollectionAssert.AreEqual(tanpa, dengan.Where(id => !Ingat(id)), "Sisa adegan sama persis");
        StringAssert.Contains(cuplikan, Text(dengan.Where(Ingat)));
    }

    /// <summary>Nama catatan yang salah ketik membuat barisnya tidak pernah muncul, tanpa galat.</summary>
    [Test]
    public void T25_SetiapCatatanBenarBenarDisetelOpsi()
    {
        var opsi = _dataset.optionsByNode.SelectMany(k => k.Value).ToList();
        var dibaca = _dataset.nodesById.Values.Where(n => Ingat(n.nodeId) || (n.nodeId >= 18232 && n.nodeId <= 18289))
            .SelectMany(n => System.Text.RegularExpressions.Regex.Matches(n.conditionExpr ?? "", @"FLAG:(\w+)").Cast<System.Text.RegularExpressions.Match>().Select(m => m.Groups[1].Value))
            .Distinct().ToList();
        Assert.AreEqual(26, dibaca.Count);
        foreach (string f in dibaca)
            Assert.IsTrue(opsi.Any(o => o.setFlagName == f || (o.actionCode ?? "").Contains("SET_FLAG:" + f + "=1")), f);
    }

    // ---- T8-T10: lobi E1 ----

    [Test]
    public void T8_E1_TanpaNama_KertasDibawaTemanSebaya()
    {
        var rt = New();
        Near(rt, Xb, 50); Near(rt, Lh, 50);
        var path = Walk(E1Start, rt);
        CollectionAssert.Contains(path, 17545, "Haoran membawa kertasnya");
        CollectionAssert.DoesNotContain(path, 17541);
        CollectionAssert.DoesNotContain(path, 17543);

        Near(rt, Ea, 50);
        CollectionAssert.Contains(Walk(E1Start, rt), 17543, "104 didahulukan dari 102");
        Near(rt, Ym, 50);
        CollectionAssert.Contains(Walk(E1Start, rt), 17541, "103 didahulukan dari 104");
    }

    [Test]
    public void T8_E1_CaraMenulisNama()
    {
        CollectionAssert.Contains(Walk(E1Start, New("ms5b_ttd_nuo", "d6_nama_ucap")), 17536);
        CollectionAssert.Contains(Walk(E1Start, New("ms5b_ttd_dua", "d6_nama_ucap")), 17536);
        CollectionAssert.Contains(Walk(E1Start, New("ms5b_ttd_paspor", "d6_nama_ucap")), 17538);
        CollectionAssert.Contains(Walk(E1Start, New("ms5b_ttd_paspor")), 17539);
    }

    [Test]
    public void T9_E1_EmpatTeman_UrutanDanTanggal()
    {
        var rt = New("ms5b_ttd_nuo", "d6_nama_ucap");
        foreach (int id in new[] { Xb, Lh, Ym, Ea }) Near(rt, id, 50);
        var sp = Speakers(Walk(E1Start, rt));
        int[] at = { sp.IndexOf("Edelweiss"), sp.IndexOf("Li Haoran"), sp.IndexOf("Yang Mei"), sp.IndexOf("Xiang Bai (Tongxin)") };
        Assert.GreaterOrEqual(at[0], 0);
        CollectionAssert.IsOrdered(at);
        string t = Text(Walk(E1Start, rt));
        foreach (string s in new[] { "Juli", "April", "tanggal dua pul", "三月十五号" }) StringAssert.Contains(s, t);
    }

    [TestCase(49, false)]
    [TestCase(50, true)]
    public void T10_E1_BatasGuanxiYangMei(int gx, bool muncul)
    {
        var rt = New("ms5b_ttd_nuo", "d6_nama_ucap");
        Near(rt, Ym, gx);
        Assert.AreEqual(muncul, Speakers(Walk(E1Start, rt)).Contains("Yang Mei"));
    }

    [Test]
    public void T10_E1_BelumKenal_TidakMuncul()
    {
        var rt = New("ms5b_ttd_nuo", "d6_nama_ucap");
        Near(rt, Ym, 80);
        rt.state.FindRelation(Ym).affectionState = -1;
        Assert.IsFalse(Speakers(Walk(E1Start, rt)).Contains("Yang Mei"));
    }

    // ---- T11-T15: epilog ----

    [Test]
    public void T11_DuaBelasKombinasi_TepatSatuVarianPerNpc()
    {
        var semua = new HashSet<int>();
        foreach (var kv in EndingRules.ArcBeatFlags)
        {
            var perStatus = new Dictionary<string, string[]>
            {
                [EndingRules.ArcTuntas] = kv.Value.ToArray(),
                [EndingRules.ArcSebagian] = kv.Value.Take(1).ToArray(),
                [EndingRules.ArcTerlewat] = new string[0]
            };
            foreach (var st in perStatus)
            {
                var flags = new HashSet<string>(st.Value) { "ms5a_selesai" };
                var seq = Ms5bRules.BuildSequence(flags.Contains, Epilogue, E2Start);
                Assert.AreEqual(7, seq.Count, "Adegan 1-3, empat epilog, pembuka, ending");
                CollectionAssert.AllItemsAreUnique(seq);
                Assert.AreEqual(Ms5bRules.SCENES_START_NODE, seq[0]);
                CollectionAssert.AreEqual(new[] { Opener, E2Start }, seq.Skip(5));
                int mulai = Epilogue(kv.Key, st.Key);
                CollectionAssert.Contains(seq, mulai);
                Assert.IsTrue(semua.Add(mulai), $"NPC {kv.Key} {st.Key} memakai node bersama.");
                Assert.IsTrue(mulai >= 19100 && mulai <= 19299 && _dataset.nodesById.ContainsKey(mulai));
                Assert.Greater(Walk(mulai, New(st.Value)).Count, 2);
            }
        }
        Assert.AreEqual(12, semua.Count);
    }

    [Test]
    public void T11_UrutanEpilog_XbLhYmEa()
    {
        var seq = Ms5bRules.BuildSequence(f => f == Ms5bRules.FlagSelesai, (npc, st) => npc, E1Start);
        CollectionAssert.AreEqual(new[] { Xb, Lh, Ym, Ea, Opener, E1Start }, seq, "Adegan 1-3 tidak diulang setelah ms5b_selesai");
    }

    [Test]
    public void T11_SimpananLama_TanpaMs5a_TetapSampaiEnding()
    {
        var seq = Ms5bRules.BuildSequence(f => false, Epilogue, E3Start);
        CollectionAssert.DoesNotContain(seq, Ms5bRules.SCENES_START_NODE);
        Assert.AreEqual(E3Start, seq.Last());
    }

    [TestCase("xb2_ada_nama", 19105)]
    [TestCase("xb2_rindu", 19108)]
    [TestCase("xb2_tetap_pensil", 19111)]
    public void T12_XbTuntas_BarisPensil(string flag, int node)
    {
        var path = Walk(Epilogue(Xb, EndingRules.ArcTuntas), New(flag));
        CollectionAssert.AreEqual(new[] { node }, path.Intersect(new[] { 19105, 19108, 19111 }));
    }

    [Test]
    public void T13_YmTuntas_FotoDitunjukkan_HanyaJarak()
    {
        string t = Text(Walk(Epilogue(Ym, EndingRules.ArcTuntas), New("ym3_foto_ditunjukkan", "ym3_foto_izin", "ym3_tanpa_foto", "ym3_foto_dibalik")));
        StringAssert.Contains("Jarak itu sudah ada sejak pameran", t);
        foreach (string s in new[] { "cetakan foto", "Pitamu miring", "foto KTP" }) StringAssert.DoesNotContain(s, t);
        StringAssert.Contains("*Tok.*", t);
    }

    [TestCase("ym3_foto_izin", "cetakan foto")]
    [TestCase("ym3_tanpa_foto", "Pitamu miring")]
    [TestCase("ym3_foto_dibalik", "foto KTP")]
    [TestCase("ym3_suara_tolak", "Ini bukan suaramu")]
    public void T13_YmTuntas_CabangLain(string flag, string teks) =>
        StringAssert.Contains(teks, Text(Walk(Epilogue(Ym, EndingRules.ArcTuntas), New(flag))));

    [Test]
    public void T14_EaTuntas_PenjelasanHitungan()
    {
        int s = Epilogue(Ea, EndingRules.ArcTuntas);
        StringAssert.Contains("Satu apa?", Text(Walk(s, New())));
        StringAssert.DoesNotContain("Satu apa?", Text(Walk(s, New("ea1_konkret"))));
        StringAssert.DoesNotContain("Satu apa?", Text(Walk(s, New("ea1_ulang"))));
    }

    [Test]
    public void T15_EaTuntas_JemputLaluImpas()
    {
        string t = Text(Walk(Epilogue(Ea, EndingRules.ArcTuntas), New("ea3_jemput", "ea3_impas")));
        int jemput = t.IndexOf("Utang jemputku", StringComparison.Ordinal), impas = t.IndexOf("Yang aku bilang impas", StringComparison.Ordinal);
        Assert.IsTrue(jemput >= 0 && impas > jemput);
    }

    // ---- T16-T20: Adegan 3 ----

    [Test]
    public void T16_TanpaBantuan_KolomKelimaKosong()
    {
        var path = Walk(Ms5bRules.SCENES_START_NODE, New("ms5_nama_kosong"));
        CollectionAssert.Contains(path, 17446);
        CollectionAssert.DoesNotContain(path, 17454, "Tidak ada Pilihan 2");
        CollectionAssert.DoesNotContain(path, 17458);
    }

    [Test]
    public void T17_NamaBelum_Pilihan2()
    {
        string[] f = { "ms5_nama_belum", "ms3_bantu_ym", "ms3_bantu_lh", "ms3_bantu_ea" };
        var tulis = Walk(Ms5bRules.SCENES_START_NODE, New(f), 17404);
        CollectionAssert.IsSubsetOf(new[] { 17451, 17454, 17458, 17461, 17464, 17482 }, tulis);
        CollectionAssert.DoesNotContain(tulis, 17453);

        var biarkan = Walk(Ms5bRules.SCENES_START_NODE, New(f), 17405);
        CollectionAssert.IsSubsetOf(new[] { 17451, 17454, 17455, 17484 }, biarkan);
        CollectionAssert.IsEmpty(biarkan.Intersect(new[] { 17458, 17461, 17464, 17482 }), "Nama tidak ditulis");
    }

    [Test]
    public void T18_NamaLisan_LangsungDaftarNama()
    {
        var path = Walk(Ms5bRules.SCENES_START_NODE, New("ms5_nama_lisan", "ms3_bantu_lh"));
        CollectionAssert.IsSubsetOf(new[] { 17449, 17461 }, path);
        CollectionAssert.IsEmpty(path.Intersect(new[] { 17454, 17458, 17464 }));

        CollectionAssert.Contains(Walk(Ms5bRules.SCENES_START_NODE, New("ms5_nama_slide")), 17449);
        CollectionAssert.Contains(Walk(Ms5bRules.SCENES_START_NODE, New("ms5_nama_slide", "ms5_nama_belum")), 17454);
    }

    [Test]
    public void T19_KolomTandaTangan()
    {
        var tanpa = Walk(Ms5bRules.SCENES_START_NODE, New());
        CollectionAssert.DoesNotContain(tanpa, 17468);
        CollectionAssert.Contains(tanpa, 17472);
        foreach (string f in Ms5bRules.NameFlags)
            CollectionAssert.Contains(Walk(Ms5bRules.SCENES_START_NODE, New(f)), 17468, f);
        foreach (int router in new[] { 17467, 17537 })
            Assert.AreEqual(string.Join(" || ", Ms5bRules.NameFlags.Select(f => "FLAG:" + f)), _dataset.nodesById[router].conditionExpr, "Sama dengan Ms5bRules.NameFlags");
    }

    [TestCase(17401, false, new[] { 17405, 17487 })]
    [TestCase(17402, false, new[] { 17407, 17490 })]
    [TestCase(17403, false, new[] { 17409, 17497 })]
    [TestCase(17403, true, new[] { 17409, 17495 })]
    public void T20_SoalKelima_DibalasDiAdegan3(int option, bool pensil, int[] nodes)
    {
        var rt = pensil ? New("xb1_pensil") : New();
        CollectionAssert.IsSubsetOf(nodes, Walk(Ms5bRules.SCENES_START_NODE, rt, option));
    }

    [Test]
    public void T20_TidakAdaEfekSelainFlag()
    {
        var opts = _dataset.optionsByNode.Where(k => InRange(k.Key)).SelectMany(k => k.Value).ToList();
        Assert.AreEqual(9, opts.Count);
        foreach (var o in opts)
        {
            Assert.AreEqual(0, Math.Abs(o.deltaPh) + Math.Abs(o.deltaMh) + Math.Abs(o.deltaTheory) + Math.Abs(o.deltaPractice) + Math.Abs(o.deltaLang)
                + Math.Abs(o.deltaEtiq) + Math.Abs(o.deltaGuanxi) + Math.Abs(o.deltaLoneliness) + Math.Abs(o.deltaRumor), $"Opsi {o.optionId}");
            StringAssert.StartsWith("ms5b_", o.setFlagName);
        }
        Assert.AreEqual(9, opts.Select(o => o.setFlagName).Distinct().Count());
        Assert.AreEqual(465, _dataset.nodesById.Keys.Count(InRange));
    }

    private static bool InRange(int id) => (id >= 17400 && id <= 17599) || (id >= 19100 && id <= 19399);

    [Test]
    public void T22_Judul_HanyaNodeTerakhirEnding()
    {
        string[] judul = { "DÀI WÉNNUÒ", "TAMU YANG SOPAN", "ORANG ASING" };
        foreach (string j in judul) Assert.AreEqual(1, _dataset.nodesById.Values.Count(n => InRange(n.nodeId) && n.dialogueText.Contains(j)), j);
        int k = 0;
        foreach (int s in Starts("SELECT start_node_id FROM tbl_endings WHERE ending_code LIKE 'END_E_' ORDER BY start_node_id;", r => Convert.ToInt32(r[0])))
            StringAssert.Contains(judul[k++], _dataset.nodesById[Walk(s, New()).Last()].dialogueText);
        Assert.AreEqual(3, k);
    }

    [Test]
    public void S2_Hari0_MenyebutDuaBulan() =>
        Assert.AreEqual("Kamu excited nggak? Dua bulan doang kan di sini?", _dataset.nodesById[9023].dialogueText);

    // ---- T21-T22 dan S5: manager asli di atas salinan DB ----

    [Test]
    public void T21_T22_RuntimeAsli_E1_MuatUlangTidakMengulang() => WithRuntime(rt =>
    {
        Assert.AreEqual(EndingRules.E1, Prepare(rt, EndingRules.E1));
        int log0 = rt.EndingLogs();

        // H58: hanya perkiraan; hasil UAS baru ditetapkan di H60 (S5)
        rt.stats.academicTheoretical = 0;
        Assert.AreEqual(EndingRules.E2, rt.endings.EvaluateProvisionalEndingAtDay58());
        Assert.IsFalse(rt.flags.GetAllFlags().ContainsKey(RelationshipProgressionManager.FlagUasPassed));
        rt.stats.academicTheoretical = 100;

        var selesai = new List<string>();
        rt.endings.OnEndingReached += (code, title) => selesai.Add(code + "|" + rt.dialogue.currentNodeId);

        rt.endings.PlayEndingAtDay60();
        Assert.AreEqual(Ms5bRules.SCENES_START_NODE, rt.dialogue.currentNodeId);
        Assert.IsTrue(rt.flags.HasFlag(RelationshipProgressionManager.FlagUasPassed));
        Assert.AreEqual(1, rt.EndingLogs() - log0);

        // Adegan 1-3 sampai node epilog pertama, lalu simpan
        var path = rt.Play(stopAt: id => id >= 19100);
        CollectionAssert.DoesNotContain(path, 17468);
        Assert.IsTrue(rt.flags.HasFlag(Ms5bRules.FlagSelesai));
        Assert.IsTrue(rt.flags.HasFlag(Ms5bRules.FlagTtdPaspor));
        Assert.IsEmpty(selesai);
        rt.dialogue.isDialogueActive = false;
        Assert.IsTrue(rt.save.SaveGame(97, "Uji MS5B"));

        // Muat: keadaan yang sekarang lebih buruk tidak boleh mengubah ending yang sudah ditetapkan
        Assert.IsTrue(rt.save.LoadGame(97));
        rt.stats.academicTheoretical = 0;
        rt.social.globalRumorLevel = 3;
        int log1 = rt.EndingLogs();
        rt.endings.PlayEndingAtDay60();
        Assert.AreEqual(log1, rt.EndingLogs(), "ENDING_REACHED tidak dicatat lagi");
        Assert.AreEqual(1, log1 - log0);

        path = rt.Play();
        Assert.IsFalse(path.Any(id => id >= 17400 && id < 17500), "Adegan 1-3 tidak diulang");
        Assert.IsTrue(path.IndexOf(Opener) > path.FindLastIndex(id => id >= 19100), "Epilog sebelum ending");
        Assert.Greater(path.IndexOf(E1Start), path.IndexOf(Opener));
        Assert.AreEqual(17552, path.Last(), "Judul E1 paling akhir");
        CollectionAssert.AreEqual(new[] { EndingRules.E1 + "|17552" }, selesai);
        Assert.IsTrue(rt.flags.HasFlag(Ms5bRules.FlagNamaTitip));
    });

    [TestCase(EndingRules.E2, 17572)]
    [TestCase(EndingRules.E3, 17597)]
    public void T22_RuntimeAsli_E2E3_SampaiJudul(string code, int judul) => WithRuntime(rt =>
    {
        Assert.AreEqual(code, Prepare(rt, code));
        rt.flags.SetFlag("d6_nama_ucap", 1, "uji");
        string selesai = null;
        rt.endings.OnEndingReached += (c, t) => selesai = c;
        rt.endings.PlayEndingAtDay60();
        var path = rt.Play();
        CollectionAssert.Contains(path, 17468);
        Assert.AreEqual(judul, path.Last());
        Assert.AreEqual(code, selesai);
        Assert.IsFalse(rt.flags.HasFlag(Ms5bRules.FlagNamaTitip));
        Assert.IsFalse(rt.flags.HasFlag(Ms5bRules.FlagTtdPaspor) && !path.Contains(17469));
    });

    // ---- Perbaikan playtest 24 Des 2026: manager asli di atas salinan DB ----

    [Test]
    public void Playtest_B1_MuatSimpananTidakMemutarProlog() => WithRuntime(rt =>
    {
        rt.game.currentDay = 12;
        DatabaseManager.Instance.ExecuteNonQuery("DELETE FROM tbl_story_flags WHERE flag_name = 'prologue_completed';");
        rt.flags.LoadAllFlagsFromDatabase();
        Assert.IsTrue(rt.save.SaveGame(97, "Slot lama tanpa flag prolog"));
        PlayerPrefs.SetInt("IsNewGamePrologue", 1); // tertinggal dari Cerita Baru yang ditutup di tengah prolog

        Assert.IsTrue(rt.save.LoadGame(97));

        Assert.AreEqual(0, PlayerPrefs.GetInt("IsNewGamePrologue", 0));
        Assert.IsTrue(rt.flags.HasFlag("prologue_completed"));
        Assert.AreEqual(12, rt.game.currentDay);
    });

    [Test]
    public void Playtest_B2_DialogStatusMalamMenahanPergantianHari() => WithRuntime(rt =>
    {
        SiapkanMalam(rt);
        rt.stats.mentalHealth = 27; // -5 tanpa interaksi sosial -> 22, di bawah ambang Homesick 25

        rt.game.EvaluasiAkhirHari(false);

        Assert.AreEqual(15120, rt.dialogue.currentNodeId, "Dialog Homesick tayang");
        Assert.AreEqual(2, rt.game.currentDay, "Hari belum berganti selama dialog");
        Assert.AreEqual(TimeBlock.Malam, rt.game.currentTimeBlock);
        rt.Play(stopAt: id => id < 15100 || id > 15199);
        Assert.AreEqual(3, rt.game.currentDay, "Hari berganti tepat sekali setelah dialog");
    });

    [Test]
    public void Playtest_B3_WaktuMajuSetelahDialogMakanBersama() => WithRuntime(rt =>
    {
        SiapkanMalam(rt);
        Assert.IsTrue(ActivityExecutor.Instance.TryExecute("SO-01", npcId: Lh));

        Assert.IsTrue(rt.dialogue.isDialogueActive, "Dialog SO-01 tayang");
        int awal = rt.dialogue.currentNodeId;
        Assert.That(awal, Is.InRange(1100, 1999));
        Assert.AreEqual(2, rt.game.currentDay);
        Assert.AreEqual(TimeBlock.Malam, rt.game.currentTimeBlock);
        rt.Play(stopAt: id => id < 1100 || id > 1999);
        Assert.AreEqual(3, rt.game.currentDay, "Hari berganti tepat sekali setelah dialog");
    });

    [Test]
    public void Playtest_T3_TandaBintangJadiHurufMiring()
    {
        Assert.AreEqual("坐。 <i>(Zuò.)</i> Aku <i>duduk</i>.", DialogueUIController.MarkdownKeTmp("坐。 *(Zuò.)* Aku *duduk*."));
        foreach (string teks in Starts("SELECT dialogue_text FROM tbl_dialogue_nodes WHERE dialogue_text LIKE '%*%'", r => r[0].ToString()))
            StringAssert.DoesNotContain("*", DialogueUIController.MarkdownKeTmp(teks));
    }

    [Test]
    public void Playtest_T4_TeksPemainTanpaKodePengembang()
    {
        Assert.AreEqual("Yang Selalu Hadir", new GameEvent { eventTitle = "fb_ST-EA1: Yang Selalu Hadir (Terlewat)" }.displayTitle);
        Assert.AreEqual("Krisis Tengah (Sabtu)", new GameEvent { eventTitle = "ST-MS3A: Krisis Tengah (Sabtu)" }.displayTitle);
        Assert.AreEqual("Hari 6: Kota Lama", new GameEvent { eventTitle = "Hari 6: Kota Lama" }.displayTitle);
        foreach (string mentah in Starts("SELECT event_title FROM tbl_events", r => r[0].ToString()))
        {
            string judul = new GameEvent { eventTitle = mentah }.displayTitle;
            Assert.IsNotEmpty(judul);
            StringAssert.DoesNotMatch(@"fb_|\b[A-Z]{2}-\w|\([A-Z]+-?\d+\)|Minor:|Onset|Penanda|Pintu Arc|Terlewat", judul);
        }
        Assert.IsEmpty(Starts("SELECT node_id FROM tbl_dialogue_nodes WHERE dialogue_text LIKE '[Rute%' OR dialogue_text LIKE '%Flag%' OR dialogue_text LIKE '%MS1%' OR dialogue_text LIKE '[LEDAKAN%'", r => Convert.ToInt32(r[0])));
    }

    [Test]
    public void Playtest_B5_SetiapPenyusunPesanPunyaIsiSendiri()
    {
        var aksi = Starts("SELECT action_code FROM tbl_dialogue_options WHERE action_code LIKE '%OPEN_WECHAT_COMPOSER%'", r => r[0].ToString());
        Assert.IsNotEmpty(aksi);
        foreach (var a in aksi.SelectMany(EventActionParser.Parse).Where(x => x.type == EventActionType.OpenWeChatComposer))
            Assert.IsTrue(WeChatComposerUI.HasEventMessage(int.Parse(a.arg1)), $"Node {a.arg1} belum punya isi pesan, akan jatuh ke izin sakit.");
    }

    [Test]
    public void Playtest_B11_PesanKeTemanTanpaPenaltiLaoshi()
    {
        var santai = new WeChatMessageChoices { sendLateAtNight = true, useCasualNi = true };
        var teman = EtiquetteRules.EvaluateWeChat(santai, true, false, _cfg, isLaoshi: false);
        Assert.IsTrue(teman.passedAll);
        Assert.AreEqual(0, teman.totalGuanxiPenalty);
        Assert.AreEqual(_cfg.WeChatLatePenalty + _cfg.WeChatNiPenalty, EtiquetteRules.EvaluateWeChat(santai, true, false, _cfg).totalGuanxiPenalty);

        foreach (var dingin in new[] { new WeChatMessageChoices { skipGreetingAndIdentity = true }, new WeChatMessageChoices { useVoiceNote = true } })
        {
            var r = EtiquetteRules.EvaluateWeChat(dingin, true, false, _cfg, isLaoshi: false);
            Assert.IsFalse(r.passedAll);
            Assert.AreEqual(0, r.totalGuanxiPenalty);
        }
    }

    [Test]
    public void Playtest_AjakanYangDijalaniMenambahJanji()
    {
        SimEventRuntime Ajakan(int eventId, int opsi, int day, SimTimeBlock block, params string[] flags)
        {
            var rt = NewRuntime(Only(eventId), day, block, 0, flags);
            foreach (var r in rt.state.relations) { r.affectionState = 1; r.guanxiScore = _cfg.CompanionMinGuanxi; }
            rt.policy.pickOptionOverride = (eid, nid, opts, s, c) => opts.Any(o => o.optionId == opsi) ? opsi : (int?)null;
            Assert.IsTrue(Fire(rt, day, block).Any(x => x.eventId == eventId), "Event " + eventId);
            return rt;
        }

        // Diterima dan langsung dijalani: +1, tanpa janji yang menggantung
        var langsung = Ajakan(1410, 15351, 13, SimTimeBlock.Siang).state;
        Assert.AreEqual(1, EndingRules.PromiseBalance(langsung.promises));
        Assert.IsFalse(langsung.promises.Any(p => p.status == 0));

        // Ditolak lugas: tetap 0
        Assert.AreEqual(0, Ajakan(1410, 15353, 13, SimTimeBlock.Siang).state.promises.Count);

        // Diterima untuk nanti malam: belum ada janji, jadi batal karena Sakit tidak bisa menjadi janji yang diingkari
        var malam = Ajakan(1411, 15401, 13, SimTimeBlock.Siang).state;
        Assert.AreEqual("SO-06", malam.forcedActivityCode);
        Assert.AreEqual(0, malam.promises.Count);

        // Outing H6 saat Burnout memakai jalur cadangan; janjinya tetap ditepati
        var outing = NewRuntime(Only(106), 6, SimTimeBlock.Pagi, 20, "d6_outing_accepted");
        outing.state.isBurnedOut = true;
        Assert.IsTrue(Fire(outing, 6, SimTimeBlock.Pagi).Any(x => x.eventId == 106));
        Assert.AreEqual(1, EndingRules.PromiseBalance(outing.state.promises));
        Assert.IsFalse(outing.state.promises.Any(p => p.status == 0));
    }

    [Test]
    public void Playtest_TugasTertundaTidakMenahanAjakanMalam()
    {
        ActivityDefinition Def(string code) => _catalog.TryGetValue(code, out var d) ? d : null;
        var flags = new Dictionary<string, int>
        {
            ["forced_activity_UR-01"] = 101, ["forced_activity_cancel_node"] = 15418, ["forced_activity_SO-06"] = 103
        };
        Assert.IsTrue(EventActionRunner.TryFindRunnableForcedActivity(flags, Def, "Malam", true, out _, out string code, out int teman));
        Assert.AreEqual(("SO-06", 103), (code, teman));
        Assert.IsTrue(EventActionRunner.TryFindRunnableForcedActivity(flags, Def, "Siang", true, out _, out code, out teman));
        Assert.AreEqual(("UR-01", 101), (code, teman));
        Assert.IsFalse(EventActionRunner.TryFindRunnableForcedActivity(flags, Def, "Siang", false, out _, out _, out _), "UR-01 hanya hari kerja.");

        // Simpanan lama: nilai flag 1, pendamping di flag terpisah
        var lama = new Dictionary<string, int> { ["forced_activity_SO-05"] = 1, ["forced_activity_companion"] = 102 };
        Assert.IsTrue(EventActionRunner.TryFindRunnableForcedActivity(lama, Def, "Malam", true, out _, out code, out teman));
        Assert.AreEqual(("SO-05", 102), (code, teman));
    }

    [Test]
    public void Playtest_PilihanBahasaDanEtikaTerkunciDenganSyarat()
    {
        int jumlah = 0;
        foreach (var kv in _dataset.optionsByNode)
            foreach (var o in kv.Value.Where(x => x.optionText.StartsWith("[Bahasa]") || x.optionText.StartsWith("[Etika]")))
            {
                jumlah++;
                bool bahasa = o.optionText.StartsWith("[Bahasa]");
                int perlu = _cfg.GetInt(bahasa ? "lp_tier1" : "gate_d4_ce_high", 0);
                DialogueConditionContext Ctx(int n) => new DialogueConditionContext { lp = bahasa ? n : 0, ce = bahasa ? 0 : n, config = _cfg };
                Assert.IsFalse(DialogueConditionEvaluator.Evaluate(o.conditionExpr, Ctx(perlu - 1)), $"Opsi {o.optionId} di bawah ambang.");
                Assert.IsTrue(DialogueConditionEvaluator.Evaluate(o.conditionExpr, Ctx(perlu)), $"Opsi {o.optionId} di ambang.");
                Assert.AreEqual($"{(bahasa ? "Bahasa" : "Etika")} {perlu - 1}/{perlu}", DialogueConditionEvaluator.StatLockLabel(o.optionText, o.conditionExpr, Ctx(perlu - 1)));
                Assert.IsTrue(kv.Value.Any(x => string.IsNullOrEmpty(x.conditionExpr)), $"Node {kv.Key} harus punya pilihan tanpa syarat.");
                Assert.IsTrue(_dataset.nodesById.ContainsKey(o.nextNodeId), $"Opsi {o.optionId} menuju node yang ada.");
            }
        Assert.AreEqual(7, jumlah);
        Assert.IsNull(DialogueConditionEvaluator.StatLockLabel("[Balas Edelweiss]", "GX:104 >= 30", new DialogueConditionContext()), "Syarat lain tetap tersembunyi.");
    }

    /// <summary>Hari kosong: tiap kombinasi teman punya dua pilihan berisi yang memakan blok dan satu pilihan netral.</summary>
    [TestCase(1467, 21, SimTimeBlock.Siang, "lb21_lewat")]
    [TestCase(1484, 42, SimTimeBlock.Siang, "mn42_lewat")]
    [TestCase(1485, 43, SimTimeBlock.Siang, "mn43_tunda")]
    [TestCase(1486, 48, SimTimeBlock.Malam, "mn48_senyap")]
    [TestCase(1487, 52, SimTimeBlock.Malam, "mn52_tutup")]
    public void Playtest_HariKosongDuaHalBerebutSatuBlok(int eventId, int hari, SimTimeBlock blok, string flagNetral)
    {
        string Stat(SimState s) => $"{s.ph}|{s.mh}|{s.at}|{s.ap}|{s.lp}|{s.ce}|{string.Join(",", s.relations.Select(r => r.guanxiScore))}";
        SimEventRuntime Main(int teman, int? opsi, List<SimDialogueOptionDef> terlihat)
        {
            var rt = NewRuntime(Only(eventId, 1410), hari, blok, 0);
            int i = 0;
            foreach (int id in new[] { Lh, Ym, Ea }) Near(rt, id, (teman & (1 << i++)) != 0 ? _cfg.CompanionMinGuanxi : _cfg.CompanionMinGuanxi - 1);
            rt.state.ph = rt.state.mh = 60;
            rt.policy.pickOptionOverride = (eid, nid, opts, s, c) =>
            {
                if (eid != eventId) return null;
                terlihat?.AddRange(opts);
                return opsi ?? opts.Single(o => o.setFlagName == flagNetral).optionId;
            };
            string awal = Stat(rt.state);
            var jalan = Fire(rt, hari, blok);
            Assert.AreEqual(eventId, jalan[0].eventId, $"{eventId} teman={teman}");
            if (opsi == null)
            {
                Assert.IsFalse(rt.consumedSlotByEventAction && jalan.Count == 1, "Pilihan netral tidak memakan blok.");
                if (jalan.Count == 1) Assert.AreEqual(awal, Stat(rt.state), "Pilihan netral tanpa angka.");
            }
            else
            {
                Assert.IsTrue(rt.consumedSlotByEventAction, $"Opsi {opsi} memakan blok.");
                Assert.AreNotEqual(awal, Stat(rt.state), $"Opsi {opsi} berefek.");
                Assert.AreEqual(1, jalan.Count, "Tidak ada ajakan lain setelah bloknya terpakai.");
            }
            return rt;
        }

        for (int teman = 0; teman < 8; teman++)
        {
            var terlihat = new List<SimDialogueOptionDef>();
            Main(teman, null, terlihat);
            Assert.AreEqual(3, terlihat.Count, $"{eventId} teman={teman}: dua hal yang berebut dan satu netral.");
            foreach (var o in terlihat.Where(o => o.setFlagName != flagNetral))
                Assert.AreEqual(1, Main(teman, o.optionId, null).flags.GetValueOrDefault(o.setFlagName), "Flag " + o.setFlagName);
        }

        // Ajakan yang sudah diterima untuk malam itu didahulukan
        if (blok != SimTimeBlock.Malam) return;
        var sibuk = NewRuntime(Only(eventId), hari, blok, 0);
        sibuk.state.forcedActivityCode = "SO-06";
        Assert.IsEmpty(Fire(sibuk, hari, blok));
    }

    [Test]
    public void Playtest_HariKosongDipilihTidakMerusakAkhirCerita()
    {
        // Tanpa opsi netral, bot terpaksa mengambil salah satu pilihan yang berisi
        var ds = new SimEventDataset();
        foreach (var e in _dataset.events) ds.AddEvent(e);
        ds.SortEvents();
        foreach (var nd in _dataset.nodesById.Values) ds.AddNode(nd);
        var netral = new HashSet<string> { "lb21_lewat", "mn42_lewat", "mn43_tunda", "mn48_senyap", "mn52_tutup" };
        foreach (var o in _dataset.optionsByNode.Values.SelectMany(x => x).Where(o => !netral.Contains(o.setFlagName))) ds.AddOption(o);

        foreach (SurveyArchetype arc in Enum.GetValues(typeof(SurveyArchetype)))
        {
            var lama = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, _dataset);
            var baru = HeadlessSimulationRunner.Run60Days(arc, _catalog, _cfg, 60, ds);
            UnityEngine.Debug.Log($"[HARI KOSONG] {arc}: AT {lama.day60At}->{baru.day60At} AP {lama.day60Ap}->{baru.day60Ap} LP {lama.day60Lp}->{baru.day60Lp} " +
                $"GX {lama.day60AvgGuanxi:0.0}->{baru.day60AvgGuanxi:0.0} burnout {lama.burnoutCount}->{baru.burnoutCount} sakit {lama.sickCount}->{baru.sickCount} UTS {lama.utsPassed}->{baru.utsPassed}");
            Assert.AreEqual(0, baru.maxConsecutiveSoftlockDays, arc + ": softlock");
            Assert.AreEqual(lama.utsPassed, baru.utsPassed, arc + ": UTS");
            Assert.LessOrEqual(baru.burnoutCount, lama.burnoutCount + 1, arc + ": burnout");
        }
    }

    [Test]
    public void Playtest_TargetPindahKeUasSetelahUts()
    {
        var db = _cfg;
        Assert.AreEqual((db.PassTheory, db.PassPractice), db.NextExamPass(db.CalUtsEnd));
        Assert.AreEqual((db.UasPassTheory, db.UasPassPractice), db.NextExamPass(db.CalUtsEnd + 1));
        Assert.Greater(db.UasPassTheory, db.PassTheory);
        Assert.Greater(db.UasPassPractice, db.PassPractice);
    }

    [Test]
    public void Playtest_PetunjukHanyaHari1Sampai3()
    {
        for (int hari = 0; hari <= 60; hari++)
        {
            bool ada = HUDController.FormatEarlyHint(hari, out string judul, out string isi);
            Assert.AreEqual(hari >= 1 && hari <= 3, ada, "Hari " + hari);
            Assert.AreEqual(ada, !string.IsNullOrEmpty(judul) && !string.IsNullOrEmpty(isi), "Hari " + hari);
        }
    }

    [Test]
    public void Playtest_JanjiTampilDiRelasi()
    {
        SimPromise P(int npc, int tenggat, int status) => new SimPromise { npcId = npc, deadlineDay = tenggat, status = status };
        var janji = new System.Collections.Generic.List<SimPromise> { P(104, 20, 0), P(104, 15, 0), P(104, 11, 1), P(102, 12, 2), P(101, 53, 0) };

        Assert.AreEqual("Janji bertemu · s.d. Hari 15", NPCRelationCardUI.FormatPromise(janji, 104, 14, false));
        Assert.AreEqual("Janji bertemu · hari ini", NPCRelationCardUI.FormatPromise(janji, 104, 15, false));
        Assert.AreEqual("Janji proyek · s.d. Hari 53", NPCRelationCardUI.FormatPromise(janji, 101, 45, true));
        Assert.IsNull(NPCRelationCardUI.FormatPromise(janji, 102, 12, false), "Janji yang sudah selesai tidak tampil di kartu.");
        Assert.AreEqual("Janji: 1 ditepati · 1 diingkari", SocialStatusWindowUI.FormatPromiseSummary(janji));
        Assert.IsNull(SocialStatusWindowUI.FormatPromiseSummary(new System.Collections.Generic.List<SimPromise>()));
    }

    [Test]
    public void Playtest_BatasHarianIkutSimpanan()
    {
        var go = new UnityEngine.GameObject("TesBatasHarian");
        try
        {
            var ex = go.AddComponent<ActivityExecutor>();
            ex.MarkWeChatGreetedToday(102);
            string simpanan = ex.GetDailyTrackingCsv();

            ex.MarkWeChatGreetedToday(104);
            ex.SetDailyTrackingFromCsv(simpanan + ",UR-02=1");
            Assert.IsTrue(ex.HasGreetedNpcToday(102));
            Assert.IsFalse(ex.HasGreetedNpcToday(104), "Sapaan setelah menyimpan tidak ikut terbawa.");
            Assert.AreEqual("@102,UR-02=1", ex.GetDailyTrackingCsv());

            ex.SetDailyTrackingFromCsv(""); // slot lama tanpa data
            Assert.IsFalse(ex.HasGreetedNpcToday(102));
        }
        finally { UnityEngine.Object.DestroyImmediate(go); }
    }

    [Test]
    public void Playtest_B4_DialogMakanBersamaBerlatarKantin()
    {
        string db = System.IO.Path.Combine(UnityEngine.Application.streamingAssetsPath, "game_database.db");
        using (var conn = new System.Data.SQLite.SQLiteConnection("Data Source=" + db + ";Version=3;Read Only=True;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM tbl_dialogue_nodes WHERE node_id BETWEEN 1100 AND 1999 " +
                                  "AND COALESCE(bg_texture, '') <> 'Textures/Backgrounds/bg_campus_canteen'";
                Assert.AreEqual(0, System.Convert.ToInt32(cmd.ExecuteScalar()));
            }
        }
    }

    [Test]
    public void Playtest_B8_PratinjauTidakMenjanjikanAngkaTetap()
    {
        var katalog = ActivityDefinition.CreateDefaultV1Catalog();
        foreach (var (kode, isi) in new[] { ("SO-02", "Guanxi hingga +5"), ("SO-07", "Mental dan Guanxi sesuai tempat") })
        {
            DynamicActivityMenuUI.DescribeEffects(katalog[kode], null, out string hasil, out _);
            StringAssert.Contains(isi, hasil);
            StringAssert.DoesNotContain("Mental +", hasil);
        }
        DynamicActivityMenuUI.DescribeEffects(katalog["SO-01"], null, out string makan, out _);
        StringAssert.Contains("Guanxi +10", makan);
    }

    [Test]
    public void Playtest_B6_TenggatJanjiProyek() => WithRuntime(rt =>
    {
        rt.promises.promises.Clear();
        rt.game.currentDay = 45;
        rt.flags.SetFlag("ms4_ta", 3, "tes");
        EventActionRunner.Run("MS4_RENCANA:penuh");
        var janji = rt.promises.promises.Where(p => p.status == 0 && p.npcId == 101).ToList();
        Assert.AreEqual(1, janji.Count);
        Assert.AreEqual(Ms4Rules.DEADLINE_DAY, janji[0].deadlineDay);
        Assert.AreEqual(3, rt.flags.GetFlag("ms4_tp", 0));
    });

    private static void SiapkanMalam(Runtime rt)
    {
        rt.game.currentDay = 2;
        rt.game.currentTimeBlock = TimeBlock.Malam;
        rt.stats.physicalHealth = 80;
        rt.stats.mentalHealth = 80;
        rt.social.relations.Clear();
        rt.social.relations.Add(new NPCRelationData { npcId = Lh, npcName = "Li Haoran", affectionState = 0, guanxiScore = 20 });
    }

    private static string Prepare(Runtime rt, string code)
    {
        rt.game.currentDay = 60;
        rt.stats.academicTheoretical = 100;
        rt.stats.academicPractical = 100;
        rt.social.globalRumorLevel = 0;
        rt.social.relations.Clear();
        foreach (int id in new[] { Xb, Lh, Ym, Ea })
            rt.social.relations.Add(new NPCRelationData { npcId = id, npcName = id.ToString(), affectionState = 1, guanxiScore = code == EndingRules.E3 ? 0 : 60 });
        rt.promises.promises.Clear();
        for (int i = 0; i < (code == EndingRules.E1 ? 3 : 0); i++) rt.promises.promises.Add(new SimPromise { npcId = Ym, status = 1 });
        rt.flags.SetFlag("ms5a_selesai", 1, "uji");
        return EndingRules.Select(rt.endings.BuildEndingInputs(), new BalanceConfig());
    }

    private class Runtime
    {
        public GameManager game; public PlayerStats stats; public SocialManager social; public FlagManager flags;
        public PromiseManager promises; public SaveManager save; public RelationshipProgressionManager endings; public DialogueManager dialogue;
        public SimEventDataset dataset;

        public int EndingLogs() => Convert.ToInt32(DatabaseManager.Instance.ExecuteQuery("SELECT COUNT(*) AS n FROM tbl_telemetry_logs WHERE event_type = 'ENDING_REACHED';").Rows[0]["n"]);

        /// <summary>Menekan "lanjut" seperti UI: opsi pertama, node berikutnya, atau tutup.</summary>
        public List<int> Play(Func<int, bool> stopAt = null)
        {
            var path = new List<int>();
            while (dialogue.isDialogueActive && !(stopAt != null && stopAt(dialogue.currentNodeId)))
            {
                int id = dialogue.currentNodeId;
                path.Add(id);
                Assert.Less(path.Count, 512);
                if (dataset.optionsByNode.TryGetValue(id, out var opts)) dialogue.SelectOption(opts[0].optionId);
                else if (dataset.nodesById[id].nextDialogueId > 0) dialogue.StartDialogue(dataset.nodesById[id].nextDialogueId);
                else dialogue.EndDialogue();
            }
            return path;
        }
    }

    /// <summary>Singleton runtime diganti sementara dan DB disalin, pola yang sama dengan AturanSosial15DesBvaTests.</summary>
    private void WithRuntime(Action<Runtime> body)
    {
        const BindingFlags StaticField = BindingFlags.Static | BindingFlags.NonPublic;
        var types = new[]
        {
            typeof(DatabaseManager), typeof(GameManager), typeof(PlayerStats), typeof(SocialManager), typeof(FlagManager),
            typeof(EventManager), typeof(PromiseManager), typeof(TelemetryLogger), typeof(DialogueBacklogManager),
            typeof(ActivityCatalog), typeof(SaveManager), typeof(RelationshipProgressionManager), typeof(DialogueManager), typeof(ActivityExecutor)
        };
        string dir = Path.Combine(Path.GetTempPath(), "ms5b_test_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        string db = Path.Combine(dir, "game_database.db");
        File.Copy(Path.Combine(Application.streamingAssetsPath, "game_database.db"), db);

        int prologPref = PlayerPrefs.GetInt("IsNewGamePrologue", 0); // LoadGame menyetelnya ke 0
        var previous = types.ToDictionary(t => t, t => t.GetField("_instance", StaticField).GetValue(null));
        var host = new GameObject("Ms5bTest_Host");
        host.SetActive(false); // Awake tidak berjalan
        try
        {
            foreach (var t in types)
            {
                var c = host.AddComponent(t);
                if (t == typeof(DatabaseManager)) t.GetField("dbPath", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(c, db);
                t.GetField("_instance", StaticField).SetValue(null, c);
            }
            body(new Runtime
            {
                game = host.GetComponent<GameManager>(), stats = host.GetComponent<PlayerStats>(), social = host.GetComponent<SocialManager>(),
                flags = host.GetComponent<FlagManager>(), promises = host.GetComponent<PromiseManager>(), save = host.GetComponent<SaveManager>(),
                endings = host.GetComponent<RelationshipProgressionManager>(), dialogue = host.GetComponent<DialogueManager>(), dataset = _dataset
            });
        }
        finally
        {
            PlayerPrefs.SetInt("IsNewGamePrologue", prologPref);
            host.GetComponent<DatabaseManager>()?.CloseConnection();
            foreach (var kv in previous) kv.Key.GetField("_instance", StaticField).SetValue(null, kv.Value);
            UnityEngine.Object.DestroyImmediate(host);
            System.Data.SQLite.SQLiteConnection.ClearAllPools();
            GC.Collect();
            GC.WaitForPendingFinalizers();
            try { Directory.Delete(dir, true); } catch (IOException) { }
        }
    }
}
#endif
