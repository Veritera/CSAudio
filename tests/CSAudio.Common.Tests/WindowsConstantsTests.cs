using System.Buffers.Binary;
using System.Text;
using CSAudio.Common.AudioFormats;
using CSAudio.Common.Identifiers;
using CSAudio.Common.Riff;

namespace CSAudio.Common.Tests;

#pragma warning disable TUnitAssertions0005 // These tests compare public constants with Windows header values.
public sealed class WindowsConstantsTests
{
    [Test]
    public async Task WasapiPacketFlagsMatchAudioClientHeader()
    {
        await Assert.That(typeof(AudioClientBufferFlags).IsDefined(typeof(FlagsAttribute), inherit: false)).IsTrue();
        await Assert.That((uint)AudioClientBufferFlags.None).IsEqualTo(0u);
        await Assert.That((uint)AudioClientBufferFlags.DataDiscontinuity).IsEqualTo(0x1u);
        await Assert.That((uint)AudioClientBufferFlags.Silent).IsEqualTo(0x2u);
        await Assert.That((uint)AudioClientBufferFlags.TimestampError).IsEqualTo(0x4u);

        const AudioClientBufferFlags flags = AudioClientBufferFlags.Silent | AudioClientBufferFlags.TimestampError;
        await Assert.That((uint)flags).IsEqualTo(0x6u);
        await Assert.That(flags.HasFlag(AudioClientBufferFlags.Silent)).IsTrue();
        await Assert.That(flags.HasFlag(AudioClientBufferFlags.DataDiscontinuity)).IsFalse();
    }

    [Test]
    public async Task RepresentativeWindowsConstantsMatchHeaders()
    {
        await Assert.That(WaveFormatTags.Pcm).IsEqualTo((ushort)0x0001);
        await Assert.That(WaveFormatTags.IeeeFloat).IsEqualTo((ushort)0x0003);
        await Assert.That(WaveFormatTags.ImaAdpcm).IsEqualTo((ushort)0x0011);
        await Assert.That(WaveFormatTags.Extensible).IsEqualTo((ushort)0xFFFE);
        await Assert.That(ManufacturerIDs.Unmapped).IsEqualTo((ushort)0xFFFF);
        await Assert.That(ManufacturerIDs.PidUnmapped).IsEqualTo((ushort)0xFFFF);
        await Assert.That(ProductIDs.Microsoft.MidiMapper).IsEqualTo((ushort)1);
        await Assert.That(ProductIDs.Microsoft.MsftAcmWmAudio).IsEqualTo((ushort)39);
        await Assert.That(ProductIDs.Microsoft.MsftAcmMsAudio1).IsEqualTo(ProductIDs.Microsoft.MsftAcmWmAudio);
        await Assert.That(ProductIDs.Microsoft.MsftAcmWmAudio2).IsEqualTo((ushort)101);
        await Assert.That(ProductIDs.Oksori.Base).IsEqualTo((ushort)0);
        await Assert.That(ProductIDs.MediaVision.ProStudio16).IsEqualTo((ushort)0x60);
        await Assert.That(ProductIDs.MediaVision.ProStudio16).IsEqualTo(ProductIDs.MediaVision.ProAudio16);
        await Assert.That(ProductIDs.MediaVision.Studio16Aux).IsEqualTo((ushort)0x67);
        await Assert.That(ProductIDs.MediaVision.Cdpc).IsEqualTo((ushort)0x70);
        await Assert.That((uint)SpeakerPositions.Reserved).IsEqualTo(0x7FFC0000u);
        await Assert.That((uint)SpeakerPositions.All).IsEqualTo(0x80000000u);
        await Assert.That(AudioSubtypes.Pcm).IsEqualTo(new Guid("00000001-0000-0010-8000-00AA00389B71"));
        await Assert.That(AudioSubtypes.IeeeFloat).IsEqualTo(new Guid("00000003-0000-0010-8000-00AA00389B71"));
        await Assert.That(InterfaceIDs.IAudioClient).IsEqualTo(new Guid("1CB9AD4C-DBFA-4C32-B178-C2F568A703B2"));
    }

    [Test]
    [Arguments(SpeakerConfigurations.Mono, 0x004u)]
    [Arguments(SpeakerConfigurations.Stereo, 0x003u)]
    [Arguments(SpeakerConfigurations.Quad, 0x033u)]
    [Arguments(SpeakerConfigurations.Surround, 0x107u)]
    [Arguments(SpeakerConfigurations.FivePointOneBack, 0x03Fu)]
    [Arguments(SpeakerConfigurations.FivePointOneSurround, 0x60Fu)]
    [Arguments(SpeakerConfigurations.SevenPointOne, 0x0FFu)]
    [Arguments(SpeakerConfigurations.SevenPointOneSurround, 0x63Fu)]
    public async Task SpeakerConfigurationsMatchKsMediaHeader(SpeakerPositions mask, uint reference)
    {
        await Assert.That((uint)mask).IsEqualTo(reference);
    }

    [Test]
    public async Task SignalProcessingModeIdsMatchKsMediaHeader()
    {
        await Assert.That(AudioProcessingModeIDs.Default).IsEqualTo(new Guid("C18E2F7E-933D-4965-B7D1-1EEF228D2AF3"));
        await Assert.That(AudioProcessingModeIDs.Raw).IsEqualTo(new Guid("9E90EA20-B493-4FD1-A1A8-7E1361A956CF"));
        await Assert.That(AudioProcessingModeIDs.Communications)
            .IsEqualTo(new Guid("98951333-B9CD-48B1-A0A3-FF40682D73F7"));
        await Assert.That(AudioProcessingModeIDs.Speech).IsEqualTo(new Guid("FC1CFC9B-B9D6-4CFA-B5E0-4BB2166878B2"));
        await Assert.That(AudioProcessingModeIDs.Media).IsEqualTo(new Guid("4780004E-7133-41D8-8C74-660DADD2C0EE"));
        await Assert.That(AudioProcessingModeIDs.Movie).IsEqualTo(new Guid("B26FEB0D-EC94-477C-9494-D1AB8E753F6E"));
        await Assert.That(AudioProcessingModeIDs.Notification)
            .IsEqualTo(new Guid("9CF2A70B-F377-403B-BD6B-360863E0355C"));
    }

    [Test]
    public async Task EffectTypeIdsMatchKsMediaHeader()
    {
        await Assert.That(AudioEffectTypeIDs.AcousticEchoCancellation)
            .IsEqualTo(new Guid("6F64ADBE-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.NoiseSuppression)
            .IsEqualTo(new Guid("6F64ADBF-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.AutomaticGainControl)
            .IsEqualTo(new Guid("6F64ADC0-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.Beamforming).IsEqualTo(new Guid("6F64ADC1-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.ConstantToneRemoval)
            .IsEqualTo(new Guid("6F64ADC2-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.Equalizer).IsEqualTo(new Guid("6F64ADC3-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.LoudnessEqualizer)
            .IsEqualTo(new Guid("6F64ADC4-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.BassBoost).IsEqualTo(new Guid("6F64ADC5-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.VirtualSurround)
            .IsEqualTo(new Guid("6F64ADC6-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.VirtualHeadphones)
            .IsEqualTo(new Guid("6F64ADC7-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.SpeakerFill).IsEqualTo(new Guid("6F64ADC8-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.RoomCorrection)
            .IsEqualTo(new Guid("6F64ADC9-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.BassManagement)
            .IsEqualTo(new Guid("6F64ADCA-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.EnvironmentalEffects)
            .IsEqualTo(new Guid("6F64ADCB-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.SpeakerProtection)
            .IsEqualTo(new Guid("6F64ADCC-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.SpeakerCompensation)
            .IsEqualTo(new Guid("6F64ADCD-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.DynamicRangeCompression)
            .IsEqualTo(new Guid("6F64ADCE-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.FarFieldBeamforming)
            .IsEqualTo(new Guid("6F64ADCF-8211-11E2-8C70-2C27D7F001FA"));
        await Assert.That(AudioEffectTypeIDs.DeepNoiseSuppression)
            .IsEqualTo(new Guid("6F64ADD0-8211-11E2-8C70-2C27D7F001FA"));
    }

    [Test]
    [Arguments(RiffInfoFourCc.Iart, "IART")]
    [Arguments(RiffInfoFourCc.Inam, "INAM")]
    [Arguments(RIFFCPPOChunks.CPPO, "CPPO")]
    [Arguments(RIFFCPPOChunks.ObjectReference, "objr")]
    [Arguments(RIFFCPPOChunks.Member, "mbr ")]
    [Arguments(RIFFCPPOChunks.Int, "int ")]
    [Arguments(RIFFCPPOChunks.Filter, "flt ")]
    [Arguments(RIFFCPPOChunks.Double, "dbl ")]
    [Arguments(RIFFCPPOChunks.String, "str ")]
    public async Task FourCcPreservesAllFourBytes(uint code, string reference)
    {
        Span<byte> bytes = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32LittleEndian(bytes, code);

        await Assert.That(Encoding.ASCII.GetString(bytes)).IsEqualTo(reference);
    }
}