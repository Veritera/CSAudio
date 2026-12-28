using Microsoft.Win32.SafeHandles;

namespace CSAudio.SDK.APO.Effects;

internal sealed class EffectNotificationSubscriptions
{
    public SafeWaitHandle? Active;
    public SafeWaitHandle? Controllable;
}