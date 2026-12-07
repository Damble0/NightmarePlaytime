using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PengaturMonster : MonoBehaviour
{
    [SerializeField] private Monster1[] monster;

    [Header("Fase 1: jeda sebelum monster muncul (detik)")]
    [SerializeField] private float jedaMin = 20f;
    [SerializeField] private float jedaMaks = 30f;

    private IEnumerator Start()
    {
        yield return null;   // tunggu semua Monster1 selesai Start()

        // acak siapa yang duluan
        List<Monster1> urutan = new List<Monster1>();
        foreach (Monster1 m in monster)
            if (m != null) urutan.Add(m);

        for (int i = urutan.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (urutan[i], urutan[j]) = (urutan[j], urutan[i]);
        }

        // jadwal: tiap monster muncul setelah monster sebelumnya + jeda acak
        float waktu = 0f;
        foreach (Monster1 m in urutan)
        {
            waktu += Random.Range(jedaMin, jedaMaks);
            m.AturJedaStage1(waktu);

            // kalau monster ini kabur kena senter, dia balik ke fase 1 dengan jeda acak baru
            Monster1 salinan = m;
            m.ResetBalikKeStage1 += () => salinan.AturJedaStage1(Random.Range(jedaMin, jedaMaks));

            Debug.Log(m.name + " muncul pertama kali sekitar detik ke-" + waktu.ToString("F0"));
        }
    }
}