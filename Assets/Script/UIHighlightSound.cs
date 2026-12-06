
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIHighlightSound : MonoBehaviour, IPointerEnterHandler
{
    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip highlightSound;
    public AudioClip pressSound;

    [Header("Button")]
    public Button button;

    private void Awake()
    {
        if (button == null)
            button = GetComponent<Button>();

        if (button != null)
            button.onClick.AddListener(PlayPressSound);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (audioSource != null && highlightSound != null)
            audioSource.PlayOneShot(highlightSound);
    }

    public void PlayPressSound()
    {
        if (audioSource != null && pressSound != null)
            audioSource.PlayOneShot(pressSound);
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(PlayPressSound);
    }
}
