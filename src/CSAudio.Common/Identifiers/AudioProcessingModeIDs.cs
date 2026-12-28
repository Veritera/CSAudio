namespace CSAudio.Common.Identifiers;

/// <summary>Windows audio signal processing mode identifiers defined in ksmedia.h.</summary>
public static class AudioProcessingModeIDs
{
    /// <summary>Compile-time GUID string for the default processing mode.</summary>
    public const string DefaultString = "C18E2F7E-933D-4965-B7D1-1EEF228D2AF3";

    /// <summary>Default audio signal processing.</summary>
    public static readonly Guid Default = new(DefaultString);

    /// <summary>Raw audio mode with processing restricted by Windows.</summary>
    public static readonly Guid Raw = new("9E90EA20-B493-4FD1-A1A8-7E1361A956CF");

    /// <summary>Low-latency signal processing for voice communications.</summary>
    public static readonly Guid Communications = new("98951333-B9CD-48B1-A0A3-FF40682D73F7");

    /// <summary>Capture processing optimized for speech recognition.</summary>
    public static readonly Guid Speech = new("FC1CFC9B-B9D6-4CFA-B5E0-4BB2166878B2");

    /// <summary>Signal processing for media content.</summary>
    public static readonly Guid Media = new("4780004E-7133-41D8-8C74-660DADD2C0EE");

    /// <summary>Signal processing for movie or video playback.</summary>
    public static readonly Guid Movie = new("B26FEB0D-EC94-477C-9494-D1AB8E753F6E");

    /// <summary>Signal processing for notifications such as ringtones and alerts.</summary>
    public static readonly Guid Notification = new("9CF2A70B-F377-403B-BD6B-360863E0355C");
}