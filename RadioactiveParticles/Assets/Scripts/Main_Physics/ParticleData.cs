
using UnityEngine;

public class ParticleData : MonoBehaviour
{
    [Header("Physical characteristics")]
    [SerializeField] private float mass = 1f;
    [SerializeField] private float charge = 1f;
    [SerializeField] private float kineticEnergy;


    [Header("Movement")]
    [SerializeField] private Vector3 position;
    [SerializeField] private Vector3 velocity;


    [Header("Lifetime")]
    [SerializeField] private float age;
    [SerializeField] private float lifetime = 10f;


    public float Mass => mass;
    public float Charge => charge;
    public float KineticEnergy => kineticEnergy;
    public Vector3 Position => position;
    public Vector3 Velocity => velocity;
    public float Age => age;
    public float Lifetime => lifetime;


    public bool IsAlive => age < lifetime;


    public void Initialize(
        Vector3 initialPosition,
        Vector3 initialVelocity,
        float initialMass,
        float initialCharge,
        float initialLifetime)
    {
        position = initialPosition;
        velocity = initialVelocity;
        mass = initialMass;
        charge = initialCharge;
        lifetime = initialLifetime;

        age = 0f;
        UpdateKineticEnergy();
    }


    
    public void SetPosition(Vector3 newPosition)
    {
        position = newPosition;
    }


    
    public void AdvanceAge(float deltaTime)
    {
        age += deltaTime;
    }


    
    public void SetVelocity(Vector3 newVelocity)
    {
        velocity = newVelocity;
        UpdateKineticEnergy();
    }


    
    private void UpdateKineticEnergy()
    {
        kineticEnergy = 0.5f * mass * velocity.sqrMagnitude;
    }


    
    public void ResetState()
    {
        mass = 1f;
        charge = 1f;
        kineticEnergy = 0f;
        position = Vector3.zero;
        velocity = Vector3.zero;
        age = 0f;
        lifetime = 0f;
    }


    public void Kill()
    {
        age = lifetime;
    }
}
