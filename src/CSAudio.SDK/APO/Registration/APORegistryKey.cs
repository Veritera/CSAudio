using JetBrains.Annotations;

namespace CSAudio.SDK.APO.Registration;

/// <summary>Describes a machine classes registry path and the values to write under that path.</summary>
[PublicAPI]
public sealed record APORegistryKey(string Path, IReadOnlyList<APORegistryValue> Values);