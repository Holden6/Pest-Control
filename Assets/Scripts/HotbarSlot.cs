using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HotbarSlot : MonoBehaviour
{
    public Image icon;
    public TMP_Text label;
    public GameObject activeFrame;
    public TMP_Text countText;

    public void SetActive(bool on)
    {
        if (activeFrame != null) activeFrame.SetActive(on);
        SetDimmed(!on);
    }

    public void SetCount(int count)
    {
        if (countText != null) countText.text = count.ToString();
        if (activeFrame != null) activeFrame.SetActive(count > 0);
        SetDimmed(count <= 0);
    }

    void SetDimmed(bool dimmed)
    {
        float alpha = dimmed ? 0.4f : 1f;
        if (icon != null) { Color c = icon.color; c.a = alpha; icon.color = c; }
        if (label != null) { Color c = label.color; c.a = alpha; label.color = c; }
    }
}