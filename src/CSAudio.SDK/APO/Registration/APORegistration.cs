using CSAudio.Common.Identifiers;
using CSAudio.SDK.APO.Activation;
using CSAudio.SDK.Diagnostics;
using CSAudio.SDK.Interop;
using JetBrains.Annotations;
using Microsoft.Win32;

namespace CSAudio.SDK.APO.Registration;

/// <summary>
///     Builds and applies the registry entries that Windows needs to activate an APO.
/// </summary>
/// <remarks>
///     <para>
///         The plan is separated from the registry access so that it can be unit tested
///         without touching <c>HKLM</c>.
///     </para>
///     <para>
///         Registering an APO is only half of the story: an APO is activated by the audio
///         engine for a specific endpoint, which requires additional per-device
///         <c>FxProperties</c> values keyed by <see cref="PropertySetIDs.AudioEffects"/> and a property ID.
///         <c>DllInstall</c> applies those device-specific assignments.
///     </para>
/// </remarks>
[PublicAPI]
public static class APORegistration
{
    /// <summary>Registry path beneath the machine classes root for audio engine APO descriptors.</summary>
    private const string AudioProcessingObjectsKey = @"AudioEngine\AudioProcessingObjects";

    /// <summary>COM threading model registered for the native in-process server.</summary>
    private const string ThreadingModel = "Both";

    /// <summary>
    ///   Registry path beneath <c>HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio</c> for audio endpoints.
    /// </summary>
    private const string EndpointPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio";

    /// <summary>
    ///  Registry subkey beneath each audio endpoint for the <c>FxProperties</c> values that assign APOs to the endpoint.
    /// </summary>
    private const string FxProperties = "FxProperties";

    /// <summary>
    ///  Registry value name for the default processing mode of an endpoint effect. This is the fallback value when no APOs are assigned to the endpoint.
    /// </summary>
    private const string DefaultProcessingMode = "{" + AudioProcessingModeIDs.DefaultString + "}";

    /// <summary>
    ///   Registry value names for the single and chain effect CLSIDs of an endpoint effect.<br></br>The single value is used when only one APO is assigned to the endpoint, and the chain value is used when multiple APOs are assigned.
    /// </summary>
    private static readonly string[] DataFlows = ["Render", "Capture"];

    /// <summary>Creates the registry keys and values for a single APO.</summary>
    [Pure]
    public static IReadOnlyList<APORegistryKey> Create(APOFactoryEntry entry, string modulePath)
    {
        ArgumentException.ThrowIfNullOrEmpty(argument: modulePath);

        APOMetadataAttribute metadata = entry.Metadata;
        string classId = metadata.ClassId.ToRegistryString();

        List<APORegistryValue> apoSettings =
        [
            new(Name: "FriendlyName", Value: metadata.FriendlyName, Kind: RegistryValueKind.String),
            new(Name: "Copyright", Value: metadata.CopyrightInfo, Kind: RegistryValueKind.String),
            new(Name: "MajorVersion", Value: (int)metadata.MajorVersion, Kind: RegistryValueKind.DWord),
            new(Name: "MinorVersion", Value: (int)metadata.MinorVersion, Kind: RegistryValueKind.DWord),
            new(Name: "Flags", Value: (int)metadata.Flags, Kind: RegistryValueKind.DWord),
            new(Name: "MinInputConnections", Value: (int)metadata.MinInputConnections, Kind: RegistryValueKind.DWord),
            new(Name: "MaxInputConnections", Value: (int)metadata.EffectiveMaxInputConnections,
                Kind: RegistryValueKind.DWord),
            new(Name: "MinOutputConnections", Value: (int)metadata.MinOutputConnections, Kind: RegistryValueKind.DWord),
            new(Name: "MaxOutputConnections", Value: (int)metadata.EffectiveMaxOutputConnections,
                Kind: RegistryValueKind.DWord),
            new(Name: "MaxInstances", Value: (int)metadata.MaxInstances, Kind: RegistryValueKind.DWord),
            new(Name: "APOInterface0",
                Value: InterfaceIDs.IAudioProcessingObject.ToRegistryString(),
                Kind: RegistryValueKind.String),

            new(Name: "NumAPOInterfaces", Value: 1, Kind: RegistryValueKind.DWord)
        ];

        return
        [
            new APORegistryKey(Path: $@"CLSID\{classId}",
                Values:
                [
                    new APORegistryValue(Name: null, Value: metadata.FriendlyName, Kind: RegistryValueKind.String)
                ]),
            new APORegistryKey(Path: $@"CLSID\{classId}\InprocServer32",
                Values:
                [
                    new APORegistryValue(Name: null, Value: modulePath, Kind: RegistryValueKind.String),
                    new APORegistryValue(Name: "ThreadingModel", Value: ThreadingModel, Kind: RegistryValueKind.String)
                ]),
            new APORegistryKey(Path: $@"{AudioProcessingObjectsKey}\{classId}", Values: apoSettings)
        ];
    }

    /// <summary>Writes the plan to <c>HKLM\SOFTWARE\Classes</c>.</summary>
    [MustUseReturnValue]
    public static int Apply(IReadOnlyList<APORegistryKey> plan)
    {
        try
        {
            using RegistryKey machine =
                RegistryKey.OpenBaseKey(hKey: RegistryHive.LocalMachine, view: RegistryView.Registry64);
            using RegistryKey classesRoot = machine.OpenSubKey(name: @"SOFTWARE\Classes", writable: true)
                                            ?? throw new InvalidOperationException(
                                                message: "Machine classes key unavailable.");

            foreach (APORegistryKey key in plan)
            {
                using RegistryKey subKey = classesRoot.CreateSubKey(subkey: key.Path, writable: true);
                foreach (APORegistryValue value in key.Values)
                {
                    subKey.SetValue(name: value.Name, value: value.Value, valueKind: value.Kind);
                }
            }

            return HResults.S_OK;
        }
        catch (UnauthorizedAccessException ex)
        {
            Logger.Log(prefix: "APORegistration",
                message: $"Registration requires elevation: {ex.Message}");
            return HResults.E_ACCESSDENIED;
        }
        catch (Exception ex)
        {
            Logger.Log(prefix: "APORegistration",
                message: $"Registration write failed (HRESULT 0x{ex.HResult:X8}): {ex.Message}");
            return HResults.E_UNEXPECTED;
        }
    }

    /// <summary>Removes all registry entries of a single APO CLSID.</summary>
    [MustUseReturnValue]
    public static int Remove(Guid classId)
    {
        string id = classId.ToRegistryString();

        try
        {
            using RegistryKey machine =
                RegistryKey.OpenBaseKey(hKey: RegistryHive.LocalMachine, view: RegistryView.Registry64);
            using RegistryKey classesRoot = machine.OpenSubKey(name: @"SOFTWARE\Classes", writable: true)
                                            ?? throw new InvalidOperationException(
                                                message: "Machine classes key unavailable.");
            classesRoot.DeleteSubKeyTree(subkey: $@"CLSID\{id}", throwOnMissingSubKey: false);
            classesRoot.DeleteSubKeyTree(subkey: $@"{AudioProcessingObjectsKey}\{id}", throwOnMissingSubKey: false);

            return HResults.S_OK;
        }
        catch (UnauthorizedAccessException ex)
        {
            Logger.Log(prefix: "APORegistration",
                message:
                $"Unregistration of {id} requires elevation (HRESULT 0x{HResults.E_ACCESSDENIED:X8}): {ex.Message}");
            return HResults.E_ACCESSDENIED;
        }
        catch (Exception ex)
        {
            Logger.Log(prefix: "APORegistration",
                message:
                $"Unregistration of {id} failed (HRESULT 0x{HResults.E_UNEXPECTED:X8}, exception 0x{ex.HResult:X8}): {ex.Message}");
            return HResults.E_UNEXPECTED;
        }
    }

    internal static int UpdateEndpointBindings(IReadOnlyList<APOEndpointBinding> bindings, bool install)
    {
        return WithEndpointRegistry(update: machine =>
        {
            List<RegistryKey> keys = [];
            List<RegistryKey> createdUnder = [];
            List<EndpointValueChange> changes = [];
            int applied = 0;

            try
            {
                foreach (IGrouping<Guid, APOEndpointBinding> endpoint in
                         bindings.GroupBy(keySelector: binding => binding.EndpointId))
                {
                    string? path = FindEndpointPath(machine: machine, endpointId: endpoint.Key);

                    if (path is null)
                    {
                        if (install)
                        {
                            throw new FileNotFoundException(message: $"Audio endpoint {endpoint.Key:B} was not found.");
                        }

                        continue;
                    }

                    RegistryKey? fxKey = machine.OpenSubKey(name: $@"{path}\{FxProperties}", writable: true);

                    if (fxKey is null && install)
                    {
                        RegistryKey device = machine.OpenSubKey(name: path, writable: true)
                                             ?? throw new FileNotFoundException(
                                                 message: $"Audio endpoint {endpoint.Key:B} was removed.");
                        keys.Add(item: device);
                        fxKey = device.CreateSubKey(subkey: FxProperties, writable: true);
                        createdUnder.Add(item: device);
                    }

                    if (fxKey is null)
                    {
                        continue;
                    }

                    keys.Add(item: fxKey);
                    IEnumerable<IGrouping<(string Single, string Chain, string Modes), Guid>> slots = endpoint
                        .SelectMany(binding => EffectTypeExtensions.GetEndpointValueNames(binding.EffectType),
                            (binding, names) => (binding.ClassId, Names: names))
                        .GroupBy(binding => binding.Names, binding => binding.ClassId);

                    foreach (IGrouping<(string Single, string Chain, string Modes), Guid> slot in slots)
                    {
                        Guid[] classIds = [.. slot.Distinct()];
                        PlanEndpointChanges(key: fxKey, names: slot.Key, classIds: classIds, install: install,
                            changes: changes);
                    }
                }

                for (; applied < changes.Count; applied++)
                {
                    changes[index: applied].Apply();
                }
            }
            catch
            {
                for (int i = applied - 1; i >= 0; i--)
                {
                    try
                    {
                        changes[index: i].Undo();
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(prefix: "APORegistration", message: $"Endpoint value rollback failed: {ex.Message}");
                    }
                }

                foreach (RegistryKey device in createdUnder)
                {
                    try
                    {
                        using RegistryKey? fxKey = device.OpenSubKey(name: FxProperties);

                        if (fxKey is { ValueCount: 0, SubKeyCount: 0 })
                        {
                            device.DeleteSubKey(subkey: FxProperties, throwOnMissingSubKey: false);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.Log(prefix: "APORegistration", message: $"Endpoint key rollback failed: {ex.Message}");
                    }
                }

                throw;
            }
            finally
            {
                foreach (RegistryKey key in keys)
                {
                    key.Dispose();
                }
            }
        });
    }

    private static string? FindEndpointPath(RegistryKey machine, Guid endpointId)
    {
        string? match = null;

        foreach (string flow in DataFlows)
        {
            string path = $@"{EndpointPath}\{flow}\{endpointId.ToRegistryString()}";
            using RegistryKey? endpoint = machine.OpenSubKey(name: path);

            if (endpoint is null)
            {
                continue;
            }

            if (match is not null)
            {
                throw new ArgumentException(
                    message: $"Audio endpoint {endpointId:B} exists under both Render and Capture.");
            }

            match = path;
        }

        return match;
    }

    private static void PlanEndpointChanges(
        RegistryKey key, (string Single, string Chain, string Modes) names, Guid[] classIds, bool install,
        List<EndpointValueChange> changes)
    {
        (string singleName, string chainName, string modesName) = names;
        EndpointValueChange single = new(key: key, name: singleName);
        EndpointValueChange chain = new(key: key, name: chainName);

        if (!install)
        {
            PlanEndpointRemoval(change: single, matches: Matches, allowChain: false, changes: changes);
            PlanEndpointRemoval(change: chain, matches: Matches, allowChain: true, changes: changes);
            return;
        }

        if (!IsValidClsid(value: single.Original) || chain.Original is not (null or string[]))
        {
            throw new InvalidDataException(
                message: $"Invalid CLSID properties '{singleName}' or '{chainName}' under '{key.Name}'.");
        }

        EndpointValueChange modes = new(key: key, name: modesName);

        if (modes.Original is null)
        {
            changes.Add(item: modes with { Value = new[] { DefaultProcessingMode } });
        }

        string? previous = single.Original as string;

        if (chain.Original is null && classIds.Length == 1 && (previous is null || Matches(text: previous)))
        {
            if (previous is null)
            {
                changes.Add(item: single with { Value = classIds[0].ToRegistryString() });
            }

            return;
        }

        // When expanding a single effect into a chain, include the original effect and retain its fallback value.
        string[] existing = chain.Original as string[] ?? (previous is null ? [] : [previous]);
        IEnumerable<Guid> missing =
            classIds.Where(predicate: id =>
                !existing.Any(predicate: value => Guid.TryParse(input: value, result: out Guid other) && other == id));

        string[] updated = [.. existing, .. missing.Select(selector: id => id.ToRegistryString())];

        if (updated.Length != existing.Length)
        {
            changes.Add(item: chain with { Value = updated });
        }

        return;

        bool Matches(string text) => Guid.TryParse(input: text, result: out Guid id) && classIds.Contains(value: id);
    }

    private static bool IsValidClsid(object? value) =>
        value is null || (value is string id && Guid.TryParse(input: id, result: out _));

    private static void PlanEndpointRemoval(
        EndpointValueChange change, Predicate<string> matches, bool allowChain, List<EndpointValueChange> changes)
    {
        if (change.Original is string id && matches(id))
        {
            changes.Add(item: change);
        }
        else if (allowChain && change.Original is string[] chain)
        {
            string[] remaining = Array.FindAll(array: chain, match: id2 => !matches(id2));

            if (remaining.Length != chain.Length)
            {
                changes.Add(item: change with { Value = remaining.Length == 0 ? null : remaining });
            }
        }
    }

    internal static int RemoveFromEndpoints(ReadOnlySpan<APOFactoryEntry> entries)
    {
        HashSet<Guid> classIds = [];

        foreach (APOFactoryEntry entry in entries)
        {
            classIds.Add(item: entry.ClassId);
        }

        if (classIds.Count == 0)
        {
            return HResults.S_OK;
        }

        HashSet<string> chainNames =
            [with(comparer: StringComparer.OrdinalIgnoreCase), .. EffectType.All.GetMultiClassIDPropertyKeys()];
        int firstFailure = HResults.S_OK;
        int registryResult = WithEndpointRegistry(update: machine =>
        {
            foreach (string flow in DataFlows)
            {
                using RegistryKey? flowKey = machine.OpenSubKey(name: $@"{EndpointPath}\{flow}");

                if (flowKey is null)
                {
                    continue;
                }

                foreach (string endpoint in flowKey.GetSubKeyNames())
                {
                    try
                    {
                        using RegistryKey? fxKey = flowKey.OpenSubKey(name: $@"{endpoint}\{FxProperties}");

                        if (fxKey is null)
                        {
                            continue;
                        }

                        List<EndpointValueChange> changes = [];

                        foreach (string name in fxKey.GetValueNames())
                        {
                            PlanEndpointRemoval(change: new EndpointValueChange(key: fxKey, name: name),
                                matches: Matches,
                                allowChain: chainNames.Contains(item: name), changes: changes);
                        }

                        if (changes.Count == 0)
                        {
                            continue;
                        }

                        using RegistryKey? writable =
                            flowKey.OpenSubKey(name: $@"{endpoint}\{FxProperties}", writable: true);

                        if (writable is null)
                        {
                            throw new IOException($"Could not open '{fxKey.Name}' for writing.");
                        }

                        foreach (EndpointValueChange change in changes)
                        {
                            (change with { Key = writable }).Apply();
                        }
                    }
                    catch (Exception ex)
                    {
                        if (firstFailure == HResults.S_OK)
                        {
                            firstFailure = ex.HResult;
                        }

                        Logger.Log(prefix: "APORegistration",
                            message: $"FxProperties cleanup for {flow} {endpoint} failed (HRESULT 0x{ex.HResult:X8}): {ex.Message}");
                    }
                }
            }
        });

        return firstFailure < 0 ? firstFailure : registryResult;

        bool Matches(string text) => Guid.TryParse(input: text, result: out Guid id) && classIds.Contains(item: id);
    }

    private static int WithEndpointRegistry(Action<RegistryKey> update)
    {
        try
        {
            using Mutex mutex = new(initiallyOwned: false, name: @"Global\CSAudio.EndpointRegistration");

            try
            {
                mutex.WaitOne();
            }
            catch (AbandonedMutexException)
            {
                // The runtime has granted ownership of the mutex.
            }

            try
            {
                using RegistryKey machine =
                    RegistryKey.OpenBaseKey(hKey: RegistryHive.LocalMachine, view: RegistryView.Registry64);
                update(obj: machine);
                return HResults.S_OK;
            }
            finally
            {
                mutex.ReleaseMutex();
            }
        }
        catch (Exception ex)
        {
            Logger.Log(prefix: "APORegistration",
                message: $"Endpoint registry update failed (HRESULT 0x{ex.HResult:X8}): {ex.Message}");
            return ex.HResult;
        }
    }
}   