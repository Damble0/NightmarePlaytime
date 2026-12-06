using UnityEngine;

public class FinishZone : MonoBehaviour
{
    private bool selesai;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (selesai) return;

        PlayerMovement gerak = other.GetComponentInParent<PlayerMovement>();
        if (gerak == null) return;   // bukan player
        selesai = true;

        gerak.enabled = false;

        Rigidbody2D rb = other.GetComponentInParent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.simulated = false;
        }

        if (Wincon.instance != null) Wincon.instance.Menang();
        else Debug.Log("Menang! (kamu Play dari Prototype, Wincon ada di Irl)");
    }
}