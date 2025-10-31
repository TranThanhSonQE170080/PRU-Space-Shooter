using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class EndGameUI : MonoBehaviour
{
    public TMP_Text scoreText;
    public Button menuButton;
    public Button quitButton;

    void Start()
    {
        scoreText.text = "Your Score: " + ScoreManager.score.ToString();

        menuButton.onClick.AddListener(() =>
        {
            ScoreManager.ResetScore();
            SceneManager.LoadScene("MainMenu");
        });

        quitButton.onClick.AddListener(() =>
        {
            Application.Quit();
        });
    }
}
