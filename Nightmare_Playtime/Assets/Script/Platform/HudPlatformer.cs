using UnityEngine;
using UnityEngine.UI;

public class HUDPlatformer : MonoBehaviour
{
    [Header("Darah")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image gambarDarah;
    [SerializeField] private Sprite[] spriteDarah;   // urutan: 0, 1, 2, 3 darah

    [Header("Progress")]
    [SerializeField] private Slider progressBar;
    [SerializeField] private Transform player;
    [SerializeField] private Transform titikAwal;
    [SerializeField] private Transform titikFinish;

    private void Update()
    {
        int index = Mathf.Clamp(playerHealth.Darah, 0, spriteDarah.Length - 1);
        gambarDarah.sprite = spriteDarah[index];

        progressBar.value = Mathf.InverseLerp(titikAwal.position.x, titikFinish.position.x, player.position.x);
    }
}