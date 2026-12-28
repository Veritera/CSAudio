using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common.Identifiers;

// ReSharper disable InconsistentNaming
namespace CSAudio.Native;

[Flags]
public enum AudioClientStreamFlags : uint
{
    None = 0,
    Loopback = 0x00020000,
    EventCallback = 0x00040000
}

public enum AudioClientStreamOptions : uint
{
    None = 0,
    Raw = 0x1,
    MatchFormat = 0x2,
    Ambisonics = 0x4,
    PostVolumeLoopback = 0x8
}

[StructLayout(LayoutKind.Sequential)]
public struct AudioClientProperties
{
    public uint Size;
    public int IsOffload;
    public AudioStreamCategory Category;
    public AudioClientStreamOptions Options;
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioClientString)]
public unsafe partial interface IAudioClient
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int Initialize(AudioClientShareMode shareMode, uint streamFlags, long bufferDuration, long periodicity,
        WaveFormatEx* format, Guid* audioSessionGuid);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetBufferSize(out uint bufferFrameCount);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetStreamLatency(out long latency);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetCurrentPadding(out uint paddingFrameCount);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int IsFormatSupported(AudioClientShareMode shareMode, WaveFormatEx* format, WaveFormatEx** closestMatchFormat);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetMixFormat(WaveFormatEx** format);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetDevicePeriod(out long defaultDevicePeriod, out long minimumDevicePeriod);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int Start();

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int Stop();

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int Reset();

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetEventHandle(nint eventHandle);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetService(in Guid referenceId, out void* service);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioClient2String)]
public unsafe partial interface IAudioClient2 : IAudioClient
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int IsOffloadCapable(AudioStreamCategory category, [MarshalAs(UnmanagedType.Bool)] out bool isOffloadCapable);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetClientProperties(in AudioClientProperties properties);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetBufferSizeLimit(WaveFormatEx* format, [MarshalAs(UnmanagedType.Bool)] bool isEventDriven,
        out long minBufferDuration, out long maxBufferDuration);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioClient3String)]
public unsafe partial interface IAudioClient3 : IAudioClient2
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetSharedModeEnginePeriod(WaveFormatEx* format, out uint defaultPeriodInFrames,
        out uint fundamentalPeriodInFrames, out uint minPeriodInFrames, out uint maxPeriodInFrames);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetCurrentSharedModeEnginePeriod(out WaveFormatEx* format, out uint currentPeriodInFrames);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int InitializeSharedAudioStream(uint streamFlags, uint periodInFrames, WaveFormatEx* format,
        Guid* audioSessionGuid);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioRenderClientString)]
public unsafe partial interface IAudioRenderClient
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetBuffer(uint numFramesRequested, out byte* data);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int ReleaseBuffer(uint numFramesWritten, uint flags);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioCaptureClientString)]
public unsafe partial interface IAudioCaptureClient
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetBuffer(out byte* data, out uint numFramesToRead, out uint flags, out ulong devicePosition,
        out ulong qpcPosition);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int ReleaseBuffer(uint numFramesRead);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetNextPacketSize(out uint numFramesInNextPacket);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioClockString)]
public partial interface IAudioClock
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetFrequency(out ulong frequency);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetPosition(out ulong position, out ulong qpcPosition);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetCharacteristics(out uint characteristics);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioClock2String)]
public partial interface IAudioClock2
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetDevicePosition(out ulong devicePosition, out ulong qpcPosition);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioClockAdjustmentString)]
public partial interface IAudioClockAdjustment
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetSampleRate(float sampleRate);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.ISimpleAudioVolumeString)]
public unsafe partial interface ISimpleAudioVolume
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetMasterVolume(float level, Guid* eventContext);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetMasterVolume(out float level);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetMute([MarshalAs(UnmanagedType.Bool)] bool mute, Guid* eventContext);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetMute([MarshalAs(UnmanagedType.Bool)] out bool mute);
}

public enum AudioDuckingOptions : uint
{
    Default = 0,
    DoNotDuckOtherStreams = 0x1
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioClientDuckingControlString)]
public partial interface IAudioClientDuckingControl
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetDuckingOptionsForCurrentStream(AudioDuckingOptions options);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioViewManagerServiceString)]
public partial interface IAudioViewManagerService
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetAudioStreamWindow(nint hwnd);
}

public enum AudioEffectState
{
    Off = 0,
    On = 1
}

[StructLayout(LayoutKind.Sequential)]
public struct AudioEffect
{
    public Guid Id;

    /// <summary>Native 32-bit <c>BOOL</c>. A nonzero value indicates the state can be set.</summary>
    public int CanSetState;
    public AudioEffectState State;
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioEffectsChangedNotificationClientString)]
public partial interface IAudioEffectsChangedNotificationClient
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnAudioEffectsChanged();
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioEffectsManagerString)]
public unsafe partial interface IAudioEffectsManager
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int RegisterAudioEffectsChangedNotificationCallback(IAudioEffectsChangedNotificationClient client);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int UnregisterAudioEffectsChangedNotificationCallback(IAudioEffectsChangedNotificationClient client);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetAudioEffects(out AudioEffect* effects, out uint effectsCount);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetAudioEffectState(
        Guid effectId,
        AudioEffectState state);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioStreamVolumeString)]
public unsafe partial interface IAudioStreamVolume
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetChannelCount(out uint count);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetChannelVolume(uint index, float level);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetChannelVolume(uint index, out float level);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetAllVolumes(uint count, float* volumes);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetAllVolumes(uint count, float* volumes);
}

public enum AmbisonicsType : uint
{
    Full3D = 0
}

public enum AmbisonicsChannelOrdering : uint
{
    ACN = 0
}

public enum AmbisonicsNormalization : uint
{
    SN3D = 0,
    N3D = SN3D + 1
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AmbisonicsParams
{
    public uint Size;
    public uint Version;
    public AmbisonicsType Type;
    public AmbisonicsChannelOrdering ChannelOrdering;
    public AmbisonicsNormalization Normalization;
    public uint Order;
    public uint ChannelCount;
    public uint* ChannelMap;
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioAmbisonicsControlString)]
public partial interface IAudioAmbisonicsControl
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetData(in AmbisonicsParams ambisonicsParams, uint ambisonicsParamsSize);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetHeadTracking([MarshalAs(UnmanagedType.Bool)] bool enableHeadTracking);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetHeadTracking([MarshalAs(UnmanagedType.Bool)] out bool isHeadTrackingEnabled);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetRotation(float x, float y, float z, float w);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IChannelAudioVolumeString)]
public unsafe partial interface IChannelAudioVolume
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetChannelCount(out uint count);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetChannelVolume(uint index, float level, Guid* eventContext);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetChannelVolume(uint index, out float level);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetAllVolumes(uint count, float* volumes, Guid* eventContext);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetAllVolumes(uint count, float* volumes);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAcousticEchoCancellationControlString)]
public partial interface IAcousticEchoCancellationControl
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetEchoCancellationRenderEndpoint([MarshalUsing(typeof(Utf16StringMarshaller))] string? endpointId);
}