using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using DG.Tweening;

public class MergeNumber : MonoBehaviour
{
    public AudioClip mergeSoundClip;
    public float mergeSoundVolume = 0.3f;
    public AudioClip soundClip;
    public float soundVolume = 0.2f;

    private AudioSource audioSource;
    public static MergeNumber Instance;

    // Start is called before the first frame update
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayMergeAnimation(NumberObject firstObje)
    {
        firstObje.transform.DOKill(); // Önce varsa önceki animasyonu durdur
        firstObje.transform.localScale = Vector3.one; // Ölçek sıfırlansın

        firstObje.transform.DOScale(1.2f, 0.1f) // Büyüt
                 .SetEase(Ease.OutQuad)
                 .OnComplete(() =>
                     firstObje.transform.DOScale(1f, 0.1f).SetEase(Ease.InQuad) // Geri küçült
                 );
    }

    public void MergeFunction(Square firstSquare, NumberObject firstObje, NumberObject lastObje)
    {
        firstObje.number += lastObje.number;
        firstObje.numberText.text = firstObje.number.ToString();
        firstObje.isProcess = true;
        firstObje.isTargetProcess = false;
        firstObje.ChangeMaterial(firstObje.number);
        Destroy(lastObje.GameObject());
        firstSquare.SetNumberObject(firstObje);
        PlayMergeAnimation(firstObje);
        Score.Instance.ScoreFunction(firstObje.number);
    }

    public void PlayMergeSound()
    {
        if (PlayerPrefs.GetInt("Muted", 0) == 1)
        {
            return;
        }
        if (mergeSoundClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(mergeSoundClip, mergeSoundVolume);
        }
    }

    public void PlaySound()
    {
        if (PlayerPrefs.GetInt("Muted", 0) == 1)
        {
            return;
        }
        if (soundClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(soundClip, soundVolume);
        }
    }
}
