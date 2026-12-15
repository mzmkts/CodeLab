using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = -20f;

    public Transform cameraTransform;

    [Header("Respawn")]
    public Vector3 respawnPoint = new Vector3(-1.45f, 1.8f, 12.36f);
    public float killY = -15f;
    public float maxFallSpeed = 30f;

    private CharacterController controller;
    private PlayerInput playerInput;
    private Vector3 velocity;
    private float stepTimer;
    private InputAction moveAction;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerInput = GetComponent<PlayerInput>();

        moveAction = playerInput.actions["Move"];
    }
    void Update()
    {
        Vector2 input = moveAction.ReadValue<Vector2>();

        Vector3 direction = cameraTransform.forward * input.y + cameraTransform.right * input.x;

        direction.y = 0f;
        direction.Normalize();

        controller.Move(direction * speed * Time.deltaTime);

        // Шаги
        if (controller.isGrounded && input.sqrMagnitude > 0.01f)
        {
            stepTimer -= Time.deltaTime;

            if (stepTimer <= 0f)
            {
                AudioManager.Play("step", 0.6f);
                stepTimer = 0.45f;
            }
        }
        else
        {
            stepTimer = 0.1f;
        }

        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        velocity.y = Mathf.Max(velocity.y + gravity * Time.deltaTime, -maxFallSpeed);

        controller.Move(velocity * Time.deltaTime);

        // Страховка: если триггер пропустили (билд, высокая скорость), всё равно возвращаем
        if (transform.position.y < killY)
            Respawn();
    }

    public void Respawn()
    {
        controller.enabled = false;
        transform.position = respawnPoint;
        Physics.SyncTransforms();
        controller.enabled = true;
        velocity = Vector3.zero;
    }
}
