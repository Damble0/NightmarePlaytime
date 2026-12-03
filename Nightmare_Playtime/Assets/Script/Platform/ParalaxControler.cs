using UnityEngine;

public class ParalaxControler : MonoBehaviour
{
    Transform cam;
    Vector3 camStartPos;
    float distance;

    GameObject[] Paralax;
    Material[] objek;
    float[] backspeed;
    float PalingJauh;

    [Range(0.01f, 0.1f)]
    public float KecepatanParalax = 0.05f;

    void Start()
    {
        cam = Camera.main.transform;
        camStartPos = cam.position;

        int backCount = transform.childCount;
        objek = new Material[backCount];
        Paralax = new GameObject[backCount];
        backspeed = new float[backCount];   // <-- ini yang kurang

        for (int i = 0; i < backCount; i++)
        {
            Paralax[i] = transform.GetChild(i).gameObject;
            objek[i] = Paralax[i].GetComponent<Renderer>().material;
        }
        backspeedkalkulasi(backCount);
    }

    void backspeedkalkulasi(int backCount)
    {
        for (int i = 0; i < backCount; i++)
        {
            float jarak = Paralax[i].transform.position.z - cam.position.z;
            if (jarak > PalingJauh)
            {
                PalingJauh = jarak;
            }
        }

        for (int i = 0; i < backCount; i++)
        {
            float jarak = Paralax[i].transform.position.z - cam.position.z;
            backspeed[i] = 1 - jarak / PalingJauh;
        }
    }

    private void LateUpdate()
    {
        distance = cam.position.x - camStartPos.x;
        transform.position = new Vector3(cam.position.x, transform.position.y, 0);

        for (int i = 0; i < Paralax.Length; i++)
        {
            float speed = backspeed[i] * KecepatanParalax;
            objek[i].SetTextureOffset("_MainTex", new Vector2(distance, 0) * speed);
        }
    }
}