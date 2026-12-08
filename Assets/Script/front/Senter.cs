using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D))]
public class Senter : MonoBehaviour
{
    [Header("Baterai")]
    [SerializeField] private float durasiNyala = 5f;       // detik bar turun dari penuh ke kosong
    [SerializeField] private float waktuIsiUlang = 3f;     // detik bar terisi dari kosong ke penuh
    [SerializeField] private float kecepatanKedip = 12f;

    [Header("Visual (UI)")]
    [SerializeField] private Slider bar;
    [SerializeField] private Image isiBar;                 // gambar "Fill" di dalam slider
    [SerializeField] private Color warnaPenuh = new Color(1f, 0.9f, 0.4f);
    [SerializeField] private Color warnaHabis = new Color(1f, 0.2f, 0.2f);
    [SerializeField] private Color warnaIsiUlang = new Color(0.5f, 0.5f, 0.5f);

    [Header("SFX")]
    [SerializeField] private AudioSource sumberSuara;
    [SerializeField] private AudioClip sfxNyala;
    [SerializeField] private AudioClip sfxMati;

    private Light2D lampu;
    private float intensitasAwal;
    private float sisaNyala;
    private float bisaNyalaLagi;
    private float kedipSampai;

    public bool Nyala { get; private set; }

    private void Awake()
    {
        lampu = GetComponent<Light2D>();
        intensitasAwal = lampu.intensity;
        lampu.enabled = false;

        if (sumberSuara == null) sumberSuara = GetComponent<AudioSource>();

        if (bar != null)
        {
            bar.minValue = 0f;
            bar.maxValue = 1f;
            bar.value = 1f;
            bar.interactable = false;
        }
    }

    public void Kedip()
    {
        kedipSampai = Time.time + 0.1f;
    }

    private void Update()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        pos.z = 0f;
        transform.position = pos;

        if (Input.GetKeyDown(KeyCode.F) && !Nyala && Time.time >= bisaNyalaLagi)
        {
            Nyala = true;
            sisaNyala = durasiNyala;
            MainkanSfx(sfxNyala);
        }

        if (Nyala)
        {
            sisaNyala -= Time.deltaTime;

            if (sisaNyala <= 0f)
            {
                Nyala = false;
                bisaNyalaLagi = Time.time + waktuIsiUlang;
                MainkanSfx(sfxMati);
            }
        }

        lampu.enabled = Nyala;

        bool kedip = Time.time < kedipSampai &&
                     Mathf.Repeat(Time.time * kecepatanKedip, 1f) < 0.4f;
        lampu.intensity = kedip ? intensitasAwal * 0.2f : intensitasAwal;

        PerbaruiBar();
    }

    private void PerbaruiBar()
    {
        if (bar == null) return;

        float nilai = 1f;
        bool mengisi = false;

        if (Nyala)
        {
            nilai = sisaNyala / durasiNyala;
        }
        else if (Time.time < bisaNyalaLagi)
        {
            nilai = 1f - (bisaNyalaLagi - Time.time) / waktuIsiUlang;
            mengisi = true;
        }

        bar.value = Mathf.Clamp01(nilai);

        if (isiBar != null)
            isiBar.color = mengisi ? warnaIsiUlang : Color.Lerp(warnaHabis, warnaPenuh, bar.value);
    }

    private void MainkanSfx(AudioClip clip)
    {
        if (sumberSuara != null && clip != null)
            sumberSuara.PlayOneShot(clip);
    }

    private void OnDisable()
    {
        // saat gameboy dibuka, senter mati dan baterai mulai terisi (bukan langsung penuh)
        if (Nyala)
        {
            Nyala = false;
            bisaNyalaLagi = Time.time + waktuIsiUlang;
        }
    }
}