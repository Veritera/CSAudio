using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace CSAudio.Native;

public enum AudioStateMonitorSoundLevel
{
    Muted = 0,
    Low = 1,
    Full = 2
}

[UnmanagedFunctionPointer(CallingConvention.StdCall)]
public unsafe delegate void AudioStateMonitorCallback(
    void* audioStateMonitor,
    void* context
);

[GeneratedComInterface]
[Guid("63BD8738-E30D-4C77-BF5C-834E87C657E2")]
public unsafe partial interface IAudioStateMonitor
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int RegisterCallback(
        nint callback,
        void* context,
        out long registration);

    [PreserveSig]
    void UnregisterCallback(long registration);

    [PreserveSig]
    AudioStateMonitorSoundLevel GetSoundLevel();
}