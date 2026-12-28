// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo

namespace CSAudio.Common.AudioFormats;

/// <summary>
/// Wave format tag constants (WAVE_FORMAT_*).
/// </summary>
public static class WaveFormatTags
{
    /// <summary>Unknown waveform audio format.</summary>
    public const ushort Unknown = 0x0000;

    /// <summary>Integer pulse-code modulation.</summary>
    public const ushort Pcm = 0x0001;

    /// <summary>Waveform format tag for ADPCM.</summary>
    public const ushort Adpcm = 0x0002;

    /// <summary>IEEE floating-point pulse-code modulation.</summary>
    public const ushort IeeeFloat = 0x0003;

    /// <summary>Waveform format tag for Vselp.</summary>
    public const ushort Vselp = 0x0004;

    /// <summary>Waveform format tag for Ibm Cvsd.</summary>
    public const ushort IbmCvsd = 0x0005;

    /// <summary>Waveform format tag for A Law.</summary>
    public const ushort ALaw = 0x0006;

    /// <summary>Waveform format tag for Mu Law.</summary>
    public const ushort MuLaw = 0x0007;

    /// <summary>Waveform format tag for Dts.</summary>
    public const ushort Dts = 0x0008;

    /// <summary>Waveform format tag for Drm.</summary>
    public const ushort Drm = 0x0009;

    /// <summary>Waveform format tag for Wma Voice9.</summary>
    public const ushort WmaVoice9 = 0x000A;

    /// <summary>Waveform format tag for Wma Voice10.</summary>
    public const ushort WmaVoice10 = 0x000B;

    /// <summary>Waveform format tag for Oki ADPCM.</summary>
    public const ushort OkiAdpcm = 0x0010;

    /// <summary>Waveform format tag for Dvi ADPCM.</summary>
    public const ushort DviAdpcm = 0x0011;

    /// <summary>IMA ADPCM alias for <see cref="DviAdpcm"/>.</summary>
    public const ushort ImaAdpcm = DviAdpcm;

    /// <summary>Waveform format tag for Media Space ADPCM.</summary>
    public const ushort MediaSpaceAdpcm = 0x0012;

    /// <summary>Waveform format tag for Sierra ADPCM.</summary>
    public const ushort SierraAdpcm = 0x0013;

    /// <summary>Waveform format tag for G723Adpcm.</summary>
    public const ushort G723Adpcm = 0x0014;

    /// <summary>Waveform format tag for Digistd.</summary>
    public const ushort Digistd = 0x0015;

    /// <summary>Waveform format tag for Digifix.</summary>
    public const ushort Digifix = 0x0016;

    /// <summary>Waveform format tag for Dialogic Oki ADPCM.</summary>
    public const ushort DialogicOkiAdpcm = 0x0017;

    /// <summary>Waveform format tag for Media Vision ADPCM.</summary>
    public const ushort MediaVisionAdpcm = 0x0018;

    /// <summary>Waveform format tag for Cu Codec.</summary>
    public const ushort CuCodec = 0x0019;

    /// <summary>Waveform format tag for Hp Dyn Voice.</summary>
    public const ushort HpDynVoice = 0x001A;

    /// <summary>Waveform format tag for Yamaha ADPCM.</summary>
    public const ushort YamahaAdpcm = 0x0020;

    /// <summary>Waveform format tag for Sonarc.</summary>
    public const ushort Sonarc = 0x0021;

    /// <summary>Waveform format tag for Dsp Group True Speech.</summary>
    public const ushort DspGroupTrueSpeech = 0x0022;

    /// <summary>Waveform format tag for Echo Sc1.</summary>
    public const ushort EchoSc1 = 0x0023;

    /// <summary>Waveform format tag for Audiofile Af36.</summary>
    public const ushort AudiofileAf36 = 0x0024;

    /// <summary>Waveform format tag for Aptx.</summary>
    public const ushort Aptx = 0x0025;

    /// <summary>Waveform format tag for Audiofile Af10.</summary>
    public const ushort AudiofileAf10 = 0x0026;

    /// <summary>Waveform format tag for Prosody1612.</summary>
    public const ushort Prosody1612 = 0x0027;

    /// <summary>Waveform format tag for Lrc.</summary>
    public const ushort Lrc = 0x0028;

    /// <summary>Waveform format tag for Dolby Ac2.</summary>
    public const ushort DolbyAc2 = 0x0030;

    /// <summary>Waveform format tag for Gsm610.</summary>
    public const ushort Gsm610 = 0x0031;

    /// <summary>Waveform format tag for Msn Audio.</summary>
    public const ushort MsnAudio = 0x0032;

    /// <summary>Waveform format tag for Antex ADPCM E.</summary>
    public const ushort AntexAdpcmE = 0x0033;

    /// <summary>Waveform format tag for Control Res Vqlpc.</summary>
    public const ushort ControlResVqlpc = 0x0034;

    /// <summary>Waveform format tag for Digi Real.</summary>
    public const ushort DigiReal = 0x0035;

    /// <summary>Waveform format tag for Digi ADPCM.</summary>
    public const ushort DigiAdpcm = 0x0036;

    /// <summary>Waveform format tag for Control Res Cr10.</summary>
    public const ushort ControlResCr10 = 0x0037;

    /// <summary>Waveform format tag for Nms Vbx ADPCM.</summary>
    public const ushort NmsVbxAdpcm = 0x0038;

    /// <summary>Waveform format tag for Cs Ima ADPCM.</summary>
    public const ushort CsImaAdpcm = 0x0039;

    /// <summary>Waveform format tag for Echo Sc3.</summary>
    public const ushort EchoSc3 = 0x003A;

    /// <summary>Waveform format tag for Rockwell ADPCM.</summary>
    public const ushort RockwellAdpcm = 0x003B;

    /// <summary>Waveform format tag for Rockwell Digitalk.</summary>
    public const ushort RockwellDigitalk = 0x003C;

    /// <summary>Waveform format tag for Xebec.</summary>
    public const ushort Xebec = 0x003D;

    /// <summary>Waveform format tag for G721Adpcm.</summary>
    public const ushort G721Adpcm = 0x0040;

    /// <summary>Waveform format tag for G728Celp.</summary>
    public const ushort G728Celp = 0x0041;

    /// <summary>Waveform format tag for Msg723.</summary>
    public const ushort Msg723 = 0x0042;

    /// <summary>Waveform format tag for Intel G723.1.</summary>
    public const ushort IntelG723_1 = 0x0043;

    /// <summary>Waveform format tag for Intel G729.</summary>
    public const ushort IntelG729 = 0x0044;

    /// <summary>Waveform format tag for Sharp G726.</summary>
    public const ushort SharpG726 = 0x0045;

    /// <summary>Waveform format tag for Mpeg.</summary>
    public const ushort Mpeg = 0x0050;

    /// <summary>Waveform format tag for Rt24.</summary>
    public const ushort Rt24 = 0x0052;

    /// <summary>Waveform format tag for Pac.</summary>
    public const ushort Pac = 0x0053;

    /// <summary>Waveform format tag for Mpeg Layer3.</summary>
    public const ushort MpegLayer3 = 0x0055;

    /// <summary>Waveform format tag for Lucent G723.</summary>
    public const ushort LucentG723 = 0x0059;

    /// <summary>Waveform format tag for Cirrus.</summary>
    public const ushort Cirrus = 0x0060;

    /// <summary>Waveform format tag for Espcm.</summary>
    public const ushort Espcm = 0x0061;

    /// <summary>Waveform format tag for Voxware.</summary>
    public const ushort Voxware = 0x0062;

    /// <summary>Waveform format tag for Canopus Atrac.</summary>
    public const ushort CanopusAtrac = 0x0063;

    /// <summary>Waveform format tag for G726Adpcm.</summary>
    public const ushort G726Adpcm = 0x0064;

    /// <summary>Waveform format tag for G722Adpcm.</summary>
    public const ushort G722Adpcm = 0x0065;

    /// <summary>Waveform format tag for Dsat.</summary>
    public const ushort Dsat = 0x0066;

    /// <summary>Waveform format tag for Dsat Display.</summary>
    public const ushort DsatDisplay = 0x0067;

    /// <summary>Waveform format tag for Voxware Byte Aligned.</summary>
    public const ushort VoxwareByteAligned = 0x0069;

    /// <summary>Waveform format tag for Voxware Ac8.</summary>
    public const ushort VoxwareAc8 = 0x0070;

    /// <summary>Waveform format tag for Voxware Ac10.</summary>
    public const ushort VoxwareAc10 = 0x0071;

    /// <summary>Waveform format tag for Voxware Ac16.</summary>
    public const ushort VoxwareAc16 = 0x0072;

    /// <summary>Waveform format tag for Voxware Ac20.</summary>
    public const ushort VoxwareAc20 = 0x0073;

    /// <summary>Waveform format tag for Voxware Rt24.</summary>
    public const ushort VoxwareRt24 = 0x0074;

    /// <summary>Waveform format tag for Voxware Rt29.</summary>
    public const ushort VoxwareRt29 = 0x0075;

    /// <summary>Waveform format tag for Voxware Rt29Hw.</summary>
    public const ushort VoxwareRt29Hw = 0x0076;

    /// <summary>Waveform format tag for Voxware Vr12.</summary>
    public const ushort VoxwareVr12 = 0x0077;

    /// <summary>Waveform format tag for Voxware Vr18.</summary>
    public const ushort VoxwareVr18 = 0x0078;

    /// <summary>Waveform format tag for Voxware Tq40.</summary>
    public const ushort VoxwareTq40 = 0x0079;

    /// <summary>Waveform format tag for Voxware Sc3.</summary>
    public const ushort VoxwareSc3 = 0x007A;

    /// <summary>Waveform format tag for Voxware Sc3.1.</summary>
    public const ushort VoxwareSc3_1 = 0x007B;

    /// <summary>Waveform format tag for Softsound.</summary>
    public const ushort Softsound = 0x0080;

    /// <summary>Waveform format tag for Voxware Tq60.</summary>
    public const ushort VoxwareTq60 = 0x0081;

    /// <summary>Waveform format tag for Msrt24.</summary>
    public const ushort Msrt24 = 0x0082;

    /// <summary>Waveform format tag for G729A.</summary>
    public const ushort G729A = 0x0083;

    /// <summary>Waveform format tag for Mvi Mvi2.</summary>
    public const ushort MviMvi2 = 0x0084;

    /// <summary>Waveform format tag for Df G726.</summary>
    public const ushort DfG726 = 0x0085;

    /// <summary>Waveform format tag for Df Gsm610.</summary>
    public const ushort DfGsm610 = 0x0086;

    /// <summary>Waveform format tag for Isi Audio.</summary>
    public const ushort IsiAudio = 0x0088;

    /// <summary>Waveform format tag for Onlive.</summary>
    public const ushort Onlive = 0x0089;

    /// <summary>Waveform format tag for Multitude Ft Sx20.</summary>
    public const ushort MultitudeFtSx20 = 0x008A;

    /// <summary>Waveform format tag for Infocom Its G721Adpcm.</summary>
    public const ushort InfocomItsG721Adpcm = 0x008B;

    /// <summary>Waveform format tag for Convedia G729.</summary>
    public const ushort ConvediaG729 = 0x008C;

    /// <summary>Waveform format tag for Congruency.</summary>
    public const ushort Congruency = 0x008D;

    /// <summary>Waveform format tag for Sbc24.</summary>
    public const ushort Sbc24 = 0x0091;

    /// <summary>Waveform format tag for Dolby Ac3Spdif.</summary>
    public const ushort DolbyAc3Spdif = 0x0092;

    /// <summary>Waveform format tag for Mediasonic G723.</summary>
    public const ushort MediasonicG723 = 0x0093;

    /// <summary>Waveform format tag for Prosody8kbps.</summary>
    public const ushort Prosody8kbps = 0x0094;

    /// <summary>Waveform format tag for Zyxel ADPCM.</summary>
    public const ushort ZyxelAdpcm = 0x0097;

    /// <summary>Waveform format tag for Philips Lpcbb.</summary>
    public const ushort PhilipsLpcbb = 0x0098;

    /// <summary>Waveform format tag for Packed.</summary>
    public const ushort Packed = 0x0099;

    /// <summary>Waveform format tag for Malden Phonytalk.</summary>
    public const ushort MaldenPhonytalk = 0x00A0;

    /// <summary>Waveform format tag for Racal Recorder Gsm.</summary>
    public const ushort RacalRecorderGsm = 0x00A1;

    /// <summary>Waveform format tag for Racal Recorder G720A.</summary>
    public const ushort RacalRecorderG720A = 0x00A2;

    /// <summary>Waveform format tag for Racal Recorder G723.1.</summary>
    public const ushort RacalRecorderG723_1 = 0x00A3;

    /// <summary>Waveform format tag for Racal Recorder Tetra Acelp.</summary>
    public const ushort RacalRecorderTetraAcelp = 0x00A4;

    /// <summary>Waveform format tag for Nec Aac.</summary>
    public const ushort NecAac = 0x00B0;

    /// <summary>Waveform format tag for Raw Aac1.</summary>
    public const ushort RawAac1 = 0x00FF;

    /// <summary>Waveform format tag for Rhetorex ADPCM.</summary>
    public const ushort RhetorexAdpcm = 0x0100;

    /// <summary>Waveform format tag for Irat.</summary>
    public const ushort Irat = 0x0101;

    /// <summary>Waveform format tag for Vivo G723.</summary>
    public const ushort VivoG723 = 0x0111;

    /// <summary>Waveform format tag for Vivo Siren.</summary>
    public const ushort VivoSiren = 0x0112;

    /// <summary>Waveform format tag for Philips Celp.</summary>
    public const ushort PhilipsCelp = 0x0120;

    /// <summary>Waveform format tag for Philips Grundig.</summary>
    public const ushort PhilipsGrundig = 0x0121;

    /// <summary>Waveform format tag for Digital G723.</summary>
    public const ushort DigitalG723 = 0x0123;

    /// <summary>Waveform format tag for Sanyo Ld ADPCM.</summary>
    public const ushort SanyoLdAdpcm = 0x0125;

    /// <summary>Waveform format tag for Siprolab Acelp Net.</summary>
    public const ushort SiprolabAcelpNet = 0x0130;

    /// <summary>Waveform format tag for Siprolab Acelp4800.</summary>
    public const ushort SiprolabAcelp4800 = 0x0131;

    /// <summary>Waveform format tag for Siprolab Acelp8v3.</summary>
    public const ushort SiprolabAcelp8v3 = 0x0132;

    /// <summary>Waveform format tag for Siprolab G729.</summary>
    public const ushort SiprolabG729 = 0x0133;

    /// <summary>Waveform format tag for Siprolab G729A.</summary>
    public const ushort SiprolabG729A = 0x0134;

    /// <summary>Waveform format tag for Siprolab Kelvin.</summary>
    public const ushort SiprolabKelvin = 0x0135;

    /// <summary>Waveform format tag for Voice Age Amr.</summary>
    public const ushort VoiceAgeAmr = 0x0136;

    /// <summary>Waveform format tag for G726Adpcm2.</summary>
    public const ushort G726Adpcm2 = 0x0140; // Alias for Dictaphone G726

    /// <summary>Waveform format tag for Dictaphone Celp68.</summary>
    public const ushort DictaphoneCelp68 = 0x0141;

    /// <summary>Waveform format tag for Dictaphone Celp54.</summary>
    public const ushort DictaphoneCelp54 = 0x0142;

    /// <summary>Waveform format tag for Qualcomm Pure Voice.</summary>
    public const ushort QualcommPureVoice = 0x0150;

    /// <summary>Waveform format tag for Qualcomm Half Rate.</summary>
    public const ushort QualcommHalfRate = 0x0151;

    /// <summary>Waveform format tag for Tub Gsm.</summary>
    public const ushort TubGsm = 0x0155;

    /// <summary>Waveform format tag for Ms Audio1.</summary>
    public const ushort MsAudio1 = 0x0160;

    /// <summary>Waveform format tag for Wma Audio2.</summary>
    public const ushort WmaAudio2 = 0x0161;

    /// <summary>Waveform format tag for Wma Audio3.</summary>
    public const ushort WmaAudio3 = 0x0162;

    /// <summary>Waveform format tag for Wma Audio Lossless.</summary>
    public const ushort WmaAudioLossless = 0x0163;

    /// <summary>Waveform format tag for Wma Spdif.</summary>
    public const ushort WmaSpdif = 0x0164;

    /// <summary>Waveform format tag for Unisys Nap ADPCM.</summary>
    public const ushort UnisysNapAdpcm = 0x0170;

    /// <summary>Waveform format tag for Unisys Nap Ulaw.</summary>
    public const ushort UnisysNapUlaw = 0x0171;

    /// <summary>Waveform format tag for Unisys Nap Alaw.</summary>
    public const ushort UnisysNapAlaw = 0x0172;

    /// <summary>Waveform format tag for Unisys Nap16k.</summary>
    public const ushort UnisysNap16k = 0x0173;

    /// <summary>Waveform format tag for Sycom Acm Syc008.</summary>
    public const ushort SycomAcmSyc008 = 0x0174;

    /// <summary>Waveform format tag for Sycom Acm Syc701G726L.</summary>
    public const ushort SycomAcmSyc701G726L = 0x0175;

    /// <summary>Waveform format tag for Sycom Acm Syc701Celp54.</summary>
    public const ushort SycomAcmSyc701Celp54 = 0x0176;

    /// <summary>Waveform format tag for Sycom Acm Syc701Celp68.</summary>
    public const ushort SycomAcmSyc701Celp68 = 0x0177;

    /// <summary>Waveform format tag for Knowledge Adventure ADPCM.</summary>
    public const ushort KnowledgeAdventureAdpcm = 0x0178;

    /// <summary>Waveform format tag for Fraunhofer Iis Mpeg2Aac.</summary>
    public const ushort FraunhoferIisMpeg2Aac = 0x0180;

    /// <summary>Waveform format tag for Dts Ds.</summary>
    public const ushort DtsDs = 0x0190;

    /// <summary>Waveform format tag for Creative ADPCM.</summary>
    public const ushort CreativeAdpcm = 0x0200;

    /// <summary>Waveform format tag for Creative Fast Speech8.</summary>
    public const ushort CreativeFastSpeech8 = 0x0202;

    /// <summary>Waveform format tag for Creative Fast Speech10.</summary>
    public const ushort CreativeFastSpeech10 = 0x0203;

    /// <summary>Waveform format tag for Uher ADPCM.</summary>
    public const ushort UherAdpcm = 0x0210;

    /// <summary>Waveform format tag for Ulead Dv Audio.</summary>
    public const ushort UleadDvAudio = 0x0215;

    /// <summary>Waveform format tag for Ulead Dv Audio1.</summary>
    public const ushort UleadDvAudio1 = 0x0216;

    /// <summary>Waveform format tag for Quarterdeck.</summary>
    public const ushort Quarterdeck = 0x0220;

    /// <summary>Waveform format tag for Ilink Vc.</summary>
    public const ushort IlinkVc = 0x0230;

    /// <summary>Waveform format tag for Raw Sport.</summary>
    public const ushort RawSport = 0x0240;

    /// <summary>Waveform format tag for Esst Ac3.</summary>
    public const ushort EsstAc3 = 0x0241;

    /// <summary>Waveform format tag for Generic Passthru.</summary>
    public const ushort GenericPassthru = 0x0249;

    /// <summary>Waveform format tag for Ipi Hsx.</summary>
    public const ushort IpiHsx = 0x0250;

    /// <summary>Waveform format tag for Ipi Rpelp.</summary>
    public const ushort IpiRpelp = 0x0251;

    /// <summary>Waveform format tag for Cs2.</summary>
    public const ushort Cs2 = 0x0260;

    /// <summary>Waveform format tag for Sony Scx.</summary>
    public const ushort SonyScx = 0x0270;

    /// <summary>Waveform format tag for Sony Scy.</summary>
    public const ushort SonyScy = 0x0271;

    /// <summary>Waveform format tag for Sony Atrac3.</summary>
    public const ushort SonyAtrac3 = 0x0272;

    /// <summary>Waveform format tag for Sony Spc.</summary>
    public const ushort SonySpc = 0x0273;

    /// <summary>Waveform format tag for Telum Audio.</summary>
    public const ushort TelumAudio = 0x0280;

    /// <summary>Waveform format tag for Telum Ia Audio.</summary>
    public const ushort TelumIaAudio = 0x0281;

    /// <summary>Waveform format tag for Norcom Voice Systems ADPCM.</summary>
    public const ushort NorcomVoiceSystemsAdpcm = 0x0285;

    /// <summary>Waveform format tag for Fm Towns Snd.</summary>
    public const ushort FmTownsSnd = 0x0300;

    /// <summary>Waveform format tag for Micronas.</summary>
    public const ushort Micronas = 0x0350;

    /// <summary>Waveform format tag for Micronas Celp833.</summary>
    public const ushort MicronasCelp833 = 0x0351;

    /// <summary>Waveform format tag for Btv Digital.</summary>
    public const ushort BtvDigital = 0x0400;

    /// <summary>Waveform format tag for Intel Music Coder.</summary>
    public const ushort IntelMusicCoder = 0x0401;

    /// <summary>Waveform format tag for Indeo Audio.</summary>
    public const ushort IndeoAudio = 0x0402;

    /// <summary>Waveform format tag for Qdesign Music.</summary>
    public const ushort QdesignMusic = 0x0450;

    /// <summary>Waveform format tag for On2Vp7Audio.</summary>
    public const ushort On2Vp7Audio = 0x0500;

    /// <summary>Waveform format tag for On2Vp6Audio.</summary>
    public const ushort On2Vp6Audio = 0x0501;

    /// <summary>Waveform format tag for Vme Vmpcm.</summary>
    public const ushort VmeVmpcm = 0x0680;

    /// <summary>Waveform format tag for Tpc.</summary>
    public const ushort Tpc = 0x0681;

    /// <summary>Waveform format tag for Lightwave Lossless.</summary>
    public const ushort LightwaveLossless = 0x08AE;

    /// <summary>Waveform format tag for Oligsm.</summary>
    public const ushort Oligsm = 0x1000;

    /// <summary>Waveform format tag for Oli ADPCM.</summary>
    public const ushort OliAdpcm = 0x1001;

    /// <summary>Waveform format tag for Oli Celp.</summary>
    public const ushort OliCelp = 0x1002;

    /// <summary>Waveform format tag for Oli Sbc.</summary>
    public const ushort OliSbc = 0x1003;

    /// <summary>Waveform format tag for Oli Opr.</summary>
    public const ushort OliOpr = 0x1004;

    /// <summary>Waveform format tag for Lh Codec.</summary>
    public const ushort LhCodec = 0x1100;

    /// <summary>Waveform format tag for Lh Codec Celp.</summary>
    public const ushort LhCodecCelp = 0x1101;

    /// <summary>Waveform format tag for Lh Codec Sbc8.</summary>
    public const ushort LhCodecSbc8 = 0x1102;

    /// <summary>Waveform format tag for Lh Codec Sbc12.</summary>
    public const ushort LhCodecSbc12 = 0x1103;

    /// <summary>Waveform format tag for Lh Codec Sbc16.</summary>
    public const ushort LhCodecSbc16 = 0x1104;

    /// <summary>Waveform format tag for Norris.</summary>
    public const ushort Norris = 0x1400;

    /// <summary>Waveform format tag for Isi Audio2.</summary>
    public const ushort IsiAudio2 = 0x1401;

    /// <summary>Waveform format tag for Soundspace Musicompress.</summary>
    public const ushort SoundspaceMusicompress = 0x1500;

    /// <summary>Waveform format tag for Mpeg Adts Aac.</summary>
    public const ushort MpegAdtsAac = 0x1600;

    /// <summary>Waveform format tag for Mpeg Raw Aac.</summary>
    public const ushort MpegRawAac = 0x1601;

    /// <summary>Waveform format tag for Mpeg Loas.</summary>
    public const ushort MpegLoas = 0x1602;

    /// <summary>Waveform format tag for Nokia Mpeg Adts Aac.</summary>
    public const ushort NokiaMpegAdtsAac = 0x1608;

    /// <summary>Waveform format tag for Nokia Mpeg Raw Aac.</summary>
    public const ushort NokiaMpegRawAac = 0x1609;

    /// <summary>Waveform format tag for Vodafone Mpeg Adts Aac.</summary>
    public const ushort VodafoneMpegAdtsAac = 0x160A;

    /// <summary>Waveform format tag for Vodafone Mpeg Raw Aac.</summary>
    public const ushort VodafoneMpegRawAac = 0x160B;

    /// <summary>Waveform format tag for Mpeg He Aac.</summary>
    public const ushort MpegHeAac = 0x1610;

    /// <summary>Waveform format tag for Voxware Rt24Speech.</summary>
    public const ushort VoxwareRt24Speech = 0x181C;

    /// <summary>Waveform format tag for Sonic Foundry Lossless.</summary>
    public const ushort SonicFoundryLossless = 0x1971;

    /// <summary>Waveform format tag for Innings Telecom ADPCM.</summary>
    public const ushort InningsTelecomAdpcm = 0x1979;

    /// <summary>Waveform format tag for Lucent Sx8300p.</summary>
    public const ushort LucentSx8300p = 0x1C07;

    /// <summary>Waveform format tag for Lucent Sx5363s.</summary>
    public const ushort LucentSx5363s = 0x1C0C;

    /// <summary>Waveform format tag for Cuseeme.</summary>
    public const ushort Cuseeme = 0x1F03;

    /// <summary>Waveform format tag for Ntcsoft Alf2cm Acm.</summary>
    public const ushort NtcsoftAlf2cmAcm = 0x1FC4;

    /// <summary>Waveform format tag for Dvm.</summary>
    public const ushort Dvm = 0x2000;

    /// <summary>Waveform format tag for Dts2.</summary>
    public const ushort Dts2 = 0x2001;

    /// <summary>Waveform format tag for Makeavis.</summary>
    public const ushort Makeavis = 0x3313;

    /// <summary>Waveform format tag for Divio Mpeg4Aac.</summary>
    public const ushort DivioMpeg4Aac = 0x4143;

    /// <summary>Waveform format tag for Nokia Adaptive Multirate.</summary>
    public const ushort NokiaAdaptiveMultirate = 0x4201;

    /// <summary>Waveform format tag for Divio G726.</summary>
    public const ushort DivioG726 = 0x4243;

    /// <summary>Waveform format tag for Lead Speech.</summary>
    public const ushort LeadSpeech = 0x434C;

    /// <summary>Waveform format tag for Lead Vorbis.</summary>
    public const ushort LeadVorbis = 0x564C;

    /// <summary>Waveform format tag for Wav Pack.</summary>
    public const ushort WavPack = 0x5756;

    /// <summary>Waveform format tag for Alac.</summary>
    public const ushort Alac = 0x6C61;

    /// <summary>Waveform format tag for Ogg Vorbis Mode1.</summary>
    public const ushort OggVorbisMode1 = 0x674F;

    /// <summary>Waveform format tag for Ogg Vorbis Mode2.</summary>
    public const ushort OggVorbisMode2 = 0x6750;

    /// <summary>Waveform format tag for Ogg Vorbis Mode3.</summary>
    public const ushort OggVorbisMode3 = 0x6751;

    /// <summary>Waveform format tag for Ogg Vorbis Mode1Plus.</summary>
    public const ushort OggVorbisMode1Plus = 0x676F;

    /// <summary>Waveform format tag for Ogg Vorbis Mode2Plus.</summary>
    public const ushort OggVorbisMode2Plus = 0x6770;

    /// <summary>Waveform format tag for Ogg Vorbis Mode3Plus.</summary>
    public const ushort OggVorbisMode3Plus = 0x6771;

    /// <summary>Waveform format tag for Three Com Nbx.</summary>
    public const ushort ThreeComNbx = 0x7000;

    /// <summary>Waveform format tag for Opus.</summary>
    public const ushort Opus = 0x704F;

    /// <summary>Waveform format tag for Faad Aac.</summary>
    public const ushort FaadAac = 0x706D;

    /// <summary>Waveform format tag for Amr Nb.</summary>
    public const ushort AmrNb = 0x7361;

    /// <summary>Waveform format tag for Amr Wb.</summary>
    public const ushort AmrWb = 0x7362;

    /// <summary>Waveform format tag for Amr Wp.</summary>
    public const ushort AmrWp = 0x7363;

    /// <summary>Waveform format tag for Gsm Amr Cbr.</summary>
    public const ushort GsmAmrCbr = 0x7A21;

    /// <summary>Waveform format tag for Gsm Amr Vbr Sid.</summary>
    public const ushort GsmAmrVbrSid = 0x7A22;

    /// <summary>Waveform format tag for Comverse Infosys G723.1.</summary>
    public const ushort ComverseInfosysG723_1 = 0xA100;

    /// <summary>Waveform format tag for Comverse Infosys Avqsbc.</summary>
    public const ushort ComverseInfosysAvqsbc = 0xA101;

    /// <summary>Waveform format tag for Comverse Infosys Sbc.</summary>
    public const ushort ComverseInfosysSbc = 0xA102;

    /// <summary>Waveform format tag for Symbol G729A.</summary>
    public const ushort SymbolG729A = 0xA103;

    /// <summary>Waveform format tag for Voice Age Amr Wb.</summary>
    public const ushort VoiceAgeAmrWb = 0xA104;

    /// <summary>Waveform format tag for Ingenient G726.</summary>
    public const ushort IngenientG726 = 0xA105;

    /// <summary>Waveform format tag for Mpeg4Aac.</summary>
    public const ushort Mpeg4Aac = 0xA106;

    /// <summary>Waveform format tag for Encore G726.</summary>
    public const ushort EncoreG726 = 0xA107;

    /// <summary>Waveform format tag for Zoll Asao.</summary>
    public const ushort ZollAsao = 0xA108;

    /// <summary>Waveform format tag for Speex Voice.</summary>
    public const ushort SpeexVoice = 0xA109;

    /// <summary>Waveform format tag for Vianix Masc.</summary>
    public const ushort VianixMasc = 0xA10A;

    /// <summary>Waveform format tag for Wm9Spectrum Analyzer.</summary>
    public const ushort Wm9SpectrumAnalyzer = 0xA10B;

    /// <summary>Waveform format tag for Wmf Spectrum Analyzer.</summary>
    public const ushort WmfSpectrumAnalyzer = 0xA10C;

    /// <summary>Waveform format tag for Gsm610.2.</summary>
    public const ushort Gsm610_2 = 0xA10D;

    /// <summary>Waveform format tag for Gsm620.</summary>
    public const ushort Gsm620 = 0xA10E;

    /// <summary>Waveform format tag for Gsm660.</summary>
    public const ushort Gsm660 = 0xA10F;

    /// <summary>Waveform format tag for Gsm690.</summary>
    public const ushort Gsm690 = 0xA110;

    /// <summary>Waveform format tag for Gsm Adaptive Multirate Wb.</summary>
    public const ushort GsmAdaptiveMultirateWb = 0xA111;

    /// <summary>Waveform format tag for Polycom G722.</summary>
    public const ushort PolycomG722 = 0xA112;

    /// <summary>Waveform format tag for Polycom G728.</summary>
    public const ushort PolycomG728 = 0xA113;

    /// <summary>Waveform format tag for Polycom G729A.</summary>
    public const ushort PolycomG729A = 0xA114;

    /// <summary>Waveform format tag for Polycom Siren.</summary>
    public const ushort PolycomSiren = 0xA115;

    /// <summary>Waveform format tag for Global Ip Ilbc.</summary>
    public const ushort GlobalIpIlbc = 0xA116;

    /// <summary>Waveform format tag for Radiotime Time Shift Radio.</summary>
    public const ushort RadiotimeTimeShiftRadio = 0xA117;

    /// <summary>Waveform format tag for Nice Aca.</summary>
    public const ushort NiceAca = 0xA118;

    /// <summary>Waveform format tag for Nice ADPCM.</summary>
    public const ushort NiceAdpcm = 0xA119;

    /// <summary>Waveform format tag for Vocord G721.</summary>
    public const ushort VocordG721 = 0xA11A;

    /// <summary>Waveform format tag for Vocord G726.</summary>
    public const ushort VocordG726 = 0xA11B;

    /// <summary>Waveform format tag for Vocord G722.1.</summary>
    public const ushort VocordG722_1 = 0xA11C;

    /// <summary>Waveform format tag for Vocord G728.</summary>
    public const ushort VocordG728 = 0xA11D;

    /// <summary>Waveform format tag for Vocord G729.</summary>
    public const ushort VocordG729 = 0xA11E;

    /// <summary>Waveform format tag for Vocord G729A.</summary>
    public const ushort VocordG729A = 0xA11F;

    /// <summary>Waveform format tag for Vocord G723.1.</summary>
    public const ushort VocordG723_1 = 0xA120;

    /// <summary>Waveform format tag for Vocord Lbc.</summary>
    public const ushort VocordLbc = 0xA121;

    /// <summary>Waveform format tag for Nice G728.</summary>
    public const ushort NiceG728 = 0xA122;

    /// <summary>Waveform format tag for France Telecom G729.</summary>
    public const ushort FranceTelecomG729 = 0xA123;

    /// <summary>Waveform format tag for Codian.</summary>
    public const ushort Codian = 0xA124;

    /// <summary>Waveform format tag for Dolby Ac4.</summary>
    public const ushort DolbyAc4 = 0xAC40;

    /// <summary>Waveform format tag for Flac.</summary>
    public const ushort Flac = 0xF1AC;

    /// <summary>Format described by a WAVEFORMATEXTENSIBLE structure.</summary>
    public const ushort Extensible = 0xFFFE;
}