using CSAudio.SDK.APO;
using CSAudio.SDK.APO.Activation;
using CSAudio.SDK.APO.Registration;
using CSAudio.SDK.Tests.TestAPOs;
using Microsoft.Win32;

namespace CSAudio.SDK.Tests;

/// <summary>
///     Verifies the registry plan that <c>DllRegisterServer</c> writes, without touching
///     <c>HKLM</c>.
/// </summary>
public sealed class RegistrationTests
{
    private const string ModulePath = @"C:\Windows\System32\CSAudio.TestAPO.dll";
    private const string ClassId = "{11111111-2222-3333-4444-555555555555}";

    private static APOFactoryEntry Entry() => new(
        TestVolumeAPO.Metadata.ClassId,
        TestVolumeAPO.Metadata,
        static () => new TestVolumeAPO());

    [Test]
    public async Task Plan_ContainsComRegistration()
    {
        IReadOnlyList<APORegistryKey> plan = APORegistration.Create(Entry(), ModulePath);

        APORegistryKey clsidKey = await Assert.That(plan.Where(key => key.Path == $@"CLSID\{ClassId}")).HasSingleItem();
        await Assert.That(clsidKey.Values).Contains(value => value.Name is null && value.Value is "CSAudio Test APO");

        APORegistryKey inprocKey = await Assert.That(plan.Where(key => key.Path == $@"CLSID\{ClassId}\InprocServer32"))
            .HasSingleItem();
        await Assert.That(inprocKey.Values).Contains(value => value.Name is null && value.Value is ModulePath);
        await Assert.That(inprocKey.Values).Contains(value => value is { Name: "ThreadingModel", Value: "Both" });
    }

    [Test]
    public async Task Plan_ContainsAudioEngineRegistration()
    {
        IReadOnlyList<APORegistryKey> plan = APORegistration.Create(Entry(), ModulePath);

        APORegistryKey apoKey = await Assert
            .That(plan.Where(key => key.Path == $@"AudioEngine\AudioProcessingObjects\{ClassId}")).HasSingleItem();

        Dictionary<string, APORegistryValue> values = apoKey.Values.ToDictionary(value => value.Name!);

        await Assert.That(values["FriendlyName"].Value).IsEqualTo("CSAudio Test APO");
        await Assert.That(values["Copyright"].Value).IsEqualTo("Copyright 2026 Veritera");
        await Assert.That(values["MajorVersion"].Value).IsEqualTo(1);
        await Assert.That(values["MinorVersion"].Value).IsEqualTo(2);
        await Assert.That(values["Flags"].Value).IsEqualTo((int)Native.APOFlag.Default);
        await Assert.That(values["MinInputConnections"].Value).IsEqualTo(1);
        await Assert.That(values["MaxInputConnections"].Value).IsEqualTo(1);
        await Assert.That(values["MinOutputConnections"].Value).IsEqualTo(1);
        await Assert.That(values["MaxOutputConnections"].Value).IsEqualTo(2);
        await Assert.That(values["MaxInstances"].Value).IsEqualTo(-1);

        // One interface only - CRegAPOProperties<1> semantics, see APOBase.BuildRegistrationProperties.
        await Assert.That(values["NumAPOInterfaces"].Value).IsEqualTo(1);
        await Assert.That(values["APOInterface0"].Value).IsEqualTo("{FD7F2B29-24D0-4B5C-B177-592C39F9CA10}");
        await Assert.That(values.ContainsKey("APOInterface1")).IsFalse();

        foreach (APORegistryValue value in values.Values)
        {
            await Assert.That(value.Kind is RegistryValueKind.String or RegistryValueKind.DWord).IsTrue();
        }
    }

    [Test]
    public async Task Plan_ConsistsOfThreeKeys()
    {
        IReadOnlyList<APORegistryKey> plan = APORegistration.Create(Entry(), ModulePath);

        await Assert.That(plan.Count).IsEqualTo(3);
        await Assert.That(plan[0].Path).IsEqualTo($@"CLSID\{ClassId}");
        await Assert.That(plan[1].Path).IsEqualTo($@"CLSID\{ClassId}\InprocServer32");
        await Assert.That(plan[2].Path).IsEqualTo($@"AudioEngine\AudioProcessingObjects\{ClassId}");
    }

    [Test]
    public async Task Plan_RejectsMissingModulePath()
    {
        await Assert.That(() => APORegistration.Create(Entry(), string.Empty)).ThrowsExactly<ArgumentException>();
    }

    [Test]
    [Arguments(EffectType.None, 0)]
    [Arguments(EffectType.StreamEffect | EffectType.EndpointEffect, 2)]
    [Arguments(EffectType.All, 3)]
    public async Task EndpointPropertyKeys_ContainOneOfEachKindPerEffect(EffectType effects, int count)
    {
        await Assert.That(effects.GetClassIDPropertyKeys().Distinct().Count()).IsEqualTo(count);
        await Assert.That(effects.GetMultiClassIDPropertyKeys().Distinct().Count()).IsEqualTo(count);
        await Assert.That(effects.GetProcessingModesPropertyKeys().Distinct().Count()).IsEqualTo(count);
    }
}