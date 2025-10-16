using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

public class Menu : MonoBehaviour
{
    public GameObject menuScreen;
    public GameObject challengeScreen;
    public TryAgain tryAgain;
    public GameObject winnerScreen;
    public Score score;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OpenMenuScreen()
    {
        menuScreen.SetActive(true);
        Spawner.Instance.swapeBlock = true;
    }

    public void KeepGoingFunc()
    {
        menuScreen.SetActive(false);
        Spawner.Instance.swapeBlock = false;
    }

    public void NewGameFunc()
    {
        tryAgain.RetryGame();
        menuScreen.SetActive(false);
        Spawner.Instance.swapeBlock = false;

    }

    public void ChallengesFunc()
    {
        challengeScreen.SetActive(true);
        menuScreen.SetActive(false);
    }

    public void ExitChallengeFunc()
    {
        foreach (Transform child in Challenges.Instance.levelRoot) Destroy(child.gameObject);
        GameObject mainLevel = Challenges.Instance.mainLevel;
        mainLevel.SetActive(true);
        tryAgain.RetryGame();
    }

    public void NextLevelFunc(Level level)
    {
        int next_level = level.level + 1;
        Challenges.Instance.OpenLevel(next_level);
        if (next_level > PlayerPrefs.GetInt("CurrentLevel", 1))
        {
            PlayerPrefs.SetInt("CurrentLevel", next_level);
        }
    }
}
