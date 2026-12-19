using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using UnityEngine;
using Tokimemo.Simulation;

/// <summary>
/// Pemuat dataset event & graf dialog dari SQLite ke objek murni C# SimEventDataset.
/// Dipakai bersama oleh runtime (saat DatabaseManager aktif) dan Editor/HeadlessSimulationRunner.
/// </summary>
public static class SimEventDatasetLoader
{
    public static string DefaultDatabasePath =>
        Path.Combine(Application.streamingAssetsPath, "game_database.db");

    public static SimEventDataset LoadDefault()
    {
        if (Application.isPlaying && DatabaseManager.Instance != null)
        {
            return LoadFromDatabaseManager(DatabaseManager.Instance);
        }
        return LoadFromSqliteFile(DefaultDatabasePath);
    }

    public static void SyncCalendarDaysFromDefault()
    {
        if (Application.isPlaying && DatabaseManager.Instance != null)
        {
            try
            {
                DataTable dtCal = DatabaseManager.Instance.ExecuteQuery("SELECT day, is_workday, day_kind FROM tbl_calendar_days ORDER BY day ASC;");
                ApplyCalendarTable(dtCal);
                return;
            }
            catch { }
        }
        SyncCalendarDaysFromSqliteFile(DefaultDatabasePath);
    }

    public static void SyncCalendarDaysFromSqliteFile(string dbPath)
    {
        if (string.IsNullOrEmpty(dbPath) || !File.Exists(dbPath)) return;
        try
        {
            using (var conn = new SQLiteConnection($"URI=file:{dbPath};Read Only=True;"))
            {
                conn.Open();
                DataTable dtCal = QueryToTable(conn, "SELECT day, is_workday, day_kind FROM tbl_calendar_days ORDER BY day ASC;");
                ApplyCalendarTable(dtCal);
            }
        }
        catch { }
    }

    private static void ApplyCalendarTable(DataTable dtCal)
    {
        if (dtCal == null || dtCal.Rows.Count == 0) return;
        var map = new Dictionary<int, bool>(dtCal.Rows.Count);
        var kindMap = new Dictionary<int, string>(dtCal.Rows.Count);
        bool hasKind = dtCal.Columns.Contains("day_kind");
        foreach (DataRow row in dtCal.Rows)
        {
            if (row["day"] == DBNull.Value || row["is_workday"] == DBNull.Value) continue;
            int d = Convert.ToInt32(row["day"]);
            bool w = Convert.ToInt32(row["is_workday"]) == 1;
            map[d] = w;
            if (hasKind && row["day_kind"] != DBNull.Value)
            {
                kindMap[d] = row["day_kind"].ToString().Trim();
            }
        }
        if (map.Count > 0)
        {
            CalendarDays.SetCalendarOverride(map, kindMap.Count > 0 ? kindMap : null);
        }
    }

    public static void SyncNpcPresenceFromDefault()
    {
        if (Application.isPlaying && DatabaseManager.Instance != null)
        {
            try
            {
                DataTable dtPres = DatabaseManager.Instance.ExecuteQuery("SELECT npc_id, day_from, day_to, state FROM tbl_npc_presence;");
                ApplyNpcPresenceTable(dtPres);
                return;
            }
            catch { }
        }
        SyncNpcPresenceFromSqliteFile(DefaultDatabasePath);
    }

    public static void SyncNpcPresenceFromSqliteFile(string dbPath)
    {
        if (string.IsNullOrEmpty(dbPath) || !File.Exists(dbPath)) return;
        try
        {
            using (var conn = new SQLiteConnection($"URI=file:{dbPath};Read Only=True;"))
            {
                conn.Open();
                DataTable dtPres = QueryToTable(conn, "SELECT npc_id, day_from, day_to, state FROM tbl_npc_presence;");
                ApplyNpcPresenceTable(dtPres);
            }
        }
        catch { }
    }

    private static void ApplyNpcPresenceTable(DataTable dtPres)
    {
        if (dtPres == null || dtPres.Rows.Count == 0) return;
        var list = new List<NpcAbsenceRange>(dtPres.Rows.Count);
        foreach (DataRow row in dtPres.Rows)
        {
            if (row["npc_id"] == DBNull.Value || row["day_from"] == DBNull.Value || row["day_to"] == DBNull.Value || row["state"] == DBNull.Value)
                continue;
            list.Add(new NpcAbsenceRange
            {
                npcId = Convert.ToInt32(row["npc_id"]),
                dayFrom = Convert.ToInt32(row["day_from"]),
                dayTo = Convert.ToInt32(row["day_to"]),
                state = row["state"].ToString().Trim()
            });
        }
        if (list.Count > 0)
        {
            NpcPresence.SetOverride(list);
        }
    }

    public static SimEventDataset LoadFromDatabaseManager(DatabaseManager db)
    {
        if (db == null) return new SimEventDataset();
        DataTable dtEv = db.ExecuteQuery("SELECT * FROM tbl_events ORDER BY priority DESC, event_id ASC;");
        DataTable dtNodes = db.ExecuteQuery("SELECT * FROM tbl_dialogue_nodes;");
        DataTable dtOpts = db.ExecuteQuery("SELECT * FROM tbl_dialogue_options ORDER BY node_id ASC, option_id ASC;");
        return BuildDataset(dtEv, dtNodes, dtOpts);
    }

    public static SimEventDataset LoadFromSqliteFile(string dbPath)
    {
        var dataset = new SimEventDataset();
        if (string.IsNullOrEmpty(dbPath) || !File.Exists(dbPath))
        {
            Debug.LogWarning($"[SimEventDatasetLoader] Database tidak ditemukan di '{dbPath}'.");
            return dataset;
        }

        string connStr = $"URI=file:{dbPath};Read Only=True;";
        using (var conn = new SQLiteConnection(connStr))
        {
            conn.Open();
            DataTable dtEv = QueryToTable(conn, "SELECT * FROM tbl_events ORDER BY priority DESC, event_id ASC;");
            DataTable dtNodes = QueryToTable(conn, "SELECT * FROM tbl_dialogue_nodes;");
            DataTable dtOpts = QueryToTable(conn, "SELECT * FROM tbl_dialogue_options ORDER BY node_id ASC, option_id ASC;");
            return BuildDataset(dtEv, dtNodes, dtOpts);
        }
    }

    private static DataTable QueryToTable(SQLiteConnection conn, string sql)
    {
        var dt = new DataTable();
        using (var cmd = new SQLiteCommand(sql, conn))
        using (var reader = cmd.ExecuteReader())
        {
            dt.Load(reader);
        }
        return dt;
    }

    public static SimEventDataset BuildDataset(DataTable dtEvents, DataTable dtNodes, DataTable dtOptions)
    {
        var dataset = new SimEventDataset();

        if (dtEvents != null)
        {
            foreach (DataRow row in dtEvents.Rows)
            {
                GameEvent ge = GameEvent.FromDataRow(row);
                if (ge == null) continue;
                dataset.AddEvent(new SimEventDef
                {
                    eventId = ge.eventId,
                    eventTitle = ge.eventTitle ?? "",
                    npcId = ge.npcId,
                    minDay = ge.minDay,
                    maxDay = ge.maxDay,
                    timeBlock = ge.timeBlock ?? "Any",
                    dayType = ge.dayType ?? "Any",
                    minLang = ge.minLang,
                    minEtiq = ge.minEtiq,
                    minMh = ge.minMh,
                    maxMh = ge.maxMh,
                    minPh = ge.minPh,
                    maxPh = ge.maxPh,
                    minTheory = ge.minTheory,
                    minPractice = ge.minPractice,
                    minGuanxi = ge.minGuanxi,
                    minAffectionState = ge.minAffectionState,
                    minRumorLevel = ge.minRumorLevel,
                    prereqEventId = ge.prereqEventId,
                    reqFlagName = ge.reqFlagName,
                    reqFlagVal = ge.reqFlagVal,
                    priority = ge.priority,
                    startNodeId = ge.startNodeId,
                    failLanguageNodeId = ge.failLanguageNodeId,
                    failMianziNodeId = ge.failMianziNodeId,
                    isRepeatable = ge.isRepeatable,
                    triggerPoint = ge.triggerPoint ?? "BLOCK_START",
                    triggerParam = ge.triggerParam,
                    repeatMode = ge.repeatMode ?? "ONCE",
                    cooldownDays = ge.cooldownDays,
                    toastText = ge.toastText,
                    chainAfter = ge.chainAfter,
                    blockedByStatus = ge.blockedByStatus,
                    isNpcInitiative = ge.isNpcInitiative,
                    countsTowardCap = ge.countsTowardCap,
                    conditionExpr = ge.conditionExpr ?? "",
                    onStartAction = ge.onStartAction ?? "",
                    onCompleteAction = ge.onCompleteAction ?? "",
                    isEnabled = ge.isEnabled
                });
            }
        }

        if (dtNodes != null)
        {
            foreach (DataRow row in dtNodes.Rows)
            {
                int nodeId = row["node_id"] != DBNull.Value ? Convert.ToInt32(row["node_id"]) : 0;
                if (nodeId <= 0) continue;

                dataset.AddNode(new SimDialogueNodeDef
                {
                    nodeId = nodeId,
                    npcId = dtNodes.Columns.Contains("npc_id") && row["npc_id"] != DBNull.Value
                        ? Convert.ToInt32(row["npc_id"]) : 0,
                    speakerName = dtNodes.Columns.Contains("speaker_name") && row["speaker_name"] != DBNull.Value
                        ? row["speaker_name"].ToString() : "",
                    dialogueText = dtNodes.Columns.Contains("dialogue_text") && row["dialogue_text"] != DBNull.Value
                        ? row["dialogue_text"].ToString() : "",
                    nextDialogueId = dtNodes.Columns.Contains("next_dialogue_id") && row["next_dialogue_id"] != DBNull.Value
                        ? Convert.ToInt32(row["next_dialogue_id"]) : 0,
                    altNextNodeId = dtNodes.Columns.Contains("alt_next_node_id") && row["alt_next_node_id"] != DBNull.Value
                        ? Convert.ToInt32(row["alt_next_node_id"]) : 0,
                    hasOptions = dtNodes.Columns.Contains("has_options") && row["has_options"] != DBNull.Value
                        && Convert.ToInt32(row["has_options"]) == 1,
                    conditionExpr = dtNodes.Columns.Contains("condition_expr") && row["condition_expr"] != DBNull.Value
                        ? row["condition_expr"].ToString().Trim() : ""
                });
            }
        }

        if (dtOptions != null)
        {
            foreach (DataRow row in dtOptions.Rows)
            {
                DialogueOption opt = DialogueOption.FromDataRow(row);
                if (opt == null || opt.nodeId <= 0) continue;

                dataset.AddOption(new SimDialogueOptionDef
                {
                    optionId = opt.optionId,
                    nodeId = opt.nodeId,
                    optionText = opt.optionText ?? "",
                    nextNodeId = opt.nextNodeId,
                    minLang = opt.minLang,
                    minEtiq = opt.minEtiq,
                    failMianziNodeId = opt.failMianziNodeId,
                    failLanguageNodeId = opt.failLanguageNodeId,
                    deltaPh = opt.deltaPh,
                    deltaMh = opt.deltaMh,
                    deltaTheory = opt.deltaTheory,
                    deltaPractice = opt.deltaPractice,
                    deltaLang = opt.deltaLang,
                    deltaEtiq = opt.deltaEtiq,
                    targetNpcId = opt.targetNpcId,
                    deltaGuanxi = opt.deltaGuanxi,
                    deltaLoneliness = opt.deltaLoneliness,
                    deltaRumor = opt.deltaRumor,
                    setFlagName = opt.setFlagName,
                    setFlagVal = opt.setFlagVal,
                    responseCode = opt.responseCode ?? "",
                    conditionExpr = opt.conditionExpr ?? "",
                    actionCode = opt.actionCode ?? ""
                });
            }
        }

        dataset.SortEvents();
        return dataset;
    }
}
