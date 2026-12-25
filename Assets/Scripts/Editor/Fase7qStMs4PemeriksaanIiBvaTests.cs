#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using NUnit.Framework;
using Tokimemo.Simulation;
using UnityEngine;

/// <summary>
/// Verifikasi Fase 7q: Main Story ST-MS4: Pemeriksaan II (Event 1503, H45-H47 Pagi, node 17100-17199).
/// Menutup seluruh 30 kasus uji BVA (T1-T30) dari Lampiran D st_ms4_pemeriksaan_ii.md,
/// pengaman janji NPC 101 terhadap aktivitas sosial, kebersihan nama fiksi, dan simulasi 60 hari 4 arketipe.
/// </summary>
[TestFixture]
public class Fase7qStMs4PemeriksaanIiBvaTests
{
    private BalanceConfig _cfg;
    private Dictionary<string, ActivityDefinition> _catalog;
    private SimEventDataset _dataset;

    private static string DbPath => Path.Combine(Application.streamingAssetsPath, "game_database.db");

    [SetUp]
    public void SetUp()
    {
        CalendarDays.ResetToDefault();
        NpcPresence.ResetToDefault();
        _cfg = new BalanceConfig();
        _catalog = new Dictionary<string, ActivityDefinition>(StringComparer.OrdinalIgnoreCase);

        using (var conn = new SQLiteConnection("Data Source=" + DbPath + ";Version=3;"))
        {
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT config_key, value FROM tbl_balance_config;";
                var dt = new DataTable();
                using (var r = cmd.ExecuteReader()) dt.Load(r);
                _cfg.LoadFromDataTable(dt);
            }
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM tbl_activities WHERE is_enabled = 1;";
                var dt = new DataTable();
                using (var r = cmd.ExecuteReader()) dt.Load(r);
                foreach (DataRow row in dt.Rows)
                {
                    var def = ActivityDefinition.FromDataRow(row);
                    _catalog[def.activityCode] = def;
                }
            }
        }

        _cfg.BindActivityCatalog(_catalog);
        SimEventDatasetLoader.SyncCalendarDaysFromSqliteFile(DbPath);
        SimEventDatasetLoader.SyncNpcPresenceFromSqliteFile(DbPath);
        _dataset = SimEventDatasetLoader.LoadFromSqliteFile(DbPath);
    }

    private SimEventRuntime NewRuntime(int day, SimTimeBlock block = SimTimeBlock.Pagi, SurveyArchetype arch = SurveyArchetype.Balanced)
    {
        var state = SimState.CreateNewGame(_cfg);
        state.day = day;
        state.timeBlock = block;
        state.ur01Completed = true;
        state.cardCollected = true;
        var rt = new SimEventRuntime
        {
            state = state,
            cfg = _cfg,
            catalog = _catalog,
            dataset = _dataset,
            policy = new SimEventPolicy { archetype = arch }
        };
        rt.flags["ur01_admin_done"] = 1;
        rt.flags["card_collected"] = 1;
        return rt;
    }

    private int RouteNext(int routerNodeId, SimEventRuntime rt)
    {
        Assert.IsTrue(_dataset.nodesById.TryGetValue(routerNodeId, out var node), $"Node router {routerNodeId} harus ada.");
        return SimConditionEvaluator.Evaluate(node.conditionExpr, rt.BuildConditionData())
            ? node.nextDialogueId
            : node.altNextNodeId;
    }

    private static int GetFlag(SimEventRuntime rt, string key)
    {
        return rt.flags.TryGetValue(key, out int v) ? v : 0;
    }

    private static int GetGx(SimEventRuntime rt, int npcId)
    {
        var rel = rt.state.FindRelation(npcId);
        return rel != null ? rel.guanxiScore : 0;
    }

    private static void SetChoiceMap(SimEventRuntime rt, Dictionary<int, int> nodeToOption)
    {
        rt.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
        {
            if (nodeToOption != null && nodeToOption.TryGetValue(nid, out int want))
            {
                if (opts.Any(o => o.optionId == want)) return want;
            }
            return null;
        };
    }

    [Test]
    public void T29_ConfigDatabaseAndFictionalNames_AreCleanAndInRange()
    {
        Assert.AreEqual(3, _cfg.Ms4SlotPenuh, "Config ms4_slot_penuh harus 3 (S4 terkunci).");
        Assert.AreEqual(1, _cfg.Ms4SlotInti, "Config ms4_slot_inti harus 1.");
        Assert.IsTrue(_dataset.eventsById.ContainsKey(1503), "Event 1503 (ST-MS4) harus terdaftar.");

        var ev = _dataset.eventsById[1503];
        Assert.AreEqual(88, ev.priority, "Prioritas 1503 harus 88.");
        Assert.AreEqual(17100, ev.startNodeId, "T29: start_node_id 1503 harus 17100.");

        string[] forbidden = { "Qingdao", "WeChat", "Alipay", "Taobao", "Baidu", "Didi", "12306", "Xuexitong", "Honor of Kings", "WeTalk", "[TODO-NARASI]" };
        int nodeCount = 0;
        int optCount = 0;
        for (int nid = 17100; nid <= 17199; nid++)
        {
            if (_dataset.nodesById.TryGetValue(nid, out var node))
            {
                nodeCount++;
                foreach (string bad in forbidden)
                {
                    Assert.IsFalse(node.dialogueText.IndexOf(bad, StringComparison.OrdinalIgnoreCase) >= 0,
                        $"Node {nid} tidak boleh memuat '{bad}'.");
                    Assert.IsFalse(node.speakerName.IndexOf(bad, StringComparison.OrdinalIgnoreCase) >= 0,
                        $"Speaker node {nid} tidak boleh memuat '{bad}'.");
                }
            }
            if (_dataset.optionsByNode.TryGetValue(nid, out var opts))
            {
                foreach (var opt in opts)
                {
                    optCount++;
                    Assert.IsTrue(opt.optionId >= 17100 && opt.optionId <= 17199, $"T29: Option {opt.optionId} harus di 17100-17199.");
                    foreach (string bad in forbidden)
                    {
                        Assert.IsFalse(opt.optionText.IndexOf(bad, StringComparison.OrdinalIgnoreCase) >= 0,
                            $"Option {opt.optionId} tidak boleh memuat '{bad}'.");
                    }
                }
            }
        }
        Assert.GreaterOrEqual(nodeCount, 70, "T29: ST-MS4 harus memuat node lengkap di rentang 17100-17199.");
        Assert.AreEqual(12, optCount, "T29: ST-MS4 harus memuat 12 opsi (Pilihan 1-5).");
    }

    [Test]
    public void SuratKampus_HanyaBilaGagalUts_DanTanggalPekanDepan()
    {
        var rt = NewRuntime(day: 45);
        Assert.AreEqual(17137, _dataset.nodesById[17160].nextDialogueId);
        Assert.AreEqual(17163, RouteNext(17137, rt), "Simpanan lama tanpa catatan UTS melewati baris surat.");
        rt.flags["uts_lulus"] = 1;
        Assert.AreEqual(17163, RouteNext(17137, rt));
        rt.flags["uts_gagal"] = 1;
        Assert.AreEqual(17161, RouteNext(17137, rt));
        StringAssert.Contains("那封信，还没发。", _dataset.nodesById[17161].dialogueText);
        Assert.AreEqual(17162, _dataset.nodesById[17161].nextDialogueId);
        Assert.AreEqual(17163, _dataset.nodesById[17162].nextDialogueId);
        Assert.AreEqual(17164, _dataset.nodesById[17163].nextDialogueId);

        // UAS mulai H54 (Jumat pekan berikutnya), bukan Jumat pekan yang sama
        StringAssert.Contains("下周五", _dataset.nodesById[17160].dialogueText);
        StringAssert.Contains("下周四", _dataset.nodesById[17163].dialogueText);
        StringAssert.Contains("Selasa, 10 November", _dataset.nodesById[17159].dialogueText, "Presentasi H58");
    }

    [Test]
    public void T1_To_T8_WindowTriggerBackupOnceAndBurnout()
    {
        // T1: H44 Pagi -> tidak terpicu
        var rt1 = NewRuntime(day: 44, block: SimTimeBlock.Pagi);
        rt1.flags["ms3_selesai"] = 1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt1, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1503), "T1: H44 tidak boleh memicu 1503.");

        // T2: H45 Pagi + ms3_selesai -> terpicu
        var rt2 = NewRuntime(day: 45, block: SimTimeBlock.Pagi);
        rt2.flags["ms3_selesai"] = 1;
        Assert.IsTrue(SimEventRunner.TryTrigger(rt2, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1503 && f.mode == EventLogMode.FULL), "T2: H45 Pagi harus memicu 1503.");

        // T7: ONCE -> tidak terpicu lagi
        rt2.state.day = 46;
        rt2.state.timeBlock = SimTimeBlock.Pagi;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt2, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1503), "T7: 1503 adalah ONCE dan tidak boleh terpicu ulang.");

        // T3: H45 Siang -> tidak terpicu
        var rt3 = NewRuntime(day: 45, block: SimTimeBlock.Siang);
        rt3.flags["ms3_selesai"] = 1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt3, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1503), "T3: H45 Siang tidak boleh memicu 1503.");

        // T4: H45 Pagi tertahan (mis. event 1503 baru berkesempatan di H46 Pagi) -> H46 Pagi memicu 1503 (prio 88 > 1476 prio 50)
        var rt4 = NewRuntime(day: 46, block: SimTimeBlock.Pagi);
        rt4.flags["ms3_selesai"] = 1;
        int prevCap = rt4.cfg.EventMaxPerTrigger;
        rt4.cfg.Set("event_max_per_trigger", 1);
        var fired46 = SimEventRunner.TryTrigger(rt4, EventTriggerPoint.BLOCK_START);
        rt4.cfg.Set("event_max_per_trigger", prevCap);
        Assert.IsTrue(fired46.Any(f => f.eventId == 1503 && f.mode == EventLogMode.FULL), "T4: Cadangan H46 Pagi harus memicu 1503.");
        Assert.IsFalse(fired46.Any(f => f.eventId == 1476 && f.mode == EventLogMode.FULL), "T4: Saat cap 1, 1476 (prio 50) dikalahkan oleh 1503 (prio 88).");

        // T5: H48 Pagi -> di luar jendela
        var rt5 = NewRuntime(day: 48, block: SimTimeBlock.Pagi);
        rt5.flags["ms3_selesai"] = 1;
        Assert.IsFalse(SimEventRunner.TryTrigger(rt5, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1503), "T5: H48 Pagi tidak boleh memicu 1503.");

        // T6: Tanpa ms3_selesai -> tidak terpicu di H45-47
        foreach (int d in new[] { 45, 46, 47 })
        {
            var rt6 = NewRuntime(day: d, block: SimTimeBlock.Pagi);
            Assert.IsFalse(SimEventRunner.TryTrigger(rt6, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1503), $"T6: Tanpa ms3_selesai, H{d} tidak boleh memicu 1503.");
        }

        // T8: Burnout aktif di H45 -> tetap terpicu, baris keadaan Adegan 1 (17102) dan Burnout Adegan 3 (17156) aktif
        var rt8 = NewRuntime(day: 45, block: SimTimeBlock.Pagi);
        rt8.flags["ms3_selesai"] = 1;
        rt8.state.mh = 0;
        rt8.state.isBurnedOut = true;
        Assert.AreEqual(17102, RouteNext(17101, rt8), "T8: Burnout masuk baris status Adegan 1 (17102).");
        Assert.AreEqual(17156, RouteNext(17155, rt8), "T8: Burnout masuk baris khusus Adegan 3 (17156).");
        Assert.IsTrue(SimEventRunner.TryTrigger(rt8, EventTriggerPoint.BLOCK_START).Any(f => f.eventId == 1503 && f.mode == EventLogMode.FULL), "T8: Burnout tidak menghalangi 1503.");
    }

    [Test]
    public void T9_To_T14_TargetFormulaAndSelfAssessment()
    {
        // T9: Semua flag alasan & mitigasi mati, klaim B -> ms4_ta=3, ms4_ti=1
        var rt9 = NewRuntime(day: 45, block: SimTimeBlock.Pagi);
        rt9.flags["ms3_selesai"] = 1;
        rt9.flags["ms3_hasil_sebagian"] = 1;
        SetChoiceMap(rt9, new Dictionary<int, int> { { 17125, 17112 }, { 17185, 17132 } });
        SimEventRunner.TryTrigger(rt9, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(3, GetFlag(rt9, "ms4_ta"), "T9: ms4_ta dasar harus 3.");
        Assert.AreEqual(1, GetFlag(rt9, "ms4_ti"), "T9: ms4_ti dasar harus 1.");
        Assert.AreEqual(0, GetFlag(rt9, "ms4_klaim_terbukti"), "T14: Pilihan 3B tidak menyetel ms4_klaim_terbukti.");
        Assert.AreEqual(0, GetFlag(rt9, "ms4_klaim_berlebih"), "T14: Pilihan 3B tidak menyetel ms4_klaim_berlebih.");

        // T10: 4 alasan menyala (ms2_hasil_buruk, ms3_hasil_goyah, ms4_tautan_diam, ms4_klaim_berlebih), tanpa mitigasi -> r_pos dibatasi 2, ms4_ta=5, ms4_ti=3
        var rt10 = NewRuntime(day: 45, block: SimTimeBlock.Pagi);
        rt10.flags["ms3_selesai"] = 1;
        rt10.flags["ms2_hasil_buruk"] = 1;
        rt10.flags["ms3_hasil_goyah"] = 1;
        rt10.flags["ms3_samarkan"] = 1;
        SetChoiceMap(rt10, new Dictionary<int, int>
        {
            { 17112, 17106 }, // 2B diam -> ms4_tautan_diam
            { 17125, 17111 }, // 3A -> ms4_klaim_berlebih (karena bukan pulih)
            { 17185, 17131 }
        });
        SimEventRunner.TryTrigger(rt10, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt10, "ms4_klaim_berlebih"), "T13: 3A tanpa pulih -> ms4_klaim_berlebih.");
        Assert.AreEqual(0, GetFlag(rt10, "ms4_klaim_terbukti"), "T13: 3A tanpa pulih tidak boleh terbukti.");
        Assert.AreEqual(1, GetFlag(rt10, "ms4_rpos_ge3"), "T10: 4 alasan -> ms4_rpos_ge3 = 1.");
        Assert.AreEqual(5, GetFlag(rt10, "ms4_ta"), "T10: ms4_ta clamp atas harus 5.");
        Assert.AreEqual(3, GetFlag(rt10, "ms4_ti"), "T10: ms4_ti clamp atas harus 3.");

        // T11 & T12: ms3_hasil_pulih, klaim A, konsultasi, haoran_catatan -> clamp bawah ms4_ta=2, ms4_ti=1
        var rt11 = NewRuntime(day: 45, block: SimTimeBlock.Pagi);
        rt11.flags["ms3_selesai"] = 1;
        rt11.flags["ms3_hasil_pulih"] = 1;
        rt11.flags["lh2_done"] = 1;
        rt11.flags["xb1_done"] = 1;
        SetChoiceMap(rt11, new Dictionary<int, int>
        {
            { 17104, 17101 }, // 1A terima catatan Haoran
            { 17125, 17111 }, // 3A -> ms4_klaim_terbukti
            { 17165, 17121 }, // 4A -> ms4_konsultasi
            { 17185, 17131 }
        });
        SimEventRunner.TryTrigger(rt11, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt11, "ms4_klaim_terbukti"), "T12: 3A + pulih -> ms4_klaim_terbukti.");
        Assert.AreEqual(0, GetFlag(rt11, "ms4_klaim_berlebih"), "T12: 3A + pulih tidak boleh berlebih.");
        Assert.AreEqual(2, GetFlag(rt11, "ms4_ta"), "T11: ms4_ta clamp bawah harus 2.");
        Assert.AreEqual(1, GetFlag(rt11, "ms4_ti"), "T11: ms4_ti clamp bawah harus 1.");
    }

    [Test]
    public void T15_To_T18_ConditionalChoicesAndOneTimeOffer()
    {
        // T15, T16, T17: tanpa lh2_done, ms3_samarkan, xb1_done -> Pilihan 1, 2, 4 semua dilewati
        var rt = NewRuntime(day: 45, block: SimTimeBlock.Pagi);
        rt.flags["ms3_selesai"] = 1;
        rt.flags["ms3_hasil_sebagian"] = 1;
        var seenChoiceNodes = new HashSet<int>();
        rt.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
        {
            seenChoiceNodes.Add(nid);
            if (nid == 17125) return 17113; // 3C
            if (nid == 17185) return 17132; // 5B
            return null;
        };
        SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);
        Assert.IsFalse(seenChoiceNodes.Contains(17104), "T15: Tanpa lh2_done, Pilihan 1 (17104) tidak muncul.");
        Assert.IsFalse(seenChoiceNodes.Contains(17112), "T16: Tanpa ms3_samarkan, Pilihan 2 (17112) tidak muncul.");
        Assert.IsFalse(seenChoiceNodes.Contains(17165), "T17: Tanpa xb1_done, Pilihan 4 (17165) tidak muncul.");
        Assert.AreEqual(0, GetFlag(rt, "ms4_konsultasi"));
        Assert.AreEqual(0, GetFlag(rt, "ms4_tawaran_ditolak"));

        // T18: Pilihan 4B -> ms4_tawaran_ditolak=1, tidak diulang, ms4_konsultasi=0
        var rt18 = NewRuntime(day: 45, block: SimTimeBlock.Pagi);
        rt18.flags["ms3_selesai"] = 1;
        rt18.flags["ms3_hasil_sebagian"] = 1;
        rt18.flags["xb1_done"] = 1;
        int ch4Count = 0;
        rt18.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
        {
            if (nid == 17125) return 17113;
            if (nid == 17165) { ch4Count++; return 17122; } // 4B tolak
            if (nid == 17185) return 17131;
            return null;
        };
        SimEventRunner.TryTrigger(rt18, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, ch4Count, "T18: Tawaran Pilihan 4 hanya muncul 1 kali.");
        Assert.AreEqual(1, GetFlag(rt18, "ms4_tawaran_ditolak"), "T18: ms4_tawaran_ditolak harus 1.");
        Assert.AreEqual(0, GetFlag(rt18, "ms4_konsultasi"), "T18: ms4_konsultasi harus 0.");
        Assert.AreEqual(3, GetFlag(rt18, "ms4_ta"), "T18: Menolak tawaran tidak mengurangi ms4_ta.");
    }

    [Test]
    public void T19_To_T24_PlanHooksPromiseGuardAndExpiry()
    {
        // T19: Pilihan 5C -> ms4_telat langsung, GX 101 tetap, tanpa janji
        var rt19 = NewRuntime(day: 45, block: SimTimeBlock.Pagi);
        rt19.flags["ms3_selesai"] = 1;
        rt19.state.FindRelation(101).guanxiScore = 50;
        SetChoiceMap(rt19, new Dictionary<int, int> { { 17125, 17113 }, { 17185, 17133 } });
        SimEventRunner.TryTrigger(rt19, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(1, GetFlag(rt19, "ms4_rencana_tunda"));
        Assert.AreEqual(1, GetFlag(rt19, "ms4_telat"), "T19: Rencana Tunda langsung set ms4_telat.");
        Assert.AreEqual(0, GetFlag(rt19, "ms4_on_track"), "T28: ms4_on_track & ms4_telat eksklusif.");
        Assert.AreEqual(50, GetGx(rt19, 101), "T19/S7: Rencana Tunda tidak mengubah GX 101.");
        Assert.IsFalse(rt19.state.promises.Any(p => p.npcId == 101 && p.status == 0), "T19: Rencana Tunda tidak membuat janji.");

        // T20, T22, T23, T24 + Pengaman Janji 101: Pilihan 5A (ms4_ta=3), penuhi di H51 -> +5 GX, ms4_demo_siap=1
        var rt20 = NewRuntime(day: 45, block: SimTimeBlock.Pagi);
        rt20.flags["ms3_selesai"] = 1;
        rt20.flags["ms3_hasil_sebagian"] = 1;
        rt20.state.FindRelation(101).guanxiScore = 50;
        SetChoiceMap(rt20, new Dictionary<int, int> { { 17125, 17113 }, { 17185, 17131 } }); // 5A penuh -> tp = 3
        SimEventRunner.TryTrigger(rt20, EventTriggerPoint.BLOCK_START);
        Assert.AreEqual(3, GetFlag(rt20, "ms4_tp"));

        // Pengaman janji: aktivitas sosial biasa ke 101 TIDAK melunasi janji MS4 sebelum ms4_tb >= ms4_tp
        Assert.AreEqual(0, ActivityRules.FulfillPromisesForNpc(rt20.state, 101, _cfg),
            "Pengaman janji: FulfillPromisesForNpc reguler tidak boleh melunasi janji MS4 NPC 101.");
        Assert.AreEqual(50, GetGx(rt20, 101));

        // T23: Aktivitas yang tidak dihitung
        rt20.state.day = 46;
        Assert.IsFalse(SimEventRunner.TryRecordMs4QualifyingBlock(rt20, "AK-01", "workday_pagi", false), "T23: AK-01 tidak dihitung.");
        Assert.IsFalse(SimEventRunner.TryRecordMs4QualifyingBlock(rt20, "AK-02", "tue_thu_siang", false), "T23: AK-02 terkunci tidak dihitung.");
        Assert.IsFalse(SimEventRunner.TryRecordMs4QualifyingBlock(rt20, "AK-03", null, false), "T23: AK-03 pilihan AT tidak dihitung.");
        Assert.IsFalse(SimEventRunner.TryRecordMs4QualifyingBlock(rt20, "SO-04", null, true), "T23: SO-04 tidak dihitung.");
        Assert.IsFalse(SimEventRunner.TryRecordMs4QualifyingBlock(rt20, "PU-01", null, false), "T23: PU-01 tidak dihitung.");
        Assert.AreEqual(0, GetFlag(rt20, "ms4_tb"), "T23: ms4_tb tetap 0 setelah aktivitas non-kualifikasi.");

        // T22: 3 aktivitas yang dihitung (AK-02 non-terkunci, AK-03 AP, AK-05) -> selesai di H51
        rt20.state.day = 47;
        Assert.IsTrue(SimEventRunner.TryRecordMs4QualifyingBlock(rt20, "AK-02", null, false), "T22: AK-02 tidak terkunci dihitung.");
        Assert.AreEqual(1, GetFlag(rt20, "ms4_tb"));
        rt20.state.day = 48;
        Assert.IsTrue(SimEventRunner.TryRecordMs4QualifyingBlock(rt20, "AK-05", null, false), "T22: AK-05 dihitung.");
        Assert.AreEqual(2, GetFlag(rt20, "ms4_tb"));
        rt20.state.day = 51;
        Assert.IsTrue(SimEventRunner.TryRecordMs4QualifyingBlock(rt20, "AK-03", null, true), "T22: AK-03 pilihan AP dihitung.");
        Assert.AreEqual(3, GetFlag(rt20, "ms4_tb"));
        Assert.AreEqual(1, GetFlag(rt20, "ms4_janji_ditepati"), "T20: ms4_janji_ditepati harus 1.");
        Assert.AreEqual(1, GetFlag(rt20, "ms4_on_track"), "T20: ms4_on_track harus 1.");
        Assert.AreEqual(1, GetFlag(rt20, "ms4_demo_siap"), "T20: Rencana Lengkap -> ms4_demo_siap = 1.");
        Assert.AreEqual(50 + _cfg.PromiseKeptGx, GetGx(rt20, 101), "T20: GX 101 naik +5 tepat sekali.");

        // Hook berhenti menghitung setelah ditepati
        Assert.IsFalse(SimEventRunner.TryRecordMs4QualifyingBlock(rt20, "AK-05", null, false), "T20: Hook berhenti setelah janji ditepati.");
        Assert.AreEqual(3, GetFlag(rt20, "ms4_tb"));

        // T21 & T24: Pilihan 5B, tidak tercapai di END_OF_DAY H53 -> -10 GX, ms4_telat, tanpa ms4_demo_siap; H54+ tidak dihitung
        var rt21 = NewRuntime(day: 45, block: SimTimeBlock.Pagi);
        rt21.flags["ms3_selesai"] = 1;
        rt21.flags["ms3_hasil_sebagian"] = 1;
        rt21.state.FindRelation(101).guanxiScore = 50;
        SetChoiceMap(rt21, new Dictionary<int, int> { { 17125, 17113 }, { 17185, 17132 } }); // 5B inti -> tp = 1
        SimEventRunner.TryTrigger(rt21, EventTriggerPoint.BLOCK_START);

        rt21.state.day = 53;
        var eod53 = ActivityRules.AdvanceEndOfDay(rt21.state, sleptEarly: true, _cfg);
        SimEventRunner.ResolveMs4ExpiredPromise(rt21, 53, eod53.brokenPromiseNpcIds);
        Assert.AreEqual(1, GetFlag(rt21, "ms4_janji_ingkar"), "T21: ms4_janji_ingkar harus 1.");
        Assert.AreEqual(1, GetFlag(rt21, "ms4_telat"), "T21: ms4_telat harus 1.");
        Assert.AreEqual(0, GetFlag(rt21, "ms4_on_track"), "T28: Eksklusif.");
        Assert.AreEqual(0, GetFlag(rt21, "ms4_demo_siap"), "T21: Tanpa ms4_demo_siap.");
        Assert.AreEqual(50 + _cfg.PromiseBrokenGx, GetGx(rt21, 101), "T21: GX 101 turun -10 tepat sekali.");

        // T24: Aktivitas di H54 tidak dihitung
        rt21.state.day = 54;
        Assert.IsFalse(SimEventRunner.TryRecordMs4QualifyingBlock(rt21, "AK-03", null, true), "T24: H54+ tidak dihitung.");
        Assert.AreEqual(0, GetFlag(rt21, "ms4_tb"));
    }

    [Test]
    public void T25_To_T30_Day45RemainingFreezeIdempotencyAndHud()
    {
        // T25: Pada H45 setelah event Pagi, blok Pagi terkunci (AK-01 tidak dihitung) sedangkan Malam tersedia & dihitung
        var rt25 = NewRuntime(day: 45, block: SimTimeBlock.Pagi);
        rt25.flags["ms3_selesai"] = 1;
        SetChoiceMap(rt25, new Dictionary<int, int> { { 17125, 17113 }, { 17185, 17131 } });
        SimEventRunner.TryTrigger(rt25, EventTriggerPoint.BLOCK_START);
        Assert.IsFalse(SimEventRunner.TryRecordMs4QualifyingBlock(rt25, "AK-01", "workday_pagi", false), "T25: H45 Pagi AK-01 tidak dihitung.");
        rt25.state.timeBlock = SimTimeBlock.Malam;
        Assert.IsTrue(SimEventRunner.TryRecordMs4QualifyingBlock(rt25, "AK-03", null, true), "T25: H45 Malam AK-03 AP dihitung.");
        Assert.AreEqual(1, GetFlag(rt25, "ms4_tb"));

        // T26: lh2_done menyala setelah event tidak mengubah ms4_ta yang sudah dibekukan
        int taFrozen = GetFlag(rt25, "ms4_ta");
        rt25.flags["lh2_done"] = 1;
        Assert.AreEqual(taFrozen, GetFlag(rt25, "ms4_ta"), "T26: ms4_ta dibekukan pasca event.");

        // T27: MS4_HITUNG idempoten saat dijalankan berulang dengan state yang sama
        var parsed = EventActionParser.Parse("MS4_HITUNG");
        SimEventRunner.ExecuteActions("MS4_HITUNG", rt25);
        int taAfter1 = GetFlag(rt25, "ms4_ta");
        SimEventRunner.ExecuteActions("MS4_HITUNG", rt25);
        Assert.AreEqual(taAfter1, GetFlag(rt25, "ms4_ta"), "T27: MS4_HITUNG idempoten.");
        Assert.AreEqual(1, parsed.Count);

        // T30: HUD kartu tugas proyek
        Assert.AreEqual("Blok kerja 0/3 · Tenggat Kamis (H53)",
            HUDController.ResolveProjectProposalStatusLabel(false, false, false, true, true, false, true, false, true, false, false, false, 0, 3),
            "T30: HUD menampilkan 0/3 saat rencana aktif.");
        Assert.AreEqual("Blok kerja 2/3 · Tenggat Kamis (H53)",
            HUDController.ResolveProjectProposalStatusLabel(false, false, false, true, true, false, true, false, true, false, false, false, 2, 3),
            "T30: HUD memperbarui progres 2/3.");
        Assert.AreEqual("Pemeriksaan II: siap",
            HUDController.ResolveProjectProposalStatusLabel(false, false, false, true, true, false, true, false, false, true, false, false, 3, 3),
            "T30: HUD berubah menjadi siap saat janji ditepati.");
        Assert.AreEqual("Pemeriksaan II: terlambat",
            HUDController.ResolveProjectProposalStatusLabel(false, false, false, true, true, false, true, false, false, false, true, false, 1, 3),
            "T30: HUD berubah menjadi terlambat saat janji diingkari.");
        Assert.AreEqual("Pemeriksaan II: terlambat",
            HUDController.ResolveProjectProposalStatusLabel(false, false, false, true, true, false, true, false, false, false, false, true, 0, 0),
            "T30: HUD menampilkan terlambat pada Rencana Tunda.");
    }

    [Test]
    public void Simulation60Days_AllArchetypes_Ms4RunsWithoutSoftlockAndResolvesExclusively()
    {
        SurveyArchetype[] archetypes =
        {
            SurveyArchetype.Balanced,
            SurveyArchetype.PureAcademic,
            SurveyArchetype.PureSocial,
            SurveyArchetype.Penyendiri
        };

        foreach (var arch in archetypes)
        {
            var result = HeadlessSimulationRunner.Run60Days(arch, _catalog, _cfg, 60, _dataset);
            Assert.AreEqual(0, result.maxConsecutiveSoftlockDays, $"Simulasi 60 hari {arch} tidak boleh softlock pasca ST-MS4.");
            Assert.IsTrue(result.eventLog.Any(e => e.eventId == 1503 && e.mode == EventLogMode.FULL),
                $"Simulasi 60 hari {arch} harus menuntaskan 1503 (ST-MS4).");
            int done = result.finalFlags.TryGetValue("ms4_selesai", out int d) ? d : 0;
            Assert.AreEqual(1, done, $"Simulasi 60 hari {arch} harus menyetel ms4_selesai=1.");

            int onTrack = result.finalFlags.TryGetValue("ms4_on_track", out int ot) ? ot : 0;
            int telat = result.finalFlags.TryGetValue("ms4_telat", out int tl) ? tl : 0;
            Assert.AreEqual(1, onTrack + telat, $"T28 [{arch}]: Tepat satu dari ms4_on_track atau ms4_telat harus menyala.");
        }
    }
}
#endif
