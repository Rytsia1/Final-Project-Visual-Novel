using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using Tokimemo.Simulation;

/// <summary>
/// Menu katalog aktivitas dinamis (seluruh 25 aktivitas survei + SO-90) per kategori & blok waktu,
/// lengkap dengan tombol abu-abu + alasan terkunci di tooltip prediktif, pemilih NPC, pemilih AT/AP,
/// pemilih aplikasi lokal (UR-05), pemilih pendamping (UR-01/UR-04), serta prompt Izin saat Sakit.
/// Dibangun otomatis pada Canvas bila belum terpasang di scene.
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

    private static readonly string[] CATEGORIES = { "Semua", "Akademik", "Sosial", "Pemulihan", "Urusan", "Izin" };

    private GameObject _catalogPanel;
    private Transform _listContent;
    private TextMeshProUGUI _txtHeaderInfo;
    private readonly Dictionary<string, Button> _tabButtons = new Dictionary<string, Button>();
    private string _activeCategory = "Semua";

    // Modal pemilih serbaguna (NPC / AT-AP / Aplikasi / Pendamping)
    private GameObject _pickerModal;
    private TextMeshProUGUI _txtPickerTitle;
    private Transform _pickerListContent;

    private static readonly Color COL_PANEL = new Color(0.10f, 0.12f, 0.22f, 0.96f);
    private static readonly Color COL_ROW_OK = new Color(0.17f, 0.21f, 0.34f, 0.95f);
    private static readonly Color COL_ROW_LOCKED = new Color(0.11f, 0.12f, 0.18f, 0.72f);
    private static readonly Color COL_ROW_FORCED = new Color(0.32f, 0.24f, 0.14f, 0.96f);
    private static readonly Color COL_TAB_ON = new Color(0.24f, 0.54f, 0.76f, 1f);
    private static readonly Color COL_TAB_OFF = new Color(0.16f, 0.19f, 0.30f, 1f);

    void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(this);
    }

    public bool IsOpen => _catalogPanel != null && _catalogPanel.activeSelf;

    public void ToggleMenu()
    {
        EnsureBuilt();
        if (_catalogPanel.activeSelf) CloseMenu();
        else OpenMenu(_activeCategory);
    }

    public void OpenMenu(string category = null)
    {
        EnsureBuilt();
        if (!string.IsNullOrEmpty(category)) _activeCategory = category;
        _catalogPanel.SetActive(true);
        _catalogPanel.transform.SetAsLastSibling();
        RefreshList();
    }

    public void CloseMenu()
    {
        if (_catalogPanel != null) _catalogPanel.SetActive(false);
        ClosePicker();
        if (HUDController.Instance != null) HUDController.Instance.HidePredictiveTooltip();
    }

    public void ShowSickIzinPrompt()
    {
        OpenMenu("Izin");
    }

    public void RefreshIfOpen()
    {
        if (IsOpen) RefreshList();
    }

    public void RefreshList()
    {
        if (_catalogPanel == null || _listContent == null) return;

        foreach (Transform child in _listContent) Destroy(child.gameObject);

        // Sorot tab aktif
        foreach (var kv in _tabButtons)
        {
            if (kv.Value != null && kv.Value.targetGraphic != null)
            {
                kv.Value.targetGraphic.color = kv.Key == _activeCategory ? COL_TAB_ON : COL_TAB_OFF;
            }
        }

        if (GameManager.Instance != null && _txtHeaderInfo != null)
        {
            var cal = CalendarModifiers.For(GameManager.Instance.currentDay, ActivityCatalog.Instance.Config);
            string calStr = cal.activePeriods == "Normal" ? "" : $"  |  {cal.activePeriods}";
            _txtHeaderInfo.text = $"{GameManager.Instance.GetFormattedDay()} — {GameManager.Instance.currentTimeBlock}{calStr}";
        }

        List<ActivityDefinition> defs = ActivityCatalog.Instance.GetByCategory(_activeCategory);
        foreach (var def in defs)
        {
            BuildActivityRow(def);
        }
    }

    private void BuildActivityRow(ActivityDefinition def)
    {
        var avail = ActivityExecutor.Instance.CheckAvailability(def.activityCode);

        GameObject row = CreateUI($"Row_{def.activityCode}", _listContent);
        var rt = row.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(0f, 62f);

        var img = row.AddComponent<Image>();
        img.color = avail.isForcedSlot ? COL_ROW_FORCED : (avail.isAvailable ? COL_ROW_OK : COL_ROW_LOCKED);

        var btn = row.AddComponent<Button>();
        btn.targetGraphic = img;
        // Tetap aktifkan raycast agar EventTrigger hover tetap menampilkan alasan terkunci
        btn.onClick.AddListener(() =>
        {
            if (!avail.isAvailable)
            {
                if (HUDController.Instance != null) HUDController.Instance.ShowToastNotification(avail.reason);
                return;
            }
            HandleActivitySelected(def);
        });

        var hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(14, 14, 6, 6);
        hlg.spacing = 10f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;

        Color textCol = avail.isAvailable ? Color.white : new Color(0.60f, 0.63f, 0.72f, 0.85f);

        var txtCode = CreateText("Code", row.transform, def.activityCode, 16f, avail.isAvailable ? new Color(1f, 0.82f, 0.55f) : textCol, true);
        AddLayout(txtCode.gameObject, 68f);

        string subInfo = avail.isAvailable
            ? (avail.isForcedSlot ? "[WAJIB BLOK INI]" : $"[{def.category}]")
            : $"[TERKUNCI: {avail.reason}]";
        var txtName = CreateText("Name", row.transform, $"{def.activityName}\n<size=13><color=#B8C4DD>{subInfo}</color></size>", 17f, textCol, true);
        var leName = txtName.gameObject.AddComponent<LayoutElement>();
        leName.flexibleWidth = 1f;

        string slotTag = def.endsDay ? "Akhiri Hari" : (def.slotsUsed == 0 ? "Aksi Cepat" : $"{def.slotsUsed} Slot");
        var txtSlot = CreateText("Slot", row.transform, slotTag, 14f, textCol, false);
        txtSlot.alignment = TextAlignmentOptions.MidlineRight;
        AddLayout(txtSlot.gameObject, 95f);

        AddHoverTooltip(row, def.activityCode);
    }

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
                items.Add(($"Pelajari {captured} (AL +1)", () =>
                {
                    ActivityExecutor.Instance.TryExecute("UR-05", choice: new ActivityChoice { appNameToLearn = captured });
                    CloseMenu();
                }));
            }
            OpenPicker("Pilih Aplikasi Lokal (UR-05)", items);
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
                ($"Pergi Sendiri (Bahasa {curLp}/{lpReq})", () =>
                {
                    ActivityExecutor.Instance.TryExecute(def.activityCode, choice: new ActivityChoice { companionNpcId = 0 });
                    CloseMenu();
                })
            };

            if (SocialManager.Instance != null)
            {
                foreach (var rel in SocialManager.Instance.relations)
                {
                    if (rel.npcId == 101) continue; // Pendamping teman/senior (bukan dosen)
                    int cid = rel.npcId;
                    string tag = rel.guanxiScore >= cfg.CompanionMinGuanxi ? "MEMENUHI" : $"GX < {cfg.CompanionMinGuanxi}";
                    items.Add(($"Ajak {rel.npcName} (GX {rel.guanxiScore} — {tag})", () =>
                    {
                        ActivityExecutor.Instance.TryExecute(def.activityCode, choice: new ActivityChoice { companionNpcId = cid });
                        CloseMenu();
                    }));
                }
            }

            OpenPicker($"{def.activityName} — Pilih Pendamping", items);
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

        // 6. Aktivitas Sosial dengan target NPC pilihan (SO-01..SO-06)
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

                if (string.Equals(def.activityCode, "SO-02", StringComparison.OrdinalIgnoreCase) &&
                    ActivityExecutor.Instance.HasGreetedNpcToday(npcId))
                {
                    continue;
                }

                string awkwardTag = rel.lonelinessMeter >= cfg.LnAwkward ? " [Canggung x0.5]" : "";
                string label = $"{rel.npcName} (GX {rel.guanxiScore}, LN {rel.lonelinessMeter}){awkwardTag}";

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
            if (HUDController.Instance != null) HUDController.Instance.ShowToastNotification("Tidak ada target NPC yang tersedia hari ini.");
            return;
        }

        OpenPicker($"{def.activityName} — Pilih Rekan", items);
    }

    private void OpenAcadPicker(string title, Action<bool> onPickedPractical)
    {
        var items = new List<(string label, Action onPick)>
        {
            ("Fokus Teori (AT)", () => onPickedPractical?.Invoke(false)),
            ("Fokus Praktik (AP)", () => onPickedPractical?.Invoke(true))
        };
        OpenPicker($"{title} — Pilih Fokus", items);
    }

    private void OpenPicker(string title, List<(string label, Action onPick)> items)
    {
        EnsureBuilt();
        _txtPickerTitle.text = title;
        foreach (Transform c in _pickerListContent) Destroy(c.gameObject);

        foreach (var item in items)
        {
            var captured = item.onPick;
            Button btn = CreateButton("PickBtn", _pickerListContent, item.label, new Color(0.20f, 0.28f, 0.44f));
            btn.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 46f);
            btn.onClick.AddListener(() =>
            {
                ClosePicker();
                captured?.Invoke();
            });
        }

        _pickerModal.SetActive(true);
        _pickerModal.transform.SetAsLastSibling();
    }

    private void ClosePicker()
    {
        if (_pickerModal != null) _pickerModal.SetActive(false);
    }

    private void AddHoverTooltip(GameObject target, string activityCode)
    {
        var trigger = target.GetComponent<EventTrigger>() ?? target.AddComponent<EventTrigger>();
        trigger.triggers.Clear();

        var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enter.callback.AddListener(_ =>
        {
            if (HUDController.Instance != null && ActivityExecutor.Instance != null)
            {
                ActivityExecutor.Instance.BuildPredictiveTooltip(activityCode, 0, out string desc, out string preview);
                HUDController.Instance.ShowPredictiveTooltip(desc, preview);
            }
        });
        trigger.triggers.Add(enter);

        var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exit.callback.AddListener(_ =>
        {
            if (HUDController.Instance != null) HUDController.Instance.HidePredictiveTooltip();
        });
        trigger.triggers.Add(exit);
    }

    private void EnsureBuilt()
    {
        if (_catalogPanel != null) return;

        Canvas canvas = GetComponentInParent<Canvas>() ?? FindFirstObjectByType<Canvas>();
        Transform parent = canvas != null ? canvas.transform : transform;

        // 1. Panel Katalog Aktivitas (tengah layar, nyaman dibaca di 1920x1080)
        _catalogPanel = CreateUI("Panel_DynamicActivityCatalog", parent);
        var rtPanel = _catalogPanel.GetComponent<RectTransform>();
        rtPanel.anchorMin = rtPanel.anchorMax = rtPanel.pivot = new Vector2(0.5f, 0.5f);
        rtPanel.anchoredPosition = new Vector2(0f, -35f);
        rtPanel.sizeDelta = new Vector2(920f, 740f);
        _catalogPanel.AddComponent<Image>().color = COL_PANEL;

        var vlg = _catalogPanel.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(22, 22, 18, 18);
        vlg.spacing = 10f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;

        // Top Bar
        GameObject topBar = CreateUI("TopBar", _catalogPanel.transform);
        topBar.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 40f);
        var topHlg = topBar.AddComponent<HorizontalLayoutGroup>();
        topHlg.spacing = 10f;
        topHlg.childControlWidth = true;
        topHlg.childControlHeight = true;
        topHlg.childForceExpandWidth = false;

        var title = CreateText("Txt_Title", topBar.transform, "KATALOG AKTIVITAS HARIAN", 22f, Color.white, true);
        title.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

        Button btnClose = CreateButton("Btn_Close", topBar.transform, "Tutup (X)", new Color(0.52f, 0.22f, 0.25f));
        AddLayout(btnClose.gameObject, 120f);
        btnClose.onClick.AddListener(CloseMenu);

        _txtHeaderInfo = CreateText("Txt_HeaderInfo", _catalogPanel.transform, "HARI 01 - SENIN", 15f, new Color(1f, 0.84f, 0.58f), false);
        _txtHeaderInfo.rectTransform.sizeDelta = new Vector2(0f, 24f);

        // Tabs Bar
        GameObject tabsBar = CreateUI("TabsBar", _catalogPanel.transform);
        tabsBar.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 40f);
        var tabHlg = tabsBar.AddComponent<HorizontalLayoutGroup>();
        tabHlg.spacing = 6f;
        tabHlg.childControlWidth = true;
        tabHlg.childControlHeight = true;
        tabHlg.childForceExpandWidth = true;

        foreach (string cat in CATEGORIES)
        {
            string captured = cat;
            Button tab = CreateButton("Tab_" + cat, tabsBar.transform, cat, COL_TAB_OFF);
            tab.onClick.AddListener(() =>
            {
                _activeCategory = captured;
                RefreshList();
            });
            _tabButtons[cat] = tab;
        }

        // ScrollView daftar aktivitas
        GameObject scrollGO = CreateUI("ScrollView_Activities", _catalogPanel.transform);
        var leScroll = scrollGO.AddComponent<LayoutElement>();
        leScroll.preferredHeight = 560f;
        leScroll.flexibleHeight = 1f;
        scrollGO.AddComponent<Image>().color = new Color(0.06f, 0.08f, 0.14f, 0.85f);
        var sr = scrollGO.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.scrollSensitivity = 32f;

        GameObject viewport = CreateUI("Viewport", scrollGO.transform);
        StretchFull(viewport.GetComponent<RectTransform>(), 6f);
        viewport.AddComponent<RectMask2D>();
        sr.viewport = viewport.GetComponent<RectTransform>();

        GameObject content = CreateUI("Content", viewport.transform);
        var rtContent = content.GetComponent<RectTransform>();
        rtContent.anchorMin = new Vector2(0f, 1f);
        rtContent.anchorMax = new Vector2(1f, 1f);
        rtContent.pivot = new Vector2(0.5f, 1f);
        rtContent.offsetMin = rtContent.offsetMax = Vector2.zero;
        var cVlg = content.AddComponent<VerticalLayoutGroup>();
        cVlg.spacing = 8f;
        cVlg.padding = new RectOffset(6, 6, 6, 6);
        cVlg.childControlWidth = true;
        cVlg.childControlHeight = false;
        cVlg.childForceExpandWidth = true;
        var csf = content.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        sr.content = rtContent;
        _listContent = content.transform;

        _catalogPanel.SetActive(false);

        // 2. Modal Pemilih Serbaguna
        _pickerModal = CreateUI("Panel_ActivityChoicePicker", parent);
        StretchFull(_pickerModal.GetComponent<RectTransform>());
        _pickerModal.AddComponent<Image>().color = new Color(0.02f, 0.03f, 0.06f, 0.72f);

        GameObject pCard = CreateUI("Card", _pickerModal.transform);
        var rtPCard = pCard.GetComponent<RectTransform>();
        rtPCard.anchorMin = rtPCard.anchorMax = rtPCard.pivot = new Vector2(0.5f, 0.5f);
        rtPCard.sizeDelta = new Vector2(560f, 400f);
        pCard.AddComponent<Image>().color = COL_PANEL;

        var pVlg = pCard.AddComponent<VerticalLayoutGroup>();
        pVlg.padding = new RectOffset(22, 22, 18, 18);
        pVlg.spacing = 10f;
        pVlg.childControlWidth = true;
        pVlg.childControlHeight = false;
        pVlg.childForceExpandWidth = true;

        _txtPickerTitle = CreateText("Txt_PickerTitle", pCard.transform, "Pilih Opsi", 20f, Color.white, true);
        _txtPickerTitle.rectTransform.sizeDelta = new Vector2(0f, 32f);

        GameObject pList = CreateUI("List", pCard.transform);
        var pListVlg = pList.AddComponent<VerticalLayoutGroup>();
        pListVlg.spacing = 8f;
        pListVlg.childControlWidth = true;
        pListVlg.childControlHeight = false;
        pListVlg.childForceExpandWidth = true;
        pList.AddComponent<LayoutElement>().preferredHeight = 260f;
        _pickerListContent = pList.transform;

        Button btnPickCancel = CreateButton("Btn_PickerCancel", pCard.transform, "Batal", new Color(0.45f, 0.22f, 0.24f));
        btnPickCancel.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 42f);
        btnPickCancel.onClick.AddListener(ClosePicker);

        _pickerModal.SetActive(false);
    }

    private static GameObject CreateUI(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void StretchFull(RectTransform rt, float pad = 0f)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(pad, pad);
        rt.offsetMax = new Vector2(-pad, -pad);
    }

    private static void AddLayout(GameObject go, float width)
    {
        var le = go.AddComponent<LayoutElement>();
        le.preferredWidth = width;
        le.minWidth = width;
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float size, Color color, bool bold)
    {
        GameObject go = CreateUI(name, parent);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        if (bold) tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Button CreateButton(string name, Transform parent, string label, Color bg)
    {
        GameObject go = CreateUI(name, parent);
        var img = go.AddComponent<Image>();
        img.color = bg;
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        var txt = CreateText("Txt", go.transform, label, 15f, Color.white, true);
        StretchFull(txt.rectTransform, 4f);
        txt.alignment = TextAlignmentOptions.Center;
        return btn;
    }
}
