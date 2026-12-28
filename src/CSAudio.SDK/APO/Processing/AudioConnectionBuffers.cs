using JetBrains.Annotations;

namespace CSAudio.SDK.APO.Processing;

/// <summary>
///     The set of input or output connections that is passed to
///     <see cref="APOBase.OnAudioProcess" /> for a single processing call.
/// </summary>
/// <remarks>
///     A span based view over stack memory owned by the caller. It is intentionally a
///     <see langword="ref struct" /> so that it cannot escape the processing call or be boxed.
/// </remarks>
[PublicAPI]
public readonly ref struct AudioConnectionBuffers(Span<AudioFrameContext> contexts)
{
    private readonly Span<AudioFrameContext> _contexts = contexts;

    /// <summary>Creates a view over a contiguous native/stack buffer of frame contexts.</summary>
    public unsafe AudioConnectionBuffers(AudioFrameContext* contexts, [NonNegativeValue] int length)
        : this(new Span<AudioFrameContext>(contexts, length))
    {
    }

    /// <summary>Number of connections available during the current callback.</summary>
    public int Length => _contexts.Length;

    /// <summary>Access to a single connection; writable so that outputs can be updated.</summary>
    public ref AudioFrameContext this[[NonNegativeValue] int index] => ref _contexts[index];

    /// <summary>Returns an enumerator that iterates through the connections by reference.</summary>
    public Span<AudioFrameContext>.Enumerator GetEnumerator() => _contexts.GetEnumerator();
}