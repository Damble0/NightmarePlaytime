using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth hp = other.GetComponentInParent<PlayerHealth>();
        if (hp != null) hp.Jatuh();
    }
}