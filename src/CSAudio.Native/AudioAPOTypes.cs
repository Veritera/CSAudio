using System.Runtime.InteropServices;
using CSAudio.Common;

// ReSharper disable InconsistentNaming
namespace CSAudio.Native;

/// <summary>
/// Represents the dynamic runtime state of an audio buffer connection.
/// This structure is passed directly into the real-time processing loop (APOProcess)
/// to provide access to the raw memory and track stream properties.
/// </summary>
[StructLayout(LayoutKind.Sequential)]
public struct APOConnectionProperty
{
    /// <summary>
    /// A pointer to the raw memory address where the uncompressed audio frames reside.
    /// Both the audio engine and the APO read from and write to this memory segment.
    /// Note: The underlying memory block requires strict alignment (typically 128-bit or frame-aligned) 
    /// to support SIMD/vectorized audio processing.
    /// </summary>
    public nuint Buffer;

    /// <summary>
    /// The actual number of valid audio frames currently available in the buffer.
    /// Input connections use this to see how much data is ready to be read.
    /// Output connections must update this value to signal how many frames were successfully written.
    /// This value can never exceed the maximum frame capacity defined in the connection descriptor.
    /// </summary>
    public uint ValidFrameCount;

    /// <summary>
    /// The current state flag of the audio buffer, indicating whether the payload 
    /// is valid, invalid, or represents digital silence.
    /// </summary>
    public APOBufferFlags BufferFlags;

    /// <summary>
    /// A diagnostic signature field used by the Windows Audio Engine to validate 
    /// that the memory block points to a legitimate, well-formed connection structure.
    /// </summary>
    public uint Signature;
}

[StructLayout(LayoutKind.Sequential)]
public struct APOConnectionPropertyV2
{
    public APOConnectionProperty Property;
    public ulong QueryPerformanceCounterTime;
}

public enum AudioCurveType
{
    None = 0,
    WindowsFade = 1
}