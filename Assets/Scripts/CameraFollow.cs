using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 3.5f, -6f);
    public float followDamping = 10f;
    public float rotationDamping = 8f;

    [Header("Collision Avoidance")]
    public LayerMask collisionLayers;
    public float minDistance = 1.5f;

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        // Desired position based on player and offset
        Vector3 desiredPosition = target.position + target.rotation * offset;

        // Raycast check from player to desired camera position
        Vector3 directionToCam = desiredPosition - target.position;
        float maxDistance = directionToCam.magnitude;
        directionToCam.Normalize();

        RaycastHit hit;
        if (Physics.Raycast(target.position + Vector3.up * 1f, directionToCam, out hit, maxDistance, collisionLayers))
        {
            float clampDistance = Mathf.Max(minDistance, hit.distance - 0.2f);
            desiredPosition = target.position + Vector3.up * 1f + directionToCam * clampDistance;
        }

        transform.position = Vector3.Lerp(transform.position, desiredPosition, followDamping * Time.deltaTime);

        // Look at player offset by a bit height
        Vector3 lookTarget = target.position + Vector3.up * 1.2f;
        Vector3 lookDirection = lookTarget - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationDamping * Time.deltaTime);
    }
}
