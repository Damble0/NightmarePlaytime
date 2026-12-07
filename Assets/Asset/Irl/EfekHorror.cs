using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EfekHoror : MonoBehaviour
{
    public static EfekHoror instance;

    [SerializeField] private Volume volume;
    [SerializeField] private float aberrasiDasar = 0.35f;
    [SerializeField] private float grainDasar = 0.5f;

    private ChromaticAberration aberrasi;
    private FilmGrain grain;
    private float kejut;   // 0 sampai 1, turun sendiri

    private void Awake()
    {
        instance = this;
        volume.profile.TryGet(out aberrasi);
        volume.profile.TryGet(out grain);
    }

    public void Kejut(float kekuatan)
    {
        kejut = Mathf.Max(kejut, kekuatan);
    }

    private void Update()
    {
        kejut = Mathf.MoveTowards(kejut, 0f, Time.unscaledDeltaTime * 1.5f);

        if (aberrasi != null) aberrasi.intensity.value = Mathf.Clamp01(aberrasiDasar + kejut);
        if (grain != null) grain.intensity.value = Mathf.Clamp01(grainDasar + kejut * 0.4f);
    }
}