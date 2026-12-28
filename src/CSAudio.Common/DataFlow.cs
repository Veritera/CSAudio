namespace CSAudio.Common;

/// <summary>Direction in which audio flows through an endpoint.</summary>
public enum DataFlow
{
    /// <summary>Audio flows from an application to an output endpoint.</summary>
    Render = 0,

    /// <summary>Audio flows from an input endpoint to an application.</summary>
    Capture = 1,

    /// <summary>Selects both render and capture endpoints.</summary>
    All = 2,

    /// <summary>Native enumeration count sentinel. Pass a direction or <see cref="All"/> to select endpoints.</summary>
    EnumCount = All + 1
}