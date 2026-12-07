using System;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentCanvas : MonoBehaviour, IEquipmentControls
{
    [SerializeField] private RectTransform panel;
    [SerializeField] private RectTransform content;
    [SerializeField] private Button objectTab;
    [SerializeField] private Button sourceTab;
    [SerializeField] private Text title;
    [SerializeField] private Text hint;
    [SerializeField] private RectTransform sliderRow;
    [SerializeField] private RectTransform toggleRow;
    [SerializeField] private RectTransform choiceRow;

    public Button ObjectTab => objectTab;
    public Button SourceTab => sourceTab;
    private DraggableObject target;
    private float usedHeight;

    private void Awake()
    {
        foreach (Text label in GetComponentsInChildren<Text>(true))
        {
            if (!label.font)
                label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
    }

    public bool ContainsPointer(Vector2 position)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(panel, position);
    }

    public void Show(DraggableObject item, bool sourceTabOpen)
    {
        target = item;
        objectTab.interactable = sourceTabOpen;
        sourceTab.interactable = !sourceTabOpen;
        Refresh();
    }

    private void Refresh()
    {
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            GameObject row = content.GetChild(i).gameObject;
            row.SetActive(false);
            Destroy(row);
        }

        usedHeight = 0f;
        title.text = target ? target.DisplayName : "Выбор объекта";
        hint.gameObject.SetActive(!target);
        if (target)
            target.EditSettings(this);

        float height = target ? 98f + usedHeight : 148f;
        panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
    }

    private RectTransform AddRow(RectTransform template)
    {
        RectTransform row = Instantiate(template, content, false);
        row.anchoredPosition = new Vector2(0f, -usedHeight);
        usedHeight += row.rect.height + 4f;
        row.gameObject.SetActive(true);
        return row;
    }

    public void Slider(string label, float value, float min, float max, Action<float> changed)
    {
        AddSlider(label, value, min, max, changed, false);
    }

    public void Angle(float value, Action<float> changed)
    {
        Slider slider = AddSlider("Угол поворота, °", value, -180f, 180f, changed, true);
        Button[] buttons = AddRow(choiceRow).GetComponentsInChildren<Button>();
        buttons[0].GetComponentInChildren<Text>().text = "-1°";
        buttons[1].GetComponentInChildren<Text>().text = "0°";
        buttons[2].GetComponentInChildren<Text>().text = "+1°";
        buttons[0].onClick.AddListener(() => slider.value = slider.value <= -180 ? 179 : slider.value - 1);
        buttons[1].onClick.AddListener(() => slider.value = 0);
        buttons[2].onClick.AddListener(() => slider.value = slider.value >= 180 ? -179 : slider.value + 1);
    }

    private Slider AddSlider(string label, float value, float min, float max, Action<float> changed, bool wholeNumbers)
    {
        RectTransform row = AddRow(sliderRow);
        Text caption = row.GetComponentInChildren<Text>();
        Slider slider = row.GetComponentInChildren<Slider>();
        slider.minValue = Mathf.Min(min, value);
        slider.maxValue = Mathf.Max(max, value);
        slider.wholeNumbers = wholeNumbers;
        slider.SetValueWithoutNotify(value);
        caption.text = $"{label}: {slider.value:0.##}";
        slider.onValueChanged.AddListener(number =>
        {
            caption.text = $"{label}: {number:0.##}";
            changed(number);
        });
        return slider;
    }

    public void Toggle(string label, bool value, Action<bool> changed)
    {
        RectTransform row = AddRow(toggleRow);
        row.GetComponentInChildren<Text>().text = label;
        Toggle toggle = row.GetComponentInChildren<Toggle>();
        toggle.SetIsOnWithoutNotify(value);
        toggle.onValueChanged.AddListener(on => changed(on));
    }

    public void Choice(int selected, string[] options, Action<int> changed)
    {
        Button[] buttons = AddRow(choiceRow).GetComponentsInChildren<Button>();
        for (int i = 0; i < buttons.Length; i++)
        {
            Button button = buttons[i];
            button.gameObject.SetActive(i < options.Length);
            if (i >= options.Length)
                continue;

            int index = i;
            button.GetComponentInChildren<Text>().text = options[i];
            button.interactable = i != selected;
            button.onClick.AddListener(() =>
            {
                changed(index);
                Refresh();
            });
        }
    }
}
