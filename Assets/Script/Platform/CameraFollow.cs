using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public static CameraFollow instance;

    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Follow")]
    [SerializeField] private Vector2 offset = new Vector2(0f, 1f);
    [SerializeField] private float smoothTime = 0.15f;

    [Header("Look Ahead (kamera sedikit di depan arah hadap)")]
    [SerializeField] private bool useLookAhead = true;
    [SerializeField] private float lookAheadDistance = 2f;
    [SerializeField] private float lookAheadSmooth = 0.3f;

    [Header("Batas Kamera (opsional)")]
    [SerializeField] private bool useBounds = false;
    [SerializeField] private Vector2 minBounds = new Vector2(-50f, -50f);
    [SerializeField] private Vector2 maxBounds = new Vector2(50f, 50f);

    private Vector3 velocity;
    private float currentLookAhead;
    private float lookAheadVelocity;

    private Vector3 posisiDasar;
    private float goyangKekuatan;
    private float goyangDurasi;
    private float goyangWaktu;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        if (target != null)
        {
            Vector3 p = target.position;
            transform.position = new Vector3(p.x + offset.x, p.y + offset.y, transform.position.z);
        }

        posisiDasar = transform.position;
    }

    // dipanggil dari mana saja: CameraFollow.Goyang(0.2f, 0.15f);
    public static void Goyang(float kekuatan, float durasi)
    {
        if (instance == null) return;

        instance.goyangKekuatan = Mathf.Max(instance.goyangKekuatan, kekuatan);
        instance.goyangDurasi = Mathf.Max(instance.goyangDurasi, durasi);
        instance.goyangWaktu = Mathf.Max(instance.goyangWaktu, durasi);
    }

    private void LateUpdate()
    {
        if (target == null) return;

        float targetLookAhead = useLookAhead ? Mathf.Sign(target.localScale.x) * lookAheadDistance : 0f;
        currentLookAhead = Mathf.SmoothDamp(currentLookAhead, targetLookAhead, ref lookAheadVelocity, lookAheadSmooth);

        Vector3 desired = new Vector3(
            target.position.x + offset.x + currentLookAhead,
            target.position.y + offset.y,
            posisiDasar.z);

        Vector3 next = Vector3.SmoothDamp(posisiDasar, desired, ref velocity, smoothTime);

        if (useBounds)
        {
            next.x = Mathf.Clamp(next.x, minBounds.x, maxBounds.x);
            next.y = Mathf.Clamp(next.y, minBounds.y, maxBounds.y);
        }

        posisiDasar = next;

        // goyang: offset acak yang makin mengecil, tidak mengganggu posisi dasar
        Vector3 goyang = Vector3.zero;
        if (goyangWaktu > 0f && goyangDurasi > 0f)
        {
            goyangWaktu -= Time.deltaTime;

            float sisa = Mathf.Clamp01(goyangWaktu / goyangDurasi);
            Vector2 acak = Random.insideUnitCircle * (goyangKekuatan * sisa);
            goyang = new Vector3(acak.x, acak.y, 0f);

            if (goyangWaktu <= 0f)
            {
                goyangWaktu = 0f;
                goyangKekuatan = 0f;
                goyangDurasi = 0f;
            }
        }

        transform.position = next + goyang;
    }

    private void OnDrawGizmosSelected()
    {
        if (!useBounds) return;
        Gizmos.color = Color.yellow;
        Vector3 center = (minBounds + maxBounds) / 2f;
        Vector3 size = maxBounds - minBounds;
        Gizmos.DrawWireCube(center, size);
    }
}