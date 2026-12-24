using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Tokimemo.Simulation;

/// <summary>
/// Modal Penyusun Pesan WeChat ke Dosen Xiang Bai (Q10) untuk SO-02 (target 101) dan IZ-01.
/// Pemain memilih 4 aspek etika (waktu kirim bila malam, sapaan nin/ni, pembuka salam+identitas,
/// format teks/voice note), lalu sistem menghitung penalti lewat EtiquetteRules.
/// </summary>
public class WeChatComposerUI : MonoBehaviour
{
    private static WeChatComposerUI _instance;
    public static WeChatComposerUI Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<WeChatComposerUI>(FindObjectsInactive.Include);
                if (_instance == null)
                {
                    Canvas canvas = FindFirstObjectByType<Canvas>();
                    if (canvas != null)
                    {
                        _instance = canvas.gameObject.AddComponent<WeChatComposerUI>();
                    }
                }
            }
            return _instance;
        }
        private set => _instance = value;
    }

    private GameObject _modalRoot;
    private TextMeshProUGUI _txtHeader;
    private TextMeshProUGUI _txtPreview;
    private GameObject _rowTime;
    private GameObject _rowGreet;
    private Button _btnTimeEarly, _btnTimeLate;
    private Button _btnGreetNin, _btnGreetNi;
    private Button _btnOpenFormal, _btnOpenDirect;
    private Button _btnFormatText, _btnFormatVoice;

    private WeChatMessageChoices _choices;
    private bool _isNightBlock;
    private Action _onCancel;
    private bool _isLaoshi;
    private string _isi;
    private string _salam;
    private Action<WeChatMessageChoices> _onConfirm;

    // Segmen terpilih = isi terang + teks navy; tidak terpilih = isi garis + teks terang (token UITheme)
    private static readonly Color COL_BG = UITheme.Base;
    private static readonly Color COL_BTN_OFF = UITheme.Line;
    private static readonly Color COL_BTN_ON = UITheme.Text;

    /// <summary>
    /// Judul dan isi pesan per adegan, dikunci dengan node tujuan saat cek etika lolos
    /// (argumen kedua OPEN_WECHAT_COMPOSER). Adegan baru wajib menambah baris di sini (dijaga tes Playtest_B5).
    /// </summary>
    private static readonly System.Collections.Generic.Dictionary<int, (string header, string isi)> EventMessages =
        new System.Collections.Generic.Dictionary<int, (string header, string isi)>
    {
        { 14575, ("tanya laporan ke Laoshi", "Mohon izin bertanya, laporan praktikum dikumpulkan ke mana?") },
        { 15323, ("tanya template ke Laoshi", "Template daftar pustaka di grup sepertinya versi tahun lalu. Apakah ada yang terbaru?") },
        { 15668, ("izin tidak hadir ke Laoshi", "Mohon maaf saya tidak hadir di kelas pagi ini. Saya terlewat pengumuman hari masuk pengganti.") },
        { 15715, ("izin tidak hadir ke Laoshi", "Mohon maaf saya tidak hadir di kelas pagi ini. Saya terlewat pengumuman hari masuk pengganti.") },
        { 15811, ("balas Edelweiss", "Aku juga dengar petirnya. Kamu tidak apa-apa?") },
        { 15995, ("balas Edelweiss", "Kamu sudah belajar lebih keras dari siapa pun. Istirahat dulu, ya.") },
        { 15997, ("balas Yang Mei", "Semangat juga untuk besok.") },
        { 16081, ("balas Yang Mei", "Petirnya keras sekali. Kamu tidak apa-apa?") },
    };

    public static bool IsOpen => _instance != null && _instance._modalRoot != null && _instance._modalRoot.activeSelf;

    public static bool HasEventMessage(int passNode) => EventMessages.ContainsKey(passNode);

    void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(this);
    }

    public void Open(bool isNightBlock, bool isIzin, Action<WeChatMessageChoices> onConfirm, int npcId = 101, int passNode = 0, Action onCancel = null)
    {
        EnsureBuilt();

        _isNightBlock = isNightBlock;
        _onConfirm = onConfirm;
        _onCancel = onCancel;
        _isLaoshi = npcId == 101;
        _choices = WeChatMessageChoices.PoliteDefault;

        if (!EventMessages.TryGetValue(passNode, out var pesan))
        {
            pesan = isIzin
                ? ("izin sakit ke Laoshi", "Mohon izin tidak dapat mengikuti kelas hari ini karena sakit.")
                : ("sapa Dosen Xiang Bai", "Semoga sehat selalu, saya ingin menyapa dan melaporkan persiapan kuliah.");
        }
        _txtHeader.text = "Pesan Tongxin: " + pesan.header;
        _isi = pesan.isi;
        _salam = _isLaoshi ? "Xiang Laoshi selamat pagi/siang, saya Devano kelas IT..." : "Halo, ini Devano.";

        // Waktu kirim dan 您/你 hanya dinilai untuk Laoshi (EtiquetteRules.EvaluateWeChat)
        if (_rowTime != null) _rowTime.SetActive(isNightBlock && _isLaoshi);
        if (_rowGreet != null) _rowGreet.SetActive(_isLaoshi);

        RefreshVisuals();
        _modalRoot.SetActive(true);
        _modalRoot.transform.SetAsLastSibling();
    }

    public void Close()
    {
        if (_modalRoot != null) _modalRoot.SetActive(false);
    }

    private void RefreshVisuals()
    {
        SetPairHighlight(_btnTimeEarly, _btnTimeLate, !_choices.sendLateAtNight);
        SetPairHighlight(_btnGreetNin, _btnGreetNi, !_choices.useCasualNi);
        SetPairHighlight(_btnOpenFormal, _btnOpenDirect, !_choices.skipGreetingAndIdentity);
        SetPairHighlight(_btnFormatText, _btnFormatVoice, !_choices.useVoiceNote);

        // Pratinjau pesan berdasarkan 4 pilihan etika (03 bagian D & 06 #10)
        string waktu = _isNightBlock && _isLaoshi ? (_choices.sendLateAtNight ? "Kirim 22.30" : "Jadwalkan Besok Pagi") : "Kirim Sekarang";
        string sapaan = _choices.useCasualNi ? "你 (nǐ)" : "您 (nín)";
        string pembuka = _choices.skipGreetingAndIdentity
            ? "(Langsung ke inti tanpa salam)"
            : _salam;
        string format = _choices.useVoiceNote ? "Voice Note 0:18" : "Pesan Teks";

        _txtPreview.text = $"{waktu} · {format}\n" +
                           (_isLaoshi ? $"Sapaan: {sapaan}\n" : "") +
                           $"\"{pembuka} {_isi}\"";
    }

    private static void SetPairHighlight(Button left, Button right, bool leftSelected)
    {
        PaintSegment(left, leftSelected);
        PaintSegment(right, !leftSelected);
    }

    private static void PaintSegment(Button b, bool selected)
    {
        if (b == null || b.targetGraphic == null) return;
        b.targetGraphic.color = selected ? COL_BTN_ON : COL_BTN_OFF;
        TextMeshProUGUI t = b.GetComponentInChildren<TextMeshProUGUI>();
        if (t != null) t.color = selected ? UITheme.OnAccent : UITheme.Text;
    }

    private void EnsureBuilt()
    {
        if (_modalRoot != null) return;

        Canvas canvas = GetComponentInParent<Canvas>() ?? FindFirstObjectByType<Canvas>();
        Transform parent = canvas != null ? canvas.transform : transform;

        _modalRoot = CreateUI("Panel_WeChatComposerModal", parent);
        StretchFull(_modalRoot.GetComponent<RectTransform>());
        var dim = _modalRoot.AddComponent<Image>();
        dim.color = UITheme.Scrim;

        GameObject card = CreateUI("Card", _modalRoot.transform);
        var rtCard = card.GetComponent<RectTransform>();
        rtCard.anchorMin = rtCard.anchorMax = rtCard.pivot = new Vector2(0.5f, 0.5f);
        rtCard.sizeDelta = new Vector2(780f, 640f);
        UITheme.StyleRounded(card.AddComponent<Image>(), COL_BG, 0.3f);
        UITheme.SetOutline(card, UITheme.Line, 1f);

        var vlg = card.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(28, 28, 24, 24);
        vlg.spacing = 12f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;

        _txtHeader = CreateText("Txt_Header", card.transform, "Pesan Tongxin", UITheme.SizeTitle, UITheme.Text, true);
        _txtHeader.rectTransform.sizeDelta = new Vector2(0f, 40f);

        _rowTime = BuildOptionRow(card.transform, "Waktu kirim", "Besok pagi (sopan)", "Sekarang (22.30)",
            out _btnTimeEarly, out _btnTimeLate,
            () => { _choices.sendLateAtNight = false; RefreshVisuals(); },
            () => { _choices.sendLateAtNight = true; RefreshVisuals(); });

        _rowGreet = BuildOptionRow(card.transform, "Sapaan", "您 nín · hormat", "你 nǐ · akrab",
            out _btnGreetNin, out _btnGreetNi,
            () => { _choices.useCasualNi = false; RefreshVisuals(); },
            () => { _choices.useCasualNi = true; RefreshVisuals(); });

        BuildOptionRow(card.transform, "Pembuka", "Salam + perkenalan", "Langsung ke inti",
            out _btnOpenFormal, out _btnOpenDirect,
            () => { _choices.skipGreetingAndIdentity = false; RefreshVisuals(); },
            () => { _choices.skipGreetingAndIdentity = true; RefreshVisuals(); });

        BuildOptionRow(card.transform, "Format", "Teks", "Voice note",
            out _btnFormatText, out _btnFormatVoice,
            () => { _choices.useVoiceNote = false; RefreshVisuals(); },
            () => { _choices.useVoiceNote = true; RefreshVisuals(); });

        // Preview Box
        GameObject prevBox = CreateUI("PreviewBox", card.transform);
        prevBox.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 170f);
        UITheme.StyleRounded(prevBox.AddComponent<Image>(), UITheme.Raised, 0.35f);
        _txtPreview = CreateText("Txt_Preview", prevBox.transform, "", UITheme.SizeBody, UITheme.Text, false);
        StretchFull(_txtPreview.rectTransform, 14f);
        _txtPreview.textWrappingMode = TextWrappingModes.Normal;

        // Footer buttons
        GameObject footer = CreateUI("Footer", card.transform);
        footer.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 48f);
        var hlg = footer.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 16f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;

        Button btnCancel = CreateButton("Btn_Cancel", footer.transform, "Batal", UITheme.Line);
        btnCancel.onClick.AddListener(() => { Close(); _onCancel?.Invoke(); });

        // Kirim = satu-satunya aksen di modal (aksi yang mengunci pilihan etika)
        Button btnSend = CreateButton("Btn_Send", footer.transform, "Kirim", UITheme.Accent);
        btnSend.GetComponentInChildren<TextMeshProUGUI>().color = UITheme.OnAccent;
        btnSend.onClick.AddListener(() =>
        {
            var cb = _onConfirm;
            var chosen = _choices;
            Close();
            cb?.Invoke(chosen);
        });

        _modalRoot.SetActive(false);
    }

    private GameObject BuildOptionRow(
        Transform parent, string label, string optA, string optB,
        out Button btnA, out Button btnB, Action onA, Action onB)
    {
        GameObject row = CreateUI("Row_" + label, parent);
        row.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 48f);
        var hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing = 10f;
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;

        var lbl = CreateText("Lbl", row.transform, label, UITheme.SizeLabel, UITheme.Text, true);
        lbl.alignment = TextAlignmentOptions.MidlineLeft;

        btnA = CreateButton("OptA", row.transform, optA, COL_BTN_ON);
        btnA.onClick.AddListener(() => onA?.Invoke());

        btnB = CreateButton("OptB", row.transform, optB, COL_BTN_OFF);
        btnB.onClick.AddListener(() => onB?.Invoke());

        return row;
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
        var img = UITheme.StyleRounded(go.AddComponent<Image>(), bg, 0.35f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        var txt = CreateText("Txt", go.transform, label, UITheme.SizeBody, UITheme.Text, true);
        StretchFull(txt.rectTransform, 4f);
        txt.alignment = TextAlignmentOptions.Center;
        return btn;
    }
}
