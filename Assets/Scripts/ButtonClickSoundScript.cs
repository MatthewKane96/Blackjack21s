using UnityEngine;
using UnityEngine.UI;

public class ButtonClickSoundScript : MonoBehaviour
{
    [SerializeField] AudioClip audioClip;
    [SerializeField][Range(0f, 1f)] float volume = 1f;

    void Awake()
    {
        var button = GetComponent<Button>();
        button.onClick.AddListener(PlaySound);
    }

    void PlaySound()
    {
        UIAudioScript.Instance.Play(audioClip, volume);
    }
}
