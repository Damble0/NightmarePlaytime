using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int darahMaks = 3;
    [SerializeField] private Transform titikRespawn;
    [SerializeField] private float kebalSetelahKena = 1f;

    [Header("Juice")]
    [SerializeField] private float goyangKenaKekuatan = 0.25f;
    [SerializeField] private float goyangKenaDurasi = 0.18f;
    [SerializeField] private float goyangJatuhKekuatan = 0.35f;
    [SerializeField] private float goyangJatuhDurasi = 0.28f;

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

    public void Jatuh()
    {
        if (mati) return;

        Darah--;
        CameraFollow.Goyang(goyangJatuhKekuatan, goyangJatuhDurasi);

        if (Darah <= 0) { Mati(); return; }

        rb.velocity = Vector2.zero;
        transform.position = titikRespawn != null ? titikRespawn.position : posisiAwal;
        kebalSampai = Time.time + kebalSetelahKena;
    }

    public void Kena()
    {
        if (mati || Time.time < kebalSampai) return;

        Darah--;
        CameraFollow.Goyang(goyangKenaKekuatan, goyangKenaDurasi);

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

    private void OnCollisionEnter2D(Collision2D obj)
    {
        if (obj.gameObject.CompareTag("Enemy")) Kena();
    }
}