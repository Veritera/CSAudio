using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common;
using CSAudio.Native;
using CSAudio.SDK.APO;
using CSAudio.SDK.APO.Processing;
using CSAudio.SDK.Interop;
using CSAudio.SDK.Tests.Helpers;
using CSAudio.SDK.Tests.TestAPOs;

namespace CSAudio.SDK.Tests;

/// <summary>
///     Verifies the APO method contracts that <see cref="APOBase" /> implements:
///     initialization, format negotiation, locking, processing and the error codes.
/// </summary>
public sealed class APOContractTests
{
    private static APOInitSystemEffects2 CreateInitBlock(Guid classId)
    {
        APOInitSystemEffects2 init = default;
        init.APOInit.Size = (uint)Unsafe.SizeOf<APOInitSystemEffects2>();
        init.APOInit.ClassId = classId;
        return init;
    }

    [Test]
    public async Task Initialize_SucceedsOnce_AndRejectsSecondCall()
    {
        TestVolumeAPO apo = new();
        IAudioProcessingObject processing = apo;
        APOInitSystemEffects2 init = CreateInitBlock(classId: TestVolumeAPO.Metadata.ClassId);

        await Assert.That(Initialize(processing, init)).IsEqualTo(COMTestHost.S_OK);
        await Assert.That(apo.Initialized).IsTrue();

        await Assert.That(Initialize(processing, init)).IsEqualTo(COMTestHost.APOERR_ALREADY_INITIALIZED);
    }

    [Test]
    public async Task Initialize_RejectsInvalidArguments()
    {
        TestVolumeAPO apo = new();
        IAudioProcessingObject processing = apo;

        await Assert.That(InitializeWithoutData(processing)).IsEqualTo(COMTestHost.E_POINTER);

        await Assert.That(Initialize(processing, (byte)0)).IsEqualTo(COMTestHost.E_INVALIDARG);

        APOInitBaseStruct header = default;
        header.Size = (uint)Unsafe.SizeOf<APOInitBaseStruct>();
        header.ClassId = new Guid(g: "FFFFFFFF-1111-2222-3333-444444444444");

        await Assert.That(Initialize(processing, header)).IsEqualTo(COMTestHost.APOERR_INVALID_APO_CLSID);
        await Assert.That(apo.Initialized).IsFalse();
    }

    [Test]
    public async Task Initialize_InvokesExtensionPoint()
    {
        StrictFormatAPO apo = new();
        APOInitSystemEffects2 init = CreateInitBlock(classId: StrictFormatAPO.Metadata.ClassId);

        await Assert.That(Initialize(apo, init)).IsEqualTo(COMTestHost.S_OK);
        await Assert.That(apo.InitializeCalled).IsTrue();
    }

    [Test]
    public async Task GetLatency_UsesExtensionPoint()
    {
        StrictFormatAPO apo = new();

        await Assert.That(((IAudioProcessingObject)apo).GetLatency(time: out long latency)).IsEqualTo(COMTestHost.S_OK);
        await Assert.That(latency).IsEqualTo(StrictFormatAPO.ReportedLatency);
    }

    [Test]
    public async Task IsInputFormatSupported_ReturnsRequestedPointerWithAddedReference()
    {
        TestVolumeAPO apo = new();
        using TestAudioMediaType mediaType = new();
        nint mediaTypePointer = mediaType.ToUnmanagedPointer();

        try
        {
            int hr = NegotiateInputFormat(apo, nint.Zero, mediaTypePointer, out nint supported);

            await Assert.That(hr).IsEqualTo(COMTestHost.S_OK);

            // A native APO hands the requested pointer back with an added reference; the caller
            // releases it and the original stays alive.
            await Assert.That(supported).IsEqualTo(mediaTypePointer);

            COMTestHost.Release(pointer: supported);
        }
        finally
        {
            COMTestHost.Release(pointer: mediaTypePointer);
        }
    }

    [Test]
    public async Task IsInputFormatSupported_RejectsMissingArguments()
    {
        TestVolumeAPO apo = new();

        await Assert.That(NegotiateInputFormat(apo, nint.Zero, nint.Zero, out IntPtr _))
            .IsEqualTo(COMTestHost.E_POINTER);

        await Assert.That(NegotiateInputWithoutResult(apo)).IsEqualTo(COMTestHost.E_POINTER);
    }

    [Test]
    public async Task IsInputFormatSupported_SuggestsFloatWithRequestedSampleRate()
    {
        StrictFormatAPO apo = new();
        using TestAudioMediaType int16 = new(sampleRate: 44100, bitsPerSample: 16);
        nint mediaTypePointer = int16.ToUnmanagedPointer();
        nint supported = nint.Zero;

        try
        {
            int hr = NegotiateInputFormat(apo, nint.Zero, mediaTypePointer, out supported);

            await Assert.That(hr).IsEqualTo(COMTestHost.S_FALSE);
            await Assert.That(AudioMediaTypeAccess.TryGetStreamFormat(mediaType: supported,
                format: out APOStreamFormat format)).IsTrue();
            await Assert.That(format.SubFormat).IsEqualTo(TestAudioMediaType.SubTypeIeeeFloat);
            await Assert.That(format.SamplesPerSecond).IsEqualTo(44100u);
        }
        finally
        {
            AudioMediaTypeAccess.Release(mediaType: supported);
            COMTestHost.Release(pointer: mediaTypePointer);
        }
    }

    [Test]
    public async Task IsOutputFormatSupported_AcceptsFloatFormat()
    {
        StrictFormatAPO apo = new();
        using TestAudioMediaType mediaType = new();
        nint mediaTypePointer = mediaType.ToUnmanagedPointer();

        try
        {
            await Assert.That(NegotiateOutputFormat(apo, nint.Zero, mediaTypePointer, out nint supported))
                .IsEqualTo(COMTestHost.S_OK);
            await Assert.That(supported).IsEqualTo(mediaTypePointer);

            COMTestHost.Release(pointer: supported);
        }
        finally
        {
            COMTestHost.Release(pointer: mediaTypePointer);
        }
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task FormatNegotiation_SuggestsOppositeFormatWhenSampleRatesMustMatch(bool isInput)
    {
        TestVolumeAPO apo = new();
        using TestAudioMediaType oppositeType = new(sampleRate: 44100);
        using TestAudioMediaType requestedType = new(sampleRate: 48000);
        nint opposite = oppositeType.ToUnmanagedPointer();
        nint requested = requestedType.ToUnmanagedPointer();
        nint supported = nint.Zero;

        try
        {
            int result = isInput
                ? NegotiateInputFormat(apo, opposite, requested, out supported)
                : NegotiateOutputFormat(apo, opposite, requested, out supported);
            await Assert.That(result).IsEqualTo(COMTestHost.S_FALSE);
            await Assert.That(supported).IsEqualTo(opposite);
            COMTestHost.Release(pointer: opposite);
            opposite = nint.Zero;
            await Assert.That(AudioMediaTypeAccess.TryGetStreamFormat(mediaType: supported,
                format: out APOStreamFormat format)).IsTrue();
            await Assert.That(format.SamplesPerSecond).IsEqualTo(44100u);
        }
        finally
        {
            AudioMediaTypeAccess.Release(mediaType: supported);
            AudioMediaTypeAccess.Release(mediaType: opposite);
            COMTestHost.Release(pointer: requested);
        }
    }

    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task IsOutputFormatSupported_SuggestsDefaultFloatFormatWithoutUsableInput(bool invalidOpposite)
    {
        TestVolumeAPO apo = new();
        using TestAudioMediaType requestedType = new(sampleRate: 44100, bitsPerSample: 16);
        using TestAudioMediaType oppositeType = new(channels: 0);
        nint opposite = invalidOpposite ? oppositeType.ToUnmanagedPointer() : nint.Zero;
        nint requested = requestedType.ToUnmanagedPointer();
        nint supported = nint.Zero;

        try
        {
            await Assert.That(NegotiateOutputFormat(apo, opposite, requested, out supported))
                .IsEqualTo(COMTestHost.S_FALSE);
            await Assert.That(supported).IsNotEqualTo(requested);
            await Assert.That(AudioMediaTypeAccess.TryGetStreamFormat(mediaType: supported,
                format: out APOStreamFormat format)).IsTrue();
            await Assert.That(format.SamplesPerSecond).IsEqualTo(48000u);
            await Assert.That(format.Channels).IsEqualTo((ushort)2);
            await Assert.That(format.BitsPerSample).IsEqualTo((ushort)32);
            await Assert.That(format.ChannelMask).IsEqualTo(0x3u);
            await Assert.That(format.SubFormat).IsEqualTo(TestAudioMediaType.SubTypeIeeeFloat);

            await Assert.That(GetUncompressedAudioFormat(supported, out UncompressedAudioFormat uncompressed))
                .IsEqualTo(COMTestHost.S_OK);
            await Assert.That(uncompressed.BytesPerSampleContainer).IsEqualTo(4u);
            await Assert.That(uncompressed.ValidBitsPerSample).IsEqualTo(32u);
        }
        finally
        {
            AudioMediaTypeAccess.Release(mediaType: supported);
            AudioMediaTypeAccess.Release(mediaType: opposite);
            COMTestHost.Release(pointer: requested);
        }
    }

    [Test]
    [Arguments(true)]
    [Arguments(false)]
    public async Task FormatNegotiation_RejectsFallbackThatViolatesBitDepthConstraint(bool isInput)
    {
        StrictFormatAPO apo = new();
        using TestAudioMediaType oppositeType = new(bitsPerSample: 16);
        using TestAudioMediaType requestedType = new();
        nint opposite = oppositeType.ToUnmanagedPointer();
        nint requested = requestedType.ToUnmanagedPointer();
        nint supported = nint.Zero;

        try
        {
            int result = isInput
                ? NegotiateInputFormat(apo, opposite, requested, out supported)
                : NegotiateOutputFormat(apo, opposite, requested, out supported);
            await Assert.That(result).IsEqualTo(COMTestHost.APOERR_FORMAT_NOT_SUPPORTED);
            await Assert.That(supported).IsEqualTo(nint.Zero);
        }
        finally
        {
            AudioMediaTypeAccess.Release(mediaType: supported);
            COMTestHost.Release(pointer: opposite);
            COMTestHost.Release(pointer: requested);
        }
    }

    [Test]
    public async Task FailedSetup_ReleasesResourcesAndAllowsRetry()
    {
        using AudioGraph graph = new();
        StrictFormatAPO apo = new();
        APOConnectionDescriptor input = graph.CreateInputDescriptor();
        APOConnectionDescriptor output = graph.CreateOutputDescriptor();
        int resetDuringSetup = 0;
        apo.SetupAction = () =>
        {
            resetDuringSetup = apo.Reset();
            throw new InvalidOperationException(message: "Simulated partial setup");
        };

        await Assert.That(LockForProcess(apo, input, output) < 0).IsTrue();
        await Assert.That(resetDuringSetup < 0).IsTrue();
        await Assert.That(apo.UnlockCount).IsEqualTo(1);
        apo.SetupAction = null;
        await Assert.That(LockForProcess(apo, input, output)).IsEqualTo(COMTestHost.S_OK);
        await Assert.That(apo.UnlockForProcess()).IsEqualTo(COMTestHost.S_OK);
        await Assert.That(apo.UnlockCount).IsEqualTo(2);
    }

    [Test]
    public async Task LockForProcess_ValidatesConnectionCount()
    {
        using APOClient client = COMTestHost.CreateApo(classId: TestVolumeAPO.Metadata.ClassId);
        using AudioGraph graph = new();

        APOConnectionDescriptor input = graph.CreateInputDescriptor();
        APOConnectionDescriptor output = graph.CreateOutputDescriptor();

        // TestVolumeAPO declares max 1 input connection.
        await Assert.That(LockForProcess(client, input, output, inputCount: 2))
            .IsEqualTo(COMTestHost.APOERR_NUM_CONNECTIONS_INVALID);
    }

    [Test]
    public async Task LockForProcess_RejectsNullDescriptorArrays()
    {
        using APOClient client = COMTestHost.CreateApo(classId: TestVolumeAPO.Metadata.ClassId);

        await Assert.That(LockWithoutDescriptors(client))
            .IsEqualTo(COMTestHost.E_POINTER);
    }

    [Test]
    public async Task LockForProcess_RejectsZeroMaxFrameCount()
    {
        using APOClient client = COMTestHost.CreateApo(classId: TestVolumeAPO.Metadata.ClassId);
        using AudioGraph graph = new();

        APOConnectionDescriptor input = graph.CreateInputDescriptor();
        input.MaxFrameCount = 0;

        APOConnectionDescriptor output = graph.CreateOutputDescriptor();


        await Assert.That(LockForProcess(client, input, output))
            .IsEqualTo(COMTestHost.APOERR_INVALID_CONNECTION_FORMAT);
    }

    [Test]
    public async Task LockForProcess_RejectsMismatchedFormats()
    {
        using APOClient client = COMTestHost.CreateApo(classId: TestVolumeAPO.Metadata.ClassId);
        using AudioGraph graph = new();
        using TestAudioMediaType otherFormat = new(channels: 1, sampleRate: 44100, bitsPerSample: 16);
        nint otherPointer = otherFormat.ToUnmanagedPointer();

        try
        {
            APOConnectionDescriptor input = graph.CreateInputDescriptor();
            APOConnectionDescriptor output = graph.CreateOutputDescriptor();
            output.Format = otherPointer;


            await Assert.That(LockForProcess(client, input, output))
                .IsEqualTo(COMTestHost.APOERR_INVALID_CONNECTION_FORMAT);
        }
        finally
        {
            COMTestHost.Release(pointer: otherPointer);
        }
    }

    [Test]
    public async Task LockForProcess_SucceedsAndDrivesSetupProcessing()
    {
        using APOClient client = COMTestHost.CreateApo(classId: TestVolumeAPO.Metadata.ClassId);
        using AudioGraph graph = new();

        await Assert.That(graph.Lock(client: client)).IsEqualTo(COMTestHost.S_OK);

        await Assert.That(client.GetInputChannelCount(channelCount: out uint channels)).IsEqualTo(COMTestHost.S_OK);
        await Assert.That(channels).IsEqualTo((uint)AudioGraph.Channels);

        await Assert.That(graph.Lock(client: client)).IsEqualTo(COMTestHost.APOERR_APO_LOCKED);
    }

    [Test]
    public async Task ApoProcess_AppliesGainAndUpdatesBufferState()
    {
        using APOClient client = COMTestHost.CreateApo(classId: TestVolumeAPO.Metadata.ClassId);
        using AudioGraph graph = new();

        graph.FillInput(value: 0.25f);
        await Assert.That(graph.Lock(client: client)).IsEqualTo(COMTestHost.S_OK);

        graph.Process(client: client);

        await Assert.That(graph.OutputProperty.ValidFrameCount).IsEqualTo(graph.FrameCount);
        await Assert.That(graph.OutputProperty.BufferFlags).IsEqualTo(APOBufferFlags.Valid);

        for (int i = 0; i < graph.FrameCount * AudioGraph.Channels; i++)
        {
            await Assert.That(Math.Round(ReadOutputSample(graph, i), 4)).IsEqualTo(0.125);
        }
    }

    [Test]
    public async Task ApoProcess_PropagatesSilence()
    {
        using APOClient client = COMTestHost.CreateApo(classId: TestVolumeAPO.Metadata.ClassId);
        using AudioGraph graph = new();

        graph.FillInput(value: 0.25f);
        await Assert.That(graph.Lock(client: client)).IsEqualTo(COMTestHost.S_OK);

        graph.Process(client: client, silentInput: true);

        await Assert.That(graph.OutputProperty.BufferFlags).IsEqualTo(APOBufferFlags.Silent);
        await Assert.That(graph.OutputProperty.ValidFrameCount).IsEqualTo(0u);
    }

    [Test]
    public async Task ApoProcess_IsSafeWithoutLock()
    {
        using APOClient client = COMTestHost.CreateApo(classId: TestVolumeAPO.Metadata.ClassId);
        using AudioGraph graph = new();

        graph.FillInput(value: 0.25f);

        // Processing without LockForProcess must not corrupt the buffers.
        graph.Process(client: client);

        await Assert.That(graph.OutputProperty.BufferFlags).IsEqualTo(APOBufferFlags.Invalid);
        await Assert.That(float.IsNaN(f: ReadOutputSample(graph, 0))).IsTrue();
    }

    [Test]
    public async Task CalcFrames_UseExtensionPoints()
    {
        using (APOClient client = COMTestHost.CreateApo(classId: TestVolumeAPO.Metadata.ClassId))
        {
            await Assert.That(client.CalcInputFrames(outputFrameCount: 256)).IsEqualTo(256u);
            await Assert.That(client.CalcOutputFrames(inputFrameCount: 256)).IsEqualTo(256u);
        }

        using (APOClient client = COMTestHost.CreateApo(classId: StrictFormatAPO.Metadata.ClassId))
        {
            await Assert.That(client.CalcInputFrames(outputFrameCount: 256)).IsEqualTo(512u);
            await Assert.That(client.CalcOutputFrames(inputFrameCount: 256)).IsEqualTo(128u);
        }
    }

    [Test]
    public async Task UnlockForProcess_RequiresLock()
    {
        using APOClient client = COMTestHost.CreateApo(classId: TestVolumeAPO.Metadata.ClassId);
        using AudioGraph graph = new();

        await Assert.That(client.UnlockForProcess()).IsEqualTo(COMTestHost.APOERR_ALREADY_UNLOCKED);

        await Assert.That(graph.Lock(client: client)).IsEqualTo(COMTestHost.S_OK);
        await Assert.That(client.UnlockForProcess()).IsEqualTo(COMTestHost.S_OK);
        await Assert.That(client.UnlockForProcess()).IsEqualTo(COMTestHost.APOERR_ALREADY_UNLOCKED);
    }

    [Test]
    public async Task Reset_IsAlwaysAllowed()
    {
        TestVolumeAPO apo = new();
        IAudioProcessingObject processing = apo;

        await Assert.That(processing.Reset()).IsEqualTo(COMTestHost.S_OK);
        await Assert.That(apo.ResetCallCount).IsEqualTo(1);
    }

    [Test]
    public async Task GetEffectsList_ReportsNoEffects()
    {
        TestVolumeAPO apo = new();

        await Assert.That(GetEffectsList(apo, out nint effectIds, out uint effectCount)).IsEqualTo(COMTestHost.S_OK);
        await Assert.That(effectCount).IsEqualTo(0u);
        await Assert.That(effectIds).IsEqualTo(nint.Zero);
    }

    [Test]
    public async Task ControllableEffect_ReportsStateAndSignalsChanges()
    {
        IAudioSystemEffects3 apo = new TestVolumeAPO();
        using AutoResetEvent changed = new(initialState: false);
        nint effects = nint.Zero;
        try
        {
            await Assert.That(GetControllableEffects(apo, changed.SafeWaitHandle.DangerousGetHandle(),
                out effects, out uint count)).IsEqualTo(0);
            await Assert.That(count).IsEqualTo(1u);
            AudioSystemEffect effect = ReadEffect(effects);
            await Assert.That(effect.Id).IsEqualTo(TestVolumeAPO.VolumeEffect);
            await Assert.That(effect.State).IsEqualTo(AudioSystemEffectState.On);
            await Assert.That(apo.SetAudioSystemEffectState(effectId: effect.Id, state: AudioSystemEffectState.Off))
                .IsEqualTo(0);
            await Assert.That(changed.WaitOne(millisecondsTimeout: 0)).IsTrue();
        }
        finally
        {
            Marshal.FreeCoTaskMem(ptr: effects);
        }
    }

    [Test]
    public async Task PassThrough_RespectsSmallerLockedInputCapacity()
    {
        using AudioGraph graph = new(frameCount: 8, bitsPerSample: 16);
        using APOClient client = CreatePcm16PassThroughClient();
        await NegotiatePcm16Async(client, graph.FormatPointer);
        APOConnectionDescriptor input = graph.CreateInputDescriptor();
        APOConnectionDescriptor output = graph.CreateOutputDescriptor();
        input.MaxFrameCount = 2;
        await Assert.That(LockForProcess(client, input, output)).IsEqualTo(COMTestHost.S_OK);
        graph.FillInput(value: 1f);
        graph.Process(client: client);
        await Assert.That(graph.OutputProperty.ValidFrameCount).IsEqualTo(2u);
        await Assert.That(float.IsNaN(f: ReadOutputSample(graph, 2))).IsTrue();
        await Assert.That(client.UnlockForProcess()).IsEqualTo(COMTestHost.S_OK);
    }

    [Test]
    public async Task PassThrough_CopiesNonFloatFormats()
    {
        using AudioGraph graph = new(frameCount: 16, bitsPerSample: 16);
        using APOClient client = CreatePcm16PassThroughClient();
        await NegotiatePcm16Async(client, graph.FormatPointer);

        await Assert.That(graph.Lock(client: client)).IsEqualTo(COMTestHost.S_OK);
        int samples = (int)graph.FrameCount * AudioGraph.Channels;
        FillPcm16Input(graph, samples);

        graph.Process(client: client);

        await Assert.That(graph.OutputProperty.ValidFrameCount).IsEqualTo(graph.FrameCount);
        await Assert.That(graph.OutputProperty.BufferFlags).IsEqualTo(APOBufferFlags.Valid);
        await Assert.That(Pcm16BuffersMatch(graph, samples)).IsTrue();
    }

    private static unsafe APOClient CreatePcm16PassThroughClient()
    {
        StrictFormatAPO apo = new() { AcceptPcm16 = true };
        return new APOClient((nint)ComInterfaceMarshaller<IAudioProcessingObject>.ConvertToUnmanaged(apo));
    }

    private static async Task NegotiatePcm16Async(APOClient client, nint format)
    {
        int hr = client.IsInputFormatSupported(format, format, out nint supportedInput);
        nint supportedOutput = nint.Zero;
        try
        {
            await Assert.That(hr).IsEqualTo(HResults.S_OK);
            await Assert.That(supportedInput).IsEqualTo(format);
            await Assert.That(client.IsOutputFormatSupported(supportedInput, format, out supportedOutput))
                .IsEqualTo(HResults.S_OK);
            await Assert.That(supportedOutput).IsEqualTo(format);
        }
        finally
        {
            AudioMediaTypeAccess.Release(supportedOutput);
            AudioMediaTypeAccess.Release(supportedInput);
        }
    }

    [Test]
    public async Task LockForProcess_DefaultFormatHooksRejectPcm16()
    {
        using AudioGraph graph = new(bitsPerSample: 16);
        ProcessingProbe apo = new();
        APOConnectionDescriptor input = graph.CreateInputDescriptor();
        APOConnectionDescriptor output = graph.CreateOutputDescriptor();

        await Assert.That(LockForProcess(apo, input, output)).IsEqualTo(HResults.APOERR_INVALID_CONNECTION_FORMAT);
    }

    [Test]
    [Arguments(false, false, APOBufferFlags.Valid, APOBufferFlags.Valid)]
    [Arguments(true, false, APOBufferFlags.Valid, APOBufferFlags.Valid)]
    [Arguments(false, true, APOBufferFlags.Valid, APOBufferFlags.Silent)]
    [Arguments(true, true, APOBufferFlags.Valid, APOBufferFlags.Silent)]
    [Arguments(false, false, APOBufferFlags.Silent, APOBufferFlags.Silent)]
    [Arguments(true, false, APOBufferFlags.Invalid, APOBufferFlags.Invalid)]
    public async Task TransferFrames_CopiesOnlyValidCompatibleAudio(
        bool throwDuringProcess, bool usePcmOutput, APOBufferFlags inputFlags, APOBufferFlags expectedFlags)
    {
        StrictFormatAPO apo = new() { ThrowDuringProcess = throwDuringProcess };
        using AudioGraph graph = new(frameCount: 8);
        using TestAudioMediaType outputType = new(isExtensible: false, isPcm: usePcmOutput);
        nint outputFormat = outputType.ToUnmanagedPointer();

        try
        {
            APOConnectionDescriptor input = graph.CreateInputDescriptor();
            APOConnectionDescriptor output = graph.CreateOutputDescriptor();
            output.Format = outputFormat;
            await Assert.That(LockForProcess(apo, input, output)).IsEqualTo(COMTestHost.S_OK);

            graph.FillInput(value: 0.25f);
            APOConnectionProperty source = new()
            {
                Buffer = input.Buffer,
                BufferFlags = inputFlags,
                ValidFrameCount = graph.FrameCount,
                Signature = APOConnectionSignature.Property
            };
            APOConnectionProperty destination = new()
            {
                Buffer = output.Buffer, Signature = APOConnectionSignature.Property
            };
            Process(apo, source, ref destination);

            await Assert.That(destination.BufferFlags).IsEqualTo(expectedFlags);
            await Assert.That(destination.ValidFrameCount)
                .IsEqualTo(expectedFlags == APOBufferFlags.Invalid ? 0u : graph.FrameCount);
            if (expectedFlags == APOBufferFlags.Valid)
            {
                await Assert.That(ReadOutputSample(graph, 0)).IsEqualTo(0.25f);
            }
            else
            {
                await Assert.That(float.IsNaN(f: ReadOutputSample(graph, 0))).IsTrue();
            }

            await Assert.That(apo.UnlockForProcess()).IsEqualTo(COMTestHost.S_OK);
        }
        finally
        {
            COMTestHost.Release(pointer: outputFormat);
        }
    }

    [Test]
    public async Task RequiresBitExactPassThrough_NegotiatesCompatibleFormatAndRefusesIncompatibleLock()
    {
        StrictFormatAPO apo = new() { RequirePassThrough = true };
        using AudioGraph graph = new();
        using TestAudioMediaType pcmType = new(isPcm: true);
        nint pcmFormat = pcmType.ToUnmanagedPointer();
        nint supported = nint.Zero;

        try
        {
            await Assert.That(NegotiateOutputFormat(apo, graph.FormatPointer, pcmFormat, out supported))
                .IsEqualTo(COMTestHost.S_FALSE);
            await Assert.That(supported).IsEqualTo(graph.FormatPointer);

            APOConnectionDescriptor input = graph.CreateInputDescriptor();
            APOConnectionDescriptor output = graph.CreateOutputDescriptor();
            output.Format = pcmFormat;
            await Assert.That(LockForProcess(apo, input, output))
                .IsEqualTo(COMTestHost.APOERR_INVALID_CONNECTION_FORMAT);

            output.Format = supported;
            await Assert.That(LockForProcess(apo, input, output)).IsEqualTo(COMTestHost.S_OK);
            await Assert.That(apo.UnlockForProcess()).IsEqualTo(COMTestHost.S_OK);
        }
        finally
        {
            AudioMediaTypeAccess.Release(mediaType: supported);
            COMTestHost.Release(pointer: pcmFormat);
        }
    }

    [Test]
    public async Task RegistrationAndLockUseTheSameConnectionLimit()
    {
        ProcessingProbe apo = new();
        await Assert.That(GetRegistrationProperties(apo, out nint address))
            .IsEqualTo(HResults.S_OK);
        try
        {
            APORegistrationProperties properties = ReadRegistrationProperties(address);
            await Assert.That(properties.MaxInputConnections).IsEqualTo(16u);
            await Assert.That(properties.MaxOutputConnections).IsEqualTo(16u);
        }
        finally
        {
            Marshal.FreeCoTaskMem(address);
        }

        await Assert.That(LockWithoutDescriptors(apo, 17, 1)).IsEqualTo(HResults.APOERR_NUM_CONNECTIONS_INVALID);
        await Assert.That(LockWithoutDescriptors(apo, 1, 17)).IsEqualTo(HResults.APOERR_NUM_CONNECTIONS_INVALID);
        await Assert.That(LockWithoutDescriptors(apo, 16, 16)).IsEqualTo(HResults.E_POINTER);
    }

    [Test]
    public async Task LockForProcess_RejectsPartialOverlapAndAcceptsAdjacentBuffers()
    {
        ProcessingProbe apo = new();
        using AudioGraph graph = new();
        APOConnectionDescriptor input = graph.CreateInputDescriptor();
        APOConnectionDescriptor output = graph.CreateOutputDescriptor();

        input.MaxFrameCount = 2;
        output.MaxFrameCount = 2;
        output.Buffer = input.Buffer + AudioGraph.Channels * sizeof(float);
        await Assert.That(LockForProcess(apo, input, output)).IsEqualTo(HResults.APOERR_BUFFERS_OVERLAP);
        await Assert.That(LockForProcess(apo, output, input)).IsEqualTo(HResults.APOERR_BUFFERS_OVERLAP);

        output.Buffer += AudioGraph.Channels * sizeof(float);
        await Assert.That(LockForProcess(apo, input, output)).IsEqualTo(HResults.S_OK);
        await Assert.That(apo.UnlockForProcess()).IsEqualTo(HResults.S_OK);
    }

    [Test]
    public async Task ProcessingLeavesUnwrittenOutputInvalidAndUnlockClearsStateOnFailure()
    {
        ProcessingProbe apo = new() { ThrowOnUnlock = true };
        using AudioGraph graph = new();
        APOConnectionDescriptor input = graph.CreateInputDescriptor();
        APOConnectionDescriptor output = graph.CreateOutputDescriptor();
        await Assert.That(LockForProcess(apo, input, output)).IsEqualTo(HResults.S_OK);

        APOConnectionProperty inputProperty = new()
        {
            Buffer = input.Buffer, ValidFrameCount = graph.FrameCount, BufferFlags = APOBufferFlags.Valid
        };
        APOConnectionProperty outputProperty = new()
        {
            Buffer = output.Buffer, ValidFrameCount = graph.FrameCount, BufferFlags = APOBufferFlags.Valid
        };
        Process(apo, inputProperty, ref outputProperty);
        await Assert.That(outputProperty.ValidFrameCount).IsEqualTo(0u);
        await Assert.That(outputProperty.BufferFlags).IsEqualTo(APOBufferFlags.Invalid);

        await Assert.That(apo.UnlockForProcess()).IsEqualTo(HResults.E_FAIL);
        await Assert.That(apo.GetInputChannelCount(out uint channels)).IsEqualTo(HResults.S_OK);
        await Assert.That(channels).IsEqualTo(0u);
        await Assert.That(apo.UnlockForProcess()).IsEqualTo(HResults.APOERR_ALREADY_UNLOCKED);

        apo.ThrowOnUnlock = false;
        await Assert.That(LockForProcess(apo, input, output)).IsEqualTo(HResults.S_OK);
        await Assert.That(apo.UnlockForProcess()).IsEqualTo(HResults.S_OK);
    }

    private static unsafe int InitializeWithoutData(IAudioProcessingObject apo)
        => apo.Initialize(dataSize: 0, data: null);

    private static unsafe int NegotiateInputWithoutResult(IAudioProcessingObject apo)
        => apo.IsInputFormatSupported(nint.Zero, nint.Zero, null);

    private static unsafe int LockWithoutDescriptors(APOClient client)
        => client.LockForProcess(null, 1, null, 1);

    private static unsafe int LockWithoutDescriptors(IAudioProcessingObjectConfiguration apo,
        uint inputs, uint outputs)
        => apo.LockForProcess(inputs, null, outputs, null);

    private static unsafe float ReadOutputSample(AudioGraph graph, int index) => graph.OutputBuffer[index];

    private static unsafe int GetEffectsList(IAudioSystemEffects2 apo, out nint effects, out uint count)
    {
        int hr = apo.GetEffectsList(out Guid* ids, out count, nint.Zero);
        effects = (nint)ids;
        return hr;
    }

    private static unsafe AudioSystemEffect ReadEffect(nint address) => *(AudioSystemEffect*)address;

    private static unsafe void FillPcm16Input(AudioGraph graph, int samples)
    {
        Span<short> input = new(graph.InputBuffer, samples);
        for (int i = 0; i < samples; i++)
        {
            input[i] = (short)(13 * i - 1000);
        }
    }

    private static unsafe bool Pcm16BuffersMatch(AudioGraph graph, int samples)
        => new ReadOnlySpan<short>(graph.InputBuffer, samples)
            .SequenceEqual(new ReadOnlySpan<short>(graph.OutputBuffer, samples));

    private static unsafe int GetRegistrationProperties(IAudioProcessingObject apo, out nint address)
    {
        int hr = apo.GetRegistrationProperties(out APORegistrationProperties* properties);
        address = (nint)properties;
        return hr;
    }

    private static unsafe APORegistrationProperties ReadRegistrationProperties(nint address)
        => *(APORegistrationProperties*)address;

    // Keep addresses of stack locals and pins inside synchronous calls.
    private static unsafe int Initialize<T>(IAudioProcessingObject apo, T data) where T : unmanaged
        => apo.Initialize((uint)sizeof(T), (byte*)&data);

    private static unsafe int NegotiateInputFormat(IAudioProcessingObject apo, nint opposite, nint requested,
        out nint supported)
    {
        nint result = nint.Zero;
        int hr = apo.IsInputFormatSupported(opposite, requested, &result);
        supported = result;
        return hr;
    }

    private static unsafe int NegotiateOutputFormat(IAudioProcessingObject apo, nint opposite, nint requested,
        out nint supported)
    {
        nint result = nint.Zero;
        int hr = apo.IsOutputFormatSupported(opposite, requested, &result);
        supported = result;
        return hr;
    }

    private static unsafe int GetUncompressedAudioFormat(nint mediaType, out UncompressedAudioFormat format)
    {
        delegate* unmanaged[Stdcall]<IntPtr, UncompressedAudioFormat*, int> getFormat = (delegate* unmanaged[Stdcall]<nint, UncompressedAudioFormat*, int>)(*(nint**)mediaType)[6];
        format = default;
        fixed (UncompressedAudioFormat* pointer = &format)
        {
            return getFormat(mediaType, pointer);
        }
    }

    private static unsafe int GetControllableEffects(IAudioSystemEffects3 apo, nint eventHandle,
        out nint effects, out uint count)
    {
        AudioSystemEffect* result = null;
        uint resultCount = 0;
        int hr = apo.GetControllableSystemEffectsList(&result, &resultCount, eventHandle);
        effects = (nint)result;
        count = resultCount;
        return hr;
    }


    private static unsafe int LockForProcess(IAudioProcessingObjectConfiguration apo, APOConnectionDescriptor input,
        APOConnectionDescriptor output)
    {
        APOConnectionDescriptor* inputPointer = &input;
        APOConnectionDescriptor* outputPointer = &output;
        return apo.LockForProcess(1, &inputPointer, 1, &outputPointer);
    }

    private static unsafe int LockForProcess(APOClient client, APOConnectionDescriptor input,
        APOConnectionDescriptor output, uint inputCount = 1)
    {
        APOConnectionDescriptor* inputPointer = &input;
        APOConnectionDescriptor* outputPointer = &output;
        return client.LockForProcess(&inputPointer, inputCount, &outputPointer, 1);
    }

    private static unsafe void Process(IAudioProcessingObjectRT apo, APOConnectionProperty input,
        ref APOConnectionProperty output)
    {
        APOConnectionProperty* inputPointer = &input;
        fixed (APOConnectionProperty* pinnedOutput = &output)
        {
            APOConnectionProperty* outputPointer = pinnedOutput;
            apo.APOProcess(1, &inputPointer, 1, &outputPointer);
        }
    }

    private sealed class ProcessingProbe : APOBase
    {
        protected override APOMetadataAttribute APOMetadata { get; } = new(
            "3E013536-BFD1-4A59-908E-42EBC87FD446", "Processing probe", "", 1, 0,
            APOProcessingOptions.Default, 1, 32, 1, 32, 1);

        public bool ThrowOnUnlock { get; set; }

        protected override void OnSetupProcessing(uint sampleRate, uint channelCount) { }

        protected override void OnAudioProcess(AudioConnectionBuffers inputs, AudioConnectionBuffers outputs) { }

        protected override void OnUnlock()
        {
            if (ThrowOnUnlock)
            {
                throw new InvalidOperationException("Simulated teardown failure");
            }
        }
    }
}