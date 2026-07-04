using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject gameplayPanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    public GameObject instructionsPanel;

    [Header("Gameplay UI Elements")]
    public Text scoreText;
    public Text coinText;
    public Image[] heartImages;
    public Sprite activeHeartSprite;
    public Sprite inactiveHeartSprite;

    [Header("Game Over UI Elements")]
    public Text finalScoreText;
    public Text finalCoinsText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void DisableAllPanels()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (gameplayPanel != null) gameplayPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (instructionsPanel != null) instructionsPanel.SetActive(false);
    }

    public void ShowMainMenuPanel()
    {
        DisableAllPanels();
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    public void ShowGameplayPanel()
    {
        DisableAllPanels();
        if (gameplayPanel != null) gameplayPanel.SetActive(true);
    }

    public void ShowPausePanel()
    {
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void ShowGameOverPanel(int finalScore, int coinsCollected)
    {
        DisableAllPanels();
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (finalScoreText != null)
        {
            finalScoreText.text = "Final Score: " + finalScore.ToString();
        }
        if (finalCoinsText != null)
        {
            finalCoinsText.text = "Coins Collected: " + coinsCollected.ToString();
        }
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }

    public void UpdateCoinCount(int coins)
    {
        if (coinText != null)
        {
            coinText.text = "Coins: " + coins.ToString();
        }
    }

    public void UpdateHearts(int currentLives)
    {
        if (heartImages == null) return;
        
        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] != null)
            {
                if (i < currentLives)
                {
                    heartImages[i].sprite = activeHeartSprite;
                    heartImages[i].color = Color.white;
                }
                else
                {
                    heartImages[i].sprite = inactiveHeartSprite;
                    heartImages[i].color = new Color(1f, 1f, 1f, 0.2f); // Faded out
                }
            }
        }
    }

    public void OnStartButtonPressed()
    {
        PlayClickSound();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
    }

    public void OnInstructionsButtonPressed()
    {
        PlayClickSound();
        if (instructionsPanel != null)
        {
            instructionsPanel.SetActive(!instructionsPanel.activeSelf);
        }
    }

    public void OnExitButtonPressed()
    {
        PlayClickSound();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }

    public void OnPauseButtonPressed()
    {
        PlayClickSound();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.PauseGame();
        }
    }

    public void OnResumeButtonPressed()
    {
        PlayClickSound();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResumeGame();
            if (pausePanel != null) pausePanel.SetActive(false);
        }
    }

    public void OnRestartButtonPressed()
    {
        PlayClickSound();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RestartGame();
        }
    }

    public void OnMainMenuButtonPressed()
    {
        PlayClickSound();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ShowMainMenu();
        }
    }

    private void PlayClickSound()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClickSound();
        }
    }
}
