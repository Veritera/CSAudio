using JetBrains.Annotations;

namespace CSAudio.SDK;

// Will eventually be moved/replaced by a more robust interop library, but for now this is a simple wrapper around the native Windows APIs we need to use for module discovery and cross-process control mappings.

/// <summary>
///     Native Windows entry points used for module discovery, debugger output and cross-process control
///     mappings.
/// </summary>
[PublicAPI]
public static class Library
{
    /// <summary>Interprets the module-name argument as an address within the module.</summary>
    public const uint GET_MODULE_HANDLE_EX_FLAG_FROM_ADDRESS = 0x00000004;

    /// <summary>Looks up a module without incrementing its loader reference count.</summary>
    public const uint GET_MODULE_HANDLE_EX_FLAG_UNCHANGED_REFCOUNT = 0x00000002;

    /// <summary>Requests read/write protection for the shared mapping's pages.</summary>
    public const uint PAGE_READWRITE = 0x04;

    /// <summary>Requests full access when mapping a view into the current process.</summary>
    public const uint FILE_MAP_ALL_ACCESS = 0xF001F;

    /// <summary>Selects revision 1 of the security descriptor string format.</summary>
    public const uint SDDL_REVISION_1 = 1;

    /// <summary>Pseudo-handle passed to CreateFileMapping to allocate a page-file-backed section.</summary>
    public static readonly nint INVALID_HANDLE_VALUE = -1;
}