using System.Runtime.CompilerServices;
using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Native;
using CSAudio.Native.Riff;

namespace CSAudio.SDK.Tests;

public sealed partial class NativeInteropTests
{
    [Test]
    public async Task PropertyVariant_ReadsDecimalOverlayAtOffsetZero()
    {
        Span<byte> bytes = stackalloc byte[24];
        bytes.Clear();
        BinaryPrimitives.WriteUInt16LittleEndian(bytes, (ushort)VarEnum.VT_DECIMAL);
        bytes[2] = 4;
        bytes[3] = 0x80;
        BinaryPrimitives.WriteInt32LittleEndian(bytes[4..], 7);
        BinaryPrimitives.WriteInt32LittleEndian(bytes[8..], 11);
        BinaryPrimitives.WriteInt32LittleEndian(bytes[12..], 13);

        bool hasDecimal = MemoryMarshal.Read<PropertyVariant>(bytes).TryGetDecimal(out decimal value);
        bytes[2] = 29;
        bool hasInvalidDecimal = MemoryMarshal.Read<PropertyVariant>(bytes).TryGetDecimal(out _);

        await Assert.That(hasDecimal).IsTrue();
        await Assert.That(value).IsEqualTo(new decimal(11, 13, 7, true, 4));
        await Assert.That(hasInvalidDecimal).IsFalse();
        await Assert.That(default(PropertyVariant).TryGetDecimal(out _)).IsFalse();
    }

    [Test]
    public async Task NativeBoolFieldsAndWaveInstrumentMatchWindowsLayout()
    {
        await Assert.That(Unsafe.SizeOf<AudioEffect>()).IsEqualTo(24);
        await Assert.That(Marshal.OffsetOf<AudioEffect>(nameof(AudioEffect.CanSetState)).ToInt32()).IsEqualTo(16);
        await Assert.That(Marshal.OffsetOf<AudioEffect>(nameof(AudioEffect.State)).ToInt32()).IsEqualTo(20);
        await Assert.That(ReadNativeCanSetState()).IsEqualTo(256);

        await Assert.That(Marshal.SizeOf<AudioMicrophoneBoostNotification>()).IsEqualTo(56);
        await Assert
            .That(Marshal
                .OffsetOf<AudioMicrophoneBoostNotification>(nameof(AudioMicrophoneBoostNotification
                    .MicrophoneBoostEnabled)).ToInt32()).IsEqualTo(24);
        await Assert
            .That(Marshal.OffsetOf<AudioMicrophoneBoostNotification>(nameof(AudioMicrophoneBoostNotification.Mute))
                .ToInt32()).IsEqualTo(48);
#pragma warning disable TUnitAssertions0005 // Verify a public constant against the native RIFF identifier.
        await Assert.That(RiffWaveInstrument.ChunkId).IsEqualTo(0x74736E69u);
#pragma warning restore TUnitAssertions0005

        static unsafe int ReadNativeCanSetState()
        {
            AudioEffect effect = default;
            ((byte*)&effect)[17] = 1;
            return effect.CanSetState;
        }
    }

    [Test]
    public async Task SessionEvents_PreserveNullContextThroughComStub()
    {
        SessionEvents listener = new();
        (int DisplayName, int IconPath, int SimpleVolume, int ChannelVolume, int Grouping) results =
            NotifySessionEvents(listener);

        await Assert.That(results.DisplayName).IsEqualTo(0);
        await Assert.That(results.IconPath).IsEqualTo(0);
        await Assert.That(results.SimpleVolume).IsEqualTo(0);
        await Assert.That(results.ChannelVolume).IsEqualTo(0);
        await Assert.That(results.Grouping).IsEqualTo(0);
        await Assert.That(listener.NullContexts).IsEqualTo(5);
        await Assert.That(listener.Muted).IsTrue();
    }

    private static unsafe (int DisplayName, int IconPath, int SimpleVolume, int ChannelVolume, int Grouping)
        NotifySessionEvents(SessionEvents listener)
    {
        void* instance = ComInterfaceMarshaller<IAudioSessionEvents>.ConvertToUnmanaged(listener);
        try
        {
            void** slots = *(void***)instance;
            int displayName = NotifyStringChanged(instance, slots[3]);
            int iconPath = NotifyStringChanged(instance, slots[4]);
            int simpleVolume = ((delegate* unmanaged[Stdcall]<void*, float, int, Guid*, int>)slots[5])
                (instance, 0.5f, 256, null);
            int channelVolume = ((delegate* unmanaged[Stdcall]<void*, uint, float*, uint, Guid*, int>)slots[6])
                (instance, 0, null, uint.MaxValue, null);
            int grouping = NotifyGroupingChanged(instance, slots[7]);
            return (displayName, iconPath, simpleVolume, channelVolume, grouping);
        }
        finally
        {
            ComInterfaceMarshaller<IAudioSessionEvents>.Free(instance);
        }
    }

    private static unsafe int NotifyStringChanged(void* instance, void* slot)
    {
        char emptyString = '\0';
        return ((delegate* unmanaged[Stdcall]<void*, char*, Guid*, int>)slot)(instance, &emptyString, null);
    }

    private static unsafe int NotifyGroupingChanged(void* instance, void* slot)
    {
        Guid grouping = Guid.Empty;
        return ((delegate* unmanaged[Stdcall]<void*, Guid*, Guid*, int>)slot)(instance, &grouping, null);
    }

    [GeneratedComClass]
    private sealed unsafe partial class SessionEvents : IAudioSessionEvents
    {
        public int NullContexts { get; private set; }
        public bool Muted { get; private set; }

        private int RecordContext(Guid* context)
        {
            if (context == null)
            {
                NullContexts++;
            }

            return 0;
        }

        public int OnDisplayNameChanged(string newDisplayName, Guid* eventContext) => RecordContext(eventContext);
        public int OnIconPathChanged(string newIconPath, Guid* eventContext) => RecordContext(eventContext);

        public int OnSimpleVolumeChanged(float newVolume, bool newMute, Guid* eventContext)
        {
            Muted = newMute;
            return RecordContext(eventContext);
        }

        public int OnChannelVolumeChanged(uint channelCount, float* newChannelVolumeArray, uint changedChannel,
            Guid* eventContext) => RecordContext(eventContext);

        public int OnGroupingParamChanged(in Guid newGroupingParam, Guid* eventContext) => RecordContext(eventContext);
        public int OnStateChanged(AudioSessionState newState) => 0;
        public int OnSessionDisconnected(AudioSessionDisconnectReason disconnectReason) => 0;
    }
}