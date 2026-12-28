using System.Runtime.InteropServices;

namespace CSAudio.SDK.Diagnostics;

internal sealed class WasapiException : COMException
{
    internal WasapiException(int hr, string operation) : base($"{operation} failed (0x{hr:X8}).", hr) =>
        Logger.Log("WASAPI", Message);
}