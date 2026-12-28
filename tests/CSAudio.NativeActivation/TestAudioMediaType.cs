using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common.AudioFormats;
using CSAudio.Common.Identifiers;
using CSAudio.Native;

namespace CSAudio.NativeActivation;

/// <summary>
///     Minimal managed implementation of <c>IAudioMediaType</c> that is exposed to the APO
///     under test as a real COM object. The audio engine passes media types into
///     <c>LockForProcess</c> and the format negotiation methods, so a native activation test
///     needs a real implementation to exercise those code paths.
/// </summary>
[GeneratedComClass]
public sealed unsafe partial class TestAudioMediaType : IAudioMediaType, IDisposable
{
    private nint _formatMemory;

    public TestAudioMediaType(ushort channels, uint sampleRate, ushort bitsPerSample)
    {
        int blockAlign = channels * (bitsPerSample / 8);

        WaveFormatExtensible format = new()
        {
            Format = new WaveFormatEx
            {
                FormatTag = WaveFormatTags.Extensible,
                Channels = channels,
                SamplesPerSecond = sampleRate,
                AverageBytesPerSecond = sampleRate * (uint)blockAlign,
                BlockAlign = (ushort)blockAlign,
                BitsPerSample = bitsPerSample,
                Size = 22
            },
            Samples = new WaveFormatExtensibleSamples { ValidBitsPerSample = bitsPerSample },
            ChannelMask = channels == 2 ? (uint)SpeakerConfigurations.Stereo : 0u,
            SubFormat = AudioSubtypes.IeeeFloat
        };

        _formatMemory = (nint)NativeMemory.Alloc((nuint)sizeof(WaveFormatExtensible));
        *(WaveFormatExtensible*)_formatMemory = format;
    }

    public int IsCompressedFormat(out int compressed)
    {
        compressed = 0;
        return 0;
    }

    public int IsEqual(IAudioMediaType audioType, out uint flags)
    {
        flags = 0;
        return 0;
    }

    public WaveFormatEx* GetAudioFormat() => (WaveFormatEx*)_formatMemory;

    public int GetUncompressedAudioFormat(out UncompressedAudioFormat uncompressedAudioFormat)
    {
        WaveFormatEx* format = GetAudioFormat();

        uncompressedAudioFormat = new UncompressedAudioFormat
        {
            FormatType = AudioSubtypes.IeeeFloat,
            SamplesPerFrame = format->Channels,
            BytesPerSampleContainer = (uint)(format->BitsPerSample / 8),
            ValidBitsPerSample = format->BitsPerSample,
            FramesPerSecond = format->SamplesPerSecond,
            ChannelMask = (uint)SpeakerConfigurations.Stereo
        };

        return 0;
    }

    public void Dispose()
    {
        NativeMemory.Free((void*)Interlocked.Exchange(ref _formatMemory, 0));
    }
}