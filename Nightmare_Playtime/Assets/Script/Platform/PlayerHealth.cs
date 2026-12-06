using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int darahMaks = 3;
    [SerializeField] private Transform titikRespawn;       // kosong = pakai posisi awal player
    [SerializeField] private float kebalSetelahKena = 1f;

    private Rigidbody2D rb;
    private Vector3 posisiAwal;
    private float kebalSampai;
    private bool mati;

    public int Darah { get; private set; }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        posisiAwal = transform.position;
        Darah = darahMaks;
    }

    public void KunciMenang()
{
    mati = true;
}

    // dipanggil DeathZone, tetap kena walau sedang kebal
    public void Jatuh()
    {
        if (mati) return;

        Darah--;
        if (Darah <= 0) { Mati(); return; }

        rb.velocity = Vector2.zero;
        transform.position = titikRespawn != null ? titikRespawn.position : posisiAwal;
        kebalSampai = Time.time + kebalSetelahKena;
    }

    // dipanggil musuh dan peluru, tanpa teleport
    public void Kena()
    {
        if (mati || Time.time < kebalSampai) return;

        Darah--;
        kebalSampai = Time.time + kebalSetelahKena;
        if (Darah <= 0) Mati();
    }

    public void SetCheckpoint(Transform titik)
    {
        titikRespawn = titik;
    }

    private void Mati()
    {
        mati = true;
        Switcher.UlangLevel();
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Enemy")) Kena();
    }
}