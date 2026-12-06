using UnityEngine;

public class Kamera : MonoBehaviour
{
    [SerializeField] private SpriteRenderer background;
    [SerializeField] private float kecepatan = 10f;
    [SerializeField] private Camera kameraLevel;

    [Range(0.05f, 0.5f)]
    [SerializeField] private float areaTepi = 0.25f;   // 25% sisi kiri dan kanan layar

    private Camera cam;

    private void Start()
    {
        cam = GetComponent<Camera>();
    }

    private void LateUpdate()
    {
        float mouseX = Mathf.Clamp01(Input.mousePosition.x / Screen.width);
        float arah = 0f;

        // makin dekat ke ujung, makin cepat
        if (mouseX < areaTepi)
            arah = -(areaTepi - mouseX) / areaTepi;
        else if (mouseX > 1f - areaTepi)
            arah = (mouseX - (1f - areaTepi)) / areaTepi;

        Vector3 pos = transform.position;
        pos.x += arah * kecepatan * Time.deltaTime;

        // batasi supaya tidak keluar dari background
        float setengahLebar = cam.orthographicSize * cam.aspect;
        float min = background.bounds.min.x + setengahLebar;
        float max = background.bounds.max.x - setengahLebar;
        pos.x = min < max ? Mathf.Clamp(pos.x, min, max) : background.bounds.center.x;

        transform.position = pos;
    }
}