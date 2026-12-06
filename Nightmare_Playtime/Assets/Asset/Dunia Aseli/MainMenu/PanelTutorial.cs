using UnityEngine;
using UnityEngine.UI;

public class PanelTutorial : MonoBehaviour
{
    [SerializeField] private Image gambar;
    [SerializeField] private Sprite[] halaman;
    [SerializeField] private GameObject tombolKembali;
    [SerializeField] private GameObject tombolLanjut;

    private int index;

    private void OnEnable()
    {
        index = 0;
        Tampil();
    }

    public void Lanjut()
    {
        index = Mathf.Min(index + 1, halaman.Length - 1);
        Tampil();
    }

    public void Kembali()
    {
        index = Mathf.Max(index - 1, 0);
        Tampil();
    }

    private void Tampil()
    {
        gambar.sprite = halaman[index];
        tombolKembali.SetActive(index > 0);
        tombolLanjut.SetActive(index < halaman.Length - 1);
    }
}