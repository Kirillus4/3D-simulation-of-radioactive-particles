using UnityEngine;

public class DragManager : MonoBehaviour
{
    private Camera _cam;
    private IDraggable _currentDraggable;
    private IDraggable _currentHovered;
    private Plane _dragPlane = new Plane(Vector3.up, Vector3.zero);

    private void Start() => _cam = Camera.main;

    private void Update()
    {
        Ray ray = _cam.ScreenPointToRay(Input.mousePosition);

        if (Input.GetMouseButtonDown(0))
        {
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (hit.collider.TryGetComponent(out IDraggable draggable))
                {
                    _currentDraggable = draggable;
                    _dragPlane = new Plane(Vector3.up, hit.transform.position);
                    _currentDraggable.OnStartDrag();
                }
            }
        }
        else if (Input.GetMouseButton(0) && _currentDraggable != null)
        {
            if (_dragPlane.Raycast(ray, out float distance))
            {
                _currentDraggable.OnDrag(ray.GetPoint(distance));
            }
        }
        else if (Input.GetMouseButtonUp(0) && _currentDraggable != null)
        {
            _currentDraggable.OnEndDrag();
            _currentDraggable = null;
        }

        if (_currentDraggable == null)
        {
            if (Physics.Raycast(ray, out RaycastHit hoverHit) && hoverHit.collider.TryGetComponent(out IDraggable hoverDraggable))
            {
                if (_currentHovered != hoverDraggable)
                {
                    if (_currentHovered != null) _currentHovered.OnHighlight(false);
                    _currentHovered = hoverDraggable;
                    _currentHovered.OnHighlight(true);
                }
            }
            else
            {
                if (_currentHovered != null)
                {
                    _currentHovered.OnHighlight(false);
                    _currentHovered = null;
                }
            }
        }
    }
}