
using System.Collections.Generic;
using UnityEngine;

public class GasSource : MonoBehaviour
{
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
