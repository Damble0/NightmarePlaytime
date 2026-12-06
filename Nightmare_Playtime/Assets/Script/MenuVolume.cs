
using UnityEngine;
using UnityEngine.UI;

public class MenuVolume : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;

    private const string VolumeKey = "MasterVolume";

    private void Start()
    {
        float savedVolume =
            PlayerPrefs.GetFloat(VolumeKey, 1f);

        volumeSlider.SetValueWithoutNotify(savedVolume);
        ApplyVolume(savedVolume);

        volumeSlider.onValueChanged.AddListener(ApplyVolume);
    }

    private void ApplyVolume(float volume)
    {
        AudioListener.volume = Mathf.Clamp01(volume);

        PlayerPrefs.SetFloat(VolumeKey, volume);
        PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(ApplyVolume);
    }
}
