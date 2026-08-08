using UnityEngine;

public class ScalableObject : MonoBehaviour
{
    [Header("Settings")]
    public float transferablePercent = 30f;
    public float maxGrowthPercent = 100f;

    private Vector3 initialScale;

    private float MinScale =>
        initialScale.x * (1f - transferablePercent / 100f);

    private float MaxScale =>
        initialScale.x * (1f + maxGrowthPercent / 100f);

    public float CurrentScale => transform.localScale.x;

    private void Awake()
    {
        initialScale = transform.localScale;
    }

    public bool CanShrink(float amount)
    {
        return CurrentScale - amount >= MinScale;
    }

    public bool CanGrow(float amount)
    {
        return CurrentScale + amount <= MaxScale;
    }

    public void Shrink(float amount)
    {
        if (!CanShrink(amount))
            amount = CurrentScale - MinScale;

        transform.localScale -= Vector3.one * amount;
    }

    public void Grow(float amount)
    {
        if (!CanGrow(amount))
            amount = MaxScale - CurrentScale;

        transform.localScale += Vector3.one * amount;
    }
}