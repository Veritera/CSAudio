using System.Runtime.InteropServices;
using JetBrains.Annotations;

namespace CSAudio.SDK.InterProcCom;

/// <summary>Native SECURITY_ATTRIBUTES layout passed to CreateFileMapping.</summary>
[StructLayout(LayoutKind.Sequential)]
internal struct SecurityAttributes
{
    /// <summary>Size of this native descriptor in bytes.</summary>
    public uint Length;

    /// <summary>Pointer to the native security descriptor used when creating the section.</summary>
    public nint SecurityDescriptor;

    /// <summary>Win32 flag controlling inheritance of the section handle by child processes.</summary>
    [UsedImplicitly] public int InheritHandle;
}