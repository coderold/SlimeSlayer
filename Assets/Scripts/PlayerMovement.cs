using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    PlayerInput input;
    InputAction action;

    [SerializeField] float speed = 5f;
    private float currentSpeed;
    public float sprintMultiplier = 2f;
    public float rotationSpeed = 10f;

    void Start()
    {
        input = GetComponent<PlayerInput>();
        action = input.actions.FindAction("Move");
        currentSpeed = speed;
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayer();
    }

    void MovePlayer()
    {
        //Vector2 direction = action.ReadValue<Vector2>();
        //transform.position += new Vector3(direction.x, 0, direction.y) * speed * Time.deltaTime;
        //transform.rotation 
        //Debug.Log(action.ReadValue<Vector2>());

        Vector2 direction = action.ReadValue<Vector2>();

        bool isSprinting = Keyboard.current.leftShiftKey.isPressed;

        float moveSpeed = isSprinting ? speed * sprintMultiplier : speed;

        // Movement
        Vector3 moveDir = new Vector3(direction.x, 0, direction.y);
        transform.position += moveDir * moveSpeed * Time.deltaTime;

        // Rotation (only if there's movement)
        if (moveDir != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

    }
}
