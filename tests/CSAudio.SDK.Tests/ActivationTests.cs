using System.Runtime.InteropServices;
using CSAudio.Native;
using CSAudio.SDK.APO;
using CSAudio.SDK.APO.Activation;
using CSAudio.SDK.Tests.Helpers;
using CSAudio.SDK.Tests.TestAPOs;

namespace CSAudio.SDK.Tests;

/// <summary>
///     Verifies the COM activation chain: <c>DllGetClassObject</c>, <c>IClassFactory</c>,
///     <c>QueryInterface</c>, lifetime management and aggregation behaviour.
/// </summary>
public sealed class ActivationTests
{
    private static readonly Guid TestClassId = new("11111111-2222-3333-4444-555555555555");

    [Test]
    public async Task DllGetClassObject_ReturnsClassFactory_ForKnownClsid()
    {
        int hr = COMTestHost.DllGetClassObject(TestClassId, COMTestHost.IID_IClassFactory, out nint factory);

        await Assert.That(hr).IsEqualTo(COMTestHost.S_OK);
        await Assert.That(factory).IsNotEqualTo(nint.Zero);

        COMTestHost.Release(factory);
    }

    [Test]
    public async Task DllGetClassObject_ReturnsClassNotAvailable_ForUnknownClsid()
    {
        Guid unknown = new("AAAAAAAA-BBBB-CCCC-DDDD-EEEEEEEEEEEE");

        int hr = COMTestHost.DllGetClassObject(unknown, COMTestHost.IID_IClassFactory, out nint factory);

        await Assert.That(hr).IsEqualTo(COMTestHost.CLASS_E_CLASSNOTAVAILABLE);
        await Assert.That(factory).IsEqualTo(nint.Zero);
    }

    [Test]
    public async Task DllGetClassObject_ReturnsNoInterface_ForUnsupportedIid()
    {
        int hr = COMTestHost.DllGetClassObject(TestClassId, APOMetadataAttribute.IID_IAudioProcessingObject,
            out nint pointer);

        await Assert.That(hr).IsEqualTo(COMTestHost.E_NOINTERFACE);
        await Assert.That(pointer).IsEqualTo(nint.Zero);
    }

    [Test]
    public async Task DllGetClassObject_ReturnsPointerError_ForNullArguments()
    {
        await Assert.That(GetClassObject(nullClassId: true)).IsEqualTo(COMTestHost.E_POINTER);
        await Assert.That(GetClassObject(nullInterfaceId: true)).IsEqualTo(COMTestHost.E_POINTER);
        await Assert.That(GetClassObject(nullResult: true)).IsEqualTo(COMTestHost.E_POINTER);
        return;

        static unsafe int GetClassObject(bool nullClassId = false, bool nullInterfaceId = false,
            bool nullResult = false)
        {
            Guid classId = TestClassId;
            Guid interfaceId = COMTestHost.IID_IClassFactory;
            nint pointer = nint.Zero;
            return APOHost.DllGetClassObject(nullClassId ? null : &classId, nullInterfaceId ? null : &interfaceId,
                nullResult ? null : &pointer, Generated.APOFactoryTable.Entries);
        }
    }

    [Test]
    public async Task CreateInstance_RejectsAggregatedCreationForApoInterface()
    {
        await Assert.That(COMTestHost.DllGetClassObject(TestClassId, COMTestHost.IID_IClassFactory, out nint factory))
            .IsEqualTo(COMTestHost.S_OK);

        try
        {
            int hr = COMTestHost.CreateInstance(factory, factory, APOMetadataAttribute.IID_IAudioProcessingObject,
                out nint apo);

            await Assert.That(hr).IsEqualTo(COMTestHost.E_NOINTERFACE);
            await Assert.That(apo).IsEqualTo(nint.Zero);
        }
        finally
        {
            COMTestHost.Release(factory);
        }
    }

    [Test]
    public async Task CreateInstance_RejectsUnsupportedInterface()
    {
        await Assert.That(COMTestHost.DllGetClassObject(TestClassId, COMTestHost.IID_IClassFactory, out nint factory))
            .IsEqualTo(COMTestHost.S_OK);

        try
        {
            Guid unsupported = new("DEADBEEF-0000-0000-0000-000000000000");

            await Assert.That(COMTestHost.CreateInstance(factory, nint.Zero, unsupported, out nint pointer))
                .IsEqualTo(COMTestHost.E_NOINTERFACE);
            await Assert.That(pointer).IsEqualTo(nint.Zero);
        }
        finally
        {
            COMTestHost.Release(factory);
        }
    }

    [Test]
    public async Task Instance_ExposesAllApoInterfaces()
    {
        using APOClient apo = COMTestHost.CreateApo(TestClassId);

        foreach (Guid interfaceId in new[]
                 {
                     COMTestHost.IID_IUnknown, APOMetadataAttribute.IID_IAudioProcessingObject,
                     APOMetadataAttribute.IID_IAudioProcessingObjectRT,
                     APOMetadataAttribute.IID_IAudioProcessingObjectConfiguration,
                     APOMetadataAttribute.IID_IAudioSystemEffects, APOMetadataAttribute.IID_IAudioSystemEffects2,
                     APOMetadataAttribute.IID_IAudioSystemEffects3
                 })
        {
            await Assert.That(COMTestHost.QueryInterface(apo.Pointer, interfaceId, out nint pointer))
                .IsEqualTo(COMTestHost.S_OK);
            await Assert.That(pointer).IsNotEqualTo(nint.Zero);

            // Every interface of the same object must have the same COM identity.
            await Assert.That(COMTestHost.QueryInterface(apo.Pointer, interfaceId, out nint second))
                .IsEqualTo(COMTestHost.S_OK);
            await Assert.That(second).IsEqualTo(pointer);

            COMTestHost.Release(second);
            COMTestHost.Release(pointer);
        }
    }

    [Test]
    public async Task ProcessingOnlyInstance_OmitsSystemEffects()
    {
        using APOClient apo = COMTestHost.CreateApo(StrictFormatAPO.Metadata.ClassId);
        foreach (Guid iid in new[]
                 {
                     typeof(IAudioSystemEffects).GUID, typeof(IAudioSystemEffects2).GUID,
                     typeof(IAudioSystemEffects3).GUID
                 })
        {
            await Assert.That(COMTestHost.QueryInterface(apo.Pointer, iid, out nint pointer))
                .IsEqualTo(COMTestHost.E_NOINTERFACE);
            await Assert.That(pointer).IsEqualTo(nint.Zero);
        }
    }

    [Test]
    public async Task Instance_DoesNotExposeForeignInterfaces()
    {
        using APOClient apo = COMTestHost.CreateApo(TestClassId);

        Guid unsupported = new("DEADBEEF-0000-0000-0000-000000000000");

        await Assert.That(COMTestHost.QueryInterface(apo.Pointer, unsupported, out nint pointer))
            .IsEqualTo(COMTestHost.E_NOINTERFACE);
        await Assert.That(pointer).IsEqualTo(nint.Zero);
    }

    [Test]
    public async Task Instance_UsesReferenceCounting()
    {
        int before = APOLifetimeManager.InstanceCount;

        using (APOClient apo = COMTestHost.CreateApo(TestClassId))
        {
            await Assert.That(APOLifetimeManager.InstanceCount).IsEqualTo(before + 1);

            uint count = COMTestHost.AddRef(apo.Pointer);
            await Assert.That(count >= 2).IsTrue();
            COMTestHost.Release(apo.Pointer);
        }

        // The runtime keeps the managed instance alive while the native reference count is
        // greater than zero and drops it afterward; the finalizer decrements the counter.
        // Instances created by earlier tests may be finalized here as well, so only an upper
        // bound can be asserted.
        for (int i = 0; i < 10 && APOLifetimeManager.InstanceCount > before; i++)
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        await Assert.That(APOLifetimeManager.InstanceCount <= before).IsTrue()
            .Because($"live instances: {APOLifetimeManager.InstanceCount}, expected at most {before}");
    }

    [Test]
    public async Task LockServer_TracksLocksWhileDllCanUnloadNowAlwaysReturnsSFalse()
    {
        await Assert.That(COMTestHost.DllGetClassObject(TestClassId, COMTestHost.IID_IClassFactory, out nint factory))
            .IsEqualTo(COMTestHost.S_OK);

        try
        {
            await Assert.That(APOLifetimeManager.LockCount).IsEqualTo(0);
            await Assert.That(APOHost.DllCanUnloadNow()).IsEqualTo(COMTestHost.S_FALSE);

            await Assert.That(COMTestHost.LockServer(factory, true)).IsEqualTo(COMTestHost.S_OK);
            try
            {
                await Assert.That(APOLifetimeManager.LockCount).IsEqualTo(1);
                await Assert.That(APOHost.DllCanUnloadNow()).IsEqualTo(COMTestHost.S_FALSE);
            }
            finally
            {
                await Assert.That(COMTestHost.LockServer(factory, false)).IsEqualTo(COMTestHost.S_OK);
            }

            await Assert.That(APOLifetimeManager.LockCount).IsEqualTo(0);
            await Assert.That(APOHost.DllCanUnloadNow()).IsEqualTo(COMTestHost.S_FALSE);
        }
        finally
        {
            COMTestHost.Release(factory);
        }
    }

    [Test]
    public async Task RegistrationProperties_ExposeGeneratedMetadata()
    {
        using APOClient apo = COMTestHost.CreateApo(TestClassId);

        nint first = nint.Zero;
        nint second = nint.Zero;
        try
        {
            await Assert.That(GetRegistrationProperties(apo, out first)).IsEqualTo(COMTestHost.S_OK);
            await Assert.That(first).IsNotEqualTo(nint.Zero);

            (APORegistrationProperties properties, string friendlyName, Guid interfaceId) =
                ReadRegistrationProperties(first);
            await Assert.That(properties.ClassId).IsEqualTo(TestClassId);
            await Assert.That(properties.Flags).IsEqualTo(APOFlag.Default);
            await Assert.That(properties.MajorVersion).IsEqualTo(1u);
            await Assert.That(properties.MinorVersion).IsEqualTo(2u);
            await Assert.That(properties.MinInputConnections).IsEqualTo(1u);
            await Assert.That(properties.MaxInputConnections).IsEqualTo(1u);
            await Assert.That(properties.MinOutputConnections).IsEqualTo(1u);
            await Assert.That(properties.MaxOutputConnections).IsEqualTo(2u);
            await Assert.That(properties.MaxInstances).IsEqualTo(uint.MaxValue);
            await Assert.That(properties.APOInterfaceCount).IsEqualTo(1u);
            await Assert.That(friendlyName).IsEqualTo("CSAudio Test APO");
            await Assert.That(interfaceId).IsEqualTo(APOMetadataAttribute.IID_IAudioProcessingObject);

            await Assert.That(GetRegistrationProperties(apo, out second)).IsEqualTo(COMTestHost.S_OK);
            await Assert.That(second).IsNotEqualTo(first);
            Marshal.FreeCoTaskMem(first);
            first = nint.Zero;
            await Assert.That(second).IsNotEqualTo(nint.Zero);
            await Assert.That(ReadRegistrationProperties(second).Properties.ClassId).IsEqualTo(TestClassId);
        }
        finally
        {
            if (second != first)
            {
                Marshal.FreeCoTaskMem(second);
            }

            Marshal.FreeCoTaskMem(first);
        }

        return;

        static unsafe int GetRegistrationProperties(APOClient client, out nint address)
        {
            int result = client.GetRegistrationProperties(out APORegistrationProperties* properties);
            address = (nint)properties;
            return result;
        }

        static unsafe (APORegistrationProperties Properties, string FriendlyName, Guid InterfaceId)
            ReadRegistrationProperties(nint address)
        {
            APORegistrationProperties* properties = (APORegistrationProperties*)address;
            int nameLength = 0;
            while (nameLength < 256 && properties->FriendlyName[nameLength] != 0)
            {
                nameLength++;
            }

            string name = new((char*)properties->FriendlyName, 0, nameLength);
            Guid* ids = (Guid*)((byte*)properties + sizeof(APORegistrationProperties) - sizeof(Guid));
            return (*properties, name, ids[0]);
        }
    }

    [Test]
    public async Task FactoryTable_ContainsEveryApo()
    {
        APOFactoryEntry[] entries = Generated.APOFactoryTable.Entries;

        await Assert.That(entries.Length).IsEqualTo(2);
        await Assert.That(entries).Contains(entry => entry.ClassId == TestClassId);
        await Assert.That(entries).Contains(entry => entry.ClassId == new Guid("22222222-3333-4444-5555-666666666666"));
        foreach (APOFactoryEntry entry in entries)
        {
            await Assert.That(entry.Create()).IsNotNull();
        }
    }
}