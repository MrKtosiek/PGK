using System.Collections.Generic;
using UnityEngine;

public class FilterProcessor
{
    public static Texture2D ApplyPipeline(Texture2D input, List<FilterInstance> filters)
    {
        Texture2D currentTexture = CloneTexture(input);

        foreach (FilterInstance filter in filters)
        {
            //currentTexture = ApplyFilter(currentTexture, filter);
            Texture2D next = ApplyFilter(currentTexture, filter);
            Object.Destroy(currentTexture);
            currentTexture = next;
        }

        return currentTexture;
    }

    public static Texture2D ApplyFilter(Texture2D input, FilterInstance filter)
    {
        switch (filter.id)
        {
            case FilterId.Linear:
                return ApplyLinearFilter(input, filter.aFactor, filter.bFactor);
            case FilterId.Binarization:
                return ApplyBinarization(input, filter.threshold);
                //return ApplyBinarization(input, filter);
            case FilterId.Dilation:
                return ApplyDilation(input, filter.structuralElement);
            case FilterId.Erosion:
                return ApplyErosion(input, filter.structuralElement);
            case FilterId.Convolution:
                return ApplyConvolution(input, filter);
            case FilterId.Skeletonization:
                return ApplySkeletonization(input);
            default:
                Debug.LogError("Unknown filter type " + filter.id);
                return input;
        }
    }

    static Texture2D CreateOutput(Texture2D src)
    {
        return new Texture2D(
            src.width,
            src.height,
            src.format,
            false);
    }

    static Texture2D CloneTexture(Texture2D src)
    {
        Texture2D tex = new Texture2D(
            src.width,
            src.height,
            src.format,
            false);

        tex.SetPixels(src.GetPixels());
        tex.Apply();
        return tex;
    }

    static Texture2D ApplyBinarization(Texture2D input, int treshold)
    {
        Texture2D output = CreateOutput(input);

        return output;
    }

    static Texture2D ApplyLinearFilter(Texture2D input, float aFactor, float bFactor)
    {
        Texture2D output = CreateOutput(input);
        return output;
    }

    static Texture2D ApplyDilation(Texture2D input, bool[] structuralElement)
    {
        Texture2D output = CreateOutput(input);
        return output;
    }

    static Texture2D ApplyErosion(Texture2D input, bool[] structuralElement)
    {
        Texture2D output = CreateOutput(input);
        return output;
    }

    static Texture2D ApplyConvolution(Texture2D input, FilterInstance filter)
    {
        Texture2D output = CreateOutput(input);
        return output;
    }

    static Texture2D ApplySkeletonization(Texture2D input)
    {
        Texture2D output = CreateOutput(input);
        return output;
    }

}
