using System.Runtime.InteropServices;
using JetBrains.Annotations;

namespace CSAudio.SDK.InterProcCom;

/// <summary>
///     A named block of shared memory that an APO uses to receive parameters (for example a gain
///     factor) from a UI process while audio is running.
/// </summary>
/// <remarks>
///     <para>
///         The audio engine runs APOs inside <c>audiodg.exe</c>, which lives in <b>session 0</b>
///         as <c>LOCAL SERVICE</c>. A UI runs in the interactive session. The <c>Local\</c>
///         object namespace is private to a session, so a <c>Local\</c> section created by the UI
///         is invisible to the APO and vice versa. Unqualified names use the <c>Global\</c> namespace.
///     </para>
///     <para>
///         Creating an object in <c>Global\</c> from outside session 0 requires
///         <c>SeCreateGlobalPrivilege</c>. Either process can create the block when permitted.
///         Its DACL grants <c>Authenticated Users</c> read/write access to the existing mapping.
///     </para>
///     <para>
///         Create and dispose blocks outside the realtime path. Direct access through
///         <see cref="Pointer" /> requires the caller to keep the view alive.
///     </para>
/// </remarks>
[PublicAPI]
public sealed unsafe class SharedControlBlock : IDisposable
{
    /// <summary>Windows object namespace shared by the service session and the interactive session.</summary>
    private const string GlobalNamespacePrefix = @"Global\";

    private const string LocalNamespacePrefix = @"Local\";
    private const uint FileMapReadWrite = 0x0004 | 0x0002; // FILE_MAP_READ | FILE_MAP_WRITE

    /// <summary>
    ///     DACL used when the block is created: full access for the system, administrators,
    ///     local service, and mapping read/write access for authenticated users.
    /// </summary>
    private const string MappingSDDL =
        "D:P(A;;GA;;;SY)(A;;GA;;;BA)(A;;GA;;;LS)(A;;0x00000006;;;AU)";

    /// <summary>Owned kernel handle for the named section.</summary>
    private nint _mappingHandle;

    /// <summary>Guards against releasing the same view and kernel handle twice.</summary>
    private int _disposed;

    private nint _pointer;
    private int _viewUsers;

    /// <summary>Takes ownership of an open section handle and its mapped view.</summary>
    private SharedControlBlock(string name, nint mappingHandle, nint view, int sizeInBytes)
    {
        Name = name;
        _mappingHandle = mappingHandle;
        _pointer = view;
        SizeInBytes = sizeInBytes;
    }

    /// <summary>The full object name, including the namespace prefix.</summary>
    public string Name { get; }

    /// <summary>Size of the requested writable view in bytes.</summary>
    public int SizeInBytes { get; }

    /// <summary>Pointer to the first byte of the mapped block.</summary>
    public nint Pointer => Volatile.Read(ref _pointer);

    /// <summary>
    ///     Reads or writes a single <see cref="float" /> at the start of the mapped block.
    /// </summary>
    public float Value
    {
        get
        {
            nint view = AcquireView();

            if (view == nint.Zero)
            {
                return 0f;
            }

            float value = Volatile.Read(ref *(float*)view);
            ReleaseView();
            return value;
        }
        set
        {
            nint view = AcquireView();

            if (view == nint.Zero)
            {
                return;
            }

            Volatile.Write(ref *(float*)view, value);
            ReleaseView();
        }
    }

    /// <summary>
    ///     Creates the block (or opens it when it already exists) and maps it read/write.
    /// </summary>
    /// <param name="name">Mapping name. Use <c>Local\</c> for a session-local mapping. The default is <c>Global\</c>.</param>
    /// <param name="sizeInBytes">Size of the block in bytes.</param>
    /// <param name="error">Human-readable reason when the block cannot be created.</param>
    [MustDisposeResource]
    public static SharedControlBlock? CreateOrOpen([LocalizationRequired(false)] string? name, int sizeInBytes,
        out string error)
    {
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(name))
        {
            error = "Expected a nonempty unqualified mapping name.";
            return null;
        }

        string fullName = QualifyName(name);
        ReadOnlySpan<char> unqualifiedName = fullName.AsSpan(fullName.IndexOf('\\') + 1);

        if (unqualifiedName.IsWhiteSpace() || unqualifiedName.Contains('\\') || unqualifiedName.Contains('\0'))
        {
            error = "Expected a nonempty unqualified mapping name.";
            return null;
        }

        if (sizeInBytes < sizeof(float))
        {
            error = "The block must hold at least one float.";
            return null;
        }

        nint mappingHandle = Imports.OpenFileMapping(FileMapReadWrite, 0, fullName);

        if (mappingHandle == nint.Zero)
        {
            mappingHandle = CreateMapping(fullName, sizeInBytes, out error);

            if (mappingHandle == nint.Zero)
            {
                mappingHandle = Imports.OpenFileMapping(FileMapReadWrite, 0, fullName);

                if (mappingHandle == nint.Zero)
                {
                    return null;
                }
            }
        }

        try
        {
            SharedControlBlock? block = MapView(fullName, mappingHandle, sizeInBytes, out error);
            if (block is not null)
            {
                mappingHandle = nint.Zero;
            }

            return block;
        }
        finally
        {
            if (mappingHandle != nint.Zero)
            {
                Imports.CloseHandle(mappingHandle);
            }
        }
    }

    internal static string QualifyName(string name)
    {
        if (name.StartsWith(GlobalNamespacePrefix, StringComparison.OrdinalIgnoreCase))
        {
            return GlobalNamespacePrefix + name[GlobalNamespacePrefix.Length..];
        }

        if (name.StartsWith(LocalNamespacePrefix, StringComparison.OrdinalIgnoreCase))
        {
            return LocalNamespacePrefix + name[LocalNamespacePrefix.Length..];
        }

        return GlobalNamespacePrefix + name;
    }

    private static nint CreateMapping(string fullName, int sizeInBytes, out string error)
    {
        nint securityDescriptor = nint.Zero;

        try
        {
            SecurityAttributes attributes = default;
            attributes.Length = (uint)sizeof(SecurityAttributes);

            if (!Imports.ConvertStringSecurityDescriptorToSecurityDescriptor(MappingSDDL,
                    Library.SDDL_REVISION_1, out securityDescriptor, out _))
            {
                error = $"Security descriptor conversion failed (error {Marshal.GetLastPInvokeError()}).";
                return nint.Zero;
            }

            attributes.SecurityDescriptor = securityDescriptor;
            nint mappingHandle = Imports.CreateFileMapping(Library.INVALID_HANDLE_VALUE, &attributes,
                Library.PAGE_READWRITE, 0, (uint)sizeInBytes, fullName);

            error = mappingHandle == nint.Zero
                ? $"CreateFileMapping for '{fullName}' failed (error {Marshal.GetLastPInvokeError()})."
                : string.Empty;
            return mappingHandle;
        }
        finally
        {
            if (securityDescriptor != nint.Zero)
            {
                Imports.LocalFree(securityDescriptor);
            }
        }
    }

    private static SharedControlBlock? MapView(string fullName, nint mappingHandle, int sizeInBytes, out string error)
    {
        nint view = Imports.MapViewOfFile(mappingHandle, FileMapReadWrite, 0, 0, (nuint)sizeInBytes);

        if (view == nint.Zero)
        {
            error = $"MapViewOfFile for '{fullName}' failed (error {Marshal.GetLastPInvokeError()}).";
            return null;
        }

        try
        {
            error = string.Empty;
            return new SharedControlBlock(fullName, mappingHandle, view, sizeInBytes);
        }
        catch
        {
            Imports.UnmapViewOfFile(view);
            throw;
        }
    }

    internal nint AcquireView()
    {
        if (Pointer == nint.Zero)
        {
            return nint.Zero;
        }

        Interlocked.Increment(ref _viewUsers);
        nint view = Pointer;

        if (view == nint.Zero)
        {
            ReleaseView();
        }

        return view;
    }

    internal void ReleaseView() => Interlocked.Decrement(ref _viewUsers);

    /// <summary>
    ///     Unmaps this process's view and closes its section handle. Previously obtained data pointers then become invalid.
    /// </summary>
    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        nint view = Pointer;
        Volatile.Write(ref _pointer, nint.Zero);
        Thread.MemoryBarrier();

        if (view != nint.Zero)
        {
            // Only teardown waits. An acquisition that races with teardown rechecks the published pointer.
            SpinWait wait = default;

            while (Volatile.Read(ref _viewUsers) != 0)
            {
                wait.SpinOnce();
            }

            Imports.UnmapViewOfFile(view);
        }

        if (_mappingHandle == nint.Zero)
        {
            return;
        }

        Imports.CloseHandle(_mappingHandle);
        _mappingHandle = nint.Zero;
    }
}