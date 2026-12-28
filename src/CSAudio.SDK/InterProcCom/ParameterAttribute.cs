using JetBrains.Annotations;

namespace CSAudio.SDK.InterProcCom;

/// <summary>Describes the default and optional range of a shared parameter field.</summary>
[PublicAPI]
[AttributeUsage(AttributeTargets.Field)]
public sealed class ParameterAttribute : Attribute
{
    /// <summary>The parameter's default value.</summary>
    public object? Default { get; set; }
    /// <summary>The parameter's minimum value, when specified.</summary>
    public object? Min { get; set; }
    /// <summary>The parameter's maximum value, when specified.</summary>
    public object? Max { get; set; }
}