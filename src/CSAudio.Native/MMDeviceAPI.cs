using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common;
using CSAudio.Common.Identifiers;

// ReSharper disable IdentifierTypo
// ReSharper disable InconsistentNaming
namespace CSAudio.Native;

[StructLayout(LayoutKind.Sequential)]
public struct DirectXAudioActivationParams
{
    public uint Size;
    public Guid AudioSessionGuid;
    public uint AudioStreamFlags;
}

public enum EndpointFormFactor
{
    RemoteNetworkDevice = 0,
    Speakers = RemoteNetworkDevice + 1,
    LineLevel = Speakers + 1,
    Headphones = LineLevel + 1,
    Microphone = Headphones + 1,
    Headset = Microphone + 1,
    Handset = Headset + 1,
    UnknownDigitalPassthrough = Handset + 1,
    SPDIF = UnknownDigitalPassthrough + 1,
    DigitalAudioDisplayDevice = SPDIF + 1,
    UnknownFormFactor = DigitalAudioDisplayDevice + 1,
    EndpointFormFactorEnumCount = UnknownFormFactor + 1
}

[GeneratedComInterface]
[Guid("7991EEC9-7E89-4D85-8390-6C703CEC60C0")]
public unsafe partial interface IMMNotificationClient
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnDeviceStateChanged(ushort* deviceId, uint newState);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnDeviceAdded(ushort* deviceId);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnDeviceRemoved(ushort* deviceId);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnDefaultDeviceChanged(DataFlow flow, Role role, ushort* defaultDeviceId);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnPropertyValueChanged(ushort* deviceId, PropertyKey key);
}

[GeneratedComInterface]
[Guid("D666063F-1587-4E43-81F1-B948E807363F")]
public unsafe partial interface IMMDevice
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int Activate(in Guid interfaceId, uint classContext, PropertyVariant* activationParams, void** requestedInterface);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OpenPropertyStore(uint storageAccessMode,
        [MarshalUsing(typeof(UniqueComInterfaceMarshaller<IPropertyStore>))] out IPropertyStore propertyStore);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetId(ushort** deviceId);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetState(uint* state);
}

[GeneratedComInterface]
[Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E")]
public unsafe partial interface IMMDeviceCollection
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetCount(uint* deviceCount);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int Item(uint deviceIndex, [MarshalUsing(typeof(UniqueComInterfaceMarshaller<IMMDevice>))] out IMMDevice device);
}

[GeneratedComInterface]
[Guid("1BE09788-6894-4089-8586-9A2A6C265AC5")]
public unsafe partial interface IMMEndpoint
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetDataFlow(DataFlow* dataFlow);
}

[GeneratedComInterface]
[Guid(InterfaceIDs.IMMDeviceEnumeratorString)]
public unsafe partial interface IMMDeviceEnumerator
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int EnumAudioEndpoints(DataFlow dataFlow, uint stateMask,
        [MarshalUsing(typeof(UniqueComInterfaceMarshaller<IMMDeviceCollection>))] out IMMDeviceCollection deviceCollection);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetDefaultAudioEndpoint(DataFlow dataFlow, Role role,
        [MarshalUsing(typeof(UniqueComInterfaceMarshaller<IMMDevice>))] out IMMDevice defaultDevice);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetDevice(ushort* deviceId, [MarshalUsing(typeof(UniqueComInterfaceMarshaller<IMMDevice>))] out IMMDevice device);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int RegisterEndpointNotificationCallback(IMMNotificationClient notificationClient);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int UnregisterEndpointNotificationCallback(IMMNotificationClient notificationClient);
}

[GeneratedComInterface]
[Guid("3B0D0EA4-D0A9-4B0E-935B-09516746FAC0")]
public unsafe partial interface IMMDeviceActivator
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int Activate(in Guid interfaceId, IMMDevice device, PropertyVariant* activationParams, void** requestedInterface);
}

[GeneratedComInterface]
[Guid("41D949AB-9862-444A-80F6-C261334DA5EB")]
public partial interface IActivationAudioInterfaceComletionHandler
{
    [return: MarshalAs(UnmanagedType.Error)]
    [PreserveSig]
    int ActivateCompleted(IActivateAudioInterfaceAsyncOperation activateOperation);
}

[GeneratedComInterface]
[Guid("72A22D78-CDE4-431D-B8CC-843A71199B6D")]
public unsafe partial interface IActivateAudioInterfaceAsyncOperation
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetActivateResult(out int activateResult, void** activatedInterface);
}

// TODO
public static unsafe partial class MMDeviceAPIExports
{
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [LibraryImport("Mmdevapi.dll", EntryPoint = "ActivateAudioInterfaceAsync")]
    [return: MarshalAs(UnmanagedType.Error)]
    public static partial int ActivateAudioInterfaceAsync(
        ushort* deviceInterfacePath,
        Guid* referenceInterfaceId,
        PropertyVariant* activationParams,
        void* completionHandler,
        void** activationOperation
    );
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct AudioExtensionParams
{
    public nint AddPageParameter;

    // IMMDevice* pEndpoint
    public void* EndpointPointer;

    // IMMDevice* pPnpInterface
    public void* InterfacePointer;

    // IMMDevice* pPnpDevnode
    public void* DevnodePointer;
}

public enum AudioSystemEffectsPropertyStoreType
{
    Default = 0,
    User = 1,
    Volatile = 2,
    EnumCount = Volatile + 1,
}

[GeneratedComInterface]
[Guid("20049D40-56D5-400E-A2EF-385599FEED49")]
public partial interface IAudioSystemEffectsPropertyChangeNotificationClient
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OnPropertyChanged(AudioSystemEffectsPropertyStoreType type, PropertyKey key);
}

[GeneratedComInterface]
[Guid("302AE7F9-D7E0-43E4-971B-1F8293613D2A")]
public partial interface IAudioSystemEffectsPropertyStore
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OpenDefaultPropertyStore(uint access, out IPropertyStore propertyStore);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OpenUserPropertyStore(uint access, out IPropertyStore propertyStore);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int OpenVolatilePropertyStore(uint access, out IPropertyStore propertyStore);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int ResetUserPropertyStore();

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int ResetVolatilePropertyStore();

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int RegisterPropertyChangeNotification(IAudioSystemEffectsPropertyChangeNotificationClient callback);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int UnregisterPropertyChangeNotification(IAudioSystemEffectsPropertyChangeNotificationClient callback);
}