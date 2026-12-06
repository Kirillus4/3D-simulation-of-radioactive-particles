
using System.Collections.Generic;
using UnityEngine;

public class Dosimeter : MonoBehaviour
{
    private static readonly List<Dosimeter> activeDosimeters = new();

    [Header("Detection settings")]
    [SerializeField, Min(0.1f)]
    private float detectionRadius = 5f;

    [SerializeField, Min(0.01f)]
    private float detectorMass = 1f;

    [SerializeField, Min(0f)]
    private float doseSensitivity = 1f;

    [Header("Dose settings")]
    [SerializeField, Min(0.01f)]
    private float criticalDose = 100f;

    [SerializeField]
    private float currentDose;

    public float DetectionRadius => detectionRadius;
    public float DetectorMass => detectorMass;
    public float CriticalDose => criticalDose;
    public float CurrentDose => currentDose;

    public float DoseNormalized =>
        Mathf.Clamp01(currentDose / criticalDose);

    public bool IsCritical => currentDose >= criticalDose;

    private void OnEnable()
    {
        if (!activeDosimeters.Contains(this))
            activeDosimeters.Add(this);
    }

    private void OnDisable()
    {
        activeDosimeters.Remove(this);
    }

    public static void UpdateAll(
        IReadOnlyList<ParticleData> particles,
        float deltaTime)
    {
        foreach (Dosimeter dosimeter in activeDosimeters)
        {
            if (dosimeter == null)
                continue;

            dosimeter.UpdateDose(particles, deltaTime);
        }
    }

    private void UpdateDose(
        IReadOnlyList<ParticleData> particles,
        float deltaTime)
    {
        float doseRate = 0f;

        foreach (ParticleData particle in particles)
        {
            if (particle == null || !particle.IsAlive)
                continue;

            Vector3 offset = particle.Position - transform.position;
            offset.y = 0f;

            if (offset.sqrMagnitude > detectionRadius * detectionRadius)
                continue;

            doseRate += particle.KineticEnergy * doseSensitivity;
        }

        currentDose += doseRate * deltaTime / detectorMass;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
