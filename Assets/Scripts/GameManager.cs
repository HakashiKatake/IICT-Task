
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int targetScore = 15;
    [SerializeField] private GameTimer timer;

    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    private bool gameEnded;

    private void Start()
    {
        winPanel.SetActive(false);
        losePanel.SetActive(false);
    }

    private void Update()
    {
        if (gameEnded) return;

        if (ScoreManager.Instance.GetScore() >= targetScore)
        {
            WinGame();
        }
        else if (timer.timeRemaining <= 0)
        {
            LoseGame();
        }
    }

    private void WinGame()
    {
        gameEnded = true;
        winPanel.SetActive(true);
        AudioManager.Instance.PlayWinSFX();
        Time.timeScale = 0f;
    }

    private void LoseGame()
    {
        gameEnded = true;
        losePanel.SetActive(true);
        AudioManager.Instance.PlayLoseSFX();
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
