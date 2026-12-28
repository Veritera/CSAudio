using JetBrains.Annotations;

namespace CSAudio.SDK.Diagnostics;

/// <summary>Writes optional SDK diagnostics to the Windows debugger.</summary>
/// <remarks>Call only outside real-time audio callbacks.</remarks>
[PublicAPI]
public static class Logger
{
    private static volatile bool _enabled =
        Environment.GetEnvironmentVariable("CSAUDIO_DIAGNOSTICS") == "1";

    /// <summary>Controls debugger output for this SDK instance in the current process.</summary>
    public static bool Enabled
    {
        get => _enabled;
        set => _enabled = value;
    }

    /// <summary>Writes a component-prefixed message to the Windows debugger when diagnostics are enabled.</summary>
    public static unsafe void Log([LocalizationRequired(false)] ReadOnlySpan<char> prefix,
        [LocalizationRequired(false)] string message)
    {
        if (!Enabled || string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        try
        {
            string line = $"[CSAudio:{prefix}] {message}\n";
            fixed (char* buffer = line)
            {
                Imports.OutputDebugStringW(buffer);
            }
        }
        catch
        {
            // Diagnostic output must not interrupt the caller.
        }
    }
}