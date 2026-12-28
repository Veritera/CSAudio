using System.Runtime.InteropServices;

namespace CSAudio.Native.Riff;

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct RiffWaveInstrument
{
    /// <summary>Four-character code <c>inst</c> for the WAVE instrument chunk.</summary>
    public const uint ChunkId = 'i' | ('n' << 8) | ('s' << 16) | ('t' << 24);

    public byte UnshiftedNote;
    public sbyte FineTune;
    public sbyte Gain;
    public byte LowNote;
    public byte HighNote;
    public byte LowVelocity;
    public byte HighVelocity;
}