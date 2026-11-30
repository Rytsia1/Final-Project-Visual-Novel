using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// Tombol berfokus (remodel): opsi pilihan dialog (kotak angka = tombol keyboard 1–9, teks, label nada)
/// dan tombol menu utama (tanpa kotak angka; txtTone dipakai sebagai keterangan).
/// Fokus (hover/seleksi) = isi aksen dengan teks navy; normal = permukaan naik dengan tepi garis.
/// </summary>
public class DialogueOptionButtonUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    [Header("UI References")]
    public Image imgBackground;
    public TextMeshProUGUI txtOption;
    public TextMeshProUGUI txtKey;
    public TextMeshProUGUI txtTone;
    public Image imgKey;

    [Header("State")]
    public bool isSelected = false;

    private void Awake()
    {
        if (imgBackground == null) imgBackground = GetComponent<Image>();
        if (txtOption == null) txtOption = GetComponentInChildren<TextMeshProUGUI>();
        ApplyVisualState(isSelected);
    }

    /// <summary>Isi nomor tombol dan label nada ("Ramah", "Formal", ...). Nada kosong = label disembunyikan.</summary>
    public void Setup(int number, string text, string tone)
    {
        if (txtKey != null) txtKey.text = number.ToString();
        if (txtOption != null) txtOption.text = text;
        if (txtTone != null)
        {
            txtTone.text = tone ?? "";
            txtTone.gameObject.SetActive(!string.IsNullOrEmpty(tone));
        }
    }

    public void SetSelected(bool selected)
    {
        isSelected = selected;
        ApplyVisualState(selected);
    }

    private void ApplyVisualState(bool selected)
    {
        if (imgBackground != null) imgBackground.color = selected ? UITheme.Accent : UITheme.Raised;
        Outline frame = GetComponent<Outline>();
        if (frame != null) frame.enabled = !selected;

        if (txtOption != null) txtOption.color = selected ? UITheme.OnAccent : UITheme.Text;
        if (txtKey != null) txtKey.color = selected ? UITheme.OnAccent : UITheme.Text;
        if (txtTone != null) txtTone.color = selected ? UITheme.OnAccent : UITheme.TextDim;
        // Kotak angka berisi (Outline Unity menyalin bentuk terisi, jadi tidak bisa jadi garis tepi saja)
        if (imgKey != null) imgKey.color = selected ? new Color(UITheme.OnAccent.r, UITheme.OnAccent.g, UITheme.OnAccent.b, 0.18f) : UITheme.Line;
    }

    // Hover memindahkan seleksi EventSystem ke tombol ini, jadi hanya satu tombol yang menyala
    // (mouse dan keyboard ↑↓ berbagi kursor yang sama). Tombol nonaktif tidak bisa difokus.
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!IsInteractable()) return;
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(gameObject);
        else SetSelected(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (EventSystem.current == null) SetSelected(false);
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (IsInteractable()) SetSelected(true);
    }

    public void OnDeselect(BaseEventData eventData) => SetSelected(false);

    private bool IsInteractable()
    {
        Selectable s = GetComponent<Selectable>();
        return s == null || s.IsInteractable();
    }
}
