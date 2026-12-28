using System.Runtime.InteropServices;

namespace CSAudio.Native;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct BinaryStringBlob
{
    public uint Size;
    public byte* Data;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct ClipboardData
{
    public uint Size;
    public int Format;
    public byte* Data;
}