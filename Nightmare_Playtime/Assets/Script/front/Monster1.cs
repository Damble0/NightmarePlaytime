using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.SceneManagement;
using UnityEngine;

public enum MonsterFase
{
    Stage1_Empty,
    Stage2_FarAway,
    Stage3_Close,
    Stage4_Jumpscare
}

public class Monster1 : MonoBehaviour
{
    [Header("Durasi Stage")]//durasi per fase stage untuk monster
    [SerializeField] private float Stage1Durasi =30f;
    [SerializeField] private float Stage2Durasi =20f;
    [SerializeField] private float Stage3minDurasi =30f;
    [SerializeField] private float Stage3maksDurasi =30f;

    [Header("Stage 3 LampuTerang")]
    [SerializeField] private float LampuTerang =3f; //jika monster disenterin 3 detik maka hilang
    
    [Header("Visual objek monster per stage")]//dibagian ini visual cue untuk monster perstage
    [SerializeField] private GameObject stage2Visual;
    [SerializeField] private GameObject stage3Visual;
    [SerializeField] private GameObject JumpscareVisual;

    public MonsterFase StageSekarang {get; private set;}
    public System.Action KenaJumspcare;
    public System.Action ResetBalikKeStage1;

    private float stageTimer;
    private LightControler Lampu;
    private float LampuTerangTimer;
    private bool disenterkan;

    public void initialize (LightControler lightControler){
        Lampu = lightControler;
        EnterStage(MonsterFase.Stage1_Empty);
    }

    public void Configure(float s1, float s2, float s3min, float s3max, float clearDelay){
        Stage1Durasi = s1;
        Stage2Durasi = s2;
        Stage3minDurasi = s3min;
        Stage3maksDurasi = s3max;
        LampuTerang = clearDelay;
    }

    private void update (){
        if (StageSekarang == MonsterFase.Stage4_Jumpscare)
        return;

        if (StageSekarang == MonsterFase.Stage3_Close && Lampu != null && Lampu.IsShine)
        {
            if (!disenterkan)
            {
                disenterkan = true;
                LampuTerangTimer = LampuTerang;
            }

            LampuTerangTimer -= Time.deltaTime;
            
            if(LampuTerangTimer <= 0f)
            {
                ResetBalikKeStage1();
                return;
            }
        }
        else
        {
            disenterkan = false;
        }

        stageTimer -= Time.deltaTime;
        if(stageTimer <= 0f)
        {
            FaseBerikut();
        }
    }

    private void EnterStage(MonsterFase fase)
    {
        StageSekarang = fase;

    }

    private void FaseBerikut()
    {
        
    }

      private void ResetToStage1()
    {
        ResetBalikKeStage1?.Invoke();
        EnterStage(MonsterFase.Stage1_Empty);
    }
}
