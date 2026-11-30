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
    private Button _btnTimeEarly, _btnTimeLate;
    private Button _btnGreetNin, _btnGreetNi;
    private Button _btnOpenFormal, _btnOpenDirect;
    private Button _btnFormatText, _btnFormatVoice;

    private WeChatMessageChoices _choices;
    private bool _isNightBlock;
    private bool _isIzin;
    private Action<WeChatMessageChoices> _onConfirm;

    private static readonly Color COL_BG = new Color(0.08f, 0.10f, 0.18f, 0.96f);
    private static readonly Color COL_BTN_OFF = new Color(0.18f, 0.22f, 0.34f, 1f);
    private static readonly Color COL_BTN_ON = new Color(0.24f, 0.58f, 0.45f, 1f);

    void Awake()
    {
        if (_instance == null) _instance = this;
        else if (_instance != this) Destroy(this);
    }

    public void Open(bool isNightBlock, bool isIzin, Action<WeChatMessageChoices> onConfirm)
    {
        EnsureBuilt();

        _isNightBlock = isNightBlock;
        _isIzin = isIzin;
        _onConfirm = onConfirm;
        _choices = WeChatMessageChoices.PoliteDefault;

        _txtHeader.text = isIzin
            ? "PENYUSUN PESAN WECHAT — IZIN SAKIT KE LAOSHI (IZ-01)"
            : "PENYUSUN PESAN WECHAT — SAPA DOSEN XIANG BAI (SO-02)";

        if (_rowTime != null) _rowTime.SetActive(isNightBlock);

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

        // Pratinjau pesan singkat bertanda [TODO-NARASI] (03 bagian D & 06 #10)
        string waktu = _isNightBlock ? (_choices.sendLateAtNight ? "[Kirim 22.30]" : "[Jadwalkan Besok Pagi]") : "[Kirim Sekarang]";
        string sapaan = _choices.useCasualNi ? "你 (nǐ)" : "您 (nín)";
        string pembuka = _choices.skipGreetingAndIdentity
            ? "(Langsung ke inti tanpa salam)"
            : "Xiang Laoshi selamat pagi/siang, saya Devano kelas IT...";
        string isi = _isIzin
            ? "Mohon izin tidak dapat mengikuti kelas hari ini karena sakit."
            : "Semoga sehat selalu, saya ingin menyapa dan melaporkan persiapan kuliah.";
        string format = _choices.useVoiceNote ? "[Voice Note 0:18]" : "[Pesan Teks]";

        _txtPreview.text = $"[TODO-NARASI] {waktu} {format}\n" +
                           $"Sapaan: {sapaan}\n" +
                           $"\"{pembuka} {isi}\"";
    }

    private static void SetPairHighlight(Button left, Button right, bool leftSelected)
    {
        if (left != null && left.targetGraphic != null)
            left.targetGraphic.color = leftSelected ? COL_BTN_ON : COL_BTN_OFF;
        if (right != null && right.targetGraphic != null)
            right.targetGraphic.color = leftSelected ? COL_BTN_OFF : COL_BTN_ON;
    }

    private void EnsureBuilt()
    {
        if (_modalRoot != null) return;

        Canvas canvas = GetComponentInParent<Canvas>() ?? FindFirstObjectByType<Canvas>();
        Transform parent = canvas != null ? canvas.transform : transform;

        _modalRoot = CreateUI("Panel_WeChatComposerModal", parent);
        StretchFull(_modalRoot.GetComponent<RectTransform>());
        var dim = _modalRoot.AddComponent<Image>();
        dim.color = new Color(0.02f, 0.03f, 0.06f, 0.78f);

        GameObject card = CreateUI("Card", _modalRoot.transform);
        var rtCard = card.GetComponent<RectTransform>();
        rtCard.anchorMin = rtCard.anchorMax = rtCard.pivot = new Vector2(0.5f, 0.5f);
        rtCard.sizeDelta = new Vector2(780f, 560f);
        card.AddComponent<Image>().color = COL_BG;

        var vlg = card.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(28, 28, 24, 24);
        vlg.spacing = 12f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childForceExpandWidth = true;

        _txtHeader = CreateText("Txt_Header", card.transform, "PENYUSUN PESAN WECHAT", 22f, Color.white, true);
        _txtHeader.rectTransform.sizeDelta = new Vector2(0f, 34f);

        _rowTime = BuildOptionRow(card.transform, "1. Waktu Kirim (Malam):", "Besok Pagi (Sopan)", "Sekarang (22.30)",
            out _btnTimeEarly, out _btnTimeLate,
            () => { _choices.sendLateAtNight = false; RefreshVisuals(); },
            () => { _choices.sendLateAtNight = true; RefreshVisuals(); });

        BuildOptionRow(card.transform, "2. Sapaan ke Dosen:", "您 (nín — Hormat)", "你 (nǐ — Kasual)",
            out _btnGreetNin, out _btnGreetNi,
            () => { _choices.useCasualNi = false; RefreshVisuals(); },
            () => { _choices.useCasualNi = true; RefreshVisuals(); });

        BuildOptionRow(card.transform, "3. Pembuka Pesan:", "Salam + Nama + Kelas", "Langsung ke Inti",
            out _btnOpenFormal, out _btnOpenDirect,
            () => { _choices.skipGreetingAndIdentity = false; RefreshVisuals(); },
            () => { _choices.skipGreetingAndIdentity = true; RefreshVisuals(); });

        BuildOptionRow(card.transform, "4. Format Pesan:", "Pesan Teks", "Voice Note",
            out _btnFormatText, out _btnFormatVoice,
            () => { _choices.useVoiceNote = false; RefreshVisuals(); },
            () => { _choices.useVoiceNote = true; RefreshVisuals(); });

        // Preview Box
        GameObject prevBox = CreateUI("PreviewBox", card.transform);
        prevBox.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 110f);
        prevBox.AddComponent<Image>().color = new Color(0.05f, 0.07f, 0.12f, 0.9f);
        _txtPreview = CreateText("Txt_Preview", prevBox.transform, "", 16f, new Color(0.86f, 0.93f, 1f), false);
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

        Button btnCancel = CreateButton("Btn_Cancel", footer.transform, "Batal", new Color(0.45f, 0.22f, 0.24f));
        btnCancel.onClick.AddListener(Close);

        Button btnSend = CreateButton("Btn_Send", footer.transform, "Kirim Pesan", new Color(0.20f, 0.56f, 0.78f));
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

        var lbl = CreateText("Lbl", row.transform, label, 17f, new Color(0.92f, 0.94f, 1f), true);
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
        var img = go.AddComponent<Image>();
        img.color = bg;
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        var txt = CreateText("Txt", go.transform, label, 16f, Color.white, true);
        StretchFull(txt.rectTransform, 4f);
        txt.alignment = TextAlignmentOptions.Center;
        return btn;
    }
}
