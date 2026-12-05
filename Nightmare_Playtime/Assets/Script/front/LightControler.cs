using UnityEngine;

public class LightControler : MonoBehaviour
{
    [SerializeField] private float durasiNyala = 5f;
    [SerializeField] private float cooldown = 3f;   // set 0 kalau tidak mau jeda

    private SpriteMask mask;
    private float sisaNyala;
    private float bisaNyalaLagi;

    public bool Nyala { get; private set; }

    private void Awake()
    {
        mask = GetComponent<SpriteMask>();
        mask.enabled = false;
    }

    private void Update()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        pos.z = 0f;
        transform.position = pos;

        if (Input.GetKeyDown(KeyCode.F) && !Nyala && Time.time >= bisaNyalaLagi)
        {
            Nyala = true;
            sisaNyala = durasiNyala;
        }

        if (Nyala)
        {
            sisaNyala -= Time.deltaTime;

            if (sisaNyala <= 0f)
            {
                Nyala = false;
                bisaNyalaLagi = Time.time + cooldown;
            }
        }

        mask.enabled = Nyala;
    }
}