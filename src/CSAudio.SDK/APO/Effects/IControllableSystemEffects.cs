using System.Runtime.InteropServices;
using CSAudio.Native;
using CSAudio.SDK.Interop;
using JetBrains.Annotations;

namespace CSAudio.SDK.APO.Effects;

/// <summary>Reports effect states and handles requests from Windows to change one.</summary>
[PublicAPI]
public interface IControllableSystemEffects : ISystemEffects, IAudioSystemEffects3
{
    /// <summary>Returns a stable snapshot of the effects and their current control states.</summary>
    [MustUseReturnValue]
    ReadOnlyMemory<ControllableEffect> GetControllableEffects();

    /// <summary>Attempts to set the enabled state of the specified effect.</summary>
    /// <returns>Whether the requested state was accepted.</returns>
    [MustUseReturnValue]
    bool TrySetEffectEnabled(Guid effectId, bool enabled);

    unsafe int IAudioSystemEffects3.GetControllableSystemEffectsList(AudioSystemEffect** effects, uint* count,
        nint changed)
    {
        if (effects == null || count == null)
        {
            return HResults.E_POINTER;
        }

        *effects = null;
        *count = 0;
        try
        {
            EffectNotifications.Register(this, changed, controllable: true);
            ReadOnlySpan<ControllableEffect> items = GetControllableEffects().Span;
            if (items.IsEmpty)
            {
                return HResults.S_OK;
            }

            AudioSystemEffect* buffer =
                (AudioSystemEffect*)Marshal.AllocCoTaskMem(checked(items.Length * sizeof(AudioSystemEffect)));
            for (int i = 0; i < items.Length; i++)
            {
                ControllableEffect item = items[i];
                buffer[i] = new AudioSystemEffect
                {
                    Id = item.Id,
                    CanSetState = item.CanSetState ? 1 : 0,
                    State = item.Enabled ? AudioSystemEffectState.On : AudioSystemEffectState.Off
                };
            }

            *effects = buffer;
            *count = (uint)items.Length;
            return HResults.S_OK;
        }
        catch (Exception ex)
        {
            return ex.HResult;
        }
    }

    int IAudioSystemEffects3.SetAudioSystemEffectState(Guid effectId, AudioSystemEffectState state)
    {
        try
        {
            if (state is not (AudioSystemEffectState.On or AudioSystemEffectState.Off))
            {
                return HResults.E_INVALIDARG;
            }

            return TrySetEffectEnabled(effectId, state == AudioSystemEffectState.On) ? HResults.S_OK : HResults.E_FAIL;
        }
        catch (Exception ex)
        {
            return ex.HResult;
        }
    }
}