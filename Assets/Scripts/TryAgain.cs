using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEditor.SearchService;

public class TryAgain : MonoBehaviour
{
    public GameObject gameOverScreen;
    public Score score;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void RetryGame()
    {
        GameObject[] numberObjects = GameObject.FindGameObjectsWithTag("NumberObject");
        foreach (var obj in numberObjects)
        {
            Destroy(obj);
        }
        Square[] squares = GameObject.FindObjectsByType<Square>(FindObjectsSortMode.None);
        foreach (var square in squares)
        {
            square.IsEmpty = true;
            square.numberObject = null;
        }
        if (score == null)
        {
            GameObject mainLevel = Challenges.Instance.mainLevel;
            score = mainLevel.GetComponentInChildren<Score>();
        }
        score.scoreText.text = "0";
        score.score = 0;
        gameOverScreen.SetActive(false);
        Spawner.Instance.CreateNumberObject(2);
        Spawner.Instance.swapeBlock = false;
    }

    public void RetryChallengeGame(Level level)
    {
        Challenges.Instance.OpenLevel(level.level);
    }
    
    
}
