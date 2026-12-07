using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonSounds : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public AudioClip hoverSound;
    public AudioClip clickSound;
    public float hoverVolume = 0.5f;

    public void OnPointerEnter(PointerEventData eventData)
    {
        SoundManager.PlayUISound(hoverSound, hoverVolume);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        SoundManager.PlayUISound(clickSound);
    }
}
