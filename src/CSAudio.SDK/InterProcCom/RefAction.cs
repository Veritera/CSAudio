using JetBrains.Annotations;

namespace CSAudio.SDK.InterProcCom;

/// <summary>Performs an operation on a value passed by reference.</summary>
/// <typeparam name="T">The type of the referenced value.</typeparam>
[PublicAPI]
public delegate void RefAction<T>(ref T target);