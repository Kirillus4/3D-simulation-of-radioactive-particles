
using UnityEngine;

public static class ParticleMeshGenerator
{
    public static Mesh CreateMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Custom Particle Mesh";

        const int longitude = 16;
        const int latitude = 12;

        Vector3[] vertices = new Vector3[(latitude + 1) * (longitude + 1)];
        int[] triangles = new int[latitude * longitude * 6];

        for (int y = 0; y <= latitude; y++)
        {
            float v = (float)y / latitude;
            float phi = v * Mathf.PI;

            for (int x = 0; x <= longitude; x++)
            {
                float u = (float)x / longitude;
                float theta = u * Mathf.PI * 2f;

                Vector3 direction = new Vector3(
                    Mathf.Sin(phi) * Mathf.Cos(theta),
                    Mathf.Cos(phi),
                    Mathf.Sin(phi) * Mathf.Sin(theta)
                );

                float distortion =
                    1f
                    + 0.03f * Mathf.Sin(theta * 2f + phi)
                    + 0.025f * Mathf.Sin(phi * 3f - theta * 2f)
                    + 0.015f * Mathf.Cos(theta * 3f + phi * 2f);

                Vector3 vertex = direction * distortion * 0.5f;

                int index = y * (longitude + 1) + x;

                vertices[index] = vertex;
            }
        }

        int triangleIndex = 0;

        for (int y = 0; y < latitude; y++)
        {
            for (int x = 0; x < longitude; x++)
            {
                int current = y * (longitude + 1) + x;
                int next = current + longitude + 1;

                triangles[triangleIndex++] = current;
                triangles[triangleIndex++] = current + 1;
                triangles[triangleIndex++] = next;

                triangles[triangleIndex++] = current + 1;
                triangles[triangleIndex++] = next + 1;
                triangles[triangleIndex++] = next;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        return mesh;
    }
}
