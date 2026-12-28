namespace CSAudio.SDK.APO.Activation;

/// <summary>Stable interface pointer exposed to the outer object for one supported APO interface.</summary>
internal unsafe struct AggregatedAPOInterfaceView
{
    /// <summary>Vtable with delegating IUnknown slots followed by the methods of this APO interface.</summary>
    public nint* Table;

    /// <summary>Header that owns the view and supplies its controlling IUnknown.</summary>
    public AggregatedAPOIdentity* Owner;

    /// <summary>Counted reference to the generated interface used as the receiver of forwarded calls.</summary>
    public nint Target;
}