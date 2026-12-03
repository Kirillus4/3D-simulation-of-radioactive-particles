using UnityEngine;

public class ParticlePhysics
{
    // Расчёт движения частицы
    public void Simulate(ParticleData particle, float deltaTime)
    {
        if (particle == null || !particle.IsAlive)
            return;

        Vector3 newPosition =
            particle.Position + particle.Velocity * deltaTime;

        particle.SetPosition(newPosition);
    }
}