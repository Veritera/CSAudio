using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;

namespace CSAudio.Native;

[ExtendedLayout(ExtendedLayoutKind.CStruct)]
public unsafe struct PropertyVariant
{
    public ushort VariantType;
    public ushort Reserved1;
    public ushort Reserved2;
    public ushort Reserved3;
    public PropertyVariantData Data;

    /// <summary>Reads the native <c>VT_DECIMAL</c> value when the type, scale and sign are valid.</summary>
    public readonly bool TryGetDecimal(out decimal value)
    {
        const ushort DecimalVariant = (ushort)VarEnum.VT_DECIMAL;
        value = default;
        if (VariantType != DecimalVariant)
        {
            return false;
        }

        // DECIMAL starts at offset zero. The type tag overlays its reserved word.
        int scale = Reserved1 & 0xFF;
        int sign = Reserved1 >> 8;
        if (scale > 28 || sign is not (0 or 0x80))
        {
            return false;
        }

        ulong low64 = Data.ULongValue;
        int high32 = Reserved2 | (Reserved3 << 16);
        value = new decimal(unchecked((int)low64), unchecked((int)(low64 >> 32)), high32, sign != 0, (byte)scale);
        return true;
    }

    [ExtendedLayout(ExtendedLayoutKind.CUnion)]
    public unsafe struct PropertyVariantData
    {
        public sbyte CharValue;
        public byte ByteValue;
        public short ShortValue;
        public ushort UShortValue;
        public int IntValue;
        public uint UIntValue;
        public long LongValue;
        public ulong ULongValue;
        public float FloatValue;
        public double DoubleValue;
        public short VariantBool;
        public int SCode;
        public long CurrencyValue;
        public double DateValue;
        public void* PointerValue;
        public IntPtr IntPtrValue;
        public PropertyVariant* NestedVariantPointer;
        public Blob BlobValue;
        public FILETIME FileTimeValue;
        public ClipboardData* ClipboardDataValue;
        public BinaryStringBlob BinaryStringBlobValue;
        public VersionedStream* VersionedStreamPointer;
        public PropertyVector VectorValue;
    }
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct VersionedStream
{
    public Guid VersionGuid;
    public void* StreamPointer;
}

[StructLayout(LayoutKind.Sequential)]
public unsafe struct PropertyVector
{
    public uint ElementCount;
    public void* ElementPointer;
}