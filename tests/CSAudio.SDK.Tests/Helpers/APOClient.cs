using CSAudio.Native;
using CSAudio.SDK.APO;

namespace CSAudio.SDK.Tests.Helpers;

/// <summary>
///     Typed wrapper around the unmanaged vtable of an APO that was created through COM.
/// </summary>
public sealed unsafe class APOClient(nint processingObject) : IDisposable
{
    private int _disposed;
    private nint _processingObjectRt;
    private nint _configuration;

    public nint Pointer => processingObject;

    public nint ProcessingObjectRt
    {
        get
        {
            if (_processingObjectRt != nint.Zero)
            {
                return _processingObjectRt;
            }

            if (COMTestHost.QueryInterface(processingObject, APOMetadataAttribute.IID_IAudioProcessingObjectRT,
                    out nint pointer) < 0)
            {
                throw new InvalidOperationException("IAudioProcessingObjectRT is not available.");
            }

            _processingObjectRt = pointer;

            return _processingObjectRt;
        }
    }

    public nint Configuration
    {
        get
        {
            if (_configuration != nint.Zero)
            {
                return _configuration;
            }

            if (COMTestHost.QueryInterface(processingObject,
                    APOMetadataAttribute.IID_IAudioProcessingObjectConfiguration, out nint pointer) < 0)
            {
                throw new InvalidOperationException("IAudioProcessingObjectConfiguration is not available.");
            }

            _configuration = pointer;

            return _configuration;
        }
    }

    public int Reset() =>
        ((delegate* unmanaged[Stdcall]<nint, int>)(*(nint**)processingObject)[3])(processingObject);

    public int GetLatency(out long latency)
    {
        long local = 0;
        int hr = ((delegate* unmanaged[Stdcall]<nint, long*, int>)(*(nint**)processingObject)[4])(processingObject,
            &local);
        latency = local;
        return hr;
    }

    public int GetRegistrationProperties(out APORegistrationProperties* properties)
    {
        APORegistrationProperties* local = null;
        int hr = ((delegate* unmanaged[Stdcall]<nint, APORegistrationProperties**, int>)(*(nint**)processingObject)[5])(
            processingObject, &local);
        properties = local;
        return hr;
    }

    public int Initialize(APOInitBaseStruct* data, uint size) =>
        ((delegate* unmanaged[Stdcall]<nint, uint, byte*, int>)(*(nint**)processingObject)[6])(
            processingObject, size, (byte*)data);

    public int IsInputFormatSupported(nint oppositeFormat, nint requestedFormat, out nint supported)
    {
        nint local = nint.Zero;
        int hr = ((delegate* unmanaged[Stdcall]<nint, nint, nint, nint*, int>)(*(nint**)processingObject)[7])(
            processingObject, oppositeFormat, requestedFormat, &local);
        supported = local;
        return hr;
    }

    public int IsOutputFormatSupported(nint oppositeFormat, nint requestedFormat, out nint supported)
    {
        nint local = nint.Zero;
        int hr = ((delegate* unmanaged[Stdcall]<nint, nint, nint, nint*, int>)(*(nint**)processingObject)[8])(
            processingObject, oppositeFormat, requestedFormat, &local);
        supported = local;
        return hr;
    }

    public int GetInputChannelCount(out uint channelCount)
    {
        uint local = 0;
        int hr = ((delegate* unmanaged[Stdcall]<nint, uint*, int>)(*(nint**)processingObject)[9])(
            processingObject, &local);
        channelCount = local;
        return hr;
    }

    public int LockForProcess(APOConnectionDescriptor** inputs, uint inputCount,
        APOConnectionDescriptor** outputs, uint outputCount) =>
        ((delegate* unmanaged[Stdcall]<nint, uint, APOConnectionDescriptor**, uint, APOConnectionDescriptor**, int>)(
            *(nint**)Configuration)[3])(Configuration, inputCount, inputs, outputCount, outputs);

    public int UnlockForProcess() =>
        ((delegate* unmanaged[Stdcall]<nint, int>)(*(nint**)Configuration)[4])(Configuration);

    public void ApoProcess(APOConnectionProperty** inputs, uint inputCount, APOConnectionProperty** outputs,
        uint outputCount) =>
        ((delegate* unmanaged[Stdcall]<nint, uint, APOConnectionProperty**, uint, APOConnectionProperty**, void>)(
            *(nint**)ProcessingObjectRt)[3])(ProcessingObjectRt, inputCount, inputs, outputCount, outputs);

    public uint CalcInputFrames(uint outputFrameCount) =>
        ((delegate* unmanaged[Stdcall]<nint, uint, uint>)(*(nint**)ProcessingObjectRt)[4])(
            ProcessingObjectRt, outputFrameCount);

    public uint CalcOutputFrames(uint inputFrameCount) =>
        ((delegate* unmanaged[Stdcall]<nint, uint, uint>)(*(nint**)ProcessingObjectRt)[5])(
            ProcessingObjectRt, inputFrameCount);

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
        {
            return;
        }

        if (_configuration != nint.Zero)
        {
            COMTestHost.Release(_configuration);
            _configuration = nint.Zero;
        }

        if (_processingObjectRt != nint.Zero)
        {
            COMTestHost.Release(_processingObjectRt);
            _processingObjectRt = nint.Zero;
        }

        COMTestHost.Release(processingObject);
    }
}