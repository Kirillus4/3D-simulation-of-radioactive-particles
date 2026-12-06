using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _fpsText;
    [SerializeField] private float _updateInterval = 0.1f; // 10 раз в секунду

    private float _timer;
    private int _frames;

    private void Update()
    {
        _timer += Time.unscaledDeltaTime;
        _frames++;

        if (_timer >= _updateInterval)
        {
            float fps = _frames / _timer;
            _fpsText.text = $"FPS: {Mathf.RoundToInt(fps)}";
            _timer = 0f;
            _frames = 0;
        }
    }
}