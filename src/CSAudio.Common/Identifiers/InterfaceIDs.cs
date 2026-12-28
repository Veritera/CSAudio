// ReSharper disable InconsistentNaming

namespace CSAudio.Common.Identifiers;

/// <summary>COM interface identifiers shared by the Windows audio SDK and interop layer.</summary>
public static class InterfaceIDs
{
    // IIDs for COM interfaces defined in the Windows audio SDK.
    /// <summary>Compile-time IID string for <c>IUnknown</c>.</summary>
    public const string IUnknownString = "00000000-0000-0000-C000-000000000046";

    /// <summary>IID of the <c>IUnknown</c> COM interface.</summary>
    public static readonly Guid IUnknown = new(IUnknownString);

    /// <summary>Compile-time IID string for <c>IClassFactory</c>.</summary>
    public const string IClassFactoryString = "00000001-0000-0000-C000-000000000046";

    /// <summary>IID of the <c>IClassFactory</c> COM interface.</summary>
    public static readonly Guid IClassFactory = new(IClassFactoryString);


    // Audio Client Interfaces
    /// <summary>Compile-time IID string for <c>IAudioClient</c>.</summary>
    public const string IAudioClientString = "1CB9AD4C-DBFA-4C32-B178-C2F568A703B2";

    /// <summary>IID of the <c>IAudioClient</c> COM interface.</summary>
    public static readonly Guid IAudioClient = new(IAudioClientString);

    /// <summary>Compile-time IID string for <c>IAudioClient2</c>.</summary>
    public const string IAudioClient2String = "726778CD-F60A-4EDA-82DE-E47610CD78AA";

    /// <summary>IID of the <c>IAudioClient2</c> COM interface.</summary>
    public static readonly Guid IAudioClient2 = new(IAudioClient2String);

    /// <summary>Compile-time IID string for <c>IAudioClient3</c>.</summary>
    public const string IAudioClient3String = "7ED4EE07-8E67-4CD4-8C1A-2B7A5987AD42";

    /// <summary>IID of the <c>IAudioClient3</c> COM interface.</summary>
    public static readonly Guid IAudioClient3 = new(IAudioClient3String);

    /// <summary>Compile-time IID string for <c>IAudioCaptureClient</c>.</summary>
    public const string IAudioCaptureClientString = "C8ADBD64-E71E-48A0-A4DE-185C395CD317";

    /// <summary>IID of the <c>IAudioCaptureClient</c> COM interface.</summary>
    public static readonly Guid IAudioCaptureClient = new(IAudioCaptureClientString);

    /// <summary>Compile-time IID string for <c>IAudioClock</c>.</summary>
    public const string IAudioClockString = "CD63314F-3FBA-4a1b-812C-EF96358728E7";

    /// <summary>IID of the <c>IAudioClock</c> COM interface.</summary>
    public static readonly Guid IAudioClock = new(IAudioClockString);

    /// <summary>Compile-time IID string for <c>IAudioClock2</c>.</summary>
    public const string IAudioClock2String = "6f49ff73-6727-49ac-a008-d98cf5e70048";

    /// <summary>IID of the <c>IAudioClock2</c> COM interface.</summary>
    public static readonly Guid IAudioClock2 = new(IAudioClock2String);

    /// <summary>Compile-time IID string for <c>IAudioClockAdjustment</c>.</summary>
    public const string IAudioClockAdjustmentString = "f6e4c0a0-46d9-4fb8-be21-57a3ef2b626c";

    /// <summary>IID of the <c>IAudioClockAdjustment</c> COM interface.</summary>
    public static readonly Guid IAudioClockAdjustment = new(IAudioClockAdjustmentString);

    /// <summary>Compile-time IID string for <c>ISimpleAudioVolume</c>.</summary>
    public const string ISimpleAudioVolumeString = "87CE5498-68D6-44E5-9215-6DA47EF883D8";

    /// <summary>IID of the <c>ISimpleAudioVolume</c> COM interface.</summary>
    public static readonly Guid ISimpleAudioVolume = new(ISimpleAudioVolumeString);

    /// <summary>Compile-time IID string for <c>IAudioClientDuckingControl</c>.</summary>
    public const string IAudioClientDuckingControlString = "C789D381-A28C-4168-B28F-D3A837924DC3";

    /// <summary>IID of the <c>IAudioClientDuckingControl</c> COM interface.</summary>
    public static readonly Guid IAudioClientDuckingControl = new(IAudioClientDuckingControlString);

    /// <summary>Compile-time IID string for <c>IAudioViewManagerService</c>.</summary>
    public const string IAudioViewManagerServiceString = "A7A7EF10-1F49-45E0-AD35-612057CC8F74";

    /// <summary>IID of the <c>IAudioViewManagerService</c> COM interface.</summary>
    public static readonly Guid IAudioViewManagerService = new(IAudioViewManagerServiceString);

    /// <summary>Compile-time IID string for <c>IAudioEffectsChangedNotificationClient</c>.</summary>
    public const string IAudioEffectsChangedNotificationClientString = "A5DED44F-3C5D-4B2B-BD1E-5DC1EE20BBF6";

    /// <summary>IID of the <c>IAudioEffectsChangedNotificationClient</c> COM interface.</summary>
    public static readonly Guid IAudioEffectsChangedNotificationClient =
        new(IAudioEffectsChangedNotificationClientString);

    /// <summary>Compile-time IID string for <c>IAudioStreamVolume</c>.</summary>
    public const string IAudioStreamVolumeString = "93014887-242D-4068-8A15-CF5E93B90FE3";

    /// <summary>IID of the <c>IAudioStreamVolume</c> COM interface.</summary>
    public static readonly Guid IAudioStreamVolume = new(IAudioStreamVolumeString);

    /// <summary>Compile-time IID string for <c>IAudioAmbisonicsControl</c>.</summary>
    public const string IAudioAmbisonicsControlString = "28724C91-DF35-4856-9F76-D6A26413F3DF";

    /// <summary>IID of the <c>IAudioAmbisonicsControl</c> COM interface.</summary>
    public static readonly Guid IAudioAmbisonicsControl = new(IAudioAmbisonicsControlString);

    /// <summary>Compile-time IID string for <c>IChannelAudioVolume</c>.</summary>
    public const string IChannelAudioVolumeString = "1C158861-B533-4B30-B1CF-E853E51C59B8";

    /// <summary>IID of the <c>IChannelAudioVolume</c> COM interface.</summary>
    public static readonly Guid IChannelAudioVolume = new(IChannelAudioVolumeString);

    /// <summary>Compile-time IID string for <c>IAudioEffectsManager</c>.</summary>
    public const string IAudioEffectsManagerString = "4460B3AE-4B44-4527-8676-7548A8ACD260";

    /// <summary>IID of the <c>IAudioEffectsManager</c> COM interface.</summary>
    public static readonly Guid IAudioEffectsManager = new(IAudioEffectsManagerString);

    /// <summary>Compile-time IID string for <c>IAudioRenderClient</c>.</summary>
    public const string IAudioRenderClientString = "F294ACFC-3146-4483-A7BF-ADDCA7C260E2";

    /// <summary>IID of the <c>IAudioRenderClient</c> COM interface.</summary>
    public static readonly Guid IAudioRenderClient = new(IAudioRenderClientString);

    /// <summary>Compile-time IID string for <c>IAcousticEchoCancellationControl</c>.</summary>
    public const string IAcousticEchoCancellationControlString = "f4ae25b5-aaa3-437d-b6b3-dbbe2d0e9549";

    /// <summary>IID of the <c>IAcousticEchoCancellationControl</c> COM interface.</summary>
    public static readonly Guid IAcousticEchoCancellationControl = new(IAcousticEchoCancellationControlString);


    /// <summary>Compile-time IID string for <c>IMMDeviceEnumerator</c>.</summary>
    public const string IMMDeviceEnumeratorString = "A95664D2-9614-4F35-A746-DE8DB63617E6";

    /// <summary>IID of the <c>IMMDeviceEnumerator</c> COM interface.</summary>
    public static readonly Guid IMMDeviceEnumerator = new(IMMDeviceEnumeratorString);


    // Audio Processing Object Interfaces
    /// <summary>Compile-time IID string for <c>IAudioProcessingObject</c>.</summary>
    public const string IAudioProcessingObjectString = "FD7F2B29-24D0-4B5C-B177-592C39F9CA10";

    /// <summary>IID of the <c>IAudioProcessingObject</c> COM interface.</summary>
    public static readonly Guid IAudioProcessingObject = new(IAudioProcessingObjectString);

    /// <summary>Compile-time IID string for <c>IAudioProcessingObjectRT</c>.</summary>
    public const string IAudioProcessingObjectRTString = "9E1D6A6D-DDBC-4E95-A4C7-AD64BA37846C";

    /// <summary>IID of the <c>IAudioProcessingObjectRT</c> COM interface.</summary>
    public static readonly Guid IAudioProcessingObjectRT = new(IAudioProcessingObjectRTString);

    /// <summary>Compile-time IID string for <c>IAudioProcessingObjectConfiguration</c>.</summary>
    public const string IAudioProcessingObjectConfigurationString = "0E5ED805-ABA6-49C3-8F9A-2B8C889C4FA8";

    /// <summary>IID of the <c>IAudioProcessingObjectConfiguration</c> COM interface.</summary>
    public static readonly Guid IAudioProcessingObjectConfiguration = new(IAudioProcessingObjectConfigurationString);


    // Audio System Effects Interfaces
    /// <summary>Compile-time IID string for <c>IAudioSystemEffects</c>.</summary>
    public const string IAudioSystemEffectsString = "5FA00F27-ADD6-499A-8A9D-6B98521FA75B";

    /// <summary>IID of the <c>IAudioSystemEffects</c> COM interface.</summary>
    public static readonly Guid IAudioSystemEffects = new(IAudioSystemEffectsString);

    /// <summary>Compile-time IID string for <c>IAudioSystemEffects2</c>.</summary>
    public const string IAudioSystemEffects2String = "BAFE99D2-7436-44CE-9E0E-4D89AFBFFF56";

    /// <summary>IID of the <c>IAudioSystemEffects2</c> COM interface.</summary>
    public static readonly Guid IAudioSystemEffects2 = new(IAudioSystemEffects2String);

    /// <summary>Compile-time IID string for <c>IAudioSystemEffects3</c>.</summary>
    public const string IAudioSystemEffects3String = "C58B31CD-FC6A-4255-BC1F-AD29BB0A4A17";

    /// <summary>IID of the <c>IAudioSystemEffects3</c> COM interface.</summary>
    public static readonly Guid IAudioSystemEffects3 = new(IAudioSystemEffects3String);

    /// <summary>Compile-time IID string for <c>IAudioDeviceModulesClient</c>.</summary>
    public const string IAudioDeviceModulesClientString = "98F37DAC-D0B6-49F5-896A-AA4D169A4C48";

    /// <summary>IID of the <c>IAudioDeviceModulesClient</c> COM interface.</summary>
    public static readonly Guid IAudioDeviceModulesClient = new(IAudioDeviceModulesClientString);


    // Audio Processing Object Notifications Interfaces
    /// <summary>Compile-time IID string for <c>IAudioProcessingObjectNotifications</c>.</summary>
    public const string IAudioProcessingObjectNotificationsString = "56B0C76F-02FD-4B21-A52E-9F8219FC86E4";

    /// <summary>IID of the <c>IAudioProcessingObjectNotifications</c> COM interface.</summary>
    public static readonly Guid IAudioProcessingObjectNotifications = new(IAudioProcessingObjectNotificationsString);
}