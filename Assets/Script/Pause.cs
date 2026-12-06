using System.Collections;
using System.Collections.Generic;
using UnityEngine;
<<<<<<< HEAD
=======
using UnityEngine.SceneManagement;
>>>>>>> origin/fixed
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    public GameObject pause;

    [Header("UI")]
    public bool isPaused;
    public Button resume;
<<<<<<< HEAD
=======
    public Button mainMenu;
    public Slider volumeSlider;   // slider "Audio" (yang atas)

    [Header("Scene")]
    [SerializeField] private string namaSceneMainMenu = "MainMenu";
>>>>>>> origin/fixed

    void Start()
    {
        pause.SetActive(false);
        resume.onClick.AddListener(resumee);
<<<<<<< HEAD
    }
=======

        if (mainMenu != null)
            mainMenu.onClick.AddListener(KeMainMenu);

        if (volumeSlider != null)
        {
            float v = PlayerPrefs.GetFloat("volume", 1f);
            volumeSlider.value = v;
            AudioListener.volume = v;
            volumeSlider.onValueChanged.AddListener(UbahVolume);
        }
    }

>>>>>>> origin/fixed
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                resumee();
            }
            else
            {
                PauseStop();
            }
        }
    }

    public void PauseStop()
    {
        pause.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }
<<<<<<< HEAD
    
=======

>>>>>>> origin/fixed
    public void resumee()
    {
        pause.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }
<<<<<<< HEAD
}
=======

    public void KeMainMenu()
    {
        Time.timeScale = 1f;   // wajib, kalau tidak main menu ikut freeze
        isPaused = false;
        SceneManager.LoadScene(namaSceneMainMenu);
    }

    private void UbahVolume(float v)
    {
        AudioListener.volume = v;
        PlayerPrefs.SetFloat("volume", v);
    }
}
>>>>>>> origin/fixed
