using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common.AudioFormats;
using CSAudio.Common.Identifiers;
using CSAudio.SDK.APO;
using CSAudio.SDK.APO.Processing;
using CSAudio.SDK.Diagnostics;
using CSAudio.SDK.InterProcCom;

namespace CSAudio.Samples;

[GeneratedComClass]
[APOMetadata(
    classId: "dab67842-949b-47bb-bbc9-84451db78367",
    friendlyName: "Sample APO",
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
public sealed unsafe partial class SampleAPO : APOBase
{
    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool VirtualLock(nint address, nuint length);
    public const string ControlBlockName = "CSAudio_SampleAPO_Control_v1";
    private const double Q = 0.7071067811865475;

    private SharedControlBlock<APOParameters>? _controlBlock;

    public int MasterPower { get; private set; } = 1;
    public float MasterVolume { get; private set; } = 1.0f;
    public float BassFrequency { get; private set; } = 75.0f;
    public float BassDecibel { get; private set; } = 5.0f;
    public float ClarityDecibel { get; private set; } = 4.0f;

    private uint _sampleRate = 48000;
    private double[] _bassX1 = [], _bassX2 = [], _bassY1 = [], _bassY2 = [];
    private double[] _clarityX1 = [], _clarityX2 = [], _clarityY1 = [], _clarityY2 = [];

    private double _bassB0 = 1.0, _bassB1, _bassB2, _bassA1, _bassA2;
    private double _clarityB0 = 1.0, _clarityB1, _clarityB2, _clarityA1, _clarityA2;

    private float _lastBassFreq = -1f;
    private float _lastBassDb = -1f;
    private float _lastClarityDb = -1f;

    private float _totalGain = 1.0f;
    private float _lastMasterVolume = -1f;
    private LookaheadLimiter? _limiter;
    private double[] _filteredFrame = [];
    private long _latency = LookaheadLimiter.LookaheadMilliseconds * TimeSpan.TicksPerMillisecond;

    protected override void OnSetupProcessing(uint sampleRate, uint channelCount)
    {
        _sampleRate = sampleRate;

        int ch = (int)channelCount;
        _bassX1 = new double[ch];
        _bassX2 = new double[ch];
        _bassY1 = new double[ch];
        _bassY2 = new double[ch];

        _clarityX1 = new double[ch];
        _clarityX2 = new double[ch];
        _clarityY1 = new double[ch];
        _clarityY2 = new double[ch];

        _limiter = IsFloat32(InputFormat) && IsFloat32(OutputFormat) ? new LookaheadLimiter(sampleRate, ch) : null;
        _filteredFrame = new double[ch];
        _latency = _limiter is null
            ? 0
            : ((_limiter.DelayFrames * TimeSpan.TicksPerSecond) + (sampleRate / 2)) / sampleRate;

        _lastMasterVolume = -1f;
        _lastBassFreq = -1f;
        _lastBassDb = -1f;
        _lastClarityDb = -1f;

        OpenControlBlock();
    }

    private static bool IsFloat32(APOStreamFormat format) =>
        format.BitsPerSample == 32 && format.BlockAlign == format.Channels * sizeof(float) &&
        (format.FormatTag == WaveFormatTags.IeeeFloat ||
         (format.FormatTag == WaveFormatTags.Extensible && format.SubFormat == AudioSubtypes.IeeeFloat));

    protected override long OnGetLatency() => _latency;

    protected override void OnAudioProcess(AudioConnectionBuffers inputs, AudioConnectionBuffers outputs)
    {
        if (_controlBlock is { } block && block.TryRead(out APOParameters parameters) &&
            float.IsFinite(parameters.BassFrequency) && parameters.BassFrequency > 0f)
        {
            MasterPower = parameters.MasterPower;
            BassFrequency = Math.Min(parameters.BassFrequency, _sampleRate * 0.49f);
            BassDecibel = ReadBounded(parameters.BassDecibel, -24f, 24f, BassDecibel);
            ClarityDecibel = ReadBounded(parameters.ClarityDecibel, -24f, 24f, ClarityDecibel);
            MasterVolume = ReadBounded(parameters.MasterVolume, 0f, 4f, MasterVolume);
        }

        LookaheadLimiter? limiter = _limiter;

        if (limiter is null)
        {
            PassThrough(inputs, outputs);
            return;
        }

        UpdateFiltersIfNeeded(BassFrequency, BassDecibel, ClarityDecibel, MasterVolume);

        if (inputs.Length == 0 || outputs.Length == 0)
        {
            return;
        }

        ref AudioFrameContext input = ref inputs[0];
        ref AudioFrameContext output = ref outputs[0];
        bool silentInput = input.IsSilent;

        if (input.IsInvalid || (!silentInput && input.DataPointer == nint.Zero) || output.DataPointer == nint.Zero)
        {
            output.FrameCount = 0;
            output.IsSilent = true;
            return;
        }

        int channels = (int)ChannelCount;
        output.FrameCount = Math.Min(input.FrameCount, Math.Min(input.MaxFrameCount, output.MaxFrameCount));
        ReadOnlySpan<float> source = silentInput ? ReadOnlySpan<float>.Empty : input.AsSpan<float>(ChannelCount);
        Span<float> target = output.AsSpan<float>(ChannelCount);
        bool hasSignal = false;

        double bB0 = _bassB0, bB1 = _bassB1, bB2 = _bassB2, bA1 = _bassA1, bA2 = _bassA2;
        double cB0 = _clarityB0, cB1 = _clarityB1, cB2 = _clarityB2, cA1 = _clarityA1, cA2 = _clarityA2;
        float gain = _totalGain;
        bool enabled = MasterPower == 1;

        for (int offset = 0; offset < target.Length; offset += channels)
        {
            double peak = 0.0;

            for (int ch = 0; ch < channels; ch++)
            {
                float inputSample = silentInput ? 0f : source[offset + ch];
                double sample = float.IsFinite(inputSample) ? (double)inputSample * gain : 0.0;

                double bassOut = (bB0 * sample) + (bB1 * _bassX1[ch]) + (bB2 * _bassX2[ch])
                                 - (bA1 * _bassY1[ch]) - (bA2 * _bassY2[ch]);
                _bassX2[ch] = _bassX1[ch];
                _bassX1[ch] = sample;
                _bassY2[ch] = _bassY1[ch];
                _bassY1[ch] = bassOut;

                double clarityOut = (cB0 * bassOut) + (cB1 * _clarityX1[ch]) + (cB2 * _clarityX2[ch])
                                    - (cA1 * _clarityY1[ch]) - (cA2 * _clarityY2[ch]);
                _clarityX2[ch] = _clarityX1[ch];
                _clarityX1[ch] = bassOut;
                _clarityY2[ch] = _clarityY1[ch];
                _clarityY1[ch] = clarityOut;

                double filtered = double.IsFinite(clarityOut) ? clarityOut : 0.0;
                _filteredFrame[ch] = filtered;
                peak = Math.Max(peak, Math.Abs(filtered));
            }

            ReadOnlySpan<float> dryFrame = silentInput ? [] : source.Slice(offset, channels);
            hasSignal |= limiter.ProcessFrame(_filteredFrame, dryFrame, target.Slice(offset, channels), peak, enabled);
        }

        output.IsSilent = !hasSignal;
    }

    private static float ReadBounded(float value, float minimum, float maximum, float previous) =>
        float.IsFinite(value) ? Math.Clamp(value, minimum, maximum) : previous;

    private void UpdateFiltersIfNeeded(float bassFreq, float bassDb, float clarityDb, float masterVolume)
    {
        bool bassChanged = Math.Abs(bassFreq - _lastBassFreq) > 0.001f || Math.Abs(bassDb - _lastBassDb) > 0.001f;
        bool clarityChanged = Math.Abs(clarityDb - _lastClarityDb) > 0.001f;
        bool volumeChanged = Math.Abs(masterVolume - _lastMasterVolume) > 0.001f;

        if (!bassChanged && !clarityChanged && !volumeChanged)
        {
            return;
        }

        _lastBassFreq = bassFreq;
        _lastBassDb = bassDb;
        _lastClarityDb = clarityDb;
        _lastMasterVolume = masterVolume;

        float volume = Math.Clamp(masterVolume, 0f, 4.0f);
        _totalGain = volume;

        if (bassChanged)
        {
            CalculateLowShelf(_sampleRate, bassFreq, bassDb, out _bassB0, out _bassB1, out _bassB2, out _bassA1,
                out _bassA2);
        }

        if (clarityChanged)
        {
            CalculateHighShelf(_sampleRate, Math.Min(5000.0, _sampleRate * 0.49), clarityDb, out _clarityB0, out _clarityB1, out _clarityB2,
                out _clarityA1, out _clarityA2);
        }
    }

    private static void CalculateLowShelf(double sampleRate, double freq, double gainDb,
        out double b0, out double b1, out double b2, out double a1, out double a2)
    {
        if (Math.Abs(gainDb) < 0.001)
        {
            b0 = 1.0;
            b1 = b2 = a1 = a2 = 0.0;
            return;
        }

        double a = Math.Pow(10.0, gainDb / 40.0);
        double w0 = 2.0 * Math.PI * freq / sampleRate;
        double cosW0 = Math.Cos(w0);
        double sinW0 = Math.Sin(w0);
        double alpha = sinW0 / (2.0 * Q);
        double twoSqrtAAlpha = 2.0 * Math.Sqrt(a) * alpha;

        double a0 = a + 1.0 + ((a - 1.0) * cosW0) + twoSqrtAAlpha;

        b0 = a * (a + 1.0 - ((a - 1.0) * cosW0) + twoSqrtAAlpha) / a0;
        b1 = 2.0 * a * (a - 1.0 - ((a + 1.0) * cosW0)) / a0;
        b2 = a * (a + 1.0 - ((a - 1.0) * cosW0) - twoSqrtAAlpha) / a0;
        a1 = -2.0 * (a - 1.0 + ((a + 1.0) * cosW0)) / a0;
        a2 = (a + 1.0 + ((a - 1.0) * cosW0) - twoSqrtAAlpha) / a0;
    }

    private static void CalculateHighShelf(double sampleRate, double freq, double gainDb,
        out double b0, out double b1, out double b2, out double a1, out double a2)
    {
        if (Math.Abs(gainDb) < 0.001)
        {
            b0 = 1.0;
            b1 = b2 = a1 = a2 = 0.0;
            return;
        }

        double a = Math.Pow(10.0, gainDb / 40.0);
        double w0 = 2.0 * Math.PI * freq / sampleRate;
        double cosW0 = Math.Cos(w0);
        double sinW0 = Math.Sin(w0);
        double alpha = sinW0 / (2.0 * Q);
        double twoSqrtAAlpha = 2.0 * Math.Sqrt(a) * alpha;

        double a0 = a + 1.0 - ((a - 1.0) * cosW0) + twoSqrtAAlpha;

        b0 = a * (a + 1.0 + ((a - 1.0) * cosW0) + twoSqrtAAlpha) / a0;
        b1 = -2.0 * a * (a - 1.0 + ((a + 1.0) * cosW0)) / a0;
        b2 = a * (a + 1.0 + ((a - 1.0) * cosW0) - twoSqrtAAlpha) / a0;
        a1 = 2.0 * (a - 1.0 - ((a + 1.0) * cosW0)) / a0;
        a2 = (a + 1.0 - ((a - 1.0) * cosW0) - twoSqrtAAlpha) / a0;
    }

    protected override void OnReset()
    {
        Array.Clear(_bassX1);
        Array.Clear(_bassX2);
        Array.Clear(_bassY1);
        Array.Clear(_bassY2);
        Array.Clear(_clarityX1);
        Array.Clear(_clarityX2);
        Array.Clear(_clarityY1);
        Array.Clear(_clarityY2);
        _limiter?.Reset();
    }

    protected override void OnUnlock()
    {
        _limiter = null;
        CloseControlBlock();
    }

    private void OpenControlBlock()
    {
        CloseControlBlock();

        SharedControlBlock<APOParameters>? block =
            SharedControlBlock<APOParameters>.CreateOrOpen(ControlBlockName, out string error);

        if (block is null)
        {
            Logger.Log(prefix: nameof(SampleAPO), message: $"Control block unavailable: {error}");
            return;
        }

        if (!VirtualLock(block.Pointer, (nuint)block.SizeInBytes))
        {
            block.Dispose();
            Logger.Log(nameof(SampleAPO), "Control block could not be made resident.");
            return;
        }

        _controlBlock = block;

        Logger.Log(prefix: nameof(SampleAPO), message: $"Control block '{block.Name}' ready.");
    }

    private void CloseControlBlock()
    {
        _controlBlock?.Dispose();
        _controlBlock = null;
    }

    [StructLayout(LayoutKind.Sequential)]
    public struct APOParameters
    {
        public int MasterPower;
        public float MasterVolume;
        public float BassFrequency;
        public float BassDecibel;
        public float ClarityDecibel;
    }
}