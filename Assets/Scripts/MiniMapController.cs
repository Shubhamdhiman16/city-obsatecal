using UnityEngine;
using UnityEngine.UI;

public class MiniMapController : MonoBehaviour
{
    public Transform player;
    public float height = 25f;

    [Header("UI Reference")]
    public RawImage miniMapDisplay;

    private RenderTexture renderTexture;

    private void Start()
    {
        if (player == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        // Dynamically create the RenderTexture at runtime to ensure GPU write access
        renderTexture = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32);
        renderTexture.Create();

        // Assign to camera
        Camera cam = GetComponent<Camera>();
        if (cam != null)
        {
            cam.targetTexture = renderTexture;
        }

        // Assign to RawImage display
        if (miniMapDisplay == null)
        {
            GameObject displayObj = GameObject.Find("Canvas/GameplayPanel/MiniMapDisplay");
            if (displayObj != null)
            {
                miniMapDisplay = displayObj.GetComponent<RawImage>();
            }
        }

        if (miniMapDisplay != null)
        {
            miniMapDisplay.texture = renderTexture;
        }
    }

    private void LateUpdate()
    {
        if (player == null) return;

        // Position camera directly above the player
        Vector3 newPosition = player.position;
        newPosition.y = player.position.y + height;
        transform.position = newPosition;

        // Rotate straight down
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    private void OnDestroy()
    {
        // Clean up RenderTexture to avoid memory leaks
        if (renderTexture != null)
        {
            if (Camera.main != null && GetComponent<Camera>() != null)
            {
                GetComponent<Camera>().targetTexture = null;
            }
            renderTexture.Release();
            Destroy(renderTexture);
        }
    }
}
