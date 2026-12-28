using JetBrains.Annotations;

namespace CSAudio.SDK.APO.Activation;

/// <summary>Tracks live APO instances and COM server locks for diagnostics.</summary>
/// <remarks>Instance counts decrease when the managed wrapper is finalized.</remarks>
[PublicAPI]
public static class APOLifetimeManager
{
    /// <summary>Number of constructed APOs whose managed finalizers have yet to decrement the count.</summary>
    private static int _instanceCount;

    /// <summary>Balance of explicit server locks acquired through the COM class factory.</summary>
    private static int _lockCount;

    /// <summary>Gets a diagnostic snapshot of the live managed instance count, including instances awaiting finalization.</summary>
    public static int InstanceCount => Volatile.Read(location: ref _instanceCount);

    /// <summary>Gets the current balance of LockServer requests across class factories.</summary>
    public static int LockCount => Volatile.Read(location: ref _lockCount);

    /// <summary>Indicates that both diagnostic counters are zero. The native host keeps its module loaded.</summary>
    public static bool CanUnload => InstanceCount == 0 && LockCount == 0;

    /// <summary>Records construction before the factory publishes an interface pointer.</summary>
    internal static void InstanceCreated()
    {
        Interlocked.Increment(location: ref _instanceCount);
    }

    /// <summary>Balances construction during finalization.</summary>
    internal static void InstanceDestroyed()
    {
        Interlocked.Decrement(location: ref _instanceCount);
    }

    /// <summary>Records an explicit request to keep the server locked.</summary>
    public static void Lock()
    {
        Interlocked.Increment(location: ref _lockCount);
    }

    /// <summary>Balances an earlier server-lock request.</summary>
    public static void Unlock()
    {
        Interlocked.Decrement(location: ref _lockCount);
    }
}