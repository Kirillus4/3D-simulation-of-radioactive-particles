using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(RadiationSource))]
public class RadiationActivator : MonoBehaviour, IEquipmentSettings
{
    public void EditSettings(IEquipmentControls controls)
    {
        controls.Slider("Радиус регистрации", detectionRadius, 0.1f, 5f, value => detectionRadius = value);
        controls.Slider("Масса стержня", detectorMass, 0.01f, 10f, value => detectorMass = value);
        controls.Slider("Чувствительность", doseSensitivity, 0f, 10f, value => doseSensitivity = value);
        controls.Slider("Доза для включения", criticalDose, 0.01f, 500f, value => criticalDose = value);
    }

    [Header("Detection settings")]
    [SerializeField, Min(0.1f)]
    private float detectionRadius = 5f;

    [SerializeField, Min(0.01f)]
    private float detectorMass = 1f;

    [SerializeField, Min(0f)]
    private float doseSensitivity = 1f;

    [Header("Activation settings")]
    [SerializeField, Min(0.01f)]
    private float criticalDose = 100f;

    [SerializeField]
    private float currentDose;

    private RadiationSource radiationSource;
    private bool isActivated;
    public bool Activated => isActivated;
    public float CurrentDose => currentDose;
    public float CriticalDose => criticalDose;

    private void Awake()
    {
        radiationSource = GetComponent<RadiationSource>();

        radiationSource.SetEmitting(false);
    }

    private void Update()
    {
        if (isActivated || Time.deltaTime <= 0f)
            return;

        UpdateDose();

        if (currentDose >= criticalDose)
            Activate();
    }

    private void UpdateDose()
    {
        float doseRate = 0f;

        IReadOnlyList<ParticleData> particles =
            ParticleSimulation.Instance.GetActiveParticles();

        foreach (ParticleData particle in particles)
        {
            if (particle == null || !particle.IsAlive)
                continue;

            Vector3 offset = particle.Position - transform.position;

            if (offset.sqrMagnitude > detectionRadius * detectionRadius)
                continue;

            doseRate += particle.KineticEnergy * doseSensitivity;
        }

        currentDose += doseRate * Time.deltaTime / detectorMass;
    }

    private void Activate()
    {
        isActivated = true;
        radiationSource.SetEmitting(true);

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
