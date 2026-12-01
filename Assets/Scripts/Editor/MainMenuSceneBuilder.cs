#if UNITY_EDITOR
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;

/// <summary>
/// Membangun MainMenuScene sesuai remodel Figma: latar penuh, kolom kanan di atas scrim navy
/// (judul, subjudul Mandarin, premis, daftar menu, petunjuk keyboard), modal Muat Cerita & Pengaturan.
/// Fokus menu (hover/keyboard) memakai DialogueOptionButtonUI: satu-satunya aksen oranye di layar.
/// </summary>
public static class MainMenuSceneBuilder
{
    private const string SCENE_PATH = "Assets/Scenes/MainMenuScene.unity";
    private const string PREFAB_PATH = "Assets/Prefabs/LoadSlotItemPrefab.prefab";
    private const string BG_TEXTURE_PATH = "Assets/Textures/main_menu_bg.jpg";
    private const string SPRITE_RIGHT_SCRIM = "Assets/Textures/UI_MainMenu/menu_right_scrim.png";
    private const string FONT_YAHEI_SDF = "Assets/Fonts/MicrosoftYaHei SDF.asset";

    private const string GAME_TITLE = "Under the Same Sky";
    private const float COLUMN_WIDTH = 440f;

    [MenuItem("Game Debug/Build Main Menu Scene (Model 3)")]
    public static void BuildSceneMenu()
    {
        BuildMainMenuScene();
    }

    public static void BuildMainMenuScene()
    {
        Debug.Log("<color=cyan>=== MEMULAI PEMBANGUNAN MAIN MENU SCENE (REMODEL) ===</color>");

        ConfigureSpriteTexture(BG_TEXTURE_PATH);
        UIThemeEditor.FontSet F = UIThemeEditor.Fonts();
        UITheme.RoundedSprite = UIThemeEditor.RoundedSprite();
        TMP_FontAsset fontYaHei = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FONT_YAHEI_SDF);
        Sprite spScrim = EnsureRightScrimSprite();
        GameObject slotPrefab = CreateOrUpdateSlotPrefab(F);

        var newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camGO = new GameObject("Main Camera");
        Camera cam = camGO.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = UITheme.Base;
        cam.tag = "MainCamera";
        camGO.AddComponent<AudioListener>();

        GameObject esGO = new GameObject("EventSystem");
        UnityEngine.EventSystems.EventSystem es = esGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
#if ENABLE_INPUT_SYSTEM
        esGO.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
        esGO.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
#endif

        GameObject canvasGO = new GameObject("Canvas");
        Canvas canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasGO.AddComponent<GraphicRaycaster>();
        CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // Latar penuh (envelope agar tidak gepeng di rasio layar lain)
        GameObject bgGO = CreateUIObject("Img_Background", canvasGO.transform);
        StretchFull((RectTransform)bgGO.transform);
        Image imgBg = bgGO.AddComponent<Image>();
        Sprite bgSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BG_TEXTURE_PATH);
        imgBg.sprite = bgSprite;
        imgBg.color = bgSprite != null ? Color.white : UITheme.Base;
        imgBg.raycastTarget = false;
        if (bgSprite != null)
        {
            AspectRatioFitter arf = bgGO.AddComponent<AspectRatioFitter>();
            arf.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            arf.aspectRatio = bgSprite.rect.width / bgSprite.rect.height;
        }

        // Scrim navy dari kanan: fungsi keterbacaan kolom menu, bukan dekorasi
        GameObject scrimGO = CreateUIObject("Img_RightScrim", canvasGO.transform);
        RectTransform rtScrim = (RectTransform)scrimGO.transform;
        rtScrim.anchorMin = new Vector2(1f, 0f);
        rtScrim.anchorMax = new Vector2(1f, 1f);
        rtScrim.pivot = new Vector2(1f, 0.5f);
        rtScrim.sizeDelta = new Vector2(1100f, 0f);
        Image imgScrim = scrimGO.AddComponent<Image>();
        imgScrim.sprite = spScrim;
        imgScrim.raycastTarget = false;

        // Kolom kanan: judul + menu
        GameObject col = CreateUIObject("Container_Column", canvasGO.transform);
        RectTransform rtCol = (RectTransform)col.transform;
        rtCol.anchorMin = rtCol.anchorMax = rtCol.pivot = new Vector2(1f, 1f);
        rtCol.anchoredPosition = new Vector2(-180f, -130f);
        rtCol.sizeDelta = new Vector2(COLUMN_WIDTH + 120f, 0f);
        VerticalLayoutGroup vlgCol = AddVertical(col, 48f);
        vlgCol.childForceExpandWidth = false;
        col.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        GameObject head = CreateUIObject("Container_Title", col.transform);
        AddVertical(head, 6f);
        TextMeshProUGUI title = Text("Txt_Title", head.transform, "Under the\nSame Sky", F.display, 112f, UITheme.Text);
        title.lineSpacing = -22f;
        TextMeshProUGUI titleCn = Text("Txt_TitleSub", head.transform, "同一片天空下", fontYaHei, 28f, UITheme.Text);
        titleCn.characterSpacing = 20f;
        Text("Txt_Premise", head.transform, "60 hari sebagai mahasiswa pertukaran di Tiongkok.", F.regular, UITheme.SizeBody, UITheme.TextDim);

        GameObject list = CreateUIObject("Container_ActionButtons", col.transform);
        AddVertical(list, 12f);
        Button btnNew = CreateMenuButton("Btn_NewStory", list.transform, "Cerita Baru", F, out _);
        Button btnContinue = CreateMenuButton("Btn_Continue", list.transform, "Lanjutkan", F, out TextMeshProUGUI continueHint);
        continueHint.text = "Belum ada data simpanan";
        Button btnLoad = CreateMenuButton("Btn_LoadStory", list.transform, "Muat Cerita", F, out _);
        Button btnConfig = CreateMenuButton("Btn_Config", list.transform, "Pengaturan", F, out _);
        Button btnQuit = CreateMenuButton("Btn_Quit", list.transform, "Keluar", F, out _);
        es.firstSelectedGameObject = btnNew.gameObject; // kursor keyboard mulai di Cerita Baru

        // Petunjuk keyboard + versi, menempel di bawah kolom
        GameObject foot = CreateUIObject("Container_Footer", canvasGO.transform);
        RectTransform rtFoot = (RectTransform)foot.transform;
        rtFoot.anchorMin = rtFoot.anchorMax = rtFoot.pivot = new Vector2(1f, 0f);
        rtFoot.anchoredPosition = new Vector2(-180f - 120f, 48f);
        rtFoot.sizeDelta = new Vector2(COLUMN_WIDTH, 24f);
        HorizontalLayoutGroup hlgFoot = foot.AddComponent<HorizontalLayoutGroup>();
        hlgFoot.spacing = 32f;
        hlgFoot.childControlWidth = hlgFoot.childControlHeight = true;
        hlgFoot.childForceExpandWidth = false;
        Text("Txt_KeyHint", foot.transform, "↑ ↓ pilih    Enter buka", F.regular, UITheme.SizeCaption, UITheme.TextDim);
        Text("Txt_Version", foot.transform, "v" + Application.version, F.regular, UITheme.SizeCaption, UITheme.TextDim);

        GameObject modalLoadStory = BuildModalLoadStory(canvasGO.transform, F, out Button btnCloseLoad, out Transform slotsContent, out TextMeshProUGUI txtEmptySaves);
        GameObject modalConfig = BuildModalConfig(canvasGO.transform, F, out Button btnCloseConfig, out Slider slBgm, out Slider slSfx, out Slider slTextSpeed);

        GameObject ctrlGO = new GameObject("GameController");
        ctrlGO.AddComponent<DatabaseManager>();
        ctrlGO.AddComponent<SaveManager>();
        MainMenuController menuCtrl = ctrlGO.AddComponent<MainMenuController>();

        menuCtrl.btnNewStory = btnNew;
        menuCtrl.btnContinue = btnContinue;
        menuCtrl.txtContinueHint = continueHint;
        menuCtrl.btnLoadStory = btnLoad;
        menuCtrl.btnConfig = btnConfig;
        menuCtrl.btnExtras = null; // modal Extras tidak punya tombol pembuka; tidak dibangun lagi
        menuCtrl.btnQuit = btnQuit;
        menuCtrl.modalLoadStory = modalLoadStory;
        menuCtrl.modalConfig = modalConfig;
        menuCtrl.modalExtras = null;
        menuCtrl.slotsContainer = slotsContent;
        menuCtrl.slotItemPrefab = slotPrefab;
        menuCtrl.btnCloseLoadStory = btnCloseLoad;
        menuCtrl.txtEmptySaves = txtEmptySaves;
        menuCtrl.btnCloseConfig = btnCloseConfig;
        menuCtrl.sliderBgm = slBgm;
        menuCtrl.sliderSfx = slSfx;
        menuCtrl.sliderTextSpeed = slTextSpeed;
        menuCtrl.btnCloseExtras = null;
        menuCtrl.gameplaySceneName = "SampleScene";

        EditorUtility.SetDirty(menuCtrl);
        EditorUtility.SetDirty(canvasGO);
        EditorSceneManager.SaveScene(newScene, SCENE_PATH);
        Debug.Log($"<color=green>[MainMenuSceneBuilder]</color> Scene berhasil disimpan ke: {SCENE_PATH}");

        UpdateBuildSettings();
        AssetDatabase.SaveAssets();

        // Render pratinjau keadaan instalasi baru: belum ada simpanan, kursor di Cerita Baru
        btnContinue.interactable = false;
        btnContinue.GetComponent<CanvasGroup>().alpha = 0.65f;
        continueHint.gameObject.SetActive(true);
        btnNew.GetComponent<DialogueOptionButtonUI>().SetSelected(true);
        IngameSceneBuilder.CaptureScene1080p(canvas, cam, "test_render_1080p.png", "Assets/Textures/UI_MainMenu");
        EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);

        Debug.Log("<color=green>=== PEMBANGUNAN MAIN MENU SCENE (REMODEL) SELESAI ===</color>");
    }

    /// <summary>Default = permukaan naik + tepi garis; fokus = aksen (DialogueOptionButtonUI);
    /// nonaktif = redup lewat CanvasGroup (MainMenuController) + keterangan alasan.</summary>
    private static Button CreateMenuButton(string name, Transform parent, string label, UIThemeEditor.FontSet F, out TextMeshProUGUI caption)
    {
        GameObject go = CreateUIObject(name, parent);
        Image img = UITheme.StyleRounded(go.AddComponent<Image>(), UITheme.Raised, 0.35f);
        img.raycastTarget = true;
        UITheme.SetOutline(go, UITheme.Line, 1f);
        LayoutElement le = go.AddComponent<LayoutElement>();
        le.preferredWidth = COLUMN_WIDTH;
        le.minHeight = 72f;
        VerticalLayoutGroup v = AddVertical(go, 2f);
        v.padding = new RectOffset(28, 28, 18, 18);
        v.childAlignment = TextAnchor.MiddleLeft;

        TextMeshProUGUI txt = Text("Txt_Label", go.transform, label, F.bold, UITheme.SizeTitle, UITheme.Text);
        caption = Text("Txt_Caption", go.transform, "", F.regular, UITheme.SizeCaption, UITheme.TextDim);
        caption.gameObject.SetActive(false);

        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.transition = Selectable.Transition.None;
        Navigation nav = btn.navigation;
        nav.mode = Navigation.Mode.Vertical;
        btn.navigation = nav;

        DialogueOptionButtonUI focus = go.AddComponent<DialogueOptionButtonUI>();
        focus.imgBackground = img;
        focus.txtOption = txt;
        focus.txtTone = caption;

        go.AddComponent<CanvasGroup>(); // MainMenuController meredupkan Lanjutkan lewat alpha ini
        return btn;
    }

    // Gradasi horizontal transparan -> navy (kiri ke kanan), digenerate sekali ke PNG lalu di-import sebagai sprite
    private static Sprite EnsureRightScrimSprite()
    {
        if (!File.Exists(SPRITE_RIGHT_SCRIM))
        {
            const int w = 256;
            Texture2D tex = new Texture2D(w, 4, TextureFormat.RGBA32, false);
            for (int x = 0; x < w; x++)
            {
                float t = x / (w - 1f);
                float a = t < 0.38f ? 0.93f * Mathf.SmoothStep(0f, 1f, t / 0.38f) : Mathf.Lerp(0.93f, 0.96f, (t - 0.38f) / 0.62f);
                Color c = new Color(UITheme.Base.r, UITheme.Base.g, UITheme.Base.b, a);
                for (int y = 0; y < 4; y++) tex.SetPixel(x, y, c);
            }
            File.WriteAllBytes(SPRITE_RIGHT_SCRIM, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(SPRITE_RIGHT_SCRIM);
        }

        ConfigureSpriteTexture(SPRITE_RIGHT_SCRIM);
        TextureImporter ti = AssetImporter.GetAtPath(SPRITE_RIGHT_SCRIM) as TextureImporter;
        if (ti != null && ti.wrapMode != TextureWrapMode.Clamp)
        {
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(SPRITE_RIGHT_SCRIM);
    }

    // =========================================================================
    // MODAL
    // =========================================================================
    private static GameObject BuildModalShell(string name, Transform parent, string title, string subtitle, Vector2 size,
        UIThemeEditor.FontSet F, out GameObject window)
    {
        GameObject modalGO = CreateUIObject(name, parent);
        StretchFull((RectTransform)modalGO.transform);
        // Backdrop scrim gelap penuh agar judul dan tombol menu di belakang modal tidak mengganggu fokus
        modalGO.AddComponent<Image>().color = new Color(UITheme.Base.r, UITheme.Base.g, UITheme.Base.b, 0.86f);

        window = CreateUIObject("Panel_Window", modalGO.transform);
        RectTransform rtWin = (RectTransform)window.transform;
        rtWin.anchorMin = rtWin.anchorMax = rtWin.pivot = new Vector2(0.5f, 0.5f);
        rtWin.sizeDelta = size;
        UITheme.StyleRounded(window.AddComponent<Image>(), UITheme.Base, 0.3f);
        UITheme.SetOutline(window, UITheme.Line, 1f);

        TextMeshProUGUI txtTitle = Text("Txt_ModalTitle", window.transform, title, F.bold, UITheme.SizeTitle, UITheme.Text);
        PlaceTop(txtTitle.rectTransform, -32f, size.x - 80f, 36f);
        if (!string.IsNullOrEmpty(subtitle))
        {
            TextMeshProUGUI txtSub = Text("Txt_ModalSubtitle", window.transform, subtitle, F.regular, UITheme.SizeCaption, UITheme.TextDim);
            PlaceTop(txtSub.rectTransform, -72f, size.x - 80f, 24f);
        }
        return modalGO;
    }

    private static GameObject BuildModalLoadStory(Transform parent, UIThemeEditor.FontSet F, out Button btnClose, out Transform contentContainer, out TextMeshProUGUI txtEmpty)
    {
        GameObject modalGO = BuildModalShell("Modal_LoadStory", parent, "Muat Cerita", "Pilih simpanan untuk melanjutkan studi dan relasi Devano.",
            new Vector2(860f, 640f), F, out GameObject winGO);

        GameObject scrollGO = CreateUIObject("ScrollView_Slots", winGO.transform);
        RectTransform rtScroll = (RectTransform)scrollGO.transform;
        rtScroll.anchorMin = rtScroll.anchorMax = rtScroll.pivot = new Vector2(0.5f, 0.5f);
        rtScroll.anchoredPosition = new Vector2(0f, -10f);
        rtScroll.sizeDelta = new Vector2(790f, 440f);
        ScrollRect scrollRect = scrollGO.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;

        GameObject viewportGO = CreateUIObject("Viewport", scrollGO.transform);
        StretchFull((RectTransform)viewportGO.transform);
        viewportGO.AddComponent<RectMask2D>();

        GameObject contentGO = CreateUIObject("Content", viewportGO.transform);
        RectTransform rtContent = (RectTransform)contentGO.transform;
        rtContent.anchorMin = new Vector2(0f, 1f);
        rtContent.anchorMax = new Vector2(1f, 1f);
        rtContent.pivot = new Vector2(0.5f, 1f);
        rtContent.sizeDelta = new Vector2(0f, 300f);
        VerticalLayoutGroup vlg = AddVertical(contentGO, 12f);
        vlg.padding = new RectOffset(12, 12, 12, 12);
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;
        contentGO.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        scrollRect.viewport = (RectTransform)viewportGO.transform;
        scrollRect.content = rtContent;

        txtEmpty = Text("Txt_EmptySaves", winGO.transform, "Belum ada cerita tersimpan. Mulai lewat Cerita Baru.", F.regular, UITheme.SizeBody, UITheme.TextDim);
        RectTransform rtEmpty = txtEmpty.rectTransform;
        rtEmpty.anchorMin = rtEmpty.anchorMax = rtEmpty.pivot = new Vector2(0.5f, 0.5f);
        rtEmpty.sizeDelta = new Vector2(600f, 40f);
        txtEmpty.alignment = TextAlignmentOptions.Center;
        txtEmpty.gameObject.SetActive(false);

        btnClose = CreateSimpleButton("Btn_CloseModal", winGO.transform, "Tutup", F, false);
        PlaceBottom((RectTransform)btnClose.transform, 24f, new Vector2(180f, 48f));

        contentContainer = contentGO.transform;
        modalGO.SetActive(false);
        return modalGO;
    }

    private static GameObject BuildModalConfig(Transform parent, UIThemeEditor.FontSet F, out Button btnClose, out Slider slBgm, out Slider slSfx, out Slider slSpeed)
    {
        GameObject modalGO = BuildModalShell("Modal_Config", parent, "Pengaturan", null, new Vector2(740f, 440f), F, out GameObject winGO);

        GameObject settingsCont = CreateUIObject("SettingsContainer", winGO.transform);
        RectTransform rtSettings = (RectTransform)settingsCont.transform;
        rtSettings.anchorMin = rtSettings.anchorMax = rtSettings.pivot = new Vector2(0.5f, 0.5f);
        rtSettings.anchoredPosition = new Vector2(0f, 8f);
        rtSettings.sizeDelta = new Vector2(640f, 220f);
        VerticalLayoutGroup vlg = AddVertical(settingsCont, 22f);
        vlg.childControlHeight = true;
        vlg.childForceExpandHeight = false;
        vlg.childForceExpandWidth = true;
        vlg.childAlignment = TextAnchor.MiddleCenter;

        slBgm = CreateSettingSlider("Slider_BGM", settingsCont.transform, "Musik latar", 0f, 1f, 0.8f, F);
        slSfx = CreateSettingSlider("Slider_SFX", settingsCont.transform, "Efek suara", 0f, 1f, 1.0f, F);
        slSpeed = CreateSettingSlider("Slider_TextSpeed", settingsCont.transform, "Jeda ketik teks", 0.01f, 0.08f, 0.03f, F);

        btnClose = CreateSimpleButton("Btn_CloseModal", winGO.transform, "Simpan & tutup", F, true);
        PlaceBottom((RectTransform)btnClose.transform, 28f, new Vector2(220f, 48f));

        modalGO.SetActive(false);
        return modalGO;
    }

    private static Slider CreateSettingSlider(string name, Transform parent, string label, float min, float max, float val, UIThemeEditor.FontSet F)
    {
        GameObject rowGO = CreateUIObject(name + "_Row", parent);
        HorizontalLayoutGroup hlg = rowGO.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 20f;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;
        LayoutElement rowLe = rowGO.AddComponent<LayoutElement>();
        rowLe.preferredHeight = 46f;
        rowLe.minHeight = 46f;

        TextMeshProUGUI txtLbl = Text("Label", rowGO.transform, label, F.bold, UITheme.SizeLabel, UITheme.Text);
        txtLbl.alignment = TextAlignmentOptions.MidlineLeft;
        LayoutElement lblLe = txtLbl.gameObject.AddComponent<LayoutElement>();
        lblLe.preferredWidth = 200f;
        lblLe.preferredHeight = 32f;

        GameObject sliderGO = CreateUIObject(name, rowGO.transform);
        LayoutElement leSlider = sliderGO.AddComponent<LayoutElement>();
        leSlider.flexibleWidth = 1f;
        leSlider.preferredHeight = 10f;
        leSlider.minHeight = 10f;

        Slider slider = sliderGO.AddComponent<Slider>();
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = val;

        GameObject bgGO = CreateUIObject("Background", sliderGO.transform);
        StretchFull((RectTransform)bgGO.transform);
        UITheme.StyleRounded(bgGO.AddComponent<Image>(), UITheme.Line, 2f);

        GameObject fillArea = CreateUIObject("Fill Area", sliderGO.transform);
        StretchFull((RectTransform)fillArea.transform);
        GameObject fillGO = CreateUIObject("Fill", fillArea.transform);
        StretchFull((RectTransform)fillGO.transform);
        UITheme.StyleRounded(fillGO.AddComponent<Image>(), UITheme.Accent, 2f);
        slider.fillRect = (RectTransform)fillGO.transform;

        // Pegangan bulat proporsional (tinggi tetap 22px, tidak ikut ketarik tinggi track)
        GameObject handleArea = CreateUIObject("Handle Slide Area", sliderGO.transform);
        StretchFull((RectTransform)handleArea.transform);
        GameObject handle = CreateUIObject("Handle", handleArea.transform);
        RectTransform rtHandle = (RectTransform)handle.transform;
        rtHandle.anchorMin = new Vector2(0f, 0.5f);
        rtHandle.anchorMax = new Vector2(0f, 0.5f);
        rtHandle.pivot = new Vector2(0.5f, 0.5f);
        rtHandle.sizeDelta = new Vector2(22f, 22f);
        Image hImg = UITheme.StyleRounded(handle.AddComponent<Image>(), UITheme.Text, 0.25f);
        slider.handleRect = rtHandle;
        slider.targetGraphic = hImg;

        // Pembacaan nilai numerik di kanan slider (diperbarui MainMenuController)
        TextMeshProUGUI txtVal = Text("Txt_Value", rowGO.transform, "", F.regular, UITheme.SizeCaption, UITheme.TextDim);
        txtVal.alignment = TextAlignmentOptions.MidlineRight;
        LayoutElement valLe = txtVal.gameObject.AddComponent<LayoutElement>();
        valLe.preferredWidth = 68f;
        valLe.preferredHeight = 32f;

        return slider;
    }

    // =========================================================================
    // PREFAB SLOT SIMPANAN
    // =========================================================================
    public static GameObject CreateOrUpdateSlotPrefab(UIThemeEditor.FontSet F)
    {
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");

        GameObject itemGO = new GameObject("LoadSlotItemPrefab", typeof(RectTransform));
        ((RectTransform)itemGO.transform).sizeDelta = new Vector2(760f, 96f);
        LayoutElement le = itemGO.AddComponent<LayoutElement>();
        le.preferredWidth = 760f;
        le.preferredHeight = 96f;
        UITheme.StyleRounded(itemGO.AddComponent<Image>(), UITheme.Raised, 0.35f);

        HorizontalLayoutGroup hlg = itemGO.AddComponent<HorizontalLayoutGroup>();
        hlg.padding = new RectOffset(24, 20, 14, 14);
        hlg.spacing = 16f;
        hlg.childAlignment = TextAnchor.MiddleLeft;
        hlg.childControlWidth = hlg.childControlHeight = true;
        hlg.childForceExpandWidth = hlg.childForceExpandHeight = false;

        GameObject leftCol = CreateUIObject("LeftColumn", itemGO.transform);
        AddVertical(leftCol, 4f);
        leftCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
        TextMeshProUGUI txtTitle = Text("Txt_SlotTitle", leftCol.transform, "Slot 1", F.bold, UITheme.SizeLabel, UITheme.Text);
        TextMeshProUGUI txtDetails = Text("Txt_SlotDetails", leftCol.transform, "Hari 1 · Pagi", F.regular, UITheme.SizeCaption, UITheme.TextDim);

        GameObject midCol = CreateUIObject("MidColumn", itemGO.transform);
        VerticalLayoutGroup vMid = AddVertical(midCol, 4f);
        vMid.childAlignment = TextAnchor.MiddleRight;
        TextMeshProUGUI txtStats = Text("Txt_Stats", midCol.transform, "", F.regular, UITheme.SizeCaption, UITheme.Text);
        txtStats.alignment = TextAlignmentOptions.Right;
        TextMeshProUGUI txtDate = Text("Txt_Date", midCol.transform, "", F.regular, UITheme.SizeCaption, UITheme.TextDim);
        txtDate.alignment = TextAlignmentOptions.Right;

        Button btnLoad = CreateSimpleButton("Btn_Load", itemGO.transform, "Muat", F, true);
        LayoutElement leLoad = btnLoad.gameObject.AddComponent<LayoutElement>();
        leLoad.preferredWidth = 110f;
        leLoad.preferredHeight = 48f;

        LoadSlotItemUI itemUI = itemGO.AddComponent<LoadSlotItemUI>();
        itemUI.txtTitle = txtTitle;
        itemUI.txtDetails = txtDetails;
        itemUI.txtDate = txtDate;
        itemUI.txtStats = txtStats;
        itemUI.btnLoad = btnLoad;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(itemGO, PREFAB_PATH);
        Object.DestroyImmediate(itemGO);
        AssetDatabase.SaveAssets();
        return prefab;
    }

    // =========================================================================
    // UTIL
    // =========================================================================
    /// <summary>Primer = isi terang + teks navy; sekunder = isi garis + teks terang.</summary>
    private static Button CreateSimpleButton(string name, Transform parent, string label, UIThemeEditor.FontSet F, bool primary)
    {
        GameObject btnGO = CreateUIObject(name, parent);
        ((RectTransform)btnGO.transform).sizeDelta = new Vector2(160f, 48f);
        Image img = UITheme.StyleRounded(btnGO.AddComponent<Image>(), primary ? UITheme.Text : UITheme.Line, 0.35f);

        Button btn = btnGO.AddComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
        cb.pressedColor = new Color(0.88f, 0.88f, 0.88f, 1f);
        cb.selectedColor = cb.highlightedColor;
        btn.colors = cb;

        TextMeshProUGUI tmp = Text("Text (TMP)", btnGO.transform, label, F.bold, UITheme.SizeBody, primary ? UITheme.OnAccent : UITheme.Text);
        StretchFull(tmp.rectTransform);
        tmp.alignment = TextAlignmentOptions.Center;
        return btn;
    }

    private static void PlaceTop(RectTransform rt, float y, float width, float height)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = new Vector2(width, height);
    }

    private static void PlaceBottom(RectTransform rt, float y, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = size;
    }

    private static VerticalLayoutGroup AddVertical(GameObject go, float spacing)
    {
        VerticalLayoutGroup v = go.AddComponent<VerticalLayoutGroup>();
        v.spacing = spacing;
        v.childControlWidth = v.childControlHeight = true;
        v.childForceExpandWidth = v.childForceExpandHeight = false;
        return v;
    }

    private static TextMeshProUGUI Text(string name, Transform parent, string text, TMP_FontAsset font, float size, Color color)
    {
        GameObject go = CreateUIObject(name, parent);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        if (font != null) t.font = font;
        UITheme.Label(t, size, color, false);
        t.text = text;
        t.alignment = TextAlignmentOptions.TopLeft;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        return t;
    }

    private static void ConfigureSpriteTexture(string path)
    {
        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti == null) return;
        bool changed = false;
        if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; changed = true; }
        if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; changed = true; }
        if (ti.mipmapEnabled) { ti.mipmapEnabled = false; changed = true; }
        if (changed) ti.SaveAndReimport();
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
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    public static void UpdateBuildSettings()
    {
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MainMenuScene.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/SampleScene.unity", true)
        };

        // Nama produk = judul game (judul jendela build & folder persistentDataPath/PlayerPrefs)
        PlayerSettings.productName = GAME_TITLE;
        Debug.Log("<color=green>[BuildSettings]</color> Build Settings diperbarui: [0] MainMenuScene.unity, [1] SampleScene.unity");
    }
}
#endif
