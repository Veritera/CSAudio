using CSAudio.Common.Identifiers;

namespace CSAudio.Common.Tests;

public sealed class GuidExtensionsTests
{
    // Independent GUID vectors derived from DEFINE_MMREG_MID_GUID and DEFINE_MMREG_PID_GUID in mmreg.h.
    [Test]
    [Arguments((ushort)0x0000, "d5a47fa7-6d98-11d1-a21a-00a0c9223196", true)]
    [Arguments((ushort)0xFFFE, "d5a57fa5-6d98-11d1-a21a-00a0c9223196", true)]
    [Arguments((ushort)0xFFFF, "d5a57fa6-6d98-11d1-a21a-00a0c9223196", false)]
    public async Task MidMatchesWindowsLayout(ushort id, string reference, bool isCompatible)
    {
        Guid guid = new(reference);

        await Assert.That(Guid.CreateMid(id)).IsEqualTo(guid);
        await Assert.That(guid.ExtractMid()).IsEqualTo(id);
        await Assert.That(guid.IsCompatibleMid()).IsEqualTo(isCompatible);
        await Assert.That(guid.TryExtractMid(out ushort extracted)).IsEqualTo(isCompatible);
        await Assert.That(extracted).IsEqualTo(isCompatible ? id : (ushort)0);
    }

    [Test]
    [Arguments((ushort)0x0000, "e36dc2ac-6d9a-11d1-a21a-00a0c9223196", true)]
    [Arguments((ushort)0xFFFE, "e36ec2aa-6d9a-11d1-a21a-00a0c9223196", true)]
    [Arguments((ushort)0xFFFF, "e36ec2ab-6d9a-11d1-a21a-00a0c9223196", false)]
    public async Task PidMatchesWindowsLayout(ushort id, string reference, bool isCompatible)
    {
        Guid guid = new(reference);

        await Assert.That(Guid.CreatePid(id)).IsEqualTo(guid);
        await Assert.That(guid.ExtractPid()).IsEqualTo(id);
        await Assert.That(guid.IsCompatiblePid()).IsEqualTo(isCompatible);
        await Assert.That(guid.TryExtractPid(out ushort extracted)).IsEqualTo(isCompatible);
        await Assert.That(extracted).IsEqualTo(isCompatible ? id : (ushort)0);
    }

    [Test]
    public async Task MidAndPidHaveDistinctLayouts()
    {
        Guid mid = Guid.CreateMid(1);
        Guid pid = Guid.CreatePid(1);

        await Assert.That(mid.IsCompatiblePid()).IsFalse();
        await Assert.That(mid.TryExtractPid(out _)).IsFalse();
        await Assert.That(pid.IsCompatibleMid()).IsFalse();
        await Assert.That(pid.TryExtractMid(out _)).IsFalse();
    }

    [Test]
    [Arguments("d5a47fa8-6d98-11d1-a21a-00a0c9223197")]
    [Arguments("e36dc2ad-6d9a-11d1-a21a-00a0c9223197")]
    [Arguments("d5a47fa6-6d98-11d1-a21a-00a0c9223196")]
    [Arguments("e36dc2ab-6d9a-11d1-a21a-00a0c9223196")]
    public async Task IncompatibleGuidsAreRejected(string reference)
    {
        Guid guid = new(reference);

        await Assert.That(guid.IsCompatibleMid()).IsFalse();
        await Assert.That(guid.TryExtractMid(out _)).IsFalse();
        await Assert.That(guid.IsCompatiblePid()).IsFalse();
        await Assert.That(guid.TryExtractPid(out _)).IsFalse();
    }
}