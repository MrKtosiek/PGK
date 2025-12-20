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
	public struct FilterParameter
	{
        public string id;
        public string displayName;
		public ParameterType type;

		// TODO: default values, ranges, precision
	}

	public FilterParameter[] parameters;
}
