using System.Runtime.InteropServices;

#pragma warning disable IDE0130
#pragma warning disable CA1050
// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo;

/// <summary>
///     <c>WAVEFORMAT</c>: 14 bytes. <c>Pack = 1</c> is required - with the default packing the
///     struct would be padded to 16 bytes and every field of a nested
///     <see cref="WaveFormatExtensible" /> would be off by two bytes.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct WaveFormat
{
    public ushort FormatTag;
    public ushort Channels;
    public uint SamplesPerSecond;
    public uint AverageBytesPerSecond;
    public ushort BlockAlign;
}

/// <summary><c>WAVEFORMATPCM</c>: 16 bytes.</summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct PCMWaveFormat
{
    public WaveFormat Format;
    public ushort BitsPerSample;
}

/// <summary>
///     <c>WAVEFORMATEX</c>: 18 bytes. <c>Pack = 1</c> is required, see <see cref="WaveFormat" />.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct WaveFormatEx
{
    public ushort FormatTag;
    public ushort Channels;
    public uint SamplesPerSecond;
    public uint AverageBytesPerSecond;
    public ushort BlockAlign;
    public ushort BitsPerSample;
    public ushort Size;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct WaveFormatExtensible
{
    public WaveFormatEx Format;
    public WaveFormatExtensibleSamples Samples;
    public uint ChannelMask;
    public Guid SubFormat;
}

[StructLayout(LayoutKind.Explicit, Size = 2, Pack = 1)]
public struct WaveFormatExtensibleSamples
{
    [FieldOffset(0)] public ushort ValidBitsPerSample;

    [FieldOffset(0)] public ushort SamplesPerBlock;

    [FieldOffset(0)] public ushort Reserved;
}