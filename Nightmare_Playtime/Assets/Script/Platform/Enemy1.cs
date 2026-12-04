using UnityEngine;

public class Enemy1 : EnemyClass
{
    protected float horizontalMovement;

    protected override void doBehaviour()
    {
        GroundCheck();

        if (affectedbyGravity)
        {
            Gravity();
        }

        Move();
        ChangeDirection();   // cek tepi jurang SEBELUM set velocity, supaya arah langsung terbaru

        // Kalau berdiri di platform yang bergerak, ikut gerak platformnya (tidak menumpuk tiap frame)
        float platformX = (isOnPlatform && platformRB != null) ? platformRB.velocity.x : 0f;

        rb.velocity = new Vector2(horizontalMovement * moveSpeed + platformX, rb.velocity.y);
    }

    protected void Move()
    {
        horizontalMovement = direction.x;
    }

    private bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheckPos.position, 0.2f, groundLayer);
    }
    private void ChangeDirection()
    {
        // Tidak ada tanah di depan kaki = sudah di tepi jurang
        bool noGroundAhead = !Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0f, groundLayer);

        

        if (!IsFalling() && noGroundAhead)
        {
            direction.x *= -1f;
            horizontalMovement = direction.x;   // update dulu, karena Flip() membaca nilai ini
            Flip();                             // sprite + groundCheckPos pindah ke sisi depan yang baru
        }
    }

    protected void Flip()
    {
        if ((isFacingRight && horizontalMovement < 0f) || (!isFacingRight && horizontalMovement > 0f))
        {
            isFacingRight = !isFacingRight;
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
        }
    }
}
