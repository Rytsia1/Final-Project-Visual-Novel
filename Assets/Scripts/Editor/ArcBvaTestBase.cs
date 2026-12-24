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

/// <summary>Alat bersama fixture arc karakter (Yang Mei 7s-7u, Li Haoran 7v-7w, Xiang Bai 7x-7y): muat DB, jalankan event, enumerasi seluruh pilihan.</summary>
public abstract class ArcBvaTestBase
{
    protected const int Ym = 103;
    /// <summary>NPC dan blok utama arc yang diuji.</summary>
    protected virtual int Npc => Ym;
    protected virtual SimTimeBlock Block => SimTimeBlock.Siang;
    protected static readonly string[] NameFlags = { "d6_nama_ucap", "d6_nama_tanya", "d6_nama_canda", "d6_nama_duatangan", "d6_nama_perbaiki" };

    protected BalanceConfig _cfg;
    protected Dictionary<string, ActivityDefinition> _catalog;
    protected SimEventDataset _dataset;

    [SetUp]
    public void SetUp()
    {
        string dbPath = Path.Combine(Application.streamingAssetsPath, "game_database.db");
        CalendarDays.ResetToDefault();
        NpcPresence.ResetToDefault();
        _cfg = new BalanceConfig();
        _catalog = new Dictionary<string, ActivityDefinition>(StringComparer.OrdinalIgnoreCase);
        using (var conn = new SQLiteConnection("Data Source=" + dbPath + ";Version=3;"))
        {
            conn.Open();
            _cfg.LoadFromDataTable(Query(conn, "SELECT config_key, value FROM tbl_balance_config;"));
            foreach (DataRow row in Query(conn, "SELECT * FROM tbl_activities WHERE is_enabled = 1;").Rows)
            {
                var def = ActivityDefinition.FromDataRow(row);
                _catalog[def.activityCode] = def;
            }
        }
        _cfg.BindActivityCatalog(_catalog);
        SimEventDatasetLoader.SyncCalendarDaysFromSqliteFile(dbPath);
        SimEventDatasetLoader.SyncNpcPresenceFromSqliteFile(dbPath);
        _dataset = SimEventDatasetLoader.LoadFromSqliteFile(dbPath);
    }

    private static DataTable Query(SQLiteConnection conn, string sql)
    {
        using (var cmd = conn.CreateCommand())
        {
            cmd.CommandText = sql;
            var dt = new DataTable();
            using (var r = cmd.ExecuteReader()) dt.Load(r);
            return dt;
        }
    }

    /// <summary>Dataset dengan seluruh node tetapi hanya event yang disebut, supaya event lain tidak ikut mengubah angka.</summary>
    protected SimEventDataset Only(params int[] eventIds)
    {
        var ds = new SimEventDataset();
        foreach (int id in eventIds)
        {
            Assert.IsTrue(_dataset.eventsById.ContainsKey(id), $"Event {id} harus aktif di DB.");
            ds.AddEvent(_dataset.eventsById[id]);
        }
        foreach (var n in _dataset.nodesById.Values) ds.AddNode(n);
        foreach (var list in _dataset.optionsByNode.Values) foreach (var o in list) ds.AddOption(o);
        ds.SortEvents();
        return ds;
    }

    protected SimEventRuntime NewRuntime(SimEventDataset ds, int day, SimTimeBlock block, int gx, params string[] flags)
    {
        var state = SimState.CreateNewGame(_cfg);
        state.day = day;
        state.timeBlock = block;
        state.mh = 60;
        state.globalRumorLevel = 0;
        var rel = state.FindRelation(Npc);
        rel.affectionState = 1;
        rel.guanxiScore = gx;
        rel.lonelinessMeter = 10;
        var rt = new SimEventRuntime
        {
            state = state,
            cfg = _cfg,
            catalog = _catalog,
            dataset = ds,
            policy = new SimEventPolicy { archetype = SurveyArchetype.Balanced }
        };
        rt.completedEvents.Add(104);
        rt.flags["ur01_admin_done"] = 1;
        rt.flags["card_collected"] = 1;
        foreach (string f in flags) rt.flags[f] = 1;
        return rt;
    }

    protected static bool Has(SimEventRuntime rt, string flag) => rt.flags.TryGetValue(flag, out int v) && v >= 1;
    protected int Gx(SimEventRuntime rt) => rt.state.FindRelation(Npc).guanxiScore;

    protected static List<SimEventLogRecord> Fire(SimEventRuntime rt, int day, SimTimeBlock block)
    {
        rt.state.day = day;
        rt.state.timeBlock = block;
        rt.consumedSlotByEventAction = false;
        rt.consumedEveningByEventAction = false;
        return SimEventRunner.TryTrigger(rt, EventTriggerPoint.BLOCK_START);
    }

    protected static bool Fires(SimEventRuntime rt, int eventId, int day, SimTimeBlock block) =>
        Fire(rt, day, block).Any(x => x.eventId == eventId && x.mode == EventLogMode.FULL);

    /// <summary>Opsi yang disebut dipilih bila terlihat; selain itu kebijakan default.</summary>
    protected static void Pick(SimEventRuntime rt, params int[] optionIds) =>
        rt.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            opts.Where(o => optionIds.Contains(o.optionId)).Select(o => (int?)o.optionId).FirstOrDefault();

    protected int RouteNext(int routerId, SimEventRuntime rt)
    {
        Assert.IsTrue(_dataset.nodesById.TryGetValue(routerId, out var node), $"Node router {routerId} harus ada.");
        return SimConditionEvaluator.Evaluate(node.conditionExpr, rt.BuildConditionData()) ? node.nextDialogueId : node.altNextNodeId;
    }

    /// <summary>
    /// Node yang dilewati event, disusun ulang dari pilihan yang tercatat. Sah karena flag arc tidak pernah
    /// dicabut dan selalu disetel sebelum router yang membacanya.
    /// </summary>
    protected List<int> PathOf(SimEventRuntime rt, SimEventLogRecord rec)
    {
        var path = new List<int>();
        int cur = rec.startNodeId, k = 0;
        while (cur > 0)
        {
            Assert.Less(path.Count, 256, $"Event {rec.eventId}: graf berputar.");
            path.Add(cur);
            var node = _dataset.nodesById[cur];
            if (!string.IsNullOrWhiteSpace(node.conditionExpr)) cur = RouteNext(cur, rt);
            else if (_dataset.optionsByNode.TryGetValue(cur, out var opts) && k < rec.chosenOptionIds.Count)
            {
                int id = rec.chosenOptionIds[k++];
                cur = opts.First(o => o.optionId == id).nextNodeId;
            }
            else cur = node.nextDialogueId;
        }
        Assert.AreEqual(rec.chosenOptionIds.Count, k, $"Event {rec.eventId}: seluruh pilihan harus terpakai.");
        return path;
    }

    /// <summary>Menjalankan event sekali untuk setiap kombinasi pilihan yang benar-benar bisa dicapai.</summary>
    protected IEnumerable<(SimEventRuntime rt, SimEventLogRecord rec, int delta)> AllPaths(Func<SimEventRuntime> make, int eventId)
    {
        var idx = new List<int>();
        while (true)
        {
            var counts = new List<int>();
            var rt = make();
            rt.policy.pickOptionOverride = (eid, nid, opts, st, cf) =>
            {
                int k = counts.Count;
                if (k == idx.Count) idx.Add(0);
                counts.Add(opts.Count);
                return opts[idx[k]].optionId;
            };
            int before = Gx(rt);
            var rec = Fire(rt, rt.state.day, rt.state.timeBlock).First(x => x.eventId == eventId);
            yield return (rt, rec, Gx(rt) - before);

            int p = counts.Count - 1;
            while (p >= 0 && ++idx[p] >= counts[p]) idx.RemoveAt(p--);
            if (p < 0) yield break;
        }
    }

    protected void AssertRange(Func<SimEventRuntime> make, int eventId, int paths, int min, int max, string label)
    {
        var deltas = AllPaths(make, eventId).Select(x => x.delta).ToList();
        Assert.AreEqual(paths, deltas.Count, $"{label}: jumlah kombinasi.");
        Assert.AreEqual(min, deltas.Min(), $"{label}: total terendah.");
        Assert.AreEqual(max, deltas.Max(), $"{label}: total tertinggi.");
    }

    /// <summary>Gate yang sama pada ketiga beat: GX, rumor, LN, MH (T1-T4 tiap naskah).</summary>
    protected void AssertGates(int eventId, int day, int gate, params string[] prereq)
    {
        var ds = Only(eventId);
        bool F(Action<SimEventRuntime> edit)
        {
            var rt = NewRuntime(ds, day, Block, gate, prereq);
            edit(rt);
            return Fires(rt, eventId, day, Block);
        }
        Assert.IsFalse(F(r => r.state.FindRelation(Npc).guanxiScore = gate - 1), $"T1: GX {gate - 1} tidak boleh memicu {eventId}.");
        Assert.IsTrue(F(r => { }), $"T1: GX {gate} wajib memicu {eventId}.");
        Assert.IsTrue(F(r => r.state.globalRumorLevel = 1), "T2: rumor 1 tetap memicu.");
        Assert.IsFalse(F(r => r.state.globalRumorLevel = 2), "T2: rumor 2 menahan.");
        Assert.IsTrue(F(r => r.state.FindRelation(Npc).lonelinessMeter = 39), "T3: LN 39 tetap memicu.");
        Assert.IsFalse(F(r => r.state.FindRelation(Npc).lonelinessMeter = 40), "T3: LN 40 menahan.");
        Assert.IsFalse(F(r => r.state.mh = 14), "T4: MH 14 (Menarik Diri) menahan.");
        Assert.IsTrue(F(r => r.state.mh = 15), "T4: MH 15 memicu.");
    }
}
#endif
