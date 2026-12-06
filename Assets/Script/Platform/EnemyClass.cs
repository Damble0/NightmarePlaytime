using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemyClass : MonoBehaviour
{
    public Rigidbody2D rb;
    protected bool isFacingRight;
    [Header("Movement")]
    public float moveSpeed = 5f;


    [Header("GroundCheck")]
    public Transform groundCheckPos;
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.05f);
    public LayerMask groundLayer;
    bool isGround;

    [Header("Gravity")]
    public float baseGravity = 2f;
    [SerializeField] protected bool affectedbyGravity = true;

    // Platform-related variables (added for smoothness)
    public bool isOnPlatform = false;
    public Rigidbody2D platformRB;

    [SerializeField] protected Vector2 direction = Vector2.right;

    protected bool IsFalling()
    {
        return rb.velocity.y < 0f;
    }

    protected virtual void Update()
    {
        doBehaviour();
    }


    protected void Gravity() // Updated for floatiness
    {
        if (isOnPlatform)
        {
            rb.gravityScale = 50f;
        }
        else // Default
        {
            rb.gravityScale = baseGravity;
        }
    }

    protected virtual void FixedUpdate()
{
    doBehaviour();
}

    protected void GroundCheck()
    {
        if (Physics2D.OverlapBox(groundCheckPos.position, groundCheckSize, 0, groundLayer))
        {
            isGround = true;
        }
        else
        {
            isGround = false;
        }
    }

    protected virtual void doBehaviour()
    {
        return;
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(groundCheckPos.position, groundCheckSize);
    }

}