<p align="center">
 <img src="assets/CSAudio-Windows-SDK-Glow.svg" width="500" height="500" alt="CSAudio Logo">
</p>

CSAudio is a C# toolkit for Windows audio. Enumerate WASAPI endpoints, capture and render audio, or build Audio Processing Objects (APOs) that Windows loads into its audio engine (`audiodg.exe`).
</br>APOs can exchange parameters with a separate control app through lock-free shared memory.

> **Early development.** APIs may change and some features are still being tested.

## Packages

- [**CSAudio.SDK**](src/CSAudio.SDK) provides endpoint enumeration and notifications, shared-mode WASAPI capture (including loopback) and render streams, and [`APOBase`](src/CSAudio.SDK/APO/APOBase.cs) for effects compiled with Native AOT.
  </br>[`SharedControlBlock<T>`](src/CSAudio.SDK/InterProcCom/SharedControlBlock.Generic.cs) provides lock-free parameter snapshots between processes.
- [**CSAudio.Native**](src/CSAudio.Native) provides Windows COM interfaces, native audio format structures, and low-level interop.
- [**CSAudio.Common**](src/CSAudio.Common) provides shared Windows audio identifiers, MMREG constants, format tags and helpers, speaker masks, and RIFF FourCCs.

## Requirements

- Windows 10 or 11, x64 only (`win-x64`).
- .NET 11 SDK. Target `net11.0-windows` for CSAudio.SDK and CSAudio.Native. CSAudio.Common targets `net11.0`.
  </br>[Download .NET 11](https://dotnet.microsoft.com/en-us/download/dotnet/11.0)
- To publish your own APO DLL, use Native AOT and install Visual Studio or Visual Studio Build Tools with **Desktop development with C++** and a Windows SDK.
  </br>[Native AOT prerequisites](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/?tabs=windows)

## Quickstart

Install the SDK. It brings in CSAudio.Native and CSAudio.Common transitively.

```powershell
dotnet add package CSAudio.SDK
```

For low-level COM interop or shared definitions, install the package that provides the APIs you need.

```powershell
dotnet add package CSAudio.Native
dotnet add package CSAudio.Common
```

### Build a mute APO

Add these properties to a .NET class library project that references CSAudio.SDK.

```xml
<PropertyGroup>
  <TargetFramework>net11.0-windows</TargetFramework>
  <PlatformTarget>x64</PlatformTarget>
  <RuntimeIdentifier>win-x64</RuntimeIdentifier>
  <PublishAot>true</PublishAot>
  <NativeLib>Shared</NativeLib>
  <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
  <Nullable>enable</Nullable>
</PropertyGroup>
```

[`APOBase`](src/CSAudio.SDK/APO/APOBase.cs) accepts **32-bit IEEE float** input and output by default. Override `OnIsInputFormatSupported` and `OnIsOutputFormatSupported` to negotiate other formats and handle them in your processing callback.

The example opens shared memory during setup, publishes defaults with `TryWriteInitial` only while the block is unwritten, and releases the mapping in `OnUnlock`. The audio callback calls `TryRead` once per buffer. If a writer overlaps the read, the callback uses its last valid snapshot. Keep allocation, locks, logging, and I/O outside `OnAudioProcess`.

```csharp
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.SDK.APO;
using CSAudio.SDK.APO.Processing;
using CSAudio.SDK.InterProcCom;

namespace MyAudioEffects;

[StructLayout(LayoutKind.Sequential)]
public struct MuteParameters
{
    public const string MappingName = "MyAudioEffects_Mute_v1";
    public int Muted;
}

[GeneratedComClass]
public sealed partial class MuteAPO : APOBase
{
    // Use a unique CLSID for your effect.
    public static APOMetadataAttribute Metadata { get; } = new(
        classId: "2C5D447E-D326-4A3F-BE44-53C729D61129",
        friendlyName: "Mute APO",
        copyrightInfo: "",
        majorVersion: 1,
        minorVersion: 0,
        flags: APOProcessingOptions.Default | APOProcessingOptions.InPlace,
        minInputConnections: 1,
        maxInputConnections: 1,
        minOutputConnections: 1,
        maxOutputConnections: 1,
        maxInstances: uint.MaxValue);

    protected override APOMetadataAttribute APOMetadata => Metadata;
    protected override string APOName => nameof(MuteAPO);

    private SharedControlBlock<MuteParameters>? _block;
    private MuteParameters _parameters;

    protected override void OnSetupProcessing(uint sampleRate, uint channelCount)
    {
        _parameters = default;
        _block = SharedControlBlock<MuteParameters>.CreateOrOpen(MuteParameters.MappingName, out _);

        if (_block is { } block)
        {
            // A false result means a controller already published a snapshot.
            _ = block.TryWriteInitial(in _parameters);
        }
    }

    protected override void OnAudioProcess(AudioConnectionBuffers inputs, AudioConnectionBuffers outputs)
    {
        if (_block is { } block && block.TryRead(out MuteParameters parameters))
        {
            _parameters = parameters;
        }

        PassThrough(inputs, outputs);

        if (_parameters.Muted != 0 && outputs.Length > 0 && !outputs[0].IsInvalid)
        {
            outputs[0].IsSilent = true;
        }
    }

    protected override void OnUnlock()
    {
        _block?.Dispose();
        _block = null;
    }
}
```

### Update parameters from the UI

Share the same unmanaged struct layout and mapping name between the APO and the control app. The example uses the default `Global\` namespace so the audio engine and UI can share the mapping across sessions. Start the APO before the UI writes, so the audio engine can create the global mapping.

```csharp
using CSAudio.SDK.InterProcCom;

namespace MyAudioEffects;

public sealed class MuteController() : APOControllerBase<MuteParameters>(MuteParameters.MappingName)
{
    public bool SetMuted(bool muted) => WriteAll(new MuteParameters { Muted = muted ? 1 : 0 });
}
```

Keep the controller alive for the lifetime of the UI and dispose it when the UI closes. Call `controller.SetMuted(true)` from a UI event to publish a full snapshot. Use `TryUpdate` to modify fields in an existing snapshot. Both can return `false` if the mapping is unavailable or a concurrent write wins. Handle failure in the UI, for example by retrying on the next UI tick. For direct access from the control process, [`SharedControlBlock<T>.TryWrite`](src/CSAudio.SDK/InterProcCom/SharedControlBlock.Generic.cs) also publishes a full snapshot. [`APOControllerBase<T>`](src/CSAudio.SDK/InterProcCom/APOControllerBase.cs) can open the mapping lazily and uses a lock, so keep it on the control side.

### Manual COM exports

The manual path uses the struct and metadata above. In the APO DLL project, define a factory table and forward all five native exports to [`APOHost`](src/CSAudio.SDK/APO/Activation/APOHost.cs). `[GeneratedComClass]` is supplied by .NET's COM tooling.

```csharp
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSAudio.SDK.APO.Activation;

namespace MyAudioEffects;

internal static class APOExports
{
    private static readonly APOFactoryEntry[] Entries =
    [
        new(MuteAPO.Metadata.ClassId, MuteAPO.Metadata, static () => new MuteAPO())
        {
            Name = nameof(MuteAPO)
        }
    ];

    [UnmanagedCallersOnly(EntryPoint = "DllGetClassObject", CallConvs = [typeof(CallConvStdcall)])]
    public static unsafe int DllGetClassObject(Guid* classId, Guid* interfaceId, nint* nativeObjectPointer)
        => APOHost.DllGetClassObject(classId, interfaceId, nativeObjectPointer, Entries);

    [UnmanagedCallersOnly(EntryPoint = "DllCanUnloadNow", CallConvs = [typeof(CallConvStdcall)])]
    public static int DllCanUnloadNow() => APOHost.DllCanUnloadNow();

    [UnmanagedCallersOnly(EntryPoint = "DllRegisterServer", CallConvs = [typeof(CallConvStdcall)])]
    public static int DllRegisterServer() => APOHost.DllRegisterServer(Entries);

    [UnmanagedCallersOnly(EntryPoint = "DllUnregisterServer", CallConvs = [typeof(CallConvStdcall)])]
    public static int DllUnregisterServer() => APOHost.DllUnregisterServer(Entries);

    [UnmanagedCallersOnly(EntryPoint = "DllInstall", CallConvs = [typeof(CallConvStdcall)])]
    public static int DllInstall(int install, nint cmdLine) => APOHost.DllInstall(install, cmdLine, Entries);
}
```

### Optional source generator

**`Veritera.Generators.CSAudio` is fully optional.** CSAudio.SDK supports handwritten COM exports and unmanaged parameter structs as shown above. If you choose the generator, add it to your effect project.

```powershell
dotnet add package Veritera.Generators.CSAudio
```

Apply `[APOMetadata(...)]` to a partial APO class to generate its metadata, factory table, and COM exports. Keep `[GeneratedComClass]` and remove the handwritten metadata and exports from the example when using generated activation. For generated parameter properties, defaults, and validation, apply `[SharedParameters]` to a partial struct and mark its fields with `[Parameter]`. The sample uses generated activation with a handwritten unmanaged parameter struct. [SampleAPO source](https://github.com/Veritera/CSAudio/tree/HEAD/Samples/SampleAPO)

### Publish as a native DLL

```powershell
dotnet publish -c Release -r win-x64
```

### Registering and Enabling an APO

Deploying an APO to Windows involves two distinct steps: **registering the COM class/metadata** so Windows knows the component exists, and **enabling it on a specific audio endpoint** so `audiodg.exe` loads it into the signal chain.

1. **Register the COM Server and APO Metadata:**  
   Run `regsvr32` from an elevated (Administrator) command prompt against your published `.dll`. This invokes `DllRegisterServer`, which writes the COM `InprocServer32` keys and the audio engine's APO metadata.

   ```powershell
   regsvr32 path\to\YourAPO.dll
   ```

   _(To unregister later, run `regsvr32 /u path\to\YourAPO.dll`. This removes the COM registration, APO metadata, and any matching endpoint assignments.)_

2. **Register and bind in one command:** Use `/i` to call `DllInstall` and write the requested `FxProperties` assignments. If you need to supply the export yourself, see the [manual COM exports example](#manual-com-exports). The sample DLL accepts the friendly name from its APO metadata.

   ```cmd
   regsvr32 /i:"bind={endpoint-guid}:sfx@Sample APO;bind={endpoint-guid}:efx@Sample APO" SampleAPO.dll
   ```

   Replace `{endpoint-guid}` with the GUID of a playback or recording endpoint. Each `bind=` selects an endpoint, a slot (`sfx`, `mfx`, or `efx`), and an APO from this DLL. Use its explicit factory entry name, metadata friendly name, or CLSID after `@`. Multiple APOs in one slot use a CompositeFX chain (Windows 10 version 1803 or later). Existing processing mode values are kept. Missing ones are initialized to the Windows default mode. Restart Windows Audio (`audiosrv`) so it reloads the effects.

   Use `bind={endpoint-guid}:all@MyApo` to bind the same APO to SFX, MFX, and EFX. You can combine `all` with individual slot assignments in the same command.

   For an already registered DLL, add `/n` to apply bindings only. Use `/u /n /i:"bind=..."` to remove just the listed bindings. Plain `/u` also removes the COM and APO registrations and cleans up matching endpoint references.

> **Warning:** Modifying audio endpoint registry keys directly is error-prone. Incorrect CLSIDs, mismatched processing modes, or unsupported format configurations can break audio playback/recording on the target device or cause `audiodg.exe` to fail. Always back up the endpoint's `FxProperties` key before testing on a live device.

See Microsoft's documentation for how Windows discovers, configures, and loads APOs. [Audio Processing Object Architecture](https://learn.microsoft.com/en-us/windows-hardware/drivers/audio/audio-processing-object-architecture) and [Implementing Audio Processing Objects](https://learn.microsoft.com/en-us/windows-hardware/drivers/audio/implementing-audio-processing-objects)

---

## Building from Source

Clone the repository, build the solution, and run the TUnit tests with Microsoft.Testing.Platform. Install the Native AOT prerequisites listed above to build the COM activation fixture.

```powershell
git clone https://github.com/Veritera/CSAudio.git
cd CSAudio

# Build the solution
dotnet build CSAudio.slnx -c Release -warnaserror:CS1591,MSB3270

# Run TUnit tests, including native COM activation
dotnet test --solution CSAudio.slnx -c Release --no-build
```

### Try the Sample APO

Publish the included `SampleAPO` as a native x64 DLL to test a complete working example (follow the steps in [Registering and Enabling an APO](#registering-and-enabling-an-apo) to load it onto an endpoint):

```powershell
dotnet publish Samples/SampleAPO/SampleAPO.csproj -c Release -r win-x64
```

### Native Integration Tests

The native test harness verifies DLL exports, COM aggregation, and synthetic buffer processing using a temporary per-user COM registration (no administrator rights or audio hardware required):

```powershell
.\tests\CSAudio.NativeActivation\run.ps1
```

_(Pass `-AggregationOnly` to skip COM registration checks.)_

---

## Technical Reference

### Native Exports & COM Contracts

| Entry Point / Method                        | Behavior                                                                                                          |
| :------------------------------------------ | :---------------------------------------------------------------------------------------------------------------- |
| `DllGetClassObject`                         | Returns a referenced class factory interface for a CLSID in the factory table.                                    |
| `IClassFactory.CreateInstance`              | Supports standard and aggregated activation (delegating identity and ref-counting to the outer `IUnknown`).       |
| `GetRegistrationProperties`                 | Transfers an independent allocation per call to the caller (must be freed via `CoTaskMemFree`).                   |
| `DllCanUnloadNow`                           | Returns `S_FALSE` to keep the native module loaded in memory.                                                     |
| `DllRegisterServer` / `DllUnregisterServer` | Registers or removes the COM class and APO metadata. Unregistration also cleans up matching endpoint assignments. |
| `DllInstall`                                | Adds or removes the endpoint assignments supplied with `/i`.                                                      |

The [AggregatedAPO](https://github.com/Veritera/CSAudio/blob/HEAD/src/CSAudio.SDK/APO/Activation/AggregatedAPO.cs) adapter exposes `IAudioProcessingObject`, `IAudioProcessingObjectRT`, `IAudioProcessingObjectConfiguration`, and system-effects interfaces up to `IAudioSystemEffects3`.

### Diagnostics

SDK diagnostics are disabled by default. To capture activation errors, format rejections, and negotiated configurations via the Windows debugger output (`OutputDebugString`):

- Set the environment variable `CSAUDIO_DIAGNOSTICS=1` for the host process (e.g., `audiodg.exe`), **or**
- Set `CSAudio.SDK.Diagnostics.Logger.Enabled = true` in code.

---

## Feedback & Contributing

Report bugs or suggest API improvements on GitHub. [CSAudio issues](https://github.com/Veritera/CSAudio/issues)
