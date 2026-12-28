using System.Runtime.InteropServices;
using CSAudio.Common.Identifiers;
using JetBrains.Annotations;

namespace CSAudio.SDK.APO.Activation;

/// <summary>Helpers for translating module identities and COM identifiers into registration and diagnostic strings.</summary>
[PublicAPI]
public static class Helper
{
    /// <summary>
    ///     Fully qualified path of the module that contains this code. Used by
    ///     <c>DllRegisterServer</c> to write the <c>InprocServer32</c> value.
    /// </summary>
    [MustUseReturnValue]
    public static unsafe string GetDllPath(out string errorMessage)
    {
        errorMessage = string.Empty;

        nint functionPointer = (nint)(delegate* unmanaged<void>)&GetAddressMarker;

        bool success = Imports.GetModuleHandleEx(
            dwFlags: Library.GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS |
                     Library.GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT,
            lpModuleName: functionPointer,
            phModule: out nint moduleHandle
        );

        if (!success)
        {
            errorMessage = $"GetModuleHandleEx failed (error {Marshal.GetLastPInvokeError()}).";
            return string.Empty;
        }

        Span<char> buffer = stackalloc char[1024];
        uint length =
            Imports.GetModuleFileName(moduleHandle, ref MemoryMarshal.GetReference(buffer), (uint)buffer.Length);

        if (length == 0)
        {
            errorMessage = $"GetModuleFileName failed (error {Marshal.GetLastPInvokeError()}).";
            return string.Empty;
        }

        if (length < buffer.Length)
        {
            return new string(buffer[..(int)length]);
        }

        errorMessage = "Module path exceeds the buffer size.";
        return string.Empty;
    }

    /// <summary>Provides a stable function address within the native image for module path lookup.</summary>
    [UnmanagedCallersOnly]
    private static void GetAddressMarker()
    {
    }

    /// <summary>Returns a diagnostic name for a recognized COM interface identifier.</summary>
    internal static string GetInterfaceName(Guid iid) => iid switch
    {
        _ when iid == InterfaceIDs.IAudioProcessingObject => nameof(InterfaceIDs.IAudioProcessingObject),
        _ when iid == InterfaceIDs.IAudioProcessingObjectRT => nameof(InterfaceIDs.IAudioProcessingObjectRT),
        _ when iid == InterfaceIDs.IAudioProcessingObjectConfiguration => nameof(InterfaceIDs.IAudioProcessingObjectConfiguration),
        _ when iid == InterfaceIDs.IAudioSystemEffects => nameof(InterfaceIDs.IAudioSystemEffects),
        _ when iid == InterfaceIDs.IAudioSystemEffects2 => nameof(InterfaceIDs.IAudioSystemEffects2),
        _ when iid == InterfaceIDs.IUnknown => nameof(InterfaceIDs.IUnknown),
        _ when iid == InterfaceIDs.IClassFactory => nameof(InterfaceIDs.IClassFactory),
        _ => "unknown interface"
    };

    /// <summary>Formats a GUID the way it is stored in the registry (<c>{XXXXXXXX-....}</c>).</summary>
    internal static string ToRegistryString(this Guid id) => id.ToString("B").ToUpperInvariant();
}