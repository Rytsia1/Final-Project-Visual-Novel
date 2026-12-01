using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Token visual dari desain Figma "Tokimeki-TA — UI Remodel" (navy + satu aksen oranye).
/// Aksen hanya untuk hal yang sedang dipilih/fokus; Bahaya hanya untuk stat di bawah ambang status.
/// Dipakai builder editor dan UI yang dibangun saat runtime agar warnanya satu sumber.
/// </summary>
public static class UITheme
{
    public static readonly Color Base = Rgb(0x14, 0x1A, 0x33);
    public static readonly Color Raised = Rgb(0x1F, 0x28, 0x50);
    public static readonly Color Line = Rgb(0x36, 0x40, 0x6E);
    public static readonly Color Text = Rgb(0xF4, 0xF1, 0xEA);
    public static readonly Color TextDim = Rgb(0xA9, 0xB0, 0xCE);
    public static readonly Color Accent = Rgb(0xEE, 0x8A, 0x2E);
    public static readonly Color OnAccent = Base;
    public static readonly Color Danger = Rgb(0xF0, 0x6A, 0x6F);
    public static readonly Color Scrim = new Color(Base.r, Base.g, Base.b, 0.6f);

    public const float SizeTitle = 26f;
    public const float SizeLabel = 20f;
    public const float SizeBody = 18f;
    public const float SizeCaption = 16f;

    /// <summary>Sprite sudut bulat (UISprite bawaan). Diisi HUDController dari referensi yang diserialisasi builder,
    /// karena runtime tidak bisa memuat sprite bawaan editor.</summary>
    public static Sprite RoundedSprite;

    private static Color Rgb(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f, 1f);

    /// <summary>"+5", "−10" (minus tipografis), "0".</summary>
    public static string Signed(int v) => v > 0 ? "+" + v : v < 0 ? "−" + (-v) : "0";

    /// <summary>Isi Image sebagai panel/kotak bulat; radius makin kecil bila pixelsPerUnitMultiplier makin besar.</summary>
    public static Image StyleRounded(Image img, Color fill, float ppuMultiplier = 0.3f)
    {
        if (RoundedSprite != null)
        {
            img.sprite = RoundedSprite;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = ppuMultiplier;
        }
        img.color = fill;
        return img;
    }

    /// <summary>Garis tepi 1–2 px lewat komponen Outline (dipakai untuk state Fokus & tombol sekunder).</summary>
    public static Outline SetOutline(GameObject go, Color color, float width)
    {
        Outline o = go.GetComponent<Outline>();
        if (o == null) o = go.AddComponent<Outline>();
        o.effectColor = color;
        o.effectDistance = new Vector2(width, -width);
        o.enabled = width > 0f;
        return o;
    }

    public static TextMeshProUGUI Label(TextMeshProUGUI t, float size, Color color, bool bold)
    {
        t.fontSize = size;
        t.color = color;
        t.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        t.raycastTarget = false;
        return t;
    }
}
