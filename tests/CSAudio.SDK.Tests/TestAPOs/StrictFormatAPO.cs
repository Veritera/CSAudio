using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common.Identifiers;
using CSAudio.SDK.APO;
using CSAudio.SDK.APO.Processing;

namespace CSAudio.SDK.Tests.TestAPOs;

/// <summary>
///     APO that exercises the optional extension points: it rejects non float formats, reports a
///     latency and passes everything through unchanged.
/// </summary>
[GeneratedComClass]
[APOMetadata(
    classId: "22222222-3333-4444-5555-666666666666",
    friendlyName: "CSAudio Strict Format Test APO",
    copyrightInfo: "Copyright 2026 Veritera",
    majorVersion: 2,
    minorVersion: 0,
    flags: APOProcessingOptions.Default,
    effectType: EffectType.None,
    minInputConnections: 1,
    maxInputConnections: 2,
    minOutputConnections: 1,
    maxOutputConnections: 2,
    maxInstances: 4)]
public sealed unsafe partial class StrictFormatAPO : APOBase
{
    public const long ReportedLatency = 1234;

    public bool InitializeCalled { get; private set; }
    internal Action? SetupAction { get; set; }
    internal int UnlockCount { get; private set; }
    internal bool RequirePassThrough { get; init; }
    internal bool ThrowDuringProcess { get; init; }
    internal bool AcceptPcm16 { get; init; }

    protected override bool RequiresBitExactPassThrough => RequirePassThrough;

    public override string ToString() => nameof(StrictFormatAPO);

    protected override bool OnInitialize(nint initData, uint initDataSize)
    {
        InitializeCalled = true;
        return true;
    }

    protected override long OnGetLatency() => ReportedLatency;

    protected override bool OnIsInputFormatSupported(in APOStreamFormat oppositeFormat,
        in APOStreamFormat requestedInputFormat)
    {
        return IsSupported(in requestedInputFormat);
    }

    protected override bool OnIsOutputFormatSupported(in APOStreamFormat oppositeFormat,
        in APOStreamFormat requestedOutputFormat)
    {
        return IsSupported(in requestedOutputFormat);
    }

    private bool IsSupported(in APOStreamFormat format) =>
        format.BitsPerSample == 32 ||
        (AcceptPcm16 && format.BitsPerSample == 16 && format.SubFormat == AudioSubtypes.Pcm);

    protected override uint OnCalcInputFrames(uint outputFrameCount) => outputFrameCount * 2;

    protected override uint OnCalcOutputFrames(uint inputFrameCount) => inputFrameCount / 2;

    protected override void OnSetupProcessing(uint sampleRate, uint channelCount) => SetupAction?.Invoke();

    protected override void OnUnlock() => UnlockCount++;

    protected override void OnAudioProcess(AudioConnectionBuffers inputs, AudioConnectionBuffers outputs)
    {
        if (ThrowDuringProcess)
        {
            throw new InvalidOperationException("Simulated processing failure");
        }

        PassThrough(inputs, outputs);
    }
}