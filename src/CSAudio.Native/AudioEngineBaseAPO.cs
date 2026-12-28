using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common.Identifiers;

// ReSharper disable InconsistentNaming
namespace CSAudio.Native;

public enum AudioConnectionBufferType
{
    Allocated = 0,
    External = 1,
    Dependant = 2
}

[StructLayout(LayoutKind.Sequential)]
public struct APOConnectionDescriptor
{
    public AudioConnectionBufferType Type;
    public nuint Buffer;
    public uint MaxFrameCount;
    public nint Format;
    public uint Signature;
}

/// <summary>
///     Signatures used to tag the APO connection structures (see <c>AudioAPOTypes.h</c>).
/// </summary>
public static class APOConnectionSignature
{
    public const uint Descriptor = 0x41434453;
    public const uint Property = 0x41435053;
    public const uint PropertyV2 = 0x41435032;
}

[Flags]
public enum APOFlag
{
    None = 0,
    Inplace = 0x1,
    SamplePerFrameMustMatch = 0x2,
    FramesPerSecondMustMatch = 0x4,
    BitPerSampleMustMatch = 0x8,
    Mixer = 0x10,
    Default = SamplePerFrameMustMatch | FramesPerSecondMustMatch | BitPerSampleMustMatch
}

[StructLayout(LayoutKind.Sequential, Pack = 8, CharSet = CharSet.Unicode)]
public unsafe struct APORegistrationProperties
{
    public Guid ClassId;
    public APOFlag Flags;
    public fixed ushort FriendlyName[256];
    public fixed ushort CopyrightInfo[256];
    public uint MajorVersion;
    public uint MinorVersion;
    public uint MinInputConnections;
    public uint MaxInputConnections;
    public uint MinOutputConnections;
    public uint MaxOutputConnections;
    public uint MaxInstances;
    public uint APOInterfaceCount;
    public Guid APOInterfaceStart;
}

[StructLayout(LayoutKind.Sequential)]
public struct APOInitBaseStruct
{
    public uint Size;
    public Guid ClassId;
}

public enum AudioFlowType
{
    Pull = 0,
    Push = 1
}

public enum AudioConstriction : uint
{
    /// <summary>
    /// No constriction is applied. The audio stream plays at full original quality.
    /// </summary>
    Off = 0,

    /// <summary>
    /// The audio stream is constricted/downsampled to a maximum of 48 kHz, 16-bit.
    /// </summary>
    Format48_16 = Off + 1,

    /// <summary>
    /// The audio stream is constricted/downsampled to a maximum of 44.1 kHz, 16-bit (CD Quality).
    /// </summary>
    Format44_16 = Format48_16 + 1,

    /// <summary>
    /// The audio stream is heavily constricted to a maximum of 14.112 kHz, 14-bit.
    /// </summary>
    Format14_14 = Format44_16 + 1,

    /// <summary>
    /// The audio stream is completely muted due to constriction restrictions.
    /// </summary>
    Mute = Format14_14 + 1
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioProcessingObjectRTString)]
public unsafe partial interface IAudioProcessingObjectRT
{
    [PreserveSig]
    void APOProcess(
        uint inputConnectionCount,
        APOConnectionProperty** inputConnections,
        uint outputConnectionCount,
        APOConnectionProperty** outputConnections);

    [PreserveSig]
    uint CalcInputFrames(uint outputFormatCount);

    [PreserveSig]
    uint CalcOutputFrames(uint inputFrameCount);
}

[GeneratedComInterface]
[Guid("7ba1db8f-78ad-49cd-9591-f79d80a17c81")]
public partial interface IAudioProcessingObjectVBR
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int CalcMaxInputFrames(uint maxOutputFrameCount, out uint inputFrameCount);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int CalcMaxOutputFrames(uint maxInputFrameCount, out uint outputFrameCount);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioProcessingObjectConfigurationString)]
public unsafe partial interface IAudioProcessingObjectConfiguration
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int LockForProcess(uint inputConnectionCount, APOConnectionDescriptor** inputConnections,
        uint outputConnectionCount, APOConnectionDescriptor** outputConnections);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int UnlockForProcess();
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioProcessingObjectString)]
public unsafe partial interface IAudioProcessingObject
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int Reset();

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetLatency(out long time);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetRegistrationProperties(out APORegistrationProperties* props);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int Initialize(uint dataSize, byte* data);

    [PreserveSig]
    int IsInputFormatSupported(
        nint oppositeFormat,
        nint requestedInputFormat,
        nint* supportedInputFormat);

    [PreserveSig]
    int IsOutputFormatSupported(
        nint oppositeFormat,
        nint requestedOutputFormat,
        nint* supportedOutputFormat);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetInputChannelCount(out uint channelCount);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioDeviceModulesClientString)]
public unsafe partial interface IAudioDeviceModulesClient
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetAudioDeviceModulesManager(void* audioDeviceModulesManager);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioSystemEffectsString)]
public partial interface IAudioSystemEffects;

[GeneratedComInterface]
[Guid(InterfaceIDs.IAudioSystemEffects2String)]
public unsafe partial interface IAudioSystemEffects2 : IAudioSystemEffects
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetEffectsList(out Guid* effectsIds, out uint effectCount, nint eventHandle);
}

[GeneratedComInterface]
[Guid("B1176E34-BB7F-4f05-BEBD-1B18A534E097")]
public unsafe partial interface IAudioSystemEffectsCustomFormats
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetFormatCount(out uint formats);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetFormat(uint formatIndex, out IAudioMediaType? formatType);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetFormatRepresentation(uint formatIndex, out char* formatRepresentation);
}

[GeneratedComInterface]
[Guid("4CEB0AAB-FA19-48ED-A857-87771AE1B768")]
public unsafe partial interface IAPOAuxiliaryInputConfiguration
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int AddAuxiliaryInput(
        uint inputId,
        uint dataSize,
        byte* data,
        APOConnectionDescriptor* inputConnection
    );

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int RemoveAuxiliaryInput(uint inputId);

    [PreserveSig]
    int IsInputFormatSupported(IAudioMediaType? requestedInputFormat,
        out IAudioMediaType? supportedInputFormat);
}

[GeneratedComInterface]
[Guid("F851809C-C177-49A0-B1B2-B66F017943AB")]
public unsafe partial interface IAPOAuxiliaryInputRT
{
    [PreserveSig]
    void AcceptInput(uint inputId, APOConnectionProperty* inputConnection);
}

[GeneratedComInterface]
[Guid("25385759-3236-4101-A943-25693DFB5D2D")]
public partial interface IAPOAcousticEchoCancellation
{
}

public enum APOReferenceStreamProperties
{
    None = 0,
    PostVolumeLoopback = 0x1
}

[GeneratedComInterface]
[Guid("F235855F-F06D-45B3-A63F-EE4B71509DC2")]
public partial interface IAPOAcousticEchoCancellation2 : IAPOAcousticEchoCancellation
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetDesiredReferenceStreamProperties(out APOReferenceStreamProperties properties);
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct APOInitSystemEffects
{
    public APOInitBaseStruct APOInit;
    public void* APOEndpointProperties;
    public void* APOSystemEffectsProperties;
    public void* Reserved;
    public void* DeviceCollection;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct APOInitSystemEffects2
{
    public APOInitBaseStruct APOInit;
    public void* APOEndpointProperties;
    public void* APOSystemEffectsProperties;
    public void* Reserved;
    public void* DeviceCollection;
    public uint SoftwareIODeviceCollection;
    public uint SoftwareIOConnectorIndex;
    public Guid AudioProcessingMode;
    public uint InitializeForDiscoveryOnly;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AudioFXExtensionParams
{
    public nint AddPageParameter;
    public ushort* EndpointId;
    public void* FxProperties;
}

public static class AudioPropertyKeys
{
    public static readonly Guid FXEffectPackSchemaV1 = new("7abf23d9-727e-4d0b-86a3-dd501d260001");

    public static class FXGroup
    {
        public static readonly PropertyKey Association = new(PropertySetIDs.AudioEffects, 0);
        public static readonly PropertyKey PreMixEffectClassId = new(PropertySetIDs.AudioEffects, 1);
        public static readonly PropertyKey PostMixEffectClassId = new(PropertySetIDs.AudioEffects, 2);
        public static readonly PropertyKey UserInterfaceClassId = new(PropertySetIDs.AudioEffects, 3);
        public static readonly PropertyKey FriendlyName = new(PropertySetIDs.AudioEffects, 4);
        public static readonly PropertyKey StreamEffectClassId = new(PropertySetIDs.AudioEffects, 5);
        public static readonly PropertyKey ModeEffectClassId = new(PropertySetIDs.AudioEffects, 6);
        public static readonly PropertyKey EndpointEffectClassId = new(PropertySetIDs.AudioEffects, 7);
        public static readonly PropertyKey KeywordDetectorStreamEffectClassId = new(PropertySetIDs.AudioEffects, 8);
        public static readonly PropertyKey KeywordDetectorModeEffectClassId = new(PropertySetIDs.AudioEffects, 9);
        public static readonly PropertyKey KeywordDetectorEndpointEffectClassId = new(PropertySetIDs.AudioEffects, 10);
        public static readonly PropertyKey OffloadStreamEffectClassId = new(PropertySetIDs.AudioEffects, 11);
        public static readonly PropertyKey OffloadModeEffectClassId = new(PropertySetIDs.AudioEffects, 12);

        public static readonly PropertyKey SupportAppLauncher = new(PropertySetIDs.AudioEffects, 21);
        public static readonly PropertyKey SupportedFormats = new(PropertySetIDs.AudioEffects, 22);
        public static readonly PropertyKey Enumerator = new(PropertySetIDs.AudioEffects, 23);
        public static readonly PropertyKey VersionMajor = new(PropertySetIDs.AudioEffects, 24);
        public static readonly PropertyKey VersionMinor = new(PropertySetIDs.AudioEffects, 25);
        public static readonly PropertyKey Author = new(PropertySetIDs.AudioEffects, 26);
        public static readonly PropertyKey ObjectId = new(PropertySetIDs.AudioEffects, 27);
        public static readonly PropertyKey State = new(PropertySetIDs.AudioEffects, 28);
        public static readonly PropertyKey EffectPackSchema_Version = new(PropertySetIDs.AudioEffects, 29);
        public static readonly PropertyKey ApplyToBluetooth = new(PropertySetIDs.AudioEffects, 30);
        public static readonly PropertyKey ApplyToUsb = new(PropertySetIDs.AudioEffects, 31);
        public static readonly PropertyKey ApplyToRender = new(PropertySetIDs.AudioEffects, 32);
        public static readonly PropertyKey ApplyToCapture = new(PropertySetIDs.AudioEffects, 33);
        public static readonly PropertyKey RequestSetAsDefault = new(PropertySetIDs.AudioEffects, 34);
        public static readonly PropertyKey RequestSetAsDefaultPriority = new(PropertySetIDs.AudioEffects, 35);
        public static readonly PropertyKey OEMPreferredEffectPackId = new(PropertySetIDs.AudioEffects, 36);
    }

    public static class CompositeFXGroup
    {
        public static readonly PropertyKey StreamEffectClassId = new(PropertySetIDs.AudioEffects, 13);
        public static readonly PropertyKey ModeEffectClassId = new(PropertySetIDs.AudioEffects, 14);
        public static readonly PropertyKey EndpointEffectClassId = new(PropertySetIDs.AudioEffects, 15);
        public static readonly PropertyKey KeywordDetectorStreamEffectClassId = new(PropertySetIDs.AudioEffects, 16);
        public static readonly PropertyKey KeywordDetectorModeEffectClassId = new(PropertySetIDs.AudioEffects, 17);
        public static readonly PropertyKey KeywordDetectorEndpointEffectClassId = new(PropertySetIDs.AudioEffects, 18);
        public static readonly PropertyKey OffloadStreamEffectClassId = new(PropertySetIDs.AudioEffects, 19);
        public static readonly PropertyKey OffloadModeEffectClassId = new(PropertySetIDs.AudioEffects, 20);
    }

    public static class StreamingModeGroup
    {
        public static readonly PropertyKey SFXProcessingModesSupportedForStreaming =
            new(PropertySetIDs.AudioEffectProcessingModes, 5);

        public static readonly PropertyKey MFXProcessingModesSupportedForStreaming =
            new(PropertySetIDs.AudioEffectProcessingModes, 6);

        public static readonly PropertyKey EFXProcessingModesSupportedForStreaming =
            new(PropertySetIDs.AudioEffectProcessingModes, 7);

        public static readonly PropertyKey SFXKeywordDetectorProcessingModesSupportedForStreaming =
            new(PropertySetIDs.AudioEffectProcessingModes, 8);

        public static readonly PropertyKey MFXKeywordDetectorProcessingModesSupportedForStreaming =
            new(PropertySetIDs.AudioEffectProcessingModes, 9);

        public static readonly PropertyKey EFXKeywordDetectorProcessingModesSupportedForStreaming =
            new(PropertySetIDs.AudioEffectProcessingModes, 10);

        public static readonly PropertyKey SFXOffloadProcessingModesSupportedForStreaming =
            new(PropertySetIDs.AudioEffectProcessingModes, 11);

        public static readonly PropertyKey MFXOffloadProcessingModesSupportedForStreaming =
            new(PropertySetIDs.AudioEffectProcessingModes, 12);

        public static readonly PropertyKey APOSWFallback_ProcessingModes =
            new(PropertySetIDs.AudioEffectProcessingModes, 13);
    }
}