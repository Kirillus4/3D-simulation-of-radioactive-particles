using System.Collections.Generic;
using UnityEngine;

public class ElectricField : MonoBehaviour, IEquipmentSettings
{
    public void EditSettings(IEquipmentControls controls)
    {
        controls.Slider("Радиус поля", radius, 0.1f, 20f, value => radius = value);
        controls.Slider("Напряжённость", strength, 0f, 100f, value => strength = value);
        controls.Toggle("Положительный заряд", isPositive, value => isPositive = value);
    }

    private static readonly List<ElectricField> activeFields = new();

    [SerializeField, Min(0.1f)]
    private float radius = 5f;

    [SerializeField, Min(0f)]
    private float strength = 1f;

    [SerializeField]
    private bool isPositive = true;

    public static IReadOnlyList<ElectricField> ActiveFields => activeFields;

    public float Radius => radius;
    public float Strength => strength;
    public Vector3 Position => transform.position;
    public float Polarity => isPositive ? 1f : -1f;
    public bool IsPositive => isPositive;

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

        if (distance <= 0.001f || distance >= radius)
            return Vector3.zero;

        float intensity = strength /
            Mathf.Pow(distance + 1f, 2f);

        return offset.normalized * intensity * Polarity;
    }
}
