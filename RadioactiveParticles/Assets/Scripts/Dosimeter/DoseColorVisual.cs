
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class DoseColorVisual : MonoBehaviour
{
    [SerializeField]
    private Gradient doseGradient;

    private Renderer objectRenderer;
    private Dosimeter dosimeter;
    private MaterialPropertyBlock propertyBlock;

    private void Awake()
    {
        objectRenderer = GetComponent<Renderer>();
        dosimeter = GetComponentInParent<Dosimeter>();
        propertyBlock = new MaterialPropertyBlock();

        if (dosimeter == null)
        {
            Debug.LogError("DoseColorVisual: нет дозиметра", this);
            enabled = false;
            return;
        }
    }

    private void Update()
    {
        Color color = doseGradient.Evaluate(dosimeter.DoseNormalized);

        objectRenderer.GetPropertyBlock(propertyBlock);

        propertyBlock.SetColor("_BaseColor", color);
        propertyBlock.SetColor("_Color", color);

        objectRenderer.SetPropertyBlock(propertyBlock);
    }
}
