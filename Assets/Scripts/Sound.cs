using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Sound : MonoBehaviour
{
    public Button SoundButton;
    public Sprite SoundOn;
    public Sprite SoundOff;

    public bool isMuted;
    // Start is called before the first frame update
    void Start()
    {
        isMuted = PlayerPrefs.GetInt("Muted", 0) == 1;
        UpdateSound();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void SoundSetting()
    {
        isMuted = !isMuted;
        PlayerPrefs.SetInt("Muted", isMuted ? 1 : 0);
        UpdateSound();
    }

    public void UpdateSound()
    {
        SoundButton.image.sprite = isMuted ? SoundOff : SoundOn;
        AudioListener.volume = isMuted ? 0f : 1f;
    }
}
