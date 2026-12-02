namespace Materials;

/// <summary>
/// How near a picture decoded from blocks comes to the picture it was encoded from, as a peak
/// signal to noise ratio, whole, for the blocks written in each BC7 mode, or for BC6H's floats.
/// </summary>
/// <remarks>
/// The figure is 10 log10 of 255 squared over the mean of the squared differences, in decibels, so
/// a mean squared error of 1 in a channel is 48.1 dB and one of 4 is 42.1 dB. It is taken on the
/// numbers the bytes hold, an sRGB color's too, since the error a block's endpoints make is made in
/// those numbers. A picture decoded exactly has no error and its figure is infinite.
/// </remarks>
public static class PictureQuality
{
    /// <summary>
    /// The peak signal to noise ratio of a decoded picture against its source, over the first
    /// channels of each texel.
    /// </summary>
    /// <param name="source">The source texels, four bytes each.</param>
    /// <param name="decoded">The decoded texels, four bytes each, of the same count.</param>
    /// <param name="channels">How many of red, green, blue and alpha are compared, from one to
    /// four.</param>
    /// <returns>The figure in decibels, or infinity where the channels are equal.</returns>
    /// <exception cref="ArgumentException">The two are not the same length, a multiple of four
    /// bytes, or the channels are not from one to four.</exception>
    public static double Psnr(ReadOnlySpan<byte> source, ReadOnlySpan<byte> decoded, int channels = 4)
    {
        if (channels is < 1 or > 4)
            throw new ArgumentException($"A texel has four channels, and {channels} were asked for.", nameof(channels));
        if (source.Length != decoded.Length || source.Length % 4 != 0)
            throw new ArgumentException($"The pictures hold {source.Length} and {decoded.Length} bytes, and must hold the same, a multiple of four.", nameof(decoded));

        var sum = new Squares();
        for (int at = 0; at < source.Length; at += 4)
            sum.Add(source.Slice(at, 4), decoded.Slice(at, 4), channels);
        return sum.Psnr();
    }

    /// <summary>
    /// The peak signal to noise ratio of a picture of half-precision floats decoded from BC6H
    /// against its source, taken on the values mapped by x over one plus x, over the red, green and
    /// blue of each texel.
    /// </summary>
    /// <param name="source">The source texels, four halves each.</param>
    /// <param name="decoded">The decoded texels, four halves each, of the same count.</param>
    /// <returns>The figure in decibels, with a peak of one, or infinity where the two are
    /// equal.</returns>
    /// <remarks>
    /// A byte's figure takes its peak from the byte's range, and a half's range reaches 65504, so
    /// the values are mapped to the unit range first, where an error in a dark texel weighs about
    /// what it does to the picture seen, not the little it does to the light. A source value BC6H
    /// cannot hold, a negative or not-a-number one, is read as zero, and one past 65504 as 65504,
    /// as the writer writes them. The alpha is not compared, since the format holds none.
    /// </remarks>
    /// <exception cref="ArgumentException">The two are not the same length, or not a multiple of
    /// four halves.</exception>
    public static double PsnrHdr(ReadOnlySpan<Half> source, ReadOnlySpan<Half> decoded)
    {
        if (source.Length != decoded.Length || source.Length % 4 != 0)
            throw new ArgumentException($"The pictures hold {source.Length} and {decoded.Length} halves, and must hold the same, a multiple of four.", nameof(decoded));

        double total = 0.0;
        long count = 0;
        for (int at = 0; at < source.Length; at += 4)
            for (int c = 0; c < 3; c++, count++)
            {
                double difference = Tone((double)source[at + c]) - Tone((double)decoded[at + c]);
                total += difference * difference;
            }

        return total == 0.0 ? double.PositiveInfinity : 10.0 * Math.Log10(count / total);
    }

    // A value held to BC6H's range and mapped to the unit range.
    private static double Tone(double value)
    {
        double held = Bc6hEncoder.Clamp(value);
        return held / (1.0 + held);
    }

    /// <summary>
    /// The figure of the blocks of a BC7 picture written in each of the eight modes, taken against
    /// the source over the texels those blocks hold.
    /// </summary>
    /// <param name="source">The source texels, four bytes each, rows from the top.</param>
    /// <param name="blocks">The picture's BC7 blocks, 16 bytes each, the picture's whole
    /// blocks.</param>
    /// <param name="width">The width in texels, one or more.</param>
    /// <param name="height">The height in texels, one or more.</param>
    /// <returns>
    /// Eight entries, one a mode, each the count of blocks written in it and their figure, which is
    /// infinite for a mode no block uses. A block with no mode is reserved and counted in none.
    /// </returns>
    /// <exception cref="ArgumentException">The source or the blocks are not the size the picture
    /// gives.</exception>
    public static (int Blocks, double Psnr)[] Bc7ByMode(ReadOnlySpan<byte> source, ReadOnlySpan<byte> blocks, int width, int height)
    {
        if (source.Length != 4L * width * height)
            throw new ArgumentException($"A picture of {width} by {height} holds {4L * width * height} bytes, and {source.Length} were given.", nameof(source));
        var decoded = Texels.Decode(PictureFormat.Bc7, blocks, width, height);

        var counts = new int[8];
        var sums = new Squares[8];
        int across = (width + 3) / 4, down = (height + 3) / 4;
        for (int by = 0; by < down; by++)
        for (int bx = 0; bx < across; bx++)
        {
            int mode = Mode(blocks[(by * across + bx) * 16]);
            if (mode == 8) continue;
            counts[mode]++;
            for (int y = by * 4; y < Math.Min(by * 4 + 4, height); y++)
            for (int x = bx * 4; x < Math.Min(bx * 4 + 4, width); x++)
            {
                int at = (y * width + x) * 4;
                sums[mode].Add(source.Slice(at, 4), decoded.AsSpan(at, 4), 4);
            }
        }

        return [.. Enumerable.Range(0, 8).Select(mode => (counts[mode], sums[mode].Psnr()))];
    }

    // A BC7 block's mode is the count of zeros below its first one bit, eight where it has none.
    private static int Mode(byte first) => first == 0 ? 8 : System.Numerics.BitOperations.TrailingZeroCount(first);

    private struct Squares
    {
        private long _sum, _count;

        public void Add(ReadOnlySpan<byte> source, ReadOnlySpan<byte> decoded, int channels)
        {
            for (int c = 0; c < channels; c++)
            {
                long d = source[c] - decoded[c];
                _sum += d * d;
            }

            _count += channels;
        }

        public readonly double Psnr() =>
            _sum == 0 ? double.PositiveInfinity : 10.0 * Math.Log10(255.0 * 255.0 * _count / _sum);
    }
}
