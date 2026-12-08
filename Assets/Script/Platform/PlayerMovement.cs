using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float horizontal;
    private float cepat = 8f;
    private float lompatPower = 16f;
    private bool liatkanan = true;

    [SerializeField] private Rigidbody2D rb;

    [Header("Ground Check (kotak)")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Vector2 groundSize = new Vector2(0.6f, 0.1f);

    [Header("Rasa Lompat")]
    [SerializeField] private float coyoteTime = 0.1f;
    [SerializeField] private float jumpBuffer = 0.12f;

    [Header("Animasi")]
    [SerializeField] private Animator anim;

    [Header("Serangan")]
    [SerializeField] private GameObject ProjectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float cooldownTembak = 0.6f;
    private float waktuTembakBerikutnya = 0f;

    private float coyoteCounter;
    private float bufferCounter;

    private void Awake()
    {
        if (anim == null) anim = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");
        bool grounded = IsGrounded();

        // coyote: masih dianggap di tanah sebentar setelah jatuh dari tepi
        if (grounded) coyoteCounter = coyoteTime;
        else coyoteCounter -= Time.deltaTime;

        // buffer: ingat tombol lompat yang ditekan sedikit sebelum mendarat
        if (Input.GetButtonDown("Jump")) bufferCounter = jumpBuffer;
        else bufferCounter -= Time.deltaTime;

        if (bufferCounter > 0f && coyoteCounter > 0f)
        {
            rb.velocity = new Vector2(rb.velocity.x, lompatPower);
            bufferCounter = 0f;
            coyoteCounter = 0f;
            grounded = false;   // animasi Jump mulai bersih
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

        return Physics2D.OverlapBox(groundCheck.position, groundSize, 0f, groundLayer);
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
        Gizmos.DrawWireCube(groundCheck.position, groundSize);
    }
}