using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Paralax : MonoBehaviour
{
    Material objek;
    float panjang;

    [Range(0f, 0.5f )]
    public float speed = 0.2f;
    // Start is called before the first frame update
    void Start()
    {
        objek = GetComponent<Renderer>().material;
    }

    // Update is called once per frame
    void Update()
    {
        panjang += Time.deltaTime;
        objek.SetTextureOffset("_MainTex", Vector2.right * panjang);
    }
}
