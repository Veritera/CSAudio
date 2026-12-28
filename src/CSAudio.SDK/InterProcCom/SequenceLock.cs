using System.Runtime.InteropServices;

namespace CSAudio.SDK.InterProcCom;

/// <summary>
/// Represents a lock-free synchronization structure used for inter-process communication.
/// </summary>
/// <typeparam name="T">An unmanaged type that serves as the payload data.</typeparam>
/// <remarks>
/// This structure implements a sequence lock pattern with a payload field.
/// The sequence number is used to detect concurrent modifications and ensure
/// safe reading of the payload data across process boundaries.
/// The layout is explicitly defined as sequential for safe interop.
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public struct SequenceLock<T> where T : unmanaged
{
    /// <summary>
    /// Gets or sets the sequence number used for lock-free synchronization.
    /// </summary>
    /// <remarks>
    /// Even values indicate a stable state ready for reading.
    /// Odd values indicate an in-progress write operation.
    /// </remarks>
    public uint Sequence;

    /// <summary>
    /// Reserved field for future use or alignment purposes.
    /// </summary>
    public uint Reserved;

    /// <summary>
    /// Gets or sets the payload data protected by this sequence lock.
    /// </summary>
    public T Payload;
}