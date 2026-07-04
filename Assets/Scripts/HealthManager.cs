using UnityEngine;

public class HealthManager : MonoBehaviour
{
    public static HealthManager Instance { get; private set; }

    [Header("Health Settings")]
    public int maxLives = 3;
    public int CurrentLives { get; private set; }

    private float invulnerabilityDuration = 1.5f;
    private float invulnerabilityTimer;
    public bool IsInvulnerable => invulnerabilityTimer > 0;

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
        ResetHealth();
    }

    private void Update()
    {
        if (invulnerabilityTimer > 0)
        {
            invulnerabilityTimer -= Time.deltaTime;
        }
    }

    public void ResetHealth()
    {
        CurrentLives = maxLives;
        invulnerabilityTimer = 0f;
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHearts(CurrentLives);
        }
    }

    public void TakeDamage(int amount = 1)
    {
        if (IsInvulnerable) return;

        CurrentLives = Mathf.Max(0, CurrentLives - amount);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCollisionSound();
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHearts(CurrentLives);
        }

        invulnerabilityTimer = invulnerabilityDuration;

        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null)
        {
            player.PlayHitFeedback();
        }

        if (CurrentLives <= 0)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.GameOver();
            }
        }
    }
}
