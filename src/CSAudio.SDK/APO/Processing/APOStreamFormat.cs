using JetBrains.Annotations;

namespace CSAudio.SDK.APO.Processing;

/// <summary>
///     The parts of a <c>WAVEFORMATEX</c>/<c>WAVEFORMATEXTENSIBLE</c> structure that the
///     framework needs for format validation.
/// </summary>
[PublicAPI]
public readonly struct APOStreamFormat : IEquatable<APOStreamFormat>
{
    /// <summary>Wave format tag from WAVEFORMATEX, including the extensible tag when present.</summary>
    public ushort FormatTag { get; init; }

    /// <summary>Number of interleaved channels in each audio frame.</summary>
    public ushort Channels { get; init; }

    /// <summary>Frame rate in hertz reported by the native wave format.</summary>
    public uint SamplesPerSecond { get; init; }

    /// <summary>Size of one interleaved frame in bytes.</summary>
    public ushort BlockAlign { get; init; }

    /// <summary>Container width of one channel sample in bits.</summary>
    public ushort BitsPerSample { get; init; }

    /// <summary>Number of significant sample bits reported by the parsed format.</summary>
    public ushort ValidBitsPerSample { get; init; }

    /// <summary>Speaker-position bit mask copied from an extensible wave format.</summary>
    public uint ChannelMask { get; init; }

    /// <summary>Subtype GUID identifying the sample encoding of an extensible wave format.</summary>
    public Guid SubFormat { get; init; }

    /// <summary>Number of bytes following the basic WAVEFORMATEX header.</summary>
    public ushort ExtraSize { get; init; }

    /// <summary>Indicates whether both channel count and sample rate are positive.</summary>
    public bool IsValid => Channels > 0 && SamplesPerSecond > 0;

    /// <summary>Compares the fields describing the stream layout and encoding. ExtraSize is excluded from the comparison.</summary>
    [Pure]
    public bool Equals(APOStreamFormat other) =>
        FormatTag == other.FormatTag &&
        Channels == other.Channels &&
        SamplesPerSecond == other.SamplesPerSecond &&
        BitsPerSample == other.BitsPerSample &&
        BlockAlign == other.BlockAlign &&
        ValidBitsPerSample == other.ValidBitsPerSample &&
        ChannelMask == other.ChannelMask &&
        SubFormat == other.SubFormat;

    /// <summary>Tests whether another object represents the same audio stream layout and encoding.</summary>
    [Pure]
    public override bool Equals(object? obj) => obj is APOStreamFormat other && Equals(other);

    /// <summary>Computes a hash from the core wave format fields used in comparisons.</summary>
    [Pure]
    public override int GetHashCode() =>
        HashCode.Combine(FormatTag, Channels, SamplesPerSecond, BitsPerSample, BlockAlign);

    /// <summary>Returns true when both snapshots describe the same stream layout and encoding.</summary>
    [Pure]
    public static bool operator ==(APOStreamFormat left, APOStreamFormat right) => left.Equals(right);

    /// <summary>Returns true when the stream layout or encoding differs.</summary>
    [Pure]
    public static bool operator !=(APOStreamFormat left, APOStreamFormat right) => !left.Equals(right);

    /// <summary>Formats the sample rate, channel layout, bit widths and subtype for diagnostics.</summary>
    [Pure]
    public override string ToString() =>
        $"tag 0x{FormatTag:X4} {SamplesPerSecond} Hz {Channels} ch {BitsPerSample} bit " +
        $"(valid {ValidBitsPerSample}, align {BlockAlign}, mask 0x{ChannelMask:X}, cbSize {ExtraSize}, sub {SubFormat})";
}