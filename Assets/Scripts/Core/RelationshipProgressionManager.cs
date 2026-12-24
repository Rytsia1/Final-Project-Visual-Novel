using System;
using System.Data;
using System.Collections.Generic;
using UnityEngine;

public class RelationshipProgressionManager : MonoBehaviour
{
    private static RelationshipProgressionManager _instance;
    public static RelationshipProgressionManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<RelationshipProgressionManager>();
                if (_instance == null)
                {
                    GameObject core = GameObject.Find("GAME_CORE") ?? GameObject.Find("[GAME_CORE]");
                    if (core != null)
                    {
                        _instance = core.AddComponent<RelationshipProgressionManager>();
                    }
                    else
                    {
                        GameObject go = new GameObject("[RelationshipProgressionManager]");
                        _instance = go.AddComponent<RelationshipProgressionManager>();
                    }
                }
            }
            return _instance;
        }
        private set => _instance = value;
    }

    public event Action<int, string> OnMilestoneUnlocked;
    public event Action<int> OnMilestoneCompleted;
    public event Action<string, string> OnEndingReached;

    public const string FlagUasPassed = "uas_passed";
    public const string FlagEndingProvisional = "ending_provisional"; // 1 = E1, 2 = E2, 3 = E3
    public const string FlagEndingFinal = "ending_final";

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this; // tanpa DontDestroyOnLoad: lihat GameManager.Awake
        }
        else if (_instance != this)
        {
            Destroy(this);
        }
    }

    // =========================================================================
    // 1. PENGECEKAN & PEMBUKAAN MILESTONE EVENT
    // =========================================================================
    /// <summary>
    /// Dipanggil setiap kali Affection State atau Guanxi berubah.
    /// Membuka event cerita khusus jika prasyarat Affection State terpenuhi.
    /// </summary>
    public void CheckMilestoneUnlocks(int npcId, int currentAffectionState)
    {
        if (DatabaseManager.Instance == null) return;

        try
        {
            string query = $"SELECT event_id, event_title, req_affection_state FROM tbl_character_events " +
                           $"WHERE npc_id = {npcId} AND req_affection_state <= {currentAffectionState} AND is_unlocked = 0 AND is_enabled = 1;";
            DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    int eventId = Convert.ToInt32(row["event_id"]);
                    string eventTitle = row["event_title"].ToString();

                    // Buka event di basis data
                    string updateQ = $"UPDATE tbl_character_events SET is_unlocked = 1 WHERE event_id = {eventId};";
                    DatabaseManager.Instance.ExecuteNonQuery(updateQ);

                    Debug.Log($"<color=gold>[MILESTONE UNLOCKED]</color> Event '{eventTitle}' (NPC ID: {npcId}) telah terbuka!");

                    if (HUDController.Instance != null)
                    {
                        HUDController.Instance.ShowToastNotification($"[EVENT BARU] {eventTitle} Terbuka!");
                    }

                    if (TelemetryLogger.Instance != null)
                    {
                        TelemetryLogger.Instance.RecordCriticalEvent("MILESTONE_UNLOCKED", $"Event '{eventTitle}' (ID {eventId}) terbuka untuk NPC {npcId}");
                    }

                    OnMilestoneUnlocked?.Invoke(npcId, eventTitle);
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[RelationshipProgressionManager] Gagal memeriksa unlock milestone: {ex.Message}");
        }
    }

    /// <summary>
    /// Memeriksa apakah NPC memiliki milestone event yang sudah terbuka tapi belum diselesaikan.
    /// </summary>
    public bool HasPendingMilestoneEvent(int npcId, out int eventId, out string eventTitle, out int startNodeId)
    {
        eventId = 0;
        eventTitle = "";
        startNodeId = 0;

        if (DatabaseManager.Instance == null) return false;

        try
        {
            string query = $"SELECT event_id, event_title, start_node_id FROM tbl_character_events " +
                           $"WHERE npc_id = {npcId} AND is_unlocked = 1 AND is_completed = 0 AND is_enabled = 1 " +
                           $"ORDER BY req_affection_state ASC LIMIT 1;";
            DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);

            if (dt != null && dt.Rows.Count > 0)
            {
                eventId = Convert.ToInt32(dt.Rows[0]["event_id"]);
                eventTitle = dt.Rows[0]["event_title"].ToString();
                startNodeId = Convert.ToInt32(dt.Rows[0]["start_node_id"]);
                return true;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[RelationshipProgressionManager] Gagal cek pending milestone event: {ex.Message}");
        }

        return false;
    }

    /// <summary>
    /// Memulai milestone event jika tersedia untuk NPC tertentu.
    /// </summary>
    public bool TryStartPendingMilestoneEvent(int npcId)
    {
        // Q13: Bila NPC berada di ambang berhenti mengajak (loneliness >= 40), tunda inisiatif milestone otomatis
        if (SocialManager.Instance != null && SocialManager.Instance.StopsInviting(npcId))
        {
            Debug.Log($"<color=yellow>[Q13 Isolasi]</color> NPC {npcId} sedang menjaga jarak (loneliness >= ambang berhenti mengajak).");
            return false;
        }

        if (HasPendingMilestoneEvent(npcId, out int eventId, out string title, out int startNodeId))
        {
            Debug.Log($"<color=gold>[MILESTONE STORY]</color> Memulai event '{title}' (Node: {startNodeId}) untuk NPC {npcId}");

            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.StartDialogue(startNodeId, () =>
                {
                    MarkMilestoneCompleted(eventId);

                    // Tandai bahwa Devano berinteraksi hari ini agar tidak terjadi decay
                    if (SocialManager.Instance != null && SocialManager.Instance.relations != null)
                    {
                        var rel = SocialManager.Instance.relations.Find(x => x.npcId == npcId);
                        if (rel != null) rel.interactedToday = true;
                    }
                });
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Menandai event milestone tertentu telah selesai di basis data SQLite.
    /// </summary>
    public void MarkMilestoneCompleted(int eventId)
    {
        if (DatabaseManager.Instance == null) return;

        try
        {
            string query = $"SELECT event_title, npc_id FROM tbl_character_events WHERE event_id = {eventId};";
            DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);
            string title = "Milestone Event";

            if (dt != null && dt.Rows.Count > 0)
            {
                title = dt.Rows[0]["event_title"].ToString();
            }

            string updateQ = $"UPDATE tbl_character_events SET is_completed = 1 WHERE event_id = {eventId};";
            DatabaseManager.Instance.ExecuteNonQuery(updateQ);

            Debug.Log($"<color=green>[MILESTONE COMPLETED]</color> Event '{title}' (ID: {eventId}) berhasil diselesaikan.");

            if (HUDController.Instance != null)
            {
                HUDController.Instance.ShowToastNotification($"[EVENT SELESAI] {title}");
            }

            if (TelemetryLogger.Instance != null)
            {
                TelemetryLogger.Instance.RecordCriticalEvent("MILESTONE_COMPLETED", $"Event '{title}' (ID {eventId}) diselesaikan.");
            }

            OnMilestoneCompleted?.Invoke(eventId);
        }
        catch (Exception ex)
        {
            Debug.LogError($"[RelationshipProgressionManager] Gagal menyelesaikan milestone event: {ex.Message}");
        }
    }

    // =========================================================================
    // 2. CASUAL DIALOGUE POOL (IDLE / FREE TIME CHAT)
    // =========================================================================
    /// <summary>
    /// Memilih indeks baris dialog kasual secara deterministik: (currentDay + npcId) mod rowCount (07_EVENT.md bagian 7).
    /// </summary>
    public static int SelectDeterministicCasualIndex(int currentDay, int npcId, int rowCount)
    {
        if (rowCount <= 0) return 0;
        int mod = (currentDay + npcId) % rowCount;
        return mod < 0 ? mod + rowCount : mod;
    }

    /// <summary>
    /// Menarik node dialog kasual/santai yang sesuai dengan affection_state saat ini
    /// serta memprioritaskan callback konsekuensial berbasis Story Flag jika tersedia.
    /// </summary>
    public int GetCasualDialogueNode(int npcId, int currentAffectionState)
    {
        if (DatabaseManager.Instance == null) return GetFallbackNode(npcId);

        try
        {
            // 1. Prioritas Tertinggi: Kueri Consequential Callback berbasis Story Flag (Priority >= 20)
            string callbackQuery = $"SELECT node_id, priority FROM tbl_dialogue_nodes " +
                                   $"WHERE npc_id = {npcId} AND req_affection_state <= {currentAffectionState} " +
                                   $"AND req_flag_name IS NOT NULL " +
                                   $"AND req_flag_name IN (" +
                                   $"    SELECT flag_name FROM tbl_story_flags WHERE flag_value = tbl_dialogue_nodes.req_flag_val" +
                                   $") " +
                                   $"ORDER BY priority DESC, req_affection_state DESC, node_id ASC LIMIT 1;";
            DataTable dtCallback = DatabaseManager.Instance.ExecuteQuery(callbackQuery);

            if (dtCallback != null && dtCallback.Rows.Count > 0)
            {
                int callbackNodeId = Convert.ToInt32(dtCallback.Rows[0]["node_id"]);
                Debug.Log($"<color=cyan>[CONSEQUENTIAL CALLBACK]</color> Memilih node dialog callback: {callbackNodeId} (NPC {npcId}) berbasis Story Flag.");
                return callbackNodeId;
            }

            // 2. Dialog Kasual Normal (Sesuai affection_state saat ini tanpa syarat flag, terurut node_id ASC)
            string query = $"SELECT node_id FROM tbl_dialogue_nodes " +
                           $"WHERE npc_id = {npcId} AND req_affection_state = {currentAffectionState} " +
                           $"AND req_flag_name IS NULL " +
                           $"AND node_id BETWEEN 1100 AND 1999 " +
                           $"ORDER BY node_id ASC;";
            DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);

            if (dt != null && dt.Rows.Count > 0)
            {
                int currentDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
                int deterministicIndex = SelectDeterministicCasualIndex(currentDay, npcId, dt.Rows.Count);
                return Convert.ToInt32(dt.Rows[deterministicIndex]["node_id"]);
            }

            // 3. Fallback ke affection state yang lebih rendah jika belum ada dialog khusus
            for (int s = currentAffectionState - 1; s >= 0; s--)
            {
                string fallbackQ = $"SELECT node_id FROM tbl_dialogue_nodes " +
                                   $"WHERE npc_id = {npcId} AND req_affection_state = {s} " +
                                   $"AND req_flag_name IS NULL " +
                                   $"AND node_id BETWEEN 1100 AND 1999 " +
                                   $"ORDER BY node_id ASC;";
                DataTable dtFallback = DatabaseManager.Instance.ExecuteQuery(fallbackQ);
                if (dtFallback != null && dtFallback.Rows.Count > 0)
                {
                    int currentDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
                    int idx = SelectDeterministicCasualIndex(currentDay, npcId, dtFallback.Rows.Count);
                    return Convert.ToInt32(dtFallback.Rows[idx]["node_id"]);
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[RelationshipProgressionManager] Gagal mengambil casual dialogue node: {ex.Message}");
        }

        return GetFallbackNode(npcId);
    }

    private int GetFallbackNode(int npcId)
    {
        switch (npcId)
        {
            case 101: return 1100;
            case 102: return 1200;
            case 103: return 1300;
            case 104: return 1400;
            default:  return 1001;
        }
    }

    /// <summary>
    /// Memulai interaksi dengan NPC di waktu luang:
    /// Jika ada milestone event yang belum selesai -> jalankan milestone event.
    /// Jika tidak ada -> jalankan dialog obrolan santai sesuai tingkat kedekatan.
    /// </summary>
    public void StartCasualInteraction(int npcId)
    {
        if (TryStartPendingMilestoneEvent(npcId))
        {
            return;
        }

        int state = 0;
        if (SocialManager.Instance != null && SocialManager.Instance.relations != null)
        {
            var rel = SocialManager.Instance.relations.Find(x => x.npcId == npcId);
            if (rel != null)
            {
                state = rel.affectionState;
                rel.interactedToday = true;
            }
        }

        int node = GetCasualDialogueNode(npcId, state);
        if (DialogueManager.Instance != null)
        {
            DialogueManager.Instance.StartDialogue(node);
        }
    }

    // =========================================================================
    // 3. ENDING TABEL 3.11 (E1 / E2 / E3) + EPILOG PER NPC (OPSI A)
    //    Dihitung di awal ST-MS5 (Hari 58), hasil final ditetapkan di Hari 60.
    // =========================================================================

    private static int EndingIndex(string code) =>
        code == Tokimemo.Simulation.EndingRules.E1 ? 1 : (code == Tokimemo.Simulation.EndingRules.E2 ? 2 : 3);

    private static Tokimemo.Simulation.BalanceConfig Cfg =>
        ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config : Tokimemo.Simulation.BalanceConfig.CreateDefaults();

    /// <summary>Mengumpulkan G, J, R, dan status lulus UAS dari state runtime.</summary>
    public Tokimemo.Simulation.EndingInputs BuildEndingInputs()
    {
        var cfg = Cfg;
        var x = new Tokimemo.Simulation.EndingInputs();

        if (SocialManager.Instance != null)
        {
            foreach (var rel in SocialManager.Instance.relations)
            {
                if (rel.affectionState >= 0 && rel.guanxiScore >= cfg.EndingGMinGuanxi) x.g++;
            }
            x.r = SocialManager.Instance.globalRumorLevel;
        }
        if (PromiseManager.Instance != null)
        {
            x.j = Tokimemo.Simulation.EndingRules.PromiseBalance(PromiseManager.Instance.promises);
        }

        if (FlagManager.Instance != null && FlagManager.Instance.GetAllFlags().ContainsKey(FlagUasPassed))
        {
            x.uasPassed = FlagManager.Instance.HasFlag(FlagUasPassed, 1);
        }
        else if (PlayerStats.Instance != null)
        {
            x.uasPassed = Tokimemo.Simulation.EndingRules.IsUasPassed(PlayerStats.Instance.academicTheoretical, PlayerStats.Instance.academicPractical, cfg);
        }
        x.rumorExploded = FlagManager.Instance != null && FlagManager.Instance.HasFlag(SocialManager.FlagRumorExploded, 1);
        return x;
    }

    /// <summary>Awal Hari 58 (ST-MS5): tetapkan hasil UAS (AK-06 akhir) dan ending sementara.</summary>
    public string EvaluateUasAndProvisionalEndingAtDay58()
    {
        var cfg = Cfg;
        if (PlayerStats.Instance != null && FlagManager.Instance != null)
        {
            bool uas = Tokimemo.Simulation.EndingRules.IsUasPassed(PlayerStats.Instance.academicTheoretical, PlayerStats.Instance.academicPractical, cfg);
            FlagManager.Instance.SetFlag(FlagUasPassed, uas ? 1 : 0, $"UAS (AK-06 akhir) Hari 58: AT >= {cfg.PassTheory} && AP >= {cfg.PassPractice}");
        }

        var x = BuildEndingInputs();
        string code = Tokimemo.Simulation.EndingRules.Select(x, cfg);
        if (FlagManager.Instance != null)
        {
            FlagManager.Instance.SetFlag(FlagEndingProvisional, EndingIndex(code), "Ending sementara Tabel 3.11 (awal ST-MS5)");
        }
        Debug.Log($"<color=gold>[ENDING SEMENTARA H58]</color> {code} | G={x.g} J={x.j} R={x.r} MELEDAK={(x.rumorExploded ? "YA" : "TIDAK")} UAS={(x.uasPassed ? "LULUS" : "GAGAL")}");
        return code;
    }

    /// <summary>Hari 60 (Pagi): tetapkan ending final, lalu putar epilog per NPC sesuai status arc.</summary>
    public string EvaluateEndingAtDay60()
    {
        var cfg = Cfg;
        var x = BuildEndingInputs();
        string code = Tokimemo.Simulation.EndingRules.Select(x, cfg);

        string title = code;
        int startNodeId = 0;
        DataTable dtEnding = DatabaseManager.Instance != null
            ? DatabaseManager.Instance.ExecuteQuery($"SELECT ending_title, start_node_id FROM tbl_endings WHERE ending_code = '{code}';")
            : null;
        if (dtEnding != null && dtEnding.Rows.Count > 0)
        {
            title = dtEnding.Rows[0]["ending_title"].ToString();
            startNodeId = Convert.ToInt32(dtEnding.Rows[0]["start_node_id"]);
        }

        var epilogNodes = new List<int>();
        foreach (int npcId in Tokimemo.Simulation.EndingRules.ArcBeatFlags.Keys)
        {
            string status = Tokimemo.Simulation.EndingRules.ArcStatus(npcId,
                flag => FlagManager.Instance != null && FlagManager.Instance.HasFlag(flag, 1));
            DataTable dtEp = DatabaseManager.Instance != null
                ? DatabaseManager.Instance.ExecuteQuery($"SELECT start_node_id FROM tbl_epilogues WHERE npc_id = {npcId} AND arc_status = '{status}';")
                : null;
            if (dtEp != null && dtEp.Rows.Count > 0) epilogNodes.Add(Convert.ToInt32(dtEp.Rows[0]["start_node_id"]));
            Debug.Log($"[EPILOG] NPC {npcId}: {status}");
        }

        if (FlagManager.Instance != null)
        {
            FlagManager.Instance.SetFlag(FlagEndingFinal, EndingIndex(code), "Ending final Tabel 3.11 (Hari 60)");
        }

        Debug.Log($"<color=gold>[ENDING FINAL H60]</color> {code} ({title}) | G={x.g} J={x.j} R={x.r} MELEDAK={(x.rumorExploded ? "YA" : "TIDAK")} UAS={(x.uasPassed ? "LULUS" : "GAGAL")}");

        if (HUDController.Instance != null)
        {
            HUDController.Instance.ShowToastNotification($"[HARI 60 - TAMAT] {title}");
        }
        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.RecordCriticalEvent("ENDING_REACHED",
                $"Pemain mencapai ending '{code}' ({title}); G={x.g}, J={x.j}, R={x.r}, MELEDAK={(x.rumorExploded ? 1 : 0)}, UAS={(x.uasPassed ? 1 : 0)}");
        }

        OnEndingReached?.Invoke(code, title);

        if (DialogueManager.Instance != null && startNodeId > 0)
        {
            DialogueManager.Instance.StartDialogue(startNodeId, () => PlayEpilogChain(epilogNodes, 0));
        }

        return code;
    }

    private void PlayEpilogChain(List<int> nodes, int index)
    {
        if (DialogueManager.Instance == null || index >= nodes.Count) return;
        DialogueManager.Instance.StartDialogue(nodes[index], () => PlayEpilogChain(nodes, index + 1));
    }
}
