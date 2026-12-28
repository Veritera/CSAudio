using JetBrains.Annotations;
using Microsoft.Win32;

namespace CSAudio.SDK.APO.Registration;

/// <summary>
///     Describes a registry value, its data and Windows value kind. A null name selects the default value
///     of the key.
/// </summary>
[PublicAPI]
public sealed record APORegistryValue(string? Name, object Value, RegistryValueKind Kind);