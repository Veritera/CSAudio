using System.Runtime.InteropServices;

// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo
namespace CSAudio.Native.AudioFormats;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public unsafe struct WaveFilter
{
    public uint Struct;
    public uint FilterTag;
    public uint Filter;
    public fixed uint Reserved[5];
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct WaveFilterVolumeTag
{
    public WaveFilter Filter;
    public uint Volume;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct WaveFilterEchoTag
{
    public WaveFilter Filter;
    public uint Volume;
    public uint Delay;
}