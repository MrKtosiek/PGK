using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class FilterInstance
{
	// Binarization
	public int threshold;

	// Linear
	public float aFactor;
	public float bFactor;

	// Convolution
	public int[] convolutionMask;

	// Erosion / Dilation
	public bool[] structuralElement;
}
