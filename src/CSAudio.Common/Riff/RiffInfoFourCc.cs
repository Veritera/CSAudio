// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo

namespace CSAudio.Common.Riff;

/// <summary>
/// RIFF INFO chunk FOURCC constants.
/// </summary>
public static class RiffInfoFourCc
{
    /// <summary>Archival location metadata.</summary>
    public const uint Iarl = 'I' | ('A' << 8) | ('R' << 16) | ('L' << 24);

    /// <summary>Artist metadata.</summary>
    public const uint Iart = 'I' | ('A' << 8) | ('R' << 16) | ('T' << 24);

    /// <summary>Commissioned by metadata.</summary>
    public const uint Icms = 'I' | ('C' << 8) | ('M' << 16) | ('S' << 24);

    /// <summary>Comments metadata.</summary>
    public const uint Icmt = 'I' | ('C' << 8) | ('M' << 16) | ('T' << 24);

    /// <summary>Copyright metadata.</summary>
    public const uint Icop = 'I' | ('C' << 8) | ('O' << 16) | ('P' << 24);

    /// <summary>Creation date metadata.</summary>
    public const uint Icrd = 'I' | ('C' << 8) | ('R' << 16) | ('D' << 24);

    /// <summary>Cropped image metadata.</summary>
    public const uint Icrp = 'I' | ('C' << 8) | ('R' << 16) | ('P' << 24);

    /// <summary>Image dimensions metadata.</summary>
    public const uint Idim = 'I' | ('D' << 8) | ('I' << 16) | ('M' << 24);

    /// <summary>Dots per inch metadata.</summary>
    public const uint Idpi = 'I' | ('D' << 8) | ('P' << 16) | ('I' << 24);

    /// <summary>Engineer metadata.</summary>
    public const uint Ieng = 'I' | ('E' << 8) | ('N' << 16) | ('G' << 24);

    /// <summary>Genre metadata.</summary>
    public const uint Ignr = 'I' | ('G' << 8) | ('N' << 16) | ('R' << 24);

    /// <summary>Keywords metadata.</summary>
    public const uint Ikey = 'I' | ('K' << 8) | ('E' << 16) | ('Y' << 24);

    /// <summary>Lightness metadata.</summary>
    public const uint Ilgt = 'I' | ('L' << 8) | ('G' << 16) | ('T' << 24);

    /// <summary>Original medium metadata.</summary>
    public const uint Imed = 'I' | ('M' << 8) | ('E' << 16) | ('D' << 24);

    /// <summary>Name or title metadata.</summary>
    public const uint Inam = 'I' | ('N' << 8) | ('A' << 16) | ('M' << 24);

    /// <summary>Palette setting metadata.</summary>
    public const uint Iplt = 'I' | ('P' << 8) | ('L' << 16) | ('T' << 24);

    /// <summary>Product metadata.</summary>
    public const uint Iprd = 'I' | ('P' << 8) | ('R' << 16) | ('D' << 24);

    /// <summary>Subject metadata.</summary>
    public const uint Isbj = 'I' | ('S' << 8) | ('B' << 16) | ('J' << 24);

    /// <summary>Software metadata.</summary>
    public const uint Isft = 'I' | ('S' << 8) | ('F' << 16) | ('T' << 24);

    /// <summary>Sharpness metadata.</summary>
    public const uint Ishp = 'I' | ('S' << 8) | ('H' << 16) | ('P' << 24);

    /// <summary>Source metadata.</summary>
    public const uint Isrc = 'I' | ('S' << 8) | ('R' << 16) | ('C' << 24);

    /// <summary>Source form metadata.</summary>
    public const uint Isrf = 'I' | ('S' << 8) | ('R' << 16) | ('F' << 24);

    /// <summary>Technician metadata.</summary>
    public const uint Itch = 'I' | ('T' << 8) | ('C' << 16) | ('H' << 24);

    /// <summary>SMPTE time code metadata.</summary>
    public const uint Ismp = 'I' | ('S' << 8) | ('M' << 16) | ('P' << 24);

    /// <summary>Digitization date metadata.</summary>
    public const uint Idit = 'I' | ('D' << 8) | ('I' << 16) | ('T' << 24);

    /// <summary>Track number metadata.</summary>
    public const uint Itrk = 'I' | ('T' << 8) | ('R' << 16) | ('K' << 24);

    /// <summary>Table of contents metadata.</summary>
    public const uint Itoc = 'I' | ('T' << 8) | ('O' << 16) | ('C' << 24);
}