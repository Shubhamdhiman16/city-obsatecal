using UnityEngine;
using System.Collections;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 7f;
    public float rotationSpeed = 10f;

    [Header("Jump & Gravity")]
    public float jumpHeight = 2f;
    public float gravity = -20f;

    [Header("Effects")]
    public ParticleSystem dustParticles;
    public ParticleSystem hitParticles;

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;

    private Renderer playerRenderer;
    private Color originalColor;
    private bool isFlashing;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerRenderer = GetComponent<Renderer>();
        if (playerRenderer != null && playerRenderer.material != null)
        {
            originalColor = playerRenderer.material.color;
        }
    }

    private void Update()
    {
        // Only allow movement if game is playing
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying)
        {
            if (dustParticles != null && dustParticles.isPlaying) dustParticles.Stop();
            return;
        }

        // Ground check
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Small constant downward force to stay grounded
        }

        // WASD & Gamepad Input (New Input System)
        float horizontal = 0f;
        float vertical = 0f;
        bool jumpPressed = false;

        if (UnityEngine.InputSystem.Keyboard.current != null)
        {
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) vertical += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) vertical -= 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) horizontal -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) horizontal += 1f;

            if (kb.spaceKey.wasPressedThisFrame) jumpPressed = true;
        }

        if (UnityEngine.InputSystem.Gamepad.current != null)
        {
            var gp = UnityEngine.InputSystem.Gamepad.current;
            Vector2 stick = gp.leftStick.ReadValue();
            horizontal += stick.x;
            vertical += stick.y;

            if (gp.buttonSouth.wasPressedThisFrame) jumpPressed = true;
        }

        Vector3 moveDirection = new Vector3(horizontal, 0f, vertical).normalized;

        if (moveDirection.magnitude >= 0.1f)
        {
            controller.Move(moveDirection * moveSpeed * Time.deltaTime);

            // Smooth rotation towards movement direction
            float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref rotationSpeed, 0.1f);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            if (isGrounded && dustParticles != null && !dustParticles.isPlaying)
            {
                dustParticles.Play();
            }
        }
        else
        {
            if (dustParticles != null && dustParticles.isPlaying)
            {
                dustParticles.Stop();
            }
        }

        // Jump Input
        if (jumpPressed && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayJumpSound();
            }

            if (dustParticles != null)
            {
                dustParticles.Stop();
            }
        }

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    public void PlayHitFeedback()
    {
        if (hitParticles != null)
        {
            hitParticles.Play();
        }

        if (!isFlashing)
        {
            StartCoroutine(FlashFeedback());
        }
    }

    private IEnumerator FlashFeedback()
    {
        isFlashing = true;
        if (playerRenderer != null && playerRenderer.material != null)
        {
            for (int i = 0; i < 4; i++)
            {
                playerRenderer.material.color = Color.red;
                yield return new WaitForSeconds(0.15f);
                playerRenderer.material.color = originalColor;
                yield return new WaitForSeconds(0.15f);
            }
            playerRenderer.material.color = originalColor;
        }
        isFlashing = false;
    }
}
