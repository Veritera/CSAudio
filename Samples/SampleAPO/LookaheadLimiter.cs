namespace CSAudio.Samples;

internal sealed class LookaheadLimiter
{
    internal const int LookaheadMilliseconds = 2;
    private const int PeakHoldMilliseconds = 20;
    private const int BypassFadeMilliseconds = 5;
    private const double Ceiling = 0.8912509381337456;
    private const double ReleaseSeconds = 0.060;

    private readonly double[] _delay;
    private readonly float[] _dryDelay;
    private readonly int _fadeFrames;
    private readonly double[] _gainHistory;
    private readonly (long Frame, double Peak)[] _peaks;
    private readonly int _peakWindowFrames;
    private readonly double _releaseStep;

    private int _delayOffset;
    private int _wetFrames;
    private int _gainIndex;
    private int _peakHead;
    private int _peakTail;
    private long _frameIndex;
    private double _gainSum;
    private double _gain;

    internal LookaheadLimiter(uint sampleRate, int channels)
    {
        DelayFrames = Math.Max(1, (int)(((sampleRate * (long)LookaheadMilliseconds) + 500) / 1000));
        _delay = new double[DelayFrames * channels];
        _dryDelay = new float[_delay.Length];
        _fadeFrames = Math.Max(1, (int)(((sampleRate * (long)BypassFadeMilliseconds) + 500) / 1000));
        _gainHistory = new double[DelayFrames + 1];
        int holdFrames = (int)(((sampleRate * (long)PeakHoldMilliseconds) + 999) / 1000);
        _peakWindowFrames = DelayFrames + holdFrames;
        _peaks = new (long, double)[_peakWindowFrames + 2];
        _releaseStep = 1.0 - Math.Exp(-1.0 / (ReleaseSeconds * sampleRate));
        Reset();
    }

    internal int DelayFrames { get; }

    internal void Reset()
    {
        Array.Clear(_delay);
        Array.Clear(_dryDelay);
        Array.Fill(_gainHistory, 1.0);
        _delayOffset = _gainIndex = _peakHead = _peakTail = 0;
        _frameIndex = 0;
        _wetFrames = 0;
        _gainSum = _gainHistory.Length;
        _gain = 1.0;
    }

    internal bool ProcessFrame(ReadOnlySpan<double> input, ReadOnlySpan<float> dryInput, Span<float> output,
        double peak, bool enabled)
    {
        double windowPeak = UpdateWindowPeak(peak);
        double requiredGain = windowPeak > Ceiling ? Ceiling / windowPeak : 1.0;

        _gainSum += requiredGain - _gainHistory[_gainIndex];
        _gainHistory[_gainIndex] = requiredGain;
        _gainIndex = (_gainIndex + 1) % _gainHistory.Length;
        double targetGain = Math.Clamp(_gainSum / _gainHistory.Length, 0.0, 1.0);
        _gain = targetGain < _gain ? targetGain : _gain + ((targetGain - _gain) * _releaseStep);

        bool hasSignal = false;
        _wetFrames = Math.Clamp(_wetFrames + (enabled ? 1 : -1), 0, _fadeFrames);
        double wetMix = (double)_wetFrames / _fadeFrames;
        double dryMix = 1.0 - wetMix;
        Span<double> delayedFrame = _delay.AsSpan(_delayOffset, input.Length);
        Span<float> dryFrame = _dryDelay.AsSpan(_delayOffset, input.Length);

        for (int channel = 0; channel < input.Length; channel++)
        {
            double wet = Math.Clamp(delayedFrame[channel] * _gain, -Ceiling, Ceiling);
            float sample = (float)((dryFrame[channel] * dryMix) + (wet * wetMix));
            float currentDry = dryInput.IsEmpty ? 0f : dryInput[channel];
            dryFrame[channel] = float.IsFinite(currentDry) ? currentDry : 0f;
            delayedFrame[channel] = input[channel];
            output[channel] = sample;
            hasSignal |= sample != 0f;
        }

        _delayOffset += input.Length;

        if (_delayOffset == _delay.Length)
        {
            _delayOffset = 0;
        }

        return hasSignal;
    }

    private double UpdateWindowPeak(double peak)
    {
        long oldestFrame = _frameIndex - _peakWindowFrames;

        if (_peakHead != _peakTail && _peaks[_peakHead].Frame < oldestFrame)
        {
            _peakHead = (_peakHead + 1) % _peaks.Length;
        }

        while (_peakHead != _peakTail)
        {
            int last = _peakTail == 0 ? _peaks.Length - 1 : _peakTail - 1;
            if (_peaks[last].Peak > peak)
            {
                break;
            }

            _peakTail = last;
        }

        _peaks[_peakTail] = (_frameIndex++, peak);
        _peakTail = (_peakTail + 1) % _peaks.Length;
        return _peaks[_peakHead].Peak;
    }
}