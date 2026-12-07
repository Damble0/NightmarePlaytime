using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class Switcher : MonoBehaviour
{
    public static Switcher instance;

    [Header("Level")]
    [SerializeField] private string namaScene = "Prototype";
    [SerializeField] private RenderTexture layarGame;

    [Header("Animasi")]
    [SerializeField] private RectTransform panelGameboy;
    [SerializeField] private float posisiTutup = -1100f;
    [SerializeField] private float durasi = 0.3f;
    [SerializeField] private AudioSource suaraSwitch;   // opsional
    [SerializeField] private KeyCode tombolKamera = KeyCode.Q;

    [Header("BGM")]
    [SerializeField] private AudioSource bgmIrl;        // main terus di kamar
    [SerializeField] private AudioSource bgmGameboy;    // hanya main saat Gameboy terbuka

    [Header("Dimatikan saat main")]
    [SerializeField] private Behaviour[] scriptKamar;    // KameraKantor
    [SerializeField] private GameObject[] objekKamar;    // Senter

    [Header("Monster")]
    [SerializeField] private Monster1[] monster;

    public bool SedangMain { get; private set; }

    private Scene level;
    private readonly List<GameObject> rootMati = new List<GameObject>();
    private bool sibuk, terkunci;

    private void Awake()
    {
        instance = this;
    }

    private IEnumerator Start()
    {
        sibuk = true;
        foreach (var m in monster) m.KenaJumpscare += TutupPaksa;
        panelGameboy.gameObject.SetActive(false);

        if (bgmGameboy != null) bgmGameboy.Stop();

        yield return Muat();
        AturLevel(false);
        sibuk = false;
    }

    private void Update()
    {
        if (Input.GetKeyDown(tombolKamera)) Berubah();
    }

    public void Berubah()
    {
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);

        if (sibuk || terkunci) return;
        StartCoroutine(Pindah(!SedangMain));
    }

    private IEnumerator Pindah(bool buka)
    {
        sibuk = true;
        SedangMain = buka;
        if (suaraSwitch != null) suaraSwitch.Play();
        AturBgm(buka);

        if (buka)
        {
            AturKamar(false);
            panelGameboy.gameObject.SetActive(true);
        }
        AturLevel(buka);

        Vector2 tutup = new Vector2(0f, posisiTutup);
        Vector2 dari = buka ? tutup : Vector2.zero;
        Vector2 ke = buka ? Vector2.zero : tutup;

        for (float t = 0f; t < durasi; t += Time.unscaledDeltaTime)
        {
            panelGameboy.anchoredPosition = Vector2.Lerp(dari, ke, t / durasi);
            yield return null;
        }
        panelGameboy.anchoredPosition = ke;

        if (!buka)
        {
            panelGameboy.gameObject.SetActive(false);
            AturKamar(true);
        }
        sibuk = false;
    }

    private IEnumerator Muat()
    {
        yield return SceneManager.LoadSceneAsync(namaScene, LoadSceneMode.Additive);
        level = SceneManager.GetSceneByName(namaScene);
        rootMati.Clear();

        foreach (var root in level.GetRootGameObjects())
        {
            if (!root.activeSelf) rootMati.Add(root);

            foreach (var a in root.GetComponentsInChildren<AudioListener>(true)) Destroy(a);
            foreach (var e in root.GetComponentsInChildren<EventSystem>(true)) Destroy(e.gameObject);

            foreach (var cam in root.GetComponentsInChildren<Camera>(true))
            {
                cam.targetTexture = layarGame;
                cam.tag = "Untagged";
            }
        }
    }

    private void AturLevel(bool aktif)
    {
        if (!level.isLoaded) return;

        foreach (var root in level.GetRootGameObjects())
            if (!rootMati.Contains(root)) root.SetActive(aktif);

        SceneManager.SetActiveScene(aktif ? level : gameObject.scene);
    }

    private void AturKamar(bool aktif)
    {
        foreach (var s in scriptKamar) s.enabled = aktif;
        foreach (var o in objekKamar) o.SetActive(aktif);
    }

    // gameboy = true  -> BGM Gameboy main, BGM Irl di-pause
    // gameboy = false -> BGM Gameboy berhenti, BGM Irl lanjut
    private void AturBgm(bool gameboy)
    {
        if (bgmGameboy != null)
        {
            if (gameboy) bgmGameboy.Play();
            else bgmGameboy.Stop();
        }

        if (bgmIrl != null)
        {
            if (gameboy) bgmIrl.Pause();
            else bgmIrl.UnPause();
        }
    }

    public void TutupPaksa()   // dipanggil saat jumpscare
    {
        terkunci = true;
        StopAllCoroutines();
        SedangMain = false;
        AturBgm(false);
        AturLevel(false);
        panelGameboy.gameObject.SetActive(false);
    }

    public static void UlangLevel()
    {
        if (instance == null)
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        else if (!instance.sibuk)
            instance.StartCoroutine(instance.MuatUlang());
    }

    private IEnumerator MuatUlang()
    {
        sibuk = true;
        SceneManager.SetActiveScene(gameObject.scene);
        yield return SceneManager.UnloadSceneAsync(level);
        yield return Muat();
        AturLevel(SedangMain);
        sibuk = false;
    }
}