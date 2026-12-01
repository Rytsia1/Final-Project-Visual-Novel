using System.IO;
using System.Data.SQLite;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEditor.SceneManagement;

public static class CanvasHierarchyBuilder
{
    [MenuItem("Game Debug/Attach TelemetryLogger to GAME_CORE")]
    public static void AttachTelemetryLogger()
    {
        GameObject gameCore = GameObject.Find("GAME_CORE") ?? GameObject.Find("[GAME_CORE]");
        if (gameCore == null)
        {
            var gm = Object.FindFirstObjectByType<GameManager>();
            if (gm != null) gameCore = gm.gameObject;
        }

        if (gameCore != null)
        {
            if (gameCore.GetComponent<TelemetryLogger>() == null)
            {
                gameCore.AddComponent<TelemetryLogger>();
                EditorUtility.SetDirty(gameCore);
                var scene = EditorSceneManager.GetActiveScene();
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log("<color=green>[TelemetryLogger]</color> TelemetryLogger berhasil dipasang pada " + gameCore.name);
            }
            else
            {
                Debug.Log("<color=yellow>[TelemetryLogger]</color> TelemetryLogger sudah terpasang pada " + gameCore.name);
            }
        }
    }

    [MenuItem("Game Debug/Migrate Kenzo To Devano In Databases")]
    public static void MigrateKenzoToDevano()
    {
        string[] paths = new string[]
        {
            Path.Combine(Application.streamingAssetsPath, "game_database.db"),
            Path.Combine(Application.persistentDataPath, "game_database.db")
        };

        foreach (var path in paths)
        {
            if (File.Exists(path))
            {
                try
                {
                    using (var conn = new SQLiteConnection($"Data Source={path};Version=3;"))
                    {
                        conn.Open();
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = @"
                                UPDATE tbl_player_profile SET player_name = 'Devano Baskara Pratama' WHERE player_id = 1;
                                UPDATE tbl_dialogue_nodes SET dialogue_text = REPLACE(dialogue_text, 'Kenzo Pratama', 'Devano Baskara Pratama');
                                UPDATE tbl_dialogue_nodes SET dialogue_text = REPLACE(dialogue_text, 'Kenzo', 'Devano');
                            ";
                            int affected = cmd.ExecuteNonQuery();
                            Debug.Log($"<color=green>[Migration]</color> Berhasil migrasi nama Kenzo -> Devano di: {path}. Rows affected: {affected}");
                        }
                    }
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"<color=red>[Migration Error]</color> Gagal migrasi di {path}: {ex.Message}");
                }
            }
            else
            {
                Debug.LogWarning($"<color=yellow>[Migration]</color> File tidak ditemukan: {path}");
            }
        }
    }

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, string text, float size, Color color, bool bold = false)
    {
        GameObject go = CreateUIObject(name, parent);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        if (bold) tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.MidlineLeft;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Button CreateButton(string name, Transform parent, string label, Color bgColor, float fontSize = 18f)
    {
        GameObject btnGO = CreateUIObject(name, parent);
        RectTransform rt = btnGO.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(300f, 60f);

        Image img = btnGO.AddComponent<Image>();
        img.color = bgColor;

        Button btn = btnGO.AddComponent<Button>();
        ColorBlock cb = btn.colors;
        cb.normalColor = bgColor;
        cb.highlightedColor = bgColor * 1.2f;
        cb.pressedColor = bgColor * 0.8f;
        cb.disabledColor = new Color(bgColor.r * 0.5f, bgColor.g * 0.5f, bgColor.b * 0.5f, 0.5f);
        btn.colors = cb;

        GameObject textGO = CreateUIObject("Text (TMP)", btnGO.transform);
        RectTransform rtText = textGO.GetComponent<RectTransform>();
        rtText.anchorMin = Vector2.zero;
        rtText.anchorMax = Vector2.one;
        rtText.sizeDelta = Vector2.zero;

        TextMeshProUGUI tmp = textGO.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = fontSize;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        tmp.raycastTarget = false;

        return btn;
    }

    public static GameObject CreateOrLoadBacklogItemPrefab()
    {
        string folder = "Assets/Prefabs";
        if (!AssetDatabase.IsValidFolder(folder))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        UIThemeEditor.FontSet F = UIThemeEditor.Fonts();
        UITheme.RoundedSprite = UIThemeEditor.RoundedSprite();
        string prefabPath = $"{folder}/BacklogItemPrefab.prefab";

        GameObject itemGO = new GameObject("BacklogItemPrefab", typeof(RectTransform));
        RectTransform rt = itemGO.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(1020f, 72f);

        Image img = UITheme.StyleRounded(itemGO.AddComponent<Image>(), UITheme.Raised, 0.35f);
        img.raycastTarget = false;

        VerticalLayoutGroup vlg = itemGO.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(20, 20, 12, 12);
        vlg.spacing = 4;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true; // tinggi baris mengikuti teks yang dibungkus
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        ContentSizeFitter csf = itemGO.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Speaker Name
        GameObject spkGO = new GameObject("Txt_Speaker", typeof(RectTransform));
        spkGO.transform.SetParent(itemGO.transform, false);
        TextMeshProUGUI tmpSpk = spkGO.AddComponent<TextMeshProUGUI>();
        if (F.bold != null) tmpSpk.font = F.bold;
        UITheme.Label(tmpSpk, UITheme.SizeLabel, UITheme.Accent, true);
        tmpSpk.text = "Speaker";

        // Dialogue Text
        GameObject diaGO = new GameObject("Txt_Dialogue", typeof(RectTransform));
        diaGO.transform.SetParent(itemGO.transform, false);
        TextMeshProUGUI tmpDia = diaGO.AddComponent<TextMeshProUGUI>();
        if (F.regular != null) tmpDia.font = F.regular;
        UITheme.Label(tmpDia, UITheme.SizeBody, UITheme.Text, false);
        tmpDia.text = "Teks percakapan dialog yang pernah diucapkan...";
        tmpDia.textWrappingMode = TextWrappingModes.Normal;

        BacklogItemUI itemUI = itemGO.AddComponent<BacklogItemUI>();
        itemUI.txtSpeaker = tmpSpk;
        itemUI.txtDialogue = tmpDia;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(itemGO, prefabPath);
        Object.DestroyImmediate(itemGO);
        AssetDatabase.SaveAssets();

        return prefab;
    }

    public static void BuildDialogueBacklogModal(GameObject canvasGO, DialogueUIController dialogueUI)
    {
        Transform existing = canvasGO.transform.Find("Panel_BacklogModal");
        if (existing != null)
        {
            Object.DestroyImmediate(existing.gameObject);
        }

        UIThemeEditor.FontSet F = UIThemeEditor.Fonts();
        UITheme.RoundedSprite = UIThemeEditor.RoundedSprite();

        GameObject modal = CreateUIObject("Panel_BacklogModal", canvasGO.transform);
        RectTransform rtModal = modal.GetComponent<RectTransform>();
        rtModal.anchorMin = Vector2.zero;
        rtModal.anchorMax = Vector2.one;
        rtModal.sizeDelta = Vector2.zero;

        Image imgDim = modal.AddComponent<Image>();
        imgDim.color = new Color(UITheme.Base.r, UITheme.Base.g, UITheme.Base.b, 0.86f);

        // Window Frame di tengah layar (tema UITheme)
        GameObject frame = CreateUIObject("WindowFrame", modal.transform);
        RectTransform rtFrame = frame.GetComponent<RectTransform>();
        rtFrame.anchorMin = new Vector2(0.5f, 0.5f);
        rtFrame.anchorMax = new Vector2(0.5f, 0.5f);
        rtFrame.pivot = new Vector2(0.5f, 0.5f);
        rtFrame.anchoredPosition = Vector2.zero;
        rtFrame.sizeDelta = new Vector2(1120f, 740f);

        UITheme.StyleRounded(frame.AddComponent<Image>(), UITheme.Base, 0.3f);
        UITheme.SetOutline(frame, UITheme.Line, 1f);

        VerticalLayoutGroup vlgFrame = frame.AddComponent<VerticalLayoutGroup>();
        vlgFrame.padding = new RectOffset(28, 28, 24, 24);
        vlgFrame.spacing = 12;
        vlgFrame.childAlignment = TextAnchor.UpperCenter;
        vlgFrame.childControlWidth = true;
        vlgFrame.childControlHeight = true;
        vlgFrame.childForceExpandWidth = true;
        vlgFrame.childForceExpandHeight = false;

        // Header Title
        TextMeshProUGUI txtTitle = CreateText("Txt_Title", frame.transform, "Riwayat Dialog", UITheme.SizeTitle, UITheme.Text, true);
        if (F.bold != null) txtTitle.font = F.bold;
        txtTitle.alignment = TextAlignmentOptions.Center;
        txtTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

        TextMeshProUGUI txtSub = CreateText("Txt_Subtitle", frame.transform, "Gulir untuk membaca percakapan sebelumnya, atau tekan Esc untuk kembali.", UITheme.SizeCaption, UITheme.TextDim);
        if (F.regular != null) txtSub.font = F.regular;
        txtSub.alignment = TextAlignmentOptions.Center;
        txtSub.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;

        // Scroll View Container (flexibleHeight = 1 agar tidak pernah menabrak tombol tutup)
        GameObject scrollObj = CreateUIObject("ScrollView_Backlog", frame.transform);
        LayoutElement leScroll = scrollObj.AddComponent<LayoutElement>();
        leScroll.flexibleHeight = 1f;
        leScroll.minHeight = 200f;

        ScrollRect sr = scrollObj.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.scrollSensitivity = 32f;
        sr.movementType = ScrollRect.MovementType.Clamped;

        GameObject viewport = CreateUIObject("Viewport", scrollObj.transform);
        RectTransform rtVp = viewport.GetComponent<RectTransform>();
        rtVp.anchorMin = Vector2.zero;
        rtVp.anchorMax = Vector2.one;
        rtVp.offsetMin = Vector2.zero;
        rtVp.offsetMax = new Vector2(-14f, 0f);
        viewport.AddComponent<RectMask2D>();
        sr.viewport = rtVp;

        GameObject content = CreateUIObject("Content", viewport.transform);
        RectTransform rtContent = content.GetComponent<RectTransform>();
        rtContent.anchorMin = new Vector2(0f, 1f);
        rtContent.anchorMax = new Vector2(1f, 1f);
        rtContent.pivot = new Vector2(0.5f, 1f);
        rtContent.offsetMin = rtContent.offsetMax = Vector2.zero;
        sr.content = rtContent;

        VerticalLayoutGroup vlgContent = content.AddComponent<VerticalLayoutGroup>();
        vlgContent.padding = new RectOffset(4, 4, 4, 8);
        vlgContent.spacing = 10;
        vlgContent.childAlignment = TextAnchor.UpperCenter;
        vlgContent.childControlWidth = true;
        vlgContent.childControlHeight = true;
        vlgContent.childForceExpandWidth = true;
        vlgContent.childForceExpandHeight = false;

        ContentSizeFitter csfContent = content.AddComponent<ContentSizeFitter>();
        csfContent.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        // Scrollbar vertikal tipis
        GameObject sbGO = CreateUIObject("Scrollbar_Backlog", scrollObj.transform);
        RectTransform rtSb = (RectTransform)sbGO.transform;
        rtSb.anchorMin = new Vector2(1f, 0f);
        rtSb.anchorMax = new Vector2(1f, 1f);
        rtSb.pivot = new Vector2(1f, 0.5f);
        rtSb.sizeDelta = new Vector2(6f, 0f);
        rtSb.anchoredPosition = Vector2.zero;
        UITheme.StyleRounded(sbGO.AddComponent<Image>(), new Color(UITheme.Line.r, UITheme.Line.g, UITheme.Line.b, 0.35f), 2f);
        GameObject slideArea = CreateUIObject("Sliding Area", sbGO.transform);
        RectTransform rtSlide = (RectTransform)slideArea.transform;
        rtSlide.anchorMin = Vector2.zero; rtSlide.anchorMax = Vector2.one; rtSlide.offsetMin = rtSlide.offsetMax = Vector2.zero;
        GameObject handleGO = CreateUIObject("Handle", slideArea.transform);
        RectTransform rtHandle = (RectTransform)handleGO.transform;
        rtHandle.anchorMin = Vector2.zero; rtHandle.anchorMax = Vector2.one; rtHandle.offsetMin = rtHandle.offsetMax = Vector2.zero;
        Image handleImg = UITheme.StyleRounded(handleGO.AddComponent<Image>(), UITheme.TextDim, 2f);
        Scrollbar sb = sbGO.AddComponent<Scrollbar>();
        sb.direction = Scrollbar.Direction.BottomToTop;
        sb.handleRect = rtHandle;
        sb.targetGraphic = handleImg;
        sr.verticalScrollbar = sb;
        sr.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
        sr.verticalScrollbarSpacing = 6f;

        TextMeshProUGUI txtEmpty = CreateText("Txt_EmptyBacklog", content.transform, "Belum ada riwayat dialog tersimpan.", UITheme.SizeBody, UITheme.TextDim);
        if (F.regular != null) txtEmpty.font = F.regular;
        txtEmpty.alignment = TextAlignmentOptions.Center;
        txtEmpty.gameObject.SetActive(false);

        // Baris tombol tutup terpusat di bagian bawah
        GameObject footer = CreateUIObject("Footer", frame.transform);
        HorizontalLayoutGroup hlgFoot = footer.AddComponent<HorizontalLayoutGroup>();
        hlgFoot.childAlignment = TextAnchor.MiddleCenter;
        hlgFoot.childControlWidth = false;
        hlgFoot.childControlHeight = false;
        hlgFoot.childForceExpandWidth = false;
        footer.AddComponent<LayoutElement>().preferredHeight = 50f;

        Button btnClose = CreateThemedButton("Btn_CloseBacklog", footer.transform, "Kembali ke Dialog (Esc)", F, 280f, 46f, false);

        // DialogueBacklogUI component
        DialogueBacklogUI backlogUI = modal.AddComponent<DialogueBacklogUI>();
        backlogUI.panelBacklogRoot = modal;
        backlogUI.scrollRect = sr;
        backlogUI.backlogContentContainer = content.transform;
        backlogUI.backlogItemPrefab = CreateOrLoadBacklogItemPrefab();
        backlogUI.btnClose = btnClose;
        backlogUI.txtEmptyBacklog = txtEmpty;

        modal.SetActive(false);
    }

    private static Button CreateThemedButton(string name, Transform parent, string label, UIThemeEditor.FontSet F, float width, float height, bool primary)
    {
        GameObject btnGO = CreateUIObject(name, parent);
        ((RectTransform)btnGO.transform).sizeDelta = new Vector2(width, height);
        Image img = UITheme.StyleRounded(btnGO.AddComponent<Image>(), primary ? UITheme.Text : UITheme.Line, 0.35f);
        img.raycastTarget = true;

        Button btn = btnGO.AddComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock cb = btn.colors;
        cb.normalColor = Color.white;
        cb.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
        cb.pressedColor = new Color(0.88f, 0.88f, 0.88f, 1f);
        cb.selectedColor = cb.highlightedColor;
        btn.colors = cb;

        GameObject textGO = CreateUIObject("Text (TMP)", btnGO.transform);
        RectTransform rtText = textGO.GetComponent<RectTransform>();
        rtText.anchorMin = Vector2.zero;
        rtText.anchorMax = Vector2.one;
        rtText.offsetMin = rtText.offsetMax = Vector2.zero;

        TextMeshProUGUI tmp = textGO.AddComponent<TextMeshProUGUI>();
        if (F.bold != null) tmp.font = F.bold;
        UITheme.Label(tmp, UITheme.SizeBody, primary ? UITheme.OnAccent : UITheme.Text, true);
        tmp.text = label;
        tmp.alignment = TextAlignmentOptions.Center;
        return btn;
    }

    [MenuItem("Game Debug/Build Social Status Window UI")]
    public static void BuildSocialStatusWindowUIMenu()
    {
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[SocialUI Setup] Canvas tidak ditemukan!");
            return;
        }

        HUDController hud = canvas.GetComponent<HUDController>();
        BuildSocialStatusWindowUI(canvas.gameObject, hud, hud != null ? hud.btnOpenSocialWindow : null);

        var scene = EditorSceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("<color=green>[SocialUI Setup]</color> Berhasil menyusun hierarki Social Status Window UI dan mengaitkannya ke scene!");
    }

    public static void BuildSocialStatusWindowUI(GameObject canvasGO, HUDController hud, Button btnOpenSocial = null)
    {
        // 1. Bersihkan elemen jendela lama jika ada
        Transform existingWindow = canvasGO.transform.Find("Panel_SocialStatusWindow");
        if (existingWindow != null) Object.DestroyImmediate(existingWindow.gameObject);

        UIThemeEditor.FontSet F = UIThemeEditor.Fonts();
        UITheme.RoundedSprite = UIThemeEditor.RoundedSprite();

        // 2. Siapkan Prefab Kartu NPC (selalu perbarui sesuai UITheme)
        GameObject cardPrefab = CreateOrLoadNPCRelationCardPrefab();

        // 3. Buat Panel_SocialStatusWindow (Set Inactive di awal, urutan paling depan di atas HUD)
        GameObject panelSocial = CreateUIObject("Panel_SocialStatusWindow", canvasGO.transform);
        RectTransform rtSocial = panelSocial.GetComponent<RectTransform>();
        rtSocial.anchorMin = Vector2.zero;
        rtSocial.anchorMax = Vector2.one;
        rtSocial.sizeDelta = Vector2.zero;

        // Background Dim gelap penuh
        GameObject bgDim = CreateUIObject("BackgroundDim", panelSocial.transform);
        RectTransform rtDim = bgDim.GetComponent<RectTransform>();
        rtDim.anchorMin = Vector2.zero;
        rtDim.anchorMax = Vector2.one;
        rtDim.sizeDelta = Vector2.zero;
        Image imgDim = bgDim.AddComponent<Image>();
        imgDim.color = new Color(UITheme.Base.r, UITheme.Base.g, UITheme.Base.b, 0.86f);

        // Window Frame (Container Popup di tengah, tema UITheme)
        GameObject windowFrame = CreateUIObject("WindowFrame", panelSocial.transform);
        RectTransform rtFrame = windowFrame.GetComponent<RectTransform>();
        rtFrame.anchorMin = new Vector2(0.5f, 0.5f);
        rtFrame.anchorMax = new Vector2(0.5f, 0.5f);
        rtFrame.pivot = new Vector2(0.5f, 0.5f);
        rtFrame.anchoredPosition = Vector2.zero;
        rtFrame.sizeDelta = new Vector2(1180f, 650f);

        UITheme.StyleRounded(windowFrame.AddComponent<Image>(), UITheme.Base, 0.3f);
        UITheme.SetOutline(windowFrame, UITheme.Line, 1f);

        VerticalLayoutGroup vlgFrame = windowFrame.AddComponent<VerticalLayoutGroup>();
        vlgFrame.padding = new RectOffset(28, 28, 24, 24);
        vlgFrame.spacing = 10;
        vlgFrame.childAlignment = TextAnchor.UpperCenter;
        vlgFrame.childControlWidth = true;
        vlgFrame.childControlHeight = true;
        vlgFrame.childForceExpandWidth = true;
        vlgFrame.childForceExpandHeight = false;

        // Header Title
        TextMeshProUGUI txtTitle = CreateText("Txt_Title", windowFrame.transform, "Status Relasi", UITheme.SizeTitle, UITheme.Text, true);
        if (F.bold != null) txtTitle.font = F.bold;
        txtTitle.alignment = TextAlignmentOptions.Center;
        txtTitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 36f;

        TextMeshProUGUI txtSubtitle = CreateText("Txt_Subtitle", windowFrame.transform, "Pantau tingkat Guanxi, kedekatan, dan kondisi hubungan dengan teman kampus.", UITheme.SizeCaption, UITheme.TextDim);
        if (F.regular != null) txtSubtitle.font = F.regular;
        txtSubtitle.alignment = TextAlignmentOptions.Center;
        txtSubtitle.gameObject.AddComponent<LayoutElement>().preferredHeight = 24f;

        TextMeshProUGUI txtRumor = CreateText("Txt_RumorLevel", windowFrame.transform, "Level Rumor Kampus: Level 0 · Aman", UITheme.SizeBody, UITheme.Text, true);
        if (F.bold != null) txtRumor.font = F.bold;
        txtRumor.alignment = TextAlignmentOptions.Center;
        txtRumor.gameObject.AddComponent<LayoutElement>().preferredHeight = 26f;

        // Cards Container
        GameObject cardsContainer = CreateUIObject("CardsContainer", windowFrame.transform);
        LayoutElement leCards = cardsContainer.AddComponent<LayoutElement>();
        leCards.flexibleHeight = 1f;
        leCards.minHeight = 420f;

        HorizontalLayoutGroup hlgCards = cardsContainer.AddComponent<HorizontalLayoutGroup>();
        hlgCards.padding = new RectOffset(8, 8, 8, 8);
        hlgCards.spacing = 18;
        hlgCards.childAlignment = TextAnchor.MiddleCenter;
        hlgCards.childControlWidth = false;
        hlgCards.childControlHeight = false;
        hlgCards.childForceExpandWidth = false;
        hlgCards.childForceExpandHeight = false;

        // Footer tombol tutup terpusat
        GameObject footer = CreateUIObject("Footer", windowFrame.transform);
        HorizontalLayoutGroup hlgFoot = footer.AddComponent<HorizontalLayoutGroup>();
        hlgFoot.childAlignment = TextAnchor.MiddleCenter;
        hlgFoot.childControlWidth = false;
        hlgFoot.childControlHeight = false;
        footer.AddComponent<LayoutElement>().preferredHeight = 50f;

        Button btnClose = CreateThemedButton("Btn_CloseWindow", footer.transform, "Tutup (Esc)", F, 220f, 46f, false);

        // Pasang Script SocialStatusWindowUI pada panel
        SocialStatusWindowUI socialUI = panelSocial.AddComponent<SocialStatusWindowUI>();
        socialUI.panelRoot = panelSocial;
        socialUI.cardsContainer = cardsContainer.transform;
        socialUI.npcCardPrefab = cardPrefab;
        socialUI.btnClose = btnClose;
        socialUI.txtRumorLevelHeader = txtRumor;

        UnityEditor.Events.UnityEventTools.AddPersistentListener(btnClose.onClick, socialUI.CloseWindow);

        // 4. Hubungkan tombol Btn_OpenSocial (di HUD baru ada di Panel_TopStats; cari di seluruh canvas)
        if (btnOpenSocial == null)
        {
            foreach (Button b in canvasGO.GetComponentsInChildren<Button>(true))
            {
                if (b.name == "Btn_OpenSocial") { btnOpenSocial = b; break; }
            }
        }

        if (btnOpenSocial != null)
        {
            if (hud != null)
            {
                hud.btnOpenSocialWindow = btnOpenSocial;
                EditorUtility.SetDirty(hud);
            }
        }

        // Pastikan berada di depan panel HUD dan nonaktif di awal
        panelSocial.transform.SetAsLastSibling();
        panelSocial.SetActive(false);

        EditorUtility.SetDirty(panelSocial);
        EditorUtility.SetDirty(socialUI);
    }

    public static GameObject CreateOrLoadNPCRelationCardPrefab()
    {
        string folder = "Assets/Prefabs";
        if (!AssetDatabase.IsValidFolder(folder))
        {
            AssetDatabase.CreateFolder("Assets", "Prefabs");
        }

        UIThemeEditor.FontSet F = UIThemeEditor.Fonts();
        UITheme.RoundedSprite = UIThemeEditor.RoundedSprite();
        Sprite circleSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Textures/UI_Phone/circle_64.png");
        string prefabPath = $"{folder}/NPCRelationCard_Prefab.prefab";

        // Buat GameObject Card (tema UITheme)
        GameObject cardGO = new GameObject("NPCRelationCard_Prefab", typeof(RectTransform));
        RectTransform rtCard = cardGO.GetComponent<RectTransform>();
        rtCard.sizeDelta = new Vector2(262f, 416f);

        UITheme.StyleRounded(cardGO.AddComponent<Image>(), UITheme.Raised, 0.3f);
        UITheme.SetOutline(cardGO, UITheme.Line, 1f);

        NPCRelationCardUI cardUI = cardGO.AddComponent<NPCRelationCardUI>();

        VerticalLayoutGroup vlgCard = cardGO.AddComponent<VerticalLayoutGroup>();
        vlgCard.padding = new RectOffset(18, 18, 18, 18);
        vlgCard.spacing = 10;
        vlgCard.childAlignment = TextAnchor.UpperCenter;
        vlgCard.childControlWidth = true;
        vlgCard.childControlHeight = true;
        vlgCard.childForceExpandWidth = true;
        vlgCard.childForceExpandHeight = false;

        // 1. Portrait Container (Avatar lingkaran bermask + badge hati afeksi)
        GameObject portCont = CreateUIObject("PortraitContainer", cardGO.transform);
        LayoutElement lePort = portCont.AddComponent<LayoutElement>();
        lePort.preferredHeight = 100f;

        GameObject portraitGO = CreateUIObject("Img_Portrait", portCont.transform);
        RectTransform rtPortrait = portraitGO.GetComponent<RectTransform>();
        rtPortrait.anchorMin = new Vector2(0.5f, 0.5f);
        rtPortrait.anchorMax = new Vector2(0.5f, 0.5f);
        rtPortrait.pivot = new Vector2(0.5f, 0.5f);
        rtPortrait.anchoredPosition = Vector2.zero;
        rtPortrait.sizeDelta = new Vector2(92f, 92f);
        Image imgPort = portraitGO.AddComponent<Image>();
        if (circleSprite != null) imgPort.sprite = circleSprite;
        else UITheme.StyleRounded(imgPort, UITheme.Line, 0.1f);
        imgPort.color = UITheme.Line;
        Mask mask = portraitGO.AddComponent<Mask>();
        mask.showMaskGraphic = true;

        // Foto karakter di dalam lingkaran (diaktifkan saat sprite tersedia, mis. Yang Mei)
        GameObject photoGO = CreateUIObject("Img_PortraitPhoto", portraitGO.transform);
        RectTransform rtPhoto = (RectTransform)photoGO.transform;
        rtPhoto.anchorMin = new Vector2(0.5f, 1f);
        rtPhoto.anchorMax = new Vector2(0.5f, 1f);
        rtPhoto.pivot = new Vector2(0.5f, 1f);
        rtPhoto.anchoredPosition = new Vector2(0f, -4f);
        rtPhoto.sizeDelta = new Vector2(180f, 320f);
        Image imgPhoto = photoGO.AddComponent<Image>();
        imgPhoto.preserveAspect = true;
        imgPhoto.raycastTarget = false;
        photoGO.SetActive(false);

        // Inisial nama bersih saat belum ada foto potret
        TextMeshProUGUI txtInitial = CreateText("Txt_Initial", portraitGO.transform, "XB", 30f, UITheme.Text, true);
        if (F.bold != null) txtInitial.font = F.bold;
        txtInitial.alignment = TextAlignmentOptions.Center;
        RectTransform rtInit = txtInitial.rectTransform;
        rtInit.anchorMin = Vector2.zero; rtInit.anchorMax = Vector2.one; rtInit.offsetMin = rtInit.offsetMax = Vector2.zero;

        // Ikon Afeksi (badge lingkaran di pojok kanan atas avatar)
        GameObject affIconGO = CreateUIObject("Img_AffectionIcon", portCont.transform);
        RectTransform rtAff = affIconGO.GetComponent<RectTransform>();
        rtAff.anchorMin = new Vector2(0.5f, 0.5f);
        rtAff.anchorMax = new Vector2(0.5f, 0.5f);
        rtAff.pivot = new Vector2(0.5f, 0.5f);
        rtAff.anchoredPosition = new Vector2(36f, 34f);
        rtAff.sizeDelta = new Vector2(30f, 30f);
        Image imgAff = affIconGO.AddComponent<Image>();
        if (circleSprite != null) imgAff.sprite = circleSprite;
        else UITheme.StyleRounded(imgAff, UITheme.Accent, 0.2f);
        imgAff.color = UITheme.Accent;

        TextMeshProUGUI txtHeart = CreateText("Txt_Heart", affIconGO.transform, "♥", 17f, UITheme.Base, true);
        txtHeart.alignment = TextAlignmentOptions.Center;
        RectTransform rtTxtHeart = txtHeart.GetComponent<RectTransform>();
        rtTxtHeart.anchorMin = Vector2.zero;
        rtTxtHeart.anchorMax = Vector2.one;
        rtTxtHeart.offsetMin = rtTxtHeart.offsetMax = Vector2.zero;

        // 2. Info Nama, Role & Label Afeksi (tipografi terbaca & wrap normal)
        TextMeshProUGUI txtName = CreateText("Txt_NpcName", cardGO.transform, "Nama Karakter", UITheme.SizeLabel, UITheme.Text, true);
        if (F.bold != null) txtName.font = F.bold;
        txtName.alignment = TextAlignmentOptions.Center;
        txtName.textWrappingMode = TextWrappingModes.Normal;
        LayoutElement leName = txtName.gameObject.AddComponent<LayoutElement>();
        leName.minHeight = 48f;

        TextMeshProUGUI txtRole = CreateText("Txt_NpcRole", cardGO.transform, "Mahasiswa Lokal", UITheme.SizeCaption, UITheme.TextDim);
        if (F.regular != null) txtRole.font = F.regular;
        txtRole.alignment = TextAlignmentOptions.Center;
        txtRole.textWrappingMode = TextWrappingModes.Normal;
        LayoutElement leRole = txtRole.gameObject.AddComponent<LayoutElement>();
        leRole.minHeight = 40f;

        TextMeshProUGUI txtAffLabel = CreateText("Txt_AffectionLabel", cardGO.transform, "Netral / Kenal", UITheme.SizeCaption, UITheme.Text, true);
        if (F.bold != null) txtAffLabel.font = F.bold;
        txtAffLabel.alignment = TextAlignmentOptions.Center;
        LayoutElement leAff = txtAffLabel.gameObject.AddComponent<LayoutElement>();
        leAff.preferredHeight = 22f;

        // 3. Guanxi Slider Bar (UITheme)
        Slider sliderGuanxi = CreateSlider("Slider_Guanxi", cardGO.transform, UITheme.Accent);
        LayoutElement leSlider = sliderGuanxi.gameObject.AddComponent<LayoutElement>();
        leSlider.preferredHeight = 10f;
        leSlider.minHeight = 10f;

        TextMeshProUGUI txtGuanxiVal = CreateText("Txt_GuanxiValue", cardGO.transform, "20 / 100", UITheme.SizeCaption, UITheme.Text, true);
        if (F.bold != null) txtGuanxiVal.font = F.bold;
        txtGuanxiVal.alignment = TextAlignmentOptions.Center;
        LayoutElement leGval = txtGuanxiVal.gameObject.AddComponent<LayoutElement>();
        leGval.preferredHeight = 22f;

        // 4. Panel Peringatan Loneliness (tanpa emoji tofu)
        GameObject panelBakudan = CreateUIObject("Panel_BakudanWarning", cardGO.transform);
        LayoutElement leBakudan = panelBakudan.AddComponent<LayoutElement>();
        leBakudan.preferredHeight = 36f;

        UITheme.StyleRounded(panelBakudan.AddComponent<Image>(), new Color(UITheme.Danger.r, UITheme.Danger.g, UITheme.Danger.b, 0.16f), 0.35f);
        UITheme.SetOutline(panelBakudan, UITheme.Danger, 1f);

        HorizontalLayoutGroup hlgBakudan = panelBakudan.AddComponent<HorizontalLayoutGroup>();
        hlgBakudan.padding = new RectOffset(10, 10, 6, 6);
        hlgBakudan.spacing = 8;
        hlgBakudan.childAlignment = TextAnchor.MiddleCenter;
        hlgBakudan.childControlWidth = false;
        hlgBakudan.childControlHeight = false;

        GameObject bakudanIconGO = CreateUIObject("Img_BakudanIcon", panelBakudan.transform);
        ((RectTransform)bakudanIconGO.transform).sizeDelta = new Vector2(10f, 10f);
        Image imgBakIcon = bakudanIconGO.AddComponent<Image>();
        if (circleSprite != null) imgBakIcon.sprite = circleSprite;
        imgBakIcon.color = UITheme.Danger;

        TextMeshProUGUI txtBakudanStatus = CreateText("Txt_BakudanStatus", panelBakudan.transform, "Waspada (50/100)", UITheme.SizeCaption, UITheme.Danger, true);
        if (F.bold != null) txtBakudanStatus.font = F.bold;
        txtBakudanStatus.alignment = TextAlignmentOptions.MidlineLeft;
        ((RectTransform)txtBakudanStatus.transform).sizeDelta = new Vector2(170f, 24f);

        // Sambungkan komponen ke NPCRelationCardUI
        cardUI.imgPortrait = imgPort;
        cardUI.imgPortraitPhoto = imgPhoto;
        cardUI.txtInitial = txtInitial;
        cardUI.txtNpcName = txtName;
        cardUI.txtNpcRole = txtRole;
        cardUI.sliderGuanxi = sliderGuanxi;
        cardUI.txtGuanxiValue = txtGuanxiVal;
        cardUI.imgAffectionIcon = imgAff;
        cardUI.txtAffectionLabel = txtAffLabel;
        cardUI.panelBakudanWarning = panelBakudan;
        cardUI.imgBakudanIcon = imgBakIcon;
        cardUI.txtBakudanStatus = txtBakudanStatus;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(cardGO, prefabPath);
        Object.DestroyImmediate(cardGO);
        AssetDatabase.SaveAssets();

        return prefab;
    }

    private static Slider CreateSlider(string name, Transform parent, Color fillColor)
    {
        GameObject sliderGO = CreateUIObject(name, parent);
        RectTransform rtSlider = sliderGO.GetComponent<RectTransform>();
        rtSlider.sizeDelta = new Vector2(180f, 14f);

        Slider slider = sliderGO.AddComponent<Slider>();
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;

        // Background
        GameObject bgGO = CreateUIObject("Background", sliderGO.transform);
        RectTransform rtBg = bgGO.GetComponent<RectTransform>();
        rtBg.anchorMin = Vector2.zero;
        rtBg.anchorMax = Vector2.one;
        rtBg.sizeDelta = Vector2.zero;
        UITheme.StyleRounded(bgGO.AddComponent<Image>(), UITheme.Line, 2f).raycastTarget = false;

        // Fill Area
        GameObject fillArea = CreateUIObject("Fill Area", sliderGO.transform);
        RectTransform rtFillArea = fillArea.GetComponent<RectTransform>();
        rtFillArea.anchorMin = Vector2.zero;
        rtFillArea.anchorMax = Vector2.one;
        rtFillArea.sizeDelta = Vector2.zero;

        // Fill
        GameObject fillGO = CreateUIObject("Fill", fillArea.transform);
        RectTransform rtFill = fillGO.GetComponent<RectTransform>();
        rtFill.anchorMin = Vector2.zero;
        rtFill.anchorMax = Vector2.one;
        rtFill.sizeDelta = Vector2.zero;
        Image imgFill = UITheme.StyleRounded(fillGO.AddComponent<Image>(), fillColor, 2f);
        imgFill.raycastTarget = false;

        slider.fillRect = rtFill;
        slider.targetGraphic = imgFill;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0;
        slider.maxValue = 100;
        slider.value = 50;

        return slider;
    }
}
