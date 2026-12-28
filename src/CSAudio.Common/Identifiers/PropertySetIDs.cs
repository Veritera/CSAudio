namespace CSAudio.Common.Identifiers;

/// <summary>Format identifiers of Windows device and audio effect property keys.</summary>
public static class PropertySetIDs
{
    /// <summary>Format identifier for standard device properties.</summary>
    public static readonly Guid Device = new("A45C254E-DF1C-4EFD-8020-67D146A850E0");

    /// <summary>Format identifier for audio effects properties.</summary>
    public static readonly Guid AudioEffects = new("D04E05A6-594B-4FB6-A80D-01AF5EED7D1D");

    /// <summary>Format identifier for audio effect processing-mode properties.</summary>
    public static readonly Guid AudioEffectProcessingModes = new("D3993A3F-99C2-4402-B5EC-A92A0367664B");
}