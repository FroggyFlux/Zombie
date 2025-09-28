using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    public Slider slider;
    public Text indicatorText;
    public string title;

    public void SetValue(float value, float maxValue)
    {
        slider = GetComponent<Slider>();
        indicatorText = GetComponentInChildren<Text>();
        indicatorText.text = title + ": " + value.ToString("0") + " / " + maxValue.ToString("0");
        slider.maxValue = maxValue;
        slider.value = value;
    }
}
