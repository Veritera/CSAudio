using System.Runtime.InteropServices.Marshalling;
using CSAudio.SDK.APO;
using CSAudio.SDK.APO.Effects;
using CSAudio.SDK.APO.Processing;

namespace CSAudio.NativeActivation.Fixture;

[GeneratedComClass]
[APOMetadata(
    classId: "AAF97ED7-2145-4F7C-82FD-714CA21BC281",
    friendlyName: "CSAudio Native Activation Test APO",
    copyrightInfo: "Copyright 2026 Veritera",
    majorVersion: 1,
    minorVersion: 0,
    flags: APOProcessingOptions.Default,
    effectType: EffectType.None,
    minInputConnections: 1,
    maxInputConnections: 1,
    minOutputConnections: 1,
    maxOutputConnections: 1,
    maxInstances: 0xFFFFFFFF)]
public sealed partial class NativeActivationAPO : APOBase, ISystemEffects
{
    public ReadOnlyMemory<Guid> GetEffectIds() => ReadOnlyMemory<Guid>.Empty;

    protected override void OnSetupProcessing(uint sampleRate, uint channelCount)
    {
    }

    protected override void OnAudioProcess(AudioConnectionBuffers inputs, AudioConnectionBuffers outputs)
    {
        ref AudioFrameContext input = ref inputs[0];
        ref AudioFrameContext output = ref outputs[0];

        uint channels = ChannelCount;
        if (input.IsSilent || channels == 0)
        {
            output.FrameCount = 0;
            output.IsSilent = true;
            return;
        }

        ReadOnlySpan<float> source = input.AsSpan<float>(channels);
        Span<float> target = output.AsSpan<float>(channels);
        // AsSpan also bounds both spans by their frame and byte capacities.
        uint frames = (uint)Math.Min(source.Length, target.Length) / channels;
        int samples = (int)(frames * channels);

        for (int i = 0; i < samples; i++)
        {
            target[i] = source[i] * 0.5f;
        }

        output.FrameCount = frames;
        output.IsSilent = frames == 0;
    }
}