namespace CSAudio.Native;

public enum AudioClientShareMode
{
    Shared,
    Exclusive
}

public enum AudioStreamCategory
{
    Other = 0,
    ForegroundOnlyMedia = 1,

    // Windows 8 / 8.1 legacy value (ignored by Win10+, but does not cause any harm)
    BackgroundCapableMedia = 2,

    Communications = 3,
    Alerts = 4,
    SoundEffects = 5,
    GameEffects = 6,
    GameMedia = 7,
    GameChat = 8,
    Speech = 9,
    Movie = 10,
    Media = 11,

    // Introduced in Windows 10, version 21H1 (Build 20348 / NTDDI_WIN10_FE)
    FarFieldSpeech = 12,
    UniformSpeech = 13,
    VoiceTyping = 14
}

public enum AudioSessionState
{
    Inactive = 0,
    Active = 1,
    Expired = 2
}