using UnityEngine;

public class Enemy2 : EnemyClass
{
    [Header("Deteksi")]
    [SerializeField] private float jarakDeteksi = 8f;

    [Header("Serangan")]
    [SerializeField] private GameObject peluruPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float ukuranPeluru = 0.3f;
    [SerializeField] private float waktuBidik = 0.5f;
    [SerializeField] private float cooldownTembak = 2f;

    private Transform player;
    private float timer;

    private void Start()
    {
        GameObject obj = GameObject.FindGameObjectWithTag("Player");
        if (obj != null) player = obj.transform;
        else Debug.LogError("Tidak ada object dengan tag Player!");

        timer = waktuBidik;
    }

    protected override void doBehaviour()
    {
        if (affectedbyGravity) Gravity();

        // diam, hanya ikut platform kalau ada
        float platformX = (isOnPlatform && platformRB != null) ? platformRB.velocity.x : 0f;
        rb.velocity = new Vector2(platformX, rb.velocity.y);

        if (player == null) return;

        if (!BisaLihatPlayer())
        {
            timer = waktuBidik;   // bidik ulang kalau player keluar jangkauan
            return;
        }

        HadapPlayer();

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Tembak();
            timer = cooldownTembak;
        }
    }

    private bool BisaLihatPlayer()
    {
        if (Vector2.Distance(transform.position, player.position) > jarakDeteksi) return false;

        // terhalang tembok/tanah atau tidak
        return !Physics2D.Linecast(firePoint.position, player.position, groundLayer);
    }

    private void HadapPlayer()
    {
        float selisih = player.position.x - transform.position.x;

        if (selisih * direction.x < 0f)
        {
            direction.x *= -1f;
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
        }
    }

    private void Tembak()
    {
        Vector2 arah = (player.position - firePoint.position).normalized;
        GameObject peluru = Instantiate(peluruPrefab, firePoint.position, Quaternion.identity);
        peluru.GetComponent<EnemyProjectile>().SetArah(arah);
        peluru.transform.localScale = Vector3.one * ukuranPeluru;
    }

    protected override void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, jarakDeteksi);
    }
}