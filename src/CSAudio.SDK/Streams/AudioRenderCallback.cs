using JetBrains.Annotations;

namespace CSAudio.SDK.Streams;

/// <summary>Fills an entire render buffer and returns true, or returns false to play silence for that buffer.</summary>
/// <remarks>Runs on the audio thread. Keep the callback short and allocation-free.</remarks>
[PublicAPI]
public delegate bool AudioRenderCallback(scoped AudioRenderFrame frame);