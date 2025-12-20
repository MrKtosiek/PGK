using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BoolFilterSetting : FilterSetting
{
	[SerializeField] Toggle toggle;

	public delegate void OnValueChanged(bool value);
	public event OnValueChanged onValueChanged;

	private void Start()
	{
		toggle.onValueChanged.AddListener(ValueChanged);
	}

	private void ValueChanged(bool value)
	{
		onValueChanged?.Invoke(value);
	}

	public override void SetParameter(FilterParameter parameter)
	{
		base.SetParameter(parameter);

		toggle.SetIsOnWithoutNotify(parameter.defaultBoolValue);

		ValueChanged(toggle.isOn);
	}
}
