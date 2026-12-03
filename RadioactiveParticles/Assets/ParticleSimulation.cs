
using System.Collections.Generic;
using UnityEngine;

public class ParticleSimulation : MonoBehaviour
{
    private ParticlePhysics particlePhysics = new ParticlePhysics();

    private readonly List<ParticleData> activeParticles = new();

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
            particlePhysics.Simulate(particle, deltaTime);

            particle.transform.position = particle.Position;
        }
    }
}
