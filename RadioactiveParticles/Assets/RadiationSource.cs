
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public enum EmissionMode
{
    Sphere,
    Cone,
    Beam
}

public class RadiationSource : MonoBehaviour
{
    // Настройки излучения
    [Header("Emission settings")]
    [SerializeField] private EmissionMode emissionMode;

    [SerializeField, Min(0.1f)]
    private float emissionRate = 100f;

    [SerializeField, Min(0f)]
    private float particleSpeed = 5f;

    [SerializeField, Range(0f, 90f)]
    private float spreadAngle = 30f;

    [SerializeField, Range(-180f, 180f)]
    private float rotationX;

    // Настройки частиц
    [Header("Particle settings")]
    [SerializeField] private GameObject particlePrefab;

    [SerializeField] private bool isEmitting = true;

    [SerializeField, Min(0.1f)]
    private float particleLifetime = 10f;

    // Настройки симуляции
    [Header("Simulation")]
    [SerializeField] private ParticleSimulation particleSimulation;

    // Настройки пула
    [Header("Pool settings")]
    [SerializeField, Min(0)]
    private int prewarmCount = 100;

    [SerializeField, Min(1)]
    private int maxPoolSize = 1000;

    // Хранение пула и активных частиц
    private ObjectPool<GameObject> particlePool;
    private float emissionTimer;
    private readonly List<ActiveParticle> activeParticles = new();

    private class ActiveParticle
    {
        public GameObject Object;

        public ActiveParticle(GameObject obj)
        {
            Object = obj;
        }
    }

    // Инициализация пула
    private void Awake()
    {
        if (particlePrefab == null)
        {
            Debug.LogError("RadiationSource: нет префаба", this);
            enabled = false;
            return;
        }

        if (particleSimulation == null)
        {
            Debug.LogError("RadiationSource: не назначен ParticleSimulation", this);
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

    // Создание новых объектов для пула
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

    // Предварительное заполнение пула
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

    // Проверка времени жизни частиц
    private void UpdateActiveParticles()
    {
        for (int i = activeParticles.Count - 1; i >= 0; i--)
        {
            ActiveParticle particle = activeParticles[i];

            if (particle.Object == null)
            {
                activeParticles.RemoveAt(i);
                continue;
            }

            if (particle.Object.TryGetComponent<ParticleData>(out var data))
            {
                if (!data.IsAlive)
                {
                    particleSimulation.UnregisterParticle(data);
                    particlePool.Release(particle.Object);
                    activeParticles.RemoveAt(i);
                }
            }
            else
            {
                Debug.LogError("RadiationSource: у частицы отсутствует ParticleData", particle.Object);
                particlePool.Release(particle.Object);
                activeParticles.RemoveAt(i);
            }
        }
    }

    // Создание и запуск частиц
    private void EmitParticle()
    {
        Vector3 direction = GetEmissionDirection();
        Quaternion particleRotation = Quaternion.LookRotation(direction);

        GameObject particle = particlePool.Get();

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
            1f, // Масса
            1f, // Заряд
            particleLifetime
        );

        // Временно юзаем rigidbody
        if (particle.TryGetComponent<Rigidbody>(out var rb))
        {
            rb.isKinematic = true;
            rb.detectCollisions = false;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = transform.position;
            rb.rotation = particleRotation;
        }

        particle.SetActive(true);

        activeParticles.Add(new ActiveParticle(particle));
        particleSimulation.RegisterParticle(data);
    }

    // Возврат частиц в пул
    private void ReleaseParticle(GameObject particle)
    {
        if (particle == null)
            return;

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

    // Удаление лишних объектов
    private void DestroyParticle(GameObject particle)
    {
        if (particle != null)
            Destroy(particle);
    }

    // Выбор направления излучения
    private Vector3 GetEmissionDirection()
    {
        Quaternion sourceRotation =
            transform.rotation *
            Quaternion.Euler(rotationX, 0f, 0f);

        switch (emissionMode)
        {
            case EmissionMode.Sphere:
                return Random.onUnitSphere;
            case EmissionMode.Cone:
                return sourceRotation * GetConeDirection();
            case EmissionMode.Beam:
                return sourceRotation * Vector3.forward;
            default:
                return sourceRotation * Vector3.forward;
        }
    }

    // Генерация направления внутри конуса
    private Vector3 GetConeDirection()
    {
        float cosMax = Mathf.Cos(spreadAngle * Mathf.Deg2Rad);
        float cosTheta = Random.Range(cosMax, 1f);
        float sinTheta = Mathf.Sqrt(1f - cosTheta * cosTheta);
        float phi = Random.Range(0f, 2f * Mathf.PI);

        return new Vector3(
            sinTheta * Mathf.Cos(phi),
            sinTheta * Mathf.Sin(phi),
            cosTheta
        );
    }

    // Очистка пула
    private void OnDestroy()
    {
        foreach (ActiveParticle particle in activeParticles)
        {
            if (particle.Object != null &&
                particle.Object.TryGetComponent<ParticleData>(out var data))
            {
                particleSimulation?.UnregisterParticle(data);
            }
        }

        activeParticles.Clear();
        particlePool?.Dispose();
    }
}
