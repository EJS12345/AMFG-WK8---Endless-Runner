using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelEvents : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject gamePausedPanel;
    public GameObject gameOverPanel; // <-- NEW (assign your replay/game over UI here)
    public Button pauseButton;

    private void Update()
    {
        if (!PlayerManager.isGameStarted)
            return;

        if (PlayerManager.gameOver)
        {
            pauseButton.interactable = false;

            if (gameOverPanel != null && !gameOverPanel.activeSelf)
            {
                gameOverPanel.SetActive(true);
            }

            return; // Stop other inputs when game over
        }

        // Pause / Resume logic
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (PlayerManager.isGamePaused)
            {
                ResumeGame();
                gamePausedPanel.SetActive(false);
            }
            else
            {
                PauseGame();
                gamePausedPanel.SetActive(true);
            }
        }
    }

    public void ReplayGame()
    {
        Time.timeScale = 1f;
        PlayerManager.gameOver = false;
        SceneManager.LoadScene("Level");
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void PauseGame()
    {
        if (!PlayerManager.isGamePaused && !PlayerManager.gameOver)
        {
            Time.timeScale = 0;
            PlayerManager.isGamePaused = true;
        }
    }

    public void ResumeGame()
    {
        if (PlayerManager.isGamePaused)
        {
            Time.timeScale = 1;
            PlayerManager.isGamePaused = false;
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
