using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoadSlotItemUI : MonoBehaviour
{
    [Header("Komponen UI Slot")]
    public TextMeshProUGUI txtTitle;
    public TextMeshProUGUI txtDetails;
    public TextMeshProUGUI txtDate;
    public TextMeshProUGUI txtStats;
    public Button btnLoad;

    private int _slotId;
    private Action<int> _onLoadCallback;

    public void Setup(int slotId, string title, int day, string timeBlock, string dateStr, int ph, int mh, Action<int> onLoadCallback)
    {
        _slotId = slotId;
        _onLoadCallback = onLoadCallback;

        if (txtTitle != null)
        {
            string cleanTitle = (title ?? "").Trim();
            if (slotId == 0)
            {
                txtTitle.text = "Simpan Cepat";
            }
            else if (string.IsNullOrEmpty(cleanTitle) ||
                     cleanTitle.Equals($"Manual Slot {slotId}", StringComparison.OrdinalIgnoreCase) ||
                     cleanTitle.Equals($"Slot {slotId}", StringComparison.OrdinalIgnoreCase))
            {
                txtTitle.text = $"Slot {slotId}";
            }
            else
            {
                txtTitle.text = $"Slot {slotId} · {cleanTitle}";
            }
        }

        if (txtDetails != null)
        {
            txtDetails.text = $"Hari {day} · {timeBlock}";
        }

        if (txtDate != null)
        {
            txtDate.text = string.IsNullOrEmpty(dateStr) ? "" : $"Disimpan {dateStr}";
        }

        if (txtStats != null)
        {
            txtStats.text = $"Fisik {ph} · Mental {mh}";
        }

        if (btnLoad != null)
        {
            btnLoad.onClick.RemoveAllListeners();
            btnLoad.onClick.AddListener(HandleLoadClicked);
        }
    }

    private void HandleLoadClicked()
    {
        _onLoadCallback?.Invoke(_slotId);
    }
}
