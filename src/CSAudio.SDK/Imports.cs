using System.Runtime.InteropServices;
using CSAudio.Native;
using Microsoft.Win32.SafeHandles;

namespace CSAudio.SDK;

/// <summary>Windows interop entry points used by the SDK.</summary>
internal static partial class Imports
{
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [LibraryImport("ole32.dll")]
    internal static partial int CoInitializeEx(nint reserved, uint flags);

    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [LibraryImport("ole32.dll")]
    internal static partial void CoUninitialize();

    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [LibraryImport("ole32.dll")]
    internal static partial int CoIncrementMTAUsage(out nint cookie);

    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [LibraryImport("ole32.dll")]
    internal static partial int CoDecrementMTAUsage(nint cookie);

    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [LibraryImport("ole32.dll")]
    internal static unsafe partial int CoCreateInstance(in Guid classId, nint outer, uint context, in Guid interfaceId, out void* instance);

    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [LibraryImport("ole32.dll")]
    internal static unsafe partial int PropVariantClear(PropertyVariant* value);

    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    [LibraryImport("kernel32.dll", SetLastError = true)]
    internal static unsafe partial uint WaitForMultipleObjects(uint count, nint* handles, int waitAll, uint milliseconds);

    [LibraryImport(libraryName: "kernel32.dll", EntryPoint = "OutputDebugStringW")]
    internal static unsafe partial void OutputDebugStringW(char* lpOutputString);

    [LibraryImport(libraryName: "kernel32.dll", EntryPoint = "GetModuleHandleExW", SetLastError = true)]
    [return: MarshalAs(unmanagedType: UnmanagedType.Bool)]
    internal static partial bool GetModuleHandleEx(uint dwFlags, nint lpModuleName, out nint phModule);

    [LibraryImport(libraryName: "kernel32.dll", EntryPoint = "GetModuleFileNameW", SetLastError = true)]
    internal static partial uint GetModuleFileName(nint hModule, ref char lpFilename, uint nSize);

    [LibraryImport(libraryName: "kernel32.dll", EntryPoint = "CreateFileMappingW", SetLastError = true,
        StringMarshalling = StringMarshalling.Utf16)]
    internal static unsafe partial nint CreateFileMapping(nint hFile, void* lpFileMappingAttributes, uint flProtect,
        uint dwMaximumSizeHigh, uint dwMaximumSizeLow, string? lpName);

    [LibraryImport(libraryName: "kernel32.dll", EntryPoint = "OpenFileMappingW", SetLastError = true,
        StringMarshalling = StringMarshalling.Utf16)]
    internal static partial nint OpenFileMapping(uint desiredAccess, int inheritHandle, string name);

    [LibraryImport(libraryName: "kernel32.dll", EntryPoint = "MapViewOfFile", SetLastError = true)]
    internal static partial nint MapViewOfFile(nint hFileMappingObject, uint dwDesiredAccess, uint dwFileOffsetHigh,
        uint dwFileOffsetLow, nuint dwNumberOfBytesToMap);

    [LibraryImport(libraryName: "kernel32.dll", EntryPoint = "UnmapViewOfFile", SetLastError = true)]
    [return: MarshalAs(unmanagedType: UnmanagedType.Bool)]
    internal static partial bool UnmapViewOfFile(nint lpBaseAddress);

    [LibraryImport(libraryName: "kernel32.dll", EntryPoint = "CloseHandle", SetLastError = true)]
    [return: MarshalAs(unmanagedType: UnmanagedType.Bool)]
    internal static partial bool CloseHandle(nint hObject);

    [LibraryImport(libraryName: "advapi32.dll", EntryPoint = "ConvertStringSecurityDescriptorToSecurityDescriptorW",
        SetLastError = true, StringMarshalling = StringMarshalling.Utf16)]
    [return: MarshalAs(unmanagedType: UnmanagedType.Bool)]
    internal static partial bool ConvertStringSecurityDescriptorToSecurityDescriptor(string stringSecurityDescriptor,
        uint stringSdRevision, out nint securityDescriptor, out uint securityDescriptorSize);

    [LibraryImport(libraryName: "kernel32.dll", EntryPoint = "LocalFree", SetLastError = true)]
    internal static partial nint LocalFree(nint hMem);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool DuplicateHandle(nint sourceProcess, nint sourceHandle, nint targetProcess,
        out SafeWaitHandle targetHandle, uint access, [MarshalAs(UnmanagedType.Bool)] bool inherit, uint options);

    [LibraryImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool SetEvent(SafeWaitHandle handle);
}