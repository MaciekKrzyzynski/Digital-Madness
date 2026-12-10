using UnityEngine;
using TMPro;
public class ScoreScript : MonoBehaviour
{
    private static int scoreCount = 0;
    private TextMeshProUGUI scoreText;
    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        GameObject[] allObjects = Resources.FindObjectsOfTypeAll<GameObject>();
        for (int i = 0; i < allObjects.Length; i++)
        {
            if (allObjects[i].CompareTag("ScoreText"))
            {
                scoreText = allObjects[i].GetComponent<TextMeshProUGUI>();

                if (scoreText != null)
                {
                    scoreText.text = scoreCount.ToString();
                }
            }
        }
    }

    // Update is called once per frame
    void OnDestroy()
    {
        scoreCount += 10;
        scoreText.text = scoreCount.ToString();
    }
}
