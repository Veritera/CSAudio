using CSAudio.SDK.APO.Processing;

namespace CSAudio.SDK.Streams;

internal sealed record AudioStreamConnection(string EndpointId, APOStreamFormat Format);