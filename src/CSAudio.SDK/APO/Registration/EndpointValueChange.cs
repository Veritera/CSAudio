using Microsoft.Win32;

namespace CSAudio.SDK.APO.Registration;

internal sealed record EndpointValueChange(RegistryKey Key, string Name, object? Original, RegistryValueKind OriginalKind)
{
    internal EndpointValueChange(RegistryKey key, string name)
        : this(key, name, key.GetValue(name, null, RegistryValueOptions.DoNotExpandEnvironmentNames), RegistryValueKind.None)
    {
        if (Original is not null)
        {
            OriginalKind = key.GetValueKind(name);
        }
    }

    internal object? Value { get; init; }

    internal void Apply() => Write(Value, Value is string[]? RegistryValueKind.MultiString : RegistryValueKind.String);

    internal void Undo() => Write(Original, OriginalKind);

    private void Write(object? value, RegistryValueKind kind)
    {
        if (value is null)
        {
            Key.DeleteValue(Name, throwOnMissingValue: false);
        }
        else
        {
            Key.SetValue(Name, value, kind);
        }
    }
}