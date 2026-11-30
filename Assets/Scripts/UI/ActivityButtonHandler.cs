using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Menghubungkan keempat tombol aktivitas klasik di HUD ke ActivityExecutor (katalog tbl_activities)
/// dengan tooltip prediktif dinamis yang memperhitungkan modifier kalender & status efek aktif.
/// </summary>
public class ActivityButtonHandler : MonoBehaviour
{
    private const int DEFAULT_LUNCH_NPC_ID = 102; // Li Haoran (default tombol cepat; pemilih NPC penuh di DynamicActivityMenuUI)

    void Start()
    {
        BindButtonListeners();
    }

    // Menghubungkan seluruh listener tombol aktivitas saat runtime
    public void BindButtonListeners()
    {
        if (HUDController.Instance == null) return;

        Button btnStudy = HUDController.Instance.btnStudyLanguage;
        Button btnLunch = HUDController.Instance.btnLunchWithNPC;
        Button btnLecturer = HUDController.Instance.btnMeetLecturer;
        Button btnSleep = HUDController.Instance.btnSleep;

        if (btnStudy != null)
        {
            btnStudy.onClick.RemoveListener(OnClick_StudyLanguage);
            btnStudy.onClick.AddListener(OnClick_StudyLanguage);
            AddHoverTrigger(btnStudy.gameObject, OnHover_StudyLanguage, OnPointerExit);
        }

        if (btnLunch != null)
        {
            btnLunch.onClick.RemoveListener(OnClick_LunchWithLiHaoran);
            btnLunch.onClick.AddListener(OnClick_LunchWithLiHaoran);
            AddHoverTrigger(btnLunch.gameObject, OnHover_LunchWithLiHaoran, OnPointerExit);
        }

        if (btnLecturer != null)
        {
            btnLecturer.onClick.RemoveListener(OnClick_ReportToLecturer);
            btnLecturer.onClick.AddListener(OnClick_ReportToLecturer);
            AddHoverTrigger(btnLecturer.gameObject, OnHover_ReportToLecturer, OnPointerExit);
        }

        if (btnSleep != null)
        {
            btnSleep.onClick.RemoveListener(OnClick_Sleep);
            btnSleep.onClick.AddListener(OnClick_Sleep);
            AddHoverTrigger(btnSleep.gameObject, OnHover_Sleep, OnPointerExit);
        }

        Debug.Log("<color=green>[ActivityButtonHandler]</color> Listener tombol UI terhubung ke ActivityExecutor (katalog SQLite).");
    }

    // Aksi 1: Belajar Kosakata Bahasa Mandarin -> AK-04
    public void OnClick_StudyLanguage()
    {
        Debug.Log("<color=cyan>[Aksi UI]</color> Tombol 'Belajar Kosakata' diklik (AK-04).");
        ActivityExecutor.Instance.TryExecute("AK-04");
        if (HUDController.Instance != null) HUDController.Instance.HidePredictiveTooltip();
    }

    // Aksi 2: Makan Bersama / Beli Milk Tea -> SO-01 (default NPC 102 Li Haoran)
    public void OnClick_LunchWithLiHaoran()
    {
        Debug.Log("<color=cyan>[Aksi UI]</color> Tombol 'Makan Bersama' diklik (SO-01).");
        ActivityExecutor.Instance.TryExecute("SO-01", npcId: DEFAULT_LUNCH_NPC_ID);
        if (HUDController.Instance != null) HUDController.Instance.HidePredictiveTooltip();
    }

    // Aksi 3: Laporan Progres ke Dosen Xiang Bai -> SO-90
    public void OnClick_ReportToLecturer()
    {
        Debug.Log("<color=cyan>[Aksi UI]</color> Tombol 'Laporan Progres Dosen' diklik (SO-90).");
        ActivityExecutor.Instance.TryExecute("SO-90", npcId: 101);
        if (HUDController.Instance != null) HUDController.Instance.HidePredictiveTooltip();
    }

    // Aksi 4: Istirahat / Tidur Lebih Awal -> PU-01
    public void OnClick_Sleep()
    {
        Debug.Log("<color=cyan>[Aksi UI]</color> Tombol 'Tidur Lebih Awal' diklik (PU-01).");
        ActivityExecutor.Instance.TryExecute("PU-01");
        if (HUDController.Instance != null) HUDController.Instance.HidePredictiveTooltip();
    }

    // Hover Tooltip Handlers (Predictive Tooltip dinamis dari ActivityRules.Check/Resolve)
    public void OnHover_StudyLanguage() => ShowDynamicTooltip("AK-04", 0);
    public void OnHover_LunchWithLiHaoran() => ShowDynamicTooltip("SO-01", DEFAULT_LUNCH_NPC_ID);
    public void OnHover_ReportToLecturer() => ShowDynamicTooltip("SO-90", 101);
    public void OnHover_Sleep() => ShowDynamicTooltip("PU-01", 0);

    private static void ShowDynamicTooltip(string activityCode, int npcId)
    {
        if (HUDController.Instance == null || ActivityExecutor.Instance == null) return;
        ActivityExecutor.Instance.BuildPredictiveTooltip(activityCode, npcId, out string desc, out string preview);
        HUDController.Instance.ShowPredictiveTooltip(desc, preview);
    }

    public void OnPointerExit()
    {
        if (HUDController.Instance != null)
            HUDController.Instance.HidePredictiveTooltip();
    }

    private void AddHoverTrigger(GameObject target, UnityEngine.Events.UnityAction onEnter, UnityEngine.Events.UnityAction onExit)
    {
        EventTrigger trigger = target.GetComponent<EventTrigger>();
        if (trigger == null) trigger = target.AddComponent<EventTrigger>();
        trigger.triggers.Clear();

        var entryEnter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        entryEnter.callback.AddListener((d) => onEnter?.Invoke());
        trigger.triggers.Add(entryEnter);

        var entryExit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        entryExit.callback.AddListener((d) => onExit?.Invoke());
        trigger.triggers.Add(entryExit);
    }
}
