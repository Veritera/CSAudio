using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common.Identifiers;
using CSAudio.Native;
using CSAudio.SDK.APO.Processing;
using CSAudio.SDK.Diagnostics;

namespace CSAudio.SDK.Interop;

internal static unsafe class WasapiInterop
{
    private const uint InProcServer = 1;

    internal static IMMDeviceEnumerator CreateEnumerator()
    {
        int hr = Imports.CoCreateInstance(in ClassIDs.MMDeviceEnumerator, 0, InProcServer,
            in InterfaceIDs.IMMDeviceEnumerator,
            out void* pointer);
        return TakeInterface<IMMDeviceEnumerator>(hr, pointer, "CoCreateInstance(MMDeviceEnumerator)");
    }

    internal static void CheckBufferRelease(int hr, string operation, bool processingCompleted)
    {
        if (processingCompleted)
        {
            AudioCOMApartment.Check(hr, operation);
        }
        else
        {
            // Preserve the exception already leaving the processing path.
            LogFailure(hr, operation);
        }
    }

    internal static IAudioClient ActivateClient(IMMDevice device)
    {
        void* pointer = null;
        int hr = device.Activate(in InterfaceIDs.IAudioClient, InProcServer, null, &pointer);
        return TakeInterface<IAudioClient>(hr, pointer, "IMMDevice.Activate(IAudioClient)");
    }

    internal static T GetService<T>(IAudioClient client, in Guid id) where T : class
    {
        int hr = client.GetService(in id, out void* pointer);
        return TakeInterface<T>(hr, pointer, "IAudioClient.GetService");
    }

    private static T TakeInterface<T>(int hr, void* pointer, string operation) where T : class
    {
        try
        {
            AudioCOMApartment.Check(hr, operation);
            return UniqueComInterfaceMarshaller<T>.ConvertToManaged(pointer) ??
                   throw new WasapiException(HResults.E_POINTER, operation);
        }
        finally
        {
            UniqueComInterfaceMarshaller<T>.Free(pointer);
        }
    }

    internal static void Release(object? instance) => (instance as ComObject)?.FinalRelease();

    internal static T RequireInterface<T>(int hr, T? instance, string operation) where T : class
    {
        if (hr >= 0 && instance is not null)
        {
            return instance;
        }

        Release(instance);
        throw new WasapiException(hr < 0 ? hr : HResults.E_POINTER, operation);
    }

    internal static APOStreamFormat ReadFormat(WaveFormatEx* waveFormat)
    {
        if (!AudioMediaTypeAccess.TryRead(waveFormat, out APOStreamFormat format) || format.BlockAlign == 0)
        {
            throw new WasapiException(HResults.E_INVALIDARG, "IAudioClient.GetMixFormat (invalid format)");
        }

        return format;
    }

    internal static void LogFailure(int hr, string operation)
    {
        if (hr < 0)
        {
            Logger.Log("WASAPI", $"{operation} failed (0x{hr:X8}).");
        }
    }
}