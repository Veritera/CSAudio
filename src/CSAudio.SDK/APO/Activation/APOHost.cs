using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Native;
using CSAudio.SDK.APO.Registration;
using CSAudio.SDK.Diagnostics;
using CSAudio.SDK.Interop;
using JetBrains.Annotations;

namespace CSAudio.SDK.APO.Activation;

/// <summary>
///     Implements the exported entry points of an APO DLL. The source generator emits the
///     native <c>[UnmanagedCallersOnly]</c> exports that forward to these methods.
/// </summary>
[PublicAPI]
public static class APOHost
{
    /// <summary>Serializes access to cached class factories.</summary>
    private static readonly Lock FactoryLock = new();

    /// <summary>Keeps class factories reachable for the lifetime of the native module.</summary>
    private static APOClassFactory[] _factories = [];

    /// <summary>
    ///     <c>DllGetClassObject</c>: hands out the <c>IClassFactory</c> (or any other interface
    ///     the factory supports) for the requested APO CLSID.
    /// </summary>
    [MustUseReturnValue]
    public static unsafe int DllGetClassObject(
        Guid* classId,
        Guid* interfaceId,
        nint* nativeObjectPointer,
        ReadOnlySpan<APOFactoryEntry> entries)
    {
        if (classId == null || interfaceId == null || nativeObjectPointer == null)
        {
            return HResults.E_POINTER;
        }

        *nativeObjectPointer = nint.Zero;

        Guid requestedClassId = *classId;
        Guid requestedInterfaceId = *interfaceId;

        int index = IndexOf(entries, requestedClassId);

        if (index < 0)
        {
            Logger.Log(prefix: "APOHost.DllGetClassObject",
                message:
                $"  CLSID {requestedClassId:B} is unavailable (HRESULT 0x{HResults.CLASS_E_CLASSNOTAVAILABLE:X8})");
            return HResults.CLASS_E_CLASSNOTAVAILABLE;
        }

        try
        {
            APOClassFactory factory = GetOrCreateFactory(entries[index]);

            nint unknown = (nint)ComInterfaceMarshaller<IClassFactory>.ConvertToUnmanaged(factory);

            if (unknown == nint.Zero)
            {
                return HResults.E_OUTOFMEMORY;
            }

            try
            {
                int result = Marshal.QueryInterface(unknown, in requestedInterfaceId, out nint target);
                if (result < 0)
                {
                    Logger.Log(prefix: "APOHost.DllGetClassObject",
                        message:
                        $"CLSID {requestedClassId:B}, QueryInterface for {requestedInterfaceId:B} returned 0x{result:X8}");
                    return result;
                }

                *nativeObjectPointer = target;
                return HResults.S_OK;
            }
            finally
            {
                Marshal.Release(unknown);
            }
        }
        catch (Exception ex)
        {
            Logger.Log(prefix: "APOHost.DllGetClassObject",
                message:
                $"CLSID {requestedClassId:B}: activation failed (HRESULT 0x{HResults.E_UNEXPECTED:X8}, exception 0x{ex.HResult:X8}): {ex.Message}");
            *nativeObjectPointer = nint.Zero;
            return HResults.E_UNEXPECTED;
        }
    }

    /// <summary>
    ///     Always returns <c>S_FALSE</c> to keep the native module loaded in the host process.
    /// </summary>
    /// <remarks>
    ///     Unlike pure C++ COM servers that track instance counts to allow unloading via <c>CoFreeUnusedLibraries</c>,
    ///     a .NET Native AOT runtime cannot be safely unloaded from a running process (<c>audiodg.exe</c>).
    ///     Returning <c>S_OK</c> would cause Windows to call <c>FreeLibrary</c> while runtime structures and
    ///     background threads are still active, crashing the audio service.
    /// </remarks>
    [Pure]
    public static int DllCanUnloadNow()
    {
        return HResults.S_FALSE;
    }

    /// <summary>Registers every generated factory entry for this module using its resolved DLL path.</summary>
    [MustUseReturnValue]
    public static int DllRegisterServer(ReadOnlySpan<APOFactoryEntry> entries)
    {
        string modulePath = Helper.GetDllPath(out string error);

        if (modulePath.Length == 0)
        {
            Logger.Log(prefix: "APOHost.DllRegisterServer", message: $"{error} (HRESULT 0x{HResults.E_UNEXPECTED:X8})");
            return HResults.E_UNEXPECTED;
        }

        foreach (APOFactoryEntry entry in entries)
        {
            int result = APORegistration.Apply(APORegistration.Create(entry, modulePath));

            if (result >= 0)
            {
                continue;
            }

            Logger.Log("APOHost.DllRegisterServer",
                $"CLSID {entry.ClassId:B}: registration failed (HRESULT 0x{result:X8}).");
            return result;
        }

        return HResults.S_OK;
    }

    /// <summary>Applies or removes explicit <c>bind=endpoint:effect@apo</c> assignments.</summary>
    [MustUseReturnValue]
    public static int DllInstall(int install, nint cmdLine, ReadOnlySpan<APOFactoryEntry> entries)
    {
        try
        {
            string? line = Marshal.PtrToStringUni(cmdLine);

            if (string.IsNullOrWhiteSpace(line))
            {
                return HResults.S_OK;
            }

            List<APOEndpointBinding> bindings = [];

            foreach (string command in line.Split(';', StringSplitOptions.TrimEntries))
            {
                if (!TryParseBinding(command, entries, out APOEndpointBinding binding))
                {
                    Logger.Log("APOHost.DllInstall", $"Invalid binding or unknown/ambiguous APO: '{command}'.");
                    return HResults.E_INVALIDARG;
                }

                bindings.Add(binding);
            }

            return APORegistration.UpdateEndpointBindings(bindings, install != 0);
        }
        catch (Exception ex)
        {
            Logger.Log("APOHost.DllInstall",
                $"Endpoint configuration failed (HRESULT 0x{ex.HResult:X8}): {ex.Message}");
            return ex.HResult;
        }
    }

    private static bool TryParseBinding(
        string command, ReadOnlySpan<APOFactoryEntry> entries, out APOEndpointBinding binding)
    {
        binding = default;
        const string prefix = "bind=";
        int colon = command.IndexOf(':');
        int at = command.IndexOf('@');

        if (!command.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || colon <= prefix.Length ||
            at <= colon || !Guid.TryParse(command.AsSpan(prefix.Length, colon - prefix.Length), out Guid endpointId) ||
            endpointId == Guid.Empty)
        {
            return false;
        }

        EffectType effectType = command[(colon + 1)..at].Trim().ToLowerInvariant() switch
        {
            "sfx" => EffectType.StreamEffect,
            "mfx" => EffectType.ModeEffect,
            "efx" => EffectType.EndpointEffect,
            "all" => EffectType.All,
            _ => EffectType.None
        };

        string name = command[(at + 1)..].Trim();

        if (effectType == EffectType.None || name.Length == 0)
        {
            return false;
        }

        Guid classId = Guid.Empty;

        if (Guid.TryParse(name, out Guid requestedId))
        {
            if (IndexOf(entries, requestedId) >= 0)
            {
                classId = requestedId;
            }
        }
        else
        {
            foreach (APOFactoryEntry entry in entries)
            {
                if (!name.Equals(entry.Name, StringComparison.OrdinalIgnoreCase) &&
                    !name.Equals(entry.Metadata.FriendlyName, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (classId != Guid.Empty && classId != entry.ClassId)
                {
                    return false;
                }

                classId = entry.ClassId;
            }
        }

        binding = new APOEndpointBinding(endpointId, effectType, classId);
        return classId != Guid.Empty;
    }

    /// <summary>Clears matching endpoint effect assignments before removing the class registrations.</summary>
    [MustUseReturnValue]
    public static int DllUnregisterServer(ReadOnlySpan<APOFactoryEntry> entries)
    {
        int cleanupResult = APORegistration.RemoveFromEndpoints(entries);
        if (cleanupResult < 0)
        {
            return cleanupResult;
        }

        int firstFailure = 0;

        foreach (APOFactoryEntry entry in entries)
        {
            int result = APORegistration.Remove(entry.ClassId);

            if (result < 0 && firstFailure == 0)
            {
                firstFailure = result;
            }
        }

        return firstFailure;
    }

    /// <summary>Finds the generated entry for a requested CLSID and returns a negative index when no entry matches.</summary>
    private static int IndexOf(ReadOnlySpan<APOFactoryEntry> entries, Guid classId)
    {
        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].ClassId == classId)
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>
    ///     One class factory object per CLSID, created on first use and rooted for the lifetime of
    ///     the module - the same lifetime model as the ATL class objects used by the WDK samples.
    /// </summary>
    private static APOClassFactory GetOrCreateFactory(APOFactoryEntry entry)
    {
        APOClassFactory[] factories = Volatile.Read(ref _factories);

        foreach (APOClassFactory factory in factories)
        {
            if (factory.Entry.ClassId == entry.ClassId)
            {
                return factory;
            }
        }

        lock (FactoryLock)
        {
            factories = _factories;

            foreach (APOClassFactory factory in factories)
            {
                if (factory.Entry.ClassId == entry.ClassId)
                {
                    return factory;
                }
            }

            APOClassFactory created = new(entry);
            APOClassFactory[] updated = new APOClassFactory[factories.Length + 1];
            factories.CopyTo(updated, 0);
            updated[^1] = created;
            Volatile.Write(ref _factories, updated);

            return created;
        }
    }
}