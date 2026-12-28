using System.Runtime.InteropServices;
using CSAudio.Native;
using CSAudio.SDK.Interop;
using JetBrains.Annotations;

namespace CSAudio.SDK.APO.Effects;

/// <summary>Reports active effect identifiers to Windows. Return a stable snapshot for each call.</summary>
[PublicAPI]
public interface ISystemEffects : IAudioSystemEffects2
{
    /// <summary>Returns a stable snapshot of the currently active effect identifiers.</summary>
    [MustUseReturnValue]
    ReadOnlyMemory<Guid> GetEffectIds();

    unsafe int IAudioSystemEffects2.GetEffectsList(out Guid* effects, out uint count, nint changed)
    {
        effects = null;
        count = 0;
        try
        {
            EffectNotifications.Register(this, changed, controllable: false);
            ReadOnlySpan<Guid> ids = GetEffectIds().Span;

            if (ids.IsEmpty)
            {
                return HResults.S_OK;
            }

            Guid* buffer = (Guid*)Marshal.AllocCoTaskMem(checked(ids.Length * sizeof(Guid)));
            ids.CopyTo(new Span<Guid>(buffer, ids.Length));
            effects = buffer;
            count = (uint)ids.Length;
            return HResults.S_OK;
        }
        catch (Exception ex)
        {
            return ex.HResult;
        }
    }
}