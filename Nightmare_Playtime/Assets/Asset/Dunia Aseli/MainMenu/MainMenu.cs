using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string namaSceneGame = "Irl";
    [SerializeField] private CanvasGroup fade;
    [SerializeField] private float durasiFade = 0.8f;
    [SerializeField] private GameObject[] semuaPanel;   // Setting, Tutorial, Credit

    private bool sedangPindah;

    private void Start()
    {
        Time.timeScale = 1f;
        fade.alpha = 0f;
        fade.blocksRaycasts = false;
        TutupSemua();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) TutupSemua();
    }

    public void Mulai()
    {
        if (!sedangPindah) StartCoroutine(PindahScene());
    }

    private IEnumerator PindahScene()
    {
        sedangPindah = true;
        fade.blocksRaycasts = true;

        AsyncOperation op = SceneManager.LoadSceneAsync(namaSceneGame);
        op.allowSceneActivation = false;

        for (float t = 0f; t < durasiFade; t += Time.unscaledDeltaTime)
        {
            fade.alpha = t / durasiFade;
            yield return null;
        }
        fade.alpha = 1f;

        while (op.progress < 0.9f) yield return null;
        op.allowSceneActivation = true;
    }

    public void BukaPanel(GameObject panel)
    {
        TutupSemua();
        panel.SetActive(true);
    }

    public void TutupSemua()
    {
        foreach (GameObject p in semuaPanel) p.SetActive(false);
    }

    public void Keluar()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}