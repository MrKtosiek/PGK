using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NumberFilterSetting : FilterSetting
{
	[SerializeField] Slider slider;
	[SerializeField] TextMeshProUGUI valueDisplay;

	public override void SetParameter(FilterData.FilterParameter parameter)
	{
		base.SetParameter(parameter);

		// TODO: set range, precision etc.
	}
}
