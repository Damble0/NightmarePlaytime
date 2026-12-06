using UnityEngine;

public class Enemy3 : EnemyClass
{
    private enum State { Patroli, Ancang, Dash, Kembali }

    [Header("Patroli")]
    [SerializeField] private float jarakPatroli = 4f;
    [SerializeField] private float jarakCekTembok = 0.3f;

    [Header("Deteksi")]
    [SerializeField] private float jarakDeteksi = 7f;

    [Header("Dash")]
    [SerializeField] private float waktuAncang = 0.6f;
    [SerializeField] private float kecepatanDash = 18f;
    [SerializeField] private float durasiDash = 0.4f;
    [SerializeField] private float cooldownDash = 3f;

    private State state = State.Patroli;
    private Transform player;
    private Collider2D bodyCollider;
    private Vector2 posisiAwal;
    private Vector2 arahDash;
    private float timer;
    private float dashBerikutnya;

    private void Start()
    {
        bodyCollider = GetComponent<Collider2D>();
        posisiAwal = rb.position;
        affectedbyGravity = false;
        rb.gravityScale = 0f;

        GameObject obj = GameObject.FindGameObjectWithTag("Player");
        if (obj != null) player = obj.transform;
    }

    protected override void doBehaviour()
    {
        timer -= Time.deltaTime;

        switch (state)
        {
            case State.Patroli:
                Patroli();
                CobaSerang();
                break;

            case State.Ancang:
                rb.velocity = Vector2.zero;
                if (player != null) Hadap(player.position.x - transform.position.x);

                if (timer <= 0f)
                {
                    // arah dikunci di sini, jadi player masih bisa menghindar
                    arahDash = player != null
                        ? ((Vector2)(player.position - transform.position)).normalized
                        : direction;
                    state = State.Dash;
                    timer = durasiDash;
                }
                break;

            case State.Dash:
                rb.velocity = arahDash * kecepatanDash;
                if (timer <= 0f) SelesaiDash();
                break;

            case State.Kembali:
                Kembali();
                break;
        }
    }

    private void Patroli()
    {
        float selisih = rb.position.x - posisiAwal.x;
        bool lewatBatas = (selisih >= jarakPatroli && direction.x > 0f) ||
                          (selisih <= -jarakPatroli && direction.x < 0f);

        float panjang = bodyCollider.bounds.extents.x + jarakCekTembok;
        bool adaTembok = Physics2D.Raycast(bodyCollider.bounds.center,
                                           new Vector2(direction.x, 0f), panjang, groundLayer);

        if (lewatBatas || adaTembok) Balik();
        else Hadap(direction.x);

        rb.velocity = new Vector2(direction.x * moveSpeed, 0f);
    }

    private void CobaSerang()
    {
        if (player == null || Time.time < dashBerikutnya) return;
        if (Vector2.Distance(transform.position, player.position) > jarakDeteksi) return;
        if (Physics2D.Linecast(transform.position, player.position, groundLayer)) return;

        state = State.Ancang;
        timer = waktuAncang;
    }

    private void SelesaiDash()
    {
        rb.velocity = Vector2.zero;
        dashBerikutnya = Time.time + cooldownDash;
        state = State.Kembali;
        timer = 3f;   // batas waktu balik, jaga-jaga kalau nyangkut
    }

    private void Kembali()
    {
        Vector2 arah = posisiAwal - rb.position;

        if (arah.magnitude < 0.2f)
        {
            state = State.Patroli;
            return;
        }

        if (timer <= 0f)
        {
            posisiAwal = rb.position;   // nyangkut, patroli dari sini saja
            state = State.Patroli;
            return;
        }

        Hadap(arah.x);
        rb.velocity = arah.normalized * moveSpeed;
    }

    private void Balik()
    {
        direction.x *= -1f;
        Vector3 ls = transform.localScale;
        ls.x *= -1f;
        transform.localScale = ls;
    }

    private void Hadap(float x)
    {
        if (x * direction.x < 0f) Balik();
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (state != State.Dash) return;

        if (col.gameObject.CompareTag("Player"))
            Debug.Log("Player kena dash!");   // nanti ganti dengan damage

        SelesaiDash();
    }

    protected override void OnDrawGizmos()
    {
        Vector3 pusat = Application.isPlaying ? (Vector3)posisiAwal : transform.position;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, jarakDeteksi);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(pusat + Vector3.left * jarakPatroli, pusat + Vector3.right * jarakPatroli);
    }
}