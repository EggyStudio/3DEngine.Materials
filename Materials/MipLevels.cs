namespace Materials;

// The means a mip chain takes of what its texels mean rather than of the bytes that store them,
// each in the arithmetic and the order scripts/textures.py takes it, so the writer's levels are
// the script's byte for byte: an sRGB color averaged in linear light, a normal map's vectors
// summed and made a unit again, and a roughness widened by the slope variance that shortening
// holds. Every sum is a double's, added one term after another, with no fused multiply.
internal static class MipLevels
{
    // The widening of a roughness by a normal's slope variance, in squares of alpha, twice the
    // variance a von Mises-Fisher spread of the normals leaves, as Beckmann's alpha squared is
    // twice the variance of its slopes.
    private const double SlopeWidening = 2.0;

    // The sRGB curve's byte as light, and the light at which a byte is nearest in the curve's own
    // numbers, each held to a multiple of 2^-24 so Math.Pow and Python's pow land on the same
    // numbers however each rounds its last bit.
    private static readonly double[] LightOfByte = [.. Enumerable.Range(0, 256).Select(b => Held(Light(b / 255.0)))];
    private static readonly double[] Nearest = [.. Enumerable.Range(0, 255).Select(b => Held(Light((b + 0.5) / 255.0)))];

    private static double Light(double value) =>
        value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);

    private static double Held(double value) => Math.Round(value * 16777216.0) / 16777216.0;

    // The byte whose sRGB number is nearest a light: how many thresholds it has reached.
    private static byte ByteOf(double light)
    {
        int low = 0, high = Nearest.Length;
        while (low < high)
        {
            int middle = (low + high) / 2;
            if (light < Nearest[middle]) high = middle;
            else low = middle + 1;
        }

        return (byte)low;
    }

    // For each texel of a side shrunk from one length to another, the first texel it reads and the
    // share of each, as Pillow's box resampling reads them, so a side that halves unevenly takes
    // the texels the script's levels do.
    private static (int First, double[] Weights)[] BoxShares(int inside, int outside)
    {
        double scale = (double)inside / outside, filterscale = Math.Max(scale, 1.0);
        double support = 0.5 * filterscale, inverse = 1.0 / filterscale;
        var shares = new (int, double[])[outside];
        for (int x = 0; x < outside; x++)
        {
            double center = (x + 0.5) * scale;
            int first = Math.Max(0, (int)(center - support + 0.5));
            int last = Math.Min(inside, (int)(center + support + 0.5));
            var raw = new double[last - first];
            double total = 0.0;
            for (int k = 0; k < raw.Length; k++)
            {
                double at = (k + first - center + 0.5) * inverse;
                raw[k] = at > -0.5 && at <= 0.5 ? 1.0 : 0.0;
                total += raw[k];
            }

            for (int k = 0; k < raw.Length; k++) raw[k] = total != 0.0 ? raw[k] / total : raw[k];
            shares[x] = (first, raw);
        }

        return shares;
    }

    // A picture's numbers, a row after a row, shrunk by the box across and then down, with no
    // rounding between.
    private static double[] Halved(double[] values, int width, int height, int across, int down)
    {
        var wide = values;
        if (across != width)
        {
            wide = new double[across * height];
            var shares = BoxShares(width, across);
            for (int y = 0; y < height; y++)
            for (int x = 0; x < across; x++)
            {
                double total = 0.0;
                for (int k = 0; k < shares[x].Weights.Length; k++) total += values[y * width + shares[x].First + k] * shares[x].Weights[k];
                wide[y * across + x] = total;
            }
        }

        if (down == height) return wide;
        var result = new double[across * down];
        var rows = BoxShares(height, down);
        for (int y = 0; y < down; y++)
        for (int x = 0; x < across; x++)
        {
            double total = 0.0;
            for (int k = 0; k < rows[y].Weights.Length; k++) total += wide[(rows[y].First + k) * across + x] * rows[y].Weights[k];
            result[y * across + x] = total;
        }

        return result;
    }

    // The red, green and blue of the level below a picture, each averaged in linear light, the
    // alpha as the picture's own box leaves it, written into the level's texels.
    public static void HalvedLight(byte[] above, int width, int height, byte[] level, int across, int down)
    {
        for (int c = 0; c < 3; c++)
        {
            var light = new double[width * height];
            for (int i = 0; i < light.Length; i++) light[i] = LightOfByte[above[i * 4 + c]];
            var mean = Halved(light, width, height, across, down);
            for (int i = 0; i < mean.Length; i++) level[i * 4 + c] = ByteOf(mean[i]);
        }
    }

    // A normal map's levels rewritten, each texel the mean of the unit normals under it made a unit
    // again, with each texel's mean length before that, a one where the normals under it agree and
    // less as they part. The map holds X and Y in red and green, its Z what makes a unit length as
    // the GPU rebuilds it, and the top level is kept. Index 0 of the lengths is empty.
    public static double[]?[] Normals(List<(byte[] Rgba, int Width, int Height)> levels)
    {
        var (top, width, height) = levels[0];
        var x = new double[width * height];
        var y = new double[width * height];
        var z = new double[width * height];
        for (int i = 0; i < x.Length; i++)
        {
            x[i] = top[i * 4] / 127.5 - 1.0;
            y[i] = top[i * 4 + 1] / 127.5 - 1.0;
            z[i] = Math.Sqrt(Math.Max(0.0, 1.0 - x[i] * x[i] - y[i] * y[i]));
            double unit = Math.Sqrt(x[i] * x[i] + y[i] * y[i] + z[i] * z[i]);
            x[i] /= unit;
            y[i] /= unit;
            z[i] /= unit;
        }

        var lengths = new double[]?[levels.Count];
        for (int index = 1; index < levels.Count; index++)
        {
            var (rgba, across, down) = levels[index];
            x = Halved(x, width, height, across, down);
            y = Halved(y, width, height, across, down);
            z = Halved(z, width, height, across, down);
            (width, height) = (across, down);
            var length = new double[x.Length];
            for (int i = 0; i < length.Length; i++)
            {
                length[i] = Math.Sqrt(x[i] * x[i] + y[i] * y[i] + z[i] * z[i]);
                // A mean of no length, normals that cancel, stands up as the flat normal.
                bool none = length[i] <= 1e-12;
                rgba[i * 4] = Packed(none ? 0.0 : x[i] / length[i]);
                rgba[i * 4 + 1] = Packed(none ? 0.0 : y[i] / length[i]);
                rgba[i * 4 + 2] = Packed(none ? 1.0 : z[i] / length[i]);
            }

            lengths[index] = length;
        }

        return lengths;
    }

    private static byte Packed(double unit) => (byte)Math.Clamp(Math.Round((unit + 1.0) * 127.5), 0, 255);

    // A surface's levels with each texel's roughness, in green, widened by the slope variance the
    // normals under it hold, 1 / kappa of the von Mises-Fisher spread whose mean length the normal
    // map has there, in alpha squared where alpha is the roughness squared. The top level is kept.
    public static void Carried(List<(byte[] Rgba, int Width, int Height)> levels, double[]?[] lengths)
    {
        for (int index = 1; index < levels.Count; index++)
        {
            var rgba = levels[index].Rgba;
            var length = lengths[index]!;
            for (int i = 0; i < length.Length; i++)
            {
                double mean = length[i];
                if (mean >= 1.0 || mean <= 0.0) continue;
                double kappa = mean * (3.0 - mean * mean) / (1.0 - mean * mean);
                double r = rgba[i * 4 + 1] / 255.0;
                double alphaSquared = r * r * r * r + SlopeWidening / kappa;
                rgba[i * 4 + 1] = (byte)Math.Min(255, (int)Math.Round(Math.Sqrt(Math.Sqrt(alphaSquared)) * 255.0));
            }
        }
    }
}
