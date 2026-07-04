using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { MainMenu, Playing, Paused, GameOver }
    public GameState CurrentState { get; private set; } = GameState.MainMenu;

    public bool IsPlaying => CurrentState == GameState.Playing;

    private Vector3 playerStartPos;

    private void Awake()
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

    private void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            playerStartPos = playerObj.transform.position;
        }

        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        CurrentState = GameState.MainMenu;
        Time.timeScale = 0f;
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowMainMenuPanel();
        }
    }

    public void StartGame()
    {
        CurrentState = GameState.Playing;
        Time.timeScale = 1f;

        ResetPlayerPosition();

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.ResetScore();
            ScoreManager.Instance.StartTracking();
        }

        if (HealthManager.Instance != null)
        {
            HealthManager.Instance.ResetHealth();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameplayPanel();
        }
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Playing) return;

        CurrentState = GameState.Paused;
        Time.timeScale = 0f;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowPausePanel();
        }
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused) return;

        CurrentState = GameState.Playing;
        Time.timeScale = 1f;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameplayPanel();
        }
    }

    public void GameOver()
    {
        CurrentState = GameState.GameOver;
        Time.timeScale = 0f;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.StopTracking();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowGameOverPanel(
                ScoreManager.Instance != null ? ScoreManager.Instance.CurrentScore : 0,
                ScoreManager.Instance != null ? ScoreManager.Instance.CoinsCollected : 0
            );
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            playerStartPos = playerObj.transform.position;
        }

        if (CurrentState == GameState.GameOver || CurrentState == GameState.Paused || CurrentState == GameState.Playing)
        {
            StartGame();
        }
        else
        {
            ShowMainMenu();
        }
    }

    private void ResetPlayerPosition()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            CharacterController cc = playerObj.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            
            playerObj.transform.position = playerStartPos;
            playerObj.transform.rotation = Quaternion.identity;

            if (cc != null) cc.enabled = true;
        }

        // Reset obstacles
        ObstacleController[] obstacles = FindObjectsByType<ObstacleController>(FindObjectsSortMode.None);
        foreach (var obs in obstacles)
        {
            obs.ResetObstacle();
        }
    }
}
