using System;
using System.Data;
using UnityEngine;

/// <summary>
/// Mengorkestrasi seluruh siklus dialog: state percakapan aktif, membaca node/opsi dari SQLite,
/// gerbang kelayakan bahasa/etika (Mianzi), menerapkan konsekuensi satu opsi (stat, guanxi,
/// rumor, story flag, telemetry), lalu memutuskan node berikutnya atau menutup dialog — termasuk
/// alur khusus hangout dan interupsi pagi/rumor. Data access (query SQLite) ditulis inline per
/// method di sini secara sengaja, mengikuti pola yang sama dengan EventManager/GameManager di
/// proyek ini (tidak ada layer repository terpisah di manapun) — lihat audit refactor DialogueManager
/// untuk alasan mengapa memisahkannya menjadi kelas baru tidak dianggap perlu untuk saat ini.
/// </summary>
public class DialogueManager : MonoBehaviour
{
    private static DialogueManager _instance;
    public static DialogueManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<DialogueManager>();
            }
            return _instance;
        }
        private set { _instance = value; }
    }

    [Header("State Dialog Aktif")]
    public int currentNodeId;
    public int currentNpcId;
    public bool isDialogueActive = false;

    [Header("State Sesi Hangout")]
    public bool isHangoutDialogueActive = false;
    public int currentHangoutNpcId = 0;
    public int currentHangoutVenueId = 0;

    [Header("Callback Penutupan Dialog")]
    public System.Action onDialogueEndCallback = null;

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    // Memulai interaksi dialog dari node pembuka mana pun (ID Angka)
    public void StartDialogue(int startingNodeId, System.Action onEndCallback = null)
    {
        if (startingNodeId <= 0)
        {
            EndDialogue();
            return;
        }

        isDialogueActive = true;
        currentNodeId = startingNodeId;
        if (onEndCallback != null)
        {
            onDialogueEndCallback = onEndCallback;
        }

        // Jika sedang menjalankan dialog prolog (node 9000 - 9999), kunci dan sembunyikan static HUD
        if (DialogueIdConstants.IsInRange(startingNodeId, DialogueIdConstants.PROLOGUE_START, DialogueIdConstants.PROLOGUE_END))
        {
            if (HUDController.Instance != null)
            {
                HUDController.Instance.SetHUDVisible(false);
            }
        }

        RenderCurrentNode();
    }

    // Memulai dialog berdasarkan kode teks (misal: "D_PROLOGUE_01")
    public void StartDialogue(string startingNodeCode, System.Action onEndCallback = null)
    {
        if (string.IsNullOrEmpty(startingNodeCode))
        {
            EndDialogue();
            return;
        }

        if (int.TryParse(startingNodeCode, out int numericId))
        {
            StartDialogue(numericId, onEndCallback);
            return;
        }

        // Cari node_id dari tbl_dialogue_nodes berdasarkan dialogue_code atau dialogue_id
        string q = $"SELECT node_id FROM tbl_dialogue_nodes WHERE dialogue_code = '{startingNodeCode}' OR dialogue_id = '{startingNodeCode}' LIMIT 1;";
        try
        {
            DataTable dt = DatabaseManager.Instance.ExecuteQuery(q);
            if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["node_id"] != DBNull.Value)
            {
                int foundId = Convert.ToInt32(dt.Rows[0]["node_id"]);
                StartDialogue(foundId, onEndCallback);
                return;
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"<color=yellow>[DialogueManager]</color> Error query node '{startingNodeCode}': {ex.Message}");
        }

        Debug.LogWarning($"<color=yellow>[DialogueManager]</color> Node dengan kode '{startingNodeCode}' tidak ditemukan di database.");
        if (onEndCallback != null) onEndCallback.Invoke();
        else EndDialogue();
    }

    public void StartHangoutDialogue(int startingNodeId, int npcId, int venueId)
    {
        isHangoutDialogueActive = true;
        currentHangoutNpcId = npcId;
        currentHangoutVenueId = venueId;
        StartDialogue(startingNodeId);
    }

    // Menarik teks dan nama pembicara dari tbl_dialogue_nodes
    public void RenderCurrentNode()
    {
        const int MAX_ROUTER_HOPS = 32;
        DialogueConditionContext condCtx = null;

        for (int hop = 0; hop < MAX_ROUTER_HOPS; hop++)
        {
            if (currentNodeId <= 0)
            {
                EndDialogue();
                return;
            }

            string query = $"SELECT * FROM tbl_dialogue_nodes WHERE node_id = {currentNodeId};";
            DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);

            if (dt == null || dt.Rows.Count == 0)
            {
                EndDialogue();
                return;
            }

            DataRow row = dt.Rows[0];
            currentNpcId = dt.Columns.Contains("npc_id") && row["npc_id"] != DBNull.Value
                ? Convert.ToInt32(row["npc_id"]) : 0;
            string speaker = row["speaker_name"] != DBNull.Value ? row["speaker_name"].ToString() : "";
            string text = row["dialogue_text"] != DBNull.Value ? row["dialogue_text"].ToString() : "";
            string spritePath = dt.Columns.Contains("character_sprite_path") && row["character_sprite_path"] != DBNull.Value
                ? row["character_sprite_path"].ToString() : null;
            int hasOptions = dt.Columns.Contains("has_options") && row["has_options"] != DBNull.Value
                ? Convert.ToInt32(row["has_options"]) : 0;
            int nextDiagId = dt.Columns.Contains("next_dialogue_id") && row["next_dialogue_id"] != DBNull.Value
                ? Convert.ToInt32(row["next_dialogue_id"]) : 0;
            int altNextId = dt.Columns.Contains("alt_next_node_id") && row["alt_next_node_id"] != DBNull.Value
                ? Convert.ToInt32(row["alt_next_node_id"]) : 0;
            string condExpr = dt.Columns.Contains("condition_expr") && row["condition_expr"] != DBNull.Value
                ? row["condition_expr"].ToString().Trim() : "";
            string bgTexture = dt.Columns.Contains("bg_texture") && row["bg_texture"] != DBNull.Value
                ? row["bg_texture"].ToString().Trim() : "";

            // Evaluasi node router (tanpa teks & tanpa opsi) atau baris kondisional ([JIKA ...])
            if (!string.IsNullOrEmpty(condExpr))
            {
                if (condCtx == null) condCtx = DialogueConditionContext.CreateFromRuntime();
                bool condPassed = DialogueConditionEvaluator.Evaluate(condExpr, condCtx);
                bool isRouterNode = string.IsNullOrEmpty(speaker) && string.IsNullOrEmpty(text) && hasOptions == 0;

                if (isRouterNode)
                {
                    currentNodeId = condPassed ? nextDiagId : altNextId;
                    continue;
                }
                if (!condPassed)
                {
                    currentNodeId = altNextId > 0 ? altNextId : nextDiagId;
                    continue;
                }
            }

            if (!string.IsNullOrEmpty(bgTexture) && GameManager.Instance != null)
            {
                GameManager.Instance.SetCustomBackground(bgTexture);
            }

            Debug.Log($"<color=cyan>[DIALOG]</color> <b>{speaker}</b>: \"{text}\" (Sprite: {spritePath})");

            bool isChoiceHolder = string.IsNullOrEmpty(text) && (hasOptions == 1 || HasOptionsInDb(currentNodeId));
            if (DialogueUIController.Instance != null)
            {
                DialogueUIController.Instance.DisplayDialogue(speaker, text, spritePath, preserveTextIfEmpty: isChoiceHolder);
            }

            LoadDialogueOptions(currentNodeId);
            return;
        }

        Debug.LogError($"<color=red>[DialogueManager]</color> Melebihi batas {MAX_ROUTER_HOPS} hop router di node {currentNodeId}. Menghentikan dialog.");
        EndDialogue();
    }

    private bool HasOptionsInDb(int nodeId)
    {
        if (DatabaseManager.Instance == null) return false;
        DataTable dt = DatabaseManager.Instance.ExecuteQuery($"SELECT 1 FROM tbl_dialogue_options WHERE node_id = {nodeId} LIMIT 1;");
        return dt != null && dt.Rows.Count > 0;
    }

    // Memuat daftar opsi respon dari tbl_dialogue_options
    private void LoadDialogueOptions(int nodeId)
    {
        string query = $"SELECT * FROM tbl_dialogue_options WHERE node_id = {nodeId} ORDER BY option_id ASC;";
        DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);

        int shownOptions = 0;
        if (dt != null && dt.Rows.Count > 0)
        {
            DialogueConditionContext condCtx = null;
            bool hasCondCol = dt.Columns.Contains("condition_expr");

            foreach (DataRow row in dt.Rows)
            {
                if (hasCondCol && row["condition_expr"] != DBNull.Value)
                {
                    string condExpr = row["condition_expr"].ToString().Trim();
                    if (!string.IsNullOrEmpty(condExpr))
                    {
                        if (condCtx == null) condCtx = DialogueConditionContext.CreateFromRuntime();
                        if (!DialogueConditionEvaluator.Evaluate(condExpr, condCtx))
                        {
                            string lockLabel = DialogueConditionEvaluator.StatLockLabel(row["option_text"].ToString(), condExpr, condCtx);
                            if (lockLabel != null && DialogueUIController.Instance != null)
                                DialogueUIController.Instance.CreateOptionButton(Convert.ToInt32(row["option_id"]), row["option_text"].ToString(), lockLabel);
                            continue;
                        }
                    }
                }

                int optId = Convert.ToInt32(row["option_id"]);
                string optText = row["option_text"].ToString();
                shownOptions++;

                if (DialogueUIController.Instance != null)
                {
                    DialogueUIController.Instance.CreateOptionButton(optId, optText);
                }
            }
        }

        if (shownOptions == 0)
        {
            // Cek apakah node ini memiliki alur linear (next_dialogue_id / next_node_id di tbl_dialogue_nodes)
            int nextNodeId = 0;
            string nextCode = null;
            string nodeQ = $"SELECT * FROM tbl_dialogue_nodes WHERE node_id = {nodeId};";
            DataTable dtNode = DatabaseManager.Instance.ExecuteQuery(nodeQ);
            if (dtNode != null && dtNode.Rows.Count > 0)
            {
                if (dtNode.Columns.Contains("next_node_id") && dtNode.Rows[0]["next_node_id"] != DBNull.Value)
                {
                    string raw = dtNode.Rows[0]["next_node_id"].ToString();
                    if (int.TryParse(raw, out int nId)) nextNodeId = nId;
                    else nextCode = raw;
                }
                if (nextNodeId <= 0 && string.IsNullOrEmpty(nextCode) && dtNode.Columns.Contains("next_dialogue_id") && dtNode.Rows[0]["next_dialogue_id"] != DBNull.Value)
                {
                    string raw = dtNode.Rows[0]["next_dialogue_id"].ToString();
                    if (int.TryParse(raw, out int dId)) nextNodeId = dId;
                    else nextCode = raw;
                }
            }

            if (nextNodeId > 0)
            {
                if (DialogueUIController.Instance != null)
                {
                    DialogueUIController.Instance.ShowCloseButton(() =>
                    {
                        StartDialogue(nextNodeId);
                    });
                }
            }
            else if (!string.IsNullOrEmpty(nextCode))
            {
                if (DialogueUIController.Instance != null)
                {
                    DialogueUIController.Instance.ShowCloseButton(() =>
                    {
                        StartDialogue(nextCode);
                    });
                }
            }
            else
            {
                // Jika node tidak memiliki opsi lanjutan maupun alur berikutnya, tampilkan tombol tutup
                if (DialogueUIController.Instance != null)
                {
                    DialogueUIController.Instance.ShowCloseButton();
                }
            }
        }
    }

    // =========================================================================
    // TIER 3: MULTI-PAYLOAD ATOMIC CONSEQUENCE EXECUTION
    // =========================================================================

    /// <summary>
    /// Mengeksekusi paket konsekuensi multi-variabel secara atomik dan terarah:
    /// Stat Devano, Relasi NPC, Rumor Global, Story Flag, Telemetri, dan Navigasi Dialog.
    /// </summary>
    public void SelectOption(DialogueOption opt)
    {
        if (opt == null)
        {
            EndDialogue();
            return;
        }

        // 1. Evaluasi Kelayakan Bahasa & Mianzi (Bila ada syarat)
        if (PlayerStats.Instance != null && PlayerStats.Instance.languageProficiency < opt.minLang && opt.failLanguageNodeId > 0)
        {
            StartDialogue(opt.failLanguageNodeId);
            return;
        }
        if (PlayerStats.Instance != null && PlayerStats.Instance.culturalEtiquette < opt.minEtiq && opt.failMianziNodeId > 0)
        {
            StartDialogue(opt.failMianziNodeId);
            return;
        }

        // 1b. Pilihan "kirim pesan": susun pesannya dulu, akibat di bawah baru berjalan setelah Kirim ditekan
        if (EventActionRunner.TryComposeFirst(opt.actionCode, () => SelectOption(opt))) return;

        // 2. Eksekusi Efek Parameter Pemain (Stats Effect)
        if (opt.deltaPh != 0 || opt.deltaMh != 0 || opt.deltaTheory != 0 || 
            opt.deltaPractice != 0 || opt.deltaLang != 0 || opt.deltaEtiq != 0)
        {
            if (PlayerStats.Instance != null)
            {
                PlayerStats.Instance.ModifyStats(
                    dLanguage: opt.deltaLang, 
                    dEtiquette: opt.deltaEtiq, 
                    dMental: opt.deltaMh, 
                    dPhysical: opt.deltaPh, 
                    dTheoretical: opt.deltaTheory, 
                    dPractical: opt.deltaPractice
                );
            }
        }

        // 3. Eksekusi Efek Relasi Sosial (Relationship Effect)
        if (opt.targetNpcId.HasValue && SocialManager.Instance != null)
        {
            if (opt.deltaGuanxi != 0)
            {
                SocialManager.Instance.ModifyGuanxi(opt.targetNpcId.Value, opt.deltaGuanxi);
            }
            if (opt.deltaLoneliness != 0)
            {
                SocialManager.Instance.ModifyLoneliness(opt.targetNpcId.Value, opt.deltaLoneliness);
            }

            // 3b. Q11: Respons menolak ajakan / beda pendapat berbasis response_code di tbl_dialogue_options
            if (!string.IsNullOrEmpty(opt.responseCode))
            {
                var cfg = ActivityCatalog.Instance != null
                    ? ActivityCatalog.Instance.Config
                    : Tokimemo.Simulation.BalanceConfig.CreateDefaults();
                bool isLaoshi = opt.targetNpcId.Value == 101;
                var decl = Tokimemo.Simulation.EtiquetteRules.EvaluateDeclineResponse(opt.responseCode, isLaoshi, cfg);

                if (decl.deltaGuanxi != 0)
                {
                    SocialManager.Instance.ModifyGuanxi(opt.targetNpcId.Value, decl.deltaGuanxi);
                }
                if (decl.deltaLoneliness != 0)
                {
                    SocialManager.Instance.ModifyLoneliness(opt.targetNpcId.Value, decl.deltaLoneliness);
                }
                if (decl.createsPromise && PromiseManager.Instance != null)
                {
                    int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
                    PromiseManager.Instance.CreatePromise(opt.targetNpcId.Value, curDay);
                }
                Debug.Log($"<color=cyan>[Q11 Response]</color> {decl.responseCode} ke NPC {opt.targetNpcId.Value}: GX {decl.deltaGuanxi}, LN +{decl.deltaLoneliness}, Janji: {decl.createsPromise}");
            }
        }

        // 4. Eksekusi Efek Rumor (Rumor Effect). Nilai delta_rumor di database berskala kontribusi
        // rumor 0-100 (mis. +10, +15), bukan level 0-3. Dulu diteruskan sebagai delta level, sehingga
        // satu pilihan langsung melompat ke level 3 lalu ditimpa lagi saat malam. Kini masuk ke
        // rumor_contribution, yang tersimpan dan dihitung SocialManager.ProsesAkhirHari().
        if (opt.deltaRumor != 0 && SocialManager.Instance != null)
        {
            SocialManager.Instance.TambahRumor(opt.deltaRumor);
        }

        // 5. Eksekusi Pencatatan Story Flag (Story Flag Effect)
        if (!string.IsNullOrEmpty(opt.setFlagName) && FlagManager.Instance != null)
        {
            FlagManager.Instance.SetFlag(opt.setFlagName, opt.setFlagVal, $"Dihasilkan dari pilihan ID {opt.optionId}");
        }

        // 5b. Eksekusi action_code khusus opsi (FULFILL_PROMISE + seluruh aksi EventActionRunner)
        bool actionTookNavigation = false;
        if (!string.IsNullOrEmpty(opt.actionCode))
        {
            actionTookNavigation = ExecuteOptionActionCode(opt.actionCode);
        }

        // 6. Catat Telemetri Analitik
        if (TelemetryLogger.Instance != null)
        {
            TelemetryLogger.Instance.RecordCriticalEvent("CHOICE_CONSEQUENCE", 
                $"Option {opt.optionId} dipilih. Flag: {opt.setFlagName}={opt.setFlagVal}, Guanxi: {opt.deltaGuanxi}");
        }

        if (actionTookNavigation)
        {
            return;
        }

        // 7. Pindah ke Next Node
        if (opt.nextNodeId > 0)
        {
            StartDialogue(opt.nextNodeId);
        }
        else if (!string.IsNullOrEmpty(opt.nextDialogueCode))
        {
            StartDialogue(opt.nextDialogueCode);
        }
        else
        {
            EndDialogue();
        }
    }

    // Titik Masuk Generik: Mengevaluasi opsi berdasarkan ID yang diklik pemain dari UI
    public void SelectOption(int optionId)
    {
        string query = $"SELECT * FROM tbl_dialogue_options WHERE option_id = {optionId};";
        DataTable dt = DatabaseManager.Instance.ExecuteQuery(query);

        if (dt == null || dt.Rows.Count == 0)
        {
            EndDialogue();
            return;
        }

        DialogueOption opt = DialogueOption.FromDataRow(dt.Rows[0]);
        if (opt == null)
        {
            EndDialogue();
            return;
        }

        // Fallback targetNpcId dari sesi dialog aktif jika belum diset di opsi
        if (!opt.targetNpcId.HasValue && currentNpcId > 0)
        {
            opt.targetNpcId = currentNpcId;
        }

        // Fallback prasyarat etika & bahasa dari node tujuan jika opsi belum mendefinisikannya
        if (opt.minLang == 0 && opt.minEtiq == 0 && opt.nextNodeId > 0)
        {
            string nodeQuery = $"SELECT req_language, req_etiquette, npc_id FROM tbl_dialogue_nodes WHERE node_id = {opt.nextNodeId};";
            DataTable dtNode = DatabaseManager.Instance.ExecuteQuery(nodeQuery);
            if (dtNode != null && dtNode.Rows.Count > 0)
            {
                opt.minLang = Convert.ToInt32(dtNode.Rows[0]["req_language"]);
                opt.minEtiq = Convert.ToInt32(dtNode.Rows[0]["req_etiquette"]);
                if (!opt.targetNpcId.HasValue && dtNode.Rows[0]["npc_id"] != DBNull.Value)
                {
                    opt.targetNpcId = Convert.ToInt32(dtNode.Rows[0]["npc_id"]);
                }
            }
        }

        SelectOption(opt);
    }

    private bool ExecuteOptionActionCode(string actionCode)
    {
        bool handledNav = false;
        // Penyusun pesan memindahkan dialog, jadi dijalankan paling akhir
        var parts = System.Linq.Enumerable.OrderBy(actionCode.Split(';'), s => s.Contains("OPEN_WECHAT_COMPOSER"));
        foreach (string raw in parts)
        {
            string cmd = raw.Trim();
            if (string.IsNullOrEmpty(cmd)) continue;

            if (cmd.StartsWith("FULFILL_PROMISE:", StringComparison.OrdinalIgnoreCase))
            {
                string idStr = cmd.Substring("FULFILL_PROMISE:".Length).Trim();
                if (int.TryParse(idStr, out int npcId))
                {
                    int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
                    int fulfilled = PromiseManager.Instance != null
                        ? PromiseManager.Instance.FulfillPromisesForNpc(npcId, curDay)
                        : 0;

                    // Fallback jika janji EV-02d dipicu lewat flag tanpa baris tbl_promises
                    if (fulfilled == 0 && FlagManager.Instance != null && FlagManager.Instance.HasFlag("ev02d_traktir_aktif", 1))
                    {
                        var cfg = ActivityCatalog.Instance != null
                            ? ActivityCatalog.Instance.Config
                            : Tokimemo.Simulation.BalanceConfig.CreateDefaults();
                        if (SocialManager.Instance != null)
                        {
                            SocialManager.Instance.ModifyGuanxi(npcId, cfg.PromiseKeptGx);
                        }
                    }

                    if (npcId == 104 && FlagManager.Instance != null && FlagManager.Instance.HasFlag("ev02d_traktir_aktif", 1))
                    {
                        FlagManager.Instance.SetFlag("ev02d_traktir_aktif", 0, "Janji traktir Edelweiss (EV-02d) ditepati di Hari 6");
                    }
                }
            }
            else
            {
                var res = EventActionRunner.Run(cmd);
                if (res.handledDialogueNavigation) handledNav = true;
            }
        }
        return handledNav;
    }

    public void EndDialogue()
    {
        isDialogueActive = false;
        int finishedNodeId = currentNodeId;

        if (DialogueUIController.Instance != null)
        {
            DialogueUIController.Instance.CloseDialoguePanel();
        }

        // 1. Eksekusi Custom Callback jika didaftarkan oleh pemanggil dialog
        if (onDialogueEndCallback != null)
        {
            var callback = onDialogueEndCallback;
            onDialogueEndCallback = null;
            callback.Invoke();
            return;
        }

        // Penanganan paska alur dialog prolog (node 9000 - 9999)
        if (DialogueIdConstants.IsInRange(finishedNodeId, DialogueIdConstants.PROLOGUE_START, DialogueIdConstants.PROLOGUE_END))
        {
            if (FlagManager.Instance != null && FlagManager.Instance.GetFlag("prologue_completed", 0) == 0)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.OnPrologueCompleted();
                    return;
                }
            }
        }

        // 2. Penanganan paska sesi hangout akhir pekan (Aktivitas Berbiaya Waktu)
        if (isHangoutDialogueActive)
        {
            isHangoutDialogueActive = false;
            currentHangoutNpcId = 0;
            currentHangoutVenueId = 0;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GeserWaktu();
                Debug.Log("<color=green>[Hangout Selesai]</color> Waktu bergeser 1 blok paska interaksi hangout.");
            }
            return;
        }

        // 3. Penanganan paska interupsi paksa (Ledakan Rumor 3001)
        if (finishedNodeId == 3001 && SocialManager.Instance != null && SocialManager.Instance.globalRumorLevel >= 3)
        {
            SocialManager.Instance.globalRumorLevel = 2;
        }

        // 4. Penanganan interupsi pagi tanpa biaya waktu (Peringatan Edelweiss 2001 / Sapaan / Ledakan Rumor 3001)
        // Melanjutkan jadwal normal hari itu (pagi) tanpa memotong blok waktu
        if (GameManager.Instance != null && GameManager.Instance.currentTimeBlock == TimeBlock.Pagi && (finishedNodeId == 2001 || finishedNodeId == 3001))
        {
            Debug.Log("<color=cyan>[Interupsi Selesai]</color> Melanjutkan rutinitas pagi normal tanpa memotong blok waktu.");
            GameManager.Instance.LanjutRutinitasPagi();
        }

        Debug.Log("<color=grey>[Dialog]</color> Interaksi dialog selesai.");
    }
}
