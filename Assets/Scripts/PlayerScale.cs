using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScale : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InteractionDetector interactionDetector;

    [Header("Transfer")]
    [SerializeField] private float transferSpeed = 0.5f;

    [Header("Player Scale")]
    [SerializeField] private float minScale = 0.5f;
    [SerializeField] private float maxScale = 2f;

    private PlayerInputActions input;

    private bool scaleInHeld;
    private bool scaleOutHeld;

    private void Awake()
    {
        input = new PlayerInputActions();
    }

    private void OnEnable()
    {
        input.Enable();

        input.Player.ScaleIn.performed += _ => scaleInHeld = true;
        input.Player.ScaleIn.canceled += _ => scaleInHeld = false;

        input.Player.ScaleOut.performed += _ => scaleOutHeld = true;
        input.Player.ScaleOut.canceled += _ => scaleOutHeld = false;
    }

    private void OnDisable()
    {
        input.Disable();
    }

    private void Update()
    {
        if (scaleInHeld)
            Debug.Log("Scale In");

        if (scaleOutHeld)
            Debug.Log("Scale Out");

        if (interactionDetector.CurrentTarget == null)
            return;

        ScalableObject scalable =
            interactionDetector.CurrentTarget.GetComponent<ScalableObject>();

        if (scalable == null)
            return;

        float amount = transferSpeed * Time.deltaTime;

        // Absorb scale from object
        if (scaleInHeld)
        {
            if (transform.localScale.x < maxScale &&
                scalable.CanShrink(amount))
            {
                transform.localScale += Vector3.one * amount;
                scalable.Shrink(amount);
            }
        }

        // Give scale to object
        if (scaleOutHeld)
        {
            if (transform.localScale.x > minScale &&
                scalable.CanGrow(amount))
            {
                transform.localScale -= Vector3.one * amount;
                scalable.Grow(amount);
            }
        }
    }
}