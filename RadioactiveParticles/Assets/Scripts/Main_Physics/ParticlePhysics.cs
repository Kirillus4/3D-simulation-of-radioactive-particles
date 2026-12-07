
using UnityEngine;
using System.Collections.Generic;

public class ParticlePhysics
{
    public void Simulate(
        ParticleData particle,
        float deltaTime,
        IReadOnlyList<MagneticField> magneticFields,
        IReadOnlyList<ElectricField> electricFields,
        IReadOnlyList<GasSource> gasSources,
        IReadOnlyList<Barrier> barriers,
        IReadOnlyList<Mirror> mirrors)
    {
        if (particle == null || !particle.IsAlive || particle.Mass <= 0f)
            return;

        Vector3 totalElectricField = Vector3.zero;

        foreach (ElectricField field in electricFields)
        {
            if (field == null)
                continue;

            totalElectricField += field.GetFieldAt(particle.Position);
        }

        Vector3 electricForce = particle.Charge * totalElectricField;

        Vector3 totalMagneticField = Vector3.zero;

        foreach (MagneticField field in magneticFields)
        {
            if (field == null)
                continue;

            totalMagneticField += field.GetFieldAt(particle.Position);
        }

        Vector3 magneticForce = particle.Charge *
            Vector3.Cross(particle.Velocity, totalMagneticField);

        Vector3 totalForce = electricForce + magneticForce;

        Vector3 acceleration = totalForce / particle.Mass;

        Vector3 newVelocity = particle.Velocity + acceleration * deltaTime;

        float totalGasDensity = 0f;

        foreach (GasSource gasSource in gasSources)
        {
            if (gasSource == null)
                continue;

            float localDensity = gasSource.GetDensityAt(particle.Position);

            totalGasDensity += localDensity * gasSource.SlowdownCoefficient;
        }

        float slowdown = Mathf.Exp(-totalGasDensity * deltaTime);
        newVelocity *= slowdown;

        Vector3 oldPosition = particle.Position;
        Vector3 newPosition = oldPosition + newVelocity * deltaTime;

        foreach (Barrier barrier in barriers)
        {
            if (barrier == null)
                continue;

            if (!barrier.TryGetIntersection(
                oldPosition,
                newPosition,
                out float thickness))
                continue;

            if (barrier.Type == BarrierType.Solid)
            {
                particle.Kill();
                return;
            }

            float attenuation =
                barrier.GetAttenuationFactor(thickness);

            if (Random.value > attenuation)
            {
                particle.Kill();
                return;
            }
        }

        foreach (Mirror mirror in mirrors)
        {
            if (mirror == null)
                continue;

            if (mirror.TryReflect(
                oldPosition,
                newPosition,
                newVelocity,
                out Vector3 reflectedPosition,
                out Vector3 reflectedVelocity))
            {
                newPosition = reflectedPosition;
                newVelocity = reflectedVelocity;
            }
        }

        particle.SetVelocity(newVelocity);
        particle.SetPosition(newPosition);
    }
}
