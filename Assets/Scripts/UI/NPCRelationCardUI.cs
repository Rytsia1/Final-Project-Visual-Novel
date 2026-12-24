using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Tokimemo.Simulation;

public class NPCRelationCardUI : MonoBehaviour
{
    [Header("Profile Display")]
    public Image imgPortrait;
    public Image imgPortraitPhoto;
    public TextMeshProUGUI txtInitial;
    public TextMeshProUGUI txtNpcName;
    public TextMeshProUGUI txtNpcRole;

    [Header("Guanxi & Affection Display")]
    public Slider sliderGuanxi;
    public TextMeshProUGUI txtGuanxiValue;
    public Image imgAffectionIcon;
    public TextMeshProUGUI txtAffectionLabel;

    [Header("Bakudan (Emotional Bomb) Display")]
    public GameObject panelBakudanWarning;
    public Image imgBakudanIcon;
    public TextMeshProUGUI txtBakudanStatus;

    [Header("State Animasi")]
    private bool isPulsing = false;
    private float pulseSpeed = 4.5f;
    private Vector3 initialBakudanScale = Vector3.one;

    void Awake()
    {
        if (panelBakudanWarning != null)
        {
            initialBakudanScale = panelBakudanWarning.transform.localScale;
        }
    }

    void Update()
    {
        // Efek denyut berdetak (pulsating animation) jika bom emosional dalam status kritis (Loneliness >= 80)
        if (isPulsing && panelBakudanWarning != null && panelBakudanWarning.activeSelf)
        {
            float scaleOffset = Mathf.PingPong(Time.time * pulseSpeed, 0.18f);
            panelBakudanWarning.transform.localScale = initialBakudanScale * (1f + scaleOffset);
        }
    }

    /// <summary>
    /// Mengisi data visual kartu berdasarkan relasi NPC aktual
    /// </summary>
    public void BindData(NPCRelationData data, string npcName, string role)
    {
        if (data == null) return;

        // 1. Profil Karakter
        string displayName = string.IsNullOrEmpty(npcName) ? data.npcName : npcName;
        if (txtNpcName != null)
        {
            txtNpcName.text = displayName;
        }

        if (txtNpcRole != null)
        {
            string baseRole = role ?? "";
            string arc = data.npcId == 103 ? "ym" : "ea";
            string arcBadge = FlagManager.Instance != null
                ? FormatArcBadge(
                    data.npcId,
                    FlagManager.Instance.GetFlag(arc + "1_done", 0) >= 1,
                    FlagManager.Instance.GetFlag(arc + "1_missed", 0) >= 1,
                    FlagManager.Instance.GetFlag(arc + "2_done", 0) >= 1,
                    FlagManager.Instance.GetFlag(arc + "2_missed", 0) >= 1,
                    FlagManager.Instance.GetFlag(arc + "3_done", 0) >= 1,
                    FlagManager.Instance.GetFlag(arc + "3_missed", 0) >= 1)
                : null;
            txtNpcRole.text = string.IsNullOrEmpty(arcBadge) ? baseRole : $"{baseRole} · {arcBadge}";

            string rumorBadge = FormatRumorBadge(data.rumorContribution);
            if (rumorBadge != null)
            {
                txtNpcRole.text += $"\n<b><color=#{ColorUtility.ToHtmlStringRGB(UITheme.Accent)}>{rumorBadge}</color></b>";
            }
        }

        if (imgPortrait != null)
        {
            imgPortrait.color = GetNpcAccentColor(data.npcId);
        }

        // Tampilkan potret foto jika tersedia (saat ini Yang Mei), selain itu tampilkan inisial bersih
        Sprite photo = TryLoadNpcPortrait(data.npcId);
        if (imgPortraitPhoto != null)
        {
            if (photo != null)
            {
                imgPortraitPhoto.sprite = photo;
                imgPortraitPhoto.color = Color.white;
                imgPortraitPhoto.gameObject.SetActive(true);
            }
            else
            {
                imgPortraitPhoto.gameObject.SetActive(false);
            }
        }
        if (txtInitial != null)
        {
            txtInitial.text = BuildInitials(displayName);
            txtInitial.gameObject.SetActive(photo == null);
        }

        // 2. Bar Guanxi (0–100)
        if (sliderGuanxi != null)
        {
            sliderGuanxi.minValue = 0;
            sliderGuanxi.maxValue = 100;
            sliderGuanxi.value = data.guanxiScore;
        }

        if (txtGuanxiValue != null)
        {
            txtGuanxiValue.text = $"{data.guanxiScore} / 100";
        }

        ShowPromise(data.npcId);

        // 3. Status Afeksi Emosional (Heart / Flower State)
        UpdateAffectionDisplay(data.affectionState);

        // 4. Status Bom Emosional (Bakudan Indicator)
        UpdateBakudanDisplay(data.lonelinessMeter);
    }

    // Baris janji disalin dari teks Guanxi saat dibutuhkan; kartu dibuat ulang setiap jendela dibuka.
    private void ShowPromise(int npcId)
    {
        if (txtGuanxiValue == null || PromiseManager.Instance == null) return;
        int today = GameManager.Instance != null ? GameManager.Instance.currentDay : 1;
        FlagManager flags = FlagManager.Instance;
        bool project = npcId == Ms4Rules.XIANG_BAI_NPC_ID && flags != null &&
            (flags.GetFlag("ms2_janji_sumber", 0) >= 1 || flags.GetFlag("ms4_promise_active", 0) >= 1 || flags.GetFlag("ms5_promise_active", 0) >= 1);
        string label = FormatPromise(PromiseManager.Instance.promises, npcId, today, project);
        if (label == null) return;

        TextMeshProUGUI line = Instantiate(txtGuanxiValue, txtGuanxiValue.transform.parent);
        line.name = "Txt_Promise";
        line.transform.SetSiblingIndex(txtGuanxiValue.transform.GetSiblingIndex() + 1);
        line.text = label;
        line.color = UITheme.Accent;
        line.textWrappingMode = TextWrappingModes.NoWrap; // mengecil sedikit, bukan turun baris
        line.fontSizeMax = line.fontSize;
        line.fontSizeMin = 13f;
        line.enableAutoSizing = true;
    }

    /// <summary>Janji aktif dengan tenggat terdekat untuk NPC ini; null bila tidak ada.</summary>
    public static string FormatPromise(List<SimPromise> promises, int npcId, int today, bool project)
    {
        int deadline = int.MaxValue;
        foreach (var p in promises)
        {
            if (p.status == 0 && p.npcId == npcId && p.deadlineDay < deadline) deadline = p.deadlineDay;
        }
        if (deadline == int.MaxValue) return null;
        return (project ? "Janji proyek" : "Janji bertemu") + (deadline <= today ? " · hari ini" : $" · s.d. Hari {deadline}");
    }

    /// <summary>Label NPC yang menyumbang rumor (RC > 0); RC tertinggi menentukan level rumor (Tabel 3.6).</summary>
    public static string FormatRumorBadge(int rumorContribution)
    {
        return rumorContribution > 0 ? $"Sumber rumor ({rumorContribution}/100)" : null;
    }

    public static string FormatArcBadge(int npcId, bool ea1Done, bool ea1Missed)
    {
        return FormatArcBadge(npcId, ea1Done, ea1Missed, false, false, false, false);
    }

    public static string FormatArcBadge(int npcId, bool ea1Done, bool ea1Missed, bool ea2Done, bool ea2Missed)
    {
        return FormatArcBadge(npcId, ea1Done, ea1Missed, ea2Done, ea2Missed, false, false);
    }

    public static string FormatArcBadge(
        int npcId,
        bool ea1Done, bool ea1Missed,
        bool ea2Done, bool ea2Missed,
        bool ea3Done, bool ea3Missed)
    {
        if (npcId != 103 && npcId != 104) return null;
        if (ea3Done) return "Arc 3/3";
        if (ea2Done && ea3Missed) return "Arc 2/3 (Sebagian)";
        if (ea2Done) return "Arc 2/3";
        if (ea1Done && ea2Missed) return "Arc 1/3 (Terlewat)";
        if (ea1Done) return "Arc 1/3";
        if (ea1Missed) return "Arc: Terlewat";
        return null;
    }

    private void UpdateAffectionDisplay(int state)
    {
        Color stateColor;
        string stateLabel;

        switch (state)
        {
            case 3: // Tokimeki (Lingkaran Inti)
                stateColor = new Color(1.0f, 0.35f, 0.65f, 1f); // Vibrant Pink
                stateLabel = "Tokimeki (Inti)";
                break;
            case 2: // Sahabat Akrab (Friendly)
                stateColor = new Color(0.25f, 0.75f, 1.0f, 1f);  // Cyan / Sky Blue
                stateLabel = "Sahabat Akrab";
                break;
            case 1: // Netral / Kenal (Neutral)
                stateColor = new Color(0.40f, 0.85f, 0.50f, 1f); // Soft Green
                stateLabel = "Netral / Kenal";
                break;
            default: // State 0: Dingin / Formal (Cold)
                stateColor = new Color(0.60f, 0.62f, 0.70f, 1f); // Muted Grey
                stateLabel = "Dingin / Formal";
                break;
        }

        if (imgAffectionIcon != null)
        {
            imgAffectionIcon.color = stateColor;
        }

        if (txtAffectionLabel != null)
        {
            txtAffectionLabel.text = stateLabel;
            txtAffectionLabel.color = stateColor;
        }
    }

    private void UpdateBakudanDisplay(int loneliness)
    {
        if (panelBakudanWarning == null) return;

        if (loneliness < 50)
        {
            // Nilai < 50: Nonaktif / Tersembunyi (Kondisi Aman)
            isPulsing = false;
            panelBakudanWarning.SetActive(false);
            panelBakudanWarning.transform.localScale = initialBakudanScale;
        }
        else if (loneliness < 80)
        {
            // Nilai 50 - 79: Status Waspada (Warna kuning/oranye)
            isPulsing = false;
            panelBakudanWarning.SetActive(true);
            panelBakudanWarning.transform.localScale = initialBakudanScale;

            if (imgBakudanIcon != null)
            {
                imgBakudanIcon.color = new Color(1.0f, 0.75f, 0.15f, 1f); // Orange/Yellow
            }

            if (txtBakudanStatus != null)
            {
                txtBakudanStatus.text = $"Waspada ({loneliness}/100)";
                txtBakudanStatus.color = UITheme.Accent;
            }
        }
        else
        {
            // Nilai >= 80: Status Kritis (Warna merah menyala, berdenyut)
            isPulsing = true;
            pulseSpeed = 5.0f;
            panelBakudanWarning.SetActive(true);

            if (imgBakudanIcon != null)
            {
                imgBakudanIcon.color = UITheme.Danger;
            }

            if (txtBakudanStatus != null)
            {
                txtBakudanStatus.text = $"Kritis ({loneliness}/100)";
                txtBakudanStatus.color = UITheme.Danger;
            }
        }
    }

    private static Sprite TryLoadNpcPortrait(int npcId)
    {
        switch (npcId)
        {
            case 101: return DialogueUIController.LoadCharacterSprite("Assets/Character/Xiang Bai/Xiang Bai.png");
            case 102: return DialogueUIController.LoadCharacterSprite("Assets/Character/Li Haoran/Li Haoran.png");
            case 103: return DialogueUIController.LoadCharacterSprite("Assets/Character/Yang Mei/Yang Mei.png");
            case 104: return DialogueUIController.LoadCharacterSprite("Assets/Character/Edelweiss/Edelweiss.png");
            default:  return null;
        }
    }

    private static string BuildInitials(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "?";
        int paren = name.IndexOf('(');
        string clean = (paren > 0 ? name.Substring(0, paren) : name).Trim();
        string[] parts = clean.Split(new[] { ' ' }, System.StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2) return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpperInvariant();
        return clean.Substring(0, Mathf.Min(2, clean.Length)).ToUpperInvariant();
    }

    private Color GetNpcAccentColor(int npcId)
    {
        switch (npcId)
        {
            case 101: return new Color(0.106f, 0.165f, 0.278f, 1f); // Xiang Bai: #1B2A47 Navy
            case 102: return new Color(0.086f, 0.627f, 0.522f, 1f); // Li Haoran: #16A085 Cyan/Mint
            case 103: return new Color(0.753f, 0.224f, 0.169f, 1f); // Yang Mei: #C0392B Crimson Red
            case 104: return new Color(0.910f, 0.647f, 0.722f, 1f); // Edelweiss: #E8A5B8 Dusty Pink
            default:  return new Color(0.25f, 0.30f, 0.42f, 1f);
        }
    }
}
