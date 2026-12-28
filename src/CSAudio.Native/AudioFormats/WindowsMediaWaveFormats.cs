using System.Runtime.InteropServices;

// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo
namespace CSAudio.Native.AudioFormats;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct MSAudio1WaveFormat
{
    public WaveFormatEx Format;
    public ushort SamplesPerBlock;
    public ushort EncodeOptions;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct WMAudio2WaveFormat
{
    public WaveFormatEx Format;
    public uint SamplesPerBlock;
    public ushort EncodeOptions;
    public uint SuperBlockAlign;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct WMAudio3WaveFormat
{
    public WaveFormatEx Format;
    public ushort ValidBitsPerSample;
    public uint ChannelMask;
    public uint Reserved1;
    public uint Reserved2;
    public ushort EncodeOptions;
    public ushort Reserved3;
}