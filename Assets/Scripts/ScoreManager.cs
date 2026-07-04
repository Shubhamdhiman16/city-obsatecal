using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Score Configuration")]
    public float scorePerSecond = 5f;
    public int scorePerCoin = 100;

    public int CurrentScore { get; private set; }
    public int HighScore { get; private set; }
    public int CoinsCollected { get; private set; }

    private float scoreAccumulator;
    private bool isTracking;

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

    private void Start()
    {
        HighScore = PlayerPrefs.GetInt("HighScore", 0);
        ResetScore();
    }

    private void Update()
    {
        // Only increase score if the game is active
        if (isTracking && GameManager.Instance != null && GameManager.Instance.IsPlaying)
        {
            scoreAccumulator += scorePerSecond * Time.deltaTime;
            if (scoreAccumulator >= 1f)
            {
                int pointsToAdd = Mathf.FloorToInt(scoreAccumulator);
                scoreAccumulator -= pointsToAdd;
                AddScore(pointsToAdd);
            }
        }
    }

    public void StartTracking()
    {
        isTracking = true;
    }

    public void StopTracking()
    {
        isTracking = false;
        SaveHighScore();
    }

    public void ResetScore()
    {
        CurrentScore = 0;
        CoinsCollected = 0;
        scoreAccumulator = 0f;
        isTracking = false;
    }

    public void AddScore(int amount)
    {
        CurrentScore += amount;
        if (CurrentScore > HighScore)
        {
            HighScore = CurrentScore;
        }
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateScore(CurrentScore);
        }
    }

    public void AddCoin()
    {
        CoinsCollected++;
        AddScore(scorePerCoin);
        
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateCoinCount(CoinsCollected);
        }
    }

    public void SaveHighScore()
    {
        if (CurrentScore > PlayerPrefs.GetInt("HighScore", 0))
        {
            PlayerPrefs.SetInt("HighScore", HighScore);
            PlayerPrefs.Save();
        }
    }
}
