using CSAudio.Common;
using CSAudio.SDK.APO.Processing;
using JetBrains.Annotations;

namespace CSAudio.SDK.Streams;

/// <summary>A borrowed, interleaved audio packet or a span of digital silence.</summary>
/// <remarks>The native pointer and any span over it are valid only during the callback.</remarks>
[PublicAPI]
public readonly ref struct AudioCaptureFrame
{
    internal AudioCaptureFrame(nint dataPointer, uint frameCount, AudioClientBufferFlags flags,
        in APOStreamFormat format)
    {
        DataPointer = dataPointer;
        FrameCount = frameCount;
        Flags = flags;
        Format = format;
    }

    /// <summary>Pointer to the interleaved samples. Zero for silence.</summary>
    public nint DataPointer { get; }

    /// <summary>Number of frames, including for packets representing silence.</summary>
    public uint FrameCount { get; }

    /// <summary>WASAPI buffer flags, including the silent flag on timeout-generated packets.</summary>
    public AudioClientBufferFlags Flags { get; }

    /// <summary>The format of this packet. It may change when following the default device.</summary>
    public APOStreamFormat Format { get; }

    /// <summary>Whether to interpret all frames in the packet as digital silence.</summary>
    public bool IsSilent => (Flags & AudioClientBufferFlags.Silent) != 0;

    /// <summary>Views interleaved samples in their native encoding without copying.</summary>
    /// <param name="samplesPerFrame">Elements per frame. Zero uses the channel count. Use BlockAlign for raw bytes.</param>
    /// <returns>An empty span for a silent packet. Use <see cref="FrameCount"/> to advance the visualization.</returns>
    [Pure]
    public unsafe ReadOnlySpan<T> AsSpan<T>(uint samplesPerFrame = 0) where T : unmanaged =>
        DataPointer == 0 || FrameCount == 0
            ? ReadOnlySpan<T>.Empty
            : new ReadOnlySpan<T>((void*)DataPointer, AudioBufferLength.Get<T>(FrameCount, Format, samplesPerFrame));
}