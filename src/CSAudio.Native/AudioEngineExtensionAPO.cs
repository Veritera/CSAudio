using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common.Identifiers;

// ReSharper disable InconsistentNaming
namespace CSAudio.Native;

public enum AudioSystemEffectState
{
    Off = 0,
    On = Off + 1
}

[StructLayout(LayoutKind.Sequential)]
public struct AudioSystemEffect
{
    public Guid Id;

    /// <summary><c>BOOL</c>. Declared as <see cref="int" /> to keep the struct blittable.</summary>
    public int CanSetState;

    public AudioSystemEffectState State;
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioSystemEffects3String)]
public unsafe partial interface IAudioSystemEffects3 : IAudioSystemEffects2
{
    [PreserveSig]
    int GetControllableSystemEffectsList(
        AudioSystemEffect** effects,
        uint* numEffects,
        nint handleEvent);

    [PreserveSig]
    int SetAudioSystemEffectState(
        Guid effectId,
        AudioSystemEffectState state);
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct APOInitSystemEffects3
{
    public APOInitBaseStruct APOInit;
    public void* EndpointProperties;
    public void* ServiceProvider;
    public void* DeviceCollection;
    public uint SoftwareIoDeviceInCollection;
    public uint SoftwareIoConnectorIndex;
    public Guid AudioProcessingMode;

    /// <summary><c>BOOL</c>. Declared as <see cref="int" /> so the struct stays blittable.</summary>
    public int InitializeForDiscoveryOnly;
}

[StructLayout(LayoutKind.Sequential)]
public struct AcousticEchoCancellerReferenceInput
{
    public APOInitSystemEffects3 ApoInitSystemEffects;
    public APOReferenceStreamProperties StreamProperties;
}

public enum APOLogLevel
{
    Always = 0,
    Critical = 1,
    Error = 2,
    Warning = 3,
    Info = 4,
    Verbose = 5
}

[GeneratedComInterface]
[Guid("ACD65E2F-955B-4B57-B9BF-AC297BB752C9")]
public partial interface IAudioProcessingObjectRTQueueService
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetRealTimeWorkQueue(out uint workQueueId);
}

[GeneratedComInterface(Options = ComInterfaceOptions.ComObjectWrapper)]
[Guid("698f0107-1745-4708-95a5-d84478a62a65")]
public partial interface IAudioProcessingObjectLoggingService
{
    // TODO: Expose variadic ApoLog(APO_LOG_LEVEL, LPCWSTR, ...) in a way that respects the native header while fitting the SDK's design conventions.
}

public static unsafe class APOLogging
{
    /// <summary>Writes a literal UTF-16 message through a borrowed logging service pointer.</summary>
    public static void Write(nint service, APOLogLevel level, string message)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (service == 0)
        {
            throw new ArgumentNullException(nameof(service));
        }

        delegate* unmanaged[Cdecl]<nint, APOLogLevel, char*, char*, void> log =
            (delegate* unmanaged[Cdecl]<nint, APOLogLevel, char*, char*, void>)(*(nint**)service)[3];
        fixed (char* format = "%ls")
        fixed (char* value = message)
        {
            log(service, level, format, value);
        }
    }
}

public enum APONotificationType
{
    None = 0,
    EndpointVolume = 1,
    EndpointPropertyChange = 2,
    SystemEffectsPropertyChange = 3,
    EndpointVolume2 = 4,
    DeviceOrientation = 5,
    MicrophoneBoost = 6,
    AudioEnvironmentStateChange = 7
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AudioEndpointVolumeChangeNotification
{
    public void* Endpoint;
    public void* Volume;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AudioEndpointPropertyChangeNotification
{
    public void* Endpoint;
    public void* PropertyStore;
    public PropertyKey PropertyKey;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AudioSystemEffectsPropertyChangeNotification
{
    public void* Endpoint;
    public Guid PropertyStoreContext;
    public AudioSystemEffectsPropertyStoreType PropertyStoreType;
    public void* PropertyStore;
    public PropertyKey PropertyKey;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AudioVolumeNotificationData2
{
    public void* NotificationData;
    public float MasterVolumeInDb;
    public float VolumeMinInDb;
    public float VolumeMaxInDb;
    public float VolumeIncrementInDb;
    public uint Step;
    public uint StepCount;
    public float ChannelVolumesInDbStart;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AudioEndpointVolumeChangeNotification2
{
    public void* Endpoint;
    public AudioVolumeNotificationData2* Volume;
}

public enum DeviceOrientationType : uint
{
    NotRotated = 0,
    Rotated90DegreesClockwise = NotRotated + 1,
    Rotated180DegreesClockwise = Rotated90DegreesClockwise + 1,
    Rotated270DegreesClockwise = Rotated180DegreesClockwise + 1
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AudioMicrophoneBoostNotification
{
    public void* Endpoint;
    public Guid EventContext;
    public int MicrophoneBoostEnabled;
    public float LevelInDb;
    public float LevelMinInDb;
    public float LevelMaxInDb;
    public float LevelStepInDb;
    public int MuteSupported;
    public int Mute;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AudioEnvironmentStateChangeNotification
{
    public void* PropertyStore;
    public PropertyKey PropertyKey;
}

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
public struct APONotification
{
    public APONotificationType Type;
    public Payload Data;

    [ExtendedLayout(ExtendedLayoutKind.CUnion)]
    public struct Payload
    {
        public AudioEndpointVolumeChangeNotification AudioEndpointVolumeChange;
        public AudioEndpointPropertyChangeNotification AudioEndpointPropertyChange;
        public AudioSystemEffectsPropertyChangeNotification AudioSystemEffectsPropertyChange;
        public AudioEndpointVolumeChangeNotification2 AudioEndpointVolumeChange2;
        public DeviceOrientationType DeviceOrientation;
        public AudioMicrophoneBoostNotification AudioMicrophoneBoostChange;
        public AudioEnvironmentStateChangeNotification AudioEnvironmentChange;
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AudioEndpointVolumeApoNotificationDescriptor
{
    public void* Device;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AudioEndpointPropertyChangeApoNotificationDescriptor
{
    public void* Device;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AudioSystemEffectsPropertyChangeApoNotificationDescriptor
{
    public void* Device;
    public Guid PropertyStoreContext;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AudioMicrophoneBoostApoNotificationDescriptor
{
    public void* Device;
}

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
public struct APONotificationDescriptor
{
    public APONotificationType Type;
    public Payload Data;

    [ExtendedLayout(ExtendedLayoutKind.CUnion)]
    public struct Payload
    {
        public AudioEndpointVolumeApoNotificationDescriptor AudioEndpointVolume;
        public AudioEndpointPropertyChangeApoNotificationDescriptor AudioEndpointPropertyChange;
        public AudioSystemEffectsPropertyChangeApoNotificationDescriptor AudioSystemEffectsPropertyChange;
        public AudioMicrophoneBoostApoNotificationDescriptor AudioMicrophoneBoost;
    }
}

[GeneratedComInterface]
[Guid("51CBD3C4-F1F3-4D2F-A0E1-7E9C4DD0FEB3")]
public partial interface IAudioProcessingObjectPreferredFormatSupport
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetPreferredInputFormat(IAudioMediaType outputFormat,
        [MarshalAs(UnmanagedType.Interface)] out IAudioMediaType preferredFormat);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetPreferredOutputFormat(IAudioMediaType inputFormat,
        [MarshalAs(UnmanagedType.Interface)] out IAudioMediaType preferredFormat);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioProcessingObjectNotificationsString)]
public unsafe partial interface IAudioProcessingObjectNotifications
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetApoNotificationRegistrationInfo(out APONotificationDescriptor* apoNotifications, out uint count);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    void HandleNotification(APONotification* apoNotification);
}

[GeneratedComInterface]
[Guid("ca2cfbde-a9d6-4eb0-bc95-c4d026b380f0")]
public unsafe partial interface IAudioProcessingObjectNotifications2 : IAudioProcessingObjectNotifications
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetAPONotificationRegistrationInfo2(APONotificationType maxAPONotificationTypeSupported,
        out APONotificationDescriptor* apoNotifications, out uint count);
}