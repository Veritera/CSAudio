using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common;
using CSAudio.Native;
using CSAudio.SDK.Interop;

namespace CSAudio.SDK.Endpoints;

[GeneratedComClass]
internal sealed unsafe partial class AudioEndpointNotificationClient(AudioDeviceEnumerator owner)
    : IMMNotificationClient
{
    public int OnDeviceStateChanged(ushort* deviceId, uint newState) =>
        Queue(AudioEndpointChangeKind.StateChanged, deviceId, state: (DeviceState)newState);

    public int OnDeviceAdded(ushort* deviceId) => Queue(AudioEndpointChangeKind.Added, deviceId);

    public int OnDeviceRemoved(ushort* deviceId) => Queue(AudioEndpointChangeKind.Removed, deviceId);

    public int OnDefaultDeviceChanged(DataFlow flow, Role role, ushort* defaultDeviceId) =>
        Queue(AudioEndpointChangeKind.DefaultChanged, defaultDeviceId, flow, role);

    public int OnPropertyValueChanged(ushort* deviceId, PropertyKey key) =>
        Queue(AudioEndpointChangeKind.PropertyChanged, deviceId,
            property: new AudioEndpointPropertyKey(key.FormatId, key.Pid));

    private int Queue(AudioEndpointChangeKind kind, ushort* id, DataFlow? flow = null, Role? role = null,
        DeviceState? state = null, AudioEndpointPropertyKey? property = null)
    {
        try
        {
            AudioEndpointChange change = new(kind, id == null ? null : new string((char*)id),
                flow, role, state, property);
            return ThreadPool.UnsafeQueueUserWorkItem(static item => item.Owner.Dispatch(item.Change),
                (Owner: owner, Change: change), preferLocal: false)
                ? HResults.S_OK
                : HResults.E_FAIL;
        }
        catch (OutOfMemoryException)
        {
            return HResults.E_OUTOFMEMORY;
        }
        catch
        {
            return HResults.E_FAIL;
        }
    }
}