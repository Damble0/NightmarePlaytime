using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Transisi : MonoBehaviour
{
    public Animator transition;
    public float transi = 1f;
    private bool isTransitioning = false;
   
     public void LoadLevelByName(string sceneName)
    {
        if (isTransitioning) return;
        StartCoroutine(LoadLevel(sceneName));
    }
    public void LoadNextLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

     IEnumerator LoadLevel(string sceneName)
    {
        Time.timeScale = 1f;
        isTransitioning = true;
        transition.SetTrigger("Mulai");
        yield return new WaitForSeconds(transi);
        SceneManager.LoadScene(sceneName);
    }
}
