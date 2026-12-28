using CSAudio.Common;
using CSAudio.Common.Identifiers;
using CSAudio.Native;
using CSAudio.SDK.APO.Processing;
using CSAudio.SDK.Diagnostics;
using CSAudio.SDK.Interop;
using JetBrains.Annotations;

namespace CSAudio.SDK.Streams;

/// <summary>Plays interleaved samples through a render endpoint in shared mode.</summary>
[PublicAPI]
public sealed unsafe class AudioRenderStream : AudioStream
{
    private readonly AudioRenderCallback _callback;
    private uint _bufferFrames;

    private AudioRenderStream(string endpointId, AudioRenderCallback callback)
        : base(endpointId, DataFlow.Render, null, AudioClientStreamFlags.None) => _callback = callback;

    internal static AudioRenderStream Open(string endpointId, AudioRenderCallback callback)
    {
        ArgumentNullException.ThrowIfNull(callback);
        AudioRenderStream stream = new(endpointId, callback);
        stream.StartWorker();
        return stream;
    }

    private protected override object OpenService(IAudioClient client)
    {
        AudioCOMApartment.Check(client.GetBufferSize(out _bufferFrames), "IAudioClient.GetBufferSize");
        IAudioRenderClient render =
            WasapiInterop.GetService<IAudioRenderClient>(client, in InterfaceIDs.IAudioRenderClient);

        try
        {
            AudioCOMApartment.Check(render.GetBuffer(_bufferFrames, out _), "IAudioRenderClient.GetBuffer");
            AudioCOMApartment.Check(render.ReleaseBuffer(_bufferFrames, (uint)AudioClientBufferFlags.Silent),
                "IAudioRenderClient.ReleaseBuffer");
            return render;
        }
        catch
        {
            WasapiInterop.Release(render);
            throw;
        }
    }

    private protected override void ProcessAudio(IAudioClient client, object service, AutoResetEvent ready,
        in APOStreamFormat format)
    {
        IAudioRenderClient render = (IAudioRenderClient)service;

        while (!StopRequested && WaitForAudio(ready) == AudioStreamWakeReason.Ready)
        {
            AudioCOMApartment.Check(client.GetCurrentPadding(out uint padding), "IAudioClient.GetCurrentPadding");

            if (padding >= _bufferFrames)
            {
                continue;
            }

            uint frames = _bufferFrames - padding;
            AudioCOMApartment.Check(render.GetBuffer(frames, out byte* data), "IAudioRenderClient.GetBuffer");
            uint flags = (uint)AudioClientBufferFlags.Silent;
            bool processingCompleted = false;

            try
            {
                if (data == null)
                {
                    throw new WasapiException(HResults.E_POINTER, "IAudioRenderClient.GetBuffer");
                }

                if (_callback(new AudioRenderFrame((nint)data, frames, in format)))
                {
                    flags = 0;
                }

                processingCompleted = true;
            }
            finally
            {
                WasapiInterop.CheckBufferRelease(render.ReleaseBuffer(frames, flags),
                    "IAudioRenderClient.ReleaseBuffer",
                    processingCompleted);
            }
        }
    }
}