using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = -20f;

    public Transform cameraTransform;

    private CharacterController controller;
    private PlayerInput playerInput;
    private Vector3 velocity;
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

        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }
}
