namespace CSAudio.Common.Identifiers;

/// <summary>Subformat identifiers for linear audio.</summary>
public static class AudioSubtypes
{
    /// <summary>Subtype of integer PCM samples.</summary>
    public static readonly Guid Pcm = new("00000001-0000-0010-8000-00AA00389B71");

    /// <summary>Subtype of IEEE floating-point samples.</summary>
    public static readonly Guid IeeeFloat = new("00000003-0000-0010-8000-00AA00389B71");
}