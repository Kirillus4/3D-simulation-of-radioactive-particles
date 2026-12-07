
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class ParticleSimulation : MonoBehaviour
{
    public static ParticleSimulation Instance { get; private set; }

    private ParticlePhysics particlePhysics = new ParticlePhysics();

    private readonly List<ParticleData> activeParticles = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError("На сцене уже есть ParticleSimulation.", this);
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void RegisterParticle(ParticleData particle)
    {
        if (particle != null && !activeParticles.Contains(particle))
            activeParticles.Add(particle);
    }

    public void UnregisterParticle(ParticleData particle)
    {
        activeParticles.Remove(particle);
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0f)
            return;

        for (int i = activeParticles.Count - 1; i >= 0; i--)
        {
            ParticleData particle = activeParticles[i];

            if (particle == null)
            {
                activeParticles.RemoveAt(i);
                continue;
            }

            if (!particle.IsAlive)
                continue;

            particle.AdvanceAge(deltaTime);

            particlePhysics.Simulate(
                particle,
                deltaTime,
                MagneticField.ActiveFields,
                ElectricField.ActiveFields,
                GasSource.ActiveSources,
                Barrier.ActiveBarriers,
                Mirror.ActiveMirrors
            );

            if (particle.IsAlive)
                particle.transform.position = particle.Position;
        }

        Dosimeter.UpdateAll(activeParticles, deltaTime);
    }

    public IReadOnlyList<ParticleData> GetActiveParticles()
    {
        return activeParticles;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
