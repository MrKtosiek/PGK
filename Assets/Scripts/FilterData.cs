using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Filter Data", menuName = "Filter data")]
public class FilterData : ScriptableObject
{
	public string displayName;
	public FilterId id;

	public enum ParameterType
	{
		Number,
		Bool,
		Matrix,
		BoolMatrix,
	}

	[System.Serializable]
	public class FilterParameter
	{
		public string displayName;
		public ParameterType type;

		[Header("Default values")]
		public float defaultNumberValue;
		public bool defaultBoolValue;
		public int[] defaultMatrixValue;
		public bool[] defaultBoolMatrixValue;


		[Header("Number limits")]
		public float minNumberValue = 0;
		public float maxNumberValue = 1;

		[Header("Matrix number limits")]
		public int minMatrixValue = int.MinValue;
		public int maxMatrixValue = int.MaxValue;

		[Header("Number precision")]
		[Tooltip("Size of increments")]
		public float numberPrecision = 0.1f;
		[Tooltip("Number of digits")]
		public uint displayPrecision = 1;
	}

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
