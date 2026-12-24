using System;
using System.Data;
using UnityEngine;
using Tokimemo.Simulation;

[System.Serializable]
public class GameEvent
{
    public int eventId;
    public string eventTitle;
    public int? npcId;
    
    public int minDay, maxDay;
    public string timeBlock;
    public string dayType;
    
    public int minLang, minEtiq;
    public int minMh, minPh;
    public int maxMh = 100; // default "terbuka" agar object initializer yang tidak mengisinya tetap lolos
    public int maxPh = 100; // default "terbuka" agar object initializer yang tidak mengisinya tetap lolos
    public int minTheory, minPractice;
    
    public int minGuanxi, minAffectionState;
    public int minRumorLevel;
    
    public int? prereqEventId;
    public string reqFlagName;
    public int reqFlagVal;
    
    public int priority;
    public int startNodeId;
    public int failLanguageNodeId;
    public int failMianziNodeId;
    public bool isRepeatable;
    public bool isCompleted;

    // Kolom sistem event terkondisi (Fase 7a/7b) dengan default kompatibel tes lama
    public string triggerPoint = "BLOCK_START";
    public string triggerParam = null;
    public string repeatMode = "ONCE";
    public int cooldownDays = 0;
    public string toastText = null;
    public int? chainAfter = null;
    public string blockedByStatus = null;
    public bool isNpcInitiative = false;
    public bool countsTowardCap = true; // false = minor event: tidak memakan jatah event_max_per_trigger
    public string conditionExpr = "";
    public string onStartAction = "";
    public string onCompleteAction = "";
    public bool isEnabled = true;

    public EventTriggerPoint GetTriggerPoint() => EventTriggerMatcher.ParseTriggerPoint(triggerPoint);
    public EventRepeatMode GetEffectiveRepeatMode() => EventTriggerMatcher.ParseRepeatMode(repeatMode, isRepeatable);

    // Alias properti untuk menjaga kompatibilitas ke belakang
    public string eventName => eventTitle;

    // Judul untuk pemain: tanpa kode katalog ("fb_ST-EA1: ... (Terlewat)", "EV-01a ...", "... (Q11)", "Minor: ...").
    // eventTitle sendiri tetap utuh karena dipakai log dan SocialRules.IsEventLockedByRumor.
    public string displayTitle => System.Text.RegularExpressions.Regex.Replace(eventTitle ?? "",
        @"^(fb_)?((EV|ST)-\w+:?\s+|(Minor|Status Onset|Penanda Kalender|Pintu Arc):\s*)|\s*\((UR-\d+|[QR]\d+|Terlewat)\)$", "");
    public int dialogueNodeId => startNodeId;
    public string eventCode => $"EVT_{eventId}";

    public static GameEvent FromDataRow(DataRow row)
    {
        if (row == null) return null;

        GameEvent evt = new GameEvent();
        evt.eventId = Convert.ToInt32(row["event_id"]);
        
        // Kolom ganda lama (event_name, day_trigger, day_end, time_slot, is_workday, required_*,
        // start_dialogue_id) dilipat & dibuang oleh DatabaseManager.CleanupLegacySchemaColumns (Fase B).
        evt.eventTitle = row.Table.Columns.Contains("event_title") && row["event_title"] != DBNull.Value ? row["event_title"].ToString() : "";
        
        if (row.Table.Columns.Contains("npc_id") && row["npc_id"] != DBNull.Value && Convert.ToInt32(row["npc_id"]) > 0)
            evt.npcId = Convert.ToInt32(row["npc_id"]);
        else
            evt.npcId = null;

        evt.minDay = row.Table.Columns.Contains("min_day") && row["min_day"] != DBNull.Value ? Convert.ToInt32(row["min_day"]) : 1;
        evt.maxDay = row.Table.Columns.Contains("max_day") && row["max_day"] != DBNull.Value ? Convert.ToInt32(row["max_day"]) : 60;
        evt.timeBlock = row.Table.Columns.Contains("time_block") && row["time_block"] != DBNull.Value ? row["time_block"].ToString() : "Any";
        evt.dayType = row.Table.Columns.Contains("day_type") && row["day_type"] != DBNull.Value ? row["day_type"].ToString() : "Any";
        evt.minLang = row.Table.Columns.Contains("min_lang") && row["min_lang"] != DBNull.Value ? Convert.ToInt32(row["min_lang"]) : 0;
        evt.minEtiq = row.Table.Columns.Contains("min_etiq") && row["min_etiq"] != DBNull.Value ? Convert.ToInt32(row["min_etiq"]) : 0;

        evt.minMh = row.Table.Columns.Contains("min_mh") && row["min_mh"] != DBNull.Value ? Convert.ToInt32(row["min_mh"]) : 0;
        evt.maxMh = row.Table.Columns.Contains("max_mh") && row["max_mh"] != DBNull.Value ? Convert.ToInt32(row["max_mh"]) : 100;
        evt.minPh = row.Table.Columns.Contains("min_ph") && row["min_ph"] != DBNull.Value ? Convert.ToInt32(row["min_ph"]) : 0;
        evt.maxPh = row.Table.Columns.Contains("max_ph") && row["max_ph"] != DBNull.Value ? Convert.ToInt32(row["max_ph"]) : 100;
        evt.minTheory = row.Table.Columns.Contains("min_theory") && row["min_theory"] != DBNull.Value ? Convert.ToInt32(row["min_theory"]) : 0;
        evt.minPractice = row.Table.Columns.Contains("min_practice") && row["min_practice"] != DBNull.Value ? Convert.ToInt32(row["min_practice"]) : 0;

        evt.minGuanxi = row.Table.Columns.Contains("min_guanxi") && row["min_guanxi"] != DBNull.Value ? Convert.ToInt32(row["min_guanxi"]) : 0;
        evt.minAffectionState = row.Table.Columns.Contains("min_affection_state") && row["min_affection_state"] != DBNull.Value ? Convert.ToInt32(row["min_affection_state"]) : 0;
        evt.minRumorLevel = row.Table.Columns.Contains("min_rumor_level") && row["min_rumor_level"] != DBNull.Value ? Convert.ToInt32(row["min_rumor_level"]) : 0;

        if (row.Table.Columns.Contains("prereq_event_id") && row["prereq_event_id"] != DBNull.Value && Convert.ToInt32(row["prereq_event_id"]) > 0)
            evt.prereqEventId = Convert.ToInt32(row["prereq_event_id"]);
        else
            evt.prereqEventId = null;

        evt.reqFlagName = row.Table.Columns.Contains("req_flag_name") && row["req_flag_name"] != DBNull.Value && !string.IsNullOrEmpty(row["req_flag_name"].ToString())
            ? row["req_flag_name"].ToString()
            : null;
        evt.reqFlagVal = row.Table.Columns.Contains("req_flag_val") && row["req_flag_val"] != DBNull.Value ? Convert.ToInt32(row["req_flag_val"]) : 1;

        evt.priority = row.Table.Columns.Contains("priority") && row["priority"] != DBNull.Value ? Convert.ToInt32(row["priority"]) : 10;
        evt.startNodeId = row.Table.Columns.Contains("start_node_id") && row["start_node_id"] != DBNull.Value ? Convert.ToInt32(row["start_node_id"]) : 0;

        // Fail node IDs
        evt.failLanguageNodeId = row.Table.Columns.Contains("fail_language_node_id") && row["fail_language_node_id"] != DBNull.Value ? Convert.ToInt32(row["fail_language_node_id"]) : 0;
        evt.failMianziNodeId = row.Table.Columns.Contains("fail_mianzi_node_id") && row["fail_mianzi_node_id"] != DBNull.Value ? Convert.ToInt32(row["fail_mianzi_node_id"]) : 0;

        evt.isRepeatable = row.Table.Columns.Contains("is_repeatable") && row["is_repeatable"] != DBNull.Value && Convert.ToInt32(row["is_repeatable"]) == 1;
        evt.isCompleted = row.Table.Columns.Contains("is_completed") && row["is_completed"] != DBNull.Value && Convert.ToInt32(row["is_completed"]) == 1;

        // Kolom Fase 7a/7b (pembacaan aman untuk tabel lama maupun baru)
        evt.triggerPoint = row.Table.Columns.Contains("trigger_point") && row["trigger_point"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["trigger_point"].ToString())
            ? row["trigger_point"].ToString().Trim()
            : "BLOCK_START";
        evt.triggerParam = row.Table.Columns.Contains("trigger_param") && row["trigger_param"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["trigger_param"].ToString())
            ? row["trigger_param"].ToString().Trim()
            : null;
        evt.repeatMode = row.Table.Columns.Contains("repeat_mode") && row["repeat_mode"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["repeat_mode"].ToString())
            ? row["repeat_mode"].ToString().Trim()
            : (evt.isRepeatable ? "ONCE_PER_DAY" : "ONCE");
        evt.cooldownDays = row.Table.Columns.Contains("cooldown_days") && row["cooldown_days"] != DBNull.Value
            ? Convert.ToInt32(row["cooldown_days"])
            : 0;
        evt.toastText = row.Table.Columns.Contains("toast_text") && row["toast_text"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["toast_text"].ToString())
            ? row["toast_text"].ToString()
            : null;
        evt.chainAfter = row.Table.Columns.Contains("chain_after") && row["chain_after"] != DBNull.Value && Convert.ToInt32(row["chain_after"]) > 0
            ? (int?)Convert.ToInt32(row["chain_after"])
            : null;
        evt.blockedByStatus = row.Table.Columns.Contains("blocked_by_status") && row["blocked_by_status"] != DBNull.Value && !string.IsNullOrWhiteSpace(row["blocked_by_status"].ToString())
            ? row["blocked_by_status"].ToString().Trim()
            : null;
        evt.isNpcInitiative = row.Table.Columns.Contains("is_npc_initiative") && row["is_npc_initiative"] != DBNull.Value && Convert.ToInt32(row["is_npc_initiative"]) == 1;
        evt.countsTowardCap = !(row.Table.Columns.Contains("counts_toward_cap") && row["counts_toward_cap"] != DBNull.Value && Convert.ToInt32(row["counts_toward_cap"]) == 0);
        evt.conditionExpr = row.Table.Columns.Contains("condition_expr") && row["condition_expr"] != DBNull.Value
            ? row["condition_expr"].ToString().Trim()
            : "";
        evt.onStartAction = row.Table.Columns.Contains("on_start_action") && row["on_start_action"] != DBNull.Value
            ? row["on_start_action"].ToString().Trim()
            : "";
        evt.onCompleteAction = row.Table.Columns.Contains("on_complete_action") && row["on_complete_action"] != DBNull.Value
            ? row["on_complete_action"].ToString().Trim()
            : "";
        evt.isEnabled = !row.Table.Columns.Contains("is_enabled") || row["is_enabled"] == DBNull.Value || Convert.ToInt32(row["is_enabled"]) == 1;

        return evt;
    }
}
