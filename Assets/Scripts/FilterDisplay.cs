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
			FilterSetting setting = CreateFilterSetting(parameter);

			setting.SetParameter(parameter);
		}
	}

	private FilterSetting CreateFilterSetting(FilterData.FilterParameter parameter)
	{
		if (parameter.type == FilterData.ParameterType.Number)
		{
			return CreateNumberFilterSetting(parameter);
		}
		else if (parameter.type == FilterData.ParameterType.Bool)
		{
			return CreateBoolFilterSetting(parameter);
		}
		else if (parameter.type == FilterData.ParameterType.Matrix)
		{
			return CreateMatrixFilterSetting(parameter);
		}
		else if (parameter.type == FilterData.ParameterType.BoolMatrix)
		{
			return CreateBoolMatrixFilterSetting(parameter);
		}
		return null;
	}

	private NumberFilterSetting CreateNumberFilterSetting(FilterData.FilterParameter parameter)
	{
		NumberFilterSetting numberSetting = Instantiate(numberSettingPrefab, settingsContainer);
		numberSetting.onValueChanged +=
			delegate (float value)
			{
				Debug.Log(parameter.displayName + " changed to " + value);
			};
		return numberSetting;
	}
	private BoolFilterSetting CreateBoolFilterSetting(FilterData.FilterParameter parameter)
	{
		BoolFilterSetting boolSetting = Instantiate(boolSettingPrefab, settingsContainer);
		boolSetting.onValueChanged +=
			delegate (bool value)
			{
				Debug.Log(parameter.displayName + " changed to " + value);
			};
		return boolSetting;
	}
	private MatrixFilterSetting CreateMatrixFilterSetting(FilterData.FilterParameter parameter)
	{
		MatrixFilterSetting matrixSetting = Instantiate(matrixSettingPrefab, settingsContainer);
		matrixSetting.onValueChanged +=
			delegate (int[] value)
			{
				string log = "";
				for (int i = 0; i < value.Length; i++)
				{
					log += value[i];
					if (i < value.Length - 1)
						log += ", ";
				}
				Debug.Log(parameter.displayName + " changed to " + log);
			};
		return matrixSetting;
	}
	private BoolMatrixFilterSetting CreateBoolMatrixFilterSetting(FilterData.FilterParameter parameter)
	{
		BoolMatrixFilterSetting boolMatrixSetting = Instantiate(boolMatrixSettingPrefab, settingsContainer);
		boolMatrixSetting.onValueChanged +=
			delegate (bool[] value)
			{
				string log = "";
				for (int i = 0; i < value.Length; i++)
				{
					log += value[i] ? "1" : "0";
				}
				Debug.Log(parameter.displayName + " changed to " + log);
			};
		return boolMatrixSetting;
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
