using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;

    public TMP_Text scoreText;
    public GameObject winPanel;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        UpdateUI();
        winPanel.SetActive(false);
    }

    public void AddPoint()
    {
        score++;
        UpdateUI();

        if (score >= 10)
        {
            WinGame();
        }
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
    }

    void WinGame()
    {
        winPanel.SetActive(true);
        Debug.Log("HAS GANADO");
    }
}