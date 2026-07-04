using UnityEngine;

public class ObstacleController : MonoBehaviour
{
    [Header("Movement Configuration")]
    public bool isMoving = false;
    public enum MoveAxis { X, Y, Z }
    public MoveAxis movementAxis = MoveAxis.X;
    public float moveSpeed = 3f;
    public float moveDistance = 5f;

    [Header("Damage settings")]
    public int damageAmount = 1;

    [Header("Visual Effects")]
    public GameObject hitEffectPrefab;

    private Vector3 startPos;
    private int direction = 1;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        if (isMoving && GameManager.Instance != null && GameManager.Instance.IsPlaying)
        {
            if (movementAxis == MoveAxis.X)
            {
                // Ping-pong along X axis (sliding barrier)
                float targetOffset = Mathf.PingPong(Time.time * moveSpeed, moveDistance);
                transform.position = startPos + new Vector3(targetOffset - (moveDistance / 2f), 0f, 0f);
            }
            else if (movementAxis == MoveAxis.Z)
            {
                // Move forward, and when exceeding distance, turn around
                transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
                
                if (Vector3.Distance(startPos, transform.position) > moveDistance)
                {
                    // Reverse direction
                    transform.Rotate(0f, 180f, 0f);
                    startPos = transform.position; // Reset anchor to new spot
                }
            }
        }
    }

    public void ResetObstacle()
    {
        transform.position = startPos;
        direction = 1;
        // Reset rotation to default if Z moving
        if (isMoving && movementAxis == MoveAxis.Z)
        {
            transform.rotation = Quaternion.identity;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HitPlayer();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            HitPlayer();
        }
    }

    private void HitPlayer()
    {
        // Check if player is vulnerable
        if (HealthManager.Instance != null && !HealthManager.Instance.IsInvulnerable)
        {
            HealthManager.Instance.TakeDamage(damageAmount);
        }

        if (hitEffectPrefab != null)
        {
            GameObject effect = Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 2f);
        }
    }
}
