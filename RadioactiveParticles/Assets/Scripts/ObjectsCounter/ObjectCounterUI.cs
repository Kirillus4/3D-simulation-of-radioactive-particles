using UnityEngine;
using TMPro;

public class ObjectCounterUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _countText;
    [SerializeField] private SimplePool _pool;

    private void Start()
    {
        InvokeRepeating(nameof(UpdateText), 0f, 0.5f);
    }

    private void UpdateText()
    {
        if (_countText != null && _pool != null)
        {
            _countText.text = $"Объектов: {_pool.ActiveCount}";
        }
    }
}