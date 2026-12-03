using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float horizontal;
    private float cepat = 8f;
    private float lompatPower = 16f;
    private bool liatkanan = true;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;

    [Header("Serangan")]
    [SerializeField] private GameObject ProjectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float cooldownTembak = 10f;
    private float waktuTembakBerikutnya = 0f;

    // Update is called once per frame
    void Update()
{
    horizontal = Input.GetAxisRaw("Horizontal");

    if (Input.GetButtonDown("Jump"))
        Debug.Log("Jump ditekan, grounded: " + IsGrounded());

    if (Input.GetButtonDown("Jump") && IsGrounded())
    {
        rb.velocity = new Vector2(rb.velocity.x, lompatPower);
    }

    if (Input.GetButtonUp("Jump") && rb.velocity.y > 0f)
    {
        rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
    }

    if (Input.GetButtonDown("Fire1"))
        {
            Tembak();
        }

    terbalik();
}

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(horizontal * cepat, rb.velocity.y);
    }

    private void Tembak()
    {
        if (Time.time < waktuTembakBerikutnya)
        {
            float sisa  = waktuTembakBerikutnya - Time.time;
            Debug.Log("Cooldown: " + sisa.ToString("F1") + " detik lagi");
            return;
        }

        waktuTembakBerikutnya = Time.time + cooldownTembak;

        GameObject peluru = Instantiate(ProjectilePrefab, firePoint.position, Quaternion.identity);
        peluru.GetComponent<Projectile>().SetArah(liatkanan ? 1f : -1f);
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, 0.2f, groundLayer);
    }

    private void terbalik()
    {
        if (liatkanan && horizontal < 0f || !liatkanan && horizontal > 0f)
        {
            liatkanan = !liatkanan;
            Vector3 localscale = transform.localScale;
            localscale.x *= -1f;
            transform.localScale = localscale;
        }
    }

    private void ODrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, 0.2f);
    }
}
