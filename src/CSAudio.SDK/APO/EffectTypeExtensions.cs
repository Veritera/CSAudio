using System.Globalization;
using CSAudio.Native;
using CSAudio.SDK.APO.Activation;
using JetBrains.Annotations;

// ReSharper disable InconsistentNaming
namespace CSAudio.SDK.APO;

/// <summary>Resolves Windows endpoint property names for APO effect slots.</summary>
[PublicAPI]
public static class EffectTypeExtensions
{
    private static string ToValueName(PropertyKey key) =>
        string.Create(CultureInfo.InvariantCulture, $"{key.FormatId.ToRegistryString()},{key.Pid}");

    internal static IEnumerable<(string Single, string Chain, string Modes)> GetEndpointValueNames(EffectType effect)
    {
        return (effect & ~EffectType.All) != EffectType.None
            ? throw new ArgumentOutOfRangeException(nameof(effect))
            : Iterator(effect);

        static IEnumerable<(string Single, string Chain, string Modes)> Iterator(EffectType effect)
        {
            if (effect.HasFlag(EffectType.StreamEffect))
            {
                yield return (
                    ToValueName(AudioPropertyKeys.FXGroup.StreamEffectClassId),
                    ToValueName(AudioPropertyKeys.CompositeFXGroup.StreamEffectClassId),
                    ToValueName(AudioPropertyKeys.StreamingModeGroup.SFXProcessingModesSupportedForStreaming));
            }

            if (effect.HasFlag(EffectType.ModeEffect))
            {
                yield return (
                    ToValueName(AudioPropertyKeys.FXGroup.ModeEffectClassId),
                    ToValueName(AudioPropertyKeys.CompositeFXGroup.ModeEffectClassId),
                    ToValueName(AudioPropertyKeys.StreamingModeGroup.MFXProcessingModesSupportedForStreaming));
            }

            if (effect.HasFlag(EffectType.EndpointEffect))
            {
                yield return (
                    ToValueName(AudioPropertyKeys.FXGroup.EndpointEffectClassId),
                    ToValueName(AudioPropertyKeys.CompositeFXGroup.EndpointEffectClassId),
                    ToValueName(AudioPropertyKeys.StreamingModeGroup.EFXProcessingModesSupportedForStreaming));
            }
        }
    }

    extension(EffectType effectType)
    {
        /// <summary>
        ///     Returns the Windows <c>FxProperties</c> registry value names for single-APO CLSID assignments
        ///     corresponding to the specified <paramref name="effectType" /> flags.
        /// </summary>
        [Pure]
        public IEnumerable<string> GetClassIDPropertyKeys() =>
            GetEndpointValueNames(effectType).Select(names => names.Single);

        /// <summary>
        ///     Returns the Windows <c>FxProperties</c> registry value names for the supported audio processing modes
        ///     (<c>IAudioSystemEffects2</c>) corresponding to the specified <paramref name="effectType" /> flags.
        /// </summary>
        [Pure]
        public IEnumerable<string> GetProcessingModesPropertyKeys() =>
            GetEndpointValueNames(effectType).Select(names => names.Modes);

        /// <summary>
        ///     Returns the Windows <c>FxProperties</c> registry value names for multi-APO composite chains
        ///     (Windows 10 version 1803 and later) corresponding to the specified <paramref name="effectType" /> flags.
        /// </summary>
        [Pure]
        public IEnumerable<string> GetMultiClassIDPropertyKeys() =>
            GetEndpointValueNames(effectType).Select(names => names.Chain);
    }
}