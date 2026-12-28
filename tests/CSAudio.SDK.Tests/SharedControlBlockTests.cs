using System.Runtime.InteropServices;
using CSAudio.SDK.InterProcCom;

namespace CSAudio.SDK.Tests;

/// <summary>
///     Verifies the shared control block that an APO uses to receive parameters from a UI in
///     another session.
/// </summary>
public sealed class SharedControlBlockTests
{
    [Test]
    [Arguments((string?)null)]
    [Arguments("")]
    [Arguments("  ")]
    [Arguments(@"Global\   ")]
    [Arguments(@"Local\")]
    public async Task CreateOrOpen_RejectsMissingName(string? name)
    {
        using SharedControlBlock? block = SharedControlBlock.CreateOrOpen(name, sizeof(float), out string error);

        await Assert.That(block).IsNull();
        await Assert.That(error).IsNotEmpty();
    }

    [Test]
    public async Task CreateOrOpen_RejectsZeroSize() => await AssertInvalidSizeRejected(0);

    [Test]
    public async Task CreateOrOpen_RejectsOneByte() => await AssertInvalidSizeRejected(1);

    [Test]
    public async Task CreateOrOpen_RejectsThreeBytes() => await AssertInvalidSizeRejected(3);

    private static async Task AssertInvalidSizeRejected(int size)
    {
        using SharedControlBlock? block =
            SharedControlBlock.CreateOrOpen("CSAudio_Tests_Invalid", size, out string error);

        await Assert.That(block).IsNull();
        await Assert.That(error).IsNotEmpty();
    }

    [Test]
    public async Task CreateOrOpen_CreatesBlockInGlobalNamespace()
    {
        string name = $"CSAudio_Tests_{Guid.NewGuid():N}";

        using SharedControlBlock? block = SharedControlBlock.CreateOrOpen(name, sizeof(float), out string error);

        if (block is null)
        {
            // Creating a section in the Global\ namespace requires SeCreateGlobalPrivilege,
            // which a normal interactive user does not hold - the APO runs as LOCAL SERVICE and
            // does. The test therefore only documents the failure mode in that case.
            await Assert.That(error).IsNotEmpty();
            return;
        }

        await Assert.That(block.Name).IsEqualTo($@"Global\{name}");
        await Assert.That(block.SizeInBytes).IsEqualTo(sizeof(float));
        await Assert.That(block.Pointer).IsNotEqualTo(nint.Zero);

        block.Value = 0.25f;
        await Assert.That(Math.Round(block.Value, 3)).IsEqualTo(0.25);
    }

    [Test]
    public async Task Controller_CreatesBlockAndPublishesBeforeApoOpensIt()
    {
        string name = $@"Local\CSAudio_Tests_{Guid.NewGuid():N}";
        using SnapshotController controller = new(name);
        await Assert.That(controller.IsConnected).IsFalse();

        Snapshot initial = new(7, ~7L);
        await Assert.That(controller.WriteAll(in initial)).IsTrue();
        await Assert.That(controller.IsConnected).IsTrue();

        using SharedControlBlock<Snapshot> apo = await OpenViewAsync(name);
        await Assert.That(apo.Name).IsEqualTo(controller.ControlBlockName);
        await Assert.That(apo.TryRead(out Snapshot value)).IsTrue();
        await Assert.That(value).IsEqualTo(initial);

        controller.Dispose();
        await Assert.That(controller.IsConnected).IsFalse();
        await Assert.That(apo.TryRead(out value)).IsTrue();
        await Assert.That(value).IsEqualTo(initial);
    }

    [Test]
    public async Task TryReadAndTryWrite_RespectOddSequenceAndWraparound()
    {
        // A session-local mapping exercises real, separate views without requiring SeCreateGlobalPrivilege.
        string name = $@"Local\CSAudio_Tests_{Guid.NewGuid():N}";
        using SharedControlBlock<Snapshot> writer = await OpenViewAsync(name);
        using SharedControlBlock<Snapshot> reader = await OpenViewAsync(name);

        Snapshot first = new(1, ~1L);
        Snapshot second = new(2, ~2L);
        await Assert.That(writer.TryWrite(in first)).IsTrue();
        await Assert.That(reader.TryRead(out Snapshot value, out uint sequence)).IsTrue();
        await Assert.That(value).IsEqualTo(first);
        await Assert.That(sequence).IsEqualTo(2u);

        await Assert.That(writer.TryWrite(in second)).IsTrue();
        await Assert.That(reader.TryWrite(in first, sequence)).IsFalse();
        await Assert.That(reader.TryRead(out value)).IsTrue();
        await Assert.That(value).IsEqualTo(second);

        nint header = writer.Pointer;
        Marshal.WriteInt32(header, sizeof(uint), 0x12345678);
        WriteSequence(header, uint.MaxValue);
        await Assert.That(reader.TryRead(out value)).IsFalse();
        await Assert.That(value).IsEqualTo(default);
        await Assert.That(writer.TryWrite(in first)).IsFalse();

        WriteSequence(header, uint.MaxValue - 1);
        await Assert.That(writer.TryWrite(in first)).IsTrue();
        await Assert.That(reader.TryRead(out value, out sequence)).IsTrue();
        await Assert.That(value).IsEqualTo(first);
        await Assert.That(sequence).IsEqualTo(0u);
        await Assert.That(Marshal.ReadInt32(header, sizeof(uint))).IsEqualTo(0x12345678);

        WriteSequence(header, uint.MaxValue);
        await Assert.That(writer.ForceWrite(in second)).IsTrue();
        await Assert.That(reader.TryRead(out value, out sequence)).IsTrue();
        await Assert.That(value).IsEqualTo(second);
        await Assert.That(sequence).IsEqualTo(2u);
        await Assert.That(Marshal.ReadInt32(header, sizeof(uint))).IsEqualTo(0x12345678);
        await Assert.That(reader.TryWriteInitial(in first)).IsFalse();

        await Assert.That(writer.ForceWrite(in first)).IsTrue();
        await Assert.That(reader.TryRead(out value, out sequence)).IsTrue();
        await Assert.That(value).IsEqualTo(first);
        await Assert.That(sequence).IsEqualTo(4u);

        // Dispose early to exercise the closed view. The using declaration also covers earlier failures.
        writer.Dispose();
        await Assert.That(writer.Pointer).IsEqualTo(nint.Zero);
        await Assert.That(writer.TryRead(out Snapshot disposedValue, out uint disposedSequence)).IsFalse();
        await Assert.That(disposedValue).IsEqualTo(default);
        await Assert.That(disposedSequence).IsEqualTo(0u);
        await Assert.That(writer.TryWrite(in second)).IsFalse();
        await Assert.That(writer.TryWriteInitial(in second)).IsFalse();
        await Assert.That(writer.ForceWrite(in second)).IsFalse();
        await Assert.That(reader.TryRead(out value, out sequence)).IsTrue();
        await Assert.That(value).IsEqualTo(first);
        await Assert.That(sequence).IsEqualTo(4u);

        await Assert.That(reader.TryWrite(in second, sequence)).IsTrue();
        await Assert.That(reader.TryRead(out value, out sequence)).IsTrue();
        await Assert.That(value).IsEqualTo(second);
        await Assert.That(sequence).IsEqualTo(6u);
    }

    [Test]
    public async Task TryRead_OnlyReturnsCompleteConcurrentSnapshots(CancellationToken cancellationToken)
    {
        const int writes = 50_000;
        string name = $@"Local\CSAudio_Tests_{Guid.NewGuid():N}";
        using SharedControlBlock<Snapshot> writer = await OpenViewAsync(name);
        using SharedControlBlock<Snapshot> reader = await OpenViewAsync(name);
        await Assert.That(writer.TryWrite(new Snapshot(0, ~0L))).IsTrue();

        Task publishing = Task.Run(async () =>
        {
            for (long i = 1; i <= writes; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await Assert.That(writer.TryWrite(new Snapshot(i, ~i))).IsTrue();
            }
        }, cancellationToken);

        try
        {
            for (int i = 0; i < writes; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (reader.TryRead(out Snapshot snapshot))
                {
                    await Assert.That(snapshot.Complement).IsEqualTo(~snapshot.Value);
                }
            }
        }
        finally
        {
            await publishing;
        }

        await Assert.That(reader.TryRead(out Snapshot final)).IsTrue();
        await Assert.That(final).IsEqualTo(new Snapshot(writes, ~(long)writes));
    }

    private static async Task<SharedControlBlock<Snapshot>> OpenViewAsync(string name)
    {
        SharedControlBlock<Snapshot>? view = SharedControlBlock<Snapshot>.CreateOrOpen(name, out string error);
        return await Assert.That(view).IsNotNull().Because(error);
    }

    private static unsafe void WriteSequence(nint header, uint sequence)
        => Volatile.Write(ref *(uint*)header, sequence);

    private sealed class SnapshotController(string name) : APOControllerBase<Snapshot>(name);

    private readonly record struct Snapshot(long Value, long Complement);
}