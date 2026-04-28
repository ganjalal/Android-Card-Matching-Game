using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public Button quitButton;
    public Button tryAgainButton;
    public TMP_Text yourScore;
    public TMP_Text highScore;

    void Start()
    {
        quitButton.onClick.AddListener(() => GameManager.Instance.Quit());
        tryAgainButton.onClick.AddListener(() => GameManager.Instance.StartGame());
        yourScore.text = "Your score: " + PlayerPrefs.GetInt("Score");
        highScore.text = "High Score: " + PlayerPrefs.GetInt("HighScore");
    }

}
