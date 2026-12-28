using System.Runtime.InteropServices.Marshalling;
using CSAudio.SDK.APO;
using CSAudio.SDK.APO.Effects;
using CSAudio.SDK.APO.Processing;

namespace CSAudio.SDK.Tests.TestAPOs;

/// <summary>
///     APO used by the framework tests. It records the calls the framework makes and applies a
///     configurable gain to 32-bit float samples.
/// </summary>
[GeneratedComClass]
[APOMetadata(
    classId: "11111111-2222-3333-4444-555555555555",
    friendlyName: "CSAudio Test APO",
    copyrightInfo: "Copyright 2026 Veritera",
    majorVersion: 1,
    minorVersion: 2,
    flags: APOProcessingOptions.Default,
    effectType: EffectType.None,
    minInputConnections: 1,
    maxInputConnections: 1,
    minOutputConnections: 1,
    maxOutputConnections: 2,
    maxInstances: 0xFFFFFFFF)]
public sealed partial class TestVolumeAPO : APOBase, IControllableSystemEffects
{
    public ReadOnlyMemory<Guid> GetEffectIds() => ReadOnlyMemory<Guid>.Empty;

    public static readonly Guid VolumeEffect = new("BF72845B-96F2-4CFB-BB02-91D3A7D86BA1");
    private bool _enabled = true;

    public ReadOnlyMemory<ControllableEffect> GetControllableEffects() =>
        new[] { new ControllableEffect(VolumeEffect, _enabled, true) };

    public bool TrySetEffectEnabled(Guid effectId, bool enabled)
    {
        if (effectId != VolumeEffect)
        {
            return false;
        }

        _enabled = enabled;
        this.NotifyEffectsChanged();
        return true;
    }

    public float Gain { get; set; } = 0.5f;

    public int SetupCallCount { get; private set; }

    public int ResetCallCount { get; private set; }

    public int UnlockCallCount { get; private set; }

    public uint LastSampleRate { get; private set; }

    public uint LastChannelCount { get; private set; }

    /// <summary>Exposes the protected <see cref="APOBase.IsInitialized" /> state for tests.</summary>
    public bool Initialized => IsInitialized;

    /// <summary>Exposes the protected <see cref="APOBase.IsLocked" /> state for tests.</summary>
    public bool Locked => IsLocked;

    protected override void OnSetupProcessing(uint sampleRate, uint channelCount)
    {
        SetupCallCount++;
        LastSampleRate = sampleRate;
        LastChannelCount = channelCount;
    }

    protected override void OnAudioProcess(AudioConnectionBuffers inputs, AudioConnectionBuffers outputs)
    {
        int connections = Math.Min(inputs.Length, outputs.Length);

        for (int connection = 0; connection < connections; connection++)
        {
            ref AudioFrameContext input = ref inputs[connection];
            ref AudioFrameContext output = ref outputs[connection];

            if (input.IsSilent)
            {
                output.FrameCount = 0;
                output.IsSilent = true;
                continue;
            }

            Span<float> source = input.AsSpan<float>(LastChannelCount);
            Span<float> target = output.AsSpan<float>(LastChannelCount);

            int samples = Math.Min(source.Length, target.Length);
            for (int i = 0; i < samples; i++)
            {
                target[i] = source[i] * Gain;
            }

            output.FrameCount = input.FrameCount;
            output.IsSilent = false;
        }
    }

    protected override void OnReset() => ResetCallCount++;

    protected override void OnUnlock() => UnlockCallCount++;
}