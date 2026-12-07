using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Jam : MonoBehaviour
{
    [SerializeField] private TMP_Text teksWaktu;
    [SerializeField] private GameObject jumpscare;
    [SerializeField] private AudioSource suaraJumpscare;   // boleh dikosongkan karena dipake di script lain
    [SerializeField] private float durasiMenit = 7f;
    [SerializeField] private float lamaJumpscare = 3f;

    private float sisaWaktu;
    private bool selesai;

    private void Start()
    {
        Time.timeScale = 1f;
        sisaWaktu = durasiMenit * 60f;
        jumpscare.SetActive(false);
        Tampilkan();
    }

    private void Update()
    {
        if (selesai) return;

        sisaWaktu = Mathf.Max(sisaWaktu - Time.deltaTime, 0f);
        Tampilkan();

        if (sisaWaktu <= 0f)
        {
            selesai = true;
            StartCoroutine(Jumpscare());
        }
    }

    private void Tampilkan()
    {
        int total = Mathf.CeilToInt(sisaWaktu);
        teksWaktu.text = string.Format("{0:00}:{1:00}", total / 60, total % 60);
    }

    private IEnumerator Jumpscare()
    {
        jumpscare.SetActive(true);
        if (suaraJumpscare != null) suaraJumpscare.Play();

        Time.timeScale = 0f;   // monster dan player berhenti
        yield return new WaitForSecondsRealtime(lamaJumpscare);
        Time.timeScale = 1f;

        SceneManager.LoadScene(gameObject.scene.name);   // ulang dari awal
    }
}