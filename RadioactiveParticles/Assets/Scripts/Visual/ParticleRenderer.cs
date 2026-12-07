
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class ParticleRenderer : MonoBehaviour
{
    private const int MaxInstancesPerBatch = 1023;

    [Header("Particle prefab")]
    [SerializeField] private GameObject particlePrefab;

    [Header("Particle material")]
    [SerializeField] private Material particleMaterial;

    private Mesh particleMesh;

    private readonly Dictionary<ParticleData, Transform> visualTransforms = new();

    private readonly Matrix4x4[] matrices =
        new Matrix4x4[MaxInstancesPerBatch];

    private void Awake()
    {
        if (particlePrefab == null)
        {
            Debug.LogError("ParticleRenderer: не назначен Particle Prefab", this);
            enabled = false;
            return;
        }

        if (particleMaterial == null)
        {
            Debug.LogError("ParticleRenderer: не назначен Particle Material", this);
            enabled = false;
            return;
        }

        particleMesh = ParticleMeshGenerator.CreateMesh();

        if (!particleMaterial.enableInstancing)
        {
            Debug.LogError(
                "В материале частиц выключен GPU Instancing.",
                this
            );

            enabled = false;
        }
    }

    private void LateUpdate()
    {
        if (ParticleSimulation.Instance == null)
            return;

        IReadOnlyList<ParticleData> particles =
            ParticleSimulation.Instance.GetActiveParticles();

        int instanceCount = 0;

        foreach (ParticleData particle in particles)
        {
            if (particle == null || !particle.IsAlive)
                continue;

            if (!visualTransforms.TryGetValue(particle, out Transform visualTransform))
            {
                MeshRenderer meshRenderer =
                    particle.GetComponentInChildren<MeshRenderer>(true);

                MeshFilter meshFilter =
                    particle.GetComponentInChildren<MeshFilter>(true);

                if (meshRenderer == null || meshFilter == null)
                    continue;

                meshRenderer.enabled = false;

                visualTransform = meshFilter.transform;
                visualTransforms.Add(particle, visualTransform);
            }

            matrices[instanceCount] = visualTransform.localToWorldMatrix;
            instanceCount++;

            if (instanceCount >= MaxInstancesPerBatch)
            {
                DrawInstances(instanceCount);
                instanceCount = 0;
            }
        }

        if (instanceCount > 0)
            DrawInstances(instanceCount);
    }

    private void DrawInstances(int count)
    {
        Graphics.DrawMeshInstanced(
            particleMesh,
            0,
            particleMaterial,
            matrices,
            count,
            null,
            ShadowCastingMode.Off,
            false
        );
    }

    public void ClearCache()
    {
        visualTransforms.Clear();
    }

    private void OnDestroy()
    {
        if (particleMesh != null)
            Destroy(particleMesh);
    }
}
