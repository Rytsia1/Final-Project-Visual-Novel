#if UNITY_EDITOR
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

/// <summary>
/// Membangun HUD rumah + kotak dialog di SampleScene sesuai remodel Figma "Tokimeki-TA — UI Remodel":
/// panel kiri (waktu, blok, status berkelompok, utilitas), panel kanan (daftar aktivitas inline),
/// kotak dialog navy dengan name tag aksen dan pilihan bernomor di atas kotak.
/// Nama root lama (Panel_TopStats, Panel_Calendar, Panel_ActivityGrid, Btn_OpenPhone, Btn_Home,
/// Panel_PredictiveTooltip, Panel_DialogueBox) dipertahankan karena dicari by-name oleh GameManager/HUDController.
/// </summary>
public static class IngameSceneBuilder
{
    private const string SCENE_PATH = "Assets/Scenes/SampleScene.unity";
    private const string PREFAB_OPTION_PATH = "Assets/Prefabs/OptionButtonPrefab.prefab";
    private const string PREFAB_OPTION_ALT_PATH = "Assets/Prefabs/Btn_DialogueOption_Prefab.prefab";

    // Di bawah Resources agar GameManager bisa memuatnya saat runtime di build (Resources.Load).
    private const string BG_BEDROOM_PATH = "Assets/Resources/Textures/ingame_bedroom_bg.jpg";
    private const string BG_HALLWAY_PATH = "Assets/Resources/Textures/dialogue_hallway_sunset_bg.jpg";
    private const string BG_CAMPUS_GATE_PATH = "Assets/Resources/Textures/campus_gate_bg.jpg";
    private const string CHARA_GIRL_PATH = "Assets/Textures/chara_girl_sprite.png";

    private const float PANEL_MARGIN = 48f;
    private const float LEFT_WIDTH = 406f;
    private const float RIGHT_WIDTH = 620f;

    [MenuItem("Game Debug/Build Ingame Home Scene (Ver 1)")]
    public static void BuildHomeMenu()
    {
        BuildIngameScene();
    }

    public static void BuildIngameScene()
    {
        Debug.Log("<color=cyan>=== MEMULAI PEMBANGUNAN INGAME HOME SCENE (REMODEL) ===</color>");

        ConfigureAllTextures();
        UIThemeEditor.FontSet F = UIThemeEditor.Fonts();
        Sprite round = UIThemeEditor.RoundedSprite();
        UITheme.RoundedSprite = round;

        GameObject optPrefab = CreateOrUpdateOptionPrefab(F);

        var scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);
        Camera cam = EnsureCamera();

        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        GameObject canvasGO = canvas != null ? canvas.gameObject : new GameObject("Canvas");
        if (canvas == null)
        {
            canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasGO.AddComponent<GraphicRaycaster>();
        }

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        string[] oldPanels = { "Img_Background", "Img_TopGradient", "Img_BottomGradient", "Btn_Home", "Btn_Back",
                               "Img_Character", "Panel_TopStats", "Panel_Calendar", "Panel_ActivityGrid", "Btn_OpenPhone",
                               "Panel_DialogueBox", "Panel_PredictiveTooltip", "Panel_PhoneScreen",
                               "Img_VignetteLeft", "Img_VignetteRight", "Img_ChoiceScrim", "Panel_StatusEffectStrip",
                               "Btn_OpenActivityCatalog", "Panel_DynamicActivityCatalog", "Panel_ActivityChoicePicker",
                               "Panel_ToastNotification" };
        foreach (var name in oldPanels)
        {
            Transform t = canvasGO.transform.Find(name);
            if (t != null) Object.DestroyImmediate(t.gameObject);
        }

        // Tombol aktivitas klasik sudah diganti daftar inline; handler lamanya tidak punya target lagi
        ActivityButtonHandler oldHandler = canvasGO.GetComponent<ActivityButtonHandler>();
        if (oldHandler != null) Object.DestroyImmediate(oldHandler);

        // Background kamar fullscreen (tanpa vignette: panel solid sudah cukup untuk keterbacaan)
        GameObject bgGO = CreateUIObject("Img_Background", canvasGO.transform);
        bgGO.transform.SetAsFirstSibling();
        StretchFull(bgGO.GetComponent<RectTransform>());
        Image imgBg = bgGO.AddComponent<Image>();
        imgBg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BG_BEDROOM_PATH);
        imgBg.color = Color.white;
        imgBg.raycastTarget = false;

        HUDController hud = canvasGO.GetComponent<HUDController>();
        if (hud == null) hud = canvasGO.AddComponent<HUDController>();
        DynamicActivityMenuUI activityMenu = canvasGO.GetComponent<DynamicActivityMenuUI>();
        if (activityMenu == null) activityMenu = canvasGO.AddComponent<DynamicActivityMenuUI>();
        if (canvasGO.GetComponent<WeChatComposerUI>() == null) canvasGO.AddComponent<WeChatComposerUI>();

        hud.roundedSprite = round;
        BuildStatusPanel(canvasGO.transform, F, hud);
        BuildActivityPanel(canvasGO.transform, F, hud, activityMenu);
        BuildTooltip(canvasGO.transform, F, hud);

        // Peredup pilihan: sibling tepat sebelum kotak dialog (DialogueUIController memindahkannya saat aktif)
        GameObject scrimGO = CreateUIObject("Img_ChoiceScrim", canvasGO.transform);
        StretchFull((RectTransform)scrimGO.transform);
        Image scrim = scrimGO.AddComponent<Image>();
        scrim.color = UITheme.Scrim;
        scrim.raycastTarget = false;
        scrimGO.SetActive(false);

        Button btnDialogueClick, btnAuto, btnSkip, btnBacklog;
        TextMeshProUGUI txtSpeaker, txtContent;
        GameObject nextIndicator;
        Transform optionsContainer;
        GameObject panelDialogue = BuildDialogueBox(canvasGO.transform, F,
            out btnDialogueClick, out txtSpeaker, out txtContent, out nextIndicator, out optionsContainer,
            out btnAuto, out btnSkip, out btnBacklog);
        panelDialogue.SetActive(true);

        DialogueUIController dlg = panelDialogue.GetComponent<DialogueUIController>();
        if (dlg == null) dlg = panelDialogue.AddComponent<DialogueUIController>();
        dlg.dialoguePanel = panelDialogue;
        dlg.btnDialogueBoxClick = btnDialogueClick;
        dlg.txtSpeakerName = txtSpeaker;
        dlg.txtDialogueContent = txtContent;
        dlg.nextIndicator = nextIndicator;
        dlg.optionsContainer = optionsContainer;
        dlg.optionButtonPrefab = optPrefab;
        dlg.choiceScrim = scrimGO;
        dlg.btnAuto = btnAuto;
        dlg.btnSkip = btnSkip;
        dlg.btnBacklog = btnBacklog;
        dlg.btnConfig = null; // tombol Config lama tidak punya aksi di dalam game; dihapus daripada jadi tombol mati
        dlg.imgCharacter = null; // dibuat saat runtime oleh DialogueUIController.EnsureCharacterImage

        // Jendela Log (riwayat dialog) & Status Relasi di atas kotak dialog dan HUD
        CanvasHierarchyBuilder.BuildDialogueBacklogModal(canvasGO, dlg);
        CanvasHierarchyBuilder.BuildSocialStatusWindowUI(canvasGO, hud, hud.btnOpenSocialWindow);

        // Bersihkan entri dummy backlog yang sempat terserialisasi di scene
        DialogueBacklogManager backlogMgr = Object.FindFirstObjectByType<DialogueBacklogManager>(FindObjectsInactive.Include);
        if (backlogMgr != null && backlogMgr.historyList != null && backlogMgr.historyList.Count > 0)
        {
            backlogMgr.historyList.Clear();
            EditorUtility.SetDirty(backlogMgr);
        }

        // Pastikan Panel_SmartphoneRoot (jika ada) berada di lapisan paling depan tapi default inactive
        Transform phoneRoot = canvasGO.transform.Find("Panel_SmartphoneRoot");
        if (phoneRoot != null)
        {
            phoneRoot.gameObject.SetActive(false);
            phoneRoot.SetAsLastSibling();
            EditorUtility.SetDirty(phoneRoot.gameObject);
        }

        EditorUtility.SetDirty(hud);
        EditorUtility.SetDirty(activityMenu);
        EditorUtility.SetDirty(dlg);
        EditorUtility.SetDirty(canvasGO);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, SCENE_PATH);
        AssetDatabase.SaveAssets();

        CapturePreviewRenders(canvas, cam, hud, dlg, imgBg);

        // Render pratinjau mengubah isi scene; buka ulang agar perubahan itu dibuang
        EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);
        Debug.Log("<color=green>=== PEMBANGUNAN INGAME HOME SCENE (REMODEL) SELESAI ===</color>");
    }

    // =========================================================================
    // PANEL KIRI: waktu, blok, status berkelompok, utilitas
    // =========================================================================
    private static void BuildStatusPanel(Transform parent, UIThemeEditor.FontSet F, HUDController hud)
    {
        GameObject panel = CreatePanel("Panel_TopStats", parent, new Vector2(0f, 1f), new Vector2(PANEL_MARGIN, -PANEL_MARGIN), LEFT_WIDTH, 0f);
        VerticalLayoutGroup vlg = AddVertical(panel, 22f, new RectOffset(32, 32, 28, 28));
        vlg.childForceExpandWidth = true;
        ContentSizeFitter csf = panel.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        GameObject cal = CreateUIObject("Panel_Calendar", panel.transform);
        AddVertical(cal, 4f, new RectOffset(0, 0, 0, 0));
        hud.txtDayBadge = Text("Txt_DayBadge", cal.transform, "Senin, 14 Sep 2026", F.bold, UITheme.SizeTitle, UITheme.Text);
        hud.txtDateBadge = Text("Txt_DateBadge", cal.transform, "Hari 1 dari 60 · UTS 29 hari lagi", F.regular, UITheme.SizeCaption, UITheme.TextDim);
        hud.panelCalendar = cal;

        GameObject blocks = CreateUIObject("Row_TimeBlocks", panel.transform);
        AddHorizontal(blocks, 8f, new RectOffset(0, 0, 0, 0));
        string[] names = { "Pagi", "Siang", "Malam" };
        for (int i = 0; i < 3; i++)
        {
            GameObject chip = CreateUIObject("Chip_" + names[i], blocks.transform);
            Image img = UITheme.StyleRounded(chip.AddComponent<Image>(), Color.clear, 0.6f);
            img.raycastTarget = false;
            AddHorizontal(chip, 0f, new RectOffset(14, 14, 6, 6));
            hud.timeChips[i] = img;
            hud.timeChipLabels[i] = Text("Txt_Block", chip.transform, names[i], F.regular, UITheme.SizeCaption, UITheme.TextDim);
        }

        string[][] groups =
        {
            new[] { "Kondisi", "Fisik", "Mental" },
            new[] { "Kemampuan", "Bahasa", "Etika" },
            new[] { "Akademik", "Teori", "Praktik" },
        };
        int stat = 0;
        foreach (string[] g in groups)
        {
            GameObject grp = CreateUIObject("Grup_" + g[0], panel.transform);
            AddVertical(grp, 14f, new RectOffset(0, 0, 0, 0)).childForceExpandWidth = true;
            Text("Txt_Group", grp.transform, g[0], F.regular, UITheme.SizeCaption, UITheme.TextDim);
            for (int k = 1; k < g.Length; k++, stat++)
            {
                bool hasTarget = stat == HUDController.STAT_AT || stat == HUDController.STAT_AP;
                BuildStatRow(grp.transform, F, g[k], hasTarget, out TextMeshProUGUI val, out RectTransform bar,
                    out hud.statDeltaTexts[stat], out hud.statStatusTexts[stat], out RectTransform target);
                switch (stat)
                {
                    case HUDController.STAT_PH: hud.txtPhysicalHealth = val; hud.barPhysical = bar; break;
                    case HUDController.STAT_MH: hud.txtMentalHealth = val; hud.barMental = bar; break;
                    case HUDController.STAT_LP: hud.txtLanguage = val; hud.barLanguage = bar; break;
                    case HUDController.STAT_CE: hud.txtEtiquette = val; hud.barEtiquette = bar; break;
                    case HUDController.STAT_AT: hud.txtTheoretical = val; hud.barTheoretical = bar; hud.targetTheory = target; break;
                    case HUDController.STAT_AP: hud.txtPractical = val; hud.barPractical = bar; hud.targetPractice = target; break;
                }
            }
        }

        GameObject meta = CreateUIObject("Meta", panel.transform);
        AddVertical(meta, 2f, new RectOffset(0, 0, 0, 0));
        hud.txtStatusBadges = Text("Txt_StatusBadges", meta.transform, "Kondisi stabil", F.regular, UITheme.SizeCaption, UITheme.TextDim);
        hud.txtInventoryMeta = Text("Txt_InventoryMeta", meta.transform, "Aplikasi lokal 0/4 · Camilan 5", F.regular, UITheme.SizeCaption, UITheme.TextDim);

        GameObject util = CreateUIObject("Row_Utilitas", panel.transform);
        AddHorizontal(util, 4f, new RectOffset(0, 0, 0, 0));
        hud.btnOpenPhone = TextButton("Btn_OpenPhone", util.transform, "Ponsel", F.regular);
        hud.btnOpenSocialWindow = TextButton("Btn_OpenSocial", util.transform, "Relasi", F.regular);
        hud.btnHome = TextButton("Btn_Home", util.transform, "Menu", F.regular);

        hud.panelTopStats = panel;
        hud.txtTimeBlock = null;
        hud.txtPhoneClock = null;
        hud.txtPhoneDate = null;
        hud.btnStudyLanguage = hud.btnLunchWithNPC = hud.btnMeetLecturer = hud.btnSleep = null;
    }

    private static void BuildStatRow(Transform parent, UIThemeEditor.FontSet F, string label, bool hasTarget,
        out TextMeshProUGUI value, out RectTransform barFill, out TextMeshProUGUI delta, out TextMeshProUGUI status, out RectTransform target)
    {
        GameObject row = CreateUIObject("Stat_" + label, parent);
        AddVertical(row, 8f, new RectOffset(0, 0, 0, 0)).childForceExpandWidth = true;

        GameObject top = CreateUIObject("Baris", row.transform);
        HorizontalLayoutGroup hlg = AddHorizontal(top, 10f, new RectOffset(0, 0, 0, 0));
        hlg.childAlignment = TextAnchor.MiddleLeft;
        TextMeshProUGUI lab = Text("Txt_Label", top.transform, label, F.bold, UITheme.SizeLabel, UITheme.Text);
        lab.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        delta = Text("Txt_Delta", top.transform, "", F.regular, UITheme.SizeCaption, UITheme.TextDim);
        delta.gameObject.SetActive(false);
        value = Text("Txt_Value", top.transform, "0", F.bold, UITheme.SizeLabel, UITheme.Text);

        GameObject track = CreateUIObject("Img_BarTrack", row.transform);
        UITheme.StyleRounded(track.AddComponent<Image>(), UITheme.Line, 2f).raycastTarget = false;
        LayoutElement le = track.AddComponent<LayoutElement>();
        le.preferredHeight = le.minHeight = 8f;

        GameObject fill = CreateUIObject("Img_BarFill", track.transform);
        barFill = (RectTransform)fill.transform;
        barFill.anchorMin = Vector2.zero;
        barFill.anchorMax = new Vector2(0.5f, 1f); // HUDController.RenderStat mengisi lebar sesuai nilai
        barFill.offsetMin = barFill.offsetMax = Vector2.zero;
        UITheme.StyleRounded(fill.AddComponent<Image>(), UITheme.Text, 2f).raycastTarget = false;

        target = null;
        if (hasTarget)
        {
            GameObject mark = CreateUIObject("Img_Target", track.transform);
            target = (RectTransform)mark.transform;
            target.anchorMin = target.anchorMax = new Vector2(0.5f, 0.5f);
            target.pivot = new Vector2(0.5f, 0.5f);
            target.sizeDelta = new Vector2(3f, 18f);
            Image m = mark.AddComponent<Image>();
            m.color = UITheme.Accent;
            m.raycastTarget = false;
        }

        status = Text("Txt_Status", row.transform, "", F.regular, UITheme.SizeCaption, UITheme.TextDim);
        status.gameObject.SetActive(false);
    }

    // =========================================================================
    // PANEL KANAN: daftar aktivitas inline (diisi DynamicActivityMenuUI saat runtime)
    // =========================================================================
    private static void BuildActivityPanel(Transform parent, UIThemeEditor.FontSet F, HUDController hud, DynamicActivityMenuUI menu)
    {
        GameObject panel = CreatePanel("Panel_ActivityGrid", parent, new Vector2(1f, 1f), new Vector2(-PANEL_MARGIN, -PANEL_MARGIN), RIGHT_WIDTH, 1080f - 2f * PANEL_MARGIN);
        VerticalLayoutGroup vlg = AddVertical(panel, 14f, new RectOffset(24, 24, 28, 20));
        vlg.childForceExpandWidth = true;

        GameObject head = CreateUIObject("Header", panel.transform);
        AddVertical(head, 4f, new RectOffset(16, 16, 0, 4));
        hud.txtActivityTitle = Text("Txt_ActivityTitle", head.transform, "Siang ini mau ngapain?", F.bold, UITheme.SizeTitle, UITheme.Text);
        hud.txtActivitySub = Text("Txt_ActivitySub", head.transform, "Pilih satu. Aksi cepat tidak memakai blok waktu.", F.regular, UITheme.SizeCaption, UITheme.TextDim);

        GameObject scroll = CreateUIObject("ScrollView_Activities", panel.transform);
        scroll.AddComponent<LayoutElement>().flexibleHeight = 1f;
        ScrollRect sr = scroll.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.scrollSensitivity = 32f;
        sr.movementType = ScrollRect.MovementType.Clamped;

        GameObject viewport = CreateUIObject("Viewport", scroll.transform);
        RectTransform rtViewport = (RectTransform)viewport.transform;
        StretchFull(rtViewport);
        rtViewport.offsetMax = new Vector2(-14f, 0f);
        viewport.AddComponent<RectMask2D>();
        sr.viewport = rtViewport;

        GameObject content = CreateUIObject("Content", viewport.transform);
        RectTransform rtContent = (RectTransform)content.transform;
        rtContent.anchorMin = new Vector2(0f, 1f);
        rtContent.anchorMax = new Vector2(1f, 1f);
        rtContent.pivot = new Vector2(0.5f, 1f);
        rtContent.offsetMin = rtContent.offsetMax = Vector2.zero;
        AddVertical(content, 2f, new RectOffset(0, 0, 0, 0)).childForceExpandWidth = true;
        content.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        sr.content = rtContent;

        // Scrollbar vertikal tipis agar pemain langsung tahu daftar aktivitas bisa digulir
        GameObject sbGO = CreateUIObject("Scrollbar_Activities", scroll.transform);
        RectTransform rtSb = (RectTransform)sbGO.transform;
        rtSb.anchorMin = new Vector2(1f, 0f);
        rtSb.anchorMax = new Vector2(1f, 1f);
        rtSb.pivot = new Vector2(1f, 0.5f);
        rtSb.sizeDelta = new Vector2(6f, 0f);
        rtSb.anchoredPosition = Vector2.zero;
        UITheme.StyleRounded(sbGO.AddComponent<Image>(), new Color(UITheme.Line.r, UITheme.Line.g, UITheme.Line.b, 0.35f), 2f).raycastTarget = true;

        GameObject slideArea = CreateUIObject("Sliding Area", sbGO.transform);
        StretchFull((RectTransform)slideArea.transform);
        GameObject handleGO = CreateUIObject("Handle", slideArea.transform);
        StretchFull((RectTransform)handleGO.transform);
        Image handleImg = UITheme.StyleRounded(handleGO.AddComponent<Image>(), UITheme.TextDim, 2f);
        handleImg.raycastTarget = true;

        Scrollbar sb = sbGO.AddComponent<Scrollbar>();
        sb.direction = Scrollbar.Direction.BottomToTop;
        sb.handleRect = (RectTransform)handleGO.transform;
        sb.targetGraphic = handleImg;
        sr.verticalScrollbar = sb;
        sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
        sr.verticalScrollbarSpacing = 6f;

        menu.inlineListContent = content.transform;
        hud.panelActivityGrid = panel;
    }

    private static void BuildTooltip(Transform parent, UIThemeEditor.FontSet F, HUDController hud)
    {
        // Di celah antara kedua panel (kiri berakhir 454px, kanan mulai 1304px dari tepi kiri)
        float gapCenter = (PANEL_MARGIN + LEFT_WIDTH + (1920f - PANEL_MARGIN - RIGHT_WIDTH)) / 2f - 960f;
        GameObject panel = CreatePanel("Panel_PredictiveTooltip", parent, new Vector2(0.5f, 1f), new Vector2(gapCenter, -PANEL_MARGIN), 760f, 0f);
        ((RectTransform)panel.transform).pivot = new Vector2(0.5f, 1f);
        AddVertical(panel, 4f, new RectOffset(24, 24, 16, 16)).childForceExpandWidth = true;
        panel.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        hud.txtActivityDesc = Text("Txt_ActivityDescription", panel.transform, "Deskripsi aktivitas", F.regular, UITheme.SizeBody, UITheme.Text);
        hud.txtActivityDesc.textWrappingMode = TextWrappingModes.Normal;
        hud.txtCostGainPreview = Text("Txt_CostGainPreview", panel.transform, "Biaya & efek", F.regular, UITheme.SizeCaption, UITheme.TextDim);
        hud.txtCostGainPreview.textWrappingMode = TextWrappingModes.Normal;

        hud.panelTooltip = panel;
        panel.SetActive(false);
    }

    // =========================================================================
    // KOTAK DIALOG & PREFAB OPSI
    // =========================================================================
    public static GameObject BuildDialogueBox(Transform parent, UIThemeEditor.FontSet F,
        out Button btnClickArea, out TextMeshProUGUI txtSpeaker, out TextMeshProUGUI txtContent,
        out GameObject nextIndicator, out Transform optionsContainer,
        out Button btnAuto, out Button btnSkip, out Button btnBacklog)
    {
        GameObject root = CreateUIObject("Panel_DialogueBox", parent);
        RectTransform rt = (RectTransform)root.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, 32f);
        rt.sizeDelta = new Vector2(1600f, 288f);
        Image box = UITheme.StyleRounded(root.AddComponent<Image>(), UITheme.Base, 0.3f);
        box.raycastTarget = false;
        UITheme.SetOutline(root, UITheme.Line, 1f);

        // Seluruh kotak bisa diklik untuk lanjut / tampilkan kalimat penuh
        GameObject click = CreateUIObject("ClickArea", root.transform);
        StretchFull((RectTransform)click.transform);
        Image clickImg = click.AddComponent<Image>();
        clickImg.color = new Color(0f, 0f, 0f, 0f);
        btnClickArea = click.AddComponent<Button>();
        btnClickArea.transition = Selectable.Transition.None;

        GameObject contentGO = CreateUIObject("Txt_DialogueContent", root.transform);
        RectTransform rtContent = (RectTransform)contentGO.transform;
        rtContent.anchorMin = Vector2.zero;
        rtContent.anchorMax = Vector2.one;
        rtContent.offsetMin = new Vector2(56f, 64f);
        rtContent.offsetMax = new Vector2(-56f, -44f);
        txtContent = contentGO.AddComponent<TextMeshProUGUI>();
        if (F.dialogue != null) txtContent.font = F.dialogue;
        UITheme.Label(txtContent, 38f, UITheme.Text, false);
        txtContent.text = "";
        txtContent.textWrappingMode = TextWrappingModes.Normal;
        txtContent.alignment = TextAlignmentOptions.TopLeft;

        // Name tag aksen menumpang di tepi atas kotak
        GameObject nameGO = CreateUIObject("NameTagBadge", root.transform);
        RectTransform rtName = (RectTransform)nameGO.transform;
        rtName.anchorMin = rtName.anchorMax = new Vector2(0f, 1f);
        rtName.pivot = new Vector2(0f, 0.5f);
        rtName.anchoredPosition = new Vector2(40f, 0f);
        UITheme.StyleRounded(nameGO.AddComponent<Image>(), UITheme.Accent, 0.5f).raycastTarget = false;
        AddHorizontal(nameGO, 0f, new RectOffset(20, 20, 8, 8));
        ContentSizeFitter nameFit = nameGO.AddComponent<ContentSizeFitter>();
        nameFit.horizontalFit = nameFit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        txtSpeaker = Text("Txt_SpeakerName", nameGO.transform, "Nama", F.bold, UITheme.SizeLabel, UITheme.OnAccent);

        GameObject ctrl = CreateUIObject("ControlSuite", root.transform);
        RectTransform rtCtrl = (RectTransform)ctrl.transform;
        rtCtrl.anchorMin = rtCtrl.anchorMax = rtCtrl.pivot = Vector2.zero;
        rtCtrl.anchoredPosition = new Vector2(40f, 10f);
        AddHorizontal(ctrl, 4f, new RectOffset(0, 0, 0, 0));
        ContentSizeFitter ctrlFit = ctrl.AddComponent<ContentSizeFitter>();
        ctrlFit.horizontalFit = ctrlFit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        btnBacklog = TextButton("Btn_Backlog", ctrl.transform, "Riwayat", F.regular);
        btnAuto = TextButton("Btn_Auto", ctrl.transform, "Auto", F.regular);
        btnSkip = TextButton("Btn_Skip", ctrl.transform, "Lewati", F.regular);

        GameObject nextGO = CreateUIObject("NextIndicator", root.transform);
        RectTransform rtNext = (RectTransform)nextGO.transform;
        rtNext.anchorMin = rtNext.anchorMax = rtNext.pivot = new Vector2(1f, 0f);
        rtNext.anchoredPosition = new Vector2(-40f, 18f);
        rtNext.sizeDelta = new Vector2(40f, 32f);
        TextMeshProUGUI txtNext = nextGO.AddComponent<TextMeshProUGUI>();
        UITheme.Label(txtNext, 20f, UITheme.Text, false);
        txtNext.text = "▼"; // ▼ (glyph dari fallback MicrosoftYaHei)
        txtNext.alignment = TextAlignmentOptions.Center;
        nextIndicator = nextGO;

        // Pilihan tampil di atas kotak; baris pertanyaan tetap terbaca di dalam kotak
        GameObject optsGO = CreateUIObject("OptionsContainer", root.transform);
        RectTransform rtOpts = (RectTransform)optsGO.transform;
        rtOpts.anchorMin = rtOpts.anchorMax = new Vector2(0.5f, 1f);
        rtOpts.pivot = new Vector2(0.5f, 0f);
        rtOpts.anchoredPosition = new Vector2(0f, 56f);
        rtOpts.sizeDelta = new Vector2(980f, 3f * 64f + 2f * 14f);
        VerticalLayoutGroup vlgOpts = optsGO.AddComponent<VerticalLayoutGroup>();
        vlgOpts.spacing = 14f;
        vlgOpts.childAlignment = TextAnchor.LowerCenter;
        vlgOpts.childControlWidth = false;
        vlgOpts.childControlHeight = false;
        optionsContainer = optsGO.transform;

        return root;
    }

    public static GameObject CreateOrUpdateOptionPrefab(UIThemeEditor.FontSet F)
    {
        GameObject root = new GameObject("Btn_DialogueOption_Prefab", typeof(RectTransform));
        ((RectTransform)root.transform).sizeDelta = new Vector2(980f, 64f);

        Image img = UITheme.StyleRounded(root.AddComponent<Image>(), UITheme.Raised, 0.4f);
        UITheme.SetOutline(root, UITheme.Line, 1f);
        Button btn = root.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;

        HorizontalLayoutGroup hlg = AddHorizontal(root, 16f, new RectOffset(18, 18, 14, 14));
        hlg.childAlignment = TextAnchor.MiddleLeft;

        GameObject key = CreateUIObject("Img_Key", root.transform);
        Image keyImg = UITheme.StyleRounded(key.AddComponent<Image>(), UITheme.Line, 0.6f);
        keyImg.raycastTarget = false;
        LayoutElement keyLe = key.AddComponent<LayoutElement>();
        keyLe.preferredWidth = keyLe.minWidth = 32f;
        keyLe.preferredHeight = keyLe.minHeight = 32f;
        TextMeshProUGUI txtKey = Text("Txt_Key", key.transform, "1", F.regular, UITheme.SizeCaption, UITheme.TextDim);
        StretchFull(txtKey.rectTransform);
        txtKey.alignment = TextAlignmentOptions.Center;

        TextMeshProUGUI txt = Text("Txt_OptionText", root.transform, "Opsi", F.bold, UITheme.SizeLabel, UITheme.Text);
        txt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        txt.alignment = TextAlignmentOptions.MidlineLeft;
        txt.textWrappingMode = TextWrappingModes.Normal;

        TextMeshProUGUI tone = Text("Txt_Tone", root.transform, "", F.regular, UITheme.SizeCaption, UITheme.TextDim);
        tone.alignment = TextAlignmentOptions.MidlineRight;
        tone.gameObject.SetActive(false);

        DialogueOptionButtonUI optUI = root.AddComponent<DialogueOptionButtonUI>();
        optUI.imgBackground = img;
        optUI.txtOption = txt;
        optUI.txtKey = txtKey;
        optUI.txtTone = tone;
        optUI.imgKey = keyImg;

        string dir = Path.GetDirectoryName(PREFAB_OPTION_PATH);
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        GameObject saved1 = PrefabUtility.SaveAsPrefabAsset(root, PREFAB_OPTION_PATH);
        GameObject saved2 = PrefabUtility.SaveAsPrefabAsset(root, PREFAB_OPTION_ALT_PATH);
        Object.DestroyImmediate(root);
        return saved1 != null ? saved1 : saved2;
    }

    // =========================================================================
    // RENDER PRATINJAU (data contoh Hari 1 Siang & naskah Hari 0; tidak disimpan ke scene)
    // =========================================================================
    private static void CapturePreviewRenders(Canvas canvas, Camera cam, HUDController hud, DialogueUIController dlg, Image bg)
    {
        // 1) Mode rencana: HUD tampil, kotak dialog disembunyikan
        dlg.dialoguePanel.SetActive(false);
        hud.txtDayBadge.text = "Senin, 14 Sep 2026";
        hud.txtDateBadge.text = "Hari 1 dari 60 · " + HUDController.ExamCountdown(1, 30);
        HUDController.RenderTimeChips(hud.timeChips, hud.timeChipLabels, (int)TimeBlock.Siang);
        HUDController.RenderStat(hud.txtPhysicalHealth, hud.barPhysical, 90, null, false);
        HUDController.RenderStat(hud.txtMentalHealth, hud.barMental, 60, null, false);
        HUDController.RenderStat(hud.txtLanguage, hud.barLanguage, 5, "5 · HSK 0", false);
        HUDController.RenderStat(hud.txtEtiquette, hud.barEtiquette, 10, null, false);
        HUDController.RenderStat(hud.txtTheoretical, hud.barTheoretical, 30, null, false);
        HUDController.RenderStat(hud.txtPractical, hud.barPractical, 20, null, false);
        HUDController.RenderTarget(hud.targetTheory, 50);
        HUDController.RenderTarget(hud.targetPractice, 45);
        HUDController.RenderDelta(hud.statDeltaTexts[HUDController.STAT_PH], -5);
        HUDController.RenderDelta(hud.statDeltaTexts[HUDController.STAT_MH], -10);
        HUDController.RenderDelta(hud.statDeltaTexts[HUDController.STAT_LP], 5);
        SetPreviewCaption(hud.statStatusTexts[HUDController.STAT_AT], "Target UTS 50");
        SetPreviewCaption(hud.statStatusTexts[HUDController.STAT_AP], "Target UTS 45");

        Transform list = DynamicActivityMenuUI.Instance != null ? DynamicActivityMenuUI.Instance.inlineListContent : null;
        if (list == null) list = canvas.transform.Find("Panel_ActivityGrid/ScrollView_Activities/Viewport/Content");
        var D = DynamicActivityMenuUI.RowState.Default;
        DynamicActivityMenuUI.BuildGroupHeader(list, "Akademik");
        DynamicActivityMenuUI.BuildRowVisual(list, "Belajar Mandiri / Tugas", "Pilih Teori atau Praktik", "Teori/Praktik +6", "Fisik −5 · Mental −10", D);
        DynamicActivityMenuUI.BuildRowVisual(list, "Belajar Kosakata Mandarin", "Pakai 1 blok", "Bahasa +5", "Fisik −5 · Mental −10", DynamicActivityMenuUI.RowState.Focus);
        DynamicActivityMenuUI.BuildRowVisual(list, "Praktikum Lab", "Bahasa di bawah 30: hasil ×0,5", "Praktik +10", "Fisik −15 · Mental −10", D);
        DynamicActivityMenuUI.BuildGroupHeader(list, "Sosial");
        DynamicActivityMenuUI.BuildRowVisual(list, "Makan Bersama", "Pilih teman", "Mental +10 · Guanxi +10", "Fisik −5", D);
        DynamicActivityMenuUI.BuildRowVisual(list, "Belajar Bersama", "Pilih teman", "Teori/Praktik +5 · Guanxi +8", "Fisik −5 · Mental −5", D);
        DynamicActivityMenuUI.BuildGroupHeader(list, "Pemulihan");
        DynamicActivityMenuUI.BuildRowVisual(list, "Istirahat di Asrama", "Pakai 1 blok", "Fisik +15 · Mental +5", "Tanpa biaya", D);
        DynamicActivityMenuUI.BuildRowVisual(list, "Tidur Lebih Awal", "Mengakhiri hari, sisa blok hangus", "Fisik +30 · Mental +20", "Tanpa biaya", D);
        DynamicActivityMenuUI.BuildGroupHeader(list, "Urusan");
        DynamicActivityMenuUI.BuildRowVisual(list, "Urus Administrasi", "Butuh Bahasa 45 atau pendamping Guanxi 30", "Bahasa +2", "Fisik −10 · Mental −10", DynamicActivityMenuUI.RowState.Locked);
        CaptureScene1080p(canvas, cam, "test_render_ingame_1080p.png");

        // 2) Mode dialog: HUD disembunyikan, latar lorong, sprite contoh di tengah
        hud.panelTopStats.SetActive(false);
        hud.panelActivityGrid.SetActive(false);
        bg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(BG_HALLWAY_PATH);
        GameObject chara = CreateUIObject("Img_Character", canvas.transform);
        chara.transform.SetSiblingIndex(bg.transform.GetSiblingIndex() + 1);
        RectTransform rtChara = (RectTransform)chara.transform;
        rtChara.anchorMin = rtChara.anchorMax = rtChara.pivot = new Vector2(0.5f, 0f);
        rtChara.sizeDelta = new Vector2(750f, 1050f);
        Image charaImg = chara.AddComponent<Image>();
        charaImg.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(CHARA_GIRL_PATH);
        charaImg.preserveAspect = true;

        dlg.dialoguePanel.SetActive(true);
        dlg.txtSpeakerName.text = "Edelweiss";
        dlg.txtDialogueContent.text = "\"Iya! Aku Edelweiss. Dosen bilang aku yang jemput kamu hari ini.\"";
        dlg.nextIndicator.SetActive(true);
        CaptureScene1080p(canvas, cam, "test_render_dialog_1080p.png");

        // 3) Pilihan: peredup aktif, pertanyaan tetap terbaca, opsi 1 fokus
        dlg.txtSpeakerName.text = "???";
        dlg.txtDialogueContent.text = "\"Kamu Devano kan? Dari Indonesia?\"";
        dlg.nextIndicator.SetActive(false);
        dlg.btnAuto.gameObject.SetActive(false);
        dlg.btnSkip.gameObject.SetActive(false);
        DialogueUIController.PlaceBehind(dlg.choiceScrim.transform, dlg.dialoguePanel.transform);
        dlg.choiceScrim.SetActive(true);
        string[][] options =
        {
            new[] { "\"Iya, aku Devano. Kamu yang jemput aku, ya?\"", "Ramah" },
            new[] { "\"Betul. Devano Baskara Pratama, peserta program pertukaran.\"", "Formal" },
            new[] { "\"Iya. Yang kopernya barusan nyangkut di ubin itu.\"", "Bercanda" },
        };
        for (int i = 0; i < options.Length; i++)
        {
            GameObject opt = (GameObject)PrefabUtility.InstantiatePrefab(dlg.optionButtonPrefab, dlg.optionsContainer);
            DialogueOptionButtonUI ui = opt.GetComponent<DialogueOptionButtonUI>();
            ui.Setup(i + 1, options[i][0], options[i][1]);
            ui.SetSelected(i == 0);
        }
        CaptureScene1080p(canvas, cam, "test_render_choices_1080p.png");
    }

    private static void SetPreviewCaption(TextMeshProUGUI t, string text)
    {
        if (t == null) return;
        t.text = text;
        t.gameObject.SetActive(true);
    }

    // =========================================================================
    // UTILITY
    // =========================================================================
    private static GameObject CreatePanel(string name, Transform parent, Vector2 corner, Vector2 pos, float width, float height)
    {
        GameObject go = CreateUIObject(name, parent);
        RectTransform rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = corner;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(width, height);
        UITheme.StyleRounded(go.AddComponent<Image>(), UITheme.Base, 0.3f).raycastTarget = true;
        UITheme.SetOutline(go, UITheme.Line, 1f);
        return go;
    }

    private static VerticalLayoutGroup AddVertical(GameObject go, float spacing, RectOffset padding)
    {
        VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
        v.spacing = spacing;
        v.padding = padding;
        v.childControlWidth = v.childControlHeight = true;
        v.childForceExpandWidth = v.childForceExpandHeight = false;
        return v;
    }

    private static HorizontalLayoutGroup AddHorizontal(GameObject go, float spacing, RectOffset padding)
    {
        HorizontalLayoutGroup h = go.AddComponent<HorizontalLayoutGroup>();
        h.spacing = spacing;
        h.padding = padding;
        h.childAlignment = TextAnchor.MiddleLeft;
        h.childControlWidth = h.childControlHeight = true;
        h.childForceExpandWidth = h.childForceExpandHeight = false;
        return h;
    }

    private static TextMeshProUGUI Text(string name, Transform parent, string text, TMP_FontAsset font, float size, Color color)
    {
        GameObject go = CreateUIObject(name, parent);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        if (font != null) t.font = font;
        UITheme.Label(t, size, color, false);
        t.text = text;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        return t;
    }

    /// <summary>Tombol teks tanpa latar (kontrol dialog & utilitas HUD). Area klik = Image transparan;
    /// hover menebalkan teks lewat tint pada label (ColorTint di atas 1 = lebih terang).</summary>
    private static Button TextButton(string name, Transform parent, string label, TMP_FontAsset font)
    {
        GameObject go = CreateUIObject(name, parent);
        Image hit = go.AddComponent<Image>();
        hit.color = new Color(0f, 0f, 0f, 0f);
        hit.raycastTarget = true;
        AddHorizontal(go, 0f, new RectOffset(12, 12, 8, 8));
        TextMeshProUGUI txt = Text("Txt_Label", go.transform, label, font, UITheme.SizeCaption, UITheme.TextDim);
        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = txt;
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = cb.selectedColor = new Color(1.4f, 1.4f, 1.4f, 1f);
        cb.pressedColor = new Color(1.2f, 1.2f, 1.2f, 1f);
        cb.disabledColor = new Color(1f, 1f, 1f, 0.45f);
        cb.colorMultiplier = 1.5f;
        btn.colors = cb;
        return btn;
    }

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static Camera EnsureCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject camGO = GameObject.Find("Main Camera");
            if (camGO == null) camGO = new GameObject("Main Camera");
            cam = camGO.GetComponent<Camera>();
            if (cam == null) cam = camGO.AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = UITheme.Base;
        }
        return cam;
    }

    private static void ConfigureAllTextures()
    {
        ConfigureSpriteTexture(BG_BEDROOM_PATH);
        ConfigureSpriteTexture(BG_HALLWAY_PATH);
        ConfigureSpriteTexture(BG_CAMPUS_GATE_PATH);
        ConfigureSpriteTexture(CHARA_GIRL_PATH);
        ConfigureSpriteTexture("Assets/Character/Yang Mei/Yang Mei.png");
        ConfigureSpriteTexture("Assets/Resources/Character/Yang Mei/Yang Mei.png");
        ConfigureSpriteTexture("Assets/Character/Edelweiss/Edelweiss.png");
        ConfigureSpriteTexture("Assets/Resources/Character/Edelweiss/Edelweiss.png");

        string bgDir = Path.Combine(Application.dataPath, "Resources", "Textures", "Backgrounds");
        if (Directory.Exists(bgDir))
        {
            foreach (string file in Directory.GetFiles(bgDir))
            {
                string ext = Path.GetExtension(file).ToLowerInvariant();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png") continue;
                string assetPath = "Assets/Resources/Textures/Backgrounds/" + Path.GetFileName(file);
                ConfigureSpriteTexture(assetPath);
            }
        }

        string[] charDirs = {
            Path.Combine(Application.dataPath, "Character"),
            Path.Combine(Application.dataPath, "Resources", "Character")
        };
        foreach (string dir in charDirs)
        {
            if (!Directory.Exists(dir)) continue;
            foreach (string file in Directory.GetFiles(dir, "*.png", SearchOption.AllDirectories))
            {
                string rel = file.Substring(Application.dataPath.Length).Replace('\\', '/');
                ConfigureSpriteTexture("Assets" + rel, alphaIsTransparency: true);
            }
        }
    }

    private static void ConfigureSpriteTexture(string path, bool alphaIsTransparency = false)
    {
        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) return;
        bool changed = false;
        if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; changed = true; }
        if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; changed = true; }
        if (ti.mipmapEnabled) { ti.mipmapEnabled = false; changed = true; }
        if (alphaIsTransparency && !ti.alphaIsTransparency) { ti.alphaIsTransparency = true; changed = true; }
        if (changed) ti.SaveAndReimport();
    }

    // =========================================================================
    // 1080P SCREENSHOT CAPTURE HELPER
    // =========================================================================
    public static void CaptureScene1080p(Canvas canvas, Camera cam, string filename, string folder = "Assets/Textures/UI_Ingame")
    {
        if (canvas == null || cam == null) return;

        RenderMode prevMode = canvas.renderMode;
        Camera prevCam = canvas.worldCamera;

        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = cam;

        // Layout group + ContentSizeFitter bersarang butuh beberapa pass sebelum ukuran stabil
        for (int i = 0; i < 3; i++)
        {
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)canvas.transform);
        }

        RenderTexture rt = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32);
        RenderTexture prevActive = RenderTexture.active;
        RenderTexture prevTarget = cam.targetTexture;

        cam.targetTexture = rt;
        RenderTexture.active = rt;
        cam.Render();

        Texture2D tex = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        tex.Apply();

        string outPath = Path.Combine(folder, filename);
        File.WriteAllBytes(outPath, tex.EncodeToPNG());

        cam.targetTexture = prevTarget;
        RenderTexture.active = prevActive;
        Object.DestroyImmediate(rt);
        Object.DestroyImmediate(tex);

        canvas.renderMode = prevMode;
        canvas.worldCamera = prevCam;

        AssetDatabase.ImportAsset(outPath);
        Debug.Log($"<color=yellow>[Render 1080p]</color> Snapshot berhasil disimpan ke: {outPath}");
    }
}
#endif
