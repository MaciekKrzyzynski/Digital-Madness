using UnityEngine;
using TMPro;

public class ScoreScript : MonoBehaviour
{
    public static ScoreScript Instance { get; private set; }

    public TMP_Text scoreText;
    public int hitPoints = 5;
    public int killPoints = 10;

    public int Score { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        Instance = this;
        UpdateText();

     
    }

    public void RegisterHit(bool killed)
    {
        Score += killed ? killPoints : hitPoints;
        UpdateText();
    }
    // Update is called once per frame
 

    void UpdateText()
    {
        if (scoreText != null) scoreText.text = "Score:" + Score;
    }

}
