using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public enum EmissionMode
{
    Sphere,
    Cone,
    Beam
}

public class RadiationSource : MonoBehaviour, IEquipmentSettings
{
    private static readonly string[] Modes = { "Сфера", "Конус", "Луч" };

    public void EditSettings(IEquipmentControls controls)
    {
        controls.Choice((int)emissionMode, Modes, value => emissionMode = (EmissionMode)value);
        if (!TryGetComponent<RadiationActivator>(out _))
        {
            controls.Toggle("Излучение", isEmitting, SetEmitting);
        }
        controls.Slider("Частиц в секунду", emissionRate, 0.1f, 500f, value => emissionRate = value);
        controls.Slider("Скорость частиц", particleSpeed, 0f, 30f, value => particleSpeed = value);
        controls.Slider("Время жизни, с", particleLifetime, 0.1f, 30f, value => particleLifetime = value);
        if (emissionMode == EmissionMode.Cone)
            controls.Slider("Угол от оси конуса, °", spreadAngle, 0f, 90f, value => spreadAngle = value);
    }

    [Header("Emission settings")]
    [SerializeField] private EmissionMode emissionMode;

    [SerializeField, Min(0.1f)]
    private float emissionRate = 100f;

    [SerializeField, Min(0f)]
    private float particleSpeed = 5f;

    [SerializeField, Range(0f, 90f)]
    private float spreadAngle = 30f;

    [SerializeField, Range(-180f, 180f)]
    private float rotationY;

    [Header("Particle settings")]
    [SerializeField] private GameObject particlePrefab;

    [SerializeField] private bool isEmitting = true;

    [SerializeField, Min(0.1f)]
    private float particleLifetime = 10f;

    private ParticleSimulation particleSimulation;

    [Header("Pool settings")]
    [SerializeField, Min(0)]
    private int prewarmCount = 100;

    [SerializeField, Min(1)]
    private int maxPoolSize = 1000;

    private ObjectPool<GameObject> particlePool;
    private float emissionTimer;
    private readonly List<GameObject> activeParticles = new();

    private void Awake()
    {
        if (rotationY != 0f)
        {
            transform.Rotate(Vector3.up, rotationY, Space.World);
            rotationY = 0f;
        }

        particleSimulation = ParticleSimulation.Instance;

        if (particleSimulation == null)
        {
            Debug.LogError("RadiationSource: нет ParticleSimulation", this);
            enabled = false;
            return;
        }

        if (particlePrefab == null)
        {
            Debug.LogError("RadiationSource: нет префаба", this);
            enabled = false;
            return;
        }

        particlePool = new ObjectPool<GameObject>(
            createFunc: CreateParticle,
            actionOnGet: null,
            actionOnRelease: ReleaseParticle,
            actionOnDestroy: DestroyParticle,
            collectionCheck: true,
            defaultCapacity: prewarmCount,
            maxSize: maxPoolSize
        );

        PrewarmPool();
    }

    private GameObject CreateParticle()
    {
        GameObject particle = Instantiate(particlePrefab);
        particle.SetActive(false);

        if (particle.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.isKinematic = true;
            rb.detectCollisions = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        return particle;
    }

    private void PrewarmPool()
    {
        List<GameObject> prewarmed = new List<GameObject>();

        for (int i = 0; i < prewarmCount && particlePool.CountAll < maxPoolSize; i++)
        {
            prewarmed.Add(particlePool.Get());
        }

        foreach (GameObject particle in prewarmed)
        {
            particlePool.Release(particle);
        }
    }

    private void Update()
    {
        UpdateActiveParticles();

        if (!isEmitting || emissionRate <= 0f)
            return;

        emissionTimer += Time.deltaTime;
        float emissionInterval = 1f / emissionRate;

        while (emissionTimer >= emissionInterval)
        {
            EmitParticle();
            emissionTimer -= emissionInterval;
        }
    }

    private void UpdateActiveParticles()
    {
        for (int i = activeParticles.Count - 1; i >= 0; i--)
        {
            GameObject particle = activeParticles[i];

            if (particle == null)
            {
                activeParticles.RemoveAt(i);
                continue;
            }

            if (particle.TryGetComponent<ParticleData>(out var data))
            {
                if (!data.IsAlive)
                {
                    particleSimulation.UnregisterParticle(data);
                    particlePool.Release(particle);
                    activeParticles.RemoveAt(i);
                }
            }
            else
            {
                Debug.LogError("RadiationSource: у частицы нет ParticleData", particle);
                particlePool.Release(particle);
                activeParticles.RemoveAt(i);
            }
        }
    }

    private void EmitParticle()
    {
        Vector3 direction = GetEmissionDirection();
        Quaternion particleRotation = Quaternion.LookRotation(direction);

        GameObject particle = particlePool.Get();

        if (particle.TryGetComponent<TrailRenderer>(out var trail))
        {
            trail.emitting = false;
            trail.Clear();
        }

        particle.transform.SetParent(null);
        particle.transform.SetPositionAndRotation(
            transform.position,
            particleRotation
        );
        particle.transform.localScale = particlePrefab.transform.localScale;

        if (!particle.TryGetComponent<ParticleData>(out var data))
        {
            Debug.LogError("RadiationSource: у префаба отсутствует ParticleData", particle);
            particlePool.Release(particle);
            return;
        }

        data.Initialize(
            transform.position,
            direction * particleSpeed,
            1f,
            1f,
            particleLifetime
        );

        particle.SetActive(true);

        if (particle.TryGetComponent<TrailRenderer>(out trail))
        {
            trail.Clear();
            trail.emitting = true;
        }

        activeParticles.Add(particle);
        particleSimulation.RegisterParticle(data);
    }

    public void SetEmitting(bool value)
    {
        isEmitting = value;
        emissionTimer = 0f;
    }

    private void ReleaseParticle(GameObject particle)
    {
        if (particle == null)
            return;

        if (particle.TryGetComponent<TrailRenderer>(out var trail))
        {
            trail.emitting = false;
            trail.Clear();
        }

        if (particle.TryGetComponent<ParticleData>(out var data))
        {
            data.ResetState();
        }

        if (particle.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            rb.detectCollisions = false;
        }

        particle.transform.SetParent(null);
        particle.transform.SetPositionAndRotation(
            transform.position,
            transform.rotation
        );
        particle.transform.localScale = particlePrefab.transform.localScale;

        particle.SetActive(false);
    }

    private void DestroyParticle(GameObject particle)
    {
        if (particle != null)
            Destroy(particle);
    }

    private Vector3 GetEmissionDirection()
    {
        Vector3 baseDirection = Vector3.ProjectOnPlane(
            transform.forward,
            Vector3.up
        ).normalized;

        if (baseDirection == Vector3.zero)
            baseDirection = Vector3.forward;

        float angle = 0f;
        if (emissionMode == EmissionMode.Sphere)
            angle = Random.Range(0f, 360f);
        else if (emissionMode == EmissionMode.Cone)
            angle = Random.Range(-spreadAngle, spreadAngle);

        return Quaternion.AngleAxis(angle, Vector3.up) * baseDirection;
    }

    public void ClearParticles()
    {
        foreach (GameObject particle in activeParticles)
        {
            if (particle != null &&
                particle.TryGetComponent<ParticleData>(out var data))
            {
                if (particleSimulation)
                    particleSimulation.UnregisterParticle(data);
                particle.SetActive(false);
                Destroy(particle);
            }
        }

        activeParticles.Clear();
    }

    private void OnDestroy()
    {
        ClearParticles();
        particlePool?.Dispose();
    }
}
