using CSAudio.Common.AudioFormats;
using CSAudio.Common.Identifiers;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace CSAudio.Native;

[StructLayout(LayoutKind.Sequential)]
public struct UncompressedAudioFormat
{
    public Guid FormatType;
    public uint SamplesPerFrame;
    public uint BytesPerSampleContainer;
    public uint ValidBitsPerSample;
    public float FramesPerSecond;
    public uint ChannelMask;
}

[GeneratedComInterface]
[Guid("4E997F73-B71F-4798-873B-ED7DFCF15B4D")]
public unsafe partial interface IAudioMediaType
{
    [PreserveSig]
    int IsCompressedFormat(out int compressed);

    [PreserveSig]
    int IsEqual(IAudioMediaType audioType, out uint flags);

    /// <summary>
    ///     Returns a pointer to the <c>WAVEFORMATEX</c> structure that describes the
    ///     format type. The memory is owned by the audio engine and stays valid for the
    ///     lifetime of the media type instance - it must not be freed by the caller.
    /// </summary>
    [PreserveSig]
    WaveFormatEx* GetAudioFormat();

    [PreserveSig]
    int GetUncompressedAudioFormat(out UncompressedAudioFormat uncompressedAudioFormat);
}

public static class AudioMediaTypeConstants
{
    public const uint AUDIOMEDIATYPE_EQUAL_FORMAT_TYPES = 0x00000002;
    public const uint AUDIOMEDIATYPE_EQUAL_FORMAT_DATA = 0x00000004;
    public const uint AUDIOMEDIATYPE_EQUAL_FORMAT_USER_DATA = 0x00000008;
}

public static unsafe partial class AudioMediaTypeFactory
{
    private const ushort ExtensibleSize = 22;

    public static int CreateAudioMediaType(
        WaveFormatEx* audioFormat,
        uint audioFormatSize,
        nint* iAudioMediaType)
    {
        if (iAudioMediaType == null)
        {
            return unchecked((int)0x80004003);
        }

        *iAudioMediaType = nint.Zero;

        if (audioFormat == null)
        {
            return unchecked((int)0x80004003);
        }

        if (audioFormatSize < sizeof(WaveFormatEx))
        {
            return unchecked((int)0x80070057);
        }

        int formatSize = sizeof(WaveFormatEx) + audioFormat->Size;

        if (audioFormatSize < formatSize ||
            (audioFormat->FormatTag == WaveFormatTags.Extensible && audioFormat->Size < ExtensibleSize))
        {
            return unchecked((int)0x80070057);
        }

        try
        {
            ManagedAudioMediaType mediaType = new(new ReadOnlySpan<byte>(audioFormat, formatSize));
            *iAudioMediaType = (nint)ComInterfaceMarshaller<IAudioMediaType>.ConvertToUnmanaged(mediaType);
            return 0;
        }
        catch (OutOfMemoryException)
        {
            return unchecked((int)0x8007000E);
        }
    }

    public static int CreateAudioMediaTypeFromUncompressedAudioFormat(
        UncompressedAudioFormat* uncompressedAudioFormat,
        nint* iAudioMediaType)
    {
        if (iAudioMediaType == null)
        {
            return unchecked((int)0x80004003);
        }

        *iAudioMediaType = nint.Zero;

        if (uncompressedAudioFormat == null)
        {
            return unchecked((int)0x80004003);
        }

        UncompressedAudioFormat format = *uncompressedAudioFormat;

        if (format.SamplesPerFrame is 0 or > ushort.MaxValue ||
            format.BytesPerSampleContainer is 0 or > ushort.MaxValue / 8 ||
            format.ValidBitsPerSample is 0 || format.ValidBitsPerSample > format.BytesPerSampleContainer * 8 ||
            !float.IsFinite(format.FramesPerSecond) || format.FramesPerSecond < 1 ||
            (double)format.FramesPerSecond > uint.MaxValue)
        {
            return unchecked((int)0x80070057);
        }

        uint blockAlign = format.SamplesPerFrame * format.BytesPerSampleContainer;
        uint sampleRate = (uint)format.FramesPerSecond;
        ulong bytesPerSecond = (ulong)sampleRate * blockAlign;

        if (blockAlign > ushort.MaxValue || bytesPerSecond > uint.MaxValue)
        {
            return unchecked((int)0x80070057);
        }

        WaveFormatExtensible wfx = default;
        wfx.Format.FormatTag = WaveFormatTags.Extensible;
        wfx.Format.Channels = (ushort)format.SamplesPerFrame;
        wfx.Format.SamplesPerSecond = sampleRate;
        wfx.Format.BitsPerSample = (ushort)(format.BytesPerSampleContainer * 8);
        wfx.Format.BlockAlign = (ushort)blockAlign;
        wfx.Format.AverageBytesPerSecond = (uint)bytesPerSecond;
        wfx.Format.Size = ExtensibleSize;

        wfx.Samples.ValidBitsPerSample = (ushort)format.ValidBitsPerSample;
        wfx.ChannelMask = format.ChannelMask;
        wfx.SubFormat = format.FormatType;

        return CreateAudioMediaType((WaveFormatEx*)&wfx, (uint)sizeof(WaveFormatExtensible), iAudioMediaType);
    }

    [GeneratedComClass]
    private sealed partial class ManagedAudioMediaType : IAudioMediaType
    {
        private readonly WaveFormatEx* _format;

        public ManagedAudioMediaType(ReadOnlySpan<byte> format)
        {
            _format = (WaveFormatEx*)NativeMemory.Alloc((nuint)format.Length);
            format.CopyTo(new Span<byte>(_format, format.Length));
        }

        ~ManagedAudioMediaType() => NativeMemory.Free(_format);

        public int IsCompressedFormat(out int compressed)
        {
            Guid subtype = GetSubtype(_format);
            compressed = subtype == AudioSubtypes.Pcm || subtype == AudioSubtypes.IeeeFloat ? 0 : 1;
            return 0;
        }

        public int IsEqual(IAudioMediaType? audioType, out uint flags)
        {
            flags = 0;

            if (audioType == null)
            {
                return unchecked((int)0x80070057);
            }

            WaveFormatEx* other = audioType.GetAudioFormat();

            if (other == null || (other->FormatTag == WaveFormatTags.Extensible && other->Size < ExtensibleSize))
            {
                return unchecked((int)0x80070057);
            }

            if (GetSubtype(_format) == GetSubtype(other))
            {
                flags |= AudioMediaTypeConstants.AUDIOMEDIATYPE_EQUAL_FORMAT_TYPES;
            }

            if (_format->Channels == other->Channels && _format->SamplesPerSecond == other->SamplesPerSecond &&
                _format->AverageBytesPerSecond == other->AverageBytesPerSecond &&
                _format->BlockAlign == other->BlockAlign && _format->BitsPerSample == other->BitsPerSample)
            {
                flags |= AudioMediaTypeConstants.AUDIOMEDIATYPE_EQUAL_FORMAT_DATA;
            }

            if (new ReadOnlySpan<byte>(_format + 1, _format->Size)
                .SequenceEqual(new ReadOnlySpan<byte>(other + 1, other->Size)))
            {
                flags |= AudioMediaTypeConstants.AUDIOMEDIATYPE_EQUAL_FORMAT_USER_DATA;
            }

            GC.KeepAlive(audioType);
            return flags == (AudioMediaTypeConstants.AUDIOMEDIATYPE_EQUAL_FORMAT_TYPES |
                             AudioMediaTypeConstants.AUDIOMEDIATYPE_EQUAL_FORMAT_DATA |
                             AudioMediaTypeConstants.AUDIOMEDIATYPE_EQUAL_FORMAT_USER_DATA)
                ? 0
                : 1;
        }

        public WaveFormatEx* GetAudioFormat() => _format;

        public int GetUncompressedAudioFormat(out UncompressedAudioFormat uncompressedAudioFormat)
        {
            bool extensible = _format->FormatTag == WaveFormatTags.Extensible;
            WaveFormatExtensible* extended = (WaveFormatExtensible*)_format;
            uncompressedAudioFormat = new UncompressedAudioFormat
            {
                FormatType = GetSubtype(_format),
                SamplesPerFrame = _format->Channels,
                BytesPerSampleContainer = (uint)(_format->BitsPerSample + 7) / 8,
                ValidBitsPerSample = extensible ? extended->Samples.ValidBitsPerSample : _format->BitsPerSample,
                FramesPerSecond = _format->SamplesPerSecond,
                ChannelMask = extensible ? extended->ChannelMask : 0
            };
            return 0;
        }

        private static Guid GetSubtype(WaveFormatEx* format) =>
            format->FormatTag == WaveFormatTags.Extensible
                ? ((WaveFormatExtensible*)format)->SubFormat
                : WaveSubtype(format->FormatTag);

        private static Guid WaveSubtype(ushort tag) =>
            new(tag, 0, 0x0010, 0x80, 0, 0, 0xAA, 0, 0x38, 0x9B, 0x71);
    }
}