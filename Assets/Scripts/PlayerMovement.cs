using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 5f;
    public float sprintSpeed = 9f;
    public float jumpHeight = 2f;
    public float gravity = -20f;

    [Header("Stamina")]
    public float maxStamina = 100f;
    public float staminaDrain = 25f;
    public float staminaRegen = 15f;
    public Slider staminaBar;

    private float currentStamina;
    private bool exhausted = false;

    [Header("Mouse Look")]
    public Transform playerCamera;
    public float mouseSensitivity = 200f;

    private CharacterController controller;
    private float verticalVelocity;
    private float xRotation = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // LOAD SAVED CAMERA SENSITIVITY
        mouseSensitivity = PlayerPrefs.GetFloat(
            "CameraSensitivity", mouseSensitivity
        );

        currentStamina = maxStamina;

        if (staminaBar != null)
        {
            staminaBar.maxValue = maxStamina;
            staminaBar.value = currentStamina;
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // STOP PLAYER CONTROLS WHILE PAUSED
        if (Time.timeScale == 0f)
        {
            return;
        }

        // MOUSE LOOK
        float mouseX = Input.GetAxis("Mouse X")
            * mouseSensitivity * Time.deltaTime;

        float mouseY = Input.GetAxis("Mouse Y")
            * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        playerCamera.localRotation =
            Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);

        // MOVEMENT INPUT
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = transform.right * x +
                       transform.forward * z;

        bool isMoving = move.magnitude > 0.1f;

        // SPRINT INPUT
        bool wantsToSprint =
            Input.GetKey(KeyCode.LeftShift) ||
            Input.GetKey(KeyCode.RightShift);

        bool isSprinting =
            wantsToSprint &&
            isMoving &&
            !exhausted &&
            currentStamina > 0f;

        // STAMINA SYSTEM
        if (isSprinting)
        {
            currentStamina -= staminaDrain * Time.deltaTime;

            if (currentStamina <= 0f)
            {
                currentStamina = 0f;
                exhausted = true;
            }
        }
        else
        {
            currentStamina += staminaRegen * Time.deltaTime;

            if (exhausted &&
                currentStamina >= maxStamina * 0.2f)
            {
                exhausted = false;
            }
        }

        currentStamina = Mathf.Clamp(
            currentStamina, 0f, maxStamina
        );

        // MOVEMENT SPEED
        float currentSpeed = isSprinting
            ? sprintSpeed
            : speed;

        // JUMPING AND GRAVITY
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (controller.isGrounded &&
            Input.GetKeyDown(KeyCode.Space))
        {
            verticalVelocity = Mathf.Sqrt(
                jumpHeight * -2f * gravity
            );
        }

        verticalVelocity += gravity * Time.deltaTime;

        // MOVE PLAYER
        Vector3 velocity =
            move.normalized * currentSpeed;

        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);

        // UPDATE STAMINA BAR
        if (staminaBar != null)
        {
            staminaBar.value = currentStamina;
        }
    }
}
