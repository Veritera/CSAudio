namespace CSAudio.SDK.Interop;

/// <summary>Copies managed text into fixed-size UTF-16 fields in native APO registration descriptors.</summary>
internal static class StringWriter
{
    /// <summary>
    ///     Writes up to 255 UTF-16 code units and a trailing zero into a 256-element destination. Empty input
    ///     leaves the destination untouched.
    /// </summary>
    internal static unsafe void Write(ushort* buffer, string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        const int maxLen = 255;
        int len = Math.Min(text.Length, maxLen);
        for (int i = 0; i < len; i++)
        {
            buffer[i] = text[i];
        }
        buffer[len] = 0;
    }
}