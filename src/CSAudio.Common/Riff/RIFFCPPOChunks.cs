// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo

namespace CSAudio.Common.Riff;

/// <summary>Four-character codes for the RIFF CPPO form and its chunks.</summary>
public static class RIFFCPPOChunks
{
    /// <summary>Form type <c>CPPO</c>.</summary>
    public const uint CPPO = 'C' | ('P' << 8) | ('P' << 16) | ('O' << 24);

    /// <summary>Chunk identifier <c>objr</c>.</summary>
    public const uint ObjectReference = 'o' | ('b' << 8) | ('j' << 16) | ('r' << 24);

    /// <summary>Chunk identifier <c>obji</c>.</summary>
    public const uint ObjectInstance = 'o' | ('b' << 8) | ('j' << 16) | ('i' << 24);

    /// <summary>Chunk identifier <c>clsr</c>.</summary>
    public const uint ClassReference = 'c' | ('l' << 8) | ('s' << 16) | ('r' << 24);

    /// <summary>Chunk identifier <c>clsi</c>.</summary>
    public const uint ClassInstance = 'c' | ('l' << 8) | ('s' << 16) | ('i' << 24);

    /// <summary>Chunk identifier <c>mbr </c> with a trailing space.</summary>
    public const uint Member = 'm' | ('b' << 8) | ('r' << 16) | (' ' << 24);

    /// <summary>Chunk identifier <c>char</c>.</summary>
    public const uint Char = 'c' | ('h' << 8) | ('a' << 16) | ('r' << 24);

    /// <summary>Chunk identifier <c>byte</c>.</summary>
    public const uint Byte = 'b' | ('y' << 8) | ('t' << 16) | ('e' << 24);

    /// <summary>Chunk identifier <c>int </c> with a trailing space.</summary>
    public const uint Int = 'i' | ('n' << 8) | ('t' << 16) | (' ' << 24);

    /// <summary>Chunk identifier <c>word</c>.</summary>
    public const uint Word = 'w' | ('o' << 8) | ('r' << 16) | ('d' << 24);

    /// <summary>Chunk identifier <c>long</c>.</summary>
    public const uint Long = 'l' | ('o' << 8) | ('n' << 16) | ('g' << 24);

    /// <summary>Chunk identifier <c>dwrd</c>.</summary>
    public const uint DWord = 'd' | ('w' << 8) | ('r' << 16) | ('d' << 24);

    /// <summary>Chunk identifier <c>flt </c> with a trailing space.</summary>
    public const uint Filter = 'f' | ('l' << 8) | ('t' << 16) | (' ' << 24);

    /// <summary>Chunk identifier <c>dbl </c> with a trailing space.</summary>
    public const uint Double = 'd' | ('b' << 8) | ('l' << 16) | (' ' << 24);

    /// <summary>Chunk identifier <c>str </c> with a trailing space.</summary>
    public const uint String = 's' | ('t' << 8) | ('r' << 16) | (' ' << 24);
}