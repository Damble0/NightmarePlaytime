using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D))]
public class Senter : MonoBehaviour
{
    [SerializeField] private float durasiNyala = 5f;
    [SerializeField] private float cooldown = 3f;
    [SerializeField] private float kecepatanKedip = 12f;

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
                bisaNyalaLagi = Time.time + cooldown;
                MainkanSfx(sfxMati);
            }
        }

        lampu.enabled = Nyala;

        bool kedip = Time.time < kedipSampai &&
                     Mathf.Repeat(Time.time * kecepatanKedip, 1f) < 0.4f;
        lampu.intensity = kedip ? intensitasAwal * 0.2f : intensitasAwal;
    }

    private void MainkanSfx(AudioClip clip)
    {
        if (sumberSuara != null && clip != null)
            sumberSuara.PlayOneShot(clip);
    }

    private void OnDisable()
    {
        Nyala = false;
    }
}