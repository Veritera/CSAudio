using CSAudio.Common;
using JetBrains.Annotations;

namespace CSAudio.SDK.Endpoints;

/// <summary>A device notification copied from the native callback.</summary>
/// <param name="Kind">Kind of change.</param>
/// <param name="EndpointId">Affected endpoint ID, or null if a default role lost its endpoint.</param>
/// <param name="DataFlow">Direction for a default change.</param>
/// <param name="Role">Role for a default change.</param>
/// <param name="State">New state for a state change.</param>
/// <param name="PropertyKey">Key for a property change.</param>
[PublicAPI]
public sealed record AudioEndpointChange(
    AudioEndpointChangeKind Kind,
    string? EndpointId,
    DataFlow? DataFlow = null,
    Role? Role = null,
    DeviceState? State = null,
    AudioEndpointPropertyKey? PropertyKey = null);