using System.Runtime.CompilerServices;
using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common.Identifiers;
using CSAudio.Native;
using CSAudio.Native.AudioFormats;
using CSAudio.SDK.APO.Processing;
using CSAudio.SDK.Tests.Helpers;

namespace CSAudio.SDK.Tests;

/// <summary>
///     Verifies that the managed <c>WAVEFORMATEX</c>/<c>WAVEFORMATEXTENSIBLE</c> mirrors match the
///     native layout, and that the framework reads a format buffer that was filled in byte by byte
///     the way the audio engine fills it.
/// </summary>
/// <remarks>
///     These tests deliberately do not use <see cref="TestAudioMediaType" /> to produce the buffer:
///     if both sides share the same wrong struct layout, the bug stays invisible (which is exactly
///     what happened with the first version - the fields were shifted by two bytes).
/// </remarks>
public sealed partial class AudioFormatLayoutTests
{
    private const ushort TagPcm = 1;
    private const ushort TagExtensible = 0xFFFE;
    private const ushort ValidBitsPerSampleOffset = 18;
    private const ushort ChannelMaskOffset = 20;
    private const ushort SubFormatOffset = 24;

    [Test]
    public async Task WaveFormatEx_HasNativeSize()
    {
        // WAVEFORMATEX is 18 bytes; default packing would pad it to 20 and shift every
        // WAVEFORMATEXTENSIBLE field by two bytes.
        await Assert.That(nint.Size).IsEqualTo(8);
        await Assert.That(Unsafe.SizeOf<PropertyVariant>()).IsEqualTo(24);
        await Assert.That(Marshal.OffsetOf<APONotification>(nameof(APONotification.Data)).ToInt32()).IsEqualTo(8);
        await Assert.That(Marshal.OffsetOf<APONotificationDescriptor>(nameof(APONotificationDescriptor.Data)).ToInt32())
            .IsEqualTo(8);
        await Assert.That(Unsafe.SizeOf<WaveFormatEx>()).IsEqualTo(18);
        await Assert.That(Unsafe.SizeOf<WaveFormat>()).IsEqualTo(14);
        await Assert.That(Unsafe.SizeOf<PCMWaveFormat>()).IsEqualTo(16);
        await Assert.That(Unsafe.SizeOf<WaveFormatExtensible>()).IsEqualTo(40);
    }

    [Test]
    public async Task HEAACWaveFormat_ConfigStartsAtNativeOffset()
    {
        await Assert.That(Unsafe.SizeOf<HEAACWaveInfo>()).IsEqualTo(30);
        await Assert.That(Unsafe.SizeOf<HEAACWaveFormat>()).IsEqualTo(31);
        await Assert.That(Marshal.OffsetOf<HEAACWaveFormat>(nameof(HEAACWaveFormat.AudioSpecificConfig0)).ToInt32())
            .IsEqualTo(30);

        byte[] buffer = new byte[32];
        BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(16), 14);
        buffer[30] = 0x12;
        buffer[31] = 0x10;

        await Assert.That(HEAACWaveFormat.GetAudioSpecificConfig(buffer).SequenceEqual<byte>([0x12, 0x10])).IsTrue();
    }

    [Test]
    public async Task HEAACWaveFormat_ReservedStructTypeDoesNotExposeConfig()
    {
        byte[] buffer = new byte[31];
        BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(16), 13);
        BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(22), 1);
        buffer[30] = 0x12;

        await Assert.That(HEAACWaveFormat.GetAudioSpecificConfig(buffer).IsEmpty).IsTrue();
    }

    [Test]
    [Arguments(29, (ushort)13, (ushort)0)]
    [Arguments(30, (ushort)13, (ushort)0)]
    [Arguments(30, (ushort)13, (ushort)1)]
    [Arguments(31, (ushort)11, (ushort)1)]
    public async Task HEAACWaveFormat_RejectsInvalidLengths(int bufferSize, ushort extraSize, ushort structType)
    {
        byte[] buffer = new byte[bufferSize];
        BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(16), extraSize);
        BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(22), structType);

        await Assert.That(() => { _ = HEAACWaveFormat.GetAudioSpecificConfig(buffer); })
            .ThrowsExactly<ArgumentException>();
    }

    [Test]
    public async Task ADPCMWaveFormat_AllowsZeroCoefficientsWithCompleteHeader()
    {
        byte[] buffer = new byte[22];
        BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(16), 4);

        await Assert.That(ADPCMWaveFormat.GetCoefficients(buffer).IsEmpty).IsTrue();
    }

    [Test]
    [Arguments((ushort)0, (ushort)3, 22)]
    [Arguments((ushort)0, (ushort)5, 22)]
    [Arguments((ushort)1, (ushort)7, 26)]
    [Arguments((ushort)1, (ushort)8, 25)]
    [Arguments((ushort)1, (ushort)9, 26)]
    public async Task ADPCMWaveFormat_RejectsInvalidExtraSize(ushort count, ushort extraSize, int bufferSize)
    {
        byte[] buffer = new byte[bufferSize];
        BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(16), extraSize);
        BinaryPrimitives.WriteUInt16LittleEndian(buffer.AsSpan(20), count);

        await Assert.That(() => { _ = ADPCMWaveFormat.GetCoefficients(buffer); }).ThrowsExactly<ArgumentException>();
    }

    [Test]
    public async Task WaveFormatExtensible_FieldsAreAtNativeOffsets()
    {
        (int Format, int Samples, int ChannelMask, int SubFormat) offsets = GetOffsets();
        await Assert.That(offsets.Format).IsEqualTo(0);
        await Assert.That(offsets.Samples).IsEqualTo((int)ValidBitsPerSampleOffset);
        await Assert.That(offsets.ChannelMask).IsEqualTo((int)ChannelMaskOffset);
        await Assert.That(offsets.SubFormat).IsEqualTo((int)SubFormatOffset);
        return;

        static unsafe (int Format,
            int Samples,
            int ChannelMask,
            int SubFormat) GetOffsets()
        {
            WaveFormatExtensible value = default;
            WaveFormatExtensible* format = &value;
            return (
                (int)((byte*)&format->Format - (byte*)format),
                (int)((byte*)&format->Samples - (byte*)format),
                (int)((byte*)&format->ChannelMask - (byte*)format),
                (int)((byte*)&format->SubFormat - (byte*)format));
        }
    }

    [Test]
    public async Task TryGetStreamFormat_ReadsNativelyFilledBuffer()
    {
        // 18 + 2 + 4 + 16 = 40 bytes, filled the way audiodg fills it.
        nint buffer = AllocateZeroed(40);

        try
        {
            WriteUInt16(buffer, 0, TagExtensible);
            WriteUInt16(buffer, 2, 2);
            WriteUInt32(buffer, 4, 48000);
            WriteUInt32(buffer, 8, 48000 * 2 * 4);
            WriteUInt16(buffer, 12, 8);
            WriteUInt16(buffer, 14, 32);
            WriteUInt16(buffer, 16, 22);
            WriteUInt16(buffer, ValidBitsPerSampleOffset, 32);
            WriteUInt32(buffer, ChannelMaskOffset, 0x3);

            Guid floatSubFormat = AudioSubtypes.IeeeFloat;
            Marshal.StructureToPtr(floatSubFormat, buffer + SubFormatOffset, fDeleteOld: false);

            NativeMediaType mediaType = new(buffer);
            nint pointer = ToUnmanaged(mediaType);

            try
            {
                await Assert.That(AudioMediaTypeAccess.TryGetStreamFormat(pointer, out APOStreamFormat format))
                    .IsTrue();

                await Assert.That(format.SamplesPerSecond).IsEqualTo(48000u);
                await Assert.That(format.Channels).IsEqualTo((ushort)2);
                await Assert.That(format.BitsPerSample).IsEqualTo((ushort)32);
                await Assert.That(format.ValidBitsPerSample).IsEqualTo((ushort)32);
                await Assert.That(format.ChannelMask).IsEqualTo(0x3u);
                await Assert.That(format.SubFormat).IsEqualTo(floatSubFormat);
                await Assert.That(format.ExtraSize).IsEqualTo((ushort)22);

                WriteUInt16(buffer, 12, 1);
                await Assert.That(AudioMediaTypeAccess.TryGetStreamFormat(pointer, out _)).IsFalse();
                WriteUInt16(buffer, 12, 8);
                WriteUInt16(buffer, 16, 21);
                await Assert.That(AudioMediaTypeAccess.TryGetStreamFormat(pointer, out _)).IsFalse();
            }
            finally
            {
                COMTestHost.Release(pointer);
            }
        }
        finally
        {
            Free(buffer);
        }
    }

    [Test]
    public async Task TryGetStreamFormat_ReadsPlainPcmFormat()
    {
        // A non-extensible WAVEFORMATEX: 18 bytes, no channel mask, no sub format.
        nint buffer = AllocateZeroed(18);

        try
        {
            WriteUInt16(buffer, 0, TagPcm);
            WriteUInt16(buffer, 2, 1);
            WriteUInt32(buffer, 4, 16000);
            WriteUInt32(buffer, 8, 32000);
            WriteUInt16(buffer, 12, 2);
            WriteUInt16(buffer, 14, 16);
            WriteUInt16(buffer, 16, 0);

            NativeMediaType mediaType = new(buffer);
            nint pointer = ToUnmanaged(mediaType);

            try
            {
                await Assert.That(AudioMediaTypeAccess.TryGetStreamFormat(pointer, out APOStreamFormat format))
                    .IsTrue();

                await Assert.That(format.SamplesPerSecond).IsEqualTo(16000u);
                await Assert.That(format.Channels).IsEqualTo((ushort)1);
                await Assert.That(format.BitsPerSample).IsEqualTo((ushort)16);
                await Assert.That(format.ValidBitsPerSample).IsEqualTo((ushort)16);
                await Assert.That(format.ChannelMask).IsEqualTo(0u);
                await Assert.That(format.SubFormat).IsEqualTo(Guid.Empty);
            }
            finally
            {
                COMTestHost.Release(pointer);
            }
        }
        finally
        {
            Free(buffer);
        }
    }

    private static unsafe nint AllocateZeroed(nuint size) => (nint)NativeMemory.AllocZeroed(size);

    private static unsafe void Free(nint buffer) => NativeMemory.Free((void*)buffer);

    private static unsafe nint ToUnmanaged(NativeMediaType mediaType)
        => (nint)ComInterfaceMarshaller<IAudioMediaType>.ConvertToUnmanaged(mediaType);

    private static void WriteUInt16(nint buffer, int offset, ushort value)
        => Marshal.WriteInt16(buffer, offset, unchecked((short)value));

    private static void WriteUInt32(nint buffer, int offset, uint value)
        => Marshal.WriteInt32(buffer, offset, unchecked((int)value));

    /// <summary><c>IAudioMediaType</c> that returns an externally provided format buffer.</summary>
    [GeneratedComClass]
    private sealed unsafe partial class NativeMediaType(nint formatBuffer) : IAudioMediaType
    {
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

        public WaveFormatEx* GetAudioFormat() => (WaveFormatEx*)formatBuffer;

        public int GetUncompressedAudioFormat(out UncompressedAudioFormat uncompressedAudioFormat)
        {
            uncompressedAudioFormat = default;
            return 0;
        }
    }
}