using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using CSAudio.Common;
using CSAudio.Common.AudioFormats;
using CSAudio.Common.Identifiers;
using CSAudio.Native;
using CSAudio.SDK.APO.Activation;
using CSAudio.SDK.APO.Processing;
using CSAudio.SDK.Diagnostics;
using CSAudio.SDK.Interop;
using JetBrains.Annotations;

namespace CSAudio.SDK.APO;

/// <summary>
///     Implements the Windows APO lifecycle, from format negotiation and connection setup to processing
///     buffers on the audio thread.
/// </summary>
/// <remarks>
///     <para>Derive a partial class, apply <see cref="APOMetadataAttribute" /> and
///     <see cref="GeneratedComClassAttribute" />, and implement <see cref="OnSetupProcessing" />
///     and <see cref="OnAudioProcess" />.</para>
///     <para>Reference the source generator from the effect project to supply class-specific metadata
///     and exports.</para>
/// </remarks>
[PublicAPI]
#pragma warning disable SYSLIB1097
public abstract unsafe class APOBase :
    IAudioProcessingObject,
    IAudioProcessingObjectRT,
    IAudioProcessingObjectConfiguration
{
    /// <summary>Identifies messages from the framework in activation diagnostics.</summary>
    private const string Scope = "APOBase";

    private const int StateInitialized = 0x1;
    private const int StateLocked = 0x2;
    internal const uint MaxStackConnections = 16;
    private const int MaxChannels = 4096;
    private const int MinSampleRate = 10;
    private const int MaxSampleRate = 384000;
    private const int DefaultSampleRate = 48000;
    private int _state;
    private int _callbackActive;
    private uint _lockedInputs, _lockedOutputs;
    private bool _lifetimeRegistered;
    private uint _maxInputFrameCount, _maxOutputFrameCount;
    private ushort _passThroughBlockAlign;

    /// <summary>Registers the newly constructed effect with the diagnostic lifetime counters.</summary>
    protected APOBase()
    {
        _lifetimeRegistered = true;
        APOLifetimeManager.InstanceCreated();
    }

    /// <summary>Balances the diagnostic instance count when the managed effect is finalized.</summary>
    ~APOBase()
    {
        try
        {
            if (!_lifetimeRegistered)
            {
                return;
            }

            _lifetimeRegistered = false;
            APOLifetimeManager.InstanceDestroyed();
        }
        catch
        {
            // Intentionally ignored.
        }
    }

    /// <summary>
    ///     The registration metadata. Emitted by the source generator from
    ///     <see cref="APOMetadataAttribute" />.
    /// </summary>
    protected abstract APOMetadataAttribute APOMetadata { get; }

    /// <summary>
    ///     Name used in diagnostics. Emitted by the source generator as a constant, so no type
    ///     has to be inspected at runtime.
    /// </summary>
    protected virtual string APOName => "APO";

    /// <summary>Output sample rate in frames per second. Available during <see cref="OnSetupProcessing" /> and while locked.</summary>
    protected uint SampleRate { get; private set; }

    /// <summary>Number of channels per output frame. Available during <see cref="OnSetupProcessing" /> and while locked.</summary>
    protected uint ChannelCount { get; private set; }

    /// <summary>Common format of the input connections. Available during <see cref="OnSetupProcessing" /> and while locked.</summary>
    protected APOStreamFormat InputFormat { get; private set; }

    /// <summary>Common format of the output connections. Available during <see cref="OnSetupProcessing" /> and while locked.</summary>
    protected APOStreamFormat OutputFormat { get; private set; }

    /// <summary><see langword="true" /> once <c>Initialize</c> succeeded.</summary>
    protected bool IsInitialized => (Volatile.Read(location: ref _state) & StateInitialized) != 0;

    /// <summary><see langword="true" /> while the APO is locked for processing.</summary>
    protected bool IsLocked => (Volatile.Read(location: ref _state) & StateLocked) != 0;

    /// <summary>Prepares effect state for a validated processing configuration before the first buffer arrives.</summary>
    /// <param name="sampleRate">Negotiated output frames per second.</param>
    /// <param name="channelCount">Number of channels per output frame.</param>
    /// <remarks><see cref="InputFormat" /> and <see cref="OutputFormat" /> are set before this hook runs.
    /// If this hook throws, <see cref="OnUnlock" /> is called to release partially acquired resources.</remarks>
    protected abstract void OnSetupProcessing(uint sampleRate, uint channelCount);

    /// <summary>Processes one engine callback using borrowed input and output buffers.</summary>
    /// <param name="inputs">Input connections and their valid frame counts for this pass.</param>
    /// <param name="outputs">Writable output contexts. Set the valid frame count and buffer flags for each produced output.</param>
    /// <remarks>Buffer pointers are valid only during the call. Keep allocation, locks, file I/O and logging out of this real-time hook.</remarks>
    protected abstract void OnAudioProcess(AudioConnectionBuffers inputs, AudioConnectionBuffers outputs);

    /// <summary>Override to reset effect-specific processing history when the engine requests a reset.</summary>
    protected virtual void OnReset()
    {
    }

    /// <summary>Releases processing resources, including resources acquired before setup failed.</summary>
    protected virtual void OnUnlock()
    {
    }

    /// <summary>Initializes effect-specific state after the base header and CLSID have been validated.</summary>
    /// <param name="initData">Borrowed address of the initialization block. Inspect the block size before reading optional fields.</param>
    /// <param name="initDataSize">Number of bytes supplied by the engine.</param>
    /// <returns><see langword="true" /> to accept the block and mark the instance initialized,
    /// or <see langword="false" /> to reject it.</returns>
    protected virtual bool OnInitialize(nint initData, uint initDataSize) => true;

    /// <summary>Returns the latency added by the effect in 100-nanosecond units. The default is zero.</summary>
    protected virtual long OnGetLatency() => 0;

    /// <summary>
    ///     Gets whether to require copy-compatible formats during negotiation and locking,
    ///     and matching input and output connection counts when locking.
    ///     Override this for effects that require bit-exact pass-through.
    /// </summary>
    protected virtual bool RequiresBitExactPassThrough => false;

    /// <summary>Determines whether an input format is acceptable for the supplied output format.</summary>
    /// <param name="oppositeFormat">Output format, or an invalid value if no usable output format was supplied.</param>
    /// <param name="requestedInputFormat">Input format to evaluate, including a proposed alternative during negotiation.</param>
    /// <returns><see langword="true" /> if the input format is acceptable. The default accepts
    /// 32-bit IEEE float input.</returns>
    protected virtual bool OnIsInputFormatSupported(in APOStreamFormat oppositeFormat,
        in APOStreamFormat requestedInputFormat) =>
        IsDefaultFloatFormat(in requestedInputFormat);

    /// <summary>Determines whether an output format is acceptable for the supplied input format.</summary>
    /// <param name="oppositeFormat">Input format, or an invalid value if no usable input format was supplied.</param>
    /// <param name="requestedOutputFormat">Output format to evaluate, including a proposed alternative during negotiation.</param>
    /// <returns><see langword="true" /> if the output format is acceptable. The default accepts
    /// 32-bit IEEE float output.</returns>
    protected virtual bool OnIsOutputFormatSupported(in APOStreamFormat oppositeFormat,
        in APOStreamFormat requestedOutputFormat) =>
        IsDefaultFloatFormat(in requestedOutputFormat);

    /// <summary>Calculates the corresponding input frame count.</summary>
    /// <param name="outputFrameCount">Number of output frames.</param>
    /// <returns>The corresponding input frame count. The default returns <paramref name="outputFrameCount" />.</returns>
    protected virtual uint OnCalcInputFrames(uint outputFrameCount) => outputFrameCount;

    /// <summary>Calculates the corresponding output frame count.</summary>
    /// <param name="inputFrameCount">Number of input frames.</param>
    /// <returns>The corresponding output frame count. The default returns <paramref name="inputFrameCount" />.</returns>
    protected virtual uint OnCalcOutputFrames(uint inputFrameCount) => inputFrameCount;

    // ---------------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------------

    /// <summary>Reads the stream format from an <c>IAudioMediaType</c> interface.</summary>
    /// <param name="mediaType">Borrowed COM interface pointer.</param>
    /// <param name="format">The stream format when the read succeeds.</param>
    /// <returns><see langword="true" /> if the format was read successfully.</returns>
    [MustUseReturnValue]
    protected static bool TryGetStreamFormat(nint mediaType, out APOStreamFormat format) =>
        AudioMediaTypeAccess.TryGetStreamFormat(mediaType, out format);

    private static bool IsDefaultFloatFormat(in APOStreamFormat format) =>
        format is { BitsPerSample: 32, ValidBitsPerSample: 32 } &&
        format.BlockAlign == format.Channels * sizeof(float) &&
        (format.FormatTag == WaveFormatTags.IeeeFloat ||
         (format.FormatTag == WaveFormatTags.Extensible && format.SubFormat == AudioSubtypes.IeeeFloat));

    /// <summary>Formats an HRESULT as an eight-digit hexadecimal value for native diagnostics.</summary>
    private static string Describe(int result) => $"0x{result:X8}";

    /// <summary>Describes a negotiated format or identifies an unreadable format pointer in diagnostics.</summary>
    private static string Describe(APOStreamFormat format) => format.IsValid ? format.ToString() : "<unreadable>";

    // ---------------------------------------------------------------------
    // IAudioProcessingObject
    // ---------------------------------------------------------------------

    /// <summary>Resets effect-specific processing history through <see cref="OnReset" />.</summary>
    /// <returns><c>S_OK</c> on success or <c>E_FAIL</c> if another guarded callback is active or the hook throws.</returns>
    [MustUseReturnValue]
    public int Reset()
    {
        if (Interlocked.CompareExchange(ref _callbackActive, 1, 0) != 0)
        {
            return HResults.E_FAIL;
        }

        try
        {
            OnReset();
            return HResults.S_OK;
        }
        catch (Exception ex)
        {
            Logger.Log($"{Scope}.Reset",
                $"{APOName}: OnReset threw hresult={Describe(ex.HResult)} {ex.Message}");
            return HResults.E_FAIL;
        }
        finally
        {
            Volatile.Write(ref _callbackActive, 0);
        }
    }

    /// <summary>Gets the latency contributed by the effect.</summary>
    /// <param name="time">The latency in 100-nanosecond units, or zero on failure.</param>
    /// <returns><c>S_OK</c> on success or <c>E_FAIL</c> if the latency hook throws.</returns>
    [MustUseReturnValue]
    public int GetLatency(out long time)
    {
        time = 0;

        try
        {
            time = OnGetLatency();
            return HResults.S_OK;
        }
        catch (Exception ex)
        {
            time = 0;
            Logger.Log($"{Scope}.GetLatency",
                $"{APOName}: OnGetLatency threw hresult={Describe(ex.HResult)} {ex.Message}");
            return HResults.E_FAIL;
        }
    }

    /// <summary>Allocates a new registration descriptor for the effect.</summary>
    /// <param name="props">The allocated block on success or <see langword="null" /> on failure.
    /// The caller must free the block with <c>CoTaskMemFree</c>.</param>
    /// <returns><c>S_OK</c> on success or <c>E_FAIL</c> if descriptor creation fails.</returns>
    [MustUseReturnValue]
    public int GetRegistrationProperties(out APORegistrationProperties* props)
    {
        props = null;

        try
        {
            props = BuildRegistrationProperties();
            return HResults.S_OK;
        }
        catch (Exception ex)
        {
            Logger.Log($"{Scope}.GetRegistrationProperties",
                $"{APOName}: threw hresult={Describe(ex.HResult)} {ex.Message}");
            return HResults.E_FAIL;
        }
    }

    /// <summary>Returns a separate COM task allocation owned by the caller.</summary>
    private APORegistrationProperties* BuildRegistrationProperties()
    {
        APOMetadataAttribute metadata = APOMetadata;

        APORegistrationProperties* result =
            (APORegistrationProperties*)Marshal.AllocCoTaskMem(sizeof(APORegistrationProperties));
        *result = default;

        result->ClassId = metadata.ClassId;
        result->Flags = (APOFlag)metadata.Flags;
        result->MajorVersion = metadata.MajorVersion;
        result->MinorVersion = metadata.MinorVersion;
        result->MinInputConnections = metadata.MinInputConnections;
        result->MaxInputConnections = metadata.EffectiveMaxInputConnections;
        result->MinOutputConnections = metadata.MinOutputConnections;
        result->MaxOutputConnections = metadata.EffectiveMaxOutputConnections;
        result->MaxInstances = metadata.MaxInstances;
        result->APOInterfaceCount = 1;

        Interop.StringWriter.Write(result->FriendlyName, metadata.FriendlyName);
        Interop.StringWriter.Write(result->CopyrightInfo, metadata.CopyrightInfo);

        Guid interfaceId = InterfaceIDs.IAudioProcessingObject;
        *(Guid*)((byte*)result + RegistrationPropertiesInterfaceListOffset) = interfaceId;

        return result;
    }

    /// <summary>
    ///     Offset of <c>APO_REG_PROPERTIES.iidAPOInterfaceList</c>. The managed structure
    ///     contains exactly one <see cref="Guid" /> slot for the variable length array.
    /// </summary>
    private static int RegistrationPropertiesInterfaceListOffset => sizeof(APORegistrationProperties) - sizeof(Guid);

    /// <summary>
    ///     Validates the initialization header and class ID, then passes the borrowed data to the effect's
    ///     initialization hook.
    /// </summary>
    /// <param name="dataSize">Number of bytes available at <paramref name="data" />.</param>
    /// <param name="data">Borrowed pointer to the initialization block, beginning with an <see cref="APOInitBaseStruct" />.</param>
    /// <returns><c>S_OK</c> when initialization succeeds, or a failure HRESULT if validation or initialization fails.</returns>
    [MustUseReturnValue]
    public int Initialize(uint dataSize, byte* data)
    {
        if (Interlocked.CompareExchange(ref _callbackActive, 1, 0) != 0)
        {
            return HResults.E_FAIL;
        }

        try
        {
            if (IsInitialized)
            {
                Logger.Log($"{Scope}.Initialize",
                    $"{APOName}: already initialized, HRESULT {Describe(HResults.APOERR_ALREADY_INITIALIZED)}");
                return HResults.APOERR_ALREADY_INITIALIZED;
            }

            if (data == null)
            {
                Logger.Log($"{Scope}.Initialize",
                    $"{APOName}: data is null, HRESULT {Describe(HResults.E_POINTER)}");
                return HResults.E_POINTER;
            }

            if (dataSize < sizeof(APOInitBaseStruct))
            {
                Logger.Log($"{Scope}.Initialize",
                    $"{APOName}: {dataSize} bytes is smaller than APOInitBaseStruct ({sizeof(APOInitBaseStruct)}), " +
                    $"HRESULT {Describe(HResults.E_INVALIDARG)}");
                return HResults.E_INVALIDARG;
            }

            APOInitBaseStruct* init = (APOInitBaseStruct*)data;

            if (init->Size < sizeof(APOInitBaseStruct) || init->Size > dataSize)
            {
                Logger.Log($"{Scope}.Initialize",
                    $"{APOName}: header cbSize {init->Size} too small, HRESULT {Describe(HResults.E_INVALIDARG)}");
                return HResults.E_INVALIDARG;
            }

            if (init->ClassId != APOMetadata.ClassId)
            {
                Logger.Log($"{Scope}.Initialize",
                    $"{APOName}: CLSID mismatch ({init->ClassId:B} != {APOMetadata.ClassId:B}), " +
                    $"HRESULT {Describe(HResults.APOERR_INVALID_APO_CLSID)}");
                return HResults.APOERR_INVALID_APO_CLSID;
            }

            if (!OnInitialize((nint)data, dataSize))
            {
                Logger.Log($"{Scope}.Initialize",
                    $"{APOName}: rejected by OnInitialize, HRESULT {Describe(HResults.E_FAIL)}");
                return HResults.E_FAIL;
            }

            Volatile.Write(location: ref _state, Volatile.Read(location: ref _state) | StateInitialized);
            return HResults.S_OK;
        }
        catch (Exception ex)
        {
            Logger.Log($"{Scope}.Initialize",
                $"{APOName}: threw hresult={Describe(ex.HResult)} {ex.Message}");
            return HResults.E_FAIL;
        }
        finally
        {
            Volatile.Write(ref _callbackActive, 0);
        }
    }

    /// <summary>Negotiates an input format given an optional output format.</summary>
    /// <param name="oppositeFormat">Borrowed output media type pointer, or zero if unspecified.</param>
    /// <param name="requestedInputFormat">Borrowed pointer to the requested input media type.</param>
    /// <param name="supportedInputFormat">Address that receives the supported media type pointer.
    /// The caller must release the returned COM reference on success.</param>
    /// <returns><c>S_OK</c> for the requested format, <c>S_FALSE</c> for an alternative,
    /// or a failure HRESULT if negotiation fails.</returns>
    [MustUseReturnValue]
    public int IsInputFormatSupported(nint oppositeFormat, nint requestedInputFormat, nint* supportedInputFormat) =>
        NegotiateFormat(oppositeFormat, requestedInputFormat, supportedInputFormat, isInput: true);

    /// <summary>Negotiates an output format given an optional input format.</summary>
    /// <param name="oppositeFormat">Borrowed input media type pointer, or zero if unspecified.</param>
    /// <param name="requestedOutputFormat">Borrowed pointer to the requested output media type.</param>
    /// <param name="supportedOutputFormat">Address that receives the supported media type pointer.
    /// The caller must release the returned COM reference on success.</param>
    /// <returns><c>S_OK</c> for the requested format, <c>S_FALSE</c> for an alternative,
    /// or a failure HRESULT if negotiation fails.</returns>
    [MustUseReturnValue]
    public int IsOutputFormatSupported(nint oppositeFormat, nint requestedOutputFormat, nint* supportedOutputFormat) =>
        NegotiateFormat(oppositeFormat, requestedOutputFormat, supportedOutputFormat, isInput: false);

    private int NegotiateFormat(nint oppositeFormat, nint requestedFormat, nint* supportedFormat, bool isInput)
    {
        string scope = isInput
            ? $"{Scope}.{nameof(IsInputFormatSupported)}"
            : $"{Scope}.{nameof(IsOutputFormatSupported)}";
        string side = isInput ? "input" : "output";

        if (supportedFormat == null)
        {
            Logger.Log(scope,
                $"{APOName}: out pointer is null, HRESULT {Describe(HResults.E_POINTER)}");
            return HResults.E_POINTER;
        }

        *supportedFormat = nint.Zero;

        if (requestedFormat == nint.Zero)
        {
            Logger.Log(scope,
                $"{APOName}: requested format is null, HRESULT {Describe(HResults.E_POINTER)}");
            return HResults.E_POINTER;
        }

        try
        {
            bool validOpposite = TryGetStreamFormat(oppositeFormat, out APOStreamFormat opposite) &&
                                 IsSupportedConnectionFormat(in opposite);
            if (!validOpposite)
            {
                opposite = default;
            }

            if (!TryGetStreamFormat(requestedFormat, out APOStreamFormat requested))
            {
                Logger.Log(scope,
                    $"{APOName}: invalid requested format ({Describe(requested)})");
                return HResults.APOERR_FORMAT_NOT_SUPPORTED;
            }

            APOProcessingOptions flags = APOMetadata.Flags;

            if (SupportsFormat(flags, in opposite, in requested, isInput))
            {
                AudioMediaTypeAccess.AddRef(requestedFormat);
                *supportedFormat = requestedFormat;
                return HResults.S_OK;
            }

            if (validOpposite && opposite != requested && SupportsFormat(flags, in opposite, in opposite, isInput))
            {
                Logger.Log(scope, $"{APOName}: suggesting {(isInput ? "output" : "input")} format " +
                                  $"({Describe(opposite)}) for requested {side} ({Describe(requested)})");
                AudioMediaTypeAccess.AddRef(oppositeFormat);
                *supportedFormat = oppositeFormat;
                return HResults.S_FALSE;
            }

            APOStreamFormat layout = validOpposite && flags.HasFlag(APOProcessingOptions.SamplePerFrameMustMatch)
                ? opposite
                : requested;
            uint sampleRate = isInput && requested.SamplesPerSecond is >= MinSampleRate and <= MaxSampleRate
                ? requested.SamplesPerSecond
                : DefaultSampleRate;
            APOStreamFormat fallback = new()
            {
                FormatTag = WaveFormatTags.Extensible,
                Channels = layout.Channels,
                SamplesPerSecond = validOpposite && flags.HasFlag(APOProcessingOptions.FramesPerSecondMustMatch)
                    ? opposite.SamplesPerSecond
                    : sampleRate,
                BitsPerSample = 32,
                ValidBitsPerSample = 32,
                BlockAlign = (ushort)(layout.Channels * sizeof(float)),
                ChannelMask = layout.ChannelMask,
                SubFormat = AudioSubtypes.IeeeFloat,
                ExtraSize = 22
            };

            if (fallback != requested && (ulong)fallback.SamplesPerSecond * fallback.BlockAlign <= uint.MaxValue &&
                SupportsFormat(flags, in opposite, in fallback, isInput))
            {
                UncompressedAudioFormat format = new()
                {
                    FormatType = fallback.SubFormat,
                    SamplesPerFrame = fallback.Channels,
                    BytesPerSampleContainer = sizeof(float),
                    ValidBitsPerSample = fallback.ValidBitsPerSample,
                    FramesPerSecond = fallback.SamplesPerSecond,
                    ChannelMask = fallback.ChannelMask
                };
                Logger.Log(scope,
                    $"{APOName}: suggesting default format ({Describe(fallback)}) for requested {side} ({Describe(requested)})");
                int result =
                    AudioMediaTypeFactory.CreateAudioMediaTypeFromUncompressedAudioFormat(&format,
                        supportedFormat);
                return result == HResults.S_OK ? HResults.S_FALSE : result;
            }

            Logger.Log(scope,
                $"{APOName}: {side} format rejected (requested={Describe(requested)}, opposite={Describe(opposite)}), " +
                $"HRESULT {Describe(HResults.APOERR_FORMAT_NOT_SUPPORTED)}");
            return HResults.APOERR_FORMAT_NOT_SUPPORTED;
        }
        catch (Exception ex)
        {
            *supportedFormat = nint.Zero;
            Logger.Log(scope,
                $"{APOName}: threw hresult={Describe(ex.HResult)} {ex.Message}");
            return HResults.E_FAIL;
        }
    }

    /// <summary>Gets the input channel count from the processing configuration.</summary>
    /// <param name="channelCount">The stored input channel count, or zero when no configuration is set.</param>
    /// <returns><c>S_OK</c>.</returns>
    [MustUseReturnValue]
    public int GetInputChannelCount(out uint channelCount)
    {
        channelCount = InputFormat.Channels;
        return HResults.S_OK;
    }

    // ---------------------------------------------------------------------
    // IAudioProcessingObjectRT
    // ---------------------------------------------------------------------

    /// <summary>
    ///     Presents the engine's connection buffers to the effect for one processing pass and copies the
    ///     resulting output frame counts and flags back to the native descriptors.
    /// </summary>
    /// <param name="inputConnectionCount">Number of entries in <paramref name="inputConnections" />.</param>
    /// <param name="inputConnections">Borrowed array of pointers to input buffer properties.</param>
    /// <param name="outputConnectionCount">Number of entries in <paramref name="outputConnections" />.</param>
    /// <param name="outputConnections">Borrowed array of pointers to writable output buffer properties.</param>
    /// <remarks>Processing requires a locked configuration and matching connection counts. The callback
    /// uses pass-through when the connection count exceeds the processing limit, no input is usable,
    /// or processing throws.</remarks>
    public void APOProcess(
        uint inputConnectionCount,
        APOConnectionProperty** inputConnections,
        uint outputConnectionCount,
        APOConnectionProperty** outputConnections)
    {
        // Keep the audio callback free of diagnostic formatting and output.
        if (Interlocked.CompareExchange(ref _callbackActive, 1, 0) != 0)
        {
            return;
        }

        try
        {
            if (!IsLocked)
            {
                return;
            }

            if (inputConnectionCount != _lockedInputs || outputConnectionCount != _lockedOutputs ||
                inputConnections == null || outputConnections == null ||
                inputConnectionCount == 0 || outputConnectionCount == 0)
            {
                return;
            }

            if (inputConnectionCount > MaxStackConnections || outputConnectionCount > MaxStackConnections)
            {
                Bypass(inputConnectionCount, inputConnections, outputConnectionCount, outputConnections);
                return;
            }

            AudioFrameContext* inputs = stackalloc AudioFrameContext[(int)inputConnectionCount];
            AudioFrameContext* outputs = stackalloc AudioFrameContext[(int)outputConnectionCount];

            bool anyInputUsable = false;
            uint inputFrameCount = 0;
            ulong maxInputBytes = (ulong)_maxInputFrameCount * InputFormat.BlockAlign;
            ulong maxOutputBytes = (ulong)_maxOutputFrameCount * OutputFormat.BlockAlign;

            for (int i = 0; i < inputConnectionCount; i++)
            {
                APOConnectionProperty* connection = inputConnections[i];

                if (connection == null)
                {
                    inputs[i] = new AudioFrameContext(nint.Zero, 0, 0, APOBufferFlags.Invalid);
                    continue;
                }

                inputs[i] = new AudioFrameContext(
                    dataPointer: (nint)connection->Buffer,
                    frameCount: Math.Min(connection->ValidFrameCount, _maxInputFrameCount),
                    maxFrameCount: _maxInputFrameCount,
                    bufferFlags: connection->BufferFlags,
                    bufferBytes: maxInputBytes);

                if (!inputs[i].IsSilent && (inputs[i].IsInvalid || inputs[i].DataPointer == nint.Zero))
                {
                    continue;
                }

                anyInputUsable = true;
                inputFrameCount = Math.Max(inputFrameCount, inputs[i].FrameCount);
            }

            if (!anyInputUsable)
            {
                Bypass(inputConnectionCount, inputConnections, outputConnectionCount, outputConnections);
                return;
            }

            uint defaultFrameCount = Math.Min(CalcOutputFrames(inputFrameCount), _maxOutputFrameCount);

            for (int i = 0; i < outputConnectionCount; i++)
            {
                APOConnectionProperty* connection = outputConnections[i];
                if (connection == null || connection->Buffer == nuint.Zero)
                {
                    outputs[i] = new AudioFrameContext(nint.Zero, 0, 0, APOBufferFlags.Invalid);
                    continue;
                }

                uint frameCount = Math.Min(connection->ValidFrameCount, _maxOutputFrameCount);

                outputs[i] = new AudioFrameContext(
                    dataPointer: (nint)connection->Buffer,
                    frameCount: frameCount == 0 ? defaultFrameCount : frameCount,
                    maxFrameCount: _maxOutputFrameCount,
                    bufferFlags: APOBufferFlags.Invalid,
                    bufferBytes: maxOutputBytes);
            }

            OnAudioProcess(inputs: new AudioConnectionBuffers(inputs, (int)inputConnectionCount),
                outputs: new AudioConnectionBuffers(outputs, (int)outputConnectionCount));

            for (int i = 0; i < outputConnectionCount; i++)
            {
                APOConnectionProperty* connection = outputConnections[i];
                if (connection == null)
                {
                    continue;
                }

                AudioFrameContext context = outputs[i];
                uint validFrames = Math.Min(context.FrameCount, _maxOutputFrameCount);

                if (context.DataPointer == nint.Zero || context.IsInvalid)
                {
                    connection->ValidFrameCount = 0;
                    connection->BufferFlags = APOBufferFlags.Invalid;
                }
                else if (validFrames == 0)
                {
                    connection->ValidFrameCount = 0;
                    connection->BufferFlags = APOBufferFlags.Silent;
                }
                else
                {
                    connection->ValidFrameCount = validFrames;
                    connection->BufferFlags = context.BufferFlags;
                }
            }
        }
        catch
        {
            // Never let a managed exception escape into the audio engine: fall back to a byte
            // exact pass through of the input data.
            Bypass(inputConnectionCount, inputConnections, outputConnectionCount, outputConnections);
        }
        finally
        {
            Volatile.Write(ref _callbackActive, 0);
        }
    }

    /// <summary>Computes the input frame count needed to produce the requested output block.</summary>
    /// <param name="outputFrameCount">Number of output frames.</param>
    /// <returns>The input frame count from <see cref="OnCalcInputFrames" />, or <paramref name="outputFrameCount" /> if the hook throws.</returns>
    [MustUseReturnValue]
    public uint CalcInputFrames(uint outputFrameCount)
    {
        try
        {
            return OnCalcInputFrames(outputFrameCount);
        }
        catch
        {
            return outputFrameCount;
        }
    }

    /// <summary>Computes the output frame count expected from the supplied input block.</summary>
    /// <param name="inputFrameCount">Number of input frames.</param>
    /// <returns>The output frame count from <see cref="OnCalcOutputFrames" />, or <paramref name="inputFrameCount" /> if the hook throws.</returns>
    [MustUseReturnValue]
    public uint CalcOutputFrames(uint inputFrameCount)
    {
        try
        {
            return OnCalcOutputFrames(inputFrameCount);
        }
        catch
        {
            return inputFrameCount;
        }
    }

    // ---------------------------------------------------------------------
    // IAudioProcessingObjectConfiguration
    // ---------------------------------------------------------------------

    /// <summary>
    ///     Validates the engine's connection descriptors and formats, records frame capacities and invokes
    ///     setup before marking the instance ready for processing.
    /// </summary>
    /// <param name="inputConnectionCount">Number of entries in <paramref name="inputConnections" />.</param>
    /// <param name="inputConnections">Borrowed array of pointers to input connection descriptors.</param>
    /// <param name="outputConnectionCount">Number of entries in <paramref name="outputConnections" />.</param>
    /// <param name="outputConnections">Borrowed array of pointers to output connection descriptors.</param>
    /// <returns><c>S_OK</c> when locked, or a failure HRESULT if validation or setup fails or the lock cannot be acquired.</returns>
    [MustUseReturnValue]
    public int LockForProcess(
        uint inputConnectionCount,
        APOConnectionDescriptor** inputConnections,
        uint outputConnectionCount,
        APOConnectionDescriptor** outputConnections)
    {
        if (Interlocked.CompareExchange(ref _callbackActive, 1, 0) != 0)
        {
            return HResults.E_FAIL;
        }

        try
        {
            if (IsLocked)
            {
                Logger.Log($"{Scope}.LockForProcess",
                    $"{APOName}: already locked, HRESULT {Describe(HResults.APOERR_APO_LOCKED)}");
                return HResults.APOERR_APO_LOCKED;
            }

            APOMetadataAttribute metadata = APOMetadata;

            if (inputConnectionCount < metadata.MinInputConnections ||
                inputConnectionCount > metadata.EffectiveMaxInputConnections ||
                outputConnectionCount < metadata.MinOutputConnections ||
                outputConnectionCount > metadata.EffectiveMaxOutputConnections)
            {
                Logger.Log($"{Scope}.LockForProcess",
                    $"{APOName}: {inputConnectionCount} in / {outputConnectionCount} out is outside the " +
                    $"registered range {metadata.MinInputConnections}..{metadata.EffectiveMaxInputConnections} / " +
                    $"{metadata.MinOutputConnections}..{metadata.EffectiveMaxOutputConnections}, " +
                    $"HRESULT {Describe(HResults.APOERR_NUM_CONNECTIONS_INVALID)}");
                return HResults.APOERR_NUM_CONNECTIONS_INVALID;
            }

            if (inputConnections == null || outputConnections == null)
            {
                Logger.Log($"{Scope}.LockForProcess",
                    $"{APOName}: descriptor array is null, HRESULT {Describe(HResults.E_POINTER)}");
                return HResults.E_POINTER;
            }

            if (!ValidateConnection(inputConnectionCount, inputConnections, isInput: true,
                    out APOStreamFormat inputFormat, out uint maxInputFrameCount) ||
                !ValidateConnection(outputConnectionCount, outputConnections, isInput: false,
                    out APOStreamFormat outputFormat, out uint maxOutputFrameCount))
            {
                Logger.Log($"{Scope}.LockForProcess",
                    $"{APOName}: invalid connection descriptor, " +
                    $"HRESULT {Describe(HResults.APOERR_INVALID_CONNECTION_FORMAT)}");
                return HResults.APOERR_INVALID_CONNECTION_FORMAT;
            }

            if (!ValidateFormatAgreement(metadata.Flags, inputFormat, outputFormat))
            {
                Logger.Log($"{Scope}.LockForProcess",
                    $"{APOName}: formats violate the registered APOProcessingOptions {metadata.Flags}: " +
                    $"in={Describe(inputFormat)} out={Describe(outputFormat)}, " +
                    $"HRESULT {Describe(HResults.APOERR_INVALID_CONNECTION_FORMAT)}");
                return HResults.APOERR_INVALID_CONNECTION_FORMAT;
            }

            if (!OnIsInputFormatSupported(in outputFormat, in inputFormat) ||
                !OnIsOutputFormatSupported(in inputFormat, in outputFormat))
            {
                Logger.Log($"{Scope}.LockForProcess",
                    $"{APOName}: format rejected by effect hooks: " +
                    $"in={Describe(inputFormat)} out={Describe(outputFormat)}, " +
                    $"HRESULT {Describe(HResults.APOERR_INVALID_CONNECTION_FORMAT)}");
                return HResults.APOERR_INVALID_CONNECTION_FORMAT;
            }

            bool copyCompatible = AudioMediaTypeAccess.AreCopyCompatible(in inputFormat, in outputFormat);
            if (RequiresBitExactPassThrough && (!copyCompatible || inputConnectionCount != outputConnectionCount))
            {
                Logger.Log($"{Scope}.LockForProcess",
                    $"{APOName}: bit-exact pass-through requires matching connections and copy-compatible formats: " +
                    $"in={Describe(inputFormat)} out={Describe(outputFormat)}, " +
                    $"HRESULT {Describe(HResults.APOERR_INVALID_CONNECTION_FORMAT)}");
                return HResults.APOERR_INVALID_CONNECTION_FORMAT;
            }

            if (!metadata.Flags.HasFlag(APOProcessingOptions.InPlace) &&
                BuffersOverlap(inputConnectionCount, inputConnections, outputConnectionCount, outputConnections))
            {
                Logger.Log($"{Scope}.LockForProcess",
                    $"{APOName}: input and output share a buffer but APOProcessingOptions.InPlace is not set, " +
                    $"HRESULT {Describe(HResults.APOERR_BUFFERS_OVERLAP)}");
                return HResults.APOERR_BUFFERS_OVERLAP;
            }

            InputFormat = inputFormat;
            OutputFormat = outputFormat;
            ChannelCount = outputFormat.Channels;
            SampleRate = outputFormat.SamplesPerSecond;
            _maxInputFrameCount = maxInputFrameCount;
            _maxOutputFrameCount = maxOutputFrameCount;
            _lockedInputs = inputConnectionCount;
            _lockedOutputs = outputConnectionCount;
            _passThroughBlockAlign = copyCompatible ? inputFormat.BlockAlign : (ushort)0;

            try
            {
                OnSetupProcessing(SampleRate, ChannelCount);
            }
            catch
            {
                try
                {
                    OnUnlock();
                }
                catch (Exception ex)
                {
                    Logger.Log($"{Scope}.LockForProcess",
                        $"{APOName}: setup cleanup threw hresult={Describe(ex.HResult)} {ex.Message}");
                }

                throw;
            }

            Volatile.Write(location: ref _state, Volatile.Read(location: ref _state) | StateLocked);

            if (Logger.Enabled)
            {
                Logger.Log($"{Scope}.LockForProcess",
                    $"{APOName}: configured in={Describe(inputFormat)}, out={Describe(outputFormat)}, " +
                    $"max frames in/out={maxInputFrameCount}/{maxOutputFrameCount}");
            }

            return HResults.S_OK;
        }
        catch (Exception ex)
        {
            Logger.Log($"{Scope}.LockForProcess",
                $"{APOName}: threw hresult={Describe(ex.HResult)} {ex.Message}");

            ClearProcessingState();
            return HResults.E_FAIL;
        }
        finally
        {
            Volatile.Write(ref _callbackActive, 0);
        }
    }

    /// <summary>Calls the effect's unlock hook and clears the processing state even if the hook fails.</summary>
    /// <returns><c>S_OK</c> on success, <c>APOERR_ALREADY_UNLOCKED</c> if the APO is already unlocked,
    /// or <c>E_FAIL</c> if another guarded callback is active or the hook throws.</returns>
    [MustUseReturnValue]
    public int UnlockForProcess()
    {
        if (Interlocked.CompareExchange(ref _callbackActive, 1, 0) != 0)
        {
            return HResults.E_FAIL;
        }

        try
        {
            if (!IsLocked)
            {
                Logger.Log($"{Scope}.UnlockForProcess",
                    $"{APOName}: not locked, HRESULT {Describe(HResults.APOERR_ALREADY_UNLOCKED)}");
                return HResults.APOERR_ALREADY_UNLOCKED;
            }

            try
            {
                OnUnlock();
                return HResults.S_OK;
            }
            catch (Exception ex)
            {
                Logger.Log($"{Scope}.UnlockForProcess",
                    $"{APOName}: OnUnlock threw hresult={Describe(ex.HResult)} {ex.Message}");
                return HResults.E_FAIL;
            }
            finally
            {
                ClearProcessingState();
            }
        }
        finally
        {
            Volatile.Write(ref _callbackActive, 0);
        }
    }

    // ---------------------------------------------------------------------
    // Validation and fallbacks
    // ---------------------------------------------------------------------

    private void ClearProcessingState()
    {
        _lockedInputs = 0;
        _lockedOutputs = 0;
        _maxInputFrameCount = 0;
        _maxOutputFrameCount = 0;
        _passThroughBlockAlign = 0;
        InputFormat = default;
        OutputFormat = default;
        SampleRate = 0;
        ChannelCount = 0;
        Volatile.Write(ref _state, Volatile.Read(ref _state) & ~StateLocked);
    }

    /// <summary>
    ///     Validates a connection descriptor array and returns the format of the first
    ///     connection together with the smallest advertised frame capacity.
    /// </summary>
    private bool ValidateConnection(
        uint connectionCount,
        APOConnectionDescriptor** connections,
        bool isInput,
        out APOStreamFormat format,
        out uint maxFrameCount)
    {
        format = default;
        maxFrameCount = 0;
        string side = isInput ? "in" : "out";

        for (int i = 0; i < connectionCount; i++)
        {
            APOConnectionDescriptor* descriptor = connections[i];

            if (descriptor == null)
            {
                Logger.Log($"{Scope}.LockForProcess",
                    $"{APOName}: {side}[{i}] descriptor is null");
                return false;
            }

            if (descriptor->MaxFrameCount == 0)
            {
                Logger.Log($"{Scope}.LockForProcess",
                    $"{APOName}: {side}[{i}] MaxFrameCount is 0");
                return false;
            }

            maxFrameCount = maxFrameCount == 0
                ? descriptor->MaxFrameCount
                : Math.Min(maxFrameCount, descriptor->MaxFrameCount);

            if (!TryGetStreamFormat(descriptor->Format, out APOStreamFormat current) ||
                !IsSupportedConnectionFormat(in current) ||
                (ulong)descriptor->MaxFrameCount * (uint)Math.Max((int)current.BlockAlign, current.Channels) >
                int.MaxValue ||
                (i != 0 && current != format))
            {
                Logger.Log($"{Scope}.LockForProcess",
                    $"{APOName}: {side}[{i}] invalid or incompatible connection format");
                return false;
            }

            format = current;
        }

        return maxFrameCount > 0;
    }

    /// <summary>
    ///     Honors the <see cref="APOProcessingOptions" /> requirements of the registration metadata.
    /// </summary>
    private static bool ValidateFormatAgreement(APOProcessingOptions flags, APOStreamFormat input,
        APOStreamFormat output)
    {
        if (flags.HasFlag(APOProcessingOptions.SamplePerFrameMustMatch) && input.Channels != output.Channels)
        {
            return false;
        }

        if (flags.HasFlag(APOProcessingOptions.FramesPerSecondMustMatch) &&
            input.SamplesPerSecond != output.SamplesPerSecond)
        {
            return false;
        }

        return !flags.HasFlag(APOProcessingOptions.BitPerSampleMustMatch) ||
               (input.BitsPerSample == output.BitsPerSample && input.ValidBitsPerSample == output.ValidBitsPerSample);
    }

    private bool SupportsFormat(APOProcessingOptions flags, in APOStreamFormat opposite,
        in APOStreamFormat format, bool isInput) =>
        IsSupportedConnectionFormat(in format) &&
        (!opposite.IsValid || ValidateFormatAgreement(flags, opposite, format)) &&
        (!RequiresBitExactPassThrough || (opposite.IsValid
            ? AudioMediaTypeAccess.AreCopyCompatible(in opposite, in format)
            : AudioMediaTypeAccess.AreCopyCompatible(in format, in format))) &&
        (isInput
            ? OnIsInputFormatSupported(in opposite, in format)
            : OnIsOutputFormatSupported(in opposite, in format));

    private static bool IsSupportedConnectionFormat(in APOStreamFormat format) =>
        format.Channels is > 0 and <= MaxChannels && format.SamplesPerSecond is >= MinSampleRate and <= MaxSampleRate &&
        format.BlockAlign != 0;

    /// <summary>
    ///     Copies frames from each input to its matching output when the locked formats are
    ///     copy-compatible. Silent inputs and incompatible formats mark paired outputs as silent.
    ///     Unpaired outputs and outputs without a buffer are marked invalid.
    /// </summary>
    /// <param name="inputs">Borrowed input contexts for the current processing pass.</param>
    /// <param name="outputs">Writable output contexts whose frame counts and buffer flags are updated.</param>
    protected void PassThrough(AudioConnectionBuffers inputs, AudioConnectionBuffers outputs)
    {
        for (int i = 0; i < outputs.Length; i++)
        {
            AudioFrameContext input = i < inputs.Length ? inputs[i] : default;
            ref AudioFrameContext output = ref outputs[i];
            TransferFrames(in input, ref output);
        }
    }

    private void TransferFrames(in AudioFrameContext input, ref AudioFrameContext output)
    {
        if (input.BufferFlags is not (APOBufferFlags.Valid or APOBufferFlags.Silent) ||
            output.DataPointer == nint.Zero)
        {
            output.FrameCount = 0;
            output.BufferFlags = APOBufferFlags.Invalid;
            return;
        }

        output.FrameCount = Math.Min(input.FrameCount, Math.Min(input.MaxFrameCount, output.MaxFrameCount));
        if (input.IsSilent || input.DataPointer == nint.Zero || _passThroughBlockAlign == 0)
        {
            output.BufferFlags = APOBufferFlags.Silent;
            return;
        }

        long bytes = (long)output.FrameCount * _passThroughBlockAlign;
        if (bytes > 0 && input.DataPointer != output.DataPointer)
        {
            Buffer.MemoryCopy((void*)input.DataPointer, (void*)output.DataPointer, bytes, bytes);
        }

        output.BufferFlags = APOBufferFlags.Valid;
    }

    /// <summary>
    ///     Detects overlapping input and output address ranges. An APO that does not declare
    ///     <see cref="APOProcessingOptions.InPlace" /> cannot process such a graph.
    /// </summary>
    /// <param name="inputConnectionCount">Number of entries in <paramref name="inputConnections" />.</param>
    /// <param name="inputConnections">Array of pointers to input connection descriptors.</param>
    /// <param name="outputConnectionCount">Number of entries in <paramref name="outputConnections" />.</param>
    /// <param name="outputConnections">Array of pointers to output connection descriptors.</param>
    /// <returns><see langword="true" /> if any input and output buffer ranges overlap.</returns>
    /// <remarks>Entries without a usable buffer, frame capacity, or block alignment are skipped.</remarks>
    [Pure]
    protected static bool BuffersOverlap(
        uint inputConnectionCount,
        APOConnectionDescriptor** inputConnections,
        uint outputConnectionCount,
        APOConnectionDescriptor** outputConnections)
    {
        for (int i = 0; i < inputConnectionCount; i++)
        {
            APOConnectionDescriptor* input = inputConnections[i];

            if (input == null || input->Buffer == nuint.Zero || input->MaxFrameCount == 0 ||
                !TryGetStreamFormat(input->Format, out APOStreamFormat inputFormat) || inputFormat.BlockAlign == 0)
            {
                continue;
            }

            ulong inputBytes = (ulong)input->MaxFrameCount * inputFormat.BlockAlign;

            for (int j = 0; j < outputConnectionCount; j++)
            {
                APOConnectionDescriptor* output = outputConnections[j];

                if (output == null || output->Buffer == nuint.Zero || output->MaxFrameCount == 0 ||
                    !TryGetStreamFormat(output->Format, out APOStreamFormat outputFormat) ||
                    outputFormat.BlockAlign == 0)
                {
                    continue;
                }

                ulong outputBytes = (ulong)output->MaxFrameCount * outputFormat.BlockAlign;
                bool overlaps = input->Buffer <= output->Buffer
                    ? output->Buffer - input->Buffer < inputBytes
                    : input->Buffer - output->Buffer < outputBytes;

                if (overlaps)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    ///     Adapts the native connections to the shared copy path when processing fails.
    /// </summary>
    private void Bypass(
        uint inputConnectionCount,
        APOConnectionProperty** inputConnections,
        uint outputConnectionCount,
        APOConnectionProperty** outputConnections)
    {
        if (inputConnections == null || outputConnections == null)
        {
            return;
        }

        for (uint i = 0; i < outputConnectionCount; i++)
        {
            APOConnectionProperty* output = outputConnections[i];
            if (output == null)
            {
                continue;
            }

            APOConnectionProperty* input = i < inputConnectionCount ? inputConnections[i] : null;
            AudioFrameContext source = input == null
                ? default
                : new AudioFrameContext((nint)input->Buffer, input->ValidFrameCount, _maxInputFrameCount,
                    input->BufferFlags);
            AudioFrameContext destination = new((nint)output->Buffer, 0, _maxOutputFrameCount, APOBufferFlags.Invalid);
            TransferFrames(in source, ref destination);
            output->ValidFrameCount = destination.FrameCount;
            output->BufferFlags = destination.BufferFlags;
        }
    }
}