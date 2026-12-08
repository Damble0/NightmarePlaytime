using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ending : MonoBehaviour
{
    [Header("Referensi UI")]
    [SerializeField] private CanvasGroup layarPutih;
    [SerializeField] private CanvasGroup[] barisTeks;
    [SerializeField] private CanvasGroup judul;
    [SerializeField] private CanvasGroup subJudul;
    [SerializeField] private CanvasGroup petunjuk;

    [Header("Timing (detik)")]
    [SerializeField] private float jedaAwal = 0.8f;
    [SerializeField] private float durasiBaris = 2.4f;
    [SerializeField] private float fadeTeks = 0.7f;
    [SerializeField] private float jedaSebelumJudul = 0.4f;
    [SerializeField] private float tahanJudul = 6f;

    [Header("Kembali")]
    [SerializeField] private string sceneMenu = "MainMenu";
    [SerializeField] private bool kembaliOtomatis = true;
    [SerializeField] private float jedaKembali = 20f;

    private bool bisaKlik;

    private IEnumerator Start()
    {
        layarPutih.alpha = 1f;
        foreach (CanvasGroup b in barisTeks) b.alpha = 0f;
        judul.alpha = 0f;
        if (subJudul != null) subJudul.alpha = 0f;
        petunjuk.alpha = 0f;

        yield return new WaitForSecondsRealtime(jedaAwal);

        foreach (CanvasGroup b in barisTeks)
        {
            yield return Fade(b, 0f, 1f, fadeTeks);
            yield return new WaitForSecondsRealtime(durasiBaris);
            yield return Fade(b, 1f, 0f, fadeTeks);
        }

        yield return new WaitForSecondsRealtime(jedaSebelumJudul);
        yield return Fade(judul, 0f, 1f, 1.2f);
        if (subJudul != null) yield return Fade(subJudul, 0f, 1f, 0.8f);

        yield return new WaitForSecondsRealtime(tahanJudul);
        yield return Fade(petunjuk, 0f, 1f, 0.6f);

        bisaKlik = true;
        if (kembaliOtomatis) Invoke(nameof(KeMenu), jedaKembali);
    }

    private void Update()
    {
        if (bisaKlik && Input.anyKeyDown) KeMenu();
    }

    private IEnumerator Fade(CanvasGroup g, float dari, float ke, float durasi)
    {
        for (float t = 0f; t < durasi; t += Time.unscaledDeltaTime)
        {
            g.alpha = Mathf.Lerp(dari, ke, t / durasi);
            yield return null;
        }
        g.alpha = ke;
    }

    public void KeMenu()
    {
        SceneManager.LoadScene(sceneMenu);
    }
}