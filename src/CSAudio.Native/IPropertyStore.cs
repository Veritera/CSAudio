using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace CSAudio.Native;

[GeneratedComInterface]
[Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99")]
public unsafe partial interface IPropertyStore
{
    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetCount(uint* propertyCount);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetAt(uint propertyIndex, PropertyKey* key);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int GetValue(PropertyKey* key, PropertyVariant* value);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int SetValue(PropertyKey* key, PropertyVariant* value);

    [PreserveSig]
    [return: MarshalAs(UnmanagedType.Error)]
    int Commit();
}