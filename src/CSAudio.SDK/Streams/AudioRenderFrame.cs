using CSAudio.SDK.APO.Processing;
using JetBrains.Annotations;

namespace CSAudio.SDK.Streams;

/// <summary>A borrowed output buffer in the render endpoint's mix format.</summary>
[PublicAPI]
public readonly ref struct AudioRenderFrame
{
    internal AudioRenderFrame(nint dataPointer, uint frameCount, in APOStreamFormat format)
    {
        DataPointer = dataPointer;
        FrameCount = frameCount;
        Format = format;
    }

    /// <summary>Pointer to the interleaved output buffer, valid only during the callback.</summary>
    public nint DataPointer { get; }

    /// <summary>Number of writable frames.</summary>
    public uint FrameCount { get; }

    /// <summary>Encoding and layout of the output buffer.</summary>
    public APOStreamFormat Format { get; }

    /// <summary>Views the writable interleaved buffer without copying. The span is valid only during the callback.</summary>
    /// <param name="samplesPerFrame">Elements per frame. Zero uses the channel count. Use BlockAlign for raw bytes.</param>
    public unsafe Span<T> AsSpan<T>(uint samplesPerFrame = 0) where T : unmanaged =>
        new((void*)DataPointer, AudioBufferLength.Get<T>(FrameCount, Format, samplesPerFrame));
}