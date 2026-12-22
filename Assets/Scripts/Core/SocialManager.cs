using System;
using System.Data;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class NPCRelationData
{
    public int npcId;
    public string npcName;
    public int baseDecayRate;
    public int guanxiScore;
    public int lonelinessMeter;
    public int rumorContribution;
    public int daysSinceLastInteract;
    public bool interactedToday;      // tatap muka hari ini
    public int indirectContactToday;  // Tokimemo.Simulation.IndirectContact.*
    public int affectionState; // 0: Cold, 1: Neutral, 2: Friendly, 3: Tokimeki
}

public class SocialManager : MonoBehaviour
{
    private static SocialManager _instance;
    public static SocialManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<SocialManager>();
            }
            return _instance;
        }
        private set { _instance = value; }
    }

    [Header("Identitas Sesi")]
    public int playerId = 1;

    [Header("Status Rumor Global")]
    public int globalRumorLevel = 0; // 0: Aman, 1: Bisik-bisik, 2: Menyebar, 3: Ledakan

    // Disimpan lewat FlagManager (tbl_story_flags) sehingga ikut slot save
    public const string FlagRumorExploded = "rumor_exploded";
    public const string FlagRumorSocialLockUntil = "rumor_social_lock_until";

    [Header("Cache Relasi NPC (Runtime)")]
    public List<NPCRelationData> relations = new List<NPCRelationData>();

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            Destroy(this);
        }
    }

    void Start()
    {
        // Dikosongkan: relasi & rumor dimuat eksplisit oleh GameManager.Start() sebelum MulaiHari(),
        // karena urutan Start() antar komponen tidak dijamin (pola yang sama dengan PlayerStats).
    }

    // Membuat seluruh data relasi NPC dan nilai dasar decay dari SQLite
    public void MuatRelasiDariDatabase()
    {
        relations.Clear();

        string query = "SELECT r.*, n.npc_name, n.base_decay_rate " +
                       "FROM tbl_npc_relations r " +
                       "JOIN tbl_npc_list n ON r.npc_id = n.npc_id " +
                       $"WHERE r.player_id = {playerId};";

        DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);

        if (dt != null && dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                int aff = 0;
                if (row.Table.Columns.Contains("affection_state") && row["affection_state"] != DBNull.Value)
                {
                    aff = Convert.ToInt32(row["affection_state"]);
                }

                bool interactedToday = false;
                if (row.Table.Columns.Contains("interacted_today") && row["interacted_today"] != DBNull.Value)
                {
                    interactedToday = Convert.ToInt32(row["interacted_today"]) == 1;
                }

                NPCRelationData data = new NPCRelationData
                {
                    npcId = Convert.ToInt32(row["npc_id"]),
                    npcName = row["npc_name"].ToString(),
                    baseDecayRate = Convert.ToInt32(row["base_decay_rate"]),
                    guanxiScore = Convert.ToInt32(row["guanxi_score"]),
                    lonelinessMeter = Convert.ToInt32(row["loneliness_meter"]),
                    rumorContribution = Convert.ToInt32(row["rumor_contribution"]),
                    daysSinceLastInteract = Convert.ToInt32(row["days_since_last_interaction"]),
                    interactedToday = interactedToday,
                    indirectContactToday = row.Table.Columns.Contains("indirect_contact_today") && row["indirect_contact_today"] != DBNull.Value
                        ? Convert.ToInt32(row["indirect_contact_today"]) : 0,
                    affectionState = aff
                };
                relations.Add(data);
            }
            Debug.Log($"<color=cyan>[SocialManager]</color> Berhasil memuat {relations.Count} data relasi NPC.");
        }
    }

    // Memuat status rumor global dari tbl_player_profile ke memori runtime.
    // Tanpa ini, globalRumorLevel selalu kembali ke 0 setiap kali scene dimuat ulang,
    // meskipun tbl_player_profile.global_rumor_level menyimpan nilai lain.
    public void LoadGlobalRumorFromDatabase()
    {
        string query = $"SELECT global_rumor_level FROM tbl_player_profile WHERE player_id = {playerId};";
        DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);

        if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["global_rumor_level"] != DBNull.Value)
        {
            globalRumorLevel = Convert.ToInt32(dt.Rows[0]["global_rumor_level"]);
            Debug.Log($"<color=cyan>[SocialManager]</color> Global Rumor Level dimuat dari SQLite: {globalRumorLevel}");
        }
    }

    // Query dampak isolasi berbasis Q13 (03_MODIFIER_DAN_ATURAN.md bagian C)
    public bool StopsInviting(int npcId)
    {
        var rel = relations.Find(x => x.npcId == npcId);
        if (rel == null) return false;
        var cfg = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config : Tokimemo.Simulation.BalanceConfig.CreateDefaults();
        return rel.lonelinessMeter >= cfg.LnStopInvite;
    }

    public bool IsAwkward(int npcId)
    {
        var rel = relations.Find(x => x.npcId == npcId);
        if (rel == null) return false;
        var cfg = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config : Tokimemo.Simulation.BalanceConfig.CreateDefaults();
        return rel.lonelinessMeter >= cfg.LnAwkward;
    }

    public int CountPeersMissingInfo()
    {
        var cfg = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config : Tokimemo.Simulation.BalanceConfig.CreateDefaults();
        int count = 0;
        foreach (var rel in relations)
        {
            if (rel.npcId != 101 && rel.affectionState >= 0 && rel.lonelinessMeter >= cfg.LnMissInfo)
            {
                count++;
            }
        }
        return count;
    }

    public bool HasInteractedTodayWithAnyone()
    {
        foreach (var rel in relations)
        {
            if (rel.affectionState >= 0 && rel.interactedToday) return true;
        }
        return false;
    }

    public void ApplyWithdrawnExtraLoneliness(int extraAmount)
    {
        if (extraAmount <= 0) return;
        int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
        foreach (var rel in relations)
        {
            if (rel.affectionState < 0 || Tokimemo.Simulation.NpcPresence.IsAway(rel.npcId, curDay)) continue;
            rel.lonelinessMeter = Mathf.Clamp(rel.lonelinessMeter + extraAmount, 0, 100);
            SimpanRelasiKeDatabase(rel);
        }
        Debug.LogWarning($"<color=orange>[Menarik Diri]</color> Loneliness seluruh NPC dikenal (yang hadir) bertambah +{extraAmount} karena status Menarik Diri.");
    }

    /// <summary>
    /// Mereset days_since_last_interaction tanpa menambah Guanxi (dipakai opsi 1203-C, 1302-B, 1303-C).
    /// </summary>
    public void ResetDaysSinceInteract(int npcId)
    {
        var rel = relations.Find(x => x.npcId == npcId);
        if (rel == null || rel.affectionState < 0) return;
        rel.daysSinceLastInteract = 0;
        rel.interactedToday = true;
        SimpanRelasiKeDatabase(rel);
    }

    /// <summary>
    /// Mengembalikan peer (bukan dosen 101) yang sudah dikenal dengan Guanxi tertinggi (seri -> npcId terkecil).
    /// </summary>
    public int GetTopKnownPeerNpcId()
    {
        NPCRelationData best = null;
        foreach (var rel in relations)
        {
            if (rel.npcId == 101 || rel.affectionState < 0) continue;
            if (best == null || rel.guanxiScore > best.guanxiScore ||
                (rel.guanxiScore == best.guanxiScore && rel.npcId < best.npcId))
            {
                best = rel;
            }
        }
        return best != null ? best.npcId : 104;
    }

    // Dipanggil oleh GameManager saat Devano tidur di akhir hari.
    // Logika LN / DS / RC / level rumor ada di Tokimemo.Simulation.SocialRules (dipakai juga simulator headless).
    public void ProsesAkhirHari()
    {
        Debug.Log("<color=purple>[SocialManager] Mengeksekusi kalkulasi sosial akhir hari...</color>");

        var cfg = ActivityCatalog.Instance != null ? ActivityCatalog.Instance.Config : Tokimemo.Simulation.BalanceConfig.CreateDefaults();
        int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
        bool alreadyExploded = FlagManager.Instance != null && FlagManager.Instance.HasFlag(FlagRumorExploded, 1);

        var sims = new List<Tokimemo.Simulation.SimNpcRelation>(relations.Count);
        foreach (var rel in relations) sims.Add(ToSimRelation(rel));

        var result = Tokimemo.Simulation.SocialRules.ProcessEndOfDay(sims, curDay, alreadyExploded, cfg);

        for (int i = 0; i < relations.Count; i++)
        {
            var rel = relations[i];
            var sim = sims[i];
            rel.guanxiScore = sim.guanxiScore;
            rel.lonelinessMeter = sim.lonelinessMeter;
            rel.rumorContribution = sim.rumorContribution;
            rel.daysSinceLastInteract = sim.daysSinceLastInteract;
            rel.interactedToday = sim.interactedToday;
            rel.indirectContactToday = sim.indirectContactToday;
            EvaluasiAffectionState(rel); // simpan baris & cek milestone
        }

        string rumorToast = Tokimemo.Simulation.SocialRules.RumorRiseMessage(globalRumorLevel, result.newRumorLevel);
        globalRumorLevel = result.newRumorLevel;
        if (rumorToast != null && HUDController.Instance != null) HUDController.Instance.ShowToastAfterCurrent(rumorToast);

        if (result.explosionTriggered)
        {
            Debug.LogWarning("<color=red>[CRITICAL EVENT - RUMOR LEVEL 3]</color> LEDAKAN RUMOR TERJADI! Dosen Xiang Bai memanggil Devano. " +
                             $"Semua Guanxi {cfg.RumorExplodeGxPenalty}, MH {cfg.RumorExplodeMhPenalty}, tidak ada yang mau diajak bicara sampai Hari {result.socialLockUntilDay}.");
            if (FlagManager.Instance != null)
            {
                FlagManager.Instance.SetFlag(FlagRumorExploded, 1, "Ledakan rumor sudah terjadi (hanya sekali per permainan)");
                FlagManager.Instance.SetFlag(FlagRumorSocialLockUntil, result.socialLockUntilDay, "Aktivitas sosial terkunci sampai hari ini setelah ledakan rumor");
            }
        }
        else if (globalRumorLevel == 1)
        {
            Debug.Log("<color=yellow>[Rumor Level 1]</color> Kamu merasa ada yang membicarakanmu di belakang... (Peringatan Edelweiss aktif)");
        }
        else if (globalRumorLevel == 2)
        {
            Debug.Log("<color=orange>[Rumor Level 2]</color> Rumor menyebar! Beberapa mahasiswa mulai menghindarimu saat makan siang.");
        }

        if ((result.dPh != 0 || result.dMh != 0) && PlayerStats.Instance != null)
        {
            PlayerStats.Instance.ModifyStats(dMental: result.dMh, dPhysical: result.dPh);
        }

        // Simpan status rumor global ke tbl_player_profile
        string qUpdateProfile = $"UPDATE tbl_player_profile SET global_rumor_level = {globalRumorLevel} WHERE player_id = {playerId};";
        DatabaseManager.Instance.ExecuteNonQuery(qUpdateProfile);

        Debug.Log($"<color=yellow>[SocialManager Update]</color> Global Rumor Level saat ini: {globalRumorLevel}");
    }

    private static Tokimemo.Simulation.SimNpcRelation ToSimRelation(NPCRelationData r)
    {
        return new Tokimemo.Simulation.SimNpcRelation
        {
            npcId = r.npcId,
            npcName = r.npcName,
            baseDecayRate = r.baseDecayRate,
            guanxiScore = r.guanxiScore,
            lonelinessMeter = r.lonelinessMeter,
            rumorContribution = r.rumorContribution,
            daysSinceLastInteract = r.daysSinceLastInteract,
            interactedToday = r.interactedToday,
            indirectContactToday = r.indirectContactToday,
            affectionState = r.affectionState
        };
    }

    /// <summary>
    /// Menerapkan delta relasi hasil ActivityRules.Resolve (padanan runtime SocialRules.ApplyRelationDelta):
    /// Guanxi, tatap muka, kontak tidak langsung (SO-02 efektif mereset DS), dan reduksi RC Tabel 3.7.
    /// LN tidak diubah di sini; dievaluasi akhir hari.
    /// </summary>
    public void ApplyActivityDelta(Tokimemo.Simulation.NpcRelationDelta nd)
    {
        NPCRelationData rel = relations.Find(x => x.npcId == nd.npcId);
        if (rel == null) return;

        rel.guanxiScore = Mathf.Clamp(rel.guanxiScore + nd.deltaGuanxi, 0, 100);
        if (nd.markInteractedToday) rel.interactedToday = true;
        if (nd.indirectContact > rel.indirectContactToday) rel.indirectContactToday = nd.indirectContact;
        if (nd.indirectContact == Tokimemo.Simulation.IndirectContact.So02) rel.daysSinceLastInteract = 0;
        if (nd.rumorReduction > 0) rel.rumorContribution = Tokimemo.Simulation.SocialRules.ReduceRumor(rel.rumorContribution, nd.rumorReduction);
        RecordEarlyEdelweissGreetingIfApplicable(nd.npcId);
        EvaluasiAffectionState(rel);
    }

    // Modifikasi Guanxi secara terarah (Multi-Payload Dialogue & Event Consequence)
    public void ModifyGuanxi(int npcId, int deltaGuanxi)
    {
        NPCRelationData rel = relations.Find(x => x.npcId == npcId);
        if (rel != null)
        {
            rel.guanxiScore = Mathf.Clamp(rel.guanxiScore + deltaGuanxi, 0, 100);
            rel.interactedToday = true;
            RecordEarlyEdelweissGreetingIfApplicable(npcId);
            EvaluasiAffectionState(rel);
            Debug.Log($"<color=green>[Guanxi Modified]</color> {rel.npcName}: Guanxi {(deltaGuanxi >= 0 ? "+" : "")}{deltaGuanxi} (Total: {rel.guanxiScore}, State: {rel.affectionState})");
        }
    }

    // Modifikasi Loneliness secara terarah
    public void ModifyLoneliness(int npcId, int deltaLoneliness)
    {
        NPCRelationData rel = relations.Find(x => x.npcId == npcId);
        if (rel != null)
        {
            rel.lonelinessMeter = Mathf.Clamp(rel.lonelinessMeter + deltaLoneliness, 0, 100);
            SimpanRelasiKeDatabase(rel);
            Debug.Log($"<color=yellow>[Loneliness Modified]</color> {rel.npcName}: Loneliness {(deltaLoneliness >= 0 ? "+" : "")}{deltaLoneliness} (Total: {rel.lonelinessMeter})");
        }
    }

    // Aksi Interaksi Positif (Makan bareng / Bantu tugas)
    public void TambahGuanxi(int npcId, int penambahanGuanxi, int reduksiLoneliness)
    {
        NPCRelationData rel = relations.Find(x => x.npcId == npcId);
        if (rel != null)
        {
            rel.guanxiScore = Mathf.Clamp(rel.guanxiScore + penambahanGuanxi, 0, 100);
            rel.lonelinessMeter = Mathf.Max(0, rel.lonelinessMeter - reduksiLoneliness);
            rel.interactedToday = true;
            RecordEarlyEdelweissGreetingIfApplicable(npcId);

            EvaluasiAffectionState(rel);
            Debug.Log($"<color=green>[Guanxi Naik]</color> {rel.npcName}: Guanxi +{penambahanGuanxi} (Total: {rel.guanxiScore}, State: {rel.affectionState})");
        }
    }

    /// <summary>
    /// Mencatat bahwa pemain sempat menyapa / berinteraksi dengan Edelweiss (104) pada Hari 1-3
    /// untuk cabang dialog sapaan Hari 4 (day4_dua_wajah_v2.md).
    /// </summary>
    private void RecordEarlyEdelweissGreetingIfApplicable(int npcId)
    {
        if (npcId == 104 && GameManager.Instance != null &&
            GameManager.Instance.currentDay >= 1 && GameManager.Instance.currentDay <= 3 &&
            FlagManager.Instance != null && !FlagManager.Instance.HasFlag("d1_3_greeted_edelweiss", 1))
        {
            FlagManager.Instance.SetFlag("d1_3_greeted_edelweiss", 1, "Pemain menyapa Edelweiss pada Hari 1-3");
        }
    }

    /// <summary>
    /// Memastikan baris relasi NPC tersedia di SQLite & memori dengan nilai awal tertentu
    /// (dipakai saat perkenalan pertama Yang Mei di Hari 4: guanxi_score = 10, loneliness = 0, DS = 0).
    /// </summary>
    public void EnsureOrInitNpcRelation(int npcId, int initialGuanxi, int initialLoneliness = 0, int initialDs = 0, bool markInteractedToday = true)
    {
        int aff = initialGuanxi >= 80 ? 3 : (initialGuanxi >= 60 ? 2 : (initialGuanxi >= 30 ? 1 : 0));
        int interFlag = markInteractedToday ? 1 : 0;

        if (DatabaseManager.Instance != null)
        {
            DataTable dtCheck = DatabaseManager.Instance.ExecuteQuery(
                $"SELECT COUNT(*) AS cnt FROM tbl_npc_relations WHERE player_id = {playerId} AND npc_id = {npcId};");
            bool exists = dtCheck != null && dtCheck.Rows.Count > 0 && Convert.ToInt32(dtCheck.Rows[0]["cnt"]) > 0;

            if (exists)
            {
                DatabaseManager.Instance.ExecuteNonQuery(
                    $"UPDATE tbl_npc_relations SET guanxi_score = {initialGuanxi}, loneliness_meter = {initialLoneliness}, " +
                    $"days_since_last_interaction = {initialDs}, affection_state = {aff}, interacted_today = {interFlag} " +
                    $"WHERE player_id = {playerId} AND npc_id = {npcId};");
            }
            else
            {
                DatabaseManager.Instance.ExecuteNonQuery(
                    $"INSERT INTO tbl_npc_relations (player_id, npc_id, guanxi_score, loneliness_meter, rumor_contribution, days_since_last_interaction, affection_state, interacted_today) " +
                    $"VALUES ({playerId}, {npcId}, {initialGuanxi}, {initialLoneliness}, 0, {initialDs}, {aff}, {interFlag});");
            }
            MuatRelasiDariDatabase();
        }
        else
        {
            var existing = relations.Find(x => x.npcId == npcId);
            if (existing != null)
            {
                existing.guanxiScore = initialGuanxi;
                existing.lonelinessMeter = initialLoneliness;
                existing.daysSinceLastInteract = initialDs;
                existing.affectionState = aff;
                existing.interactedToday = markInteractedToday;
            }
            else
            {
                relations.Add(new NPCRelationData
                {
                    npcId = npcId,
                    npcName = npcId == 101 ? "Prof. Chen"
                        : (npcId == 102 ? "Li Haoran (李浩然)"
                        : (npcId == 103 ? "Yang Mei (杨梅)"
                        : (npcId == 104 ? "Edelweiss Mayori Lenathea" : $"NPC {npcId}"))),
                    baseDecayRate = 5,
                    guanxiScore = initialGuanxi,
                    lonelinessMeter = initialLoneliness,
                    rumorContribution = 0,
                    daysSinceLastInteract = initialDs,
                    affectionState = aff,
                    interactedToday = markInteractedToday
                });
            }
        }
    }

    // Evaluasi State Tokimeki berdasarkan nilai Guanxi
    public void EvaluasiAffectionState(NPCRelationData rel)
    {
        // Konvensi belum dikenal (08 P3.2): affectionState < 0 tidak boleh dinaikkan di sini;
        // hanya EnsureOrInitNpcRelation yang membuat NPC menjadi dikenal.
        if (rel == null) return;
        if (rel.affectionState < 0)
        {
            SimpanRelasiKeDatabase(rel);
            return;
        }

        int newState = 0;

        if (rel.guanxiScore >= 80) newState = 3;      // Tokimeki / Inti
        else if (rel.guanxiScore >= 60) newState = 2; // Sahabat
        else if (rel.guanxiScore >= 30) newState = 1; // Akrab biasa
        else newState = 0;                            // Dingin / Kaku

        rel.affectionState = newState;

        // Simpan seluruh baris relasi sekali (pemanggil tidak perlu SimpanRelasiKeDatabase lagi)
        SimpanRelasiKeDatabase(rel);

        // Periksa apakah ada milestone event yang terbuka dengan state baru ini
        if (RelationshipProgressionManager.Instance != null)
        {
            RelationshipProgressionManager.Instance.CheckMilestoneUnlocks(rel.npcId, newState);
        }
    }

    // Menambah rumor contribution ke seluruh relasi (misal saat peristiwa kritis/gagal ujian)
    public void TambahRumor(int penambahanRumor)
    {
        foreach (var rel in relations)
        {
            rel.rumorContribution = Mathf.Clamp(rel.rumorContribution + penambahanRumor, 0, 100);
            SimpanRelasiKeDatabase(rel);
        }
        Debug.LogWarning($"<color=yellow>[Rumor Meningkat]</color> Kontribusi rumor semua relasi bertambah +{penambahanRumor}.");
    }

    private void SimpanRelasiKeDatabase(NPCRelationData rel)
    {
        int interactedTodayFlag = rel.interactedToday ? 1 : 0;
        string query = $"UPDATE tbl_npc_relations SET " +
                       $"guanxi_score = {rel.guanxiScore}, " +
                       $"loneliness_meter = {rel.lonelinessMeter}, " +
                       $"rumor_contribution = {rel.rumorContribution}, " +
                       $"days_since_last_interaction = {rel.daysSinceLastInteract}, " +
                       $"indirect_contact_today = {rel.indirectContactToday}, " +
                       $"affection_state = {rel.affectionState}, " +
                       $"interacted_today = {interactedTodayFlag} " +
                       $"WHERE player_id = {playerId} AND npc_id = {rel.npcId};";

        DatabaseManager.Instance.ExecuteNonQuery(query);
    }
}