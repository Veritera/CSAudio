using System.Runtime.InteropServices;

// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo
namespace CSAudio.Native.AudioFormats;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct DRMWaveFormat
{
    public WaveFormatEx Format;
    public ushort Reserved;
    public uint ContentId;
    public WaveFormatEx Secure;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct DigistdWaveFormat
{
    public WaveFormatEx Format;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct DigiFixWaveFormat
{
    public WaveFormatEx Format;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct CreativeFastSpeechFormat
{
    public WaveFormatEx Format;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SonarCWaveFormat
{
    public WaveFormatEx Format;
    public ushort CompressionType;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public unsafe struct TrueSpeechWaveFormat
{
    public WaveFormatEx Format;
    public ushort Revision;
    public ushort SamplesPerBlock;
    public fixed byte Reserved[28];
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct EchoSCLWaveFormat
{
    public WaveFormatEx Format;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct AudioFileAF36WaveFormat
{
    public WaveFormatEx Format;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct APTXWaveFormat
{
    public WaveFormatEx Format;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct AudioFileAF10WaveFormat
{
    public WaveFormatEx Format;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct DolbyAC2WaveFormat
{
    public WaveFormatEx Format;
    public ushort AuxBitsCode;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct GSM610WaveFormat
{
    public WaveFormatEx Format;
    public ushort SamplesPerBlock;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ContresVQLPCWaveFormat
{
    public WaveFormatEx Format;
    public ushort SamplesPerBlock;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct DigiRealWaveFormat
{
    public WaveFormatEx Format;
    public ushort SamplesPerBlock;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct ContresCR10WaveFormat
{
    public WaveFormatEx Format;
    public ushort SamplesPerBlock;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct CreativeFastSpeech8Format
{
    public WaveFormatEx Format;
    public ushort Revision;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct CreativeFastSpeech10Format
{
    public WaveFormatEx Format;
    public ushort Revision;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct FMTownsSNDWaveFormat
{
    public WaveFormatEx Format;
    public ushort Revision;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct OLIGSMWaveFormat
{
    public WaveFormatEx Format;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct OLICELPWaveFormat
{
    public WaveFormatEx Format;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct OLISBCWaveFormat
{
    public WaveFormatEx Format;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct OLIOPRWaveFormat
{
    public WaveFormatEx Format;
}