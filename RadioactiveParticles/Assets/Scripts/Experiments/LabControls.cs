using UnityEngine;
using UnityEngine.UI;

public class LabControls : MonoBehaviour
{
    [SerializeField] private Button[] experiments;
    [SerializeField] private Button pause;
    [SerializeField] private Button reset;
    [SerializeField] private Button[] speeds;
    [SerializeField] private Button[] spawn;
    [SerializeField] private Text status;
    [SerializeField] private Text placement;

    private readonly float[] speedValues = { 0.5f, 1f, 2f };
    private LabExperiments lab;
    private Text pauseLabel;
    private float nextUpdate;

    private void Start()
    {
        lab = FindFirstObjectByType<LabExperiments>();
        if (!lab)
        {
            gameObject.SetActive(false);
            return;
        }

        pauseLabel = pause.GetComponentInChildren<Text>();
        for (int i = 0; i < experiments.Length; i++)
        {
            int index = i;
            experiments[i].onClick.AddListener(() => lab.Load(index));
        }
        for (int i = 0; i < speeds.Length; i++)
        {
            float value = speedValues[i];
            speeds[i].onClick.AddListener(() => lab.SetSpeed(value));
        }
        for (int i = 0; i < spawn.Length; i++)
        {
            int index = i;
            spawn[i].onClick.AddListener(() => lab.Pending = lab.Pending == index ? -1 : index);
        }
        pause.onClick.AddListener(lab.TogglePause);
        reset.onClick.AddListener(() => lab.Load(lab.Current));
    }

    public bool ContainsPointer(Vector2 pointer)
    {
        return isActiveAndEnabled && RectTransformUtility.RectangleContainsScreenPoint((RectTransform)transform, pointer);
    }

    private void Update()
    {
        if (Time.unscaledTime < nextUpdate)
            return;
        nextUpdate = Time.unscaledTime + 0.12f;
        pauseLabel.text = lab.Paused ? "Продолжить" : "Пауза";
        for (int i = 0; i < experiments.Length; i++)
            experiments[i].interactable = i != lab.Current;
        for (int i = 0; i < speeds.Length; i++)
            speeds[i].interactable = speedValues[i] != lab.Speed;

        placement.text = lab.Pending < 0 ? "Выберите предмет." : "Щёлкните по столу. Правый клик отменяет выбор.";
        ShowReadings();
    }

    private void ShowReadings()
    {
        if (lab.Current == 0)
        {
            status.text = "Доза за блоками, усл. ед.";
            foreach (Dosimeter detector in lab.Detectors)
                status.text += $"\n{detector.name}: {detector.CurrentDose:0.0}";
        }
        else if (lab.Current == 1)
        {
            status.text = $"Доза в коробке: {lab.Detectors[0].CurrentDose:0.0}\nОтодвиньте магнит от луча.";
        }
        else
        {
            status.text = $"Доза стержня: {lab.Rod.CurrentDose:0.0} / {lab.Rod.CriticalDose:0.#}\n";
            status.text += lab.Rod.Activated ? "Стержень излучает" : "Стержень накапливает дозу";
        }
    }
}
