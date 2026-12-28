namespace CSAudio.SDK.APO.Registration;

internal readonly record struct APOEndpointBinding(Guid EndpointId, EffectType EffectType, Guid ClassId);