using CSAudio.Native;
using JetBrains.Annotations;

namespace CSAudio.SDK.APO;

/// <summary>Processing capabilities and input/output format requirements advertised by an APO.</summary>
[PublicAPI]
[Flags]
public enum APOProcessingOptions
{
    /// <summary>No processing options are enabled.</summary>
    None = APOFlag.None,

    /// <summary>The effect accepts input and output sharing the same buffer.</summary>
    InPlace = APOFlag.Inplace,

    /// <summary>Input and output must have the same number of channels.</summary>
    SamplePerFrameMustMatch = APOFlag.SamplePerFrameMustMatch,

    /// <summary>Input and output must have the same sample rate.</summary>
    FramesPerSecondMustMatch = APOFlag.FramesPerSecondMustMatch,

    /// <summary>Input and output must have the same significant bit depth and container width.</summary>
    BitPerSampleMustMatch = APOFlag.BitPerSampleMustMatch,

    /// <summary>Advertises the Windows APO mixer flag.</summary>
    Mixer = APOFlag.Mixer,

    /// <summary>Requires all three format properties to match.</summary>
    Default = SamplePerFrameMustMatch | FramesPerSecondMustMatch | BitPerSampleMustMatch
}