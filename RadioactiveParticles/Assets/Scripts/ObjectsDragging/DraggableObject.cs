using UnityEngine;

public class DraggableObject : MonoBehaviour, IDraggable
{
    [SerializeField] private string displayName;
    public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;

    private MeshRenderer[] modelParts;
    private Outline outline;
    private Vector3 offset;
    private Vector3 initialScale;
    private float size = 1f;
    private IEquipmentSettings[] settings;

    private void Awake()
    {
        initialScale = transform.localScale;
        modelParts = GetComponentsInChildren<MeshRenderer>();
        settings = GetComponents<IEquipmentSettings>();
        outline = GetComponentInChildren<Outline>(true);
        if (!outline)
        {
            MeshFilter first = GetComponentInChildren<MeshFilter>();
            if (first)
            {
                Transform model = first.transform;
                while (model != transform && model.parent != transform)
                    model = model.parent;
                outline = model.gameObject.AddComponent<Outline>();
            }
        }
        OnHighlight(false);

        if (GetComponentInChildren<Collider>())
            return;
        foreach (MeshFilter filter in GetComponentsInChildren<MeshFilter>())
        {
            if (!filter.sharedMesh)
                continue;
            BoxCollider box = filter.gameObject.AddComponent<BoxCollider>();
            box.center = filter.sharedMesh.bounds.center;
            box.size = filter.sharedMesh.bounds.size;
        }
    }

    public void OnStartDrag()
    {
        Ray ray = Camera.main.ScreenPointToRay(DragManager.PointerPosition);
        Plane plane = new Plane(Vector3.up, transform.position);
        if (plane.Raycast(ray, out float distance))
            offset = transform.position - ray.GetPoint(distance);
    }

    public void OnDrag(Vector3 worldPos)
    {
        Vector3 target = worldPos + offset;
        target.y = transform.position.y;
        transform.position = target;
    }

    public void OnEndDrag() { }

    public void OnHighlight(bool value)
    {
        if (outline)
            outline.enabled = value;
    }

    private float GetBottomY()
    {
        float bottom = float.PositiveInfinity;
        foreach (MeshRenderer part in modelParts)
        {
            if (part && part.enabled && part.gameObject.activeInHierarchy)
                bottom = Mathf.Min(bottom, part.bounds.min.y);
        }
        return float.IsPositiveInfinity(bottom) ? transform.position.y : bottom;
    }

    private void SetSize(float value)
    {
        float bottom = GetBottomY();
        size = value;
        transform.localScale = initialScale * size;
        transform.position += Vector3.up * (bottom - GetBottomY());
    }

    private void SetAngle(float angle)
    {
        Vector3 rotation = transform.localEulerAngles;
        rotation.y = angle;
        transform.localEulerAngles = rotation;
    }

    public void EditSettings(IEquipmentControls controls)
    {
        controls.Slider("Размер", size, 0.25f, 4f, SetSize);
        controls.Angle(Mathf.DeltaAngle(0f, transform.localEulerAngles.y), SetAngle);
        foreach (IEquipmentSettings component in settings)
            component.EditSettings(controls);
    }
}
