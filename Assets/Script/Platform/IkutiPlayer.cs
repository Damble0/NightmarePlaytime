using UnityEngine;

public class IkutPlayer : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Vector2 offset = new Vector2(0f, 1f);
    [SerializeField] private float kehalusan = 8f;

    private void LateUpdate()
    {
        if (player == null) return;

        Vector3 target = new Vector3(player.position.x + offset.x,
                                     player.position.y + offset.y,
                                     transform.position.z);

        transform.position = Vector3.Lerp(transform.position, target, kehalusan * Time.deltaTime);
    }
}