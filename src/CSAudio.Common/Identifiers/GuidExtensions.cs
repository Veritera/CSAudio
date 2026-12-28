using System.Buffers.Binary;
using System.Runtime.CompilerServices;

// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo
namespace CSAudio.Common.Identifiers;

/// <summary>
/// Helper methods for MMREG MID/PID GUIDs.
/// </summary>
public static class GuidExtensions
{
    private const uint MidBaseGuidData = 0xd5a47fa7u;
    private const uint PidBaseGuidData = 0xe36dc2acu;
    private const short MidData2 = 0x6d98;
    private const short PidData2 = 0x6d9a;
    private const short ExpectedData3 = 0x11d1;
    private static ReadOnlySpan<byte> ExpectedTail => [0xa2, 0x1a, 0x00, 0xa0, 0xc9, 0x22, 0x31, 0x96];

    extension(in Guid guid)
    {
        /// <summary>Creates a GUID using the MMREG manufacturer ID layout.</summary>
        public static Guid CreateMid(ushort id) => new(
            MidBaseGuidData + id,
            (ushort)MidData2,
            (ushort)ExpectedData3,
            0xa2, 0x1a, 0x00, 0xa0, 0xc9, 0x22, 0x31, 0x96);

        /// <summary>Creates a GUID using the MMREG product ID layout.</summary>
        public static Guid CreatePid(ushort id) => new(
            PidBaseGuidData + id,
            (ushort)PidData2,
            (ushort)ExpectedData3,
            0xa2, 0x1a, 0x00, 0xa0, 0xc9, 0x22, 0x31, 0x96);

        /// <summary>Extracts a manufacturer ID without validating the GUID.</summary>
        /// <remarks>Use <c>TryExtractMid</c> to validate the GUID before extracting its ID.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort ExtractMid() => ExtractId(in guid, MidBaseGuidData);

        /// <summary>Extracts a product ID without validating the GUID.</summary>
        /// <remarks>Use <c>TryExtractPid</c> to validate the GUID before extracting its ID.</remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ushort ExtractPid() => ExtractId(in guid, PidBaseGuidData);

        /// <summary>Checks the MMREG manufacturer GUID layout and excludes the reserved ID 0xFFFF.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsCompatibleMid() => IsCompatibleId(in guid, MidBaseGuidData, MidData2);

        /// <summary>Checks the MMREG product GUID layout and excludes the reserved ID 0xFFFF.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsCompatiblePid() => IsCompatibleId(in guid, PidBaseGuidData, PidData2);

        /// <summary>Validates an MMREG manufacturer GUID and extracts its ID.</summary>
        /// <param name="id">The extracted ID on success, or zero on failure.</param>
        /// <returns>Whether the GUID encodes a compatible MMREG manufacturer ID.</returns>
        public bool TryExtractMid(out ushort id)
        {
            if (guid.IsCompatibleMid())
            {
                id = guid.ExtractMid();
                return true;
            }

            id = 0;
            return false;
        }

        /// <summary>Validates an MMREG product GUID and extracts its ID.</summary>
        /// <param name="id">The extracted ID on success, or zero on failure.</param>
        /// <returns>Whether the GUID encodes a compatible MMREG product ID.</returns>
        public bool TryExtractPid(out ushort id)
        {
            if (guid.IsCompatiblePid())
            {
                id = guid.ExtractPid();
                return true;
            }

            id = 0;
            return false;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ushort ExtractId(in Guid guid, uint baseData)
    {
        Span<byte> bytes = stackalloc byte[16];
        guid.TryWriteBytes(bytes, bigEndian: false, out _);
        return (ushort)(BinaryPrimitives.ReadUInt32LittleEndian(bytes) - baseData);
    }

    private static bool IsCompatibleId(in Guid guid, uint baseData, short expectedData)
    {
        Span<byte> bytes = stackalloc byte[16];
        guid.TryWriteBytes(bytes, bigEndian: false, out _);

        return bytes[8..].SequenceEqual(ExpectedTail)
               && BinaryPrimitives.ReadInt16LittleEndian(bytes[4..6]) == expectedData
               && BinaryPrimitives.ReadInt16LittleEndian(bytes[6..8]) == ExpectedData3
               // The native compatibility macros exclude MM_UNMAPPED (0xFFFF).
               && BinaryPrimitives.ReadUInt32LittleEndian(bytes[..4]) - baseData < 0xFFFFu;
    }
}