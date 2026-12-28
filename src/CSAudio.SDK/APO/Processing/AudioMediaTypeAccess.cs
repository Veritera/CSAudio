using CSAudio.Common.AudioFormats;
using CSAudio.Common.Identifiers;
using CSAudio.Native.AudioFormats;
using JetBrains.Annotations;

namespace CSAudio.SDK.APO.Processing;

/// <summary>
///     Reads format information from an <c>IAudioMediaType</c> pointer and manages the COM
///     reference count of such a pointer.
/// </summary>
/// <remarks>
///     The vtable is accessed directly instead of going through a managed COM wrapper. The exact
///     ABI is <c>IAudioMediaTypeVtbl</c>: <c>QueryInterface(0) AddRef(1) Release(2)
///     IsCompressedFormat(3) IsEqual(4) GetAudioFormat(5) GetUncompressedAudioFormat(6)</c>.
/// </remarks>
[PublicAPI]
public static unsafe class AudioMediaTypeAccess
{
    /// <summary>IUnknown vtable index used to retain a borrowed media type.</summary>
    private const int SlotAddRef = 1;

    /// <summary>IUnknown vtable index used to release an owned media type reference.</summary>
    private const int SlotRelease = 2;

    /// <summary>IAudioMediaType vtable index that returns its borrowed WAVEFORMATEX pointer.</summary>
    private const int SlotGetAudioFormat = 5;

    /// <summary>Checks whether linear audio frames have the same representation and playback timing.</summary>
    internal static bool AreCopyCompatible(in APOStreamFormat input, in APOStreamFormat output)
    {
        Guid subtype = GetSubtype(in input);
        return (subtype == AudioSubtypes.Pcm || subtype == AudioSubtypes.IeeeFloat) &&
               subtype == GetSubtype(in output) &&
               input.SamplesPerSecond == output.SamplesPerSecond && input.Channels == output.Channels &&
               input.BlockAlign != 0 && input.BlockAlign == output.BlockAlign &&
               input.BitsPerSample == output.BitsPerSample && input.ValidBitsPerSample == output.ValidBitsPerSample &&
               GetChannelMask(in input) == GetChannelMask(in output);
    }

    private static Guid GetSubtype(in APOStreamFormat format) => format.FormatTag switch
    {
        WaveFormatTags.Pcm => AudioSubtypes.Pcm,
        WaveFormatTags.IeeeFloat => AudioSubtypes.IeeeFloat,
        WaveFormatTags.Extensible => format.SubFormat,
        _ => Guid.Empty
    };

    private static uint GetChannelMask(in APOStreamFormat format) =>
        format.FormatTag == WaveFormatTags.Extensible
            ? format.ChannelMask
            : format.Channels switch
            {
                1 => (uint)SpeakerConfigurations.Mono,
                2 => (uint)SpeakerConfigurations.Stereo,
                _ => 0
            };

    /// <summary>AddRef on an <c>IAudioMediaType</c> pointer. No-op for a <see langword="null" /> pointer.</summary>
    public static nuint AddRef(nint mediaType)
    {
        if (mediaType == nint.Zero)
        {
            return 0;
        }

        delegate* unmanaged[Stdcall]<nint, uint> addRef =
            (delegate* unmanaged[Stdcall]<nint, uint>)(*(nint**)mediaType)[SlotAddRef];
        return addRef(mediaType);
    }

    /// <summary>Release on an <c>IAudioMediaType</c> pointer. No-op for a <see langword="null" /> pointer.</summary>
    public static nuint Release(nint mediaType)
    {
        if (mediaType == nint.Zero)
        {
            return 0;
        }

        delegate* unmanaged[Stdcall]<nint, uint> release =
            (delegate* unmanaged[Stdcall]<nint, uint>)(*(nint**)mediaType)[SlotRelease];
        return release(mediaType);
    }

    /// <summary>
    ///     Calls <c>IAudioMediaType::GetAudioFormat</c> and copies the fields the framework needs.
    ///     The returned structure is a value copy; the native format memory is not touched again.
    /// </summary>
    [MustUseReturnValue]
    public static bool TryGetStreamFormat(nint mediaType, out APOStreamFormat format)
    {
        format = default;

        if (mediaType == nint.Zero)
        {
            return false;
        }

        delegate* unmanaged[Stdcall]<nint, WaveFormatEx*> getAudioFormat =
            (delegate* unmanaged[Stdcall]<nint, WaveFormatEx*>)(*(nint**)mediaType)[SlotGetAudioFormat];
        WaveFormatEx* waveFormat = getAudioFormat(mediaType);

        return TryRead(waveFormat, out format);
    }

    /// <summary>Copies fields from a borrowed wave format into an independent value snapshot.</summary>
    internal static bool TryRead(WaveFormatEx* waveFormat, out APOStreamFormat format)
    {
        format = default;

        if (waveFormat == null)
        {
            return false;
        }

        ushort formatTag = waveFormat->FormatTag;
        bool extensible = formatTag == WaveFormatTags.Extensible;
        if (extensible && waveFormat->Size < sizeof(WaveFormatExtensible) - sizeof(WaveFormatEx))
        {
            return false;
        }

        WaveFormatExtensible* extensibleFormat = (WaveFormatExtensible*)waveFormat;

        format = new APOStreamFormat
        {
            FormatTag = formatTag,
            Channels = waveFormat->Channels,
            SamplesPerSecond = waveFormat->SamplesPerSecond,
            BlockAlign = waveFormat->BlockAlign,
            BitsPerSample = waveFormat->BitsPerSample,
            ValidBitsPerSample =
                extensible ? extensibleFormat->Samples.ValidBitsPerSample : waveFormat->BitsPerSample,
            ChannelMask = extensible ? extensibleFormat->ChannelMask : 0,
            SubFormat = extensible ? extensibleFormat->SubFormat : Guid.Empty,
            ExtraSize = waveFormat->Size
        };

        bool linear = formatTag is WaveFormatTags.Pcm or WaveFormatTags.IeeeFloat ||
                      (extensible && (format.SubFormat == AudioSubtypes.Pcm ||
                                      format.SubFormat == AudioSubtypes.IeeeFloat));
        return format.IsValid && (!linear ||
                                  (format.BitsPerSample > 0 && format.BlockAlign ==
                                   format.Channels * ((format.BitsPerSample + 7) / 8) &&
                                   format.ValidBitsPerSample <= format.BitsPerSample));
    }
}