using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Highlightable : MonoBehaviour
{
    [SerializeField] private float darkenAmount = 0.7f;

    private Renderer rend;
    private MaterialPropertyBlock propertyBlock;
    private Color originalColor;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        propertyBlock = new MaterialPropertyBlock();

        originalColor = rend.sharedMaterial.color;
    }

    public void Highlight(bool value)
    {
        rend.GetPropertyBlock(propertyBlock);

        propertyBlock.SetColor("_BaseColor",
            value ? originalColor * darkenAmount : originalColor);

        rend.SetPropertyBlock(propertyBlock);
    }
}   