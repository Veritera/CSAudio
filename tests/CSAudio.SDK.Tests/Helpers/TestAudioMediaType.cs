using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common.AudioFormats;
using CSAudio.Common.Identifiers;
using CSAudio.Native;
using CSAudio.SDK.APO;

namespace CSAudio.SDK.Tests.Helpers;

/// <summary>
///     Managed <c>IAudioMediaType</c> that is exposed as a real COM object so that
///     <see cref="APOBase" /> can read the format through the raw vtable, exactly like the audio
///     engine does.
/// </summary>
[GeneratedComClass]
public sealed unsafe partial class TestAudioMediaType : IAudioMediaType, IDisposable
{
    public static readonly Guid SubTypeIeeeFloat = AudioSubtypes.IeeeFloat;
    public static readonly Guid SubTypePcm = AudioSubtypes.Pcm;

    private nint _formatMemory;

    public TestAudioMediaType(
        ushort channels = 2,
        uint sampleRate = 48000,
        ushort bitsPerSample = 32,
        bool isExtensible = true,
        bool isPcm = false)
    {
        int blockAlign = channels * (bitsPerSample / 8);
        bool pcm = isPcm || bitsPerSample < 32;

        _formatMemory = (nint)NativeMemory.AllocZeroed((nuint)sizeof(WaveFormatExtensible));

        WaveFormatExtensible* format = (WaveFormatExtensible*)_formatMemory;
        format->Format = new WaveFormatEx
        {
            FormatTag =
                isExtensible ? WaveFormatTags.Extensible : pcm ? WaveFormatTags.Pcm : WaveFormatTags.IeeeFloat,
            Channels = channels,
            SamplesPerSecond = sampleRate,
            AverageBytesPerSecond = sampleRate * (uint)blockAlign,
            BlockAlign = (ushort)blockAlign,
            BitsPerSample = bitsPerSample,
            Size = isExtensible ? (ushort)22 : (ushort)0
        };

        if (!isExtensible)
        {
            return;
        }

        format->Samples = new WaveFormatExtensibleSamples { ValidBitsPerSample = bitsPerSample };
        format->ChannelMask = channels == 2 ? (uint)SpeakerConfigurations.Stereo : 0u;
        format->SubFormat = pcm ? SubTypePcm : SubTypeIeeeFloat;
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
            FormatType = format->FormatTag == WaveFormatTags.Extensible
                ? ((WaveFormatExtensible*)format)->SubFormat
                : format->FormatTag == WaveFormatTags.Pcm
                    ? SubTypePcm
                    : SubTypeIeeeFloat,
            SamplesPerFrame = format->Channels,
            BytesPerSampleContainer = (uint)(format->BitsPerSample / 8),
            ValidBitsPerSample = format->BitsPerSample,
            FramesPerSecond = format->SamplesPerSecond,
            ChannelMask = (uint)SpeakerConfigurations.Stereo
        };

        return 0;
    }

    /// <summary>Creates a COM interface pointer for this media type. Release it when done.</summary>
    public nint ToUnmanagedPointer() =>
        (nint)ComInterfaceMarshaller<IAudioMediaType>.ConvertToUnmanaged(this);

    public void Dispose()
    {
        NativeMemory.Free((void*)Interlocked.Exchange(ref _formatMemory, 0));
    }
}