using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Mirror : MonoBehaviour
{
    private static readonly List<Mirror> activeMirrors = new();

    private BoxCollider boxCollider;

    public static IReadOnlyList<Mirror> ActiveMirrors => activeMirrors;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
    }

    private void OnEnable()
    {
        if (!activeMirrors.Contains(this))
            activeMirrors.Add(this);
    }

    private void OnDisable()
    {
        activeMirrors.Remove(this);
    }

    public bool TryReflect(
        Vector3 start,
        Vector3 end,
        Vector3 velocity,
        out Vector3 reflectedPosition,
        out Vector3 reflectedVelocity)
    {
        reflectedPosition = end;
        reflectedVelocity = velocity;

        Vector3 localStart =
            transform.InverseTransformPoint(start) - boxCollider.center;

        Vector3 localEnd =
            transform.InverseTransformPoint(end) - boxCollider.center;

        Vector3 direction = localEnd - localStart;

        Vector3 halfSize = boxCollider.size * 0.5f;

        float tEnter = float.NegativeInfinity;
        float tExit = float.PositiveInfinity;

        Vector3 localNormal = Vector3.zero;

        if (!CheckAxis(
            localStart.x,
            direction.x,
            halfSize.x,
            Vector3.right,
            ref tEnter,
            ref tExit,
            ref localNormal))
            return false;

        if (!CheckAxis(localStart.y, direction.y, halfSize.y, Vector3.up,
            ref tEnter, ref tExit, ref localNormal))
            return false;

        if (!CheckAxis(
            localStart.z,
            direction.z,
            halfSize.z,
            Vector3.forward,
            ref tEnter,
            ref tExit,
            ref localNormal))
            return false;

        if (tEnter < 0f || tEnter > 1f || tEnter > tExit)
            return false;

        Vector3 normal =
            transform.TransformDirection(localNormal).normalized;

        Vector3 collisionPoint = Vector3.Lerp(start, end, tEnter);

        Vector3 remainingMovement = end - collisionPoint;

        reflectedPosition =
            collisionPoint +
            Vector3.Reflect(remainingMovement, normal) +
            normal * 0.001f;

        reflectedVelocity = Vector3.Reflect(velocity, normal);

        return true;
    }

    private bool CheckAxis(
        float start,
        float direction,
        float halfSize,
        Vector3 axis,
        ref float tEnter,
        ref float tExit,
        ref Vector3 normal)
    {
        if (Mathf.Abs(direction) < 0.000001f)
            return Mathf.Abs(start) <= halfSize;

        float t1 = (-halfSize - start) / direction;
        float t2 = (halfSize - start) / direction;

        Vector3 entryNormal = direction > 0f ? -axis : axis;

        if (t1 > t2)
        {
            float temp = t1;
            t1 = t2;
            t2 = temp;
        }

        if (t1 > tEnter)
        {
            tEnter = t1;
            normal = entryNormal;
        }

        tExit = Mathf.Min(tExit, t2);

        return tEnter <= tExit;
    }

    private void OnDrawGizmosSelected()
    {
        BoxCollider collider = GetComponent<BoxCollider>();

        if (collider == null)
            return;

        Matrix4x4 oldMatrix = Gizmos.matrix;

        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.color = Color.cyan;

        Gizmos.DrawWireCube(collider.center, collider.size);

        Gizmos.matrix = oldMatrix;
    }
}
