
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(RadiationSource))]
public class RadiationActivator : MonoBehaviour
{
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

    private void Awake()
    {
        radiationSource = GetComponent<RadiationSource>();

        radiationSource.SetEmitting(false);
    }

    private void Update()
    {
        if (isActivated)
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
            offset.y = 0f;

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

        //Debug.Log("Объект достиг киртической дозы и стал 2 источником", this);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
