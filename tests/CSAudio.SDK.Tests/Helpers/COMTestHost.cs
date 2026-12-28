using CSAudio.Common.Identifiers;
using CSAudio.SDK.APO;
using CSAudio.SDK.APO.Activation;

// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo
namespace CSAudio.SDK.Tests.Helpers;

/// <summary>
///     Drives <see cref="APOHost" /> and the generated COM callable wrappers through their raw
///     vtables, i.e. the same way the audio engine talks to an APO DLL.
/// </summary>
public static unsafe class COMTestHost
{
    public const int S_OK = 0;
    public const int S_FALSE = 1;
    public const int E_NOINTERFACE = unchecked((int)0x80004002);
    public const int E_POINTER = unchecked((int)0x80004003);
    public const int E_INVALIDARG = unchecked((int)0x80070057);
    public const int E_FAIL = unchecked((int)0x80004005);
    public const int E_UNEXPECTED = unchecked((int)0x8000FFFF);
    public const int CLASS_E_NOAGGREGATION = unchecked((int)0x80040110);
    public const int CLASS_E_CLASSNOTAVAILABLE = unchecked((int)0x80040111);

    public const int APOERR_ALREADY_INITIALIZED = unchecked((int)0x887D0001);
    public const int APOERR_ALREADY_UNLOCKED = unchecked((int)0x887D0006);
    public const int APOERR_FORMAT_NOT_SUPPORTED = unchecked((int)0x887D0003);
    public const int APOERR_INVALID_APO_CLSID = unchecked((int)0x887D0004);
    public const int APOERR_NUM_CONNECTIONS_INVALID = unchecked((int)0x887D0007);
    public const int APOERR_INVALID_CONNECTION_FORMAT = unchecked((int)0x887D0009);
    public const int APOERR_APO_LOCKED = unchecked((int)0x887D000A);

    public static readonly Guid IID_IClassFactory = InterfaceIDs.IClassFactory;
    public static readonly Guid IID_IUnknown = InterfaceIDs.IUnknown;

    /// <summary>Calls <c>DllGetClassObject</c> for the given CLSID/IID and returns the HRESULT.</summary>
    public static int DllGetClassObject(Guid classId, Guid interfaceId, out nint pointer)
    {
        Guid requestedClassId = classId;
        Guid requestedInterfaceId = interfaceId;
        nint local = nint.Zero;

        int result = APOHost.DllGetClassObject(&requestedClassId, &requestedInterfaceId, &local,
            Generated.APOFactoryTable.Entries);

        pointer = local;
        return result;
    }

    /// <summary>Creates an instance from a class factory pointer.</summary>
    public static int CreateInstance(nint factory, nint outerUnknown, Guid interfaceId, out nint pointer)
    {
        delegate* unmanaged[Stdcall]<nint, nint, Guid*, nint*, int> createInstance =
            (delegate* unmanaged[Stdcall]<nint, nint, Guid*, nint*, int>)(*(nint**)factory)[3];

        Guid requested = interfaceId;
        nint local = nint.Zero;

        int result = createInstance(factory, outerUnknown, &requested, &local);

        pointer = local;
        return result;
    }

    public static int LockServer(nint factory, bool shouldLock)
    {
        delegate* unmanaged[Stdcall]<nint, int, int> lockServer =
            (delegate* unmanaged[Stdcall]<nint, int, int>)(*(nint**)factory)[4];
        return lockServer(factory, shouldLock ? 1 : 0);
    }

    public static int QueryInterface(nint pointer, Guid interfaceId, out nint result)
    {
        Guid requested = interfaceId;
        nint local = nint.Zero;

        int hr = ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)(*(nint**)pointer)[0])(
            pointer, &requested, &local);

        result = local;
        return hr;
    }

    public static uint AddRef(nint pointer) =>
        ((delegate* unmanaged[Stdcall]<nint, uint>)(*(nint**)pointer)[1])(pointer);

    public static uint Release(nint pointer) =>
        pointer == nint.Zero ? 0 : ((delegate* unmanaged[Stdcall]<nint, uint>)(*(nint**)pointer)[2])(pointer);

    /// <summary>Creates an APO instance that is exposed through a CCW.</summary>
    public static APOClient CreateApo(Guid classId)
    {
        int hr = DllGetClassObject(classId, IID_IClassFactory, out nint factory);

        if (hr < 0)
        {
            throw new InvalidOperationException($"DllGetClassObject failed with 0x{hr:X8}");
        }

        try
        {
            hr = CreateInstance(factory, nint.Zero, APOMetadataAttribute.IID_IAudioProcessingObject, out nint apo);

            return hr < 0
                ? throw new InvalidOperationException($"CreateInstance failed with 0x{hr:X8}")
                : new APOClient(apo);
        }
        finally
        {
            Release(factory);
        }
    }
}