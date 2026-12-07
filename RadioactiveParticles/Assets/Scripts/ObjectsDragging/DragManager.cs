using System;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DragManager : MonoBehaviour
{
    public DraggableObject Selected { get; private set; }
    public event Action SelectionChanged;

    private Camera sceneCamera;
    private EquipmentPanel panel;
    private LabExperiments lab;
    private LabControls menu;
    private Plane dragPlane;
    private bool dragging;

    public static Vector2 PointerPosition
    {
        get
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current == null ? Vector2.zero : Mouse.current.position.ReadValue();
#else
            return Input.mousePosition;
#endif
        }
    }

    private void Start()
    {
        sceneCamera = Camera.main;
        panel = GetComponent<EquipmentPanel>();
        lab = FindFirstObjectByType<LabExperiments>();
        menu = FindFirstObjectByType<LabControls>();
    }

    public void SelectObject(DraggableObject item)
    {
        dragging = false;
        if (Selected)
            Selected.OnHighlight(false);
        Selected = item;
        if (Selected)
            Selected.OnHighlight(true);
        SelectionChanged?.Invoke();
    }

    private void Update()
    {
        if (!sceneCamera)
            return;
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null)
            return;
        bool pressed = Mouse.current.leftButton.wasPressedThisFrame;
        bool held = Mouse.current.leftButton.isPressed;
#else
        bool pressed = Input.GetMouseButtonDown(0);
        bool held = Input.GetMouseButton(0);
#endif
#if ENABLE_INPUT_SYSTEM
        bool cancel = Mouse.current.rightButton.wasPressedThisFrame;
#else
        bool cancel = Input.GetMouseButtonDown(1);
#endif
        if (lab && cancel)
            lab.Pending = -1;

        Vector2 pointer = PointerPosition;
        Ray ray = sceneCamera.ScreenPointToRay(pointer);
        if (pressed)
        {
            if (panel && panel.ContainsPointer(pointer))
                return;
            if (EventSystem.current && EventSystem.current.IsPointerOverGameObject())
                return;

            if (menu && menu.ContainsPointer(pointer))
                return;
            if (lab && lab.Pending >= 0)
            {
                Plane table = new Plane(Vector3.up, Vector3.up * 0.5f);
                if (table.Raycast(ray, out float depth))
                {
                    Vector3 point = ray.GetPoint(depth);
                    if (Mathf.Abs(point.x) <= 10f && Mathf.Abs(point.z) <= 10f)
                        SelectObject(lab.Place(point));
                }
                return;
            }

            DraggableObject target = null;
            float nearest = float.PositiveInfinity;
            foreach (RaycastHit hit in Physics.RaycastAll(ray))
            {
                DraggableObject item = hit.collider.GetComponentInParent<DraggableObject>();
                if (item && hit.distance < nearest)
                {
                    target = item;
                    nearest = hit.distance;
                }
            }

            SelectObject(target);
            dragging = Selected != null;
            if (dragging)
            {
                Selected.OnStartDrag();
                dragPlane = new Plane(Vector3.up, Selected.transform.position);
            }
        }

        if (!dragging || !Selected)
            return;

        if (!held)
        {
            Selected.OnEndDrag();
            dragging = false;
        }
        else if (dragPlane.Raycast(ray, out float distance))
        {
            Selected.OnDrag(ray.GetPoint(distance));
        }
    }
}
