using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float kecepatan = 10f;
    public float umur = 3f;
    private float arah = 1f;

    [Header("Ukuran")]
    [SerializeField] private float ukuran = 0.5f; // 1 = ukuran asli, 0.5 = setengah

    [Header("Juice")]
    [SerializeField] private float goyangKekuatan = 0.12f;
    [SerializeField] private float goyangDurasi = 0.12f;

    void Awake()
    {
        transform.localScale *= ukuran;
    }

    public void SetArah(float dir)
    {
        arah = dir;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * dir;
        transform.localScale = s;
    }

    void Start()
    {
        Destroy(gameObject, umur);
    }

    void Update()
    {
        transform.Translate(Vector3.right * arah * kecepatan * Time.deltaTime, Space.World);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) return;
        if (other.isTrigger) return;

        EnemyHealth musuh = other.GetComponentInParent<EnemyHealth>();
        if (musuh != null)
        {
            musuh.TerimaDamage(1);
            CameraFollow.Goyang(goyangKekuatan, goyangDurasi);
        }

        Destroy(gameObject);
    }
}