// ReSharper disable InconsistentNaming

using CSAudio.SDK.Diagnostics;

namespace CSAudio.SDK.Interop;

internal readonly ref struct AudioCOMApartment
{
    private readonly bool _uninitialize;

    public AudioCOMApartment()
    {
        int hr = Imports.CoInitializeEx(0, 0);

        if (hr == HResults.RPC_E_CHANGED_MODE)
        {
            return;
        }

        Check(hr, "CoInitializeEx");
        _uninitialize = true;
    }

    public void Dispose()
    {
        if (_uninitialize)
        {
            Imports.CoUninitialize();
        }
    }

    internal static void Check(int hr, string operation)
    {
        if (hr < 0)
        {
            throw new WasapiException(hr, operation);
        }
    }
}