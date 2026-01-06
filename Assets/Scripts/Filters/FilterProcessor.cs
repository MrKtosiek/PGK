using System.Collections.Generic;
using UnityEngine;

public class FilterProcessor
{
    public static Texture2D ApplyPipeline(Texture2D input, List<FilterInstance> filters, ImageTypeId imageType = ImageTypeId.Grayscale)
    {
        Texture2D currentTexture = CloneTexture(input);

        foreach (FilterInstance filter in filters)
        {
            Texture2D next = ApplyFilter(currentTexture, filter, imageType);
            Object.Destroy(currentTexture);
            currentTexture = next;
        }

        return currentTexture;
    }
    public static Texture2D ApplyFilter(Texture2D input, FilterInstance filter, ImageTypeId imageType)
    {
        switch (filter.id)
        {
            case FilterId.Negative:
                return ApplyNegative(input);
            case FilterId.Linear:
                return ApplyLinearFilter(input, filter.aFactor, filter.bFactor);
            case FilterId.Binarization:
                return ApplyBinarization(input, filter.threshold);
            case FilterId.Dilation:
                return ApplyDilation(input, filter);
            case FilterId.Erosion:
                return ApplyErosion(input, filter);
            case FilterId.Convolution:
                return ApplyConvolution(input, filter, imageType);
            case FilterId.Skeletonization:
                return ApplySkeletonization(input);
            case FilterId.Median:
                return ApplyMedian(input, filter);
            case FilterId.Opening:
                return ApplyOpening(input, filter);
            case FilterId.Closing:
                return ApplyClosing(input, filter);
            case FilterId.HistogramEqualization:
                return ApplyHistogramEqualization(input, imageType);
            case FilterId.HistogramStretching:
                return ApplyHistogramStretching(input, imageType);
            default:
                Debug.LogError("Unknown filter type " + filter.id);
                return input;
        }
    }

    //HELPERS
    static Texture2D CreateOutput(Texture2D input)
    {
        return new Texture2D(
            input.width,
            input.height,
            input.format,
            false)
        {
            filterMode = FilterMode.Point
        };
    }

    static Texture2D CloneTexture(Texture2D input)
    {
        Texture2D newTexture = new Texture2D(
            input.width,
            input.height,
            input.format,
            false)
        {
            filterMode = FilterMode.Point
        };


        newTexture.SetPixels(input.GetPixels());
        newTexture.Apply();
        return newTexture;
    }

    //ALGORTIHMS TO DO
    static Texture2D ApplyNegative(Texture2D input)
    {
        Texture2D output = CreateOutput(input);

        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        for (int i = 0; i < src.Length; i++)
        {
            dst[i] = new Color(1f - src[i].r, 1f - src[i].g, 1f - src[i].b, 1f);
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }

    static Texture2D ApplyBinarization(Texture2D input, int threshold)
    {
        Texture2D output = CreateOutput(input);

        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        float thresholdNorm = threshold / 255f;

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

    static Texture2D ApplyDilation(Texture2D input, FilterInstance filter)
    {
        Texture2D output = CreateOutput(input);

        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        int w = input.width;
        int h = input.height;

        int size = (int)Mathf.Sqrt(filter.structuralElement.Length);
        int half = size / 2;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float minValue = 1f;

                for (int j = -half; j <= half; j++)
                {
                    for (int i = -half; i <= half; i++)
                    {
                        int xi = x + i;
                        int yj = y + j;

                        if (xi < 0 || xi >= w || yj < 0 || yj >= h)
                            continue;

                        int idx = (j + half) * size + (half - i);

                        if (!filter.structuralElement[idx])
                            continue;

                        float v = src[yj * w + xi].grayscale;
                        minValue = Mathf.Min(minValue, v);
                    }
                }

                dst[y * w + x] = new Color(minValue, minValue, minValue, 1f);
            }
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }

    static Texture2D ApplyErosion(Texture2D input, FilterInstance filter)
    {
        Texture2D output = CreateOutput(input);

        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        int w = input.width;
        int h = input.height;

        int size = (int)Mathf.Sqrt(filter.structuralElement.Length);
        int half = size / 2;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float maxValue = 0f;

                for (int j = -half; j <= half; j++)
                {
                    for (int i = -half; i <= half; i++)
                    {
                        int xi = x + i;
                        int yj = y + j;

                        if (xi < 0 || xi >= w || yj < 0 || yj >= h)
                            continue;

                        int idx = (half - j) * size + (i + half);

                        if (!filter.structuralElement[idx])
                            continue;

                        float v = src[yj * w + xi].grayscale;
                        maxValue = Mathf.Max(maxValue, v);
                    }
                }

                dst[y * w + x] = new Color(maxValue, maxValue, maxValue, 1f);
            }
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }

/*
    static Texture2D ApplyErosion(Texture2D input, FilterInstance filter)
    {
        Texture2D output = CreateOutput(input);

        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        int w = input.width;
        int h = input.height;

        int size = (int)Mathf.Sqrt(filter.structuralElement.Length);
        int half = size / 2;

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                float maxValue = 0f;

                for (int j = -half; j <= half; j++)
                    for (int i = -half; i <= half; i++)
                    {
                        int xi = x + i;
                        int yj = y + j;

                        int idx = (j + half) * size + (i + half);

                        if (xi < 0 || xi >= w || yj < 0 || yj >= h)
                            continue;

                        if (!filter.structuralElement[idx])
                            continue;

                        float v = src[yj * w + xi].grayscale;
                        maxValue = Mathf.Max(maxValue, v);
                    }

                dst[y * w + x] = new Color(maxValue, maxValue, maxValue, 1f);
            }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }
*/
    static Texture2D ApplyConvolution(Texture2D input, FilterInstance filter, ImageTypeId type)
    {
        Texture2D output = CreateOutput(input);

        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        int width = input.width;
        int height = input.height;

        int[] mask1D = filter.convolutionMask;
        int size = (int)Mathf.Sqrt(filter.convolutionMask.Length);
        int halfSize = size / 2;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float sumR = 0f;
                float sumG = 0f;
                float sumB = 0f;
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

                            Color p = src[yj * width + xi];

                            if (type == ImageTypeId.Grayscale)
                            {
                                float g = p.grayscale;
                                sumR += g * weight;
                            }
                            else // COLOR
                            {
                                sumR += p.r * weight;
                                sumG += p.g * weight;
                                sumB += p.b * weight;
                            }

                            weightSum += Mathf.Abs(weight);
                        }
                    }
                }

                if (weightSum == 0)
                    weightSum = 1;

                if (type == ImageTypeId.Grayscale)
                {
                    float v = Mathf.Clamp01(sumR / weightSum);
                    dst[y * width + x] = new Color(v, v, v, 1f);
                }
                else // COLOR
                {
                    float r = Mathf.Clamp01(sumR / weightSum);
                    float g = Mathf.Clamp01(sumG / weightSum);
                    float b = Mathf.Clamp01(sumB / weightSum);

                    dst[y * width + x] = new Color(r, g, b, 1f);
                }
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

        int width = binary.width;
        int height = binary.height;

        Color[] src = binary.GetPixels();
        bool[] img = new bool[src.Length];

        for (int i = 0; i < src.Length; i++)
            img[i] = src[i].r < 0.5f;

        bool changed = true;

        while (changed)
        {
            changed = false;
            List<int> toRemove = new List<int>();

            for (int y = 1; y < height - 1; y++)
            {
                for (int x = 1; x < width - 1; x++)
                {
                    int idx = y * width + x;
                    if (!img[idx]) continue;

                    bool[] neighbors = new bool[8];
                    neighbors[0] = img[(y - 1) * width + x];     // P2
                    neighbors[1] = img[(y - 1) * width + (x + 1)]; // P3
                    neighbors[2] = img[y * width + (x + 1)];       // P4
                    neighbors[3] = img[(y + 1) * width + (x + 1)]; // P5
                    neighbors[4] = img[(y + 1) * width + x];       // P6
                    neighbors[5] = img[(y + 1) * width + (x - 1)]; // P7
                    neighbors[6] = img[y * width + (x - 1)];       // P8
                    neighbors[7] = img[(y - 1) * width + (x - 1)]; // P9

                    int blackNeighbors = 0;
                    for (int i = 0; i < 8; i++) if (neighbors[i]) blackNeighbors++;
                    if (blackNeighbors < 2 || blackNeighbors > 6) continue;

                    int transitions = 0;
                    for (int i = 0; i < 8; i++)
                    {
                        if (!neighbors[i] && neighbors[(i + 1) % 8])
                            transitions++;
                    }
                    if (transitions != 1) continue;

                    if (neighbors[0] && neighbors[2] && neighbors[4]) continue;
                    if (neighbors[2] && neighbors[4] && neighbors[6]) continue;

                    toRemove.Add(idx);
                }
            }

            if (toRemove.Count > 0)
            {
                foreach (int idx in toRemove) img[idx] = false;
                changed = true;
            }

            toRemove.Clear();

            for (int y = 1; y < height - 1; y++)
            {
                for (int x = 1; x < width - 1; x++)
                {
                    int idx = y * width + x;
                    if (!img[idx]) continue;

                    bool[] neighbors = new bool[8];
                    neighbors[0] = img[(y - 1) * width + x];     // P2
                    neighbors[1] = img[(y - 1) * width + (x + 1)]; // P3
                    neighbors[2] = img[y * width + (x + 1)];       // P4
                    neighbors[3] = img[(y + 1) * width + (x + 1)]; // P5
                    neighbors[4] = img[(y + 1) * width + x];       // P6
                    neighbors[5] = img[(y + 1) * width + (x - 1)]; // P7
                    neighbors[6] = img[y * width + (x - 1)];       // P8
                    neighbors[7] = img[(y - 1) * width + (x - 1)]; // P9

                    int blackNeighbors = 0;
                    for (int i = 0; i < 8; i++) if (neighbors[i]) blackNeighbors++;
                    if (blackNeighbors < 2 || blackNeighbors > 6) continue;

                    int transitions = 0;
                    for (int i = 0; i < 8; i++)
                    {
                        if (!neighbors[i] && neighbors[(i + 1) % 8])
                            transitions++;
                    }
                    if (transitions != 1) continue;

                    if (neighbors[0] && neighbors[2] && neighbors[6]) continue;
                    if (neighbors[0] && neighbors[4] && neighbors[6]) continue;

                    toRemove.Add(idx);
                }
            }

            if (toRemove.Count > 0)
            {
                foreach (int idx in toRemove) img[idx] = false;
                changed = true;
            }
        }

        Color[] dst = new Color[src.Length];
        for (int i = 0; i < dst.Length; i++)
            dst[i] = img[i] ? Color.black : Color.white;

        output.SetPixels(dst);
        output.Apply();
        return output;
    }
    static Texture2D ApplyMedian(Texture2D input, FilterInstance filter)
    {
        Texture2D output = CreateOutput(input);

        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        int w = input.width;
        int h = input.height;

        bool[] mask = filter.medianMask;
        int size = (int)Mathf.Sqrt(mask.Length);
        int half = size / 2;

        List<float> values = new();

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                values.Clear();

                for (int j = -half; j <= half; j++)
                {
                    for (int i = -half; i <= half; i++)
                    {
                        int xi = x + i;
                        int yj = y + j;

                        if (xi < 0 || xi >= w || yj < 0 || yj >= h)
                            continue;

                        int maskIdx = (j + half) * size + (i + half);

                        if (!mask[maskIdx])
                            continue;

                        values.Add(src[yj * w + xi].grayscale);
                    }
                }

                // maska pusta
                if (values.Count == 0)
                {
                    float g = src[y * w + x].grayscale;
                    dst[y * w + x] = new Color(g, g, g, 1f);
                    continue;
                }

                values.Sort();
                float median = values[values.Count / 2];
                dst[y * w + x] = new Color(median, median, median, 1f);
            }
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }

    static Texture2D ApplyOpening(Texture2D input, FilterInstance filter)
    {
        Texture2D eroded = ApplyErosion(input, filter);
        Texture2D opened = ApplyDilation(eroded, filter);
        Object.Destroy(eroded);
        return opened;
    }

    static Texture2D ApplyClosing(Texture2D input, FilterInstance filter)
    {
        Texture2D dilated = ApplyDilation(input, filter);
        Texture2D closed = ApplyErosion(dilated, filter);
        Object.Destroy(dilated);
        return closed;
    }

    static Texture2D ApplyHistogramEqualization(Texture2D input) //greyscale
    {
        int width = input.width;
        int height = input.height;

        Texture2D output = CreateOutput(input);

        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        int[] histogram = new int[256];

        for (int i = 0; i < src.Length; i++)
        {
            int value = Mathf.RoundToInt(src[i].r * 255f);
            histogram[value]++;
        }

        int[] cdf = new int[256];
        cdf[0] = histogram[0];
        for (int i = 1; i < 256; i++)
            cdf[i] = cdf[i - 1] + histogram[i];

        int pixelCount = width * height;

        float[] lut = new float[256];
        for (int i = 0; i < 256; i++)
            lut[i] = (cdf[i] * 255f) / pixelCount / 255f;

        for (int i = 0; i < src.Length; i++)
        {
            int oldVal = Mathf.RoundToInt(src[i].r * 255f);
            float newVal = Mathf.Clamp01(lut[oldVal]);
            dst[i] = new Color(newVal, newVal, newVal, 1f);
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }

    static Texture2D ApplyHistogramEqualization(Texture2D input, ImageTypeId type)
    {
        Texture2D output = CreateOutput(input);
        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        int pixelCount = src.Length;

        if (type == ImageTypeId.Grayscale)
        {
            int[] hist = new int[256];

            foreach (var p in src)
                hist[Mathf.RoundToInt(p.grayscale * 255)]++;

            int[] cdf = new int[256];
            cdf[0] = hist[0];
            for (int i = 1; i < 256; i++)
                cdf[i] = cdf[i - 1] + hist[i];

            for (int i = 0; i < src.Length; i++)
            {
                int g = Mathf.RoundToInt(src[i].grayscale * 255);
                float v = cdf[g] / (float)pixelCount;
                dst[i] = new Color(v, v, v, 1f);
            }
        }
        else if(type == ImageTypeId.Color)
        {
            float[][] channels = new float[3][]
            {
            new float[pixelCount],
            new float[pixelCount],
            new float[pixelCount]
            };

            for (int i = 0; i < pixelCount; i++)
            {
                channels[0][i] = src[i].r;
                channels[1][i] = src[i].g;
                channels[2][i] = src[i].b;
            }

            for (int c = 0; c < 3; c++)
            {
                int[] hist = new int[256];
                int[] cdf = new int[256];

                for (int i = 0; i < pixelCount; i++)
                    hist[Mathf.RoundToInt(channels[c][i] * 255)]++;

                cdf[0] = hist[0];
                for (int i = 1; i < 256; i++)
                    cdf[i] = cdf[i - 1] + hist[i];

                for (int i = 0; i < pixelCount; i++)
                    channels[c][i] = cdf[Mathf.RoundToInt(channels[c][i] * 255)] / (float)pixelCount;
            }

            for (int i = 0; i < pixelCount; i++)
                dst[i] = new Color(channels[0][i], channels[1][i], channels[2][i], 1f);
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }

    static Texture2D ApplyHistogramStretching(Texture2D input, ImageTypeId type)
    {
        Texture2D output = CreateOutput(input);
        Color[] src = input.GetPixels();
        Color[] dst = new Color[src.Length];

        if (type == ImageTypeId.Grayscale)
        {
            float min = 1f;
            float max = 0f;

            foreach (var p in src)
            {
                float g = p.grayscale;
                if (g < min) min = g;
                if (g > max) max = g;
            }

            float range = Mathf.Max(max - min, 0.0001f);

            for (int i = 0; i < src.Length; i++)
            {
                float g = (src[i].grayscale - min) / range;
                g = Mathf.Clamp01(g);
                dst[i] = new Color(g, g, g, 1f);
            }
        }
        else if(type == ImageTypeId.Color)
        {
            float minR = 1f, maxR = 0f;
            float minG = 1f, maxG = 0f;
            float minB = 1f, maxB = 0f;

            foreach (var p in src)
            {
                minR = Mathf.Min(minR, p.r);
                maxR = Mathf.Max(maxR, p.r);
                minG = Mathf.Min(minG, p.g);
                maxG = Mathf.Max(maxG, p.g);
                minB = Mathf.Min(minB, p.b);
                maxB = Mathf.Max(maxB, p.b);
            }

            float rRange = Mathf.Max(maxR - minR, 0.0001f);
            float gRange = Mathf.Max(maxG - minG, 0.0001f);
            float bRange = Mathf.Max(maxB - minB, 0.0001f);

            for (int i = 0; i < src.Length; i++)
            {
                float r = (src[i].r - minR) / rRange;
                float g = (src[i].g - minG) / gRange;
                float b = (src[i].b - minB) / bRange;

                dst[i] = new Color(
                    Mathf.Clamp01(r),
                    Mathf.Clamp01(g),
                    Mathf.Clamp01(b),
                    1f
                );
            }
        }

        output.SetPixels(dst);
        output.Apply();
        return output;
    }
}