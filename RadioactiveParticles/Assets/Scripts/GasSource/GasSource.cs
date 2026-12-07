using System.Collections.Generic;
using UnityEngine;

public class GasSource : MonoBehaviour, IEquipmentSettings
{
    public void EditSettings(IEquipmentControls controls)
    {
        controls.Slider("Радиус зоны", radius, 0.1f, 20f, value => radius = value);
        controls.Slider("Плотность", density, 0f, 10f, value => density = value);
        controls.Slider("Убывание плотности", densityFalloff, 0f, 5f, value => densityFalloff = value);
        controls.Slider("Коэффициент замедления", slowdownCoefficient, 0f, 5f, value => slowdownCoefficient = value);
    }

    private static readonly List<GasSource> activeSources = new();

    [Header("Gas settings")]
    [SerializeField, Min(0.1f)]
    private float radius = 5f;

    [SerializeField, Min(0f)]
    private float density = 1f;

    [SerializeField, Min(0f)]
    private float densityFalloff = 0.5f;

    [SerializeField, Min(0f)]
    private float slowdownCoefficient = 1f;

    public static IReadOnlyList<GasSource> ActiveSources => activeSources;

    public float Radius => radius;
    public float Density => density;
    public float DensityFalloff => densityFalloff;
    public float SlowdownCoefficient => slowdownCoefficient;
    public Vector3 Position => transform.position;

    private void OnEnable()
    {
        if (!activeSources.Contains(this))
            activeSources.Add(this);
    }

    private void OnDisable()
    {
        activeSources.Remove(this);
    }

    public float GetDensityAt(Vector3 position)
    {
        Vector3 offset = position - transform.position;
        offset.y = 0f;

        float distance = offset.magnitude;

        if (distance >= radius)
            return 0f;

        return density * Mathf.Exp(-densityFalloff * distance);
    }
}
