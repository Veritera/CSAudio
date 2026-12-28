using System.Runtime.InteropServices;

namespace CSAudio.Native;

/// <summary>
/// Mapped from the native PROPERTYKEY structure (propkeydef.h).
/// Specifies the GUID category and a property identifier for Windows properties.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="PropertyKey"/> struct.
/// </remarks>
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public readonly struct PropertyKey(Guid formatId, uint pid) : IEquatable<PropertyKey>
{
    /// <summary>
    /// A unique GUID identifier for the property category (Format ID).
    /// </summary>
    public readonly Guid FormatId = formatId;

    /// <summary>
    /// A property identifier (PID) within the category.
    /// </summary>
    public readonly uint Pid = pid;

    public bool Equals(PropertyKey other)
    {
        return Pid == other.Pid && FormatId == other.FormatId;
    }

    public override bool Equals(object? obj)
    {
        return obj is PropertyKey other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(FormatId, Pid);
    }

    public static bool operator ==(PropertyKey left, PropertyKey right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(PropertyKey left, PropertyKey right)
    {
        return !left.Equals(right);
    }
}