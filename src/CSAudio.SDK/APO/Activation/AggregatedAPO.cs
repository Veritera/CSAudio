using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSAudio.Common.Identifiers;
using CSAudio.Native;
using CSAudio.SDK.Interop;

namespace CSAudio.SDK.APO.Activation;

/// <summary>One non-delegating inner IUnknown and stable delegating views of the APOBase interfaces.</summary>
internal static unsafe class AggregatedAPO
{
    /// <summary>Copies slots in ABI order into unmanaged storage associated with the adapter type.</summary>
    private static nint* AllocateVTable(params nint[] slots)
    {
        nint* table = (nint*)RuntimeHelpers.AllocateTypeAssociatedMemory(typeof(AggregatedAPO),
            slots.Length * sizeof(nint));
        slots.AsSpan().CopyTo(new Span<nint>(table, slots.Length));
        return table;
    }

    /// <summary>Vtable that manages the private inner identity until its last reference is released.</summary>
    private static readonly nint* InnerTable = AllocateVTable(
        (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOIdentity*, Guid*, nint*, int>)&InnerQuery,
        (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOIdentity*, uint>)&InnerAddRef,
        (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOIdentity*, uint>)&InnerRelease);

    /// <summary>Prepends the controlling IUnknown methods to the interface-specific forwarding slots.</summary>
    private static nint MakeViewTable(params nint[] methods) => (nint)AllocateVTable(
    [
        (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, Guid*, nint*, int>)&OuterQuery,
        (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, uint>)&OuterAddRef,
        (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, uint>)&OuterRelease, .. methods
    ]);

    /// <summary>Lists the native interfaces for which this adapter can preserve the outer object's identity.</summary>
    private static readonly AggregatedAPOInterface[] Interfaces =
    [
        new(InterfaceIDs.IAudioProcessingObject, MakeViewTable(
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, int>)&Reset,
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, long*, int>)&GetLatency,
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, APORegistrationProperties**, int>)
            &GetRegistrationProperties,
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, uint, byte*, int>)&Initialize,
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, nint, nint, nint*, int>)
            &IsInputFormatSupported,
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, nint, nint, nint*, int>)
            &IsOutputFormatSupported,
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, uint*, int>)&GetInputChannelCount)),
        new(InterfaceIDs.IAudioProcessingObjectRT, MakeViewTable(
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, uint, APOConnectionProperty**, uint,
                APOConnectionProperty**,
                void>)&APOProcess,
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, uint, uint>)&CalcInputFrames,
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, uint, uint>)&CalcOutputFrames)),
        new(InterfaceIDs.IAudioProcessingObjectConfiguration, MakeViewTable(
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, uint, APOConnectionDescriptor**, uint,
                APOConnectionDescriptor**,
                int>)&LockForProcess,
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, int>)&UnlockForProcess)),
        new(InterfaceIDs.IAudioSystemEffects, MakeViewTable()),
        new(InterfaceIDs.IAudioSystemEffects2, MakeViewTable(
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, Guid**, uint*, nint, int>)
            &GetEffectsList)),
        new(InterfaceIDs.IAudioSystemEffects3, MakeViewTable(
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, Guid**, uint*, nint, int>)&GetEffectsList,
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, AudioSystemEffect**, uint*, nint, int>)
            &GetControllableList,
            (nint)(delegate* unmanaged[Stdcall]<AggregatedAPOInterfaceView*, Guid, AudioSystemEffectState, int>)
            &SetEffectState)),
    ];

    /// <summary>Locates the array of interface views immediately following the native allocation header.</summary>
    private static AggregatedAPOInterfaceView* Views(AggregatedAPOIdentity* inner) =>
        (AggregatedAPOInterfaceView*)(inner + 1);

    /// <summary>
    ///     Creates an inner identity with one owned reference. Acquires each generated target before
    ///     publishing the result and releases partial allocations on failure.
    /// </summary>
    internal static int Create(nint outer, nint generatedInterface, out nint result)
    {
        result = 0;
        AggregatedAPOIdentity* inner = (AggregatedAPOIdentity*)NativeMemory.AllocZeroed(
            (nuint)(sizeof(AggregatedAPOIdentity) + Interfaces.Length * sizeof(AggregatedAPOInterfaceView)));
        try
        {
            inner->Table = InnerTable;
            inner->References = 1;
            inner->Outer = outer;

            for (int i = 0; i < Interfaces.Length; i++)
            {
                AggregatedAPOInterface descriptor = Interfaces[i];
                AggregatedAPOInterfaceView* view = Views(inner) + i;
                int hr = Marshal.QueryInterface(generatedInterface, descriptor.Id, out view->Target);

                switch (hr)
                {
                    case HResults.E_NOINTERFACE:
                        continue;
                    case < 0:
                        return hr;
                    default:
                        view->Table = (nint*)descriptor.Table;
                        view->Owner = inner;
                        break;
                }
            }

            result = (nint)inner;
            return HResults.S_OK;
        }
        finally
        {
            if (result == 0)
            {
                Destroy(inner);
            }
        }
    }

    /// <summary>Releases each acquired target interface, then frees the allocation containing the header and views.</summary>
    private static void Destroy(AggregatedAPOIdentity* inner)
    {
        for (int i = 0; i < Interfaces.Length; i++)
        {
            nint target = Views(inner)[i].Target;

            if (target != 0)
            {
                Marshal.Release(target);
            }
        }

        NativeMemory.Free(inner);
    }

    /// <summary>
    ///     Resolves the inner identity or a supported interface. A returned view counts against the
    ///     controlling unknown.
    /// </summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int InnerQuery(AggregatedAPOIdentity* inner, Guid* iid, nint* result)
    {
        if (result == null)
        {
            return HResults.E_POINTER;
        }

        *result = 0;

        if (iid == null)
        {
            return HResults.E_POINTER;
        }

        if (*iid == InterfaceIDs.IUnknown)
        {
            Interlocked.Increment(ref inner->References);
            *result = (nint)inner;
            return HResults.S_OK;
        }

        for (int i = 0; i < Interfaces.Length; i++)
        {
            if (*iid != Interfaces[i].Id || Views(inner)[i].Target == 0)
            {
                continue;
            }

            Marshal.AddRef(inner->Outer);
            *result = (nint)(Views(inner) + i);
            return HResults.S_OK;
        }

        return HResults.E_NOINTERFACE;
    }

    /// <summary>Retains the private inner object independently of references to its public views.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint InnerAddRef(AggregatedAPOIdentity* inner) => (uint)Interlocked.Increment(ref inner->References);

    /// <summary>Drops a private reference and destroys the allocation when the last reference is released.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint InnerRelease(AggregatedAPOIdentity* inner)
    {
        int remaining = Interlocked.Decrement(ref inner->References);

        if (remaining == 0)
        {
            Destroy(inner);
        }

        return (uint)remaining;
    }

    /// <summary>Queries the controlling unknown so every public interface observes the outer object's COM identity.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int OuterQuery(AggregatedAPOInterfaceView* view, Guid* iid, nint* result)
    {
        nint outer = view->Owner->Outer;
        return ((delegate* unmanaged[Stdcall]<nint, Guid*, nint*, int>)(*(nint**)outer)[0])(outer, iid, result);
    }

    /// <summary>Retains the controlling unknown on behalf of a public interface.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint OuterAddRef(AggregatedAPOInterfaceView* view) => (uint)Marshal.AddRef(view->Owner->Outer);

    /// <summary>Releases the controlling unknown on behalf of a public interface.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint OuterRelease(AggregatedAPOInterfaceView* view) => (uint)Marshal.Release(view->Owner->Outer);

    /// <summary>Forwards the reset request using the generated processing interface as the COM receiver.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int Reset(AggregatedAPOInterfaceView* view)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, int>)(*(nint**)target)[3])(target);
    }

    /// <summary>Returns the target APO's latency in 100-nanosecond units.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int GetLatency(AggregatedAPOInterfaceView* view, long* latency)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, long*, int>)(*(nint**)target)[4])(target, latency);
    }

    /// <summary>Transfers the target's caller-owned registration block through the aggregated processing interface.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int GetRegistrationProperties(AggregatedAPOInterfaceView* view,
        APORegistrationProperties** properties)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, APORegistrationProperties**, int>)(*(nint**)target)[5])(target,
            properties);
    }

    /// <summary>Passes the engine's initialization bytes to the generated processing interface.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int Initialize(AggregatedAPOInterfaceView* view, uint size, byte* data)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, uint, byte*, int>)(*(nint**)target)[6])(target, size, data);
    }

    /// <summary>Forwards input-format negotiation with the original media type pointers.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int IsInputFormatSupported(AggregatedAPOInterfaceView* view, nint opposite, nint requested,
        nint* supported)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, nint, nint, nint*, int>)(*(nint**)target)[7])(target, opposite,
            requested, supported);
    }

    /// <summary>Forwards output-format negotiation and returns the target's supported media type.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int IsOutputFormatSupported(AggregatedAPOInterfaceView* view, nint opposite, nint requested,
        nint* supported)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, nint, nint, nint*, int>)(*(nint**)target)[8])(target, opposite,
            requested, supported);
    }

    /// <summary>Reads the channel count from the underlying APO instance.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int GetInputChannelCount(AggregatedAPOInterfaceView* view, uint* channels)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, uint*, int>)(*(nint**)target)[9])(target, channels);
    }

    /// <summary>Passes the native connection arrays directly to the target's real-time processing slot.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static void APOProcess(AggregatedAPOInterfaceView* view, uint inputs, APOConnectionProperty** input,
        uint outputs,
        APOConnectionProperty** output)
    {
        nint target = view->Target;
        ((delegate* unmanaged[Stdcall]<nint, uint, APOConnectionProperty**, uint, APOConnectionProperty**, void>)
            (*(nint**)target)[3])(target, inputs, input, outputs, output);
    }

    /// <summary>Asks the real-time interface how many input frames a requested output requires.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint CalcInputFrames(AggregatedAPOInterfaceView* view, uint frames)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, uint, uint>)(*(nint**)target)[4])(target, frames);
    }

    /// <summary>Asks the real-time interface how many output frames an input block produces.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static uint CalcOutputFrames(AggregatedAPOInterfaceView* view, uint frames)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, uint, uint>)(*(nint**)target)[5])(target, frames);
    }

    /// <summary>Passes the engine's descriptors to the configuration interface before processing begins.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int LockForProcess(AggregatedAPOInterfaceView* view, uint inputs, APOConnectionDescriptor** input,
        uint outputs,
        APOConnectionDescriptor** output)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, uint, APOConnectionDescriptor**, uint, APOConnectionDescriptor**,
            int>)(*(nint**)target)[3])(target, inputs, input, outputs, output);
    }

    /// <summary>Releases processing state through the same configuration interface used for setup.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int UnlockForProcess(AggregatedAPOInterfaceView* view)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, int>)(*(nint**)target)[4])(target);
    }

    /// <summary>Passes the effect GUID array, count and notification handle through the system-effects interface.</summary>
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int GetEffectsList(AggregatedAPOInterfaceView* view, Guid** effects, uint* count, nint eventHandle)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, Guid**, uint*, nint, int>)(*(nint**)target)[3])(target, effects,
            count, eventHandle);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int GetControllableList(AggregatedAPOInterfaceView* view, AudioSystemEffect** effects, uint* count,
        nint changed)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, AudioSystemEffect**, uint*, nint, int>)(*(nint**)target)[4])(
            target, effects, count, changed);
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvStdcall)])]
    private static int SetEffectState(AggregatedAPOInterfaceView* view, Guid id, AudioSystemEffectState state)
    {
        nint target = view->Target;
        return ((delegate* unmanaged[Stdcall]<nint, Guid, AudioSystemEffectState, int>)(*(nint**)target)[5])(
            target, id, state);
    }
}