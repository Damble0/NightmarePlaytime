using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float kecepatan = 8f;
    [SerializeField] private float umur = 3f;
    [SerializeField] private LayerMask groundLayer;

    public void SetArah(Vector2 arah)
    {
        GetComponent<Rigidbody2D>().velocity = arah * kecepatan;
        transform.right = arah;
        Destroy(gameObject, umur);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player kena tembak!");   // nanti ganti dengan damage
            Destroy(gameObject);
        }
        else if ((groundLayer.value & (1 << other.gameObject.layer)) != 0)
        {
            Destroy(gameObject);
        }
    }
}