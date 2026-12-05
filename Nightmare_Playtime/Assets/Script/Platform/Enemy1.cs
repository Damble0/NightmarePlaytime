using UnityEngine;

public class Enemy1 : EnemyClass
{
    private Collider2D bodyCollider;

    private void Awake()
    {
        bodyCollider = GetComponent<Collider2D>();
    }

    protected override void doBehaviour()
    {
        GroundCheck();

        if (affectedbyGravity)
        {
            Gravity();
        }

        CheckLedge();

        float platformX = (isOnPlatform && platformRB != null) ? platformRB.velocity.x : 0f;
        rb.velocity = new Vector2(direction.x * moveSpeed + platformX, rb.velocity.y);
    }

    private void CheckLedge()
    {
        // Jangan balik arah kalau badan enemy belum napak (misal masih jatuh saat spawn)
        if (!bodyCollider.IsTouchingLayers(groundLayer)) return;

        bool groundAhead = Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0f, groundLayer);

        if (!groundAhead)
        {
            TurnAround();
        }
    }

    private void TurnAround()
    {
        direction.x *= -1f;

        Vector3 ls = transform.localScale;
        ls.x *= -1f;
        transform.localScale = ls;   // GroundCheck (child) ikut pindah ke sisi depan
    }
}