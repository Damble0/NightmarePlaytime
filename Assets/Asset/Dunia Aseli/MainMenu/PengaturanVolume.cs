using UnityEngine;
using UnityEngine.UI;

public class PengaturanVolume : MonoBehaviour
{
    [SerializeField] private Slider slider;

    private void Start()
    {
        float v = PlayerPrefs.GetFloat("volume", 1f);
        slider.value = v;
        AudioListener.volume = v;
        slider.onValueChanged.AddListener(Ubah);
    }

    private void Ubah(float v)
    {
        AudioListener.volume = v;
        PlayerPrefs.SetFloat("volume", v);
    }
}