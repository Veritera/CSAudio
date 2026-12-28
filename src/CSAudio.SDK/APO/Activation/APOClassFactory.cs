using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common.Identifiers;
using CSAudio.Native;
using CSAudio.SDK.Diagnostics;
using CSAudio.SDK.Interop;

namespace CSAudio.SDK.APO.Activation;

/// <summary>
///     The <c>IClassFactory</c> that Windows obtains from <c>DllGetClassObject</c> for one
///     APO CLSID.
/// </summary>
[GeneratedComClass]
internal sealed unsafe partial class APOClassFactory(APOFactoryEntry factoryEntry) : IClassFactory
{
    /// <summary>The factory table entry this class object creates instances for.</summary>
    public APOFactoryEntry Entry { get; } = factoryEntry;

    /// <summary>
    ///     Creates the requested APO interface. With a controlling unknown, accepts only IID_IUnknown and
    ///     returns a private inner identity. The caller owns the returned reference.
    /// </summary>
    public int CreateInstance(nint outerUnknown, in Guid interfaceId, out nint nativeObjectPointer)
    {
        nativeObjectPointer = nint.Zero;

        if (outerUnknown != nint.Zero && interfaceId != InterfaceIDs.IUnknown)
        {
            return HResults.E_NOINTERFACE;
        }

        APOBase? instance;

        try
        {
            instance = Entry.Create();
        }
        catch (Exception ex)
        {
            Logger.Log(prefix: "APOClassFactory.CreateInstance",
                message:
                $"CreateInstance({Entry.ClassId}): the APO constructor threw hresult={ex.HResult:X8} {ex.Message}");
            return HResults.E_UNEXPECTED;
        }

        if (instance is null)
        {
            Logger.Log(prefix: "APOClassFactory.CreateInstance",
                message: $"CreateInstance({Entry.ClassId}): the APO factory returned null");
            return HResults.E_OUTOFMEMORY;
        }

        nint unknown;

        try
        {
            unknown = (nint)ComInterfaceMarshaller<IAudioProcessingObject>.ConvertToUnmanaged(instance);
        }
        catch (Exception ex)
        {
            Logger.Log(prefix: "APOClassFactory.CreateInstance",
                message:
                $"CreateInstance({Entry.ClassId}): creating the COM wrapper failed: hresult={ex.HResult:X8} {ex.Message}");
            return HResults.E_UNEXPECTED;
        }

        if (unknown == nint.Zero)
        {
            return HResults.E_OUTOFMEMORY;
        }

        try
        {
            int result = outerUnknown == 0
                ? Marshal.QueryInterface(unknown, in interfaceId, out nint target)
                : AggregatedAPO.Create(outerUnknown, unknown, out target);

            if (result < 0)
            {
                Logger.Log(prefix: "APOClassFactory.CreateInstance",
                    message:
                    $"CreateInstance({Entry.ClassId}): activation for {Helper.GetInterfaceName(interfaceId)} ({interfaceId:B}) returned 0x{result:X8}");
                return result;
            }

            nativeObjectPointer = target;
            return HResults.S_OK;
        }
        catch (Exception ex)
        {
            Logger.Log(prefix: "APOClassFactory.CreateInstance",
                message: $"CreateInstance({Entry.ClassId}) failed: hresult={ex.HResult:X8} {ex.Message}");
            return HResults.E_UNEXPECTED;
        }
        finally
        {
            Marshal.Release(unknown);
        }
    }

    /// <summary>Updates the diagnostic server-lock count for a client's LockServer request.</summary>
    public int LockServer(bool shouldLock)
    {
        if (shouldLock)
        {
            APOLifetimeManager.Lock();
        }
        else
        {
            APOLifetimeManager.Unlock();
        }

        return HResults.S_OK;
    }
}