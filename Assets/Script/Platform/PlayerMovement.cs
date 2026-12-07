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
    [SerializeField] private float groundRadius = 0.2f;

    [Header("Animasi")]
    [SerializeField] private Animator anim;

    [Header("Serangan")]
    [SerializeField] private GameObject ProjectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float cooldownTembak = 0.6f;
    private float waktuTembakBerikutnya = 0f;

    private void Awake()
    {
        if (anim == null) anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        bool grounded = IsGrounded();

        if (Input.GetButtonDown("Jump") && grounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, lompatPower);
            grounded = false;   // langsung dianggap di udara, animasi Jump mulai bersih
        }

        if (Input.GetButtonUp("Jump") && rb.velocity.y > 0f)
        {
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y * 0.5f);
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            Tembak();
        }

        if (anim != null)
        {
            anim.SetFloat("Run", Mathf.Abs(horizontal));
            anim.SetBool("Ditanah", grounded);
        }

        terbalik();
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(horizontal * cepat, rb.velocity.y);
    }

    private void Tembak()
    {
        if (Time.time < waktuTembakBerikutnya) return;

        waktuTembakBerikutnya = Time.time + cooldownTembak;

        if (anim != null) anim.SetTrigger("Nyerang");

        GameObject peluru = Instantiate(ProjectilePrefab, firePoint.position, Quaternion.identity);
        peluru.GetComponent<Projectile>().SetArah(liatkanan ? 1f : -1f);
    }

    private bool IsGrounded()
    {
        // saat masih naik, jangan dianggap di tanah (mencegah Ditanah berkedip)
        if (rb.velocity.y > 0.1f) return false;

        return Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer);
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

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
    }
}