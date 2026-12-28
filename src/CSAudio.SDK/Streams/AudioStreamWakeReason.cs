namespace CSAudio.SDK.Streams;

internal enum AudioStreamWakeReason : uint
{
    Stop = 0,
    Refresh = 1,
    Ready = 2,
    Timeout = 258
}