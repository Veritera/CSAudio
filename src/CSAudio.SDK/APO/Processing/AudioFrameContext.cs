using CSAudio.Common;
using JetBrains.Annotations;

namespace CSAudio.SDK.APO.Processing;

/// <summary>
///     A single audio connection buffer as seen by an APO: a pointer, the number of valid
///     frames and the buffer state.
/// </summary>
/// <remarks>
///     Mirrors <c>APO_CONNECTION_PROPERTY</c>. This is a blittable value type because the
///     framework copies these structures onto the stack for the duration of a processing call;
///     there is no allocation involved.
/// </remarks>
[PublicAPI]
public struct AudioFrameContext(
    nint dataPointer,
    uint frameCount,
    uint maxFrameCount,
    APOBufferFlags bufferFlags,
    ulong bufferBytes = 0)
{
    /// <summary>Pointer to the interleaved sample data. May be <see cref="nint.Zero" />.</summary>
    public nint DataPointer { get; } = dataPointer;

    /// <summary>Number of valid frames. Output connections must update this value.</summary>
    public uint FrameCount { get; set; } = frameCount;

    /// <summary>Capacity of the buffer in frames, taken from the connection descriptor.</summary>
    public uint MaxFrameCount { get; } = maxFrameCount;

    /// <summary>Total allocated capacity of the buffer in bytes (0 if unknown).</summary>
    public ulong BufferBytes { get; } = bufferBytes;

    /// <summary>State of the buffer. Set to <c>APO_BUFFER_FLAGS_BUFFER_SILENT</c> to emit silence.</summary>
    public APOBufferFlags BufferFlags { get; set; } = bufferFlags;

    /// <summary>
    ///     <see langword="true" /> when the buffer contains no usable data
    ///     (<c>BUFFER_INVALID</c>).
    /// </summary>
    public readonly bool IsInvalid => BufferFlags == APOBufferFlags.Invalid;

    /// <summary><see langword="true" /> when the buffer only contains digital silence.</summary>
    public bool IsSilent
    {
        readonly get => BufferFlags == APOBufferFlags.Silent;
        set => BufferFlags = value ? APOBufferFlags.Silent : APOBufferFlags.Valid;
    }

    /// <summary>Borrows the interleaved samples for the current processing pass as a typed span.</summary>
    /// <typeparam name="T">Unmanaged sample type matching the negotiated native encoding.</typeparam>
    /// <param name="samplesPerFrame">Number of elements per frame, typically the channel count.</param>
    /// <returns>An empty span for a missing buffer, zero frames or a nonpositive element count.
    /// <br/>The returned length is bounded by the known frame and byte capacities and by <see cref="int.MaxValue" />.</returns>
    [Pure]
    public readonly unsafe Span<T> AsSpan<T>(uint samplesPerFrame = 1) where T : unmanaged
    {
        if (DataPointer == nint.Zero || FrameCount == 0 || samplesPerFrame == 0)
        {
            return [];
        }

        ulong requested = (ulong)FrameCount * samplesPerFrame;
        ulong maxElementsByFrames = MaxFrameCount > 0
            ? (ulong)MaxFrameCount * samplesPerFrame
            : ulong.MaxValue;

        ulong maxElementsByBytes = BufferBytes > 0
            ? BufferBytes / (ulong)sizeof(T)
            : ulong.MaxValue;

        ulong length = Math.Min(
            requested,
            Math.Min(maxElementsByFrames, Math.Min(maxElementsByBytes, int.MaxValue)));

        return length == 0 ? [] : new Span<T>((void*)DataPointer, (int)length);
    }
}