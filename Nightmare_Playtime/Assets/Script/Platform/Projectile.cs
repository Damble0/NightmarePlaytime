using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float kecepatan = 15f;
    [SerializeField] private float umur = 3f;
    [SerializeField] private Rigidbody2D rb;

    private float arah = 1f;

    public void SetArah(float dir)
    {
        arah = dir;
        rb.velocity = new Vector2(arah * kecepatan, 0f);

        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * arah;
        transform.localScale = s;
    }
    private void Start()
    {
        Destroy(gameObject, umur);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) 
        return;

        Destroy(gameObject);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
