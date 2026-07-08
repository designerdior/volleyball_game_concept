using UnityEngine;

public class CameraFeel : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private FirstPersonMovement movement;

    [Header("Breathing (even while standing)")]
    [SerializeField] private float breathAmplitude = 0.008f;
    [SerializeField] private float breathSpeed = 1.2f;

    [Header("Step-bob (while moving)")]
    [SerializeField] private float bobAmplitude = 0.035f;
    [SerializeField] private float bobFrequency = 6f;

    [Header("Landing-impact")]
    [SerializeField] private float landingImpactStrength = 6f;
    [SerializeField] private float maxLandingDip = 0.25f;

    [Header("Spring Dynamics (The Combined Physics of Landing and Impact)")]
    [SerializeField] private float springStiffness = 220f;
    [SerializeField] private float springDamping = 18f;

    [Header("Spike-kick FOV")]
    [SerializeField] private Camera cam;
    [SerializeField] private float baseFov = 60f;
    [SerializeField] private float fovKickAmount = 6f;
    [SerializeField] private float fovRecoverySpeed = 8f;

    private Vector3 basePosition;
    private Vector3 kickOffset;
    private Vector3 kickVelocity;
    private float breathTimer;
    private float bobTimer;
    private bool wasAirborneLastFrame;
    private float fovKickTimer;

    private void Start()
    {
        basePosition = transform.localPosition;
        if (cam == null) cam = GetComponent<Camera>();
        if (cam != null) baseFov = cam.fieldOfView;
    }

    private void LateUpdate()
    {
        UpdateBreathing();
        UpdateBob();
        UpdateLandingDetection();
        IntegrateSpring();
        UpdateFov();

        Vector3 totalOffset = new Vector3(bobOffsetX, breathOffsetY + bobOffsetY, 0f) + kickOffset;
        transform.localPosition = basePosition + totalOffset;
    }

    private float breathOffsetY;
    private void UpdateBreathing()
    {
        breathTimer += Time.deltaTime * breathSpeed;
        breathOffsetY = Mathf.Sin(breathTimer) * breathAmplitude;
    }

    private float bobOffsetX, bobOffsetY;
    private void UpdateBob()
    {
        bool isMoving = movement.IsGrounded && movement.HorizontalVelocity.magnitude > 0.15f;

        if (isMoving)
        {
            float speedMultiplier = movement.IsSprinting ? 1.4f : 1f;
            bobTimer += Time.deltaTime * bobFrequency * speedMultiplier;
            bobOffsetY = Mathf.Sin(bobTimer * 2f) * bobAmplitude;
            bobOffsetX = Mathf.Cos(bobTimer) * bobAmplitude * 0.5f;
        }
        else
        {
            bobOffsetY = Mathf.Lerp(bobOffsetY, 0f, Time.deltaTime * 6f);
            bobOffsetX = Mathf.Lerp(bobOffsetX, 0f, Time.deltaTime * 6f);
        }
    }

    private void UpdateLandingDetection()
    {
        bool grounded = movement.IsGrounded;

        if (!grounded)
        {
            wasAirborneLastFrame = true;
        }
        else if (wasAirborneLastFrame)
        {
            wasAirborneLastFrame = false;
            kickVelocity += Vector3.down * landingImpactStrength;
        }
    }

    private void IntegrateSpring()
    {
        Vector3 accel = -kickOffset * springStiffness - kickVelocity * springDamping;
        kickVelocity += accel * Time.deltaTime;
        kickOffset += kickVelocity * Time.deltaTime;

        if (kickOffset.y < -maxLandingDip)
            kickOffset.y = -maxLandingDip;
    }

    private void UpdateFov()
    {
        if (cam == null) return;
        cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, baseFov, Time.deltaTime * fovRecoverySpeed);
    }

    public void ApplyHitKick(float power)
    {
        kickVelocity += new Vector3(0f, -1f, -0.6f) * (landingImpactStrength * 0.5f * power);

        if (cam != null)
            cam.fieldOfView = baseFov + fovKickAmount * power;
    }
}
