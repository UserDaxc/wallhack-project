using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float walkSpeed = 6.5f;
    public float jumpSpeed = 7f;
    public float gravity = 20f;
    public float mouseSensitivity = 2f;
    public float health = 100f;
    public Camera playerCamera;

    private CharacterController controller;
    private float verticalSpeed;
    private float yaw;
    private float pitch;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (playerCamera == null)
        {
            GameObject cam = new GameObject("Player Camera");
            cam.transform.parent = transform;
            cam.transform.localPosition = new Vector3(0, 1.55f, 0);
            playerCamera = cam.AddComponent<Camera>();
        }
    }

    void Start()
    {
        Screen.lockCursor = true;
        Screen.showCursor = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Screen.lockCursor = false;
            Screen.showCursor = true;
        }
        if (Input.GetMouseButtonDown(0))
        {
            Screen.lockCursor = true;
            Screen.showCursor = false;
        }

        if (Screen.lockCursor)
        {
            yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
            pitch = Mathf.Clamp(pitch, -85f, 85f);
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
        }

        float forward = Input.GetAxis("Vertical");
        float side = Input.GetAxis("Horizontal");
        Vector3 movement = transform.forward * forward + transform.right * side;
        if (movement.magnitude > 1f) movement.Normalize();

        if (controller.isGrounded)
        {
            verticalSpeed = -1f;
            if (Input.GetKeyDown(KeyCode.Space))
                verticalSpeed = jumpSpeed;
        }
        else
            verticalSpeed -= gravity * Time.deltaTime;

        Vector3 velocity = movement * walkSpeed;
        velocity.y = verticalSpeed;
        controller.Move(velocity * Time.deltaTime);
    }

    public void ApplyDamage(float amount)
    {
        health -= amount;
        if (health < 0) health = 0;
    }

    public void Respawn()
    {
        health = 100f;
        transform.position = new Vector3(0, .05f, 22f);
        verticalSpeed = 0;
    }
}