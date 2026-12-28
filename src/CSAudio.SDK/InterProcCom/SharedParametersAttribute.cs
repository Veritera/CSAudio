using JetBrains.Annotations;

namespace CSAudio.SDK.InterProcCom;

/// <summary>Identifies a parameter structure shared between an APO and its controller.</summary>
[PublicAPI]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class SharedParametersAttribute : Attribute
{
    /// <summary>The name of the shared control block.</summary>
    public string ControlBlockName { get; set; } = string.Empty;
}