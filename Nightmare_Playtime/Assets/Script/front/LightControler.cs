using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using Unity.VisualScripting;
using UnityEditor.Callbacks;
using UnityEngine;

public class LightControler : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private KeyCode tombolSenter = KeyCode.F;
    [SerializeField] private bool bisaPakaiMouse = true;

    [Header("Cone Senter")]
    [SerializeField] private Transform titikSenter;
    [SerializeField] private float jangkauan = 8f;
    [SerializeField, Range(5f, 90f)] private float sudutCone = 30f;
    [SerializeField] private LayerMask penghalang;

    [Header("Visual (opsional)")]
    [SerializeField]private GameObject visualSenter;
    public bool IsShine{get; private set;}
    public Vector2 ArahSenter {get; private set; } = Vector2.right;

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
