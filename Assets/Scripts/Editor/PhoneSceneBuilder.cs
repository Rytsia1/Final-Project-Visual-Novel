#if UNITY_EDITOR
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using TMPro;

/// <summary>
/// Membangun ponsel in-game (Panel_SmartphoneRoot + PhoneUIController) dengan aset Textures/UI_Phone:
/// Home, WeTalk (daftar & ruang chat), Akhir Pekan, dan Simpan/Muat.
/// Daftar kontak/venue/pertanyaan cepat diisi saat runtime dari SQLite lewat template tersembunyi.
/// </summary>
public static class PhoneSceneBuilder
{
    private const string SCENE_PATH = "Assets/Scenes/SampleScene.unity";
    private const string BG_BEDROOM_PATH = "Assets/Resources/Textures/ingame_bedroom_bg.jpg";

    private const string SPRITE_FRAME_OUTER = "Assets/Textures/UI_Phone/phone_frame_outer.png";
    private const string SPRITE_WALLPAPER = "Assets/Textures/UI_Phone/phone_wallpaper.png";
    private const string SPRITE_WIDGET_BG = "Assets/Textures/UI_Phone/widget_card_bg.png";
    private const string SPRITE_APP_BG = "Assets/Textures/UI_Phone/app_icon_bg.png";
    private const string SPRITE_VIGNETTE_SIDE = "Assets/Textures/UI_Phone/phone_vignette_side.png";

    // Calendar App Assets
    private const string SPRITE_CAL_BODY_BG = "Assets/Textures/UI_Phone/cal_body_bg.png";
    private const string SPRITE_CAL_HEADER_ARCH = "Assets/Textures/UI_Phone/cal_header_arch.png";
    private const string SPRITE_CAL_BOTTOM_NAV = "Assets/Textures/UI_Phone/cal_bottom_nav.png";
    private const string SPRITE_CAL_ACT_BAR = "Assets/Textures/UI_Phone/cal_activity_bar.png";
    private const string SPRITE_CIRCLE = "Assets/Textures/UI_Phone/circle_64.png";

    // Chat Contacts App Assets
    private const string SPRITE_CHAT_BG_GRADIENT = "Assets/Textures/UI_Phone/chat_bg_gradient.png";
    private const string SPRITE_SEARCH_BAR_PILL = "Assets/Textures/UI_Phone/search_bar_pill.png";
    private const string SPRITE_CHAT_CARD_BG = "Assets/Textures/UI_Phone/chat_card_bg.png";
    private const string ICON_SEARCH = "Assets/Textures/UI_Phone/icon_search.png";
    private const string SPRITE_AVATAR_USER = "Assets/Textures/UI_Phone/avatar_user_silhouette.png";

    // Chat Room App Assets (No Keypad)
    private const string SPRITE_CHAT_ROOM_BG = "Assets/Textures/UI_Phone/chat_room_bg.png";
    private const string SPRITE_CHAT_HEADER_BAR = "Assets/Textures/UI_Phone/chat_header_bar.png";
    private const string SPRITE_CHAT_BOTTOM_BAR = "Assets/Textures/UI_Phone/chat_bottom_bar.png";
    private const string SPRITE_BUBBLE_INCOMING = "Assets/Textures/UI_Phone/bubble_incoming.png";
    private const string SPRITE_BUBBLE_OUTGOING = "Assets/Textures/UI_Phone/bubble_outgoing.png";
    private const string SPRITE_BUBBLE_TAIL_L = "Assets/Textures/UI_Phone/bubble_tail_left.png";
    private const string SPRITE_BUBBLE_TAIL_R = "Assets/Textures/UI_Phone/bubble_tail_right.png";
    private const string SPRITE_CHAT_STICKER = "Assets/Textures/UI_Phone/chat_sticker_meme.png";
    private const string ICON_PLUS = "Assets/Textures/UI_Phone/icon_plus.png";
    private const string ICON_SEND_PLANE = "Assets/Textures/UI_Phone/icon_send_plane.png";

    private const string ICON_NAV_BACK = "Assets/Textures/UI_Phone/icon_nav_back.png";
    private const string ICON_NAV_HOME = "Assets/Textures/UI_Phone/icon_nav_home.png";
    private const string ICON_NAV_RECENTS = "Assets/Textures/UI_Phone/icon_nav_recents.png";
    private const string ICON_CHEV_LEFT = "Assets/Textures/UI_Phone/chevron_left.png";
    private const string ICON_CHEV_RIGHT = "Assets/Textures/UI_Phone/chevron_right.png";

    // Phone Home App Icons
    private const string ICON_CALL = "Assets/Textures/UI_Phone/icon_phone_call.png";
    private const string ICON_CHAT = "Assets/Textures/UI_Phone/icon_phone_chat.png";
    private const string ICON_CAM = "Assets/Textures/UI_Phone/icon_phone_camera.png";
    private const string ICON_SETTING = "Assets/Textures/UI_Phone/icon_phone_setting.png";
    private const string ICON_SAVE = "Assets/Textures/UI_Phone/icon_phone_save.png";
    private const string ICON_RELATION = "Assets/Textures/UI_Phone/icon_relation_badge.png";

    private const string ICON_WIFI = "Assets/Textures/UI_Phone/icon_status_wifi.png";
    private const string ICON_SIGNAL = "Assets/Textures/UI_Phone/icon_status_signal.png";
    private const string ICON_BATTERY = "Assets/Textures/UI_Phone/icon_status_battery.png";

    private const string FONT_POPPINS_SDF = "Assets/Fonts/Poppins-Bold SDF.asset";
    private const string FONT_PATRICK_SDF = "Assets/Fonts/PatrickHand-Regular SDF.asset";

    // =========================================================
    // UTILITIES & TEXTURE CONFIG
    // =========================================================

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float fontSize, Color color, bool bold = false)
    {
        GameObject go = CreateUIObject(name, parent);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = fontSize;
        tmp.color = color;
        if (bold) tmp.fontStyle = FontStyles.Bold;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static void ConfigurePhoneTextures()
    {
        ConfigureSpriteTexture(BG_BEDROOM_PATH, Vector4.zero);
        ConfigureSpriteTexture(SPRITE_FRAME_OUTER, new Vector4(50, 50, 50, 50));
        ConfigureSpriteTexture(SPRITE_WALLPAPER, Vector4.zero);
        ConfigureSpriteTexture(SPRITE_WIDGET_BG, new Vector4(24, 24, 24, 24));
        ConfigureSpriteTexture(SPRITE_APP_BG, new Vector4(20, 20, 20, 20));
        ConfigureSpriteTexture(SPRITE_VIGNETTE_SIDE, Vector4.zero);

        ConfigureSpriteTexture(SPRITE_CAL_BODY_BG, Vector4.zero);
        ConfigureSpriteTexture(SPRITE_CAL_HEADER_ARCH, Vector4.zero);
        ConfigureSpriteTexture(SPRITE_CAL_BOTTOM_NAV, Vector4.zero);
        ConfigureSpriteTexture(SPRITE_CAL_ACT_BAR, Vector4.zero);

        ConfigureSpriteTexture(ICON_NAV_BACK, Vector4.zero);
        ConfigureSpriteTexture(ICON_NAV_HOME, Vector4.zero);
        ConfigureSpriteTexture(ICON_NAV_RECENTS, Vector4.zero);
        ConfigureSpriteTexture(ICON_CHEV_LEFT, Vector4.zero);
        ConfigureSpriteTexture(ICON_CHEV_RIGHT, Vector4.zero);

        ConfigureSpriteTexture(ICON_CALL, Vector4.zero);
        ConfigureSpriteTexture(ICON_CHAT, Vector4.zero);
        ConfigureSpriteTexture(ICON_CAM, Vector4.zero);
        ConfigureSpriteTexture(ICON_SETTING, Vector4.zero);
        ConfigureSpriteTexture(ICON_SAVE, Vector4.zero);
        ConfigureSpriteTexture(ICON_RELATION, Vector4.zero);

        ConfigureSpriteTexture(ICON_WIFI, Vector4.zero);
        ConfigureSpriteTexture(ICON_SIGNAL, Vector4.zero);
        ConfigureSpriteTexture(ICON_BATTERY, Vector4.zero);
        ConfigureSpriteTexture(SPRITE_CIRCLE, Vector4.zero);

        ConfigureSpriteTexture(SPRITE_CHAT_BG_GRADIENT, Vector4.zero);
        ConfigureSpriteTexture(SPRITE_SEARCH_BAR_PILL, new Vector4(46, 46, 46, 46));
        ConfigureSpriteTexture(SPRITE_CHAT_CARD_BG, new Vector4(24, 24, 24, 24));
        ConfigureSpriteTexture(ICON_SEARCH, Vector4.zero);
        ConfigureSpriteTexture(SPRITE_AVATAR_USER, Vector4.zero);

        ConfigureSpriteTexture(SPRITE_CHAT_ROOM_BG, Vector4.zero);
        ConfigureSpriteTexture(SPRITE_CHAT_HEADER_BAR, Vector4.zero);
        ConfigureSpriteTexture(SPRITE_CHAT_BOTTOM_BAR, Vector4.zero);
        ConfigureSpriteTexture(SPRITE_BUBBLE_INCOMING, new Vector4(24, 24, 24, 24));
        ConfigureSpriteTexture(SPRITE_BUBBLE_OUTGOING, new Vector4(24, 24, 24, 24));
        ConfigureSpriteTexture(SPRITE_BUBBLE_TAIL_L, Vector4.zero);
        ConfigureSpriteTexture(SPRITE_BUBBLE_TAIL_R, Vector4.zero);
        ConfigureSpriteTexture(SPRITE_CHAT_STICKER, Vector4.zero);
        ConfigureSpriteTexture(ICON_PLUS, Vector4.zero);
        ConfigureSpriteTexture(ICON_SEND_PLANE, Vector4.zero);
    }

    private static void ConfigureSpriteTexture(string path, Vector4 borders)
    {
        TextureImporter ti = AssetImporter.GetAtPath(path) as TextureImporter;
        if (ti != null)
        {
            bool changed = false;
            if (ti.textureType != TextureImporterType.Sprite)
            {
                ti.textureType = TextureImporterType.Sprite;
                changed = true;
            }
            if (ti.spriteImportMode != SpriteImportMode.Single)
            {
                ti.spriteImportMode = SpriteImportMode.Single;
                changed = true;
            }
            if (ti.mipmapEnabled)
            {
                ti.mipmapEnabled = false;
                changed = true;
            }
            if (borders != Vector4.zero && ti.spriteBorder != borders)
            {
                ti.spriteBorder = borders;
                changed = true;
            }
            if (changed)
            {
                ti.SaveAndReimport();
            }
        }
    }

    private const string FONT_CAVEAT_SDF = "Assets/Fonts/CaveatBrush-Regular SDF.asset";

    // Token remodel (UITheme). Aksen oranye hanya untuk "hari ini" di kalender; tombol aksi utama memakai isi terang.
    private static readonly Color PH_SCREEN = UITheme.Base;
    private static readonly Color PH_BAR = UITheme.Base;
    private static readonly Color PH_TEXT = UITheme.Text;
    private static readonly Color PH_TEXT_DIM = UITheme.TextDim;
    private static readonly Color PH_NAVY = UITheme.OnAccent;
    private static readonly Color PH_PRIMARY = UITheme.Text;   // isi tombol aksi utama (teks navy)
    private static readonly Color PH_SECONDARY = UITheme.Line; // isi tombol sekunder (teks terang)
    private static readonly Color PH_CHAT_BG = UITheme.Base;
    private static readonly Color PH_GLASS = UITheme.Raised;

    private const float PH_SCREEN_W = 554f;
    private const float PH_STATUS_H = 52f;
    private const float PH_NAV_H = 76f;
    private const float PH_HEADER_H = 84f;

    private static TMP_FontAsset _phFont, _phFontRegular, _phFontChat;

    [MenuItem("Game Debug/Build Smartphone (Functional)")]
    public static void BuildFunctionalPhoneMenu()
    {
        BuildFunctionalPhone();
    }

    public static void BuildFunctionalPhone()
    {
        Debug.Log("<color=cyan>=== MEMBANGUN SMARTPHONE FUNGSIONAL ===</color>");
        ConfigurePhoneTextures();

        UIThemeEditor.FontSet F = UIThemeEditor.Fonts();
        UITheme.RoundedSprite = UIThemeEditor.RoundedSprite();
        _phFont = F.bold;
        _phFontRegular = F.regular;
        _phFontChat = F.dialogue;

        var scene = EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single);
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[PhoneSceneBuilder] Canvas tidak ditemukan di SampleScene.");
            return;
        }

        foreach (string old in new[] { "Panel_SmartphoneRoot", "Panel_PhoneScreen" })
        {
            Transform t = canvas.transform.Find(old);
            if (t != null) Object.DestroyImmediate(t.gameObject);
        }

        // Root: overlay redup layar penuh (menahan klik ke HUD) + PhoneUIController
        GameObject root = CreateUIObject("Panel_SmartphoneRoot", canvas.transform);
        StretchFull((RectTransform)root.transform);
        Image dim = root.AddComponent<Image>();
        dim.color = new Color(UITheme.Base.r, UITheme.Base.g, UITheme.Base.b, 0.7f);
        PhoneUIController phone = root.AddComponent<PhoneUIController>();

        // Bodi ponsel solid navy bertepi garis + layar bermask
        Image body = PhRect("Img_PhoneBody", root.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600f, 975f), PH_SCREEN);
        PhRounded(body, 0.12f);
        body.raycastTarget = true;
        UITheme.SetOutline(body.gameObject, UITheme.Line, 2f);

        Image screen = PhRect("ScreenDisplay", body.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, -24f), new Vector2(PH_SCREEN_W, 840f), PH_SCREEN);
        screen.gameObject.AddComponent<RectMask2D>();

        // Area isi aplikasi (di antara status bar dan nav bar)
        GameObject content = CreateUIObject("ScreenContent", screen.transform);
        RectTransform rtContent = (RectTransform)content.transform;
        StretchFull(rtContent);
        rtContent.offsetMin = new Vector2(0f, PH_NAV_H);
        rtContent.offsetMax = new Vector2(0f, -PH_STATUS_H);

        // Status bar
        Image status = PhBand("StatusBar", screen.transform, true, PH_STATUS_H, PH_BAR);
        phone.txtStatusBarTime = PhText("Txt_StatusBarTime", status.transform, "11.30", UITheme.SizeCaption, PH_TEXT, TextAlignmentOptions.MidlineLeft);
        PhLeftColumn(phone.txtStatusBarTime.rectTransform, 28f, 200f);
        // Sisi kanan: blok & hari (info nyata), menggantikan ikon wifi/sinyal/baterai dekoratif
        phone.txtStatusBarDay = PhText("Txt_StatusBarDay", status.transform, "Siang · Hari 1", UITheme.SizeCaption, PH_TEXT_DIM, TextAlignmentOptions.MidlineRight, _phFontRegular);
        RectTransform rtDay = phone.txtStatusBarDay.rectTransform;
        rtDay.anchorMin = new Vector2(1f, 0f);
        rtDay.anchorMax = new Vector2(1f, 1f);
        rtDay.pivot = new Vector2(1f, 0.5f);
        rtDay.offsetMin = new Vector2(-260f, 0f);
        rtDay.offsetMax = new Vector2(-28f, 0f);

        // Nav bar bawah
        Image nav = PhBand("BottomNav", screen.transform, false, PH_NAV_H, PH_BAR);
        HorizontalLayoutGroup navLayout = nav.gameObject.AddComponent<HorizontalLayoutGroup>();
        navLayout.padding = new RectOffset(40, 40, 12, 12);
        navLayout.childAlignment = TextAnchor.MiddleCenter;
        navLayout.childControlWidth = true;
        navLayout.childControlHeight = true;
        navLayout.childForceExpandWidth = true;
        phone.btnNavBack = PhNavButton(nav.transform, "Btn_NavBack", ICON_NAV_BACK, null);
        phone.btnNavHome = PhNavButton(nav.transform, "Btn_NavHome", ICON_NAV_HOME, null);
        phone.btnNavClose = PhNavButton(nav.transform, "Btn_NavClose", null, "Tutup");
        UnityEventTools.AddPersistentListener(phone.btnNavBack.onClick, phone.OnClick_NavBack);
        UnityEventTools.AddPersistentListener(phone.btnNavHome.onClick, phone.OnClick_NavHome);
        UnityEventTools.AddPersistentListener(phone.btnNavClose.onClick, phone.OnClick_NavClose);

        // Template runtime (di luar layar, induknya nonaktif)
        GameObject templates = CreateUIObject("Templates", root.transform);
        templates.SetActive(false);

        BuildPhoneHome(content.transform, phone);
        BuildPhoneWeTalk(content.transform, templates.transform, phone);
        BuildPhoneOuting(content.transform, phone);
        BuildPhoneSave(content.transform, phone);

        root.transform.SetAsLastSibling();
        root.SetActive(false); // dibuka lewat HUD -> PhoneUIController.BukaPhone

        EditorUtility.SetDirty(phone);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, SCENE_PATH);
        AssetDatabase.SaveAssets();

        CapturePhonePreviews(canvas, root, phone);
        EditorSceneManager.OpenScene(SCENE_PATH, OpenSceneMode.Single); // buang perubahan pratinjau
        Debug.Log("<color=green>=== SMARTPHONE FUNGSIONAL SELESAI ===</color>");
    }

    // Pratinjau Hari 1 Siang (Senin): Home dan daftar WeTalk. Tidak disimpan ke scene.
    private static void CapturePhonePreviews(Canvas canvas, GameObject root, PhoneUIController phone)
    {
        Camera cam = Camera.main != null ? Camera.main : Object.FindFirstObjectByType<Camera>();
        foreach (string hide in new[] { "Panel_TopStats", "Panel_ActivityGrid", "Panel_DialogueBox", "Panel_PredictiveTooltip" })
        {
            Transform t = canvas.transform.Find(hide);
            if (t != null) t.gameObject.SetActive(false);
        }
        root.SetActive(true);

        System.DateTime today = new System.DateTime(2026, 9, 14);
        PhoneUIController.RenderCalendar(phone.calendarGrid, today, 1);
        phone.txtHomeDay.text = "Senin";
        phone.txtHomeDate.text = "14 September 2026";
        phone.txtStatusBarTime.text = "11.30";
        phone.txtNextExam.text = "UTS · Selasa, 13 Okt";
        phone.txtNextExamSub.text = "29 hari lagi · Teori 20/50 · Praktik 20/45";
        phone.btnAppOuting.interactable = false;
        phone.screenHome.SetActive(true);
        phone.screenWeTalkApp.SetActive(false);
        phone.screenOutingApp.SetActive(false);
        phone.screenSaveApp.SetActive(false);
        IngameSceneBuilder.CaptureScene1080p(canvas, cam, "test_render_phone_1080p.png", "Assets/Textures/UI_Phone");

        phone.screenHome.SetActive(false);
        phone.screenWeTalkApp.SetActive(true);
        phone.panelChatList.SetActive(true);
        phone.panelChatRoom.SetActive(false);
        string[][] rows = { new[] { "Xiang Bai", "Guanxi 10 · sapa = Guanxi +5" }, new[] { "Li Haoran", "Guanxi 10 · sapa = Guanxi +5" }, new[] { "Yang Mei", "Sudah disapa hari ini" } };
        foreach (string[] r in rows)
        {
            GameObject row = Object.Instantiate(phone.greetTemplate, phone.greetContainer);
            row.SetActive(true);
            foreach (TextMeshProUGUI t in row.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (t.name == "Txt_Name") t.text = r[0];
                else if (t.name == "Txt_Sub") t.text = r[1];
                else if (t.name == "Txt_Initial") t.text = r[0].Substring(0, 1);
            }
            row.transform.Find("Btn_Sapa").gameObject.SetActive(!r[1].StartsWith("Sudah"));
        }
        IngameSceneBuilder.CaptureScene1080p(canvas, cam, "test_render_phone_chat_1080p.png", "Assets/Textures/UI_Phone");
    }

    // -------------------------------------------------------------------------
    // LAYAR
    // -------------------------------------------------------------------------
    private static void BuildPhoneHome(Transform content, PhoneUIController phone)
    {
        GameObject scr = PhScreen("Screen_HomeScreen", content);
        const float cardW = PH_SCREEN_W - 56f;

        // Tanggal hari ini (jam sudah ada di status bar)
        phone.txtHomeDay = PhText("Txt_HomeDay", scr.transform, "Senin", UITheme.SizeCaption, PH_TEXT_DIM, TextAlignmentOptions.TopLeft, _phFontRegular);
        PhPlace(phone.txtHomeDay.rectTransform, new Vector2(0f, 1f), new Vector2(28f, -16f), new Vector2(cardW, 22f));
        phone.txtHomeDate = PhText("Txt_HomeDate", scr.transform, "14 September 2026", UITheme.SizeTitle, PH_TEXT, TextAlignmentOptions.TopLeft);
        PhPlace(phone.txtHomeDate.rectTransform, new Vector2(0f, 1f), new Vector2(28f, -38f), new Vector2(cardW, 36f));
        phone.txtHomeClock = null;

        // Kalender bulan berjalan (sel diisi PhoneUIController.RenderCalendar)
        Image cal = PhRect("Card_Calendar", scr.transform, new Vector2(0.5f, 1f), new Vector2(0f, -92f), new Vector2(cardW, 316f), PH_GLASS);
        PhRounded(cal, 0.3f);
        GridLayoutGroup grid = cal.gameObject.AddComponent<GridLayoutGroup>();
        grid.padding = new RectOffset(14, 14, 14, 14);
        grid.cellSize = new Vector2((cardW - 28f - 6f * 4f) / 7f, 36f);
        grid.spacing = new Vector2(4f, 4f);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 7;
        phone.calendarGrid = cal.transform;

        // Ujian berikutnya
        Image next = PhRect("Card_NextExam", scr.transform, new Vector2(0.5f, 1f), new Vector2(0f, -424f), new Vector2(cardW, 96f), PH_GLASS);
        PhRounded(next, 0.3f);
        TextMeshProUGUI nextLabel = PhText("Txt_NextLabel", next.transform, "Berikutnya", UITheme.SizeCaption, PH_TEXT_DIM, TextAlignmentOptions.TopLeft, _phFontRegular);
        PhPlace(nextLabel.rectTransform, new Vector2(0f, 1f), new Vector2(18f, -12f), new Vector2(cardW - 36f, 22f));
        phone.txtNextExam = PhText("Txt_NextExam", next.transform, "UTS · Selasa, 13 Okt", UITheme.SizeLabel, PH_TEXT, TextAlignmentOptions.TopLeft);
        PhPlace(phone.txtNextExam.rectTransform, new Vector2(0f, 1f), new Vector2(18f, -34f), new Vector2(cardW - 36f, 28f));
        phone.txtNextExamSub = PhText("Txt_NextExamSub", next.transform, "29 hari lagi", UITheme.SizeCaption, PH_TEXT_DIM, TextAlignmentOptions.TopLeft, _phFontRegular);
        PhPlace(phone.txtNextExamSub.rectTransform, new Vector2(0f, 1f), new Vector2(18f, -62f), new Vector2(cardW - 36f, 22f));

        // Ikon aplikasi, selalu berlabel
        GameObject apps = CreateUIObject("AppGrid", scr.transform);
        PhPlace((RectTransform)apps.transform, new Vector2(0.5f, 0f), new Vector2(0f, 58f), new Vector2(cardW, 110f));
        HorizontalLayoutGroup hlg = apps.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 28f;
        hlg.childAlignment = TextAnchor.MiddleCenter;
        hlg.childControlWidth = hlg.childControlHeight = false;
        hlg.childForceExpandWidth = hlg.childForceExpandHeight = false;

        UnityEventTools.AddPersistentListener(PhAppIcon(apps.transform, "Btn_AppWeTalk", ICON_CHAT, "Tongxin").onClick, phone.OnClick_AppWeTalk);
        phone.btnAppOuting = PhAppIcon(apps.transform, "Btn_AppOuting", ICON_RELATION, "Akhir Pekan");
        UnityEventTools.AddPersistentListener(phone.btnAppOuting.onClick, phone.OnClick_AppOuting);
        UnityEventTools.AddPersistentListener(PhAppIcon(apps.transform, "Btn_AppSave", ICON_SAVE, "Simpan").onClick, phone.OnClick_AppSave);

        phone.txtOutingHint = PhText("Txt_OutingHint", scr.transform, "Akhir Pekan dibuka Sabtu & Minggu.", UITheme.SizeCaption, PH_TEXT_DIM, TextAlignmentOptions.Center, _phFontRegular);
        PhPlace(phone.txtOutingHint.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 20f), new Vector2(cardW, 24f));

        phone.screenHome = scr;
    }

    private static void BuildPhoneWeTalk(Transform content, Transform templates, PhoneUIController phone)
    {
        GameObject scr = PhScreen("Screen_WeTalkApp", content);
        phone.screenWeTalkApp = scr;

        // --- Daftar chat ---
        GameObject list = CreateUIObject("Panel_ChatList", scr.transform);
        StretchFull((RectTransform)list.transform);
        PhHeader(list.transform, "Tongxin", false, null);

        Image card = PhRect("Btn_ChatEdelweiss", list.transform, new Vector2(0.5f, 1f), new Vector2(0f, -PH_HEADER_H - 20f), new Vector2(PH_SCREEN_W - 48f, 100f), PH_GLASS);
        PhRounded(card, 0.3f);
        card.raycastTarget = true;
        PhAvatar(card.transform, new Vector2(22f, 0f), 64f);
        TextMeshProUGUI name = PhText("Txt_Name", card.transform, "Edelweiss Mayori", UITheme.SizeLabel, PH_TEXT, TextAlignmentOptions.TopLeft);
        PhPlace(name.rectTransform, new Vector2(0f, 1f), new Vector2(104f, -24f), new Vector2(360f, 30f));
        TextMeshProUGUI preview = PhText("Txt_Preview", card.transform, "Info broker kampus · tanya kabar teman", UITheme.SizeCaption, PH_TEXT_DIM, TextAlignmentOptions.TopLeft, _phFontRegular);
        PhPlace(preview.rectTransform, new Vector2(0f, 1f), new Vector2(104f, -56f), new Vector2(360f, 24f));
        Button btnCard = card.gameObject.AddComponent<Button>();
        btnCard.targetGraphic = card;
        PhTint(btnCard, true);
        UnityEventTools.AddPersistentListener(btnCard.onClick, phone.OnClick_OpenEdelweissChat);
        phone.panelChatList = list;

        // Sapa duluan (SO-02): satu baris per NPC yang sudah dikenal, diisi PhoneUIController.RefreshGreetings
        float greetTop = -PH_HEADER_H - 20f - 100f - 24f;
        TextMeshProUGUI greetLabel = PhText("Txt_GreetLabel", list.transform, "Sapa duluan · sekali per orang tiap hari", UITheme.SizeCaption, PH_TEXT_DIM, TextAlignmentOptions.TopLeft, _phFontRegular);
        PhPlace(greetLabel.rectTransform, new Vector2(0f, 1f), new Vector2(24f, greetTop), new Vector2(PH_SCREEN_W - 48f, 22f));

        GameObject greetList = CreateUIObject("List_Greet", list.transform);
        RectTransform rtGreet = (RectTransform)greetList.transform;
        rtGreet.anchorMin = new Vector2(0f, 0f);
        rtGreet.anchorMax = new Vector2(1f, 1f);
        rtGreet.offsetMin = new Vector2(24f, 12f);
        rtGreet.offsetMax = new Vector2(-24f, greetTop - 30f);
        VerticalLayoutGroup gv = greetList.AddComponent<VerticalLayoutGroup>();
        gv.spacing = 8f;
        gv.childControlWidth = gv.childControlHeight = true;
        gv.childForceExpandWidth = true;
        gv.childForceExpandHeight = false;
        phone.greetContainer = greetList.transform;
        phone.greetTemplate = PhGreetTemplate(greetList.transform);

        // --- Ruang chat ---
        GameObject room = CreateUIObject("Panel_ChatRoom", scr.transform);
        StretchFull((RectTransform)room.transform);

        const float replyAreaH = 156f;
        Image chatBg = PhRect("Img_ChatBg", room.transform, Vector2.zero, Vector2.zero, Vector2.zero, PH_CHAT_BG);
        StretchFull(chatBg.rectTransform);

        Image header = PhHeader(room.transform, "", true, phone);
        PhAvatar(header.transform, new Vector2(70f, 0f), 52f);
        phone.txtChatRoomContactName = PhText("Txt_ChatRoomContactName", header.transform, "Edelweiss Mayori", 22f, PH_TEXT, TextAlignmentOptions.TopLeft);
        PhPlace(phone.txtChatRoomContactName.rectTransform, new Vector2(0f, 1f), new Vector2(136f, -16f), new Vector2(380f, 30f));
        phone.txtChatRoomStatus = PhText("Txt_ChatRoomStatus", header.transform, "Info broker kampus", UITheme.SizeCaption, PH_TEXT_DIM, TextAlignmentOptions.TopLeft, _phFontRegular);
        PhPlace(phone.txtChatRoomStatus.rectTransform, new Vector2(0f, 1f), new Vector2(136f, -48f), new Vector2(380f, 24f));

        // Scroll pesan
        GameObject scrollGO = CreateUIObject("ScrollView_Messages", room.transform);
        RectTransform rtScroll = (RectTransform)scrollGO.transform;
        StretchFull(rtScroll);
        rtScroll.offsetMin = new Vector2(0f, replyAreaH);
        rtScroll.offsetMax = new Vector2(0f, -PH_HEADER_H);
        scrollGO.AddComponent<RectMask2D>();
        ScrollRect sr = scrollGO.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.movementType = ScrollRect.MovementType.Clamped;
        sr.scrollSensitivity = 30f;
        sr.viewport = rtScroll;

        GameObject msgs = CreateUIObject("Content", scrollGO.transform);
        RectTransform rtMsgs = (RectTransform)msgs.transform;
        rtMsgs.anchorMin = new Vector2(0f, 1f);
        rtMsgs.anchorMax = new Vector2(1f, 1f);
        rtMsgs.pivot = new Vector2(0.5f, 1f);
        rtMsgs.sizeDelta = Vector2.zero;
        VerticalLayoutGroup vlg = msgs.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(16, 16, 16, 16);
        vlg.spacing = 10f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        msgs.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        sr.content = rtMsgs;

        phone.messageScrollRect = sr;
        phone.messageContainer = msgs.transform;

        // Pertanyaan cepat (diisi runtime dari tbl_npc_preferences)
        Image replyArea = PhBand("QuickReplyArea", room.transform, false, replyAreaH, PH_BAR);
        GridLayoutGroup grid = replyArea.gameObject.AddComponent<GridLayoutGroup>();
        grid.padding = new RectOffset(18, 18, 20, 20);
        grid.cellSize = new Vector2((PH_SCREEN_W - 36f - 12f) / 2f, 52f);
        grid.spacing = new Vector2(12f, 12f);
        grid.childAlignment = TextAnchor.UpperCenter;
        phone.chatInputArea = replyArea.gameObject;
        phone.quickReplyContainer = replyArea.transform;

        Image chip = PhRect("Tpl_QuickReply", replyArea.transform, Vector2.zero, Vector2.zero, Vector2.zero, PH_GLASS);
        PhRounded(chip, 0.25f);
        chip.raycastTarget = true;
        TextMeshProUGUI chipTxt = PhText("Txt_Label", chip.transform, "Tanya soal ...", 16f, PH_TEXT, TextAlignmentOptions.Center);
        StretchFull(chipTxt.rectTransform);
        chipTxt.rectTransform.offsetMin = new Vector2(10f, 0f);
        chipTxt.rectTransform.offsetMax = new Vector2(-10f, 0f);
        chipTxt.enableAutoSizing = true;
        chipTxt.fontSizeMin = 12f;
        chipTxt.fontSizeMax = 16f;
        Button chipBtn = chip.gameObject.AddComponent<Button>();
        chipBtn.targetGraphic = chip;
        PhTint(chipBtn, false);
        chip.gameObject.SetActive(false);
        phone.quickReplyTemplate = chipBtn;

        // Template bubble
        phone.bubbleNpcPrefab = PhBubbleTemplate(templates, "Tpl_BubbleNpc", false);
        phone.bubblePlayerPrefab = PhBubbleTemplate(templates, "Tpl_BubblePlayer", true);

        room.SetActive(false);
        phone.panelChatRoom = room;
    }

    private static void BuildPhoneOuting(Transform content, PhoneUIController phone)
    {
        GameObject scr = PhScreen("Screen_OutingApp", content);
        PhHeader(scr.transform, "Akhir Pekan", false, null);

        phone.txtWeekendWarning = PhText("Txt_WeekendWarning", scr.transform, "<b>Belum akhir pekan</b>", 19f, PH_TEXT, TextAlignmentOptions.Top);
        phone.txtWeekendWarning.textWrappingMode = TextWrappingModes.Normal;
        PhPlace(phone.txtWeekendWarning.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -PH_HEADER_H - 60f), new Vector2(PH_SCREEN_W - 80f, 140f));

        // Template opsi (kontak & venue) disimpan nonaktif di container kontak
        phone.panelOutingSelectContact = PhListPanel("Panel_SelectContact", scr.transform, "Pilih teman", out Transform contacts, out _);
        phone.outingContactContainer = contacts;
        phone.outingOptionTemplate = PhOptionTemplate(contacts);

        phone.panelOutingSelectVenue = PhListPanel("Panel_SelectVenue", scr.transform, "Ajak ke mana?", out Transform venues, out TextMeshProUGUI venueTitle);
        phone.venueCardsContainer = venues;
        phone.txtVenueTitle = venueTitle;
        phone.panelOutingSelectVenue.SetActive(false);

        phone.screenOutingApp = scr;
    }

    private static void BuildPhoneSave(Transform content, PhoneUIController phone)
    {
        GameObject scr = PhScreen("Screen_SaveApp", content);
        PhHeader(scr.transform, "Simpan & Muat", false, null);

        // Scrollable container agar seluruh kartu Quick Save & Slot 1..5 punya padding lega tanpa terpotong
        GameObject scrollGO = CreateUIObject("ScrollView_SaveSlots", scr.transform);
        RectTransform rtScroll = (RectTransform)scrollGO.transform;
        StretchFull(rtScroll);
        rtScroll.offsetMin = new Vector2(0f, 40f);
        rtScroll.offsetMax = new Vector2(0f, -PH_HEADER_H);
        scrollGO.AddComponent<RectMask2D>();
        ScrollRect sr = scrollGO.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.scrollSensitivity = 28f;
        sr.movementType = ScrollRect.MovementType.Clamped;
        sr.viewport = rtScroll;

        GameObject listGO = CreateUIObject("Content", scrollGO.transform);
        RectTransform rtList = (RectTransform)listGO.transform;
        rtList.anchorMin = new Vector2(0f, 1f);
        rtList.anchorMax = new Vector2(1f, 1f);
        rtList.pivot = new Vector2(0.5f, 1f);
        rtList.offsetMin = rtList.offsetMax = Vector2.zero;
        VerticalLayoutGroup vlg = listGO.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(20, 20, 6, 12);
        vlg.spacing = 10f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        listGO.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        sr.content = rtList;

        // Quick save
        Image quick = PhRect("Card_QuickSave", listGO.transform, Vector2.zero, Vector2.zero, new Vector2(PH_SCREEN_W - 40f, 96f), PH_GLASS);
        PhRounded(quick, 0.3f);
        quick.gameObject.AddComponent<LayoutElement>().preferredHeight = 96f;
        TextMeshProUGUI qLabel = PhText("Txt_Label", quick.transform, "Simpan cepat", UITheme.SizeCaption, PH_TEXT_DIM, TextAlignmentOptions.TopLeft, _phFontRegular);
        PhPlace(qLabel.rectTransform, new Vector2(0f, 1f), new Vector2(18f, -10f), new Vector2(200f, 20f));
        phone.txtQuickSaveInfo = PhText("Txt_QuickInfo", quick.transform, "<i>Belum ada quick save.</i>", 16f, PH_TEXT, TextAlignmentOptions.TopLeft);
        PhPlace(phone.txtQuickSaveInfo.rectTransform, new Vector2(0f, 1f), new Vector2(18f, -34f), new Vector2(360f, 54f));
        phone.txtQuickSaveInfo.textWrappingMode = TextWrappingModes.Normal;
        phone.btnQuickSaveApp = PhPill(quick.transform, "Btn_QuickSave", "Simpan", new Vector2(-16f, -12f), PH_PRIMARY, PH_NAVY, 32f);
        phone.btnQuickLoadApp = PhPill(quick.transform, "Btn_QuickLoad", "Muat", new Vector2(-16f, -52f), PH_SECONDARY, PH_TEXT, 32f);
        phone.btnQuickLoadApp.gameObject.AddComponent<CanvasGroup>();
        UnityEventTools.AddPersistentListener(phone.btnQuickSaveApp.onClick, phone.OnClick_PhoneQuickSave);
        UnityEventTools.AddPersistentListener(phone.btnQuickLoadApp.onClick, phone.OnClick_PhoneQuickLoad);

        // Slot manual 1-5 (tinggi lega 86px dengan margin bawah aman)
        phone.manualSlotItems = new PhoneSaveSlotItemUI[5];
        for (int i = 0; i < 5; i++)
        {
            Image row = PhRect($"Slot_{i + 1}", listGO.transform, Vector2.zero, Vector2.zero, new Vector2(PH_SCREEN_W - 40f, 86f), PH_GLASS);
            PhRounded(row, 0.3f);
            row.gameObject.AddComponent<LayoutElement>().preferredHeight = 86f;
            PhoneSaveSlotItemUI item = row.gameObject.AddComponent<PhoneSaveSlotItemUI>();
            item.slotId = i + 1;
            item.txtSlotTitle = PhText("Txt_Title", row.transform, $"Slot {i + 1} · Kosong", 17f, PH_TEXT, TextAlignmentOptions.TopLeft);
            PhPlace(item.txtSlotTitle.rectTransform, new Vector2(0f, 1f), new Vector2(18f, -10f), new Vector2(360f, 24f));
            item.txtSlotDetails = PhText("Txt_Details", row.transform, "Belum ada cerita tersimpan.", 14f, PH_TEXT_DIM, TextAlignmentOptions.TopLeft, _phFontRegular);
            PhPlace(item.txtSlotDetails.rectTransform, new Vector2(0f, 1f), new Vector2(18f, -36f), new Vector2(360f, 20f));
            item.txtSlotDate = PhText("Txt_Date", row.transform, "", 13f, PH_TEXT_DIM, TextAlignmentOptions.TopLeft, _phFontRegular);
            PhPlace(item.txtSlotDate.rectTransform, new Vector2(0f, 1f), new Vector2(18f, -58f), new Vector2(360f, 20f));
            item.btnSave = PhPill(row.transform, "Btn_Save", "Simpan", new Vector2(-16f, -10f), PH_PRIMARY, PH_NAVY, 30f);
            item.btnLoad = PhPill(row.transform, "Btn_Load", "Muat", new Vector2(-16f, -46f), PH_SECONDARY, PH_TEXT, 30f);
            item.btnLoad.gameObject.AddComponent<CanvasGroup>();
            phone.manualSlotItems[i] = item;
        }

        phone.txtSaveAppStatus = PhText("Txt_SaveAppStatus", scr.transform, "Pilih slot untuk menyimpan atau memuat cerita.", 15f, PH_TEXT_DIM, TextAlignmentOptions.Center, _phFontRegular);
        PhPlace(phone.txtSaveAppStatus.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 8f), new Vector2(PH_SCREEN_W - 40f, 26f));

        phone.screenSaveApp = scr;
    }

    // -------------------------------------------------------------------------
    // HELPER
    // -------------------------------------------------------------------------
    private static Image PhRect(string name, Transform parent, Vector2 anchor, Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = CreateUIObject(name, parent);
        PhPlace((RectTransform)go.transform, anchor, pos, size);
        Image img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    private static void PhPlace(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    // Kolom setinggi induk, mulai dari 'left' px dengan lebar tetap
    private static void PhLeftColumn(RectTransform rt, float left, float width)
    {
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(0f, 1f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.offsetMin = new Vector2(left, 0f);
        rt.offsetMax = new Vector2(left + width, 0f);
    }

    private static void PhRounded(Image img, float roundness)
    {
        img.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = roundness;
    }

    // Pita selebar layar yang menempel di atas/bawah induk
    private static Image PhBand(string name, Transform parent, bool top, float height, Color color)
    {
        Image img = PhRect(name, parent, Vector2.zero, Vector2.zero, Vector2.zero, color);
        RectTransform rt = img.rectTransform;
        rt.anchorMin = new Vector2(0f, top ? 1f : 0f);
        rt.anchorMax = new Vector2(1f, top ? 1f : 0f);
        rt.pivot = new Vector2(0.5f, top ? 1f : 0f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(0f, height);
        return img;
    }

    private static TextMeshProUGUI PhText(string name, Transform parent, string text, float size, Color color, TextAlignmentOptions align, TMP_FontAsset font = null)
    {
        TextMeshProUGUI t = CreateText(name, parent, text, size, color);
        t.font = font != null ? font : _phFont;
        t.alignment = align;
        t.textWrappingMode = TextWrappingModes.NoWrap;
        return t;
    }

    // Tint tombol. Elemen transparan (kaca) harus MENERANG saat hover, jadi pakai colorMultiplier:
    // normal 0.4 x 2.5 = warna asli, hover 1.0 x 2.5 = alpha ~2.5x lebih terang.
    private static void PhTint(Button btn, bool translucent)
    {
        ColorBlock cb = btn.colors;
        if (translucent)
        {
            cb.normalColor = new Color(0.4f, 0.4f, 0.4f, 0.4f);
            cb.highlightedColor = new Color(1f, 1f, 1f, 1f);
            cb.pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f);
            cb.selectedColor = cb.normalColor;
            cb.disabledColor = new Color(0.4f, 0.4f, 0.4f, 0.16f);
            cb.colorMultiplier = 2.5f;
        }
        else
        {
            cb.highlightedColor = new Color(0.88f, 0.90f, 1f, 1f);
            cb.pressedColor = new Color(0.75f, 0.78f, 0.92f, 1f);
            cb.selectedColor = Color.white;
            cb.disabledColor = new Color(1f, 1f, 1f, 0.35f);
        }
        cb.fadeDuration = 0.1f;
        btn.colors = cb;
    }

    private static GameObject PhScreen(string name, Transform content)
    {
        GameObject scr = CreateUIObject(name, content);
        StretchFull((RectTransform)scr.transform);
        return scr;
    }

    private static Image PhHeader(Transform parent, string title, bool withBack, PhoneUIController phone)
    {
        Image header = PhBand("Header", parent, true, PH_HEADER_H, PH_BAR);
        if (!string.IsNullOrEmpty(title))
        {
            TextMeshProUGUI t = PhText("Txt_Title", header.transform, title, UITheme.SizeTitle, PH_TEXT, TextAlignmentOptions.MidlineLeft);
            PhLeftColumn(t.rectTransform, withBack ? 70f : 28f, 420f);
        }
        if (withBack && phone != null)
        {
            Image chev = PhRect("Btn_Back", header.transform, new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(40f, 40f), Color.white);
            chev.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ICON_CHEV_LEFT);
            chev.preserveAspect = true;
            chev.raycastTarget = true;
            Button b = chev.gameObject.AddComponent<Button>();
            b.targetGraphic = chev;
            UnityEventTools.AddPersistentListener(b.onClick, phone.OnClick_NavBack);
        }
        return header;
    }

    private static void PhStatusIcon(Transform bar, string spritePath, float x)
    {
        Image img = PhRect("Img_" + System.IO.Path.GetFileNameWithoutExtension(spritePath), bar, new Vector2(1f, 0.5f), new Vector2(x, 0f), new Vector2(24f, 24f), Color.white);
        img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(spritePath);
        img.preserveAspect = true;
    }

    private static Button PhNavButton(Transform nav, string name, string iconPath, string label)
    {
        GameObject go = CreateUIObject(name, nav);
        Image hit = go.AddComponent<Image>();
        hit.color = new Color(1f, 1f, 1f, 0f); // area klik transparan
        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = hit;

        if (iconPath != null)
        {
            Image icon = PhRect("Img_Icon", go.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(32f, 32f), PH_TEXT);
            icon.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(iconPath);
            icon.preserveAspect = true;
        }
        else
        {
            TextMeshProUGUI t = PhText("Txt_Label", go.transform, label, 18f, PH_TEXT, TextAlignmentOptions.Center);
            StretchFull(t.rectTransform);
        }
        return btn;
    }

    private static Button PhAppIcon(Transform grid, string name, string iconPath, string label)
    {
        GameObject go = CreateUIObject(name, grid);
        ((RectTransform)go.transform).sizeDelta = new Vector2(110f, 110f);

        Image tile = PhRect("Img_Tile", go.transform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(72f, 72f), PH_GLASS);
        PhRounded(tile, 0.3f);
        tile.raycastTarget = true;
        Image icon = PhRect("Img_Icon", tile.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(34f, 34f), PH_TEXT);
        icon.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(iconPath);
        icon.preserveAspect = true;

        TextMeshProUGUI t = PhText("Txt_Label", go.transform, label, UITheme.SizeCaption, PH_TEXT, TextAlignmentOptions.Center, _phFontRegular);
        PhPlace(t.rectTransform, new Vector2(0.5f, 0f), Vector2.zero, new Vector2(120f, 26f));

        // Nonaktif (Akhir Pekan di hari kerja) = ubin, ikon & label redup serempak lewat CanvasGroup
        go.AddComponent<CanvasGroup>();
        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = tile;
        PhTint(btn, false);
        return btn;
    }

    private static void PhAvatar(Transform parent, Vector2 leftPos, float size)
    {
        Image av = PhRect("Img_Avatar", parent, new Vector2(0f, 0.5f), leftPos, new Vector2(size, size), UITheme.Line);
        av.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITE_CIRCLE);
        TextMeshProUGUI initial = PhText("Txt_Initial", av.transform, "E", size * 0.4f, PH_TEXT, TextAlignmentOptions.Center);
        StretchFull(initial.rectTransform);
    }

    // Baris "Sapa duluan": avatar inisial, nama + keterangan, tombol Sapa (nonaktif disembunyikan oleh controller)
    private static GameObject PhGreetTemplate(Transform container)
    {
        Image bg = PhRect("Tpl_GreetRow", container, Vector2.zero, Vector2.zero, Vector2.zero, PH_GLASS);
        PhRounded(bg, 0.3f);
        bg.gameObject.AddComponent<LayoutElement>().preferredHeight = 68f;

        PhAvatar(bg.transform, new Vector2(14f, 0f), 40f);
        TextMeshProUGUI nameTxt = PhText("Txt_Name", bg.transform, "Nama", UITheme.SizeLabel, PH_TEXT, TextAlignmentOptions.TopLeft);
        PhPlace(nameTxt.rectTransform, new Vector2(0f, 1f), new Vector2(68f, -10f), new Vector2(300f, 26f));
        TextMeshProUGUI sub = PhText("Txt_Sub", bg.transform, "Guanxi 0", UITheme.SizeCaption, PH_TEXT_DIM, TextAlignmentOptions.TopLeft, _phFontRegular);
        PhPlace(sub.rectTransform, new Vector2(0f, 1f), new Vector2(68f, -38f), new Vector2(300f, 22f));

        Button sapa = PhPill(bg.transform, "Btn_Sapa", "Sapa", new Vector2(-14f, -17f), PH_PRIMARY, PH_NAVY);
        bg.gameObject.SetActive(false);
        return bg.gameObject;
    }

    private static Button PhPill(Transform parent, string name, string label, Vector2 topRightPos, Color bg, Color fg, float height = 34f)
    {
        Image img = PhRect(name, parent, new Vector2(1f, 1f), topRightPos, new Vector2(96f, height), bg);
        PhRounded(img, 0.25f);
        img.raycastTarget = true;
        TextMeshProUGUI t = PhText("Txt_Label", img.transform, label, 15f, fg, TextAlignmentOptions.Center);
        StretchFull(t.rectTransform);
        Button btn = img.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        PhTint(btn, bg.a < 0.5f);
        return btn;
    }

    // Panel daftar (judul + VerticalLayout) di bawah header
    private static GameObject PhListPanel(string name, Transform parent, string title, out Transform list, out TextMeshProUGUI titleText)
    {
        GameObject panel = CreateUIObject(name, parent);
        RectTransform rt = (RectTransform)panel.transform;
        StretchFull(rt);
        rt.offsetMax = new Vector2(0f, -PH_HEADER_H);

        titleText = PhText("Txt_ListTitle", panel.transform, title, 20f, PH_TEXT_DIM, TextAlignmentOptions.MidlineLeft);
        PhPlace(titleText.rectTransform, new Vector2(0f, 1f), new Vector2(24f, -14f), new Vector2(PH_SCREEN_W - 48f, 30f));

        GameObject listGO = CreateUIObject("List", panel.transform);
        RectTransform rtList = (RectTransform)listGO.transform;
        StretchFull(rtList);
        rtList.offsetMin = new Vector2(20f, 10f);
        rtList.offsetMax = new Vector2(-20f, -56f);
        VerticalLayoutGroup vlg = listGO.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 10f;
        vlg.childAlignment = TextAnchor.UpperCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        list = listGO.transform;
        return panel;
    }

    private static Button PhOptionTemplate(Transform container)
    {
        Image bg = PhRect("Tpl_Option", container, Vector2.zero, Vector2.zero, Vector2.zero, PH_GLASS);
        PhRounded(bg, 0.3f);
        bg.raycastTarget = true;
        bg.gameObject.AddComponent<LayoutElement>().preferredHeight = 78f;

        TextMeshProUGUI title = PhText("Txt_Title", bg.transform, "Judul", UITheme.SizeLabel, PH_TEXT, TextAlignmentOptions.TopLeft);
        PhPlace(title.rectTransform, new Vector2(0f, 1f), new Vector2(20f, -12f), new Vector2(460f, 28f));
        TextMeshProUGUI sub = PhText("Txt_Sub", bg.transform, "Keterangan", UITheme.SizeCaption, PH_TEXT_DIM, TextAlignmentOptions.TopLeft, _phFontRegular);
        PhPlace(sub.rectTransform, new Vector2(0f, 1f), new Vector2(20f, -44f), new Vector2(460f, 22f));

        Button btn = bg.gameObject.AddComponent<Button>();
        btn.targetGraphic = bg;
        PhTint(btn, true);
        bg.gameObject.SetActive(false);
        return btn;
    }

    // Baris bubble: HorizontalLayout rata kiri/kanan berisi bubble (sprite mockup) yang selebar teksnya
    private static GameObject PhBubbleTemplate(Transform templates, string name, bool fromPlayer)
    {
        GameObject row = CreateUIObject(name, templates);
        HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.childAlignment = fromPlayer ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;

        GameObject bubble = CreateUIObject("Bubble", row.transform);
        Image img = bubble.AddComponent<Image>();
        if (fromPlayer)
        {
            // Hindari mengalikan sprite gelap bubble_outgoing dengan warna gelap (menjadi hampir hitam).
            // Pakai UISprite putih dengan tint biru-slate terang agar kontras jelas terhadap latar #141A33.
            PhRounded(img, 0.25f);
            img.color = new Color(0.24f, 0.31f, 0.54f, 1f);
            UITheme.SetOutline(bubble, UITheme.Line, 1f);
        }
        else
        {
            img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITE_BUBBLE_INCOMING);
            img.type = Image.Type.Sliced;
            img.color = UITheme.Text;
        }
        img.raycastTarget = false;
        VerticalLayoutGroup vlg = bubble.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(18, 18, 12, 12);
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = false;
        vlg.childForceExpandHeight = false;

        TextMeshProUGUI body = PhText("Txt_Body", bubble.transform, "Pesan", 21f, fromPlayer ? PH_TEXT : PH_NAVY, TextAlignmentOptions.TopLeft, _phFontChat);
        body.textWrappingMode = TextWrappingModes.Normal;
        body.gameObject.AddComponent<LayoutElement>(); // lebar diisi PhoneUIController sesuai isi pesan
        return row;
    }
}
#endif
