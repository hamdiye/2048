using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class Score : MonoBehaviour
{
    public static Score Instance;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestScoreText;
    public int score = 0;

    // Start is called before the first frame update
    void Awake()
    {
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

    public void FillTheText(int value)
    {
        score += value;
        scoreText.text = score.ToString();
    }

    public void ScoreFunction(int value)
    {
        FillTheText(value);
    }

    public void BestScoreText()
    {
        int bestScore = PlayerPrefs.GetInt("BestScore", 0);
        if (bestScore < score)
        {
            PlayerPrefs.SetInt("BestScore", score);
            bestScore = score;
        }
        bestScoreText.text = bestScore.ToString();
    }
}
