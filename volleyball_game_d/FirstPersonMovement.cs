using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    [Header("Movement settings")]
    [SerializeField] private float acceleration = 12f;
    [SerializeField] private float airControlMultiplier = 0.4f;
    [SerializeField] private float mouseSensitivity = 2f;

    [Header("Jump charge (pingpong)")]
    [SerializeField] private float minJumpHeight = 0.3f;
    [SerializeField] private float maxJumpHeight = 0.95f;
    [SerializeField] private float chargeCycleSpeed = 1.2f;

    private CharacterController controller;
    private Vector3 currentVelocity;
    private float verticalVelocity;
    private float cameraPitch;
    private bool isGrounded;

    public bool IsGrounded => isGrounded;
    public bool IsSprinting { get; private set; }
    public Vector3 HorizontalVelocity => currentVelocity;
    public bool IsChargingJump { get; private set; }
    public float JumpChargeRatio { get; private set; }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        isGrounded = controller.isGrounded;

        HandleLook();
        HandleMovement();
        HandleJump();
    }

    private void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);

        cameraPitch -= mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -85f, 85f);
        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    private void HandleMovement()
    {
        IsSprinting = Input.GetKey(KeyCode.LeftShift) && isGrounded;
        float targetSpeed = IsSprinting ? VolleyballConstants.SprintSpeed : VolleyballConstants.WalkSpeed;

        float inputX = Input.GetAxisRaw("Horizontal");
        float inputZ = Input.GetAxisRaw("Vertical");
        Vector3 inputDir = (transform.right * inputX + transform.forward * inputZ).normalized;
        Vector3 targetVelocity = inputDir * targetSpeed;

        float accel = isGrounded ? acceleration : acceleration * airControlMultiplier;
        currentVelocity = Vector3.MoveTowards(currentVelocity, targetVelocity, accel * Time.deltaTime * targetSpeed);

        if (isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += VolleyballConstants.Gravity * Time.deltaTime;

        Vector3 motion = (currentVelocity + Vector3.up * verticalVelocity) * Time.deltaTime;
        controller.Move(motion);
    }

    private float jumpChargeTimer;
    private bool waitingForJumpRelease;

    private void HandleJump()
    {

        if (isGrounded && !IsChargingJump && !waitingForJumpRelease && Input.GetButtonDown("Jump"))
        {
            IsChargingJump = true;
            jumpChargeTimer = 0f;
        }

        if (IsChargingJump)
        {
            jumpChargeTimer += Time.deltaTime;
            float t = jumpChargeTimer * chargeCycleSpeed;

            JumpChargeRatio = Mathf.PingPong(t, 1f);

            bool released = Input.GetButtonUp("Jump");
            bool ranOffLedge = !isGrounded;
            bool cycleExpired = t >= 2f;

            if (released || ranOffLedge)
            {
                float height = Mathf.Lerp(minJumpHeight, maxJumpHeight, JumpChargeRatio);
                verticalVelocity = Mathf.Sqrt(height * -2f * VolleyballConstants.Gravity);

                IsChargingJump = false;
                JumpChargeRatio = 0f;
            }
            else if (cycleExpired)
            {
                IsChargingJump = false;
                JumpChargeRatio = 0f;
                waitingForJumpRelease = true;
            }
        }

        if (waitingForJumpRelease && !Input.GetButton("Jump"))
        {
            waitingForJumpRelease = false;
        }
    }
}
