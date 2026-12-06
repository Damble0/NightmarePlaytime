using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int darahMaks = 2;

    private int darah;
    private SpriteRenderer sprite;
    private bool mati;

    private void Awake()
    {
        darah = darahMaks;
        sprite = GetComponentInChildren<SpriteRenderer>();
    }

    public void TerimaDamage(int jumlah)
    {
        if (mati) return;

        darah -= jumlah;

        if (darah <= 0)
        {
            mati = true;
            Destroy(gameObject);
        }
        else if (sprite != null)
        {
            StopAllCoroutines();
            StartCoroutine(Kedip());
        }
    }

    private IEnumerator Kedip()
    {
        sprite.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sprite.color = Color.white;
    }
}