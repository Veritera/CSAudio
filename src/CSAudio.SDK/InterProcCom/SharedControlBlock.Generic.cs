using JetBrains.Annotations;

namespace CSAudio.SDK.InterProcCom;

/// <summary>A named shared memory block that publishes snapshots of an unmanaged parameter structure.</summary>
/// <typeparam name="T">Parameter structure layout shared between the APO and the controller.</typeparam>
/// <remarks>
///     The mapping contains two 32-bit header fields (sequence and reserved) followed by the payload.
///     All writers must use the sequence protocol. Use a new mapping name when migrating a raw payload.
/// </remarks>
[PublicAPI]
public sealed unsafe class SharedControlBlock<T> : IDisposable where T : unmanaged
{
    /// <summary>Attempts to publish initial values. Use <see cref="TryWrite(in T)" /> to observe contention.</summary>
    public void WriteInitial(in T initialValues) => _ = TryWrite(in initialValues);

    /// <summary>
    ///     Publishes initial values only if the mapping has not been written yet (<c>sequence == 0</c>).
    /// </summary>
    /// <param name="initialValues">The initial snapshot to publish.</param>
    /// <returns>True if the snapshot was published, or false if the slot could not be claimed.</returns>
    public bool TryWriteInitial(in T initialValues) => TryWrite(in initialValues, expectedSequence: 0);

    private readonly SharedControlBlock _inner;

    private SharedControlBlock([HandlesResourceDisposal] SharedControlBlock inner)
    {
        _inner = inner;
    }

    /// <summary>The full object name, including the namespace prefix.</summary>
    public string Name => _inner.Name;

    /// <summary>Size in bytes of the header and payload, including any padding.</summary>
    public int SizeInBytes => _inner.SizeInBytes;

    /// <summary>Pointer to the start of the slot while this block is alive.</summary>
    public nint Pointer => _inner.Pointer;

    /// <summary>
    ///     Attempts to read a complete snapshot once. Returns false if a Write overlaps the Read
    ///     or the View has been disposed. The caller can keep using its previous snapshot.
    /// </summary>
    public bool TryRead(out T value) => TryRead(out value, out _);

    internal bool TryRead(out T value, out uint sequence)
    {
        value = default;
        sequence = 0;
        SequenceLock<T>* slot = (SequenceLock<T>*)_inner.AcquireView();

        if (slot == null)
        {
            return false;
        }

        try
        {
            sequence = Volatile.Read(ref slot->Sequence);

            if ((sequence & 1) != 0)
            {
                return false;
            }

            T snapshot = slot->Payload;
            Thread.MemoryBarrier();

            if (sequence != Volatile.Read(ref slot->Sequence))
            {
                return false;
            }

            value = snapshot;
            return true;
        }
        finally
        {
            _inner.ReleaseView();
        }
    }

    /// <summary>
    ///     Publishes a complete snapshot from the control process. Returns false if another writer
    ///     wins the slot or the view has been disposed.
    /// </summary>
    public bool TryWrite(in T value) => TryWrite(in value, expectedSequence: null);

    /// <summary>Publishes a complete snapshot even if a terminated writer left the sequence odd.</summary>
    /// <remarks>
    ///     Call from the controller outside the audio thread, with exclusive access among writers.
    ///     Confirm that any writer that left an odd sequence can no longer modify the slot before calling.
    /// </remarks>
    /// <param name="value">The complete replacement snapshot.</param>
    /// <returns>True if the snapshot was published, or false if the slot could not be claimed.</returns>
    public bool ForceWrite(in T value) => TryWrite(in value, expectedSequence: null, recoverAbandonedWrite: true);

    internal bool TryWrite(in T value, uint? expectedSequence, bool recoverAbandonedWrite = false)
    {
        SequenceLock<T>* slot = (SequenceLock<T>*)_inner.AcquireView();

        if (slot == null)
        {
            return false;
        }

        try
        {
            uint sequence = expectedSequence ?? Volatile.Read(ref slot->Sequence);

            bool writeInProgress = (sequence & 1) != 0;
            if (writeInProgress && !recoverAbandonedWrite)
            {
                return false;
            }

            uint writingSequence = unchecked(sequence + (writeInProgress ? 2u : 1u));
            if (Interlocked.CompareExchange(ref slot->Sequence, writingSequence, sequence) != sequence)
            {
                return false;
            }

            slot->Payload = value;
            Volatile.Write(ref slot->Sequence, unchecked(writingSequence + 1));
            return true;
        }
        finally
        {
            _inner.ReleaseView();
        }
    }

    /// <summary>Creates or opens a named shared memory block sized for a sequence slot.</summary>
    /// <param name="name">Mapping name. Use <c>Local\</c> for a session-local mapping. The default is <c>Global\</c>.</param>
    /// <param name="error">Human-readable reason if creation fails.</param>
    [MustDisposeResource]
    public static SharedControlBlock<T>? CreateOrOpen([LocalizationRequired(false)] string? name, out string error)
    {
        SharedControlBlock? block = SharedControlBlock.CreateOrOpen(name, sizeof(SequenceLock<T>), out error);
        return block is not null ? new SharedControlBlock<T>(block) : null;
    }

    /// <summary>Releases the mapped view and kernel handle outside the realtime path.</summary>
    public void Dispose() => _inner.Dispose();
}