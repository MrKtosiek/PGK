using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FilterDisplay : MonoBehaviour
{
	public FilterInstance filter;

	[SerializeField] TextMeshProUGUI nameDisplay;
	[SerializeField] Image headerBackground;

	[SerializeField] Color baseHeaderColor;
	[SerializeField] Color correctHeaderColor;
	[SerializeField] Color unnecessaryHeaderColor;
	[SerializeField] Color wrongOrderHeaderColor;
	[SerializeField] Color wrongParamsHeaderColor;

	[SerializeField] Transform settingsContainer;
	[SerializeField] NumberFilterSetting numberSettingPrefab;
	[SerializeField] BoolFilterSetting boolSettingPrefab;
	[SerializeField] MatrixFilterSetting matrixSettingPrefab;
	[SerializeField] BoolMatrixFilterSetting boolMatrixSettingPrefab;

	[SerializeField] Button moveUpButton;
	[SerializeField] Button moveDownButton;

	[HideInInspector] public bool filterEnabled = true;

	public delegate void OnMoveUp();
	public event OnMoveUp onMoveUp;
	public delegate void OnMoveDown();
	public event OnMoveDown onMoveDown;
	public delegate void OnDelete();
	public event OnDelete onDelete;

	public delegate void OnChange();
	public event OnChange onChange;

	public void SetFilter(FilterData filterData)
	{
		nameDisplay.text = filterData.displayName;

		filter.id = filterData.id;

		foreach (var parameter in filterData.parameters)
		{
			FilterSetting setting = CreateFilterSetting(parameter);

			setting.SetParameter(parameter);
		}
	}

	private FilterSetting CreateFilterSetting(FilterParameter parameter)
	{
		if (parameter.type == ParameterType.Number)
		{
			return CreateNumberFilterSetting(parameter);
		}
		else if (parameter.type == ParameterType.Bool)
		{
			return CreateBoolFilterSetting(parameter);
		}
		else if (parameter.type == ParameterType.Matrix)
		{
			return CreateMatrixFilterSetting(parameter);
		}
		else if (parameter.type == ParameterType.BoolMatrix)
		{
			return CreateBoolMatrixFilterSetting(parameter);
		}
		return null;
	}

	private NumberFilterSetting CreateNumberFilterSetting(FilterParameter parameter)
	{
		NumberFilterSetting numberSetting = Instantiate(numberSettingPrefab, settingsContainer);
		numberSetting.onValueChanged +=
			delegate (float value)
			{
				Debug.Log(parameter.displayName + " changed to " + value);

				if (parameter.id == FilterParameterId.Threshold)
				{
					filter.threshold = Mathf.RoundToInt(value);
				}
				else if (parameter.id == FilterParameterId.AFactor)
				{
					filter.aFactor = value;
				}
				else if (parameter.id == FilterParameterId.BFactor)
				{
					filter.bFactor = value;
				}

				onChange?.Invoke();
			};
		return numberSetting;
	}
	private BoolFilterSetting CreateBoolFilterSetting(FilterParameter parameter)
	{
		BoolFilterSetting boolSetting = Instantiate(boolSettingPrefab, settingsContainer);
		boolSetting.onValueChanged +=
			delegate (bool value)
			{
				Debug.Log(parameter.displayName + " changed to " + value);

				onChange?.Invoke();
			};
		return boolSetting;
	}
	private MatrixFilterSetting CreateMatrixFilterSetting(FilterParameter parameter)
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

				if (parameter.id == FilterParameterId.ConvolutionMask)
				{
					filter.convolutionMask = value;
				}

				onChange?.Invoke();
			};
		return matrixSetting;
	}
	private BoolMatrixFilterSetting CreateBoolMatrixFilterSetting(FilterParameter parameter)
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

				if (parameter.id == FilterParameterId.StructuralElement)
				{
					filter.structuralElement = value;
				}
				else if (parameter.id == FilterParameterId.MedianMask)
                {
                    filter.medianMask = value;
                }

                onChange?.Invoke();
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


	public void OnFilterToggled(bool isOn)
	{
		filterEnabled = isOn;
		onChange?.Invoke();
	}


	public void SetFilterState(SolutionFilterState state)
	{
		switch (state)
		{
			case SolutionFilterState.None:
				headerBackground.color = baseHeaderColor;
				break;
			case SolutionFilterState.Correct:
				headerBackground.color = correctHeaderColor;
				break;
			case SolutionFilterState.Unnecessary:
				headerBackground.color = unnecessaryHeaderColor;
				break;
			case SolutionFilterState.WrongOrder:
				headerBackground.color = wrongOrderHeaderColor;
				break;
			case SolutionFilterState.WrongParams:
				headerBackground.color = wrongParamsHeaderColor;
				break;
			default:
				break;
		}
	}
}
