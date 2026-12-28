using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common;
using CSAudio.Native;
using CSAudio.SDK.Diagnostics;
using CSAudio.SDK.Interop;
using CSAudio.SDK.Streams;
using JetBrains.Annotations;

namespace CSAudio.SDK.Endpoints;

/// <summary>Discovers Windows audio endpoints and delivers endpoint notifications.</summary>
[PublicAPI]
public sealed unsafe class AudioDeviceEnumerator : IDisposable
{
    private readonly Lock _lock = new();
    private readonly IMMDeviceEnumerator _enumerator;
    private readonly AudioEndpointNotificationClient _listener;
    private readonly void* _listenerReference;
    private readonly nint _mtaCookie;
    private bool _disposed;
    private EventHandler<AudioEndpointChange>? _endpointChanged;

    /// <summary>Creates an enumerator and registers for endpoint changes. Dispose it to unregister.</summary>
    public AudioDeviceEnumerator()
    {
        AudioCOMApartment.Check(Imports.CoIncrementMTAUsage(out _mtaCookie), "CoIncrementMTAUsage");

        try
        {
            using AudioCOMApartment apartment = new();
            _enumerator = WasapiInterop.CreateEnumerator();

            try
            {
                _listener = new AudioEndpointNotificationClient(this);
                // MMDevice borrows its callback pointer for the entire registration.
                _listenerReference = ComInterfaceMarshaller<IMMNotificationClient>.ConvertToUnmanaged(_listener);

                try
                {
                    AudioCOMApartment.Check(_enumerator.RegisterEndpointNotificationCallback(_listener),
                        "IMMDeviceEnumerator.RegisterEndpointNotificationCallback");
                }
                catch
                {
                    ComInterfaceMarshaller<IMMNotificationClient>.Free(_listenerReference);
                    throw;
                }
            }
            catch
            {
                WasapiInterop.Release(_enumerator);
                throw;
            }
        }
        catch
        {
            WasapiInterop.LogFailure(Imports.CoDecrementMTAUsage(_mtaCookie), "CoDecrementMTAUsage");
            throw;
        }
    }

    /// <summary>Reports endpoint changes on thread-pool threads. Handlers may run concurrently.</summary>
    public event EventHandler<AudioEndpointChange>? EndpointChanged
    {
        add
        {
            lock (_lock)
            {
                if (!_disposed)
                {
                    _endpointChanged += value;
                }
            }
        }
        remove
        {
            lock (_lock)
            {
                _endpointChanged -= value;
            }
        }
    }

    /// <summary>Enumerates endpoints matching the supplied direction and state mask.</summary>
    public IReadOnlyList<AudioEndpoint> EnumerateEndpoints(DataFlow dataFlow = DataFlow.All,
        DeviceState stateMask = DeviceState.Active)
    {
        if (dataFlow is not (DataFlow.All or DataFlow.Capture or DataFlow.Render))
        {
            throw new ArgumentOutOfRangeException(nameof(dataFlow));
        }

        if (stateMask == 0 || (stateMask & ~DeviceState.All) != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(stateMask));
        }

        lock (_lock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            using AudioCOMApartment apartment = new();
            int hr = _enumerator.EnumAudioEndpoints(dataFlow, (uint)stateMask, out IMMDeviceCollection devices);
            devices = WasapiInterop.RequireInterface(hr, devices, "IMMDeviceEnumerator.EnumAudioEndpoints");

            try
            {
                uint count = 0;
                AudioCOMApartment.Check(devices.GetCount(&count), "IMMDeviceCollection.GetCount");
                AudioEndpoint[] endpoints = new AudioEndpoint[checked((int)count)];
                uint index = 0;

                try
                {
                    for (; index < count; index++)
                    {
                        hr = devices.Item(index, out IMMDevice device);
                        endpoints[index] = new AudioEndpoint(
                            WasapiInterop.RequireInterface(hr, device, "IMMDeviceCollection.Item"));
                    }

                    return endpoints;
                }
                catch
                {
                    for (uint i = 0; i < index; i++)
                    {
                        WasapiInterop.Release(endpoints[i].Device);
                    }

                    throw;
                }
            }
            finally
            {
                WasapiInterop.Release(devices);
            }
        }
    }

    /// <summary>Returns the current default endpoint, or null if the role has no endpoint.</summary>
    public AudioEndpoint? GetDefaultEndpoint(DataFlow dataFlow, Role role = Role.Multimedia)
    {
        ValidateDefault(dataFlow, role);

        lock (_lock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            using AudioCOMApartment apartment = new();
            int hr = _enumerator.GetDefaultAudioEndpoint(dataFlow, role, out IMMDevice device);

            if (hr != HResults.E_NOTFOUND)
            {
                return new AudioEndpoint(WasapiInterop.RequireInterface(hr, device,
                    "IMMDeviceEnumerator.GetDefaultAudioEndpoint"));
            }

            WasapiInterop.Release(device);
            return null;
        }
    }

    /// <summary>Finds an endpoint by its opaque Windows ID, or returns null if the ID no longer exists.</summary>
    public AudioEndpoint? GetEndpoint(string id)
    {
        ArgumentException.ThrowIfNullOrEmpty(id);

        lock (_lock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
            using AudioCOMApartment apartment = new();
            IMMDevice? device = FindDevice(_enumerator, id);
            return device is null ? null : new AudioEndpoint(device);
        }
    }

    /// <summary>Starts capture and follows changes to the default endpoint for the given role.</summary>
    /// <remarks>
    ///     A default endpoint must exist when opening the stream. Subsequent switches may cause a gap and a
    ///     change of format. Use each frame's format in the callback. A null timeout uses 33 ms.
    /// </remarks>
    public AudioCaptureStream OpenDefaultCaptureStream(DataFlow dataFlow, AudioCaptureCallback callback,
        Role role = Role.Multimedia, TimeSpan? silenceTimeout = null)
    {
        ValidateDefault(dataFlow, role);

        lock (_lock)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);
        }

        return AudioCaptureStream.Open(null, dataFlow, role, callback, silenceTimeout);
    }

    /// <summary>Unregisters device notifications and releases the enumerator.</summary>
    public void Dispose()
    {
        lock (_lock)
        {
            if (_disposed)
            {
                return;
            }

            using AudioCOMApartment apartment = new();
            _disposed = true;
            _endpointChanged = null;

            try
            {
                int hr = _enumerator.UnregisterEndpointNotificationCallback(_listener);

                if (hr is >= 0 or HResults.E_NOTFOUND)
                {
                    ComInterfaceMarshaller<IMMNotificationClient>.Free(_listenerReference);
                }
                else
                {
                    // MMDevice can still borrow this pointer. Keep the owned COM reference alive.
                    WasapiInterop.LogFailure(hr, "IMMDeviceEnumerator.UnregisterEndpointNotificationCallback");
                }
            }
            finally
            {
                try
                {
                    WasapiInterop.Release(_enumerator);
                }
                finally
                {
                    WasapiInterop.LogFailure(Imports.CoDecrementMTAUsage(_mtaCookie), "CoDecrementMTAUsage");
                }
            }
        }
    }

    internal static IMMDevice? FindDevice(IMMDeviceEnumerator enumerator, string id)
    {
        fixed (char* pointer = id)
        {
            int hr = enumerator.GetDevice((ushort*)pointer, out IMMDevice device);

            if (hr != HResults.E_NOTFOUND)
            {
                return WasapiInterop.RequireInterface(hr, device, "IMMDeviceEnumerator.GetDevice");
            }

            WasapiInterop.Release(device);
            return null;
        }
    }

    internal void Dispatch(AudioEndpointChange change)
    {
        EventHandler<AudioEndpointChange>? subscribers;

        lock (_lock)
        {
            subscribers = _endpointChanged;
        }

        if (subscribers is null)
        {
            return;
        }

        foreach (Delegate @delegate in subscribers.GetInvocationList())
        {
            EventHandler<AudioEndpointChange> subscriber = (EventHandler<AudioEndpointChange>)@delegate;

            try
            {
                subscriber(this, change);
            }
            catch (Exception exception)
            {
                Logger.Log(nameof(AudioDeviceEnumerator), exception.Message);
            }
        }
    }

    private static void ValidateDefault(DataFlow dataFlow, Role role)
    {
        if (dataFlow is not (DataFlow.Capture or DataFlow.Render))
        {
            throw new ArgumentOutOfRangeException(nameof(dataFlow));
        }

        if (role is < Role.Console or > Role.Communications)
        {
            throw new ArgumentOutOfRangeException(nameof(role));
        }
    }
}