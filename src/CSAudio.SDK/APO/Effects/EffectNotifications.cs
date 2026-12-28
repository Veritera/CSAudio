using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using JetBrains.Annotations;
using Microsoft.Win32.SafeHandles;

namespace CSAudio.SDK.APO.Effects;

/// <summary>Signals changes to effect snapshots outside the realtime processing callback.</summary>
[PublicAPI]
public static class EffectNotifications
{
    private static readonly ConditionalWeakTable<ISystemEffects, EffectNotificationSubscriptions> Subscribers = new();

    /// <summary>Call after publishing an updated effect list or state.</summary>
    public static void NotifyEffectsChanged(this ISystemEffects effects)
    {
        if (!Subscribers.TryGetValue(effects, out EffectNotificationSubscriptions? subscriptions))
        {
            return;
        }

        lock (subscriptions)
        {
            if (subscriptions.Active is { } active)
            {
                Imports.SetEvent(active);
            }

            if (subscriptions.Controllable is { } controllable)
            {
                Imports.SetEvent(controllable);
            }
        }
    }

    internal static void Register(ISystemEffects effects, nint borrowed, bool controllable)
    {
        EffectNotificationSubscriptions subscriptions = Subscribers.GetOrCreateValue(effects);
        lock (subscriptions)
        {
            SafeWaitHandle? replacement = null;
            const uint eventModifyState = 0x0002;
            if (borrowed != 0 &&
                !Imports.DuplicateHandle(-1, borrowed, -1, out replacement, eventModifyState, false, 0))
            {
                throw new Win32Exception(Marshal.GetLastPInvokeError());
            }

            ref SafeWaitHandle? current =
                ref (controllable ? ref subscriptions.Controllable : ref subscriptions.Active);
            current?.Dispose();
            current = replacement;
        }
    }
}