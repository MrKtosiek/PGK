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
            case FilterId.Negative:
                return ApplyNegative(input);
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

    //HELPERS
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
        Texture2D newTexture = new Texture2D(
            src.width,
            src.height,
            src.format,
            false);

        newTexture.SetPixels(src.GetPixels());
        newTexture.Apply();
        return newTexture;
    }

    //ALGORTIHMS TO DO
    static Texture2D ApplyNegative(Texture2D input)
    {
        Texture2D output = CreateOutput(input);

        Color[] src = output.GetPixels();
        Color[] dst = new Color[src.Length];

        for (int i=0; i<src.Length; i++)
        {
            dst[i] = new Color(1f - src[i].r, 1f - src[i].g, 1f - src[i].b, 1f); 
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }

    static Texture2D ApplyBinarization(Texture2D input, int treshold)
    {
        Texture2D output = CreateOutput(input);

        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        float thresholdNorm = treshold / 255f;

        //method = none
        for (int i = 0; i < src.Length; i++)
        {
            float lum = src[i].grayscale > thresholdNorm ? 1f : 0f;
            dst[i] = new Color(lum, lum, lum, 1f);
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }

    static Texture2D ApplyLinearFilter(Texture2D input, float aFactor, float bFactor)
    {
        Texture2D output = CreateOutput(input);

        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        for (int i = 0; i < src.Length; i++)
        {
            float gray = src[i].grayscale;
            float result = aFactor * gray + bFactor;
            result = Mathf.Clamp01(result);
            dst[i] = new Color(result, result, result, 1f);
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }

    static Texture2D ApplyDilation(Texture2D input, bool[] structuralElement)
    {
        Texture2D output = CreateOutput(input);

        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        int width = input.width;
        int height = input.height;

        int size = 3; //matrix size to change
        int halfSize = size / 2;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float maxValue = 0f;

                for (int j = -halfSize; j <= halfSize; j++)
                {
                    for (int i = -halfSize; i <= halfSize; i++)
                    {
                        int xi = x + i;
                        int yj = y + j;

                        int maskIndex = (j + halfSize) * size + (i + halfSize);

                        if (xi >= 0 && xi < width && yj >= 0 && yj < height &&
                            structuralElement[maskIndex])
                        {
                            float value = src[yj * width + xi].grayscale;
                            if (value > maxValue)
                                maxValue = value;
                        }
                    }
                }

                dst[y * width + x] = new Color(maxValue, maxValue, maxValue, 1f);
            }
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }

    static Texture2D ApplyErosion(Texture2D input, bool[] structuralElement)
    {
        Texture2D output = CreateOutput(input);

        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        int width = input.width;
        int height = input.height;

        int size = 3; //same as dilation
        int halfSize = size / 2;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float minValue = 1f;
                bool hasValidNeighbor = false;

                for (int j = -halfSize; j <= halfSize; j++)
                {
                    for (int i = -halfSize; i <= halfSize; i++)
                    {
                        int xi = x + i;
                        int yj = y + j;

                        int maskIndex = (j + halfSize) * size + (i + halfSize);

                        if (xi >= 0 && xi < width && yj >= 0 && yj < height &&
                            structuralElement[maskIndex])
                        {
                            float value = src[yj * width + xi].grayscale;
                            if (value < minValue)
                                minValue = value;
                            hasValidNeighbor = true;
                        }
                    }
                }

                float result = hasValidNeighbor ? minValue : src[y * width + x].grayscale;
                dst[y * width + x] = new Color(result, result, result, 1f);
            }
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }

    static Texture2D ApplyConvolution(Texture2D input, FilterInstance filter)
    {
        Texture2D output = CreateOutput(input);
        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];
        int width = input.width;
        int height = input.height;

        int[] mask1D = filter.convolutionMask;
        int size = Mathf.RoundToInt(Mathf.Sqrt(mask1D.Length));
        int halfSize = size / 2;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float sum = 0f;
                int weightSum = 0;

                for (int j = -halfSize; j <= halfSize; j++)
                {
                    for (int i = -halfSize; i <= halfSize; i++)
                    {
                        int xi = x + i;
                        int yj = y + j;

                        if (xi >= 0 && xi < width && yj >= 0 && yj < height)
                        {
                            int maskIndex = (j + halfSize) * size + (i + halfSize);
                            int weight = mask1D[maskIndex];

                            sum += src[yj * width + xi].grayscale * weight;
                            weightSum += Mathf.Abs(weight);
                        }
                    }
                }

                if (weightSum > 0)
                    sum /= weightSum;

                sum = Mathf.Clamp01(sum);
                dst[y * width + x] = new Color(sum, sum, sum, 1f);
            }
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }

    static Texture2D ApplySkeletonization(Texture2D input)
    {
        Texture2D output = CreateOutput(input);
        Texture2D binary = ApplyBinarization(input, 128);

        Color[] src = binary.GetPixels();
        Color[] dst = new Color[src.Length];

        int width = binary.width;
        int height = binary.height;

        bool changed = true;

        while (changed)
        {
            changed = false;
            Color[] next = new Color[dst.Length];

            for (int y = 1; y < height - 1; y++)
            {
                for (int x = 1; x < width - 1; x++)
                {
                    int index = y * width + x;

                    if (dst[index].r > 0.5f) continue;

                    float[] neighbors = new float[8];
                    neighbors[0] = dst[(y - 1) * width + x].r;          // P2
                    neighbors[1] = dst[(y - 1) * width + (x + 1)].r;    // P3
                    neighbors[2] = dst[y * width + (x + 1)].r;          // P4
                    neighbors[3] = dst[(y + 1) * width + (x + 1)].r;    // P5
                    neighbors[4] = dst[(y + 1) * width + x].r;          // P6
                    neighbors[5] = dst[(y + 1) * width + (x - 1)].r;    // P7
                    neighbors[6] = dst[y * width + (x - 1)].r;          // P8
                    neighbors[7] = dst[(y - 1) * width + (x - 1)].r;    // P9

                    int transitions = 0;
                    for (int i = 0; i < 8; i++)
                    {
                        int nextIdx = (i + 1) % 8;
                        if (neighbors[i] > 0.5f && neighbors[nextIdx] < 0.5f)
                            transitions++;
                    }

                    int blackNeighbors = 0;
                    foreach (float n in neighbors)
                        if (n < 0.5f) blackNeighbors++;

                    if (blackNeighbors >= 2 && blackNeighbors <= 6 &&
                        transitions == 1)
                    {
                        float p2 = neighbors[0];
                        float p4 = neighbors[2];
                        float p6 = neighbors[4];
                        float p8 = neighbors[6];

                        if ((p2 > 0.5f || p4 > 0.5f || p6 > 0.5f) &&
                            (p4 > 0.5f || p6 > 0.5f || p8 > 0.5f))
                        {
                            next[index] = Color.white;
                            changed = true;
                        }
                    }
                }
            }

            dst = next;
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }

}
