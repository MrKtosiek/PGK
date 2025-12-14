using TMPro;
using UnityEngine;

public abstract class FilterSetting : MonoBehaviour
{
	[SerializeField] TextMeshProUGUI nameDisplay;

	public virtual void SetParameter(FilterData.FilterParameter parameter)
	{
		nameDisplay.text = parameter.displayName;
	}
}
