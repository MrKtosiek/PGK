using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FilterDisplay : MonoBehaviour
{
	public FilterId filter;

	[SerializeField] TextMeshProUGUI nameDisplay;

	[SerializeField] Transform settingsContainer;
	[SerializeField] NumberFilterSetting numberSettingPrefab;
	[SerializeField] BoolFilterSetting boolSettingPrefab;
	[SerializeField] MatrixFilterSetting matrixSettingPrefab;
	[SerializeField] BoolMatrixFilterSetting boolMatrixSettingPrefab;

	[SerializeField] Button moveUpButton;
	[SerializeField] Button moveDownButton;

	public delegate void OnMoveUp();
	public event OnMoveUp onMoveUp;
	public delegate void OnMoveDown();
	public event OnMoveDown onMoveDown;
	public delegate void OnDelete();
	public event OnDelete onDelete;

	public void SetFilter(FilterData filterData)
	{
		nameDisplay.text = filterData.displayName;

		foreach (var parameter in filterData.parameters)
		{
			FilterSetting setting = null;

			if (parameter.type == FilterData.ParameterType.Number)
			{
				NumberFilterSetting numberSetting = Instantiate(numberSettingPrefab, settingsContainer);
				setting = numberSetting;
				// TODO: subscribe to callback
			}
			else if (parameter.type == FilterData.ParameterType.Bool)
			{
				BoolFilterSetting boolSetting = Instantiate(boolSettingPrefab, settingsContainer);
				setting  = boolSetting;
				// TODO: subscribe to callback
			}
			else if (parameter.type == FilterData.ParameterType.Matrix)
			{
				MatrixFilterSetting matrixSetting = Instantiate(matrixSettingPrefab, settingsContainer);
				setting = matrixSetting;
				// TODO: subscribe to callback
			}
			else if (parameter.type == FilterData.ParameterType.BoolMatrix)
			{
				BoolMatrixFilterSetting boolMatrixSetting = Instantiate(boolMatrixSettingPrefab, settingsContainer);
				setting = boolMatrixSetting;
				// TODO: subscribe to callback
			}

			setting.SetParameter(parameter);
		}
	}

	public void UpdateMovementButtons()
	{
		moveUpButton.interactable = transform.GetSiblingIndex() != 0;
		moveDownButton.interactable = transform.GetSiblingIndex() != transform.parent.childCount - 1;
	}

	public void OnMoveUpPressed()
	{
		onMoveUp?.Invoke();
	}
	public void OnMoveDownPressed()
	{
		onMoveDown?.Invoke();
	}
	public void OnDeletePressed()
	{
		onDelete?.Invoke();
	}
}
