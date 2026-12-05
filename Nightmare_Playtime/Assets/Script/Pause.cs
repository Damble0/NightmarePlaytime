using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Pause : MonoBehaviour
{
    public GameObject pause;

    [Header("UI")]
    public bool isPaused;
    public Button resume;

    void Start()
    {
        pause.SetActive(false);
        resume.onClick.AddListener(resumee);
    }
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
    
    public void resumee()
    {
        pause.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }
}
