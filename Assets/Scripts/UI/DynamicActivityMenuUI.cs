using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using Tokimemo.Simulation;

/// <summary>
/// Daftar aktivitas di panel kanan HUD (remodel): hanya aktivitas yang relevan untuk blok & jenis hari ini,
/// dikelompokkan per kategori, tiap baris menampilkan hasil (atas) dan biaya (bawah). Aktivitas yang syaratnya
/// belum terpenuhi tetap tampil terkunci beserta alasannya. Hover = pratinjau delta di panel status.
/// Pemilih NPC / AT-AP / aplikasi / pendamping dan prompt Izin saat Sakit tetap ditangani di sini.
/// </summary>
public class DynamicActivityMenuUI : MonoBehaviour
{
    private static DynamicActivityMenuUI _instance;
    public static DynamicActivityMenuUI Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<DynamicActivityMenuUI>(FindObjectsInactive.Include);
                if (_instance == null)
                {
                    Canvas canvas = FindFirstObjectByType<Canvas>();
                    if (canvas != null)
                    {
                        _instance = canvas.gameObject.AddComponent<DynamicActivityMenuUI>();
                    }
                }
            }
            return _instance;
        }
        private set => _instance = value;
    }

    public enum RowState { Default, Focus, Locked }

    private static readonly string[] GROUP_ORDER = { "Izin", "Akademik", "Sosial", "Pemulihan", "Urusan" };
    private const string INLINE_LIST_PATH = "Panel_ActivityGrid/ScrollView_Activities/Viewport/Content";

    [Tooltip("Content ScrollView di Panel_ActivityGrid; diisi IngameSceneBuilder.")]
    public Transform inlineListContent;

    // Modal pemilih serbaguna (NPC / AT-AP / Aplikasi / Pendamping)
    private GameObject _pickerModal;
    private TextMeshProUGUI _txtPickerTitle;
    private Transform _pickerListContent;

    void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(this);
    }

    public bool IsOpen => ResolveList() != null && ResolveList().gameObject.activeInHierarchy;

    // API lama (dipanggil HUD/GameManager). Daftar kini selalu tampil di HUD, jadi buka = segarkan.
    public void ToggleMenu() => RefreshList();
    public void OpenMenu(string category = null) => RefreshList();
    public void ShowSickIzinPrompt() => RefreshList(); // grup Izin muncul paling atas saat Sakit

    public void CloseMenu()
    {
        ClosePickers();
        if (HUDController.Instance != null) HUDController.Instance.HidePredictiveTooltip();
    }

    public void ClosePickers()
    {
        if (_pickerModal != null) _pickerModal.SetActive(false);
    }

    public void RefreshIfOpen()
    {
        if (IsOpen) RefreshList();
    }

    private Transform ResolveList()
    {
        if (inlineListContent == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>() ?? FindFirstObjectByType<Canvas>();
            if (canvas != null) inlineListContent = canvas.transform.Find(INLINE_LIST_PATH);
        }
        return inlineListContent;
    }

    public void RefreshList()
    {
        Transform list = ResolveList();
        if (list == null || GameManager.Instance == null || ActivityExecutor.Instance == null) return;

        foreach (Transform child in list) Destroy(child.gameObject);

        string block = GameManager.Instance.currentTimeBlock.ToString();
        bool workday = GameManager.Instance.IsWorkday();
        bool sick = PlayerStats.Instance != null && (PlayerStats.Instance.GetActiveStatuses() & StatusFlag.Sick) != 0;

        foreach (string group in GROUP_ORDER)
        {
            bool headerBuilt = false;
            foreach (ActivityDefinition def in ActivityCatalog.Instance.GetByCategory(group))
            {
                if (!IsRelevantNow(def, block, workday, sick)) continue;
                if (!headerBuilt)
                {
                    BuildGroupHeader(list, group);
                    headerBuilt = true;
                }
                BuildActivityRow(list, def);
            }
        }
    }

    // Sembunyikan aktivitas yang memang bukan untuk blok/jenis hari ini (bukan "terkunci", hanya tidak relevan)
    private static bool IsRelevantNow(ActivityDefinition def, string block, bool workday, bool sick)
    {
        if (!def.isEnabled) return false;
        if (!def.IsQuickAction && !def.IsBlockAllowed(block)) return false;
        if (string.Equals(def.dayType, "Workday", StringComparison.OrdinalIgnoreCase) && !workday) return false;
        if (string.Equals(def.dayType, "Weekend", StringComparison.OrdinalIgnoreCase) && workday) return false;
        if (string.Equals(def.reqStatus, "Sick", StringComparison.OrdinalIgnoreCase) && !sick) return false;
        return true;
    }

    private void BuildActivityRow(Transform list, ActivityDefinition def)
    {
        ActivityAvailability avail = ActivityExecutor.Instance.CheckAvailability(def.activityCode);
        ActivityOutcome preview = avail.isAvailable
            ? ActivityExecutor.Instance.PreviewOutcome(def.activityCode, def.GetFixedTargetNpcId())
            : null;

        DescribeEffects(def, preview, out string gain, out string cost);
        string meta = !avail.isAvailable ? avail.reason : DescribeSlot(def, avail.isForcedSlot);
        RowState baseState = avail.isAvailable ? RowState.Default : RowState.Locked;

        GameObject row = BuildRowVisual(list, def.activityName, meta, gain, cost, baseState);
        row.name = $"Row_{def.activityCode}";

        // Tombol tetap menerima klik saat terkunci agar alasannya muncul sebagai toast
        Button btn = row.AddComponent<Button>();
        btn.transition = Selectable.Transition.None;
        btn.targetGraphic = row.GetComponent<Image>();
        btn.onClick.AddListener(() =>
        {
            if (!avail.isAvailable)
            {
                if (HUDController.Instance != null) HUDController.Instance.ShowToastNotification(avail.reason);
                return;
            }
            HandleActivitySelected(def);
        });

        EventTrigger trigger = row.AddComponent<EventTrigger>();
        AddTrigger(trigger, EventTriggerType.PointerEnter, () =>
        {
            if (avail.isAvailable) ApplyRowState(row, RowState.Focus);
            if (HUDController.Instance == null) return;
            ActivityExecutor.Instance.BuildPredictiveTooltip(def.activityCode, 0, out string desc, out string tip);
            HUDController.Instance.ShowPredictiveTooltip(desc, tip);
            if (preview != null) HUDController.Instance.ShowStatPreview(preview);
        });
        AddTrigger(trigger, EventTriggerType.PointerExit, () =>
        {
            ApplyRowState(row, baseState);
            if (HUDController.Instance != null) HUDController.Instance.HidePredictiveTooltip();
        });
    }

    private static void AddTrigger(EventTrigger trigger, EventTriggerType type, Action action)
    {
        var entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(_ => action());
        trigger.triggers.Add(entry);
    }

    private static string DescribeSlot(ActivityDefinition def, bool forced)
    {
        if (forced) return "Wajib di blok ini";
        if (def.endsDay) return "Mengakhiri hari, sisa blok hangus";
        if (def.IsQuickAction) return "Aksi cepat, tidak memakai blok";
        if (string.Equals(def.guanxiTarget, "chosen", StringComparison.OrdinalIgnoreCase)) return "Pilih teman";
        if (def.acadChoice) return "Pilih Teori atau Praktik";
        return def.slotsUsed > 1 ? $"Pakai {def.slotsUsed} blok" : "Pakai 1 blok";
    }

    /// <summary>Hasil = delta positif, biaya = delta negatif. Tanpa pratinjau (terkunci) pakai nilai dasar katalog.</summary>
    public static void DescribeEffects(ActivityDefinition def, ActivityOutcome o, out string gain, out string cost)
    {
        int ph = o != null ? o.dPh : def.deltaPh;
        int mh = def.IsOuting ? 0 : o != null ? o.dMh : def.deltaMh;
        int lang = o != null ? o.dLang : def.deltaLang;
        int etiq = o != null ? o.dEtiq : def.deltaEtiq;
        int theory = o != null ? o.dTheory : def.deltaTheory;
        int practice = o != null ? o.dPractice : def.deltaPractice;
        int guanxi = o != null && o.npcDeltas.Count > 0 ? o.npcDeltas[0].deltaGuanxi : def.deltaGuanxi;

        var gains = new List<string>();
        var costs = new List<string>();
        void Add(string label, int v)
        {
            if (v > 0) gains.Add($"{label} {UITheme.Signed(v)}");
            else if (v < 0) costs.Add($"{label} {UITheme.Signed(v)}");
        }

        Add("Fisik", ph);
        Add("Mental", mh);
        Add("Bahasa", lang);
        Add("Etika", etiq);
        if (def.acadChoice)
        {
            int v = Mathf.Max(theory, practice);
            if (v > 0) gains.Add($"Teori/Praktik {UITheme.Signed(v)}");
        }
        else
        {
            Add("Teori", theory);
            Add("Praktik", practice);
        }
        if (def.GuanxiHint != null) gains.Add(def.GuanxiHint);
        else Add("Guanxi", guanxi);
        if (o != null && o.rumorReduction > 0) gains.Add($"Rumor {UITheme.Signed(-o.rumorReduction)}");
        if (o != null && o.dAppLiteracy > 0) gains.Add($"Aplikasi +{o.dAppLiteracy}");
        if (o != null && o.dSnackStock < 0) costs.Add($"Camilan {UITheme.Signed(o.dSnackStock)}");

        gain = gains.Count > 0 ? string.Join(" · ", gains) : def.endsDay ? "Sudah bugar" : "Interaksi cerita";
        cost = costs.Count > 0 ? string.Join(" · ", costs) : "Tanpa biaya";
    }

    // =========================================================
    // VISUAL BARIS & HEADER (statis: dipakai juga oleh IngameSceneBuilder untuk render pratinjau)
    // =========================================================
    public static GameObject BuildGroupHeader(Transform parent, string label)
    {
        GameObject go = CreateUI($"Header_{label}", parent);
        var hlg = go.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(16, 16, 10, 4);
        hlg.childControlWidth = hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;
        CreateText("Txt_Group", go.transform, label, UITheme.SizeCaption, UITheme.TextDim, false);
        return go;
    }

    public static GameObject BuildRowVisual(Transform parent, string title, string meta, string gain, string cost, RowState state)
    {
        GameObject row = CreateUI("Row", parent);
        Image bg = UITheme.StyleRounded(row.AddComponent<Image>(), Color.clear, 0.35f);
        bg.raycastTarget = true;

        var hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(16, 16, 12, 12);
        hlg.spacing = 16f;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childControlWidth = hlg.childControlHeight = true;
        hlg.childForceExpandWidth = hlg.childForceExpandHeight = false;

        GameObject left = CreateColumn("Kiri", row.transform, TextAnchor.UpperLeft);
        LayoutElement leftLe = left.AddComponent<LayoutElement>();
        leftLe.minWidth = 220f;
        leftLe.flexibleWidth = 1f;
        TextMeshProUGUI txtName = CreateText("Txt_Name", left.transform, title, UITheme.SizeLabel, UITheme.Text, true);
        txtName.textWrappingMode = TextWrappingModes.Normal;
        TextMeshProUGUI txtMeta = CreateText("Txt_Meta", left.transform, meta, UITheme.SizeCaption, UITheme.TextDim, false);
        txtMeta.textWrappingMode = TextWrappingModes.Normal;

        GameObject right = CreateColumn("Efek", row.transform, TextAnchor.UpperRight);
        LayoutElement rightLe = right.AddComponent<LayoutElement>();
        rightLe.minWidth = 160f;
        rightLe.preferredWidth = 250f;
        rightLe.flexibleWidth = 0f;
        TextMeshProUGUI txtGain = CreateText("Txt_Gain", right.transform, gain, UITheme.SizeBody, UITheme.Text, true);
        txtGain.alignment = TextAlignmentOptions.TopRight;
        txtGain.textWrappingMode = TextWrappingModes.Normal;
        TextMeshProUGUI txtCost = CreateText("Txt_Cost", right.transform, cost, UITheme.SizeCaption, UITheme.TextDim, false);
        txtCost.alignment = TextAlignmentOptions.TopRight;
        txtCost.textWrappingMode = TextWrappingModes.Normal;

        ApplyRowState(row, state);
        return row;
    }

    /// <summary>Fokus = permukaan naik + tepi aksen 2px; Terkunci = semua teks redup.</summary>
    public static void ApplyRowState(GameObject row, RowState state)
    {
        bool focus = state == RowState.Focus;
        row.GetComponent<Image>().color = focus ? UITheme.Raised : Color.clear;
        UITheme.SetOutline(row, UITheme.Accent, focus ? 2f : 0f);

        Color main = state == RowState.Locked ? UITheme.TextDim : UITheme.Text;
        foreach (string n in new[] { "Kiri/Txt_Name", "Efek/Txt_Gain" })
        {
            Transform t = row.transform.Find(n);
            if (t != null) t.GetComponent<TextMeshProUGUI>().color = main;
        }
    }

    private static GameObject CreateColumn(string name, Transform parent, TextAnchor align)
    {
        GameObject go = CreateUI(name, parent);
        var vlg = go.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 2f;
        vlg.childAlignment = align;
        vlg.childControlWidth = vlg.childControlHeight = true;
        vlg.childForceExpandWidth = vlg.childForceExpandHeight = false;
        return go;
    }

    // =========================================================
    // PEMILIHAN AKTIVITAS & SUB-PILIHAN
    // =========================================================
    private void HandleActivitySelected(ActivityDefinition def)
    {
        string code = def.activityCode.ToUpperInvariant();

        // 1. Outing Akhir Pekan (SO-07) -> jalankan lewat PhoneOutingManager / UI Ponsel
        if (code == "SO-07")
        {
            CloseMenu();
            if (PhoneUIController.Instance != null)
            {
                PhoneUIController.Instance.BukaPhone();
                PhoneUIController.Instance.SetScreenState(PhoneScreenState.OutingApp);
            }
            else
            {
                ActivityExecutor.Instance.TryExecute("SO-07");
            }
            return;
        }

        // 2. Izin WeChat ke Laoshi (IZ-01) -> Penyusun Pesan WeChat
        if (code == "IZ-01")
        {
            bool isNight = GameManager.Instance != null && GameManager.Instance.currentTimeBlock == TimeBlock.Malam;
            WeChatComposerUI.Instance.Open(isNight, isIzin: true, choices =>
            {
                ActivityExecutor.Instance.TryExecute("IZ-01", npcId: 101, choice: new ActivityChoice
                {
                    targetNpcId = 101,
                    weChatChoices = choices
                });
                CloseMenu();
            });
            return;
        }

        // 3. Belajar Aplikasi Lokal (UR-05) -> Pilih 1 dari 4 aplikasi yang belum dipelajari
        if (code == "UR-05")
        {
            var state = ActivityExecutor.Instance.BuildRuntimeState();
            var unlearned = state.GetUnlearnedApps();
            var items = new List<(string label, Action onPick)>();
            foreach (string app in unlearned)
            {
                string captured = app;
                items.Add(($"Pelajari {captured} (Aplikasi +1)", () =>
                {
                    ActivityExecutor.Instance.TryExecute("UR-05", choice: new ActivityChoice { appNameToLearn = captured });
                    CloseMenu();
                }));
            }
            OpenPicker("Pilih aplikasi lokal", items);
            return;
        }

        // 4. Urusan dengan opsi pendamping (UR-01 & UR-04)
        if (string.Equals(def.reqAlt, "companion", StringComparison.OrdinalIgnoreCase))
        {
            var cfg = ActivityCatalog.Instance.Config;
            int lpReq = ActivityRules.GetEffectiveLpGate(def, cfg);
            int curLp = PlayerStats.Instance != null ? PlayerStats.Instance.languageProficiency : 0;

            var items = new List<(string label, Action onPick)>
            {
                ($"Pergi sendiri (Bahasa {curLp}/{lpReq})", () =>
                {
                    ActivityExecutor.Instance.TryExecute(def.activityCode, choice: new ActivityChoice { companionNpcId = 0 });
                    CloseMenu();
                })
            };

            if (SocialManager.Instance != null)
            {
                foreach (var rel in SocialManager.Instance.relations)
                {
                    if (rel.npcId == 101 || rel.affectionState < 0) continue; // Pendamping teman/senior yang sudah dikenal (bukan dosen)
                    int cid = rel.npcId;
                    string tag = rel.guanxiScore >= cfg.CompanionMinGuanxi ? "memenuhi" : $"butuh Guanxi {cfg.CompanionMinGuanxi}";
                    items.Add(($"Ajak {rel.npcName} (Guanxi {rel.guanxiScore}, {tag})", () =>
                    {
                        ActivityExecutor.Instance.TryExecute(def.activityCode, choice: new ActivityChoice { companionNpcId = cid });
                        CloseMenu();
                    }));
                }
            }

            OpenPicker($"{def.activityName}: pilih pendamping", items);
            return;
        }

        // 5. Belajar Mandiri (AK-03): pilih Teori (AT) atau Praktik (AP)
        if (def.acadChoice && string.Equals(def.guanxiTarget, "none", StringComparison.OrdinalIgnoreCase))
        {
            OpenAcadPicker(def.activityName, isPractical =>
            {
                ActivityExecutor.Instance.TryExecute(def.activityCode, choice: new ActivityChoice { choosePractical = isPractical });
                CloseMenu();
            });
            return;
        }

        // 6. Aktivitas Sosial dengan target NPC pilihan (SO-01..SO-06, SO-08, SO-09)
        if (string.Equals(def.guanxiTarget, "chosen", StringComparison.OrdinalIgnoreCase))
        {
            OpenNpcPicker(def);
            return;
        }

        // 7. Aktivitas langsung tanpa sub-pilihan
        bool ok = ActivityExecutor.Instance.TryExecute(def.activityCode);
        if (ok)
        {
            if (def.slotsUsed > 0 || def.endsDay) CloseMenu();
            else RefreshList();
        }
    }

    private void OpenNpcPicker(ActivityDefinition def)
    {
        var items = new List<(string label, Action onPick)>();
        var cfg = ActivityCatalog.Instance.Config;

        if (SocialManager.Instance != null)
        {
            foreach (var rel in SocialManager.Instance.relations)
            {
                // Cek apakah sudah dikenal (affectionState >= 0) & untuk SO-02 cek batas 1x/NPC/hari
                if (rel.affectionState < 0) continue;
                int npcId = rel.npcId;
                bool isPhoneCall = string.Equals(def.activityCode, "SO-09", StringComparison.OrdinalIgnoreCase);
                if (isPhoneCall && npcId == 101) continue; // dosen tidak ditelepon larut malam

                if (string.Equals(def.activityCode, "SO-02", StringComparison.OrdinalIgnoreCase) &&
                    ActivityExecutor.Instance.HasGreetedNpcToday(npcId))
                {
                    continue;
                }

                int curDay = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
                bool isAwayForMeet = !isPhoneCall &&
                    !string.Equals(def.activityCode, "SO-02", StringComparison.OrdinalIgnoreCase) &&
                    NpcPresence.IsAway(npcId, curDay);
                string awayTag = isAwayForMeet ? " · sedang pulang kampung" : "";
                string awkwardTag = rel.lonelinessMeter >= cfg.LnAwkward ? " · canggung, hasil ×0,5" : "";
                string so02Tag = "";
                if (string.Equals(def.activityCode, "SO-02", StringComparison.OrdinalIgnoreCase))
                {
                    bool effective = SocialRules.IsSo02Effective(rel.daysSinceLastInteract, cfg);
                    int gain = effective ? SocialRules.So02GuanxiGain(rel.guanxiScore, def.deltaGuanxi, cfg) : 0;
                    so02Tag = gain > 0 ? $" · Guanxi {UITheme.Signed(gain)}" : effective ? " · sudah dekat, Guanxi tetap" : " · baru dihubungi, Guanxi tetap";
                }
                string label = $"{rel.npcName} (Guanxi {rel.guanxiScore}){so02Tag}{awkwardTag}{awayTag}";

                items.Add((label, () =>
                {
                    // SO-02 ke Xiang Bai (101) -> Penyusun Pesan WeChat
                    if (string.Equals(def.activityCode, "SO-02", StringComparison.OrdinalIgnoreCase) && npcId == 101)
                    {
                        bool isNight = GameManager.Instance != null && GameManager.Instance.currentTimeBlock == TimeBlock.Malam;
                        WeChatComposerUI.Instance.Open(isNight, isIzin: false, wc =>
                        {
                            ActivityExecutor.Instance.TryExecute("SO-02", npcId: 101, choice: new ActivityChoice
                            {
                                targetNpcId = 101,
                                weChatChoices = wc
                            });
                            RefreshList();
                        });
                    }
                    else if (def.acadChoice)
                    {
                        // SO-04: pilih AT atau AP setelah pilih NPC
                        OpenAcadPicker($"{def.activityName} ({rel.npcName})", isPractical =>
                        {
                            ActivityExecutor.Instance.TryExecute(def.activityCode, npcId: npcId, choice: new ActivityChoice
                            {
                                targetNpcId = npcId,
                                choosePractical = isPractical
                            });
                            CloseMenu();
                        });
                    }
                    else
                    {
                        bool ok = ActivityExecutor.Instance.TryExecute(def.activityCode, npcId: npcId);
                        if (ok)
                        {
                            if (def.slotsUsed > 0) CloseMenu();
                            else RefreshList();
                        }
                    }
                }));
            }
        }

        if (items.Count == 0)
        {
            if (HUDController.Instance != null) HUDController.Instance.ShowToastNotification("Tidak ada teman yang bisa diajak hari ini.");
            return;
        }

        OpenPicker($"{def.activityName}: pilih teman", items);
    }

    private void OpenAcadPicker(string title, Action<bool> onPickedPractical)
    {
        var items = new List<(string label, Action onPick)>
        {
            ("Fokus Teori", () => onPickedPractical?.Invoke(false)),
            ("Fokus Praktik", () => onPickedPractical?.Invoke(true))
        };
        OpenPicker($"{title}: pilih fokus", items);
    }

    private void OpenPicker(string title, List<(string label, Action onPick)> items)
    {
        if (HUDController.Instance != null) HUDController.Instance.HidePredictiveTooltip();
        EnsurePickerBuilt();
        _txtPickerTitle.text = title;
        foreach (Transform c in _pickerListContent) Destroy(c.gameObject);

        foreach (var item in items)
        {
            var captured = item.onPick;
            Button btn = CreateButton("PickBtn", _pickerListContent, item.label, true);
            btn.onClick.AddListener(() =>
            {
                ClosePickers();
                captured?.Invoke();
            });
        }

        _pickerModal.SetActive(true);
        _pickerModal.transform.SetAsLastSibling();
    }

    private void EnsurePickerBuilt()
    {
        if (_pickerModal != null) return;

        Canvas canvas = GetComponentInParent<Canvas>() ?? FindFirstObjectByType<Canvas>();
        Transform parent = canvas != null ? canvas.transform : transform;

        _pickerModal = CreateUI("Panel_ActivityChoicePicker", parent);
        StretchFull(_pickerModal.GetComponent<RectTransform>());
        _pickerModal.AddComponent<Image>().color = UITheme.Scrim;

        GameObject card = CreateUI("Card", _pickerModal.transform);
        var rtCard = card.GetComponent<RectTransform>();
        rtCard.anchorMin = rtCard.anchorMax = rtCard.pivot = new Vector2(0.5f, 0.5f);
        rtCard.sizeDelta = new Vector2(560f, 0f);
        UITheme.StyleRounded(card.AddComponent<Image>(), UITheme.Base, 0.3f);
        UITheme.SetOutline(card, UITheme.Line, 1f);

        var vlg = card.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(28, 28, 24, 24);
        vlg.spacing = 12f;
        vlg.childControlWidth = vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        var csf = card.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        _txtPickerTitle = CreateText("Txt_PickerTitle", card.transform, "Pilih", UITheme.SizeTitle, UITheme.Text, true);
        _txtPickerTitle.textWrappingMode = TextWrappingModes.Normal;

        GameObject list = CreateUI("List", card.transform);
        var listVlg = list.AddComponent<VerticalLayoutGroup>();
        listVlg.spacing = 8f;
        listVlg.childControlWidth = listVlg.childControlHeight = true;
        listVlg.childForceExpandWidth = true;
        listVlg.childForceExpandHeight = false;
        _pickerListContent = list.transform;

        Button cancel = CreateButton("Btn_PickerCancel", card.transform, "Batal", false);
        cancel.onClick.AddListener(ClosePickers);

        _pickerModal.SetActive(false);
    }

    // =========================================================
    // UTIL
    // =========================================================
    private static GameObject CreateUI(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float size, Color color, bool bold)
    {
        GameObject go = CreateUI(name, parent);
        TextMeshProUGUI tmp = UITheme.Label(go.AddComponent<TextMeshProUGUI>(), size, color, bold);
        tmp.text = text;
        tmp.alignment = TextAlignmentOptions.TopLeft;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        return tmp;
    }

    /// <summary>Primer = permukaan naik; sekunder (Batal) = isi garis redup.</summary>
    private static Button CreateButton(string name, Transform parent, string label, bool primary)
    {
        GameObject go = CreateUI(name, parent);
        Image img = UITheme.StyleRounded(go.AddComponent<Image>(), primary ? UITheme.Raised : UITheme.Line, 0.35f);
        img.raycastTarget = true;

        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        var hlg = go.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(18, 18, 12, 12);
        hlg.childControlWidth = hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;

        TextMeshProUGUI txt = CreateText("Txt", go.transform, label, UITheme.SizeBody, primary ? UITheme.Text : UITheme.TextDim, primary);
        txt.textWrappingMode = TextWrappingModes.Normal;
        txt.alignment = primary ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center;
        return btn;
    }
}
