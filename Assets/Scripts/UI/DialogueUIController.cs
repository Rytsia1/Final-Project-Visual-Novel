using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DialogueUIController : MonoBehaviour
{
    private static DialogueUIController _instance;
    public static DialogueUIController Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<DialogueUIController>(FindObjectsInactive.Include);
            }
            return _instance;
        }
        private set => _instance = value;
    }

    [Header("Panel Utama")]
    public GameObject dialoguePanel; // Panel_DialogueBox
    public Button btnDialogueBoxClick; // Area klik seluruh kotak dialog untuk advance/finish
    public Button btnBack; // Tombol Back di pojok kiri atas

    [Header("Komponen Teks")]
    public TextMeshProUGUI txtSpeakerName;
    public TextMeshProUGUI txtDialogueContent;
    public GameObject nextIndicator; // Chevron >>> indicator

    [Header("Visual Karakter / Portrait")]
    public Image imgCharacter; // Display karakter visual novel

    [Header("Container Opsi")]
    public Transform optionsContainer;
    public GameObject optionButtonPrefab;
    [Tooltip("Peredup adegan saat pilihan tampil (sibling sebelum Panel_DialogueBox).")]
    public GameObject choiceScrim;

    [Header("Reader Control Suite Buttons")]
    public Button btnBacklog;
    public Button btnAuto;
    public Button btnSkip;
    public Button btnConfig;

    [Header("Typewriter & Speed Settings")]
    [Tooltip("Waktu jeda per karakter (detik)")]
    public float textSpeed = 0.03f;
    [Tooltip("Waktu jeda sebelum otomatis lanjut di Auto Mode (detik)")]
    public float autoWaitDelay = 1.8f;
    [Tooltip("Waktu jeda antar baris di Skip Mode (detik)")]
    public float skipStepDelay = 0.12f;

    [Header("Runtime State")]
    public bool isTyping { get; private set; } = false;
    public bool isAutoMode { get; private set; } = false;
    public bool isSkipMode { get; private set; } = false;
    public bool isWaitingForChoice { get; private set; } = false;

    private List<GameObject> activeOptionButtons = new List<GameObject>();
    private Coroutine _typewriterCoroutine;
    private Coroutine _advanceWaitCoroutine;
    private string _currentFullText = "";
    private Action activeCloseCallback = null;

    private static readonly System.Text.RegularExpressions.Regex ChoiceTagPattern =
        new System.Text.RegularExpressions.Regex(@"^\s*\[[^\]]*\]\s*");

    // Naskah memakai *miring* ala Markdown; TMP hanya mengenal <i>
    public static string MarkdownKeTmp(string s) =>
        string.IsNullOrEmpty(s) ? "" : System.Text.RegularExpressions.Regex.Replace(s, @"\*([^*]+)\*", "<i>$1</i>");

    private float _baseOptionSpacing = -1f;


    void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(gameObject);
    }

    void Start()
    {
        BindControlBarButtons();
        textSpeed = PlayerPrefs.GetFloat("Config_TextSpeed", textSpeed); // slider di Pengaturan

        // Teks panjang mengecil agar tetap di dalam kotak; teks biasa tetap memakai ukuran dari scene
        if (txtDialogueContent != null)
        {
            txtDialogueContent.fontSizeMax = txtDialogueContent.fontSize;
            txtDialogueContent.fontSizeMin = 24f;
            txtDialogueContent.enableAutoSizing = true;
        }

        EnsureCharacterImage();
        if (imgCharacter != null)
        {
            imgCharacter.preserveAspect = true;
            imgCharacter.gameObject.SetActive(false);
        }

        if (btnDialogueBoxClick != null)
        {
            btnDialogueBoxClick.onClick.RemoveAllListeners();
            btnDialogueBoxClick.onClick.AddListener(OnDialogueBoxClicked);
        }

        if (btnBack != null)
        {
            btnBack.onClick.RemoveAllListeners();
            btnBack.onClick.AddListener(CloseDialoguePanel);
        }

        CloseDialoguePanel();
    }

    void Update()
    {
        if (dialoguePanel == null || !dialoguePanel.activeSelf) return;

        // Jika panel backlog sedang terbuka, abaikan input dialog biasa
        if (DialogueBacklogUI.Instance != null && DialogueBacklogUI.Instance.IsOpen) return;

        // Penyusun pesan menutupi pilihan: tombol angka dan spasi tidak boleh memilih di belakangnya
        if (WeChatComposerUI.IsOpen) return;

        // 1. Deteksi scroll wheel up untuk membuka Backlog
        if (IsMouseScrollUp())
        {
            if (DialogueBacklogUI.Instance != null)
            {
                DialogueBacklogUI.Instance.OpenBacklog();
            }
        }

        // 2. Tombol angka 1–9 memilih opsi yang sedang tampil
        if (isWaitingForChoice)
        {
            int pressed = GetPressedNumberKey();
            if (pressed > 0 && pressed <= activeOptionButtons.Count)
            {
                Button opt = activeOptionButtons[pressed - 1] != null ? activeOptionButtons[pressed - 1].GetComponent<Button>() : null;
                if (opt != null && opt.interactable) opt.onClick.Invoke();
            }
            return;
        }

        // 3. Deteksi Space / Enter untuk advance / reveal dialog
        if (IsAdvanceKeyPressed())
        {
            OnDialogueBoxClicked();
        }
    }

    // 1..9 dari baris angka atau numpad; 0 = tidak ada
    private int GetPressedNumberKey()
    {
        for (int n = 1; n <= 9; n++)
        {
#if ENABLE_INPUT_SYSTEM
            var kb = Keyboard.current;
            if (kb != null && (kb[Key.Digit1 + (n - 1)].wasPressedThisFrame || kb[Key.Numpad1 + (n - 1)].wasPressedThisFrame)) return n;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.Alpha1 + (n - 1)) || Input.GetKeyDown(KeyCode.Keypad1 + (n - 1))) return n;
#endif
        }
        return 0;
    }

    private bool IsMouseScrollUp()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null && Mouse.current.scroll.ReadValue().y > 0.1f) return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.mouseScrollDelta.y > 0.1f) return true;
#endif
        return false;
    }

    private bool IsAdvanceKeyPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame) return true;
        }
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) return true;
#endif
        return false;
    }

    private void BindControlBarButtons()
    {
        if (btnBacklog != null)
        {
            btnBacklog.onClick.RemoveAllListeners();
            btnBacklog.onClick.AddListener(() =>
            {
                if (DialogueBacklogUI.Instance != null)
                    DialogueBacklogUI.Instance.OpenBacklog();
            });
        }

        if (btnAuto != null)
        {
            btnAuto.onClick.RemoveAllListeners();
            btnAuto.onClick.AddListener(ToggleAutoMode);
        }

        if (btnSkip != null)
        {
            btnSkip.onClick.RemoveAllListeners();
            btnSkip.onClick.AddListener(ToggleSkipMode);
        }

        if (btnConfig != null)
        {
            btnConfig.onClick.RemoveAllListeners();
            btnConfig.onClick.AddListener(() =>
            {
                // Opsional: Buka modal konfigurasi jika tersedia
                Debug.Log("<color=cyan>[Reader Control]</color> Tombol Config ditekan.");
            });
        }

        UpdateControlBarVisuals();
    }

    // =========================================================
    // RENDER & TYPEWRITER DIALOGUE
    // =========================================================
    public void DisplayDialogue(string speaker, string content, string characterSpritePath = null, bool preserveTextIfEmpty = false)
    {
        content = MarkdownKeTmp(content);
        if (dialoguePanel != null) dialoguePanel.SetActive(true);

        // HUD dan kotak dialog tidak tampil bersamaan; HUD kembali saat panel dialog ditutup (CloseDialoguePanel)
        if (HUDController.Instance != null)
        {
            HUDController.Instance.SetHUDVisible(false);
        }

        // Node pemegang pilihan tanpa teks: pertahankan pertanyaan & nameplate terakhir agar kotak dialog tidak kosong
        if (preserveTextIfEmpty && string.IsNullOrEmpty(content))
        {
            if (!string.IsNullOrEmpty(characterSpritePath))
            {
                UpdateCharacterSprite(characterSpritePath, speaker);
            }
            if (nextIndicator != null) nextIndicator.SetActive(false);
            ClearOptions();
            isWaitingForChoice = false;
            if (_typewriterCoroutine != null) { StopCoroutine(_typewriterCoroutine); _typewriterCoroutine = null; }
            if (_advanceWaitCoroutine != null) { StopCoroutine(_advanceWaitCoroutine); _advanceWaitCoroutine = null; }
            isTyping = false;
            return;
        }

        if (txtSpeakerName != null)
        {
            txtSpeakerName.text = speaker;
            SetNameplateVisible(!string.IsNullOrEmpty(speaker));
        }
        if (txtDialogueContent != null) txtDialogueContent.gameObject.SetActive(true);
        if (nextIndicator != null) nextIndicator.SetActive(false);

        // Update visual karakter/portrait
        UpdateCharacterSprite(characterSpritePath, speaker);

        // Catat ke DialogueBacklogManager
        if (DialogueBacklogManager.Instance != null && !string.IsNullOrEmpty(content))
        {
            DialogueBacklogManager.Instance.AddEntry(speaker, content);
        }

        ClearOptions();
        isWaitingForChoice = false;
        _currentFullText = content ?? "";

        if (_typewriterCoroutine != null) StopCoroutine(_typewriterCoroutine);
        if (_advanceWaitCoroutine != null) StopCoroutine(_advanceWaitCoroutine);

        if (isSkipMode || textSpeed <= 0f)
        {
            // Mode Skip: tampilkan kalimat penuh secara instan
            if (txtDialogueContent != null)
            {
                txtDialogueContent.text = _currentFullText;
                txtDialogueContent.maxVisibleCharacters = int.MaxValue;
            }
            isTyping = false;
            HandleTypingFinished();
        }
        else
        {
            _typewriterCoroutine = StartCoroutine(TypewriterRoutine(_currentFullText));
        }
    }

    // Narasi (speaker kosong) tidak menampilkan badge nama. Badge = parent teks nama, kecuali parent itu
    // juga membungkus teks dialog (layout lama: nama langsung di panel) — maka hanya teks nama yang disembunyikan.
    private void SetNameplateVisible(bool visible)
    {
        Transform badge = txtSpeakerName.transform.parent;
        bool hasOwnBadge = badge != null && txtDialogueContent != null && !txtDialogueContent.transform.IsChildOf(badge);
        (hasOwnBadge ? badge.gameObject : txtSpeakerName.gameObject).SetActive(visible);
    }

    private RectTransform _characterStage;

    public Image EnsureCharacterImage()
    {
        if (imgCharacter != null && _characterStage != null) return imgCharacter;

        Canvas canvas = GetComponentInParent<Canvas>() ?? FindFirstObjectByType<Canvas>();
        Transform canvasRoot = canvas != null ? canvas.transform : (transform.parent != null ? transform.parent : transform);

        // Container bermask mulai dari tepi bawah Panel_DialogueBox (y = 32) agar kaki/bawah sprite tidak pernah tembus
        Transform stageT = canvasRoot != null ? canvasRoot.Find("CharacterStage") : null;
        if (stageT == null)
        {
            GameObject stageGO = new GameObject("CharacterStage", typeof(RectTransform));
            if (canvasRoot != null) stageGO.transform.SetParent(canvasRoot, false);
            _characterStage = (RectTransform)stageGO.transform;
            _characterStage.anchorMin = Vector2.zero;
            _characterStage.anchorMax = Vector2.one;
            _characterStage.offsetMin = new Vector2(0f, 32f);
            _characterStage.offsetMax = Vector2.zero;
            stageGO.AddComponent<RectMask2D>();
            PlaceBehind(_characterStage, transform);
        }
        else
        {
            _characterStage = (RectTransform)stageT;
        }

        Transform existingChar = _characterStage.Find("Img_Character") ?? (canvasRoot != null ? canvasRoot.Find("Img_Character") : null);
        GameObject go = existingChar != null ? existingChar.gameObject : null;
        if (go == null)
        {
            go = new GameObject("Img_Character", typeof(RectTransform));
            go.transform.SetParent(_characterStage, false);

            Image img = go.AddComponent<Image>();
            img.preserveAspect = true;
            img.raycastTarget = false;
            img.color = Color.white;
            imgCharacter = img;
            Debug.Log("<color=green>[DialogueUIController]</color> Img_Character berhasil diinisialisasi di dalam CharacterStage bermask.");
        }
        else
        {
            if (go.transform.parent != _characterStage)
            {
                go.transform.SetParent(_characterStage, false);
            }
            imgCharacter = go.GetComponent<Image>();
            if (imgCharacter == null) imgCharacter = go.AddComponent<Image>();
            imgCharacter.preserveAspect = true;
            imgCharacter.raycastTarget = false;
        }

        return imgCharacter;
    }

    private void ApplyCharacterFraming(Sprite sp)
    {
        if (imgCharacter == null || sp == null) return;
        RectTransform rt = imgCharacter.rectTransform;
        float ratio = sp.rect.height / Mathf.Max(1f, sp.rect.width);

        // Sprite full-body tinggi (rasio >= 1.6, mis. 9:16 karakter utama & NPC minor):
        // anchor dari atas dengan margin proporsional tinggi badan (Xiang Bai 182 cm, Li Haoran 178 cm,
        // Yang Mei 168 cm, Edelweiss 152 cm) dan bagian bawah terpotong rapi oleh RectMask2D CharacterStage.
        if (ratio >= 1.6f)
        {
            string sName = sp.name ?? "";
            float targetH = 1360f;
            float topOffset = -28f;

            if (sName.IndexOf("Xiang Bai", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                targetH = 1400f;
                topOffset = -22f;
            }
            else if (sName.IndexOf("Li Haoran", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                targetH = 1380f;
                topOffset = -26f;
            }
            else if (sName.IndexOf("Edelweiss", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                targetH = 1280f;
                topOffset = -56f;
            }

            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, topOffset);
            rt.sizeDelta = new Vector2(targetH / ratio, targetH);
        }
        else
        {
            float targetH = 880f;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(targetH / ratio, targetH);
        }
    }

    public void UpdateCharacterSprite(string spritePath, string speaker = "")
    {
        EnsureCharacterImage();
        if (imgCharacter == null) return;

        imgCharacter.preserveAspect = true;

        // Monolog pemain (Devano) atau narator tidak menampilkan portrait karakter di tengah
        if (!string.IsNullOrEmpty(speaker) && (speaker.Equals("Devano", StringComparison.OrdinalIgnoreCase) || speaker.Equals("Narator", StringComparison.OrdinalIgnoreCase)))
        {
            imgCharacter.gameObject.SetActive(false);
            return;
        }

        Sprite sp = null;
        if (!string.IsNullOrEmpty(spritePath))
        {
            sp = LoadCharacterSprite(spritePath);
        }

        // Fallback otomatis berdasarkan nama pembicara bila character_sprite_path kosong
        if (sp == null && !string.IsNullOrEmpty(speaker))
        {
            if (speaker.IndexOf("Yang Mei", StringComparison.OrdinalIgnoreCase) >= 0)
                sp = LoadCharacterSprite("Assets/Character/Yang Mei/Yang Mei.png");
            else if (speaker.IndexOf("Edelweiss", StringComparison.OrdinalIgnoreCase) >= 0)
                sp = LoadCharacterSprite("Assets/Character/Edelweiss/Edelweiss.png");
            else if (speaker.IndexOf("Xiang Bai", StringComparison.OrdinalIgnoreCase) >= 0)
                sp = LoadCharacterSprite("Assets/Character/Xiang Bai/Xiang Bai.png");
            else if (speaker.IndexOf("Li Haoran", StringComparison.OrdinalIgnoreCase) >= 0)
                sp = LoadCharacterSprite("Assets/Character/Li Haoran/Li Haoran.png");
            else if (speaker.IndexOf("Āyí", StringComparison.OrdinalIgnoreCase) >= 0 || speaker.Equals("Ayi", StringComparison.OrdinalIgnoreCase))
                sp = LoadCharacterSprite("Assets/Character/Minor/Ayi_Dorm.png");
            else if (speaker.IndexOf("Bibi Kantin", StringComparison.OrdinalIgnoreCase) >= 0)
                sp = LoadCharacterSprite("Assets/Character/Minor/Bibi_Kantin.png");
            else if (speaker.IndexOf("Petugas Medis", StringComparison.OrdinalIgnoreCase) >= 0)
                sp = LoadCharacterSprite("Assets/Character/Minor/Petugas_Medis.png");
        }

        if (sp != null)
        {
            imgCharacter.sprite = sp;
            imgCharacter.color = Color.white;
            ApplyCharacterFraming(sp);
            imgCharacter.gameObject.SetActive(true);

            // Letakkan CharacterStage di depan background tapi di belakang scrim & kotak dialog
            if (_characterStage != null)
            {
                Transform anchor = (choiceScrim != null && choiceScrim.activeSelf) ? choiceScrim.transform : transform;
                PlaceBehind(_characterStage, anchor);
            }
        }
        else
        {
            imgCharacter.gameObject.SetActive(false);
        }
    }

    /// <summary>
    /// Helper loader sprite fleksibel:
    /// Mendukung path Assets/ via AssetDatabase di Editor, path relatif Resources,
    /// dan fallback cerdas nama karakter.
    /// </summary>
    public static Sprite LoadCharacterSprite(string path)
    {
        if (string.IsNullOrEmpty(path)) return null;

        Sprite sp = null;

#if UNITY_EDITOR
        if (path.StartsWith("Assets/"))
        {
            sp = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp != null) return sp;
        }
        else
        {
            string fullAssetPath = "Assets/" + path;
            if (!fullAssetPath.EndsWith(".png") && !fullAssetPath.EndsWith(".jpg"))
            {
                if (System.IO.File.Exists(fullAssetPath + ".png")) fullAssetPath += ".png";
                else if (System.IO.File.Exists(fullAssetPath + ".jpg")) fullAssetPath += ".jpg";
            }
            sp = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(fullAssetPath);
            if (sp != null) return sp;
        }
#endif

        string resPath = path;
        if (resPath.StartsWith("Assets/Resources/"))
            resPath = resPath.Substring("Assets/Resources/".Length);
        else if (resPath.StartsWith("Assets/"))
            resPath = resPath.Substring("Assets/".Length);

        if (resPath.EndsWith(".png") || resPath.EndsWith(".jpg"))
            resPath = resPath.Substring(0, resPath.LastIndexOf('.'));

        sp = Resources.Load<Sprite>(resPath);
        if (sp != null) return sp;

        if (path.Contains("Yang Mei"))
        {
            sp = Resources.Load<Sprite>("Character/Yang Mei/Yang Mei");
#if UNITY_EDITOR
            if (sp == null)
                sp = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Character/Yang Mei/Yang Mei.png");
#endif
        }
        else if (path.Contains("chara_girl_sprite"))
        {
            sp = Resources.Load<Sprite>("Textures/chara_girl_sprite");
#if UNITY_EDITOR
            if (sp == null)
                sp = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Textures/chara_girl_sprite.png");
#endif
        }
        else if (path.Contains("Edelweiss"))
        {
            sp = Resources.Load<Sprite>("Character/Edelweiss/Edelweiss");
#if UNITY_EDITOR
            if (sp == null)
                sp = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Character/Edelweiss/Edelweiss.png");
#endif
        }
        else if (path.Contains("Xiang Bai"))
        {
            sp = Resources.Load<Sprite>("Character/Xiang Bai/Xiang Bai");
#if UNITY_EDITOR
            if (sp == null)
                sp = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Character/Xiang Bai/Xiang Bai.png");
#endif
        }
        else if (path.Contains("Li Haoran"))
        {
            sp = Resources.Load<Sprite>("Character/Li Haoran/Li Haoran");
#if UNITY_EDITOR
            if (sp == null)
                sp = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Character/Li Haoran/Li Haoran.png");
#endif
        }
        else if (path.Contains("Ayi_Dorm"))
        {
            sp = Resources.Load<Sprite>("Character/Minor/Ayi_Dorm");
#if UNITY_EDITOR
            if (sp == null)
                sp = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Character/Minor/Ayi_Dorm.png");
#endif
        }
        else if (path.Contains("Bibi_Kantin"))
        {
            sp = Resources.Load<Sprite>("Character/Minor/Bibi_Kantin");
#if UNITY_EDITOR
            if (sp == null)
                sp = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Character/Minor/Bibi_Kantin.png");
#endif
        }
        else if (path.Contains("Petugas_Medis"))
        {
            sp = Resources.Load<Sprite>("Character/Minor/Petugas_Medis");
#if UNITY_EDITOR
            if (sp == null)
                sp = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Character/Minor/Petugas_Medis.png");
#endif
        }

        if (sp == null)
        {
            string diskPath = path;
            if (!System.IO.Path.IsPathRooted(diskPath))
            {
                if (!diskPath.StartsWith("Assets/")) diskPath = "Assets/" + diskPath;
                if (!diskPath.EndsWith(".png") && !diskPath.EndsWith(".jpg"))
                {
                    if (System.IO.File.Exists(diskPath + ".png")) diskPath += ".png";
                    else if (System.IO.File.Exists(diskPath + ".jpg")) diskPath += ".jpg";
                }
            }
            if (System.IO.File.Exists(diskPath))
            {
                try
                {
                    byte[] bytes = System.IO.File.ReadAllBytes(diskPath);
                    Texture2D tex = new Texture2D(2, 2);
                    if (tex.LoadImage(bytes))
                    {
                        sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0f), 100f);
                    }
                }
                catch {}
            }
        }

        return sp;
    }

    private IEnumerator TypewriterRoutine(string fullText)
    {
        isTyping = true;

        if (txtDialogueContent != null)
        {
            txtDialogueContent.text = fullText;
            txtDialogueContent.maxVisibleCharacters = 0;
            txtDialogueContent.ForceMeshUpdate();

            int totalCharacters = txtDialogueContent.textInfo.characterCount;

            for (int i = 0; i <= totalCharacters; i++)
            {
                if (isSkipMode)
                {
                    txtDialogueContent.maxVisibleCharacters = int.MaxValue;
                    break;
                }

                txtDialogueContent.maxVisibleCharacters = i;
                yield return new WaitForSeconds(textSpeed);
            }

            txtDialogueContent.maxVisibleCharacters = int.MaxValue;
        }

        isTyping = false;
        _typewriterCoroutine = null;
        HandleTypingFinished();
    }

    private void HandleTypingFinished()
    {
        if (_advanceWaitCoroutine != null) StopCoroutine(_advanceWaitCoroutine);
        if (nextIndicator != null && !isWaitingForChoice) nextIndicator.SetActive(true);

        if (isSkipMode)
        {
            if (isWaitingForChoice)
            {
                // Berhenti otomatis saat tiba di pilihan percabangan
                SetSkipMode(false);
            }
            else if (gameObject.activeInHierarchy)
            {
                _advanceWaitCoroutine = StartCoroutine(RoutineSkipAdvance());
            }
        }
        else if (isAutoMode)
        {
            if (!isWaitingForChoice && gameObject.activeInHierarchy)
            {
                _advanceWaitCoroutine = StartCoroutine(RoutineAutoAdvance());
            }
        }
    }

    private IEnumerator RoutineAutoAdvance()
    {
        yield return new WaitForSeconds(autoWaitDelay);

        if (isAutoMode && !isWaitingForChoice && !isTyping)
        {
            AdvanceDialogue();
        }
    }

    private IEnumerator RoutineSkipAdvance()
    {
        yield return new WaitForSeconds(skipStepDelay);

        if (isSkipMode && !isWaitingForChoice)
        {
            AdvanceDialogue();
        }
    }

    // =========================================================
    // LOGIKA KLIK KOTAK DIALOG (CLICK TO ADVANCE / FINISH)
    // =========================================================
    public void OnDialogueBoxClicked()
    {
        // 1. Klik saat teks sedang mengetik -> langsung tampilkan kalimat penuh (instant reveal)
        if (isTyping)
        {
            if (_typewriterCoroutine != null)
            {
                StopCoroutine(_typewriterCoroutine);
                _typewriterCoroutine = null;
            }

            if (txtDialogueContent != null)
            {
                txtDialogueContent.maxVisibleCharacters = int.MaxValue;
            }

            isTyping = false;
            HandleTypingFinished();
            return;
        }

        // 2. Klik saat kalimat sudah penuh -> lanjut ke dialog berikutnya (jika bukan pilihan)
        if (!isWaitingForChoice)
        {
            AdvanceDialogue();
        }
    }

    public void AdvanceDialogue()
    {
        if (_advanceWaitCoroutine != null)
        {
            StopCoroutine(_advanceWaitCoroutine);
            _advanceWaitCoroutine = null;
        }

        if (activeCloseCallback != null)
        {
            OnCloseButtonClicked();
        }
        else if (activeOptionButtons.Count == 1 && !isWaitingForChoice)
        {
            // Jika hanya ada 1 tombol penutup/lanjut, klik tombol tersebut
            Button btn = activeOptionButtons[0].GetComponent<Button>();
            if (btn != null && btn.interactable)
            {
                btn.onClick.Invoke();
            }
        }
        else if (activeOptionButtons.Count == 0)
        {
            CloseDialoguePanel();
        }
    }

    // =========================================================
    // MODUS AUTO & SKIP
    // =========================================================
    public void ToggleAutoMode()
    {
        SetAutoMode(!isAutoMode);
    }

    public void SetAutoMode(bool active)
    {
        isAutoMode = active;
        if (isAutoMode && isSkipMode)
        {
            isSkipMode = false;
        }

        UpdateControlBarVisuals();

        if (isAutoMode && !isTyping && !isWaitingForChoice && gameObject.activeInHierarchy)
        {
            if (_advanceWaitCoroutine != null) StopCoroutine(_advanceWaitCoroutine);
            _advanceWaitCoroutine = StartCoroutine(RoutineAutoAdvance());
        }
    }

    public void ToggleSkipMode()
    {
        SetSkipMode(!isSkipMode);
    }

    public void SetSkipMode(bool active)
    {
        isSkipMode = active;
        if (isSkipMode && isAutoMode)
        {
            isAutoMode = false;
        }

        UpdateControlBarVisuals();

        if (isSkipMode)
        {
            // Jika sedang mengetik, langsung selesaikan
            if (isTyping)
            {
                if (_typewriterCoroutine != null) StopCoroutine(_typewriterCoroutine);
                if (txtDialogueContent != null) txtDialogueContent.maxVisibleCharacters = int.MaxValue;
                isTyping = false;
            }

            if (!isWaitingForChoice && gameObject.activeInHierarchy)
            {
                if (_advanceWaitCoroutine != null) StopCoroutine(_advanceWaitCoroutine);
                _advanceWaitCoroutine = StartCoroutine(RoutineSkipAdvance());
            }
        }
    }

    // Mode yang sedang menyala ditandai warna aksen (tombol kontrol berupa teks tanpa latar)
    private void UpdateControlBarVisuals()
    {
        SetControlActive(btnAuto, isAutoMode);
        SetControlActive(btnSkip, isSkipMode);
    }

    private static void SetControlActive(Button btn, bool active)
    {
        if (btn == null) return;
        TextMeshProUGUI tmp = btn.GetComponentInChildren<TextMeshProUGUI>();
        if (tmp == null) return;
        tmp.color = active ? UITheme.Accent : UITheme.TextDim;
        tmp.fontStyle = active ? FontStyles.Bold : FontStyles.Normal;
    }

    // =========================================================
    // MANAJEMEN TOMBOL OPSI
    // =========================================================
    public void ClearOptions()
    {
        if (txtDialogueContent != null) txtDialogueContent.gameObject.SetActive(true);
        if (nextIndicator != null) nextIndicator.SetActive(false);

        foreach (var btn in activeOptionButtons)
        {
            if (btn != null)
            {
                btn.SetActive(false);
#if UNITY_EDITOR
                if (!Application.isPlaying)
                    DestroyImmediate(btn);
                else
                    Destroy(btn);
#else
                Destroy(btn);
#endif
            }
        }
        activeOptionButtons.Clear();
        isWaitingForChoice = false;
        if (choiceScrim != null) choiceScrim.SetActive(false);
    }

    /// <summary>lockLabel terisi = opsi terkunci: tampil redup dengan syaratnya dan tidak bisa dipilih.</summary>
    public void CreateOptionButton(int optionId, string optionText, string lockLabel = null)
    {
        if (optionButtonPrefab == null || optionsContainer == null) return;

        isWaitingForChoice = true; // Menandai adanya pilihan respon aktif
        // Baris terakhir (pertanyaannya) tetap terbaca di kotak dialog; pilihan tampil di atas kotak.
        if (nextIndicator != null) nextIndicator.SetActive(false);
        ShowChoiceScrim();

        // Jika skip mode aktif saat tiba di pilihan, hentikan skip mode
        if (isSkipMode)
        {
            SetSkipMode(false);
        }

        GameObject newBtn = Instantiate(optionButtonPrefab, optionsContainer);
        activeOptionButtons.Add(newBtn);

        // Label "[Ramah] ..." di awal opsi menjadi label nada di kanan tombol, bukan bagian teks
        string raw = optionText ?? "";
        System.Text.RegularExpressions.Match tag = ChoiceTagPattern.Match(raw);
        string label = ChoiceTagPattern.Replace(raw, "");
        string tone = tag.Success ? tag.Value.Trim().Trim('[', ']') : null;
        // Opsi yang seluruhnya berupa label ("[Beristirahat di Klinik]") tetap tampil sebagai teks, tanpa nada
        if (string.IsNullOrWhiteSpace(label))
        {
            label = raw.Trim().Trim('[', ']');
            tone = null;
        }
        if (lockLabel != null) tone = "Terkunci · " + lockLabel;
        SetOptionContent(newBtn, label, tone);

        FitOptionButtons();

        Button btnComp = newBtn.GetComponent<Button>();
        if (lockLabel != null)
        {
            if (btnComp != null) btnComp.interactable = false;
            DialogueOptionButtonUI lockedUi = newBtn.GetComponent<DialogueOptionButtonUI>();
            if (lockedUi != null && lockedUi.txtOption != null) lockedUi.txtOption.color = UITheme.TextDim;
            return;
        }
        if (btnComp != null)
        {
            btnComp.onClick.AddListener(() =>
            {
                isWaitingForChoice = false;
                DialogueManager.Instance.SelectOption(optionId);
            });
        }
    }

    // Nomor tombol = urutan opsi (dipakai juga input keyboard 1–9 di Update)
    private void SetOptionContent(GameObject btn, string text, string tone)
    {
        DialogueOptionButtonUI ui = btn.GetComponent<DialogueOptionButtonUI>();
        if (ui != null)
        {
            ui.Setup(activeOptionButtons.IndexOf(btn) + 1, text, tone);
            return;
        }
        TextMeshProUGUI t = btn.GetComponentInChildren<TextMeshProUGUI>();
        if (t != null) t.text = text;
    }

    private void ShowChoiceScrim()
    {
        if (choiceScrim == null || choiceScrim.activeSelf) return;
        // Tepat di belakang kotak dialog, di depan sprite karakter
        if (dialoguePanel != null) PlaceBehind(choiceScrim.transform, dialoguePanel.transform);
        choiceScrim.SetActive(true);
    }

    /// <summary>Pindahkan 'item' tepat sebelum 'anchor' di induk yang sama (SetSiblingIndex(anchorIdx)
    /// saja menaruhnya SESUDAH anchor bila item awalnya berada di depan anchor).</summary>
    public static void PlaceBehind(Transform item, Transform anchor)
    {
        if (item.parent != anchor.parent) return;
        int target = anchor.GetSiblingIndex();
        if (item.GetSiblingIndex() < target) target--;
        item.SetSiblingIndex(target);
    }

    // OptionsContainer punya tinggi tetap (muat 3 opsi). Untuk 4+ opsi, rapatkan jarak & pendekkan tombol,
    // dan biarkan teks mengecil otomatis agar tidak keluar dari tombol (opsi Mandarin panjang).
    private void FitOptionButtons()
    {
        RectTransform container = optionsContainer as RectTransform;
        int n = activeOptionButtons.Count;
        if (container == null || n == 0) return;

        VerticalLayoutGroup vlg = optionsContainer.GetComponent<VerticalLayoutGroup>();
        if (vlg != null)
        {
            if (_baseOptionSpacing < 0f) _baseOptionSpacing = vlg.spacing;
            vlg.spacing = n >= 4 ? Mathf.Min(_baseOptionSpacing, 8f) : _baseOptionSpacing;
        }
        float spacing = vlg != null ? vlg.spacing : 0f;
        float maxHeight = (container.rect.height - spacing * (n - 1)) / n;

        foreach (GameObject btn in activeOptionButtons)
        {
            RectTransform rt = (RectTransform)btn.transform;
            if (rt.sizeDelta.y > maxHeight) rt.sizeDelta = new Vector2(rt.sizeDelta.x, maxHeight);

            DialogueOptionButtonUI ui = btn.GetComponent<DialogueOptionButtonUI>();
            TextMeshProUGUI txt = ui != null && ui.txtOption != null ? ui.txtOption : btn.GetComponentInChildren<TextMeshProUGUI>();
            if (txt != null && !txt.enableAutoSizing)
            {
                txt.fontSizeMax = txt.fontSize;
                txt.fontSizeMin = Mathf.Min(15f, txt.fontSize);
                txt.enableAutoSizing = true;
            }
        }
    }

    public void ShowCloseButton(Action onCloseAction = null)
    {
        ClearOptions();
        activeCloseCallback = onCloseAction;
        isWaitingForChoice = false;

        // Kotak dialog sendiri sudah bisa diklik (+ indikator >>> / Space / Enter) untuk lanjut,
        // jadi tombol [ Lanjut ] hanya dibuat sebagai fallback bila area klik tidak terpasang.
        // Tombol itu menumpuk di tengah teks karena optionsContainer berada di atas kotak dialog.
        if (btnDialogueBoxClick == null && optionButtonPrefab != null && optionsContainer != null)
        {
            GameObject closeBtn = Instantiate(optionButtonPrefab, optionsContainer);
            activeOptionButtons.Add(closeBtn);
            SetOptionContent(closeBtn, onCloseAction != null ? "Lanjut" : "Selesai", null);

            Button btnComp = closeBtn.GetComponent<Button>();
            if (btnComp != null)
            {
                btnComp.onClick.AddListener(OnCloseButtonClicked);
            }
        }

        // Jika auto atau skip mode aktif, proses trigger
        if (isSkipMode && gameObject.activeInHierarchy)
        {
            if (_advanceWaitCoroutine != null) StopCoroutine(_advanceWaitCoroutine);
            _advanceWaitCoroutine = StartCoroutine(RoutineSkipAdvance());
        }
        else if (isAutoMode && !isTyping && gameObject.activeInHierarchy)
        {
            if (_advanceWaitCoroutine != null) StopCoroutine(_advanceWaitCoroutine);
            _advanceWaitCoroutine = StartCoroutine(RoutineAutoAdvance());
        }
    }

    private void OnCloseButtonClicked()
    {
        Action callback = activeCloseCallback;
        activeCloseCallback = null;
        ClearOptions();

        if (callback != null)
        {
            callback.Invoke();
        }
        else
        {
            CloseDialoguePanel();
        }
    }

    /// <summary>Mengaktifkan lagi pilihan yang masih tampil setelah penyusun pesan dibatalkan.</summary>
    public void ResumeChoice() => isWaitingForChoice = activeOptionButtons.Count > 0;

    public void CreateCustomActionButton(string buttonText, UnityEngine.Events.UnityAction onClickAction)
    {
        ClearOptions();
        activeCloseCallback = null;
        isWaitingForChoice = true;

        if (isSkipMode)
        {
            SetSkipMode(false);
        }

        if (optionButtonPrefab == null || optionsContainer == null) return;

        GameObject actionBtn = Instantiate(optionButtonPrefab, optionsContainer);
        activeOptionButtons.Add(actionBtn);
        ShowChoiceScrim();
        SetOptionContent(actionBtn, buttonText, null);

        Button btnComp = actionBtn.GetComponent<Button>();
        if (btnComp != null)
        {
            btnComp.onClick.AddListener(() =>
            {
                isWaitingForChoice = false;
                onClickAction?.Invoke();
            });
        }
    }

    public void CloseDialoguePanel()
    {
        if (_typewriterCoroutine != null)
        {
            StopCoroutine(_typewriterCoroutine);
            _typewriterCoroutine = null;
        }
        if (_advanceWaitCoroutine != null)
        {
            StopCoroutine(_advanceWaitCoroutine);
            _advanceWaitCoroutine = null;
        }

        isTyping = false;
        isWaitingForChoice = false;
        SetAutoMode(false);
        SetSkipMode(false);

        if (dialoguePanel != null) dialoguePanel.SetActive(false);
        if (imgCharacter != null) imgCharacter.gameObject.SetActive(false);
        ClearOptions();
        activeCloseCallback = null;

        if (DialogueManager.Instance != null && DialogueManager.Instance.isDialogueActive)
        {
            DialogueManager.Instance.EndDialogue();
        }

        // Kembalikan HUD setelah dialog, kecuali selama prolog (GameManager.OnPrologueCompleted yang membukanya)
        bool isPrologue = PlayerPrefs.GetInt("IsNewGamePrologue", 0) == 1 ||
                          (FlagManager.Instance != null && FlagManager.Instance.GetFlag("prologue_completed", 0) == 0);
        bool anotherDialogueStarted = dialoguePanel != null && dialoguePanel.activeSelf;
        if (!isPrologue && !anotherDialogueStarted && HUDController.Instance != null)
        {
            if (GameManager.Instance != null) GameManager.Instance.SetBedroomBackground();
            HUDController.Instance.SetHUDVisible(true);
        }
    }
}
