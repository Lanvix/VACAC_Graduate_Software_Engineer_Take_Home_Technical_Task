using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SpeedSlider : MonoBehaviour
{
    public Slider slider;
    public TMP_Text label;

    void Start()
    {
        slider.minValue = 0f;
        slider.maxValue = 3f;
        slider.value = 1f;
        Conveyor.speedMultiplier = 1f;
        slider.onValueChanged.AddListener(OnChanged);
        OnChanged(slider.value);
    }

    void OnChanged(float v)
    {
        Conveyor.speedMultiplier = v;
        label.text = "Belt speed: " + v.ToString("0.0") + "x";
    }
}