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

        if (matrixSize != other.matrixSize)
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
                // Do not need anything to compare
                break;
            case FilterId.Negative:
                // Do not need anything to compare
                break;
            case FilterId.Median:
                if(!medianMask.SequenceEqual(other.medianMask))
					return false;
				break;
            case FilterId.Opening:
                if (!structuralElement.SequenceEqual(other.structuralElement))
                    return false;
				break;
            case FilterId.Closing:
                if (!structuralElement.SequenceEqual(other.structuralElement))
                    return false;
                break;
            case FilterId.HistogramEqualization:
                // Do not need anything to compare
                return false;
            case FilterId.HistogramStretching:
                // Do not need anything to compare
                return false;
        }

		return true;
	}
}
