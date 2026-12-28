using CSAudio.Common;
using CSAudio.SDK.APO.Processing;

namespace CSAudio.SDK.Tests;

public sealed class AudioFrameContextTests
{
    [Test]
    public async Task AsSpan_ClampsTheWidenedProductToIntMaxValue()
    {
        // Inspect the computed length without dereferencing the sentinel address.
        AudioFrameContext context = new(1, uint.MaxValue, uint.MaxValue, APOBufferFlags.Valid);

        await Assert.That(context.AsSpan<float>(uint.MaxValue).Length).IsEqualTo(int.MaxValue);
    }

    [Test]
    public async Task AsSpan_RespectsMaxFrameCount()
    {
        await Assert.That(GetSpanLength(2, 2)).IsEqualTo(4);
    }

    [Test]
    [Arguments(1, 0)]
    [Arguments(7, 1)]
    [Arguments(16, 4)]
    public async Task AsSpan_UsesOnlyCompleteElementsWithinByteCapacity(int bufferBytes, int expectedLength)
    {
        await Assert.That(GetSpanLength(uint.MaxValue, uint.MaxValue, (ulong)bufferBytes)).IsEqualTo(expectedLength);
    }

    private static unsafe int GetSpanLength(uint maxFrames, uint requestedFrames, ulong bufferBytes = ulong.MaxValue)
    {
        int* buffer = stackalloc int[4];
        AudioFrameContext context = new((nint)buffer, uint.MaxValue, maxFrames, APOBufferFlags.Valid, bufferBytes);
        return context.AsSpan<int>(requestedFrames).Length;
    }
}