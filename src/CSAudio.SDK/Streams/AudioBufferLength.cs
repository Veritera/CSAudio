using CSAudio.SDK.APO.Processing;

namespace CSAudio.SDK.Streams;

internal static class AudioBufferLength
{
    internal static unsafe int Get<T>(uint frames, in APOStreamFormat format, uint samplesPerFrame) where T : unmanaged
    {
        uint elements = samplesPerFrame == 0 ? format.Channels : samplesPerFrame;

        if ((ulong)elements * (uint)sizeof(T) != format.BlockAlign)
        {
            throw new ArgumentException(
                "The element type and elements per frame must match the format's block alignment.",
                nameof(samplesPerFrame));
        }

        return checked((int)((ulong)frames * elements));
    }
}