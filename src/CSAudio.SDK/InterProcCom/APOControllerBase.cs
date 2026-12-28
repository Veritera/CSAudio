using JetBrains.Annotations;

namespace CSAudio.SDK.InterProcCom;

/// <summary>Creates or opens a shared parameter block for an APO.</summary>
/// <typeparam name="T">Unmanaged parameter structure stored in the shared block.</typeparam>
[PublicAPI]
[MustDisposeResource]
public abstract class APOControllerBase<T> : IDisposable where T : unmanaged
{
    private readonly Lock _connectionLock = new();
    private SharedControlBlock<T>? _block;

    /// <summary>Full name of the shared memory block, including the namespace prefix.</summary>
    public string ControlBlockName { get; }

    /// <summary>Whether the controller currently holds a mapped view of the parameter block.</summary>
    public bool IsConnected => Volatile.Read(ref _block) is not null;

    /// <summary>Initializes the controller with the name of the shared parameter block.</summary>
    protected APOControllerBase([LocalizationRequired(false)] string controlBlockName)
    {
        if (string.IsNullOrWhiteSpace(controlBlockName))
        {
            throw new ArgumentException("ControlBlockName must not be empty.", nameof(controlBlockName));
        }

        ControlBlockName = SharedControlBlock.QualifyName(controlBlockName);
    }

    /// <summary>
    ///     Updates a snapshot and publishes it if the sequence still matches. Returns false if the
    ///     block is unavailable or another writer has changed the snapshot.
    /// </summary>
    public bool TryUpdate([InstantHandle] RefAction<T> updateAction)
    {
        SharedControlBlock<T>? block = GetBlock();

        if (block is null || !block.TryRead(out T values, out uint sequence))
        {
            return false;
        }

        updateAction(ref values);
        return block.TryWrite(in values, sequence);
    }

    /// <summary>Attempts to publish the complete parameter structure as a snapshot.</summary>
    [MustUseReturnValue]
    public bool WriteAll(in T values) => GetBlock()?.TryWrite(in values) ?? false;

    /// <summary>Attempts to connect to the shared block and read its current snapshot.</summary>
    [MustUseReturnValue]
    public bool TryRead(out T values)
    {
        SharedControlBlock<T>? block = GetBlock();

        if (block is not null)
        {
            return block.TryRead(out values);
        }

        values = default;
        return false;
    }

    private SharedControlBlock<T>? GetBlock()
    {
        lock (_connectionLock)
        {
            return _block ??= SharedControlBlock<T>.CreateOrOpen(ControlBlockName, out _);
        }
    }

    /// <summary>Releases the mapped view and the shared memory handle.</summary>
    public void Dispose()
    {
        lock (_connectionLock)
        {
            _block?.Dispose();
            _block = null;
        }

        GC.SuppressFinalize(this);
    }
}