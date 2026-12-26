using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SliderUI : MonoBehaviour
{
    private Slider _slider;
    [SerializeField] private TMP_Text _valueText;

    void Awake()
    {
        _slider = GetComponent<Slider>();
        _slider.onValueChanged.AddListener(OnValueChange);
    }

    private void OnValueChange(float val)
    {
        _valueText.text = (Math.Truncate(val * 10f) / 10f).ToString();
    }
}