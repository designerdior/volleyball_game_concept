using UnityEngine;

public enum BallState { Free, Attached, Released }
public enum HitType { Serve, Bump, Set, Spike }


[RequireComponent(typeof(Rigidbody), typeof(SphereCollider))]
public class BallInteractionController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform handTarget;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private CameraFeel cameraFeel;
    [SerializeField] private float pickupRange = 1.2f;

    [Header("Traction")]
    [SerializeField] private float attachLerpSpeed = 25f;

    [Header("Spike charge")]
    [SerializeField] private float maxChargeTime = 1.2f;
    private float chargeTimer;

    private Rigidbody rb;
    private SphereCollider sphereCollider;
    private BallState state = BallState.Free;
    public BallState State => state;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        sphereCollider = GetComponent<SphereCollider>();
        rb.mass = VolleyballConstants.BallMass;
        rb.linearDamping = VolleyballConstants.BallDrag;
        rb.angularDamping = VolleyballConstants.BallAngularDrag;
    }

    private void Update()
    {
        switch (state)
        {
            case BallState.Free:
                TryPickup();
                break;

            case BallState.Attached:
                StickToHand();
                HandleChargeAndRelease();
                break;
        }
    }

    private void TryPickup()
    {
        float dist = Vector3.Distance(transform.position, handTarget.position);
        if (dist <= pickupRange && Input.GetKeyDown(KeyCode.E))
        {
            state = BallState.Attached;
            rb.isKinematic = true;
            sphereCollider.enabled = false;
        }
    }

    private void StickToHand()
    {
        transform.position = Vector3.Lerp(transform.position, handTarget.position,
            attachLerpSpeed * Time.deltaTime);
        transform.rotation = handTarget.rotation;
    }

    private void HandleChargeAndRelease()
    {
        if (Input.GetMouseButton(0))
        {
            chargeTimer = Mathf.Min(chargeTimer + Time.deltaTime, maxChargeTime);
        }

        if (Input.GetMouseButtonUp(0))
        {
            Release(chargeTimer / maxChargeTime);
            chargeTimer = 0f;
        }
    }

    private void Release(float chargeRatio)
    {
        state = BallState.Released;
        rb.isKinematic = false;
        sphereCollider.enabled = true;

        HitType hitType = DetermineHitType(chargeRatio);
        float speed = Mathf.Lerp(VolleyballConstants.MinHitSpeed, GetMaxSpeedFor(hitType), chargeRatio);

        Vector3 direction = playerCamera.forward;
        rb.linearVelocity = direction * speed;

        rb.angularVelocity = Vector3.Cross(Vector3.up, direction) * (speed * 0.5f);

        if (cameraFeel != null)
            cameraFeel.ApplyHitKick(chargeRatio);

        Invoke(nameof(BecomeFreeAgain), 0.3f);
    }

    private HitType DetermineHitType(float chargeRatio)
    {
        if (chargeRatio > 0.8f) return HitType.Spike;
        if (chargeRatio > 0.4f) return HitType.Set;
        return HitType.Bump;
    }

    private float GetMaxSpeedFor(HitType type)
    {
        return type switch
        {
            HitType.Spike => VolleyballConstants.MaxSpikeSpeed,
            HitType.Serve => VolleyballConstants.MaxServeSpeed,
            _ => VolleyballConstants.MaxSpikeSpeed * 0.5f,
        };
    }

    private void BecomeFreeAgain() => state = BallState.Free;
}
