using UnityEngine;

public class UIAudioScript : MonoBehaviour
{
    public static UIAudioScript Instance;

    AudioSource _source;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        _source = gameObject.AddComponent<AudioSource>();
        _source.playOnAwake = false;
    }

    public void Play(AudioClip clip, float volume)
    {
        _source.PlayOneShot(clip, volume);
    }
}

