using System.Runtime.CompilerServices;
using CSAudio.Native;

namespace CSAudio.SDK.Tests;

/// <summary>
///     Verifies that the managed <c>APOInit*</c> mirrors match the native layout from
///     <c>audioenginebaseapo.h</c> and <c>audioengineextensionapo.h</c>.
/// </summary>
/// <remarks>
///     The audio engine chooses the variant by what the APO supports and passes it to
///     <c>Initialize</c>. If a mirror is wrong, an APO reads garbage - and a mismatch in
///     <c>cbSize</c> would make the variant undetectable, so both the total size and the
///     offsets of the fields that matter are pinned here.
/// </remarks>
public sealed class InitBlockLayoutTests
{
    [Test]
    public async Task SystemEffects_HasNativeSize()
    {
        await Assert.That(Unsafe.SizeOf<APOInitSystemEffects>()).IsEqualTo(56);
        await Assert.That(Unsafe.SizeOf<APOInitSystemEffects2>()).IsEqualTo(88);
        await Assert.That(Unsafe.SizeOf<APOInitSystemEffects3>()).IsEqualTo(80);
        await Assert.That(Unsafe.SizeOf<APOInitBaseStruct>()).IsEqualTo(20);
    }

    [Test]
    public async Task SystemEffects3_FieldsAreAtNativeOffsets()
    {
        (int APOInit, int EndpointProperties, int ServiceProvider, int DeviceCollection, int
            SoftwareIoDeviceInCollection, int SoftwareIoConnectorIndex, int AudioProcessingMode, int
            InitializeForDiscoveryOnly) offsets = GetOffsets();
        await Assert.That(offsets.APOInit).IsEqualTo(0);
        await Assert.That(offsets.EndpointProperties).IsEqualTo(24);
        await Assert.That(offsets.ServiceProvider).IsEqualTo(32);
        await Assert.That(offsets.DeviceCollection).IsEqualTo(40);
        await Assert.That(offsets.SoftwareIoDeviceInCollection).IsEqualTo(48);
        await Assert.That(offsets.SoftwareIoConnectorIndex).IsEqualTo(52);
        await Assert.That(offsets.AudioProcessingMode).IsEqualTo(56);
        await Assert.That(offsets.InitializeForDiscoveryOnly).IsEqualTo(72);
        return;

        static unsafe (int APOInit,
            int EndpointProperties,
            int ServiceProvider,
            int DeviceCollection,
            int SoftwareIoDeviceInCollection,
            int SoftwareIoConnectorIndex,
            int AudioProcessingMode,
            int InitializeForDiscoveryOnly) GetOffsets()
        {
            APOInitSystemEffects3 value = default;
            APOInitSystemEffects3* block = &value;
            return (
                (int)((byte*)&block->APOInit - (byte*)block),
                (int)((byte*)&block->EndpointProperties - (byte*)block),
                (int)((byte*)&block->ServiceProvider - (byte*)block),
                (int)((byte*)&block->DeviceCollection - (byte*)block),
                (int)((byte*)&block->SoftwareIoDeviceInCollection - (byte*)block),
                (int)((byte*)&block->SoftwareIoConnectorIndex - (byte*)block),
                (int)((byte*)&block->AudioProcessingMode - (byte*)block),
                (int)((byte*)&block->InitializeForDiscoveryOnly - (byte*)block));
        }
    }

    [Test]
    public async Task SystemEffects2_FieldsAreAtNativeOffsets()
    {
        (int APOEndpointProperties, int APOSystemEffectsProperties, int Reserved, int DeviceCollection, int
            SoftwareIODeviceCollection, int SoftwareIOConnectorIndex, int AudioProcessingMode, int
            InitializeForDiscoveryOnly) offsets = GetOffsets();
        await Assert.That(offsets.APOEndpointProperties).IsEqualTo(24);
        await Assert.That(offsets.APOSystemEffectsProperties).IsEqualTo(32);
        await Assert.That(offsets.Reserved).IsEqualTo(40);
        await Assert.That(offsets.DeviceCollection).IsEqualTo(48);
        await Assert.That(offsets.SoftwareIODeviceCollection).IsEqualTo(56);
        await Assert.That(offsets.SoftwareIOConnectorIndex).IsEqualTo(60);
        await Assert.That(offsets.AudioProcessingMode).IsEqualTo(64);
        await Assert.That(offsets.InitializeForDiscoveryOnly).IsEqualTo(80);
        return;

        static unsafe (int APOEndpointProperties,
            int APOSystemEffectsProperties,
            int Reserved,
            int DeviceCollection,
            int SoftwareIODeviceCollection,
            int SoftwareIOConnectorIndex,
            int AudioProcessingMode,
            int InitializeForDiscoveryOnly) GetOffsets()
        {
            APOInitSystemEffects2 value = default;
            APOInitSystemEffects2* block = &value;
            return (
                (int)((byte*)&block->APOEndpointProperties - (byte*)block),
                (int)((byte*)&block->APOSystemEffectsProperties - (byte*)block),
                (int)((byte*)&block->Reserved - (byte*)block),
                (int)((byte*)&block->DeviceCollection - (byte*)block),
                (int)((byte*)&block->SoftwareIODeviceCollection - (byte*)block),
                (int)((byte*)&block->SoftwareIOConnectorIndex - (byte*)block),
                (int)((byte*)&block->AudioProcessingMode - (byte*)block),
                (int)((byte*)&block->InitializeForDiscoveryOnly - (byte*)block));
        }
    }
}