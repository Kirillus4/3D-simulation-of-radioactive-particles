using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class RadiusVisual : MonoBehaviour
{
    [SerializeField, Min(3)]
    private int segments = 100;

    private LineRenderer lineRenderer;
    private MagneticField magneticField;
    private float lastRadius = -1f;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        magneticField = GetComponentInParent<MagneticField>();

        if (magneticField == null)
        {
            Debug.LogError("RadiusVisual: MagneticField не найден!", this);
            enabled = false;
            return;
        }

        lineRenderer.useWorldSpace = false;
        lineRenderer.loop = true;

        DrawCircle();
    }

    private void Update()
    {
        if (magneticField.Radius != lastRadius)
            DrawCircle();
    }

    private void DrawCircle()
    {
        float radius = magneticField.Radius;

        lineRenderer.positionCount = segments;

        for (int i = 0; i < segments; i++)
        {
            float angle = 2f * Mathf.PI * i / segments;

            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            lineRenderer.SetPosition(i, new Vector3(x, 0f, z));
        }

        lastRadius = radius;
    }
}