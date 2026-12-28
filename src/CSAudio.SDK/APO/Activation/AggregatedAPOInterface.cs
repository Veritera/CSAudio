namespace CSAudio.SDK.APO.Activation;

/// <summary>Associates a queryable IID with its process-stable adapter vtable.</summary>
internal readonly record struct AggregatedAPOInterface(Guid Id, nint Table);