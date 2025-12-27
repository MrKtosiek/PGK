using UnityEngine;

[System.Serializable]
public class FilterParameter
{
	public FilterParameterId id;
	public string displayName;
	public ParameterType type;

	// default values
	public float defaultNumberValue;
	public bool defaultBoolValue;
	public int[] defaultMatrixValue;
	public bool[] defaultBoolMatrixValue;

	// number settings
	public float minNumberValue = 0;
	public float maxNumberValue = 1;
	[Tooltip("Size of increments")]
	public float numberPrecision = 0.1f;
	[Tooltip("Number of digits")]
	public uint displayPrecision = 1;

	// matrix settings
	public int minMatrixValue = int.MinValue;
	public int maxMatrixValue = int.MaxValue;
}
