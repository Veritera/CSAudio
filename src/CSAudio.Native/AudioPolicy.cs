using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

// ReSharper disable IdentifierTypo
namespace CSAudio.Native;

public enum AudioSessionDisconnectReason
{
    DeviceRemoval = 0,
    ServerShutdown = DeviceRemoval + 1,
    FormatChanged = ServerShutdown + 1,
    SessionLogoff = FormatChanged + 1,
    SessionDisconnected = SessionLogoff + 1,
    ExclusiveModeOverride = SessionDisconnected + 1
}

[GeneratedComInterface]
[Guid("24918ACC-64B3-37C1-8CA9-74A66E9957A8")]
public unsafe partial interface IAudioSessionEvents
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnDisplayNameChanged([MarshalUsing(typeof(Utf16StringMarshaller))] string newDisplayName, Guid* eventContext);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnIconPathChanged([MarshalUsing(typeof(Utf16StringMarshaller))] string newIconPath, Guid* eventContext);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnSimpleVolumeChanged(float newVolume, [MarshalAs(UnmanagedType.Bool)] bool newMute, Guid* eventContext);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnChannelVolumeChanged(uint channelCount, float* newChannelVolumeArray, uint changedChannel,
        Guid* eventContext);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnGroupingParamChanged(in Guid newGroupingParam, Guid* eventContext);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnStateChanged(AudioSessionState newState);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnSessionDisconnected(AudioSessionDisconnectReason disconnectReason);
}

[GeneratedComInterface]
[Guid("F4B1A599-7266-4319-A8CA-E70ACB11E8CD")]
public unsafe partial interface IAudioSessionControl
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetState(out AudioSessionState state);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetDisplayName(out char* displayName);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetDisplayName([MarshalUsing(typeof(Utf16StringMarshaller))] string displayName, Guid* eventContext);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetIconPath(out char* iconPath);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetIconPath([MarshalUsing(typeof(Utf16StringMarshaller))] string iconPath, Guid* eventContext);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetGroupingParam(out Guid groupingParam);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetGroupingParam(in Guid groupingParam, Guid* eventContext);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int RegisterAudioSessionNotification(IAudioSessionEvents client);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int UnregisterAudioSessionNotification(IAudioSessionEvents client);
}

[GeneratedComInterface]
[Guid("bfb7ff88-7239-4fc9-8fa2-07c950be9c6d")]
public partial interface IAudioSessionControl2 : IAudioSessionControl
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetSessionIdentifier([MarshalUsing(typeof(Utf16StringMarshaller))] out string sessionIdentifier);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetSessionInstanceIdentifier(
        [MarshalUsing(typeof(Utf16StringMarshaller))]
        out string sessionInstanceIdentifier);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetProcessId(out uint processId);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int IsSystemSoundsSession();

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetDuckingPreference([MarshalAs(UnmanagedType.Bool)] bool duckingEnabled);
}

[GeneratedComInterface]
[Guid("BFA971F1-4D5E-40BB-935E-967039BFBEE4")]
public partial interface IAudioSessionManager
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetAudioSessionControl(in Guid audioSessionGuid, uint streamFlags,
        out IAudioSessionControl sessionControl);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetSimpleAudioVolume(in Guid audioSessionGuid, [MarshalAs(UnmanagedType.Bool)] bool crossProcessSession,
        out ISimpleAudioVolume audioVolume);
}

[GeneratedComInterface]
[Guid("C3B284D4-6D39-4359-B3CF-B56DDB3BB39C")]
public partial interface IAudioVolumeDuckNotification
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnVolumeDuckNotification([MarshalUsing(typeof(Utf16StringMarshaller))] string sessionId,
        uint countCommunicationSessions);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnVolumeUnduckNotification([MarshalUsing(typeof(Utf16StringMarshaller))] string sessionId);
}

[GeneratedComInterface]
[Guid("641DD20B-4D41-49CC-ABA3-174B9477BB08")]
public partial interface IAudioSessionNotification
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnSessionCreated(IAudioSessionControl newSession);
}

[GeneratedComInterface]
[Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8")]
public partial interface IAudioSessionEnumerator
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetCount(out int sessionCount);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetSession(int sessionCount, out IAudioSessionControl session);
}

[GeneratedComInterface]
[Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F")]
public partial interface IAudioSessionManager2 : IAudioSessionManager
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetSessionEnumerator(out IAudioSessionEnumerator sessionEnumerator);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int RegisterSessionNotification(IAudioSessionNotification sessionNotification);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int UnregisterSessionNotification(IAudioSessionNotification sessionNotification);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int RegisterDuckNotification([MarshalUsing(typeof(Utf16StringMarshaller))] string? sessionId,
        IAudioVolumeDuckNotification duckNotification);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int UnregisterDuckNotification(IAudioVolumeDuckNotification duckNotification);
}