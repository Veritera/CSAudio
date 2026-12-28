using System.Runtime.InteropServices;

namespace CSAudio.Native;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct Blob
{
    public uint Size;
    public byte* BlobData;
}