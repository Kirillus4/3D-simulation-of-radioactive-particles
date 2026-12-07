using System.Collections.Generic;
using UnityEngine;

public enum BarrierType
{
    Solid,
    Configurable
}

[RequireComponent(typeof(BoxCollider))]
public class Barrier : MonoBehaviour, IEquipmentSettings
{
    private static readonly string[] Modes = { "Глухая", "Проницаемая" };

    public void EditSettings(IEquipmentControls controls)
    {
        controls.Choice((int)barrierType, Modes, value => barrierType = (BarrierType)value);
        if (barrierType == BarrierType.Configurable)
        {
            controls.Slider("Плотность", density, 0f, 10f, value => density = value);
            controls.Slider("Коэффициент ослабления", attenuationCoefficient, 0f, 5f, value => attenuationCoefficient = value);
        }
    }

    private static readonly List<Barrier> activeBarriers = new();

    [Header("Barrier settings")]
    [SerializeField] private BarrierType barrierType;

    [Header("Material settings")]
    [SerializeField, Min(0f)]
    private float density = 1f;

    [SerializeField, Min(0f)]
    private float attenuationCoefficient = 1f;

    private BoxCollider boxCollider;

    public static IReadOnlyList<Barrier> ActiveBarriers => activeBarriers;

    public BarrierType Type => barrierType;
    public float Density => density;
    public float AttenuationCoefficient => attenuationCoefficient;

    public Vector3 Position => transform.position;
    public Vector3 Right => transform.right;
    public Vector3 Forward => transform.forward;

    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider>();
    }

    private void OnEnable()
    {
        if (!activeBarriers.Contains(this))
            activeBarriers.Add(this);
    }

    private void OnDisable()
    {
        activeBarriers.Remove(this);
    }

    private Vector3 GetHalfSize()
    {
        Vector3 scale = transform.lossyScale;

        return new Vector3(
            boxCollider.size.x * Mathf.Abs(scale.x) * 0.5f,
            boxCollider.size.y * Mathf.Abs(scale.y) * 0.5f,
            boxCollider.size.z * Mathf.Abs(scale.z) * 0.5f
        );
    }

    public bool ContainsPoint(Vector3 worldPosition)
    {
        Vector3 localPosition =
            transform.InverseTransformPoint(worldPosition)
            - boxCollider.center;

        Vector3 halfSize = boxCollider.size * 0.5f;

        return Mathf.Abs(localPosition.x) <= halfSize.x &&
               Mathf.Abs(localPosition.y) <= halfSize.y &&
               Mathf.Abs(localPosition.z) <= halfSize.z;
    }

    public bool TryGetIntersection(
        Vector3 start,
        Vector3 end,
        out float thickness)
    {
        thickness = 0f;

        Vector3 localStart =
            transform.InverseTransformPoint(start) - boxCollider.center;

        Vector3 localEnd =
            transform.InverseTransformPoint(end) - boxCollider.center;

        Vector3 direction = localEnd - localStart;

        Vector3 halfSize = boxCollider.size * 0.5f;

        float tEnter = 0f;
        float tExit = 1f;

        if (!ClipAxis(
            localStart.x, direction.x,
            -halfSize.x, halfSize.x,
            ref tEnter, ref tExit))
            return false;

        if (!ClipAxis(localStart.y, direction.y, -halfSize.y, halfSize.y, ref tEnter, ref tExit))
            return false;

        if (!ClipAxis(
            localStart.z, direction.z,
            -halfSize.z, halfSize.z,
            ref tEnter, ref tExit))
            return false;

        if (tExit - tEnter <= 0.000001f)
            return false;

        thickness =
            Vector3.Distance(start, end) * (tExit - tEnter);

        return true;
    }

    private bool ClipAxis(
        float start,
        float direction,
        float min,
        float max,
        ref float tEnter,
        ref float tExit)
    {
        if (Mathf.Abs(direction) < 0.000001f)
            return start >= min && start <= max;

        float t1 = (min - start) / direction;
        float t2 = (max - start) / direction;

        if (t1 > t2)
        {
            float temp = t1;
            t1 = t2;
            t2 = temp;
        }

        tEnter = Mathf.Max(tEnter, t1);
        tExit = Mathf.Min(tExit, t2);

        return tEnter <= tExit;
    }

    public float GetAttenuationFactor(float thickness)
    {
        if (barrierType == BarrierType.Solid)
            return 0f;

        float exponent =
            attenuationCoefficient * density * thickness;

        return Mathf.Exp(-exponent);
    }

    private void OnDrawGizmosSelected()
    {
        BoxCollider collider = GetComponent<BoxCollider>();

        if (collider == null)
            return;

        Matrix4x4 oldMatrix = Gizmos.matrix;

        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.color = barrierType == BarrierType.Solid
            ? Color.red
            : Color.yellow;

        Gizmos.DrawWireCube(collider.center, collider.size);

        Gizmos.matrix = oldMatrix;
    }
}
