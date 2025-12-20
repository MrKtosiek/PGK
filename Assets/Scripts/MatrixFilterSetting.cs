using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MatrixFilterSetting : FilterSetting
{
	[SerializeField] NumberInputField[] fields;
	[SerializeField] NumberInputField fieldPrefab;
	[SerializeField] GridLayoutGroup fieldContainer;

	public delegate void OnValueChanged(int[] values);
	public event OnValueChanged onValueChanged;

	public override void SetParameter(FilterParameter parameter)
	{
		base.SetParameter(parameter);

		// calculate the number of columns
		fieldContainer.constraintCount = (int)Mathf.Sqrt(parameter.defaultMatrixValue.Length);

		fields = new NumberInputField[parameter.defaultMatrixValue.Length];
		for (int i = 0; i < parameter.defaultMatrixValue.Length; i++)
		{
			NumberInputField field = Instantiate(fieldPrefab, fieldContainer.transform);
			field.value = parameter.defaultMatrixValue[i];
			field.minValue = parameter.minMatrixValue;
			field.maxValue = parameter.maxMatrixValue;
			field.onValueChanged += ValueChanged;
			fields[i] = field;
		}

		ValueChanged(0);
	}

	private void ValueChanged(int value)
	{
		int[] values = fields.Select(field => field.value).ToArray();
		onValueChanged?.Invoke(values);
	}
}
