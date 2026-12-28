using JetBrains.Annotations;

namespace CSAudio.SDK.Interop;

/// <summary>
///     The HRESULT values that the framework returns to COM callers.
/// </summary>
/// <remarks>
///     <para>
///         The values are plain <see cref="int" /> constants on purpose. Windows itself uses a
///         single flat <c>HRESULT</c> space, but the headers it is spread over do not form a
///         consistent, disjoint set: <c>winerror.h</c>, <c>audioenginebaseapo.h</c> and the
///         per component headers all define their own ranges, partially under the same names.
///         A typed wrapper would therefore have to guess which header a given code came from,
///         which is not decidable from the value alone.
///     </para>
///     <para>
///         Each constant below therefore names its source explicitly. The comments state
///         <em>who</em> returns the code, not just what it means.
///     </para>
/// </remarks>
[PublicAPI]
public static class HResults
{
    // ---- winerror.h: generic success/failure codes returned by every COM server ----

    /// <summary>Indicates successful completion of the requested operation.</summary>
    public const int S_OK = 0;

    /// <summary>Indicates a successful negative result, including the host's request to keep its native module loaded.</summary>
    public const int S_FALSE = 1;

    /// <summary>Indicates that the requested operation has no implementation.</summary>
    public const int E_NOTIMPL = unchecked((int)0x80004001);

    /// <summary><c>E_NOINTERFACE</c> - <c>QueryInterface</c> for an interface the server does not implement.</summary>
    public const int E_NOINTERFACE = unchecked((int)0x80004002);

    /// <summary><c>E_POINTER</c> - a required out pointer or input pointer was <see langword="null" />.</summary>
    public const int E_POINTER = unchecked((int)0x80004003);

    /// <summary>Indicates that an operation was aborted before completion.</summary>
    public const int E_ABORT = unchecked((int)0x80004004);

    /// <summary><c>E_FAIL</c> - unspecified failure inside the APO implementation.</summary>
    public const int E_FAIL = unchecked((int)0x80004005);

    /// <summary><c>E_UNEXPECTED</c> - a step failed that the server expected to succeed (for example creating the COM wrapper).</summary>
    public const int E_UNEXPECTED = unchecked((int)0x8000FFFF);

    /// <summary><c>E_ACCESSDENIED</c> - registry access requires elevation.</summary>
    public const int E_ACCESSDENIED = unchecked((int)0x80070005);

    /// <summary>Indicates that memory or an object needed to complete the operation could not be allocated.</summary>
    public const int E_OUTOFMEMORY = unchecked((int)0x8007000E);

    /// <summary><c>E_INVALIDARG</c> - an argument was well formed but not acceptable (for example a truncated init block).</summary>
    public const int E_INVALIDARG = unchecked((int)0x80070057);

    /// <summary>The requested endpoint or notification registration was not found.</summary>
    public const int E_NOTFOUND = unchecked((int)0x80070490);

    /// <summary>The calling thread already uses a different COM apartment model.</summary>
    public const int RPC_E_CHANGED_MODE = unchecked((int)0x80010106);

    /// <summary>WASAPI's audio endpoint is no longer available.</summary>
    public const int AUDCLNT_E_DEVICE_INVALIDATED = unchecked((int)0x88890004);

    /// <summary>WASAPI's stream resources are no longer available.</summary>
    public const int AUDCLNT_E_RESOURCES_INVALIDATED = unchecked((int)0x88890026);

    // ---- winerror.h: COM activation codes returned by DllGetClassObject / IClassFactory ----

    /// <summary>COM error for a class that cannot be created as part of an aggregate.</summary>
    public const int CLASS_E_NOAGGREGATION = unchecked((int)0x80040110);

    /// <summary><c>CLASS_E_CLASSNOTAVAILABLE</c> - <c>DllGetClassObject</c> does not know the CLSID.</summary>
    public const int CLASS_E_CLASSNOTAVAILABLE = unchecked((int)0x80040111);

    /// <summary>Indicates that COM could not locate the requested class registration.</summary>
    public const int REGDB_E_CLASSNOTREG = unchecked((int)0x80040154);

    // ---- audioenginebaseapo.h: APO specific codes returned by the APO interfaces ----

    /// <summary><c>APOERR_ALREADY_INITIALIZED</c> - <c>IAudioProcessingObject::Initialize</c> was called twice.</summary>
    public const int APOERR_ALREADY_INITIALIZED = unchecked((int)0x887D0001);

    /// <summary>Indicates that the operation requires an initialized processing object.</summary>
    public const int APOERR_NOT_INITIALIZED = unchecked((int)0x887D0002);

    /// <summary><c>APOERR_FORMAT_NOT_SUPPORTED</c> - reported by <c>IsInputFormatSupported</c>/<c>IsOutputFormatSupported</c>.</summary>
    public const int APOERR_FORMAT_NOT_SUPPORTED = unchecked((int)0x887D0003);

    /// <summary><c>APOERR_INVALID_APO_CLSID</c> - the CLSID in the init block does not match the APO.</summary>
    public const int APOERR_INVALID_APO_CLSID = unchecked((int)0x887D0004);

    /// <summary><c>APOERR_BUFFERS_OVERLAP</c> - reported by <c>LockForProcess</c>.</summary>
    public const int APOERR_BUFFERS_OVERLAP = unchecked((int)0x887D0005);

    /// <summary><c>APOERR_ALREADY_UNLOCKED</c> - <c>UnlockForProcess</c> without a preceding lock.</summary>
    public const int APOERR_ALREADY_UNLOCKED = unchecked((int)0x887D0006);

    /// <summary><c>APOERR_NUM_CONNECTIONS_INVALID</c> - the connection count violates the registration properties.</summary>
    public const int APOERR_NUM_CONNECTIONS_INVALID = unchecked((int)0x887D0007);

    /// <summary>Indicates that the proposed output frame capacity is incompatible with the processing configuration.</summary>
    public const int APOERR_INVALID_OUTPUT_MAXFRAMECOUNT = unchecked((int)0x887D0008);

    /// <summary><c>APOERR_INVALID_CONNECTION_FORMAT</c> - a connection descriptor has no readable format or a zero frame capacity.</summary>
    public const int APOERR_INVALID_CONNECTION_FORMAT = unchecked((int)0x887D0009);

    /// <summary><c>APOERR_APO_LOCKED</c> - <c>LockForProcess</c> while the APO is already locked.</summary>
    public const int APOERR_APO_LOCKED = unchecked((int)0x887D000A);
}