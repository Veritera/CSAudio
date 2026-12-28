using System.Runtime.InteropServices;
using CSAudio.Common;
using CSAudio.Native;

namespace CSAudio.SDK.Tests.Helpers;

/// <summary>
///     Synthetic one-to-one audio graph (one input, one output connection) with real unmanaged
///     buffers, used to exercise <c>LockForProcess</c> and <c>APOProcess</c>.
/// </summary>
public sealed unsafe class AudioGraph : IDisposable
{
    private int _disposed;
    public const uint MaxFrameCount = 512;
    public const int Channels = 2;

    public AudioGraph(uint frameCount = 100, ushort bitsPerSample = 32)
    {
        MediaType = new TestAudioMediaType(Channels, 48000, bitsPerSample);
        FormatPointer = MediaType.ToUnmanagedPointer();

        FrameCount = frameCount;
        InputBuffer = (float*)NativeMemory.AllocZeroed(MaxFrameCount * Channels * sizeof(float));
        OutputBuffer = (float*)NativeMemory.AllocZeroed(MaxFrameCount * Channels * sizeof(float));
    }

    public TestAudioMediaType MediaType { get; }

    public nint FormatPointer { get; }

    public uint FrameCount { get; }

    public float* InputBuffer { get; }

    public float* OutputBuffer { get; }

    public APOConnectionProperty OutputProperty { get; private set; }

    public APOConnectionProperty InputProperty { get; private set; }

    public void FillInput(float value)
    {
        for (int i = 0; i < MaxFrameCount * Channels; i++)
        {
            InputBuffer[i] = value;
            OutputBuffer[i] = float.NaN;
        }
    }

    public APOConnectionDescriptor CreateInputDescriptor(ushort blockAlign = 0)
    {
        return new APOConnectionDescriptor
        {
            Type = AudioConnectionBufferType.External,
            Buffer = (nuint)InputBuffer,
            MaxFrameCount = MaxFrameCount,
            Format = FormatPointer,
            Signature = APOConnectionSignature.Descriptor
        };
    }

    public APOConnectionDescriptor CreateOutputDescriptor()
    {
        return new APOConnectionDescriptor
        {
            Type = AudioConnectionBufferType.External,
            Buffer = (nuint)OutputBuffer,
            MaxFrameCount = MaxFrameCount,
            Format = FormatPointer,
            Signature = APOConnectionSignature.Descriptor
        };
    }

    public int Lock(APOClient client) => LockOneToOne(client);

    public int LockOneToOne(APOClient client)
    {
        APOConnectionDescriptor input = CreateInputDescriptor();
        APOConnectionDescriptor output = CreateOutputDescriptor();

        APOConnectionDescriptor* inputPointer = &input;
        APOConnectionDescriptor* outputPointer = &output;

        return client.LockForProcess(&inputPointer, 1, &outputPointer, 1);
    }

    public void Process(APOClient client, bool silentInput = false)
    {
        InputProperty = new APOConnectionProperty
        {
            Buffer = (nuint)InputBuffer,
            ValidFrameCount = FrameCount,
            BufferFlags = silentInput ? APOBufferFlags.Silent : APOBufferFlags.Valid,
            Signature = APOConnectionSignature.Property
        };

        OutputProperty = new APOConnectionProperty
        {
            Buffer = (nuint)OutputBuffer,
            ValidFrameCount = 0,
            BufferFlags = APOBufferFlags.Invalid,
            Signature = APOConnectionSignature.Property
        };

        APOConnectionProperty input = InputProperty;
        APOConnectionProperty output = OutputProperty;

        APOConnectionProperty* inputPointer = &input;
        APOConnectionProperty* outputPointer = &output;

        client.ApoProcess(&inputPointer, 1, &outputPointer, 1);

        OutputProperty = output;
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        NativeMemory.Free(InputBuffer);
        NativeMemory.Free(OutputBuffer);
        COMTestHost.Release(FormatPointer);
        MediaType.Dispose();
    }
}