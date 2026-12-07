using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Wincon : MonoBehaviour
{
    public static Wincon instance;

    [Header("Scene")]
    [SerializeField] private string sceneMenang = "Good_Ending";
    [SerializeField] private string sceneKalah = "MainMenu";
    [Header("Fade")]
    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private Animator animFade;          // opsional, kosongkan kalau pakai kode
    [SerializeField] private string triggerFade = "FadeIn";
    [SerializeField] private float durasiFade = 1.5f;
    [SerializeField] private float jedaJumpscare = 2.5f;

    [Header("Suara")]
    [SerializeField] private AudioClip sfxMenang;

    private bool selesai;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        foreach (Monster1 m in FindObjectsOfType<Monster1>())
            m.KenaJumpscare += () => Kalah(jedaJumpscare);
    }

    public void Menang()
    {
        if (selesai) return;
        selesai = true;
        AudioManager.Mainkan(sfxMenang);
        StartCoroutine(Akhiri(0f, sceneMenang));
    }

    public void Kalah(float jeda)
    {
        if (selesai) return;
        selesai = true;
        StartCoroutine(Akhiri(jeda, sceneKalah));
    }

    private IEnumerator Akhiri(float jeda, string scene)
    {
        // hentikan semua ancaman
        if (Switcher.instance != null) Switcher.instance.Kunci();

        PengaturMonster pengatur = FindObjectOfType<PengaturMonster>();
        if (pengatur != null) pengatur.Hentikan();

        Countdown hitung = FindObjectOfType<Countdown>();
        if (hitung != null) hitung.enabled = false;

        foreach (Monster1 m in FindObjectsOfType<Monster1>()) m.enabled = false;

        if (jeda > 0f) yield return new WaitForSecondsRealtime(jeda);   // biar jumpscare sempat kelihatan

        if (animFade != null)
        {
            animFade.SetTrigger(triggerFade);
            yield return new WaitForSecondsRealtime(durasiFade);
        }
        else if (fadeGroup != null)
        {
            fadeGroup.blocksRaycasts = true;
            for (float t = 0f; t < durasiFade; t += Time.unscaledDeltaTime)
            {
                fadeGroup.alpha = t / durasiFade;
                yield return null;
            }
            fadeGroup.alpha = 1f;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }
}