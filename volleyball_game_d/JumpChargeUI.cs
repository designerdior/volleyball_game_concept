using UnityEngine;
using UnityEngine.UI;

public class JumpChargeUI : MonoBehaviour
{
    [SerializeField] private FirstPersonMovement movement;
    [SerializeField] private Image fillImage;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Colour feedback")]
    [SerializeField] private Gradient chargeColor;

    private void Update()
    {
        bool charging = movement.IsChargingJump;

        canvasGroup.alpha = charging ? 1f : 0f;

        if (charging)
        {
            fillImage.fillAmount = movement.JumpChargeRatio;

            if (chargeColor != null)
                fillImage.color = chargeColor.Evaluate(movement.JumpChargeRatio);
        }
    }
}
