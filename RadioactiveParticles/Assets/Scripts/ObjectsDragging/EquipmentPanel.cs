using System;
using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public interface IEquipmentSettings
{
    void EditSettings(IEquipmentControls controls);
}

public interface IEquipmentControls
{
    void Slider(string label, float value, float min, float max, Action<float> changed);
    void Angle(float value, Action<float> changed);
    void Toggle(string label, bool value, Action<bool> changed);
    void Choice(int selected, string[] options, Action<int> changed);
}

public class EquipmentPanel : MonoBehaviour
{
    [SerializeField] private EquipmentCanvas canvasPrefab;

    [SerializeField] private EquipmentCanvas sceneCanvas;

    private DragManager drag;
    private EquipmentCanvas view;
    private DraggableObject source;
    private LabExperiments lab;

    private void Start()
    {
        drag = GetComponent<DragManager>();
        lab = FindFirstObjectByType<LabExperiments>();
        foreach (RadiationSource emitter in FindObjectsByType<RadiationSource>(FindObjectsSortMode.None))
        {
            if (!emitter.GetComponent<RadiationActivator>())
            {
                source = emitter.GetComponent<DraggableObject>();
                break;
            }
        }

        EventSystem events = EventSystem.current;
        if (!events)
            events = new GameObject("EventSystem").AddComponent<EventSystem>();

        if (!events.GetComponent<BaseInputModule>())
        {
#if ENABLE_INPUT_SYSTEM
            events.gameObject.AddComponent<InputSystemUIInputModule>();
#else
            events.gameObject.AddComponent<StandaloneInputModule>();
#endif
        }

        view = sceneCanvas ? sceneCanvas : Instantiate(canvasPrefab);
        view.ObjectTab.onClick.AddListener(ShowSelection);
        view.SourceTab.gameObject.SetActive(source != null);
        view.SourceTab.onClick.AddListener(ShowSource);
        drag.SelectionChanged += ShowSelection;
        ShowSelection();
    }

    private void ShowSelection()
    {
        view.Show(drag.Selected, false);
    }

    private void ShowSource()
    {
        if (lab)
            source = lab.PrimarySource;
        view.Show(source, true);
    }

    public bool ContainsPointer(Vector2 position)
    {
        return view && view.isActiveAndEnabled && view.ContainsPointer(position);
    }

    private void OnEnable()
    {
        if (view)
            view.gameObject.SetActive(true);
    }

    private void OnDisable()
    {
        if (view)
            view.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (drag)
            drag.SelectionChanged -= ShowSelection;
        if (view)
        {
            view.ObjectTab.onClick.RemoveListener(ShowSelection);
            view.SourceTab.onClick.RemoveListener(ShowSource);
            if (!sceneCanvas)
                Destroy(view.gameObject);
        }
    }
}
