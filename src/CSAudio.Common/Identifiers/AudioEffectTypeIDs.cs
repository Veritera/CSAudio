namespace CSAudio.Common.Identifiers;

/// <summary>Windows system audio effect type identifiers (AUDIO_EFFECT_TYPE_*) defined in ksmedia.h.</summary>
public static class AudioEffectTypeIDs
{
    /// <summary>Removes acoustic echo from a capture signal.</summary>
    public static readonly Guid AcousticEchoCancellation = new("6F64ADBE-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Suppresses unwanted noise.</summary>
    public static readonly Guid NoiseSuppression = new("6F64ADBF-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Automatically adjusts gain to maintain a target signal level.</summary>
    public static readonly Guid AutomaticGainControl = new("6F64ADC0-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Uses directional processing to favor sound from a selected direction.</summary>
    public static readonly Guid Beamforming = new("6F64ADC1-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Removes a persistent tone from the audio signal.</summary>
    public static readonly Guid ConstantToneRemoval = new("6F64ADC2-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Adjusts the gain of frequency bands.</summary>
    public static readonly Guid Equalizer = new("6F64ADC3-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Reduces differences in perceived loudness.</summary>
    public static readonly Guid LoudnessEqualizer = new("6F64ADC4-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Boosts low frequencies.</summary>
    public static readonly Guid BassBoost = new("6F64ADC5-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Simulates a surround speaker configuration.</summary>
    public static readonly Guid VirtualSurround = new("6F64ADC6-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Simulates spatial speaker playback over headphones.</summary>
    public static readonly Guid VirtualHeadphones = new("6F64ADC7-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Distributes audio to additional speakers in a playback configuration.</summary>
    public static readonly Guid SpeakerFill = new("6F64ADC8-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Compensates for the acoustic response of the listening room.</summary>
    public static readonly Guid RoomCorrection = new("6F64ADC9-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Routes low frequencies to speakers capable of reproducing them.</summary>
    public static readonly Guid BassManagement = new("6F64ADCA-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Simulates an acoustic environment.</summary>
    public static readonly Guid EnvironmentalEffects = new("6F64ADCB-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Protects speakers from conditions that could damage them.</summary>
    public static readonly Guid SpeakerProtection = new("6F64ADCC-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Compensates for speaker response characteristics.</summary>
    public static readonly Guid SpeakerCompensation = new("6F64ADCD-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Reduces the difference between quiet and loud parts of a signal.</summary>
    public static readonly Guid DynamicRangeCompression = new("6F64ADCE-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Uses directional processing for sound sources farther from the microphones.</summary>
    public static readonly Guid FarFieldBeamforming = new("6F64ADCF-8211-11E2-8C70-2C27D7F001FA");

    /// <summary>Identifies the Windows deep noise suppression effect type.</summary>
    public static readonly Guid DeepNoiseSuppression = new("6F64ADD0-8211-11E2-8C70-2C27D7F001FA");
}