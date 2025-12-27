using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NumberFilterSetting : FilterSetting
{
	[SerializeField] Slider slider;
	[SerializeField] TextMeshProUGUI valueDisplay;

	private float multiplier;
	private uint displayPrecision;

	public delegate void OnValueChanged(float value);
	public event OnValueChanged onValueChanged;

	private void Start()
	{
		slider.onValueChanged.AddListener(ValueChanged);
		UpdateValueDisplay();
	}

	private void ValueChanged(float value)
	{
		onValueChanged?.Invoke(value / multiplier);
		UpdateValueDisplay();
	}

	public override void SetParameter(FilterParameter parameter)
	{
		base.SetParameter(parameter);

		slider.wholeNumbers = true;

		// we need a multiplier since the slider uses whole numbers
		multiplier = 1f / parameter.numberPrecision;
		displayPrecision = parameter.displayPrecision;

		slider.minValue = parameter.minNumberValue * multiplier;
		slider.maxValue = parameter.maxNumberValue * multiplier;

		slider.SetValueWithoutNotify(parameter.defaultNumberValue * multiplier);

		ValueChanged(slider.value);
	}

	private void UpdateValueDisplay()
	{
		valueDisplay.text = (slider.value / multiplier).ToString($"F{displayPrecision}");
	}
}
