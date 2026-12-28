using CSAudio.Common;
using CSAudio.Common.Identifiers;
using CSAudio.Native;
using CSAudio.SDK.APO.Processing;
using CSAudio.SDK.Diagnostics;
using CSAudio.SDK.Interop;
using JetBrains.Annotations;

namespace CSAudio.SDK.Streams;

/// <summary>Receives interleaved microphone or loopback audio in the endpoint's mix format.</summary>
[PublicAPI]
public sealed unsafe class AudioCaptureStream : AudioStream
{
    private readonly AudioCaptureCallback _callback;
    private readonly int _silenceMilliseconds;

    private AudioCaptureStream(string? endpointId, DataFlow dataFlow, Role? role, AudioCaptureCallback callback,
        int silenceMilliseconds)
        : base(endpointId, dataFlow, role,
            dataFlow == DataFlow.Render ? AudioClientStreamFlags.Loopback : AudioClientStreamFlags.None)
    {
        _callback = callback;
        _silenceMilliseconds = silenceMilliseconds;
        IsLoopback = dataFlow == DataFlow.Render;
    }

    /// <summary>Whether this stream captures playback from a render endpoint.</summary>
    public bool IsLoopback { get; }

    /// <summary>Interval of packet inactivity after which the stream reports digital silence.</summary>
    public TimeSpan SilenceTimeout => TimeSpan.FromMilliseconds(_silenceMilliseconds);

    internal static AudioCaptureStream Open(string? endpointId, DataFlow dataFlow, Role? role,
        AudioCaptureCallback callback, TimeSpan? silenceTimeout)
    {
        ArgumentNullException.ThrowIfNull(callback);
        double milliseconds = silenceTimeout?.TotalMilliseconds ?? 33;

        if (milliseconds is <= 0 or > int.MaxValue)
        {
            throw new ArgumentOutOfRangeException(nameof(silenceTimeout));
        }

        if (dataFlow == DataFlow.Render && !OperatingSystem.IsWindowsVersionAtLeast(10, 0, 15063))
        {
            throw new PlatformNotSupportedException("Event-driven WASAPI loopback requires Windows 10 version 1703.");
        }

        AudioCaptureStream stream = new(endpointId, dataFlow, role, callback, (int)Math.Ceiling(milliseconds));
        stream.StartWorker();
        return stream;
    }

    private protected override object OpenService(IAudioClient client) =>
        WasapiInterop.GetService<IAudioCaptureClient>(client, in InterfaceIDs.IAudioCaptureClient);

    private protected override void ProcessAudio(IAudioClient client, object service, AutoResetEvent ready,
        in APOStreamFormat format)
    {
        IAudioCaptureClient capture = (IAudioCaptureClient)service;
        long deadline = Environment.TickCount64 + _silenceMilliseconds;
        uint remainder = 0;

        while (!StopRequested)
        {
            int wait = (int)Math.Max(0, deadline - Environment.TickCount64);
            AudioStreamWakeReason reason = WaitForAudio(ready, wait);

            if (reason is AudioStreamWakeReason.Stop or AudioStreamWakeReason.Refresh)
            {
                return;
            }

            // Check for a queued packet even when the timeout and driver event race each other.
            if (Drain(capture, in format))
            {
                remainder = 0;
                deadline = Environment.TickCount64 + _silenceMilliseconds;
            }
            else if (!StopRequested && Environment.TickCount64 >= deadline)
            {
                // Carry fractional frames so repeated timeouts preserve the nominal frame rate.
                ulong scaled = (ulong)format.SamplesPerSecond * (uint)_silenceMilliseconds + remainder;
                uint frames = (uint)Math.Min(scaled / 1000, uint.MaxValue);
                remainder = (uint)(scaled % 1000);

                if (frames != 0)
                {
                    _callback(new AudioCaptureFrame(0, frames, AudioClientBufferFlags.Silent, in format));
                }

                deadline = Environment.TickCount64 + _silenceMilliseconds;
            }
        }
    }

    private bool Drain(IAudioCaptureClient capture, in APOStreamFormat format)
    {
        bool delivered = false;

        while (!StopRequested)
        {
            AudioCOMApartment.Check(capture.GetNextPacketSize(out uint next), "IAudioCaptureClient.GetNextPacketSize");

            if (next == 0)
            {
                break;
            }

            AudioCOMApartment.Check(capture.GetBuffer(out byte* data, out uint frames, out uint flags, out _, out _),
                "IAudioCaptureClient.GetBuffer");

            if (frames == 0)
            {
                break;
            }

            bool processingCompleted = false;

            try
            {
                AudioClientBufferFlags bufferFlags = (AudioClientBufferFlags)flags;
                bool silent = (bufferFlags & AudioClientBufferFlags.Silent) != 0;

                if (!silent && data == null)
                {
                    throw new WasapiException(HResults.E_POINTER, "IAudioCaptureClient.GetBuffer");
                }

                _callback(new AudioCaptureFrame(silent ? 0 : (nint)data, frames, bufferFlags, in format));
                processingCompleted = true;
                delivered = true;
            }
            finally
            {
                WasapiInterop.CheckBufferRelease(capture.ReleaseBuffer(frames), "IAudioCaptureClient.ReleaseBuffer",
                    processingCompleted);
            }
        }

        return delivered;
    }
}