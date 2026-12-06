using UnityEngine;

[DefaultExecutionOrder(100)]   // jalan setelah kamera selesai mengikuti player
public class ParalaxControler : MonoBehaviour
{
    [SerializeField] private Camera kameraLevel;

    [Range(0.01f, 0.1f)]
    public float KecepatanParalax = 0.05f;

    private Transform cam;
    private Vector3 camStartPos;
    private GameObject[] lapisan;
    private Material[] objek;
    private float[] backspeed;
    private float palingJauh;

    void Start()
    {
        cam = kameraLevel.transform;
        camStartPos = cam.position;

        int backCount = transform.childCount;
        lapisan = new GameObject[backCount];
        objek = new Material[backCount];
        backspeed = new float[backCount];

        for (int i = 0; i < backCount; i++)
        {
            lapisan[i] = transform.GetChild(i).gameObject;
            objek[i] = lapisan[i].GetComponent<Renderer>().material;
        }

        HitungKecepatan();
    }

    private void HitungKecepatan()
    {
        foreach (var l in lapisan)
            palingJauh = Mathf.Max(palingJauh, l.transform.position.z - cam.position.z);

        for (int i = 0; i < lapisan.Length; i++)
        {
            float jarak = lapisan[i].transform.position.z - cam.position.z;
            // +1 supaya lapisan paling jauh tetap bergerak sedikit
            backspeed[i] = 1f - jarak / (palingJauh + 1f);
        }
    }

    void LateUpdate()
    {
        float distance = cam.position.x - camStartPos.x;
        transform.position = new Vector3(cam.position.x, transform.position.y, transform.position.z);

        for (int i = 0; i < lapisan.Length; i++)
        {
            float speed = backspeed[i] * KecepatanParalax;
            objek[i].SetTextureOffset("_MainTex", new Vector2(distance * speed, 0f));
        }
    }
}