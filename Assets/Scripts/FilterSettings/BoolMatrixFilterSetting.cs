using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class BoolMatrixFilterSetting : FilterSetting
{
	[SerializeField] Toggle[] toggles;
	[SerializeField] Toggle togglePrefab;
	[SerializeField] GridLayoutGroup toggleContainer;

	public delegate void OnValueChanged(bool[] values);
	public event OnValueChanged onValueChanged;

	public override void SetParameter(FilterParameter parameter)
	{
		base.SetParameter(parameter);

		// calculate the number of columns
		toggleContainer.constraintCount = (int)Mathf.Sqrt(parameter.defaultBoolMatrixValue.Length);

		toggles = new Toggle[parameter.defaultBoolMatrixValue.Length];
		for (int i = 0; i < parameter.defaultBoolMatrixValue.Length; i++)
		{
			Toggle toggle = Instantiate(togglePrefab, toggleContainer.transform);
			toggle.SetIsOnWithoutNotify(parameter.defaultBoolMatrixValue[i]);
			toggle.onValueChanged.AddListener(ValueChanged);
			toggles[i] = toggle;
		}

		ValueChanged(true);
	}

	private void ValueChanged(bool value)
	{
		bool[] values = toggles.Select(toggle => toggle.isOn).ToArray();
		onValueChanged?.Invoke(values);
	}

}
