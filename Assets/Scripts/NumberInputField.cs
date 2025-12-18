using System;
using TMPro;
using UnityEngine;

public class NumberInputField : MonoBehaviour
{
	[SerializeField] TMP_InputField inputField;

	public delegate void OnValueChanged(int value);
	public event OnValueChanged onValueChanged;

	public int value;
	public int minValue = int.MinValue;
	public int maxValue = int.MaxValue;

	private void Start()
	{
		inputField.onEndEdit.AddListener(ValueChanged);
		ValueChanged(value.ToString());
	}

	private void ValueChanged(string input)
	{
		if (int.TryParse(input, out int parsed))
		{
			value = parsed;
		}

		value = Mathf.Clamp(value, minValue, maxValue);

		inputField.SetTextWithoutNotify(value.ToString());
		onValueChanged?.Invoke(value);
	}
}
