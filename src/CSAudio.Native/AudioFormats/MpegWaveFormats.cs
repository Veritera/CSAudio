using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo
namespace CSAudio.Native.AudioFormats;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct MPEG1WaveFormat
{
    public WaveFormatEx Format;
    public ushort HeadLayer;
    public uint HeadBitrate;
    public ushort HeadMode;
    public ushort HeadModeExt;
    public ushort HeadEmphasis;
    public ushort HeadFlags;
    public uint PTSLow;
    public uint PTSHigh;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct MPEGLayer3WaveFormat
{
    public WaveFormatEx Format;
    public ushort ID;
    public uint Flags;
    public ushort BlockSize;
    public ushort FramesPerBlock;
    public ushort CodecDelay;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct HEAACWaveInfo
{
    public WaveFormatEx Format;
    public ushort PayloadType;
    public ushort AudioProfileLevelIndication;
    public ushort StructType;
    public ushort Reserved1;
    public uint Reserved2;
}

/// <summary>
///     Native 31-byte <c>HEAACWAVEFORMAT</c> layout including the trailing 1-byte
///     <c>pbAudioSpecificConfig[1]</c> placeholder.
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct HEAACWaveFormat
{
    public HEAACWaveInfo Info;
    public byte AudioSpecificConfig0;

    public static ReadOnlySpan<byte> GetAudioSpecificConfig(ReadOnlySpan<byte> buffer)
    {
        int headerSize = Unsafe.SizeOf<HEAACWaveInfo>();

        if (buffer.Length < headerSize)
        {
            throw new ArgumentException(
                "Invalid HE-AAC format buffer.", nameof(buffer));
        }

        ref readonly HEAACWaveInfo info = ref MemoryMarshal.AsRef<HEAACWaveInfo>(buffer);

        int extraInfoSize = headerSize - Unsafe.SizeOf<WaveFormatEx>();
        int configLength = info.Format.Size - extraInfoSize;

        if (configLength < 0 || configLength > buffer.Length - headerSize)
        {
            throw new ArgumentException(
                "Invalid AudioSpecificConfig size.", nameof(buffer));
        }

        return info.StructType != 0 ? [] : buffer.Slice(headerSize, configLength);
    }
}