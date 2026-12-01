using System;
using System.Data;

[System.Serializable]
public class DialogueOption
{
    public int optionId;
    public int nodeId;
    public string optionText;
    public int nextNodeId;

    // Prasyarat
    public int minLang, minEtiq;
    public int failMianziNodeId, failLanguageNodeId;

    // Consequence Payload
    public int deltaPh, deltaMh, deltaTheory, deltaPractice, deltaLang, deltaEtiq;
    public int? targetNpcId;
    public int deltaGuanxi, deltaLoneliness, deltaRumor;
    public string setFlagName;
    public int setFlagVal;
    public string nextDialogueCode;
    public string responseCode; // Q11: DECLINE_SOFT_PROMISE | DECLINE_BLUNT | DECLINE_PUBLIC_YES | DECLINE_SILENT
    public string conditionExpr; // Ekspresi kondisi deklaratif (mis. "CE >= 15", "FLAG:d6_foto_yangmei")
    public string actionCode;    // Aksi khusus opsi (mis. "FULFILL_PROMISE:104")

    public static DialogueOption FromDataRow(DataRow row)
    {
        if (row == null) return null;

        var opt = new DialogueOption();
        opt.optionId = Convert.ToInt32(row["option_id"]);

        if (row.Table.Columns.Contains("node_id") && row["node_id"] != DBNull.Value)
        {
            int.TryParse(row["node_id"].ToString(), out opt.nodeId);
        }
        else if (row.Table.Columns.Contains("dialogue_id") && row["dialogue_id"] != DBNull.Value)
        {
            int.TryParse(row["dialogue_id"].ToString(), out opt.nodeId);
        }
        else
        {
            opt.nodeId = 0;
        }

        opt.optionText = row["option_text"] != DBNull.Value ? row["option_text"].ToString() : "";

        if (row.Table.Columns.Contains("next_node_id") && row["next_node_id"] != DBNull.Value)
        {
            string val = row["next_node_id"].ToString();
            if (int.TryParse(val, out int nId)) opt.nextNodeId = nId;
            else opt.nextDialogueCode = val;
        }
        else if (row.Table.Columns.Contains("next_dialogue_id") && row["next_dialogue_id"] != DBNull.Value)
        {
            string val = row["next_dialogue_id"].ToString();
            if (int.TryParse(val, out int dId)) opt.nextNodeId = dId;
            else opt.nextDialogueCode = val;
        }
        else
        {
            opt.nextNodeId = 0;
        }

        // Prasyarat
        opt.minLang = row.Table.Columns.Contains("min_lang") && row["min_lang"] != DBNull.Value ? Convert.ToInt32(row["min_lang"]) : 0;
        opt.minEtiq = row.Table.Columns.Contains("min_etiq") && row["min_etiq"] != DBNull.Value ? Convert.ToInt32(row["min_etiq"]) : 0;
        opt.failMianziNodeId = row.Table.Columns.Contains("fail_mianzi_node_id") && row["fail_mianzi_node_id"] != DBNull.Value ? Convert.ToInt32(row["fail_mianzi_node_id"]) : 0;
        opt.failLanguageNodeId = row.Table.Columns.Contains("fail_language_node_id") && row["fail_language_node_id"] != DBNull.Value ? Convert.ToInt32(row["fail_language_node_id"]) : 0;

        // Consequence Payload: hanya kolom delta_*. Kolom lama effect_* / stat_cost_* / stat_gain_*
        // dilipat ke delta_* lalu dibuang oleh DatabaseManager.CleanupLegacySchemaColumns (Fase B).
        opt.deltaPh = ReadInt(row, "delta_ph");
        opt.deltaMh = ReadInt(row, "delta_mh");
        opt.deltaTheory = ReadInt(row, "delta_theory");
        opt.deltaPractice = ReadInt(row, "delta_practice");
        opt.deltaLang = ReadInt(row, "delta_lang");
        opt.deltaEtiq = ReadInt(row, "delta_etiq");
        int targetNpc = ReadInt(row, "target_npc_id");
        opt.targetNpcId = targetNpc > 0 ? targetNpc : (int?)null;
        opt.deltaGuanxi = ReadInt(row, "delta_guanxi");
        opt.deltaLoneliness = ReadInt(row, "delta_loneliness");
        opt.deltaRumor = ReadInt(row, "delta_rumor");

        if (row.Table.Columns.Contains("set_flag_name") && row["set_flag_name"] != DBNull.Value && !string.IsNullOrEmpty(row["set_flag_name"].ToString()))
            opt.setFlagName = row["set_flag_name"].ToString();
        else if (row.Table.Columns.Contains("set_flag_key") && row["set_flag_key"] != DBNull.Value && !string.IsNullOrEmpty(row["set_flag_key"].ToString()))
            opt.setFlagName = row["set_flag_key"].ToString();
        else
            opt.setFlagName = null;

        if (row.Table.Columns.Contains("set_flag_val") && row["set_flag_val"] != DBNull.Value)
            opt.setFlagVal = Convert.ToInt32(row["set_flag_val"]);
        else if (row.Table.Columns.Contains("set_flag_value") && row["set_flag_value"] != DBNull.Value)
            opt.setFlagVal = Convert.ToInt32(row["set_flag_value"]);
        else
            opt.setFlagVal = 1;

        if (row.Table.Columns.Contains("response_code") && row["response_code"] != DBNull.Value && !string.IsNullOrEmpty(row["response_code"].ToString()))
            opt.responseCode = row["response_code"].ToString().Trim();
        else
            opt.responseCode = null;

        if (row.Table.Columns.Contains("condition_expr") && row["condition_expr"] != DBNull.Value && !string.IsNullOrEmpty(row["condition_expr"].ToString()))
            opt.conditionExpr = row["condition_expr"].ToString().Trim();
        else
            opt.conditionExpr = null;

        if (row.Table.Columns.Contains("action_code") && row["action_code"] != DBNull.Value && !string.IsNullOrEmpty(row["action_code"].ToString()))
            opt.actionCode = row["action_code"].ToString().Trim();
        else
            opt.actionCode = null;

        return opt;
    }

    private static int ReadInt(DataRow row, string col) =>
        row.Table.Columns.Contains(col) && row[col] != DBNull.Value ? Convert.ToInt32(row[col]) : 0;
}
