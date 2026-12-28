using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

// ReSharper disable InconsistentNaming
namespace CSAudio.Native;

[GeneratedComInterface]
[Guid("784CFD40-9F89-456E-A1A6-873B006A664E")]
public partial interface IAudioEndpointFormatControl
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int ResetToDefault(uint resetFlags);
}