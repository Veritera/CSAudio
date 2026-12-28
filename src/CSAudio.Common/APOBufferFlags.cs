namespace CSAudio.Common;

/// <summary>
/// Specifies the operational state of an audio connection buffer (APO_CONNECTION_PROPERTY).
/// This controls how the Windows Audio Engine and the APO interpret the memory blocks.
/// </summary>
public enum APOBufferFlags
{
    /// <summary>
    /// Indicates that the buffer currently contains no usable audio data.
    /// Windows resets the state to invalid prior to each processing cycle (e.g., before calling APOProcess).
    /// While the memory pointer itself remains allocated, the payload must be treated as uninitialized.
    /// </summary>
    Invalid = 0,

    /// <summary>
    /// The standard operational state indicating the buffer contains valid audio payloads.
    /// This flag is typically set by the APO once it has successfully written processed samples to the buffer.
    /// </summary>
    Valid = 1,

    /// <summary>
    /// A performance optimization flag signaling that the buffer represents digital silence.
    /// Instead of expensively zeroing out the entire float array in memory, the APO sets this flag
    /// when there is no incoming signal or when generating silence.
    /// </summary>
    Silent = 2
}