using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Filter Data", menuName = "Filter data")]
public class FilterData : ScriptableObject
{
	public string displayName;
	public FilterId id;

	public FilterParameter[] parameters;

	private void OnValidate()
	{
		foreach (var param in parameters)
		{
			if (param.type == ParameterType.Matrix)
			{
				int matrixSize = param.defaultMatrixValue.Length;
				if (matrixSize != 9 && matrixSize != 25 && matrixSize != 49)
				{
					Debug.LogWarning("Unsupported matrix size! Supported sizes are: 9(3x3), 25(5x5), 49(7x7)", this);
					int closestSize = 9;
					if (matrixSize >= 25) closestSize = 25;
					if (matrixSize >= 49) closestSize = 49;
					param.defaultMatrixValue = new int[closestSize];
				}
			}
			if (param.type == ParameterType.BoolMatrix)
			{
				int matrixSize = param.defaultBoolMatrixValue.Length;
				if (matrixSize != 9 && matrixSize != 25 && matrixSize != 49)
				{
					Debug.LogWarning("Unsupported matrix size! Supported sizes are: 9(3x3), 25(5x5), 49(7x7)", this);
					int closestSize = 9;
					if (matrixSize >= 25) closestSize = 25;
					if (matrixSize >= 49) closestSize = 49;
					param.defaultBoolMatrixValue = new bool[closestSize];
				}
			}
		}
	}
}
