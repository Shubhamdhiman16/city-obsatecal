using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    [Header("Rotation")]
    public float rotateSpeed = 120f;

    [Header("Visual Effects")]
    public GameObject pickupEffectPrefab;

    private void Update()
    {
        // Rotate coin
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Collect();
        }
    }

    private void Collect()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayCoinSound();
        }

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddCoin();
        }

        if (pickupEffectPrefab != null)
        {
            GameObject effect = Instantiate(pickupEffectPrefab, transform.position, Quaternion.identity);
            Destroy(effect, 2f);
        }

        Destroy(gameObject);
    }
}
