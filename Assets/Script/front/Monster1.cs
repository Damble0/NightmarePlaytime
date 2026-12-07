using System;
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
    [Header("Durasi Stage")]
    [SerializeField] private float stage1Durasi = 30f;
    [SerializeField] private float stage2Durasi = 10f;
    [SerializeField] private float stage2Maks = 15f;
    [SerializeField] private float stage3MinDurasi = 10f;
    [SerializeField] private float stage3MaksDurasi = 10f;
    

    [Header("Senter")]
    [SerializeField] private Senter senter;
    [SerializeField] private float lamaDisenter = 3f;

    [Header("Visual per stage")]
    [SerializeField] private GameObject stage2Visual;
    [SerializeField] private GameObject stage3Visual;
    [SerializeField] private GameObject jumpscareVisual;

    [Header("SFX")]
    [SerializeField] private AudioSource sumberSuara;
    [SerializeField] private AudioClip sfxMasukStage2;   // monster muncul jauh
    [SerializeField] private AudioClip sfxMasukStage3;   // monster sudah dekat
    [SerializeField] private AudioClip sfxJumpscare;
    [SerializeField] private AudioClip sfxHilang;        // monster kabur kena senter

    public MonsterFase StageSekarang { get; private set; }
    public Action KenaJumpscare;
    public Action ResetBalikKeStage1;

    private float stageTimer;
    private float senterTimer;
    private SpriteRenderer stage3Sprite;

    private void Start()
    {
        stage3Sprite = stage3Visual.GetComponent<SpriteRenderer>();
        EnterStage(MonsterFase.Stage1_Empty);
    }

    public void Configure(float s1, float s2, float s3min, float s3max, float clearDelay)
    {
        stage1Durasi = s1;
        stage2Durasi = s2;
        stage3MinDurasi = s3min;
        stage3MaksDurasi = s3max;
        lamaDisenter = clearDelay;
    }

    private void Update()
    {
        if (StageSekarang == MonsterFase.Stage4_Jumpscare) return;

        // hanya fase 3 yang bisa disenter
        if (StageSekarang == MonsterFase.Stage3_Close && KenaSenter())
        {
            senter.Kedip();
            senterTimer += Time.deltaTime;

            if (senterTimer >= lamaDisenter) ResetKeStage1();
            return;   // hitungan jumpscare berhenti selama disenter
        }

        senterTimer = 0f;
        stageTimer -= Time.deltaTime;
        if (stageTimer <= 0f) FaseBerikut();
    }

    private bool KenaSenter()
    {
        if (senter == null || !senter.isActiveAndEnabled || !senter.Nyala) return false;

        Bounds area = stage3Sprite.bounds;
        Vector3 titik = senter.transform.position;
        titik.z = area.center.z;
        return area.Contains(titik);
    }

    private void FaseBerikut()
    {
        switch (StageSekarang)
        {
            case MonsterFase.Stage1_Empty: EnterStage(MonsterFase.Stage2_FarAway); break;
            case MonsterFase.Stage2_FarAway: EnterStage(MonsterFase.Stage3_Close); break;
            case MonsterFase.Stage3_Close: EnterStage(MonsterFase.Stage4_Jumpscare); break;
        }
    }

    private void EnterStage(MonsterFase fase)
    {
        StageSekarang = fase;
        senterTimer = 0f;

        stage2Visual.SetActive(fase == MonsterFase.Stage2_FarAway);
        stage3Visual.SetActive(fase == MonsterFase.Stage3_Close);
        jumpscareVisual.SetActive(fase == MonsterFase.Stage4_Jumpscare);

        switch (fase)
        {
            case MonsterFase.Stage1_Empty:
                stageTimer = stage1Durasi;
                break;

            case MonsterFase.Stage2_FarAway:
                stageTimer = UnityEngine.Random.Range(stage2Durasi, stage2Maks);
                MainkanSfx(sfxMasukStage2);
                break;

            case MonsterFase.Stage3_Close:
                stageTimer = UnityEngine.Random.Range(stage3MinDurasi, stage3MaksDurasi);
                MainkanSfx(sfxMasukStage3);
                break;

            case MonsterFase.Stage4_Jumpscare:
                MainkanSfx(sfxJumpscare);
                KenaJumpscare?.Invoke();
                break;
        }

        Debug.Log("Monster masuk " + fase);
    }

    private void MainkanSfx(AudioClip clip)
    {
        if (sumberSuara != null && clip != null)
            sumberSuara.PlayOneShot(clip);
    }

    // dipanggil untuk skript PengaturMonster untuk mengatur kapan monster ini muncul
    public void AturJedaStage1(float detik)
    {
    if (StageSekarang == MonsterFase.Stage1_Empty) stageTimer = detik;
    }

    private void ResetKeStage1()
    {
        EnterStage(MonsterFase.Stage1_Empty);
        MainkanSfx(sfxHilang);
        ResetBalikKeStage1?.Invoke();
    }
}