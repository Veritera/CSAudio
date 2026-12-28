using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo
namespace CSAudio.Native.AudioFormats;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ADPCMCoefficientSet
{
    public short Coef1;
    public short Coef2;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ADPCMWaveFormat
{
    public WaveFormatEx Format;
    public ushort SamplesPerBlock;
    public ushort NumCoef;

    public static ReadOnlySpan<ADPCMCoefficientSet> GetCoefficients(ReadOnlySpan<byte> buffer)
    {
        int headerSize = Unsafe.SizeOf<ADPCMWaveFormat>();

        if (buffer.Length < headerSize)
        {
            throw new ArgumentException(
                "Invalid ADPCM format buffer.", nameof(buffer));
        }

        ref readonly ADPCMWaveFormat header = ref MemoryMarshal.AsRef<ADPCMWaveFormat>(buffer);

        int baseFormatSize = Unsafe.SizeOf<WaveFormatEx>();
        int extraHeaderBytes = headerSize - baseFormatSize;
        int coefBytesLength = header.NumCoef * Unsafe.SizeOf<ADPCMCoefficientSet>();

        if (header.Format.Size < extraHeaderBytes + coefBytesLength ||
            header.Format.Size > buffer.Length - baseFormatSize)
        {
            throw new ArgumentException(
                "Invalid ADPCM coefficient count or buffer size.", nameof(buffer));
        }

        if (header.NumCoef == 0)
        {
            return [];
        }

        ReadOnlySpan<byte> coefBytes = buffer.Slice(headerSize, coefBytesLength);
        return MemoryMarshal.Cast<byte, ADPCMCoefficientSet>(coefBytes);
    }
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct DVIADPCMWaveFormat
{
    public WaveFormatEx Format;
    public ushort SamplesPerBlock;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct IMAADPCMWaveFormat
{
    public WaveFormatEx Format;
    public ushort SamplesPerBlock;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct MediaSpaceADPCMWaveFormat
{
    public WaveFormatEx Format;
    public ushort Revision;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SierraADPCMWaveFormat
{
    public WaveFormatEx Format;
    public ushort Revision;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct G723ADPCMWaveFormat
{
    public WaveFormatEx Format;
    public ushort ExtraSize;
    public ushort AuxBlockSize;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct YamahaADPCMWaveFormat
{
    public WaveFormatEx Format;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ADPCMEWaveFormat
{
    public WaveFormatEx Format;
    public ushort SampelsPerBlock;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct DigiADPCMMWaveFormat
{
    public WaveFormatEx Format;
    public ushort SamplesPerBlock;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct NMSVBXADPCMMWaveFormat
{
    public WaveFormatEx Format;
    public ushort SamplesPerBlock;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct G721ADPCMMWaveFormat
{
    public WaveFormatEx Format;
    public ushort AuxBlockSize;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct CreativeADPCMWaveFormat
{
    public WaveFormatEx Format;
    public ushort Revision;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct OLIADPCMWaveFormat
{
    public WaveFormatEx Format;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct CSIMAADPCMWaveFormat
{
    public WaveFormatEx Format;
}