using JetBrains.Annotations;

namespace CSAudio.SDK.APO.Effects;

/// <summary>Describes one effect, its current state and whether Windows can change it.</summary>
[PublicAPI]
public readonly record struct ControllableEffect(Guid Id, bool Enabled, bool CanSetState);