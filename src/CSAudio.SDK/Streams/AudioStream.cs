using System.ComponentModel;
using System.Runtime.InteropServices;
using CSAudio.Common;
using CSAudio.Native;
using CSAudio.SDK.APO.Processing;
using CSAudio.SDK.Diagnostics;
using CSAudio.SDK.Endpoints;
using CSAudio.SDK.Interop;
using JetBrains.Annotations;

namespace CSAudio.SDK.Streams;

/// <summary>A shared-mode WASAPI stream with a dedicated event-driven worker.</summary>
[PublicAPI]
public abstract unsafe class AudioStream : IDisposable
{
    private readonly string? _endpointId;
    private readonly DataFlow _dataFlow;
    private readonly Role? _role;
    private readonly AudioClientStreamFlags _flags;
    private readonly Thread _worker;
    private readonly Lock _lock = new();
    private readonly TaskCompletionSource _started = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource _completion = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private ManualResetEvent? _stop;
    private AutoResetEvent? _refresh;
    private volatile bool _stopRequested;
    private AudioStreamConnection? _connection;
    private string? _requestedEndpointId;

    private protected AudioStream(string? endpointId, DataFlow dataFlow, Role? role, AudioClientStreamFlags flags)
    {
        _endpointId = endpointId;
        _dataFlow = dataFlow;
        _role = role;
        _flags = flags | AudioClientStreamFlags.EventCallback;
        _worker = new Thread(Run) { IsBackground = true, Name = "CSAudio WASAPI" };
    }

    /// <summary>The format of the most recently started connection.</summary>
    public APOStreamFormat Format => Volatile.Read(ref _connection)?.Format ?? default;

    /// <summary>The endpoint ID of the most recently started connection.</summary>
    public string EndpointId => Volatile.Read(ref _connection)?.EndpointId ?? string.Empty;

    /// <summary>Completes when the worker exits, or faults with a WASAPI or callback error.</summary>
    public Task Completion => _completion.Task;

    private protected bool StopRequested => _stopRequested;

    private protected void StartWorker()
    {
        try
        {
            _stop = new ManualResetEvent(false);
            _refresh = new AutoResetEvent(false);
            _worker.Start();
        }
        catch
        {
            CloseEvents();
            throw;
        }

        try
        {
            _started.Task.GetAwaiter().GetResult();
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    /// <summary>Stops the stream and releases its audio client and event handles.</summary>
    /// <remarks>A call from the audio callback requests shutdown. Other callers wait for the worker to exit.</remarks>
    public void Dispose()
    {
        lock (_lock)
        {
            _stopRequested = true;
            _stop?.Set();
        }

        if (Thread.CurrentThread != _worker)
        {
            _worker.Join();
        }

        GC.SuppressFinalize(this);
    }

    private void Run()
    {
        Exception? error = null;

        try
        {
            using AudioCOMApartment apartment = new();
            if (_role is { } role)
            {
                FollowDefault(role);
            }
            else
            {
                RunFixedEndpoint(_endpointId!);
            }
        }
        catch (Exception exception)
        {
            error = exception;
            Logger.Log(nameof(AudioStream), exception.Message);
        }
        finally
        {
            CloseEvents();

            if (error is null || _started.TrySetException(error))
            {
                _completion.TrySetResult();
            }
            else
            {
                _completion.TrySetException(error);
            }
        }
    }

    private void RunFixedEndpoint(string id)
    {
        IMMDeviceEnumerator enumerator = WasapiInterop.CreateEnumerator();

        try
        {
            IMMDevice device = AudioDeviceEnumerator.FindDevice(enumerator, id) ??
                               throw new WasapiException(HResults.E_NOTFOUND, "Open endpoint by ID");
            try
            {
                RunConnection(device, id);
            }
            finally
            {
                WasapiInterop.Release(device);
            }
        }
        finally
        {
            WasapiInterop.Release(enumerator);
        }
    }

    private void FollowDefault(Role role)
    {
        using AudioDeviceEnumerator enumerator = new();
        enumerator.EndpointChanged += OnEndpointChanged;
        bool retryInvalidation = true;

        while (!StopRequested)
        {
            try
            {
                AudioEndpoint endpoint = enumerator.GetDefaultEndpoint(_dataFlow, role) ??
                                         throw new WasapiException(HResults.E_NOTFOUND, "Open default endpoint");
                try
                {
                    Volatile.Write(ref _requestedEndpointId, endpoint.Id);
                    RunConnection(endpoint.Device, endpoint.Id);
                }
                finally
                {
                    WasapiInterop.Release(endpoint.Device);
                }

                retryInvalidation = true;
            }
            catch (WasapiException exception) when (_started.Task.IsCompletedSuccessfully &&
                                                    exception.HResult is HResults.E_NOTFOUND
                                                        or HResults.AUDCLNT_E_DEVICE_INVALIDATED or
                                                        HResults.AUDCLNT_E_RESOURCES_INVALIDATED)
            {
                Volatile.Write(ref _requestedEndpointId, null);

                if (retryInvalidation && exception.HResult != HResults.E_NOTFOUND)
                {
                    retryInvalidation = false;
                    continue;
                }

                if (WaitForAudio(null) == AudioStreamWakeReason.Stop)
                {
                    return;
                }

                retryInvalidation = true;
            }
        }
    }

    private void OnEndpointChanged(object? sender, AudioEndpointChange change)
    {
        string? currentId = Volatile.Read(ref _requestedEndpointId);
        bool refresh = change.Kind switch
        {
            AudioEndpointChangeKind.DefaultChanged => change.DataFlow == _dataFlow && change.Role == _role,
            AudioEndpointChangeKind.StateChanged => change.EndpointId == currentId ||
                                                    (currentId is null && change.State == DeviceState.Active),
            AudioEndpointChangeKind.Removed => change.EndpointId == currentId,
            AudioEndpointChangeKind.Added => currentId is null,
            _ => false
        };

        if (!refresh)
        {
            return;
        }

        lock (_lock)
        {
            _refresh?.Set();
        }
    }

    private void RunConnection(IMMDevice device, string id)
    {
        using AutoResetEvent ready = new(false);
        IAudioClient client = WasapiInterop.ActivateClient(device);
        object? service = null;
        bool running = false;

        try
        {
            APOStreamFormat format = InitializeClient(client);
            AudioCOMApartment.Check(client.SetEventHandle(ready.SafeWaitHandle.DangerousGetHandle()),
                "IAudioClient.SetEventHandle");
            service = OpenService(client);
            AudioCOMApartment.Check(client.Start(), "IAudioClient.Start");
            running = true;
            Volatile.Write(ref _connection, new AudioStreamConnection(id, format));
            _started.TrySetResult();
            ProcessAudio(client, service, ready, in format);
        }
        finally
        {
            try
            {
                if (running)
                {
                    WasapiInterop.LogFailure(client.Stop(), "IAudioClient.Stop");
                }
            }
            finally
            {
                try
                {
                    WasapiInterop.Release(service);
                }
                finally
                {
                    WasapiInterop.Release(client);
                }
            }
        }
    }

    private APOStreamFormat InitializeClient(IAudioClient client)
    {
        WaveFormatEx* waveFormat = null;

        try
        {
            AudioCOMApartment.Check(client.GetMixFormat(&waveFormat), "IAudioClient.GetMixFormat");
            APOStreamFormat format = WasapiInterop.ReadFormat(waveFormat);
            AudioCOMApartment.Check(
                client.Initialize(AudioClientShareMode.Shared, (uint)_flags, 0, 0, waveFormat, null),
                "IAudioClient.Initialize");
            return format;
        }
        finally
        {
            Marshal.FreeCoTaskMem((nint)waveFormat);
        }
    }

    private void CloseEvents()
    {
        lock (_lock)
        {
            _refresh?.Dispose();
            _refresh = null;
            _stop?.Dispose();
            _stop = null;
        }
    }

    private protected abstract object OpenService(IAudioClient client);

    private protected abstract void ProcessAudio(IAudioClient client, object service, AutoResetEvent ready,
        in APOStreamFormat format);

    private protected AudioStreamWakeReason WaitForAudio(AutoResetEvent? ready, int milliseconds = Timeout.Infinite)
    {
        // All three handles stay open until the worker has finished with the wait.
        nint* handles = stackalloc nint[3];
        handles[0] = _stop!.SafeWaitHandle.DangerousGetHandle();
        handles[1] = _refresh!.SafeWaitHandle.DangerousGetHandle();
        uint count = 2;

        if (ready is not null)
        {
            handles[2] = ready.SafeWaitHandle.DangerousGetHandle();
            count = 3;
        }

        uint result = Imports.WaitForMultipleObjects(count, handles, 0, unchecked((uint)milliseconds));

        if (result != uint.MaxValue)
        {
            return (AudioStreamWakeReason)result;
        }

        int error = Marshal.GetLastPInvokeError();
        throw new Win32Exception(error, "Waiting for a WASAPI buffer failed.");
    }
}