using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TextMeshProUGUI))]
public class SliderNumberDisplay : MonoBehaviour
{
	[SerializeField] Slider slider;
	[SerializeField] uint precision = 1;
	private TextMeshProUGUI text;

	private void Start()
	{
		text = GetComponent<TextMeshProUGUI>();

		slider.onValueChanged.AddListener(OnValueChanged);

		OnValueChanged(slider.value);
	}

	private void OnValueChanged(float value)
	{
		text.text = value.ToString($"F{precision}");
	}
}
