using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common.Identifiers;

namespace CSAudio.Native;

[GeneratedComInterface]
[Guid(InterfaceIDs.IClassFactoryString)]
public partial interface IClassFactory
{
    [PreserveSig]
    int CreateInstance(
        nint outerUnknown,
        in Guid interfaceId,
        out nint nativeObjectPointer);

    [PreserveSig]
    int LockServer([MarshalAs(UnmanagedType.Bool)] bool shouldLock);
}