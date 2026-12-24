using System;
using System.Collections.Generic;
using System.Data;
using UnityEngine;
using Tokimemo.Simulation;

/// <summary>
/// Mengelola tabel tbl_promises untuk mekanik janji waktu pengganti (Q11 DECLINE_SOFT_PROMISE).
/// Tenggat default 3 hari: ditepati lewat aktivitas sosial slot -> GX +5; lewat tenggat -> GX -10.
/// </summary>
public class PromiseManager : MonoBehaviour
{
    private static PromiseManager _instance;
    public static PromiseManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<PromiseManager>();
                if (_instance == null)
                {
                    GameObject core = GameObject.Find("GAME_CORE") ?? GameObject.Find("[GAME_CORE]");
                    if (core != null)
                        _instance = core.AddComponent<PromiseManager>();
                    else
                    {
                        GameObject go = new GameObject("[PromiseManager]");
                        if (!Application.isPlaying) go.hideFlags = HideFlags.HideAndDontSave;
                        _instance = go.AddComponent<PromiseManager>();
                    }
                }
            }
            return _instance;
        }
        private set => _instance = value;
    }

    public int playerId = 1;
    public List<SimPromise> promises = new List<SimPromise>();

    void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(this);
    }

    public void LoadPromisesFromDatabase()
    {
        promises.Clear();
        if (DatabaseManager.Instance == null) return;

        try
        {
            string q = $"SELECT promise_id, npc_id, created_day, deadline_day, status FROM tbl_promises WHERE player_id = {playerId} ORDER BY promise_id ASC;";
            DataTable dt = DatabaseManager.Instance.ExecuteQuery(q);
            if (dt == null) return;

            foreach (DataRow row in dt.Rows)
            {
                promises.Add(new SimPromise
                {
                    promiseId = Convert.ToInt32(row["promise_id"]),
                    npcId = Convert.ToInt32(row["npc_id"]),
                    createdDay = Convert.ToInt32(row["created_day"]),
                    deadlineDay = Convert.ToInt32(row["deadline_day"]),
                    status = Convert.ToInt32(row["status"])
                });
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"<color=orange>[PromiseManager]</color> Gagal memuat tbl_promises: {ex.Message}");
        }
    }

    public void CreatePromise(int npcId, int currentDay)
    {
        BalanceConfig cfg = ActivityCatalog.Instance.Config;
        int deadline = currentDay + cfg.PromiseWindowDays;

        // Janji aktif ke NPC yang sama diperbarui, bukan ditumpuk (sama dengan SimEventRunner.AddOrRenewPromise)
        if (promises.Exists(p => p.status == 0 && p.npcId == npcId))
        {
            SetActivePromiseDeadline(npcId, deadline);
        }
        else if (DatabaseManager.Instance != null)
        {
            string q = $"INSERT INTO tbl_promises (player_id, npc_id, created_day, deadline_day, status) " +
                       $"VALUES ({playerId}, {npcId}, {currentDay}, {deadline}, 0);";
            DatabaseManager.Instance.ExecuteNonQuery(q);
            LoadPromisesFromDatabase();
        }
        else
        {
            promises.Add(new SimPromise
            {
                promiseId = promises.Count + 1,
                npcId = npcId,
                createdDay = currentDay,
                deadlineDay = deadline,
                status = 0
            });
        }

        Debug.Log($"<color=cyan>[PromiseManager]</color> Janji dibuat dengan NPC {npcId} (tenggat Hari {deadline}).");
        ShowCreatedToast("Tepati dengan aktivitas sosial", deadline);
    }

    /// <summary>Janji proyek memanggil ini lagi setelah tenggatnya diubah; toast terakhir menggantikan yang sebelumnya.</summary>
    public static void ShowCreatedToast(string cara, int deadlineDay, float duration = 4f)
    {
        if (HUDController.Instance != null)
        {
            HUDController.Instance.ShowToastNotification($"Janji dibuat! {cara} paling lambat Hari {deadlineDay}.", duration);
        }
    }

    /// <summary>
    /// Memperbarui tenggat hari janji aktif untuk NPC tertentu (mis. ST-MS2 ms2_janji_sumber -> tenggat Hari 17).
    /// </summary>
    public void SetActivePromiseDeadline(int npcId, int deadlineDay)
    {
        foreach (var p in promises)
        {
            if (p.status == 0 && p.npcId == npcId)
            {
                p.deadlineDay = deadlineDay;
                if (DatabaseManager.Instance != null)
                {
                    DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_promises SET deadline_day = {deadlineDay} WHERE promise_id = {p.promiseId};");
                }
            }
        }
    }

    /// <summary>
    /// Menepati janji aktif untuk NPC tertentu saat aktivitas sosial slot dieksekusi sebelum tenggat.
    /// </summary>
    public int FulfillPromisesForNpc(int npcId, int currentDay, bool allowMs4ProjectFulfill = false)
    {
        if (npcId == Ms4Rules.XIANG_BAI_NPC_ID && !allowMs4ProjectFulfill &&
            FlagManager.Instance != null &&
            (FlagManager.Instance.GetFlag("ms4_promise_active", 0) >= 1 ||
             FlagManager.Instance.GetFlag("ms5_promise_active", 0) >= 1))
        {
            return 0;
        }

        BalanceConfig cfg = ActivityCatalog.Instance.Config;
        int fulfilled = 0;

        foreach (var p in promises)
        {
            if (p.status == 0 && p.npcId == npcId && currentDay <= p.deadlineDay)
            {
                p.status = 1;
                fulfilled++;
                if (DatabaseManager.Instance != null)
                {
                    DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_promises SET status = 1 WHERE promise_id = {p.promiseId};");
                }
                if (SocialManager.Instance != null)
                {
                    SocialManager.Instance.ModifyGuanxi(npcId, cfg.PromiseKeptGx);
                }
                Debug.Log($"<color=green>[PromiseManager]</color> Janji ke NPC {npcId} ditepati! Bonus Guanxi +{cfg.PromiseKeptGx}.");
            }
        }

        if (fulfilled > 0 && HUDController.Instance != null)
        {
            HUDController.Instance.ShowToastNotification($"Janji ditepati! Guanxi +{cfg.PromiseKeptGx * fulfilled}.");
        }

        return fulfilled;
    }

    /// <summary>
    /// Memproses janji yang melewati tenggat pada evaluasi akhir hari.
    /// </summary>
    public void ProcessExpiredPromises(int currentDay)
    {
        BalanceConfig cfg = ActivityCatalog.Instance.Config;

        foreach (var p in promises)
        {
            if (p.status == 0 && currentDay >= p.deadlineDay)
            {
                p.status = 2;
                if (DatabaseManager.Instance != null)
                {
                    DatabaseManager.Instance.ExecuteNonQuery($"UPDATE tbl_promises SET status = 2 WHERE promise_id = {p.promiseId};");
                }
                if (SocialManager.Instance != null)
                {
                    SocialManager.Instance.ModifyGuanxi(p.npcId, cfg.PromiseBrokenGx);
                }
                if (p.npcId == 101 && FlagManager.Instance != null && FlagManager.Instance.GetFlag("ms2_janji_sumber", 0) >= 1)
                {
                    FlagManager.Instance.SetFlag("ms2_janji_sumber", 0, "Janji sumber pengganti ST-MS2 melewati tenggat");
                    FlagManager.Instance.SetFlag("ms2_janji_ingkar", 1, "Janji sumber pengganti ST-MS2 diingkari pada akhir H17");
                }
                if (p.npcId == Ms4Rules.XIANG_BAI_NPC_ID && currentDay >= Ms4Rules.DEADLINE_DAY &&
                    FlagManager.Instance != null && FlagManager.Instance.GetFlag("ms4_promise_active", 0) >= 1 &&
                    FlagManager.Instance.GetFlag("ms4_janji_ditepati", 0) == 0)
                {
                    FlagManager.Instance.SetFlag("ms4_promise_active", 0, "Janji blok kerja ST-MS4 melewati tenggat H53");
                    FlagManager.Instance.SetFlag("ms4_janji_ingkar", 1, "Janji blok kerja ST-MS4 diingkari pada akhir H53");
                    FlagManager.Instance.SetFlag("ms4_telat", 1, "ST-MS4 berakhir terlambat karena janji tidak tercapai di H53");
                    if (HUDController.Instance != null) HUDController.Instance.UpdateHUD();
                }
                if (p.npcId == Ms5Rules.XIANG_BAI_NPC_ID && currentDay >= Ms5Rules.WRITTEN_PROMISE_DEADLINE_DAY &&
                    FlagManager.Instance != null && FlagManager.Instance.GetFlag("ms5_promise_active", 0) >= 1 &&
                    FlagManager.Instance.GetFlag("ms5_janji_ditepati", 0) == 0)
                {
                    FlagManager.Instance.SetFlag("ms5_promise_active", 0, "Janji jawaban tertulis ST-MS5A melewati tenggat H59");
                    FlagManager.Instance.SetFlag("ms5_janji_ingkar", 1, "Janji jawaban tertulis ST-MS5A diingkari pada akhir H59");
                }
                Debug.LogWarning($"<color=orange>[PromiseManager]</color> Janji ke NPC {p.npcId} diingkari (lewat Hari {p.deadlineDay}). Penalti Guanxi {cfg.PromiseBrokenGx}.");
                if (TelemetryLogger.Instance != null)
                {
                    TelemetryLogger.Instance.RecordCriticalEvent("PROMISE_BROKEN", $"Janji ke NPC {p.npcId} lewat tenggat Hari {p.deadlineDay} ({cfg.PromiseBrokenGx} GX).");
                }
            }
        }
    }
}
