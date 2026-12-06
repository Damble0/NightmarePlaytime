using UnityEngine;

public class AudioManager : MonoBehaviour
{
    private static AudioManager instance;
    private AudioSource sumber;

    public static void Mainkan(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        if (instance == null)
        {
            GameObject go = new GameObject("AudioManager");
            instance = go.AddComponent<AudioManager>();
            instance.sumber = go.AddComponent<AudioSource>();
            DontDestroyOnLoad(go);
        }
        instance.sumber.PlayOneShot(clip, volume);
    }
}