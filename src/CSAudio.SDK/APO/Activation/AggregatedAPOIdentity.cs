namespace CSAudio.SDK.APO.Activation;

/// <summary>Native allocation header for the inner object's independent identity and reference count.</summary>
internal unsafe struct AggregatedAPOIdentity
{
    /// <summary>Vtable for the inner object's non-delegating IUnknown.</summary>
    public nint* Table;

    /// <summary>Number of outstanding references to the private inner identity.</summary>
    public int References;

    /// <summary>
    ///     Borrowed controlling IUnknown supplied by the caller. Keeping a counted reference here would create
    ///     a cycle.
    /// </summary>
    public nint Outer;
}