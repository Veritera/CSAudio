using JetBrains.Annotations;

namespace CSAudio.SDK.Endpoints;

/// <summary>Identifies an endpoint property reported by an endpoint change notification.</summary>
/// <param name="FormatId">Identifier of the property set.</param>
/// <param name="Pid">Identifier of the property within its set.</param>
[PublicAPI]
public readonly record struct AudioEndpointPropertyKey(Guid FormatId, uint Pid);