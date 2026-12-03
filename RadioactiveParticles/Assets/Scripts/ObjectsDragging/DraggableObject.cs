using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DraggableObject : MonoBehaviour, IDraggable
{
    private Outline _outline;
    private Vector3 _offset;

    private void Awake()
    {
        _outline = GetComponent<Outline>();
        if (_outline != null) _outline.enabled = false;
    }

    public void OnStartDrag()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        Plane plane = new Plane(Vector3.up, transform.position);

        if (plane.Raycast(ray, out float dist))
        {
            _offset = transform.position - ray.GetPoint(dist);
        }
    }

    public void OnDrag(Vector3 worldPos)
    {
        Vector3 target = worldPos + _offset;
        transform.position = new Vector3(target.x, transform.position.y, target.z);
    }

    public void OnEndDrag() { }

    public void OnHighlight(bool isHighlighted)
    {
        if (_outline != null) _outline.enabled = isHighlighted;
    }
}