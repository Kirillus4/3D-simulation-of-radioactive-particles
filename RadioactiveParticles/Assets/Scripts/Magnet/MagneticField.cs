using System.Collections.Generic;
using UnityEngine;

public class MagneticField : MonoBehaviour, IEquipmentSettings
{
    public void EditSettings(IEquipmentControls controls)
    {
        controls.Slider("Радиус поля", radius, 0.1f, 20f, value => radius = value);
        controls.Slider("Индукция поля", strength, 0f, 100f, value => strength = value);
    }

    private static readonly List<MagneticField> activeFields = new();

    [SerializeField, Min(0.1f)]
    private float radius = 5f;

    [SerializeField, Min(0f)]
    private float strength = 1f;

    public static IReadOnlyList<MagneticField> ActiveFields => activeFields;

    public float Radius => radius;
    public float Strength => strength;
    public Vector3 Position => transform.position;

    private void OnEnable()
    {
        if (!activeFields.Contains(this))
            activeFields.Add(this);
    }

    private void OnDisable()
    {
        activeFields.Remove(this);
    }

    public Vector3 GetFieldAt(Vector3 position)
    {
        Vector3 offset = position - transform.position;
        offset.y = 0f;

        float distance = offset.magnitude;

        if (distance >= radius)
            return Vector3.zero;

        Vector3 dipoleAxis = Vector3.up;
        Vector3 radialDirection = offset.normalized;

        float axialComponent = Vector3.Dot(dipoleAxis, radialDirection);

        Vector3 fieldDirection =
            3f * axialComponent * radialDirection - dipoleAxis;

        float intensity = strength /
            Mathf.Pow(Mathf.Max(distance, 0.5f) + 1f, 3f);

        return fieldDirection * intensity;
    }
}
