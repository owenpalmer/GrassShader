using UnityEngine;

namespace SoDMods.GrassShader;

/// <summary>The noise texture gusts and colour patches are read from: smooth, and it repeats without a seam.</summary>
internal static class Wind
{
    private static float[] sortedY;

    /// <summary>The value of the noise's second channel that this share of the texture is under (the noise bunches up
    /// around the middle, so a threshold moved evenly doesn't take an even share away).</summary>
    internal static float Quantile(float share) =>
        sortedY == null ? share : sortedY[Mathf.Clamp(Mathf.RoundToInt(share * (sortedY.Length - 1)), 0, sortedY.Length - 1)];

    internal static Texture2D Noise(int size, int seed)
    {
        var state = new System.Random(seed);
        var channels = new float[2][];
        for (int c = 0; c < 2; c++)
        {
            var sum = new float[size * size];
            float weight = 1;
            for (int cells = 4; cells <= 32; cells *= 2, weight *= 0.5f)
            {
                var grid = new float[cells * cells];
                for (int i = 0; i < grid.Length; i++) grid[i] = (float)state.NextDouble();
                for (int y = 0; y < size; y++)
                    for (int x = 0; x < size; x++)
                    {
                        float fx = x * cells / (float)size, fy = y * cells / (float)size;
                        int x0 = (int)fx, y0 = (int)fy, x1 = (x0 + 1) % cells, y1 = (y0 + 1) % cells;
                        float tx = Mathf.SmoothStep(0, 1, fx - x0), ty = Mathf.SmoothStep(0, 1, fy - y0);
                        sum[y * size + x] += weight * Mathf.Lerp(Mathf.Lerp(grid[y0 * cells + x0], grid[y0 * cells + x1], tx),
                            Mathf.Lerp(grid[y1 * cells + x0], grid[y1 * cells + x1], tx), ty);
                    }
            }
            // stretch to the whole 0..1
            float min = Mathf.Min(sum), max = Mathf.Max(sum);
            for (int i = 0; i < sum.Length; i++) sum[i] = (sum[i] - min) / (max - min);
            channels[c] = sum;
        }
        sortedY = (float[])channels[1].Clone();
        System.Array.Sort(sortedY);
        var pixels = new Color[size * size];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = new Color(channels[0][i], channels[1][i], 0, 1);
        var t = new Texture2D(size, size, TextureFormat.RGBA32, false, true)
        {
            name = "GrassShader noise", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
        };
        t.SetPixels(pixels);
        t.Apply(false, true);
        return t;
    }
}
