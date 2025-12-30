using System.Linq;

[System.Serializable]
public class FilterInstance
{
	public FilterId id;
	public int matrixSize;

	// Binarization
	public int threshold;

	// Linear
	public float aFactor;
	public float bFactor;

	// Convolution
	public int[] convolutionMask;

	// Erosion / Dilation
	public bool[] structuralElement;

    // Median
    public int[] medianMask;


    public bool IsEqual(FilterInstance other)
	{
		if (id != other.id)
		{
			return false;
		}

		// only compare values used by the selected filter type
		switch (id)
		{
			case FilterId.Linear:
				if (aFactor != other.aFactor)
					return false;
				if (bFactor != other.bFactor)
					return false;
				break;
			case FilterId.Binarization:
				if (threshold != other.threshold)
					return false;
				break;
			case FilterId.Dilation:
				if (!structuralElement.SequenceEqual(other.structuralElement))
					return false;
				break;
			case FilterId.Erosion:
				if (!structuralElement.SequenceEqual(other.structuralElement))
					return false;
				break;
			case FilterId.Convolution:
				if (!convolutionMask.SequenceEqual(other.convolutionMask))
					return false;
				break;
			case FilterId.Skeletonization:
				// TODO: when skeletonization is implemented
				return false;
            case FilterId.Negative:
                // TODO: when Negative is implemented
                return false;
            case FilterId.Median:
                // TODO: when Median is implemented
                return false;
            case FilterId.Opening:
                // TODO: when Opening is implemented
                return false;
            case FilterId.Closing:
                // TODO: when Closing is implemented
                return false;
            case FilterId.HistogramEqualization:
                // TODO: when HistogramEqualization is implemented
                return false;
            case FilterId.HistogramStretching:
                // TODO: when HistogramStretching is implemented
                return false;
        }

		return true;
	}
}
