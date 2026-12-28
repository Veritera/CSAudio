using System.Globalization;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using CSAudio.Common;
using CSAudio.Common.Identifiers;
using CSAudio.Native;
using Microsoft.Win32;

// ReSharper disable IdentifierTypo
// ReSharper disable InconsistentNaming
namespace CSAudio.NativeActivation;

/// <summary>
///     Loads a published APO DLL and drives the complete activation chain through its native
///     exports and COM vtables - the way <c>audiodg.exe</c> does, but with a synthetic audio
///     graph.
/// </summary>
/// <remarks>
///     The harness never references the APO assembly: everything goes through
///     <c>LoadLibrary</c>, <c>DllGetClassObject</c>, <c>IClassFactory</c> and the APO vtables.
///     That makes it a real test of the ABI, the vtable layout, the reference counting and the
///     HRESULTs.
/// </remarks>
internal static unsafe partial class Program
{
    private static readonly Guid IID_Unsupported = new(g: "DBC0A5C0-1111-2222-3333-444455556666");

    private const int S_OK = 0;
    private const int S_FALSE = 1;
    private const int E_NOINTERFACE = unchecked((int)0x80004002);
    private const int E_POINTER = unchecked((int)0x80004003);
    private const int E_INVALIDARG = unchecked((int)0x80070057);
    private const int CLASS_E_NOAGGREGATION = unchecked((int)0x80040110);
    private const int CLASS_E_CLASSNOTAVAILABLE = unchecked((int)0x80040111);
    private const int APOERR_ALREADY_INITIALIZED = unchecked((int)0x887D0001);
    private const int APOERR_ALREADY_UNLOCKED = unchecked((int)0x887D0006);
    private const int APOERR_INVALID_APO_CLSID = unchecked((int)0x887D0004);

    private static readonly Guid FixtureClassId = new(g: "AAF97ED7-2145-4F7C-82FD-714CA21BC281");
    private const uint ClsxInprocServer = 0x1;
    private const int RpcEChangedMode = unchecked((int)0x80010106);

    private static int _checks;
    private static int _failures;

    private static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        string? dllPath = args switch
        {
            ["--aggregation-only", var path] => path,
            [var path] when !path.StartsWith("--", StringComparison.Ordinal) => path,
            _ => null
        };

        if (dllPath is null)
        {
            Console.Error.WriteLine("Usage: CSAudio.NativeActivation [--aggregation-only] <native test APO DLL>");
            return 2;
        }

        if (!File.Exists(dllPath))
        {
            Console.Error.WriteLine($"Test APO DLL not found: {dllPath}");
            return 2;
        }

        dllPath = Path.GetFullPath(dllPath);

        if (args.Length == 2)
        {
            // Keep the NativeAOT module loaded until this isolated test process exits.
            nint module = NativeLibrary.Load(libraryPath: dllPath);
            delegate* unmanaged[Stdcall]<Guid*, Guid*, nint*, int> getFactory =
                (delegate* unmanaged[Stdcall]<Guid*, Guid*, nint*, int>)
                NativeLibrary.GetExport(handle: module, name: "DllGetClassObject");
            Guid clsid = FixtureClassId;
            Guid iid = InterfaceIDs.IClassFactory;
            nint factory = 0;
            CheckHR(description: "DllGetClassObject", actual: getFactory(&clsid, &iid, &factory), expected: S_OK);
            Check(description: "factory returned", condition: factory != 0);

            if (factory == 0)
            {
                return _failures == 0 ? 0 : 1;
            }

            CheckAggregationIdentity(factory: factory);
            Release(pointer: factory);
            return _failures == 0 ? 0 : 1;
        }

        RunSuite(dllPath: dllPath, classId: FixtureClassId);
        RunComActivationTests(dllPath: dllPath, classId: FixtureClassId);

        Console.WriteLine();
        Console.WriteLine(value: $"{_checks} checks, {_failures} failure(s).");
        return _failures == 0 ? 0 : 1;
    }

    private static void RunSuite(string dllPath, Guid classId)
    {
        Console.WriteLine();
        Console.WriteLine(value: $"=== {Path.GetFileName(path: dllPath)} (CLSID {classId}) ===");

        nint module = LoadLibrary(fileName: Path.GetFullPath(path: dllPath));

        if (module == nint.Zero)
        {
            Check(description: "LoadLibrary", condition: false, detail: $"error {Marshal.GetLastPInvokeError()}");
            return;
        }

        Check(description: "LoadLibrary", condition: true);

        // NativeAOT libraries stay loaded until process exit.
        nint getClassObjectAddress = GetProcAddress(module: module, procedureName: "DllGetClassObject");
        nint canUnloadNowAddress = GetProcAddress(module: module, procedureName: "DllCanUnloadNow");
        nint registerAddress = GetProcAddress(module: module, procedureName: "DllRegisterServer");
        nint unregisterAddress = GetProcAddress(module: module, procedureName: "DllUnregisterServer");
        nint installAddress = GetProcAddress(module: module, procedureName: "DllInstall");

        Check(description: "export DllGetClassObject", condition: getClassObjectAddress != nint.Zero);
        Check(description: "export DllCanUnloadNow", condition: canUnloadNowAddress != nint.Zero);
        Check(description: "export DllRegisterServer", condition: registerAddress != nint.Zero);
        Check(description: "export DllUnregisterServer", condition: unregisterAddress != nint.Zero);
        Check(description: "export DllInstall", condition: installAddress != nint.Zero);

        if (installAddress != nint.Zero)
        {
            delegate* unmanaged[Stdcall]<int, IntPtr, int> install =
                (delegate* unmanaged[Stdcall]<int, nint, int>)installAddress;
            CheckHR(description: "DllInstall without bindings", actual: install(1, nint.Zero), expected: S_OK);
            const string invalidBindings =
                "bind={11111111-2222-3333-4444-555555555555}:sfx@{AAF97ED7-2145-4F7C-82FD-714CA21BC281};invalid";
            fixed (char* command = invalidBindings)
            {
                CheckHR(description: "DllInstall validates all bindings before accessing HKLM",
                    actual: install(1, (nint)command), expected: E_INVALIDARG);
            }

            Guid missingEndpoint = Guid.NewGuid();
            string validBindings = $"bind={missingEndpoint:B}:SFX@{classId:B};" +
                                   $"bind={missingEndpoint:B}:mfx@CSAudio Native Activation Test APO;" +
                                   $"bind={missingEndpoint:B}:efx@{classId:B};" +
                                   $"bind={missingEndpoint:B}:all@{classId:B}";
            fixed (char* command = validBindings)
            {
                CheckHR(description: "DllInstall reports a missing endpoint for valid bindings",
                    actual: install(1, (nint)command), expected: unchecked((int)0x80070002));
                CheckHR(description: "DllInstall unbind tolerates a removed endpoint",
                    actual: install(0, (nint)command), expected: S_OK);
            }
        }

        if (getClassObjectAddress == nint.Zero || canUnloadNowAddress == nint.Zero)
        {
            return;
        }

        delegate* unmanaged[Stdcall]<Guid*, Guid*, nint*, int> dllGetClassObject =
            (delegate* unmanaged[Stdcall]<Guid*, Guid*, nint*, int>)getClassObjectAddress;
        delegate* unmanaged[Stdcall]<int> dllCanUnloadNow = (delegate* unmanaged[Stdcall]<int>)canUnloadNowAddress;

        RunComTests(dllGetClassObject: dllGetClassObject, dllCanUnloadNow: dllCanUnloadNow, classId: classId);
    }

    private static void RunComTests(
        delegate* unmanaged[Stdcall]<Guid*, Guid*, nint*, int> dllGetClassObject,
        delegate* unmanaged[Stdcall]<int> dllCanUnloadNow,
        Guid classId)
    {
        // ---- DllGetClassObject -------------------------------------------------------

        Guid requestedClassId = classId;
        Guid requestedInterfaceId = InterfaceIDs.IClassFactory;
        nint factory = nint.Zero;

        CheckHR(description: "DllGetClassObject(valid CLSID, InterfaceIds.IClassFactory)",
            actual: dllGetClassObject(&requestedClassId, &requestedInterfaceId, &factory), expected: S_OK);
        Check(description: "class factory pointer is not null", condition: factory != nint.Zero);

        Guid unknownClassId = new(g: "00000000-1111-2222-3333-444444444444");
        nint ignored = nint.Zero;
        CheckHR(description: "DllGetClassObject(unknown CLSID)",
            actual: dllGetClassObject(&unknownClassId, &requestedInterfaceId, &ignored),
            expected: CLASS_E_CLASSNOTAVAILABLE);
        Check(description: "unknown CLSID yields no pointer", condition: ignored == nint.Zero);

        Guid processingObjectId = InterfaceIDs.IAudioProcessingObject;
        CheckHR(description: "DllGetClassObject(valid CLSID, InterfaceIds.IAudioProcessingObject)",
            actual: dllGetClassObject(&requestedClassId, &processingObjectId, &ignored), expected: E_NOINTERFACE);

        CheckHR(description: "DllGetClassObject(null CLSID)",
            actual: dllGetClassObject(null, &requestedInterfaceId, &ignored), expected: E_POINTER);

        if (factory == nint.Zero)
        {
            return;
        }

        try
        {
            delegate* unmanaged[Stdcall]<nint, int, int> lockServer =
                (delegate* unmanaged[Stdcall]<nint, int, int>)(*(nint**)factory)[4];
            CheckHR(description: "IClassFactory::LockServer(TRUE)", actual: lockServer(factory, 1), expected: S_OK);
            CheckHR(description: "DllCanUnloadNow while locked", actual: dllCanUnloadNow(), expected: S_FALSE);
            CheckHR(description: "IClassFactory::LockServer(FALSE)", actual: lockServer(factory, 0), expected: S_OK);

            delegate* unmanaged[Stdcall]<nint, nint, Guid*, nint*, int> createInstance =
                (delegate* unmanaged[Stdcall]<nint, nint, Guid*, nint*, int>)(*(nint**)factory)[3];

            CheckAggregationIdentity(factory: factory);
            Guid iid = IID_Unsupported;
            nint unsupported = nint.Zero;
            CheckHR(description: "CreateInstance with unsupported IID",
                actual: createInstance(factory, nint.Zero, &iid, &unsupported), expected: E_NOINTERFACE);

            iid = InterfaceIDs.IAudioProcessingObject;
            nint apo = nint.Zero;
            CheckHR(description: "CreateInstance(InterfaceIds.IAudioProcessingObject)",
                actual: createInstance(factory, nint.Zero, &iid, &apo), expected: S_OK);
            Check(description: "APO pointer is not null", condition: apo != nint.Zero);

            CheckHR(description: "DllCanUnloadNow while an instance is alive", actual: dllCanUnloadNow(),
                expected: S_FALSE);

            if (apo == nint.Zero)
            {
                return;
            }

            try
            {
                RunAPOTests(apo: apo, classId: classId);
            }
            finally
            {
                Release(pointer: apo);
            }
        }
        finally
        {
            Release(pointer: factory);
        }
    }

    /// <summary>
    ///     Activates the published DLL through real COM, the way <c>audiodg.exe</c> does it.
    /// </summary>
    /// <remarks>
    ///     <c>CSystemEffectWrapper::Init</c> calls
    ///     <c>CoCreateInstance(clsid, pUnkOuter, CLSCTX_INPROC_SERVER, InterfaceIds.IUnknown, &amp;inner)</c>.
    ///     If that call does not reach the factory, the wrapper keeps a NULL inner pointer and the
    ///     audio engine crashes later in <c>QIInternal</c>. The class is registered per user here so
    ///     the test needs no administrator rights, and the keys are removed again afterwards.
    /// </remarks>
    private static void RunComActivationTests(string dllPath, Guid classId)
    {
        Console.WriteLine();
        Console.WriteLine(value: "=== COM activation via CoCreateInstance ===");

        string keyPath = $@"Software\Classes\CLSID\{{{classId:D}}}";
        using (RegistryKey? existingRegistration = Registry.CurrentUser.OpenSubKey(name: keyPath))
        {
            if (existingRegistration is not null)
            {
                Check(description: "fixture CLSID is available for temporary registration", condition: false,
                    detail: $@"HKCU\{keyPath} already exists.");
                return;
            }
        }

        bool initializedCom = false;
        try
        {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(subkey: keyPath + @"\InprocServer32"))
            {
                key.SetValue(name: null, value: dllPath);
                key.SetValue(name: "ThreadingModel", value: "Both");
            }

            int comHr = CoInitializeEx(reserved: nint.Zero, coInit: 0x2 /* COINIT_APARTMENTTHREADED */);

            initializedCom = comHr is S_OK or S_FALSE;
            // RPC_E_CHANGED_MODE means the runtime already initialised COM differently, which is
            // fine - CoCreateInstance works either way.
            Check(description: "CoInitializeEx", condition: comHr is S_OK or S_FALSE or RpcEChangedMode,
                detail: $"0x{comHr:X8}");

            // Plain activation for IUnknown.
            CheckHR(description: "CoCreateInstance(IUnknown)",
                actual: CoCreateInstance(classId: in classId, outerUnknown: nint.Zero, classContext: ClsxInprocServer,
                    interfaceId: InterfaceIDs.IUnknown, instance: out nint unknown), expected: S_OK);
            Check(description: "CoCreateInstance(IUnknown) returns a pointer", condition: unknown != nint.Zero);

            // Plain activation for the APO interface - this is the path that works in audiodg.
            CheckHR(description: "CoCreateInstance(IAudioProcessingObject)",
                actual: CoCreateInstance(classId: in classId, outerUnknown: nint.Zero, classContext: ClsxInprocServer,
                    interfaceId: InterfaceIDs.IAudioProcessingObject, instance: out nint apo),
                expected: S_OK);
            Check(description: "CoCreateInstance(IAudioProcessingObject) returns a pointer",
                condition: apo != nint.Zero);

            if (apo != nint.Zero)
            {
                CheckHR(description: "QI IAudioProcessingObjectConfiguration on the activated pointer",
                    actual: QueryInterface(pointer: apo, iid: InterfaceIDs.IAudioProcessingObjectConfiguration,
                        result: out nint configuration), expected: S_OK);

                if (configuration != nint.Zero)
                {
                    Release(pointer: configuration);
                }

                // The wrapper uses the non-aggregated object as outer unknown for its own inner
                // creation, so this pointer doubling as outer is the closest reproduction.
                CheckHR(description: "CoCreateInstance(aggregated, IUnknown)",
                    actual: CoCreateInstance(classId: in classId, outerUnknown: apo, classContext: ClsxInprocServer,
                        interfaceId: InterfaceIDs.IUnknown, instance: out nint aggregated), expected: S_OK);
                Check(description: "aggregated activation returns a pointer", condition: aggregated != nint.Zero);

                if (aggregated != nint.Zero)
                {
                    CheckHR(description: "QI IAudioProcessingObject on the aggregated pointer",
                        actual: QueryInterface(pointer: aggregated, iid: InterfaceIDs.IAudioProcessingObject,
                            result: out nint innerApo), expected: S_OK);

                    if (innerApo != nint.Zero)
                    {
                        Release(pointer: innerApo);
                    }

                    Release(pointer: aggregated);
                }

                Release(pointer: apo);
            }

            if (unknown != nint.Zero)
            {
                Release(pointer: unknown);
            }
        }
        finally
        {
            if (initializedCom)
            {
                CoUninitialize();
            }

            Registry.CurrentUser.DeleteSubKeyTree(subkey: keyPath, throwOnMissingSubKey: false);
        }
    }

    private static void RunAPOTests(nint apo, Guid classId)
    {
        // ---- QueryInterface ----------------------------------------------------------

        foreach ((string name, Guid iid) in new[]
                 {
                     ("IUnknown", InterfaceIDs.IUnknown),
                     ("IAudioProcessingObject", InterfaceIDs.IAudioProcessingObject),
                     ("IAudioProcessingObjectRT", InterfaceIDs.IAudioProcessingObjectRT),
                     ("IAudioProcessingObjectConfiguration", InterfaceIDs.IAudioProcessingObjectConfiguration),
                     ("IAudioSystemEffects", InterfaceIDs.IAudioSystemEffects),
                     ("IAudioSystemEffects2", InterfaceIDs.IAudioSystemEffects2)
                 })
        {
            int result = QueryInterface(pointer: apo, iid: iid, result: out nint pointer);
            CheckHR(description: $"QI {name}", actual: result, expected: S_OK);

            if (pointer == nint.Zero)
            {
                continue;
            }

            int again = QueryInterface(pointer: apo, iid: iid, result: out nint second);
            Check(description: $"QI {name} is stable", condition: again == S_OK && second == pointer);

            if (second != nint.Zero)
            {
                Release(pointer: second);
            }

            Release(pointer: pointer);
        }

        int unsupportedHr = QueryInterface(pointer: apo, iid: IID_Unsupported, result: out nint none);
        CheckHR(description: "QI unsupported IID", actual: unsupportedHr, expected: E_NOINTERFACE);
        Check(description: "unsupported QI yields no pointer", condition: none == nint.Zero);

        if (QueryInterface(pointer: apo, iid: InterfaceIDs.IAudioProcessingObjectRT, result: out nint apoRt) != S_OK ||
            apoRt == nint.Zero)
        {
            Check(description: "QI IAudioProcessingObjectRT", condition: false);
            return;
        }

        if (QueryInterface(pointer: apo, iid: InterfaceIDs.IAudioProcessingObjectConfiguration,
                result: out nint apoConfiguration) != S_OK ||
            apoConfiguration == nint.Zero)
        {
            Check(description: "QI IAudioProcessingObjectConfiguration", condition: false);
            Release(pointer: apoRt);
            return;
        }

        try
        {
            RunAPOContractTests(apo: apo, apoRt: apoRt, apoConfiguration: apoConfiguration, classId: classId);
        }
        finally
        {
            Release(pointer: apoConfiguration);
            Release(pointer: apoRt);
        }
    }

    private static void RunAPOContractTests(
        nint apo,
        nint apoRt,
        nint apoConfiguration,
        Guid classId)
    {
        delegate* unmanaged[Stdcall]<nint, int> reset = (delegate* unmanaged[Stdcall]<nint, int>)(*(nint**)apo)[3];
        delegate* unmanaged[Stdcall]<nint, long*, int> getLatency =
            (delegate* unmanaged[Stdcall]<nint, long*, int>)(*(nint**)apo)[4];
        delegate* unmanaged[Stdcall]<nint, APORegistrationProperties**, int> getRegistrationProperties =
            (delegate* unmanaged[Stdcall]<nint, APORegistrationProperties**, int>)(*(nint**)apo)[5];
        delegate* unmanaged[Stdcall]<nint, uint, byte*, int> initialize =
            (delegate* unmanaged[Stdcall]<nint, uint, byte*, int>)(*(nint**)apo)[6];
        delegate* unmanaged[Stdcall]<nint, nint, nint, nint*, int> isInputFormatSupported =
            (delegate* unmanaged[Stdcall]<nint, nint, nint, nint*, int>)(*(nint**)apo)[7];
        delegate* unmanaged[Stdcall]<nint, nint, nint, nint*, int> isOutputFormatSupported =
            (delegate* unmanaged[Stdcall]<nint, nint, nint, nint*, int>)(*(nint**)apo)[8];
        delegate* unmanaged[Stdcall]<nint, uint*, int> getInputChannelCount =
            (delegate* unmanaged[Stdcall]<nint, uint*, int>)(*(nint**)apo)[9];

        delegate* unmanaged[Stdcall]<nint, uint, APOConnectionDescriptor**, uint, APOConnectionDescriptor**, int>
            lockForProcess =
                (delegate* unmanaged[Stdcall]<nint, uint, APOConnectionDescriptor**, uint, APOConnectionDescriptor**,
                    int>)(
                    *(nint**)apoConfiguration)[3];
        delegate* unmanaged[Stdcall]<nint, int> unlockForProcess =
            (delegate* unmanaged[Stdcall]<nint, int>)(*(nint**)apoConfiguration)[4];

        delegate* unmanaged[Stdcall]<nint, uint, APOConnectionProperty**, uint, APOConnectionProperty**, void>
            apoProcess =
                (delegate* unmanaged[Stdcall]<nint, uint, APOConnectionProperty**, uint, APOConnectionProperty**, void>)
                (
                    *(nint**)apoRt)[3];
        delegate* unmanaged[Stdcall]<nint, uint, uint> calcInputFrames =
            (delegate* unmanaged[Stdcall]<nint, uint, uint>)(*(nint**)apoRt)[4];
        delegate* unmanaged[Stdcall]<nint, uint, uint> calcOutputFrames =
            (delegate* unmanaged[Stdcall]<nint, uint, uint>)(*(nint**)apoRt)[5];

        long latency = -1;
        CheckHR(description: "GetLatency", actual: getLatency(apo, &latency), expected: S_OK);
        Check(description: "GetLatency is not negative", condition: latency >= 0, detail: latency.ToString());

        // ---- GetRegistrationProperties ----------------------------------------------

        APORegistrationProperties* properties = null;
        CheckHR(description: "GetRegistrationProperties", actual: getRegistrationProperties(apo, &properties),
            expected: S_OK);

        if (properties != null)
        {
            Check(description: "registration CLSID matches", condition: properties->ClassId == classId,
                detail: properties->ClassId.ToString());
            // One interface, exactly like CRegAPOProperties<1> in the WDK reference APOs.
            Check(description: "registration lists exactly one interface",
                condition: properties->APOInterfaceCount == 1,
                detail: properties->APOInterfaceCount.ToString());
            Check(description: "registration major version", condition: properties->MajorVersion >= 1);
            Check(description: "registration MaxInputConnections",
                condition: properties->MaxInputConnections == 1u,
                detail: properties->MaxInputConnections.ToString());
            Check(description: "registration MinOutputConnections", condition: properties->MinOutputConnections == 1);
            Check(description: "registration flags are APO_FLAG_DEFAULT",
                condition: properties->Flags == APOFlag.Default,
                detail: properties->Flags.ToString());

            int nameLength = Length(buffer: properties->FriendlyName, capacity: 256);
            string friendlyName = new(value: (char*)properties->FriendlyName, startIndex: 0, length: nameLength);
            Check(description: "registration friendly name", condition: nameLength > 0, detail: friendlyName);

            Guid* ids = (Guid*)((byte*)properties + sizeof(APORegistrationProperties) - sizeof(Guid));
            bool containsProcessingObject = false;

            for (int i = 0; i < properties->APOInterfaceCount; i++)
            {
                containsProcessingObject |= ids[i] == InterfaceIDs.IAudioProcessingObject;
            }

            Check(description: "registration lists IAudioProcessingObject", condition: containsProcessingObject);
            Marshal.FreeCoTaskMem(ptr: (nint)properties);
        }

        // ---- Initialize --------------------------------------------------------------

        APOInitSystemEffects2 init = default;
        init.APOInit.Size = (uint)sizeof(APOInitSystemEffects2);
        init.APOInit.ClassId = classId;

        CheckHR(description: "Initialize(NULL data)", actual: initialize(apo, 0, null), expected: E_POINTER);

        byte shortBlock = 0;
        CheckHR(description: "Initialize(too small)", actual: initialize(apo, 1, &shortBlock), expected: E_INVALIDARG);

        APOInitSystemEffects2 wrongClassId = init;
        wrongClassId.APOInit.ClassId = new Guid(g: "99999999-8888-7777-6666-555555555555");
        CheckHR(description: "Initialize(wrong CLSID)",
            actual: initialize(apo, (uint)sizeof(APOInitSystemEffects2), (byte*)&wrongClassId),
            expected: APOERR_INVALID_APO_CLSID);

        CheckHR(description: "Initialize", actual: initialize(apo, (uint)sizeof(APOInitSystemEffects2), (byte*)&init),
            expected: S_OK);
        CheckHR(description: "Initialize twice",
            actual: initialize(apo, (uint)sizeof(APOInitSystemEffects2), (byte*)&init),
            expected: APOERR_ALREADY_INITIALIZED);

        // ---- Format negotiation ------------------------------------------------------

        TestAudioMediaType mediaType = new(channels: 2, sampleRate: 48000, bitsPerSample: 32);
        nint mediaTypePointer = (nint)ComInterfaceMarshaller<IAudioMediaType>.ConvertToUnmanaged(managed: mediaType);

        try
        {
            nint supported = nint.Zero;
            CheckHR(description: "IsInputFormatSupported",
                actual: isInputFormatSupported(apo, nint.Zero, mediaTypePointer, &supported),
                expected: S_OK);
            Check(description: "IsInputFormatSupported returns a format", condition: supported != nint.Zero);
            Release(pointer: supported);

            supported = nint.Zero;
            CheckHR(description: "IsOutputFormatSupported",
                actual: isOutputFormatSupported(apo, mediaTypePointer, mediaTypePointer, &supported), expected: S_OK);
            Check(description: "IsOutputFormatSupported returns a format", condition: supported != nint.Zero);
            Release(pointer: supported);
        }
        finally
        {
            Release(pointer: mediaTypePointer);
            mediaType.Dispose();
        }

        // ---- LockForProcess / APOProcess ---------------------------------------------

        const uint frameCount = 100;
        const uint maxFrameCount = 512;
        const int channels = 2;

        float* inputBuffer = (float*)NativeMemory.Alloc(byteCount: maxFrameCount * channels * sizeof(float));
        float* outputBuffer = (float*)NativeMemory.Alloc(byteCount: maxFrameCount * channels * sizeof(float));

        try
        {
            for (int i = 0; i < maxFrameCount * channels; i++)
            {
                inputBuffer[i] = 0.5f;
                outputBuffer[i] = float.NaN;
            }

            nint formatPointer = (nint)ComInterfaceMarshaller<IAudioMediaType>.ConvertToUnmanaged(
                managed: new TestAudioMediaType(channels: 2, sampleRate: 48000, bitsPerSample: 32));

            try
            {
                APOConnectionDescriptor input = new()
                {
                    Type = AudioConnectionBufferType.External,
                    Buffer = (nuint)inputBuffer,
                    MaxFrameCount = maxFrameCount,
                    Format = formatPointer,
                    Signature = APOConnectionSignature.Descriptor
                };

                APOConnectionDescriptor output = new()
                {
                    Type = AudioConnectionBufferType.External,
                    Buffer = (nuint)outputBuffer,
                    MaxFrameCount = maxFrameCount,
                    Format = formatPointer,
                    Signature = APOConnectionSignature.Descriptor
                };

                APOConnectionDescriptor* inputPointer = &input;
                APOConnectionDescriptor* outputPointer = &output;

                CheckHR(description: "LockForProcess", actual: lockForProcess(apo, 1, &inputPointer, 1, &outputPointer),
                    expected: S_OK);

                uint channelCount = 0;
                CheckHR(description: "GetInputChannelCount", actual: getInputChannelCount(apo, &channelCount),
                    expected: S_OK);
                Check(description: "GetInputChannelCount == 2", condition: channelCount == channels,
                    detail: channelCount.ToString());

                Check(description: "CalcInputFrames", condition: calcInputFrames(apo, frameCount) == frameCount);
                Check(description: "CalcOutputFrames", condition: calcOutputFrames(apo, frameCount) == frameCount);

                APOConnectionProperty inputProperty = new()
                {
                    Buffer = (nuint)inputBuffer,
                    ValidFrameCount = frameCount,
                    BufferFlags = APOBufferFlags.Valid,
                    Signature = APOConnectionSignature.Property
                };

                APOConnectionProperty outputProperty = new()
                {
                    Buffer = (nuint)outputBuffer,
                    ValidFrameCount = 0,
                    BufferFlags = APOBufferFlags.Invalid,
                    Signature = APOConnectionSignature.Property
                };

                APOConnectionProperty* inputPropertyPointer = &inputProperty;
                APOConnectionProperty* outputPropertyPointer = &outputProperty;

                apoProcess(apo, 1, &inputPropertyPointer, 1, &outputPropertyPointer);

                Check(description: "APOProcess sets ValidFrameCount",
                    condition: outputProperty.ValidFrameCount == frameCount,
                    detail: outputProperty.ValidFrameCount.ToString());
                Check(description: "APOProcess sets BUFFER_VALID",
                    condition: outputProperty.BufferFlags == APOBufferFlags.Valid,
                    detail: outputProperty.BufferFlags.ToString());

                const float expectedSample = 0.25f;
                bool gainApplied = true;

                for (int i = 0; gainApplied && i < frameCount * channels; i++)
                {
                    gainApplied = Math.Abs(outputBuffer[i] - expectedSample) < 0.0001;
                }

                Check(description: "APOProcess scales each sample from 0.5 to 0.25",
                    condition: gainApplied,
                    detail: outputBuffer[0].ToString(format: "F4", provider: CultureInfo.InvariantCulture));

                // Silent input must not produce audio.
                inputProperty.BufferFlags = APOBufferFlags.Silent;
                outputProperty.BufferFlags = APOBufferFlags.Invalid;
                outputProperty.ValidFrameCount = 0;

                apoProcess(apo, 1, &inputPropertyPointer, 1, &outputPropertyPointer);

                Check(description: "silent input produces a silent output",
                    condition: outputProperty.BufferFlags == APOBufferFlags.Silent,
                    detail: outputProperty.BufferFlags.ToString());

                CheckHR(description: "Reset", actual: reset(apo), expected: S_OK);
                CheckHR(description: "UnlockForProcess", actual: unlockForProcess(apo), expected: S_OK);
                CheckHR(description: "UnlockForProcess twice", actual: unlockForProcess(apo),
                    expected: APOERR_ALREADY_UNLOCKED);
            }
            finally
            {
                Release(pointer: formatPointer);
            }
        }
        finally
        {
            NativeMemory.Free(ptr: inputBuffer);
            NativeMemory.Free(ptr: outputBuffer);
        }

        // ---- IAudioSystemEffects2 ----------------------------------------------------

        int effectsHr = QueryInterface(pointer: apo, iid: InterfaceIDs.IAudioSystemEffects2, result: out nint effects);

        if (effectsHr != S_OK || effects == nint.Zero)
        {
            Check(description: "QI IAudioSystemEffects2 for GetEffectsList", condition: false,
                detail: $"0x{effectsHr:X8}");
            return;
        }

        try
        {
            delegate* unmanaged[Stdcall]<nint, Guid**, uint*, nint, int> getEffectsList =
                (delegate* unmanaged[Stdcall]<nint, Guid**, uint*, nint, int>)(*(nint**)effects)[3];

            Guid* effectIds = null;
            uint effectCount = 99;
            CheckHR(description: "GetEffectsList", actual: getEffectsList(effects, &effectIds, &effectCount, nint.Zero),
                expected: S_OK);
            Check(description: "GetEffectsList reports no effects", condition: effectCount == 0 && effectIds == null);
        }
        finally
        {
            Release(pointer: effects);
        }

        // IAudioSystemEffects3 / IAudioProcessingObjectNotifications / IAudioDeviceModulesClient
        // are deliberately not offered: they exist in CSAudio.Native but the Win11 system-effect
        // wrapper path (CSystemEffectWrapper::Init + CoRegisterDeviceCatalog) is not supported.
        // Reference parity: DelayAPO exposes exactly the four interfaces checked above.
        CheckHR(description: "QI IAudioSystemEffects3",
            actual: QueryInterface(pointer: apo, iid: InterfaceIDs.IAudioSystemEffects3, result: out _),
            expected: E_NOINTERFACE);
        CheckHR(description: "QI IAudioProcessingObjectNotifications",
            actual: QueryInterface(pointer: apo, iid: InterfaceIDs.IAudioProcessingObjectNotifications, result: out _),
            expected: E_NOINTERFACE);
        CheckHR(description: "QI IAudioDeviceModulesClient",
            actual: QueryInterface(pointer: apo, iid: InterfaceIDs.IAudioDeviceModulesClient,
                result: out nint modulesClient), expected: E_NOINTERFACE);

        if (modulesClient != nint.Zero)
        {
            Release(pointer: modulesClient);
        }
    }

    private static int Length(ushort* buffer, int capacity)
    {
        for (int i = 0; i < capacity; i++)
        {
            if (buffer[i] == 0)
            {
                return i;
            }
        }

        return capacity;
    }

    private struct TestOuter
    {
        public nint* Vtable;
        public uint References;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvStdcall)])]
    private static int QueryOuter(TestOuter* outer, Guid* iid, nint* result)
    {
        *result = 0;

        if (*iid != InterfaceIDs.IUnknown)
        {
            return E_NOINTERFACE;
        }

        outer->References++;
        *result = (nint)outer;
        return S_OK;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvStdcall)])]
    private static uint AddOuterRef(TestOuter* outer) => ++outer->References;

    [UnmanagedCallersOnly(CallConvs = [typeof(System.Runtime.CompilerServices.CallConvStdcall)])]
    private static uint ReleaseOuter(TestOuter* outer) => --outer->References;

    private static void CheckAggregationIdentity(nint factory)
    {
        nint* table = stackalloc nint[]
        {
            (nint)(delegate* unmanaged[Stdcall]<TestOuter*, Guid*, nint*, int>)&QueryOuter,
            (nint)(delegate* unmanaged[Stdcall]<TestOuter*, uint>)&AddOuterRef,
            (nint)(delegate* unmanaged[Stdcall]<TestOuter*, uint>)&ReleaseOuter
        };
        TestOuter outer = new() { Vtable = table, References = 1 };
        delegate* unmanaged[Stdcall]<nint, nint, Guid*, nint*, int> create =
            (delegate* unmanaged[Stdcall]<nint, nint, Guid*, nint*, int>)(*(nint**)factory)[3];
        Guid iid = InterfaceIDs.IAudioProcessingObject;
        nint inner = 0;
        CheckHR(description: "aggregated creation requires InterfaceIds.IUnknown",
            actual: create(factory, (nint)(&outer), &iid, &inner),
            expected: E_NOINTERFACE);
        Check(description: "rejected creation clears output", condition: inner == 0);
        Release(pointer: inner);
        inner = 0;
        iid = InterfaceIDs.IUnknown;
        CheckHR(description: "CreateInstance(outer, InterfaceIds.IUnknown)",
            actual: create(factory, (nint)(&outer), &iid, &inner), expected: S_OK);
        Check(description: "non-delegating inner returned", condition: inner != 0 && inner != (nint)(&outer));

        if (inner == 0)
        {
            return;
        }

        try
        {
            CheckSecondActivation(factory: factory, first: inner);
            CheckHR(description: "inner QI for IUnknown",
                actual: QueryInterface(pointer: inner, iid: iid, result: out nint identity), expected: S_OK);
            Check(description: "inner retains private identity", condition: identity == inner && outer.References == 1);
            Release(pointer: identity);
            CheckHR(description: "inner rejects unknown IID",
                actual: QueryInterface(pointer: inner, iid: IID_Unsupported, result: out nint unsupported),
                expected: E_NOINTERFACE);
            Check(description: "unsupported result cleared", condition: unsupported == 0);
            Release(pointer: unsupported);

            foreach (Guid interfaceId in new[]
                     {
                         InterfaceIDs.IAudioProcessingObject, InterfaceIDs.IAudioProcessingObjectRT,
                         InterfaceIDs.IAudioProcessingObjectConfiguration, InterfaceIDs.IAudioSystemEffects,
                         InterfaceIDs.IAudioSystemEffects2
                     })
            {
                CheckHR(description: $"inner QI for {interfaceId}",
                    actual: QueryInterface(pointer: inner, iid: interfaceId, result: out nint view), expected: S_OK);
                Check(description: "view returned with counted outer reference",
                    condition: view != 0 && outer.References == 2);

                if (view == 0)
                {
                    continue;
                }

                Marshal.AddRef(pUnk: view);
                Check(description: "view AddRef reaches outer", condition: outer.References == 3);
                Release(pointer: view);
                CheckHR(description: "view QI for IUnknown",
                    actual: QueryInterface(pointer: view, iid: iid, result: out identity), expected: S_OK);
                Check(description: "view delegates identity and AddRef",
                    condition: identity == (nint)(&outer) && outer.References == 3);
                Release(pointer: identity);

                if (interfaceId == InterfaceIDs.IAudioProcessingObject)
                {
                    delegate* unmanaged[Stdcall]<nint, APORegistrationProperties**, int> getProperties =
                        (delegate* unmanaged[Stdcall]<nint, APORegistrationProperties**, int>)(*(nint**)view)[5];
                    APORegistrationProperties* first = null;
                    APORegistrationProperties* second = null;
                    CheckHR(description: "first registration properties", actual: getProperties(view, &first),
                        expected: S_OK);
                    CheckHR(description: "second registration properties", actual: getProperties(view, &second),
                        expected: S_OK);
                    Check(description: "registration results independently owned",
                        condition: first != null && second != null && first != second);

                    if (first != second)
                    {
                        Marshal.FreeCoTaskMem(ptr: (nint)first);
                    }

                    Check(description: "second result valid after releasing first",
                        condition: second != null && second->APOInterfaceCount == 1);
                    Marshal.FreeCoTaskMem(ptr: (nint)second);
                }

                if (interfaceId == InterfaceIDs.IAudioProcessingObjectRT)
                {
                    delegate* unmanaged[Stdcall]<nint, uint, uint> calc =
                        (delegate* unmanaged[Stdcall]<nint, uint, uint>)(*(nint**)view)[4];
                    Check(description: "CalcInputFrames forwards to the test APO", condition: calc(view, 137) == 137);
                }

                Release(pointer: view);
                Check(description: "view Release reaches outer", condition: outer.References == 1);
            }
        }
        finally
        {
            Release(pointer: inner);
        }

        Check(description: "destroying inner leaves outer reference intact", condition: outer.References == 1);
    }

    private static void CheckSecondActivation(nint factory, nint first)
    {
        using MemoryMappedFile mapping = MemoryMappedFile.CreateNew(mapName: null, capacity: sizeof(Guid));
        using (MemoryMappedViewAccessor writer = mapping.CreateViewAccessor())
        {
            Guid iid = InterfaceIDs.IUnknown;
            writer.Write(position: 0, structure: ref iid);
        }

        using MemoryMappedViewAccessor
            reader = mapping.CreateViewAccessor(offset: 0, size: sizeof(Guid), access: MemoryMappedFileAccess.Read);
        byte* bytes = null;
        reader.SafeMemoryMappedViewHandle.AcquirePointer(pointer: ref bytes);
        nint second = 0;

        try
        {
            delegate* unmanaged[Stdcall]<nint, nint, Guid*, nint*, int> create =
                (delegate* unmanaged[Stdcall]<nint, nint, Guid*, nint*, int>)(*(nint**)factory)[3];
            // A separate controlling unknown for the second aggregate.
            CheckHR(description: "second activation with read-only REFIID",
                actual: create(factory, factory, (Guid*)bytes, &second), expected: S_OK);
            Check(description: "two distinct live inners", condition: second != 0 && first != second);

            if (second == 0)
            {
                return;
            }

            CheckHR(description: "second inner exposes APO",
                actual: QueryInterface(pointer: second, iid: InterfaceIDs.IAudioProcessingObject, result: out nint apo),
                expected: S_OK);
            Release(pointer: apo);
        }
        finally
        {
            Release(pointer: second);
            reader.SafeMemoryMappedViewHandle.ReleasePointer();
        }
    }

    private static int QueryInterface(nint pointer, Guid iid, out nint result)
    {
        Guid requested = iid;
        nint local = nint.Zero;
        int hr = ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)(*(nint**)pointer)[0])(pointer, &requested,
            &local);
        result = local;
        return hr;
    }

    private static void Release(nint pointer)
    {
        if (pointer != nint.Zero)
        {
            ((delegate* unmanaged[Stdcall]<nint, uint>)(*(nint**)pointer)[2])(pointer);
        }
    }

    private static void Check(string description, bool condition, string? detail = null)
    {
        _checks++;

        if (condition)
        {
            Console.WriteLine(value: $"  ok    {description}");
            return;
        }

        _failures++;
        Console.WriteLine(value: $"  FAIL  {description}{(detail is null ? string.Empty : $" -> {detail}")}");
    }

    private static void CheckHR(string description, int actual, int expected)
    {
        Check(description: $"{description} == 0x{expected:X8}", condition: actual == expected,
            detail: $"0x{actual:X8}");
    }

    [LibraryImport(libraryName: "kernel32.dll", EntryPoint = "LoadLibraryW", SetLastError = true,
        StringMarshalling = StringMarshalling.Utf16)]
    private static partial nint LoadLibrary(string fileName);

    [LibraryImport(libraryName: "kernel32.dll", EntryPoint = "GetProcAddress", SetLastError = true,
        StringMarshalling = StringMarshalling.Utf8)]
    private static partial nint GetProcAddress(nint module, string procedureName);

    [LibraryImport("ole32.dll")]
    private static partial void CoUninitialize();

    [LibraryImport(libraryName: "ole32.dll")]
    private static partial int CoInitializeEx(nint reserved, uint coInit);

    [LibraryImport(libraryName: "ole32.dll")]
    private static partial int CoCreateInstance(
        in Guid classId,
        nint outerUnknown,
        uint classContext,
        in Guid interfaceId,
        out nint instance);
}