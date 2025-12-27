using System.Linq;

[System.Serializable]
public class FilterInstance
{
	public FilterId id;

	// Binarization
	public int threshold;

	// Linear
	public float aFactor;
	public float bFactor;

	// Convolution
	public int[] convolutionMask;

	// Erosion / Dilation
	public bool[] structuralElement;

	public bool IsEqual(FilterInstance other)
	{
		if (id != other.id)
		{
			return false;
		}

		// only compare values used by the selected filter type
		if (id == FilterId.Linear)
		{
			if (aFactor != other.aFactor)
				return false;
			if (bFactor != other.bFactor)
				return false;
		}
		else if (id == FilterId.Binarization)
		{
			if (threshold != other.threshold)
				return false;
		}
		else if (id == FilterId.Dilation)
		{
			if (!structuralElement.SequenceEqual(other.structuralElement))
				return false;
		}
		else if (id == FilterId.Erosion)
		{
			if (!structuralElement.SequenceEqual(other.structuralElement))
				return false;
		}
		else if (id == FilterId.Convolution)
		{
			if (!convolutionMask.SequenceEqual(other.convolutionMask))
				return false;
		}
		else if (id == FilterId.Skeletonization)
		{
			// TODO: when skeletonization is implemented
			return false;
		}

		return true;
	}
}
