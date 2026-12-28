using System.Runtime.InteropServices;
using CSAudio.Common;
using CSAudio.Common.Identifiers;
using CSAudio.Native;
using CSAudio.SDK.APO.Processing;
using CSAudio.SDK.Diagnostics;
using CSAudio.SDK.Interop;
using CSAudio.SDK.Streams;
using JetBrains.Annotations;

namespace CSAudio.SDK.Endpoints;

/// <summary>A Windows audio endpoint with properties and factories for shared-mode streams.</summary>
[PublicAPI]
public sealed unsafe class AudioEndpoint
{
    private static readonly PropertyKey FriendlyNameKey = new(PropertySetIDs.Device, 14);
    private const ushort StringVariant = 31;

    internal IMMDevice Device { get; }

    internal AudioEndpoint(IMMDevice device)
    {
        Device = device;

        try
        {
            Id = ReadId(device);

            if (device is not IMMEndpoint endpoint)
            {
                throw new WasapiException(HResults.E_NOINTERFACE, "IMMDevice.QueryInterface(IMMEndpoint)");
            }

            DataFlow flow = default;
            AudioCOMApartment.Check(endpoint.GetDataFlow(&flow), "IMMEndpoint.GetDataFlow");
            DataFlow = flow;
        }
        catch
        {
            WasapiInterop.Release(device);
            throw;
        }
    }

    /// <summary>Opaque Windows endpoint identifier.</summary>
    public string Id { get; }

    /// <summary>Direction of the endpoint.</summary>
    public DataFlow DataFlow { get; }

    /// <summary>The current endpoint state reported by Windows.</summary>
    public DeviceState DeviceState
    {
        get
        {
            using AudioCOMApartment apartment = new();
            uint state = 0;
            AudioCOMApartment.Check(Device.GetState(&state), "IMMDevice.GetState");
            return (DeviceState)state;
        }
    }

    /// <summary>Reads the user-facing name, falling back to the endpoint ID if the property is unavailable.</summary>
    public string FriendlyName
    {
        get
        {
            using AudioCOMApartment apartment = new();
            int hr = Device.OpenPropertyStore(0, out IPropertyStore properties);

            if (hr < 0 || properties is null)
            {
                WasapiInterop.Release(properties);
                WasapiInterop.LogFailure(hr < 0 ? hr : HResults.E_POINTER, "IMMDevice.OpenPropertyStore");
                return Id;
            }

            PropertyKey key = FriendlyNameKey;
            PropertyVariant value = default;

            try
            {
                hr = properties.GetValue(&key, &value);
                WasapiInterop.LogFailure(hr, "IPropertyStore.GetValue(FriendlyName)");
                return hr >= 0 && value.VariantType == StringVariant && value.Data.PointerValue != null
                    ? new string((char*)value.Data.PointerValue)
                    : Id;
            }
            finally
            {
                try
                {
                    WasapiInterop.LogFailure(Imports.PropVariantClear(&value), "PropVariantClear");
                }
                finally
                {
                    WasapiInterop.Release(properties);
                }
            }
        }
    }


    /// <summary>Reads the current shared-mode engine mix format. Requires an active endpoint.</summary>
    public APOStreamFormat MixFormat
    {
        get
        {
            using AudioCOMApartment apartment = new();
            IAudioClient client = WasapiInterop.ActivateClient(Device);
            WaveFormatEx* format = null;

            try
            {
                AudioCOMApartment.Check(client.GetMixFormat(&format), "IAudioClient.GetMixFormat");
                return WasapiInterop.ReadFormat(format);
            }
            finally
            {
                Marshal.FreeCoTaskMem((nint)format);
                WasapiInterop.Release(client);
            }
        }
    }

    /// <summary>Starts capture on this endpoint. Render endpoints use loopback automatically.</summary>
    /// <remarks>The callback can run before this method returns. A null timeout uses 33 ms.</remarks>
    public AudioCaptureStream OpenCaptureStream(AudioCaptureCallback callback, TimeSpan? silenceTimeout = null) =>
        AudioCaptureStream.Open(Id, DataFlow, null, callback, silenceTimeout);

    /// <summary>Starts shared-mode playback on this render endpoint at its mix format.</summary>
    /// <remarks>The callback can run before this method returns.</remarks>
    public AudioRenderStream OpenRenderStream(AudioRenderCallback callback) => DataFlow != DataFlow.Render
        ? throw new InvalidOperationException("Playback requires a render endpoint.")
        : AudioRenderStream.Open(Id, callback);

    internal static string ReadId(IMMDevice device)
    {
        ushort* id = null;

        try
        {
            AudioCOMApartment.Check(device.GetId(&id), "IMMDevice.GetId");
            return id == null
                ? throw new WasapiException(HResults.E_POINTER, "IMMDevice.GetId")
                : new string((char*)id);
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)id);
        }
    }
}