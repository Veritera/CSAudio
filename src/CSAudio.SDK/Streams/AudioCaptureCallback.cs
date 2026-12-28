using JetBrains.Annotations;

namespace CSAudio.SDK.Streams;

/// <summary>Receives one packet on the audio thread. Keep this callback short and allocation-free.</summary>
[PublicAPI]
public delegate void AudioCaptureCallback(scoped AudioCaptureFrame frame);