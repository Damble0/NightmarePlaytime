using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Follow")]
    [SerializeField] private Vector2 offset = new Vector2(0f, 1f);
    [SerializeField] private float smoothTime = 0.15f;   // makin kecil = makin kaku/cepat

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

    private void Start()
    {
        // Langsung snap ke player biar nggak "meluncur" di awal game
        if (target != null)
        {
            Vector3 p = target.position;
            transform.position = new Vector3(p.x + offset.x, p.y + offset.y, transform.position.z);
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Arah hadap dibaca dari scale.x player (sama seperti fungsi terbalik())
        float targetLookAhead = useLookAhead ? Mathf.Sign(target.localScale.x) * lookAheadDistance : 0f;
        currentLookAhead = Mathf.SmoothDamp(currentLookAhead, targetLookAhead, ref lookAheadVelocity, lookAheadSmooth);

        Vector3 desired = new Vector3(
            target.position.x + offset.x + currentLookAhead,
            target.position.y + offset.y,
            transform.position.z);

        Vector3 next = Vector3.SmoothDamp(transform.position, desired, ref velocity, smoothTime);

        if (useBounds)
        {
            next.x = Mathf.Clamp(next.x, minBounds.x, maxBounds.x);
            next.y = Mathf.Clamp(next.y, minBounds.y, maxBounds.y);
        }

        transform.position = next;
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
