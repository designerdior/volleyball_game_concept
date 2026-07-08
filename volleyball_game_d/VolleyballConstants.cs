using UnityEngine;

public static class VolleyballConstants
{
    // Pálya
    public const float CourtLength = 18f;
    public const float CourtWidth = 9f;
    public const float NetHeightMen = 2.43f;
    public const float NetHeightWomen = 2.24f;

    public const float BallDiameter = 0.21f;
    public const float BallRadius = BallDiameter / 2f;
    public const float BallMass = 0.27f;
    public const float BallDrag = 0.05f;
    public const float BallAngularDrag = 0.1f;

    public const float WalkSpeed = 3.0f;
    public const float SprintSpeed = 5.5f;
    public const float JumpHeight = 0.75f;
    public const float Gravity = -9.81f;

    public const float MinHitSpeed = 4f;
    public const float MaxSpikeSpeed = 25f;
    public const float MaxServeSpeed = 20f;
}
