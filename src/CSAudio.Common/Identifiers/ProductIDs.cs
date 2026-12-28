// ReSharper disable InconsistentNaming
// ReSharper disable IdentifierTypo

namespace CSAudio.Common.Identifiers;

/// <summary>
/// Product IDs grouped by manufacturer.
/// </summary>
public static class ProductIDs
{
    /// <summary>MMREG product IDs assigned to Microsoft.</summary>
    public static class Microsoft
    {
        /// <summary>MMREG product ID for MIDI Mapper.</summary>
        public const ushort MidiMapper = 1;

        /// <summary>MMREG product ID for Wave Mapper.</summary>
        public const ushort WaveMapper = 2;

        /// <summary>MMREG product ID for Sound Blaster MIDI Out.</summary>
        public const ushort SoundBlasterMidiOut = 3;

        /// <summary>MMREG product ID for Sound Blaster MIDI In.</summary>
        public const ushort SoundBlasterMidiIn = 4;

        /// <summary>MMREG product ID for Sound Blaster Synth.</summary>
        public const ushort SoundBlasterSynth = 5;

        /// <summary>MMREG product ID for Sound Blaster Wave Out.</summary>
        public const ushort SoundBlasterWaveOut = 6;

        /// <summary>MMREG product ID for Sound Blaster Wave In.</summary>
        public const ushort SoundBlasterWaveIn = 7;

        /// <summary>MMREG product ID for Ad Lib.</summary>
        public const ushort AdLib = 9;

        /// <summary>MMREG product ID for Mpu401Midi Out.</summary>
        public const ushort Mpu401MidiOut = 10;

        /// <summary>MMREG product ID for Mpu401Midi In.</summary>
        public const ushort Mpu401MidiIn = 11;

        /// <summary>MMREG product ID for Pc Joystick.</summary>
        public const ushort PcJoystick = 12;

        /// <summary>MMREG product ID for Pc Speaker Wave Out.</summary>
        public const ushort PcSpeakerWaveOut = 13;

        /// <summary>MMREG product ID for Msft Wss Wave In.</summary>
        public const ushort MsftWssWaveIn = 14;

        /// <summary>MMREG product ID for Msft Wss Wave Out.</summary>
        public const ushort MsftWssWaveOut = 15;

        /// <summary>MMREG product ID for Msft Wss Fm Synth Stereo.</summary>
        public const ushort MsftWssFmSynthStereo = 16;

        /// <summary>MMREG product ID for Msft Wss Mixer.</summary>
        public const ushort MsftWssMixer = 17;

        /// <summary>MMREG product ID for Msft Wss Oem Wave In.</summary>
        public const ushort MsftWssOemWaveIn = 18;

        /// <summary>MMREG product ID for Msft Wss Oem Wave Out.</summary>
        public const ushort MsftWssOemWaveOut = 19;

        /// <summary>MMREG product ID for Msft Wss Oem Fm Synth Stereo.</summary>
        public const ushort MsftWssOemFmSynthStereo = 20;

        /// <summary>MMREG product ID for Msft Wss auxiliary.</summary>
        public const ushort MsftWssAux = 21;

        /// <summary>MMREG product ID for Msft Wss Oem auxiliary.</summary>
        public const ushort MsftWssOemAux = 22;

        /// <summary>MMREG product ID for Msft Generic Wave In.</summary>
        public const ushort MsftGenericWaveIn = 23;

        /// <summary>MMREG product ID for Msft Generic Wave Out.</summary>
        public const ushort MsftGenericWaveOut = 24;

        /// <summary>MMREG product ID for Msft Generic MIDI In.</summary>
        public const ushort MsftGenericMidiIn = 25;

        /// <summary>MMREG product ID for Msft Generic MIDI Out.</summary>
        public const ushort MsftGenericMidiOut = 26;

        /// <summary>MMREG product ID for Msft Generic MIDI Synth.</summary>
        public const ushort MsftGenericMidiSynth = 27;

        /// <summary>MMREG product ID for Msft Generic auxiliary Line.</summary>
        public const ushort MsftGenericAuxLine = 28;

        /// <summary>MMREG product ID for Msft Generic auxiliary Mic.</summary>
        public const ushort MsftGenericAuxMic = 29;

        /// <summary>MMREG product ID for Msft Generic auxiliary Cd.</summary>
        public const ushort MsftGenericAuxCd = 30;

        /// <summary>MMREG product ID for Msft Wss Oem Mixer.</summary>
        public const ushort MsftWssOemMixer = 31;

        /// <summary>MMREG product ID for Msft Msacm.</summary>
        public const ushort MsftMsacm = 32;

        /// <summary>MMREG product ID for Msft ACM Ms ADPCM.</summary>
        public const ushort MsftAcmMsAdpcm = 33;

        /// <summary>MMREG product ID for Msft ACM Ima ADPCM.</summary>
        public const ushort MsftAcmImaAdpcm = 34;

        /// <summary>MMREG product ID for Msft ACM Ms Filter.</summary>
        public const ushort MsftAcmMsFilter = 35;

        /// <summary>MMREG product ID for Msft ACM Gsm610.</summary>
        public const ushort MsftAcmGsm610 = 36;

        /// <summary>MMREG product ID for Msft ACM G711.</summary>
        public const ushort MsftAcmG711 = 37;

        /// <summary>MMREG product ID for Msft ACM Pcm.</summary>
        public const ushort MsftAcmPcm = 38;

        /// <summary>MMREG product ID for the Windows Media Audio ACM codec.</summary>
        public const ushort MsftAcmWmAudio = 39;

        /// <summary>MMREG product ID for the MS Audio 1 ACM codec.</summary>
        public const ushort MsftAcmMsAudio1 = MsftAcmWmAudio;

        /// <summary>MMREG product ID for the Windows Media Audio 2 ACM codec.</summary>
        public const ushort MsftAcmWmAudio2 = 101;

        /// <summary>MMREG product ID for Wss Sb16Wave In.</summary>
        public const ushort WssSb16WaveIn = 39;

        /// <summary>MMREG product ID for Wss Sb16Wave Out.</summary>
        public const ushort WssSb16WaveOut = 40;

        /// <summary>MMREG product ID for Wss Sb16Midi In.</summary>
        public const ushort WssSb16MidiIn = 41;

        /// <summary>MMREG product ID for Wss Sb16Midi Out.</summary>
        public const ushort WssSb16MidiOut = 42;

        /// <summary>MMREG product ID for Wss Sb16Synth.</summary>
        public const ushort WssSb16Synth = 43;

        /// <summary>MMREG product ID for Wss Sb16Aux Line.</summary>
        public const ushort WssSb16AuxLine = 44;

        /// <summary>MMREG product ID for Wss Sb16Aux Cd.</summary>
        public const ushort WssSb16AuxCd = 45;

        /// <summary>MMREG product ID for Wss Sb16Mixer.</summary>
        public const ushort WssSb16Mixer = 46;

        /// <summary>MMREG product ID for Wss Sb Pro Wave In.</summary>
        public const ushort WssSbProWaveIn = 47;

        /// <summary>MMREG product ID for Wss Sb Pro Wave Out.</summary>
        public const ushort WssSbProWaveOut = 48;

        /// <summary>MMREG product ID for Wss Sb Pro MIDI In.</summary>
        public const ushort WssSbProMidiIn = 49;

        /// <summary>MMREG product ID for Wss Sb Pro MIDI Out.</summary>
        public const ushort WssSbProMidiOut = 50;

        /// <summary>MMREG product ID for Wss Sb Pro Synth.</summary>
        public const ushort WssSbProSynth = 51;

        /// <summary>MMREG product ID for Wss Sb Pro auxiliary Line.</summary>
        public const ushort WssSbProAuxLine = 52;

        /// <summary>MMREG product ID for Wss Sb Pro auxiliary Cd.</summary>
        public const ushort WssSbProAuxCd = 53;

        /// <summary>MMREG product ID for Wss Sb Pro Mixer.</summary>
        public const ushort WssSbProMixer = 54;

        /// <summary>MMREG product ID for Msft Wss Nt Wave In.</summary>
        public const ushort MsftWssNtWaveIn = 55;

        /// <summary>MMREG product ID for Msft Wss Nt Wave Out.</summary>
        public const ushort MsftWssNtWaveOut = 56;

        /// <summary>MMREG product ID for Msft Wss Nt Fm Synth Stereo.</summary>
        public const ushort MsftWssNtFmSynthStereo = 57;

        /// <summary>MMREG product ID for Msft Wss Nt Mixer.</summary>
        public const ushort MsftWssNtMixer = 58;

        /// <summary>MMREG product ID for Msft Wss Nt auxiliary.</summary>
        public const ushort MsftWssNtAux = 59;

        /// <summary>MMREG product ID for Msft Sb16Wave In.</summary>
        public const ushort MsftSb16WaveIn = 60;

        /// <summary>MMREG product ID for Msft Sb16Wave Out.</summary>
        public const ushort MsftSb16WaveOut = 61;

        /// <summary>MMREG product ID for Msft Sb16Midi In.</summary>
        public const ushort MsftSb16MidiIn = 62;

        /// <summary>MMREG product ID for Msft Sb16Midi Out.</summary>
        public const ushort MsftSb16MidiOut = 63;

        /// <summary>MMREG product ID for Msft Sb16Synth.</summary>
        public const ushort MsftSb16Synth = 64;

        /// <summary>MMREG product ID for Msft Sb16Aux Line.</summary>
        public const ushort MsftSb16AuxLine = 65;

        /// <summary>MMREG product ID for Msft Sb16Aux Cd.</summary>
        public const ushort MsftSb16AuxCd = 66;

        /// <summary>MMREG product ID for Msft Sb16Mixer.</summary>
        public const ushort MsftSb16Mixer = 67;

        /// <summary>MMREG product ID for Msft Sb Pro Wave In.</summary>
        public const ushort MsftSbProWaveIn = 68;

        /// <summary>MMREG product ID for Msft Sb Pro Wave Out.</summary>
        public const ushort MsftSbProWaveOut = 69;

        /// <summary>MMREG product ID for Msft Sb Pro MIDI In.</summary>
        public const ushort MsftSbProMidiIn = 70;

        /// <summary>MMREG product ID for Msft Sb Pro MIDI Out.</summary>
        public const ushort MsftSbProMidiOut = 71;

        /// <summary>MMREG product ID for Msft Sb Pro Synth.</summary>
        public const ushort MsftSbProSynth = 72;

        /// <summary>MMREG product ID for Msft Sb Pro auxiliary Line.</summary>
        public const ushort MsftSbProAuxLine = 73;

        /// <summary>MMREG product ID for Msft Sb Pro auxiliary Cd.</summary>
        public const ushort MsftSbProAuxCd = 74;

        /// <summary>MMREG product ID for Msft Sb Pro Mixer.</summary>
        public const ushort MsftSbProMixer = 75;

        /// <summary>MMREG product ID for Msft Msopl Synth.</summary>
        public const ushort MsftMsoplSynth = 76;

        /// <summary>MMREG product ID for Msft Vmdms Line Wave In.</summary>
        public const ushort MsftVmdmsLineWaveIn = 80;

        /// <summary>MMREG product ID for Msft Vmdms Line Wave Out.</summary>
        public const ushort MsftVmdmsLineWaveOut = 81;

        /// <summary>MMREG product ID for Msft Vmdms Handset Wave In.</summary>
        public const ushort MsftVmdmsHandsetWaveIn = 82;

        /// <summary>MMREG product ID for Msft Vmdms Handset Wave Out.</summary>
        public const ushort MsftVmdmsHandsetWaveOut = 83;

        /// <summary>MMREG product ID for Msft Vmdmw Line Wave In.</summary>
        public const ushort MsftVmdmwLineWaveIn = 84;

        /// <summary>MMREG product ID for Msft Vmdmw Line Wave Out.</summary>
        public const ushort MsftVmdmwLineWaveOut = 85;

        /// <summary>MMREG product ID for Msft Vmdmw Handset Wave In.</summary>
        public const ushort MsftVmdmwHandsetWaveIn = 86;

        /// <summary>MMREG product ID for Msft Vmdmw Handset Wave Out.</summary>
        public const ushort MsftVmdmwHandsetWaveOut = 87;

        /// <summary>MMREG product ID for Msft Vmdmw Mixer.</summary>
        public const ushort MsftVmdmwMixer = 88;

        /// <summary>MMREG product ID for Msft Vmdm Game Wave Out.</summary>
        public const ushort MsftVmdmGameWaveOut = 89;

        /// <summary>MMREG product ID for Msft Vmdm Game Wave In.</summary>
        public const ushort MsftVmdmGameWaveIn = 90;

        /// <summary>MMREG product ID for Msft ACM Msnaudio.</summary>
        public const ushort MsftAcmMsnaudio = 91;

        /// <summary>MMREG product ID for Msft ACM Msg723.</summary>
        public const ushort MsftAcmMsg723 = 92;

        /// <summary>MMREG product ID for Msft ACM Msrt24.</summary>
        public const ushort MsftAcmMsrt24 = 93;

        /// <summary>MMREG product ID for Msft Wdmaudio Wave Out.</summary>
        public const ushort MsftWdmaudioWaveOut = 100;

        /// <summary>MMREG product ID for Msft Wdmaudio Wave In.</summary>
        public const ushort MsftWdmaudioWaveIn = 101;

        /// <summary>MMREG product ID for Msft Wdmaudio MIDI Out.</summary>
        public const ushort MsftWdmaudioMidiOut = 102;

        /// <summary>MMREG product ID for Msft Wdmaudio MIDI In.</summary>
        public const ushort MsftWdmaudioMidiIn = 103;

        /// <summary>MMREG product ID for Msft Wdmaudio Mixer.</summary>
        public const ushort MsftWdmaudioMixer = 104;

        /// <summary>MMREG product ID for Msft Wdmaudio auxiliary.</summary>
        public const ushort MsftWdmaudioAux = 105;
    }

    /// <summary>MMREG product IDs assigned to Creative.</summary>
    public static class Creative
    {
        /// <summary>MMREG product ID for Sb15Wave In.</summary>
        public const ushort Sb15WaveIn = 1;

        /// <summary>MMREG product ID for Sb20Wave In.</summary>
        public const ushort Sb20WaveIn = 2;

        /// <summary>MMREG product ID for Sb Pro Wave In.</summary>
        public const ushort SbProWaveIn = 3;

        /// <summary>MMREG product ID for Sb P16Wave In.</summary>
        public const ushort SbP16WaveIn = 4;

        /// <summary>MMREG product ID for Phn Blst Wave In.</summary>
        public const ushort PhnBlstWaveIn = 5;

        /// <summary>MMREG product ID for Sb15Wave Out.</summary>
        public const ushort Sb15WaveOut = 101;

        /// <summary>MMREG product ID for Sb20Wave Out.</summary>
        public const ushort Sb20WaveOut = 102;

        /// <summary>MMREG product ID for Sb Pro Wave Out.</summary>
        public const ushort SbProWaveOut = 103;

        /// <summary>MMREG product ID for Sb P16Wave Out.</summary>
        public const ushort SbP16WaveOut = 104;

        /// <summary>MMREG product ID for Phn Blst Wave Out.</summary>
        public const ushort PhnBlstWaveOut = 105;

        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = 201;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = 202;

        /// <summary>MMREG product ID for Fm Synth Mono.</summary>
        public const ushort FmSynthMono = 301;

        /// <summary>MMREG product ID for Fm Synth Stereo.</summary>
        public const ushort FmSynthStereo = 302;

        /// <summary>MMREG product ID for MIDI Awe32.</summary>
        public const ushort MidiAwe32 = 303;

        /// <summary>MMREG product ID for auxiliary Cd.</summary>
        public const ushort AuxCd = 401;

        /// <summary>MMREG product ID for auxiliary Line.</summary>
        public const ushort AuxLine = 402;

        /// <summary>MMREG product ID for auxiliary Mic.</summary>
        public const ushort AuxMic = 403;

        /// <summary>MMREG product ID for auxiliary Master.</summary>
        public const ushort AuxMaster = 404;

        /// <summary>MMREG product ID for auxiliary Pc Spk.</summary>
        public const ushort AuxPcSpk = 405;

        /// <summary>MMREG product ID for auxiliary Wave.</summary>
        public const ushort AuxWave = 406;

        /// <summary>MMREG product ID for auxiliary MIDI.</summary>
        public const ushort AuxMidi = 407;

        /// <summary>MMREG product ID for Sb Pro Mixer.</summary>
        public const ushort SbProMixer = 408;

        /// <summary>MMREG product ID for Sb16Mixer.</summary>
        public const ushort Sb16Mixer = 409;
    }

    /// <summary>MMREG product IDs assigned to Media Vision.</summary>
    public static class MediaVision
    {
        // Bases
        private const ushort ProAudioBase = 0x10;
        private const ushort ThunderBase = 0x20;
        private const ushort TportBase = 0x40;
        private const ushort ProAudioPlusBase = 0x50;
        private const ushort ProAudio16Base = 0x60;
        private const ushort ProStudio16Base = 0x60; // Same value as ProAudio16 but separate set
        private const ushort CdpcdBase = 0x70;
        private const ushort Opus1208Base = 0x80;
        private const ushort Opus1216Base = 0x90;

        // ProAudio
        /// <summary>MMREG product ID for Pro Audio.</summary>
        public const ushort ProAudio = ProAudioBase;

        /// <summary>MMREG product ID for Pro Audio MIDI Out.</summary>
        public const ushort ProAudioMidiOut = ProAudioBase + 1;

        /// <summary>MMREG product ID for Pro Audio MIDI In.</summary>
        public const ushort ProAudioMidiIn = ProAudioBase + 2;

        /// <summary>MMREG product ID for Pro Audio Synth.</summary>
        public const ushort ProAudioSynth = ProAudioBase + 3;

        /// <summary>MMREG product ID for Pro Audio Wave Out.</summary>
        public const ushort ProAudioWaveOut = ProAudioBase + 4;

        /// <summary>MMREG product ID for Pro Audio Wave In.</summary>
        public const ushort ProAudioWaveIn = ProAudioBase + 5;

        /// <summary>MMREG product ID for Pro Audio Mixer.</summary>
        public const ushort ProAudioMixer = ProAudioBase + 6;

        /// <summary>MMREG product ID for Pro Audio auxiliary.</summary>
        public const ushort ProAudioAux = ProAudioBase + 7;

        // Thunder
        /// <summary>MMREG product ID for Thunder.</summary>
        public const ushort Thunder = ThunderBase;

        /// <summary>MMREG product ID for Thunder Synth.</summary>
        public const ushort ThunderSynth = ThunderBase + 3;

        /// <summary>MMREG product ID for Thunder Wave Out.</summary>
        public const ushort ThunderWaveOut = ThunderBase + 4;

        /// <summary>MMREG product ID for Thunder Wave In.</summary>
        public const ushort ThunderWaveIn = ThunderBase + 5;

        /// <summary>MMREG product ID for Thunder auxiliary.</summary>
        public const ushort ThunderAux = ThunderBase + 7;

        // Audio Port
        /// <summary>MMREG product ID for Tport.</summary>
        public const ushort Tport = TportBase;

        /// <summary>MMREG product ID for Tport Wave Out.</summary>
        public const ushort TportWaveOut = TportBase + 1;

        /// <summary>MMREG product ID for Tport Wave In.</summary>
        public const ushort TportWaveIn = TportBase + 2;

        /// <summary>MMREG product ID for Tport Synth.</summary>
        public const ushort TportSynth = TportBase + 3;

        // ProAudio Plus
        /// <summary>MMREG product ID for Pro Audio Plus.</summary>
        public const ushort ProAudioPlus = ProAudioPlusBase;

        /// <summary>MMREG product ID for Pro Audio Plus MIDI Out.</summary>
        public const ushort ProAudioPlusMidiOut = ProAudioPlusBase + 1;

        /// <summary>MMREG product ID for Pro Audio Plus MIDI In.</summary>
        public const ushort ProAudioPlusMidiIn = ProAudioPlusBase + 2;

        /// <summary>MMREG product ID for Pro Audio Plus Synth.</summary>
        public const ushort ProAudioPlusSynth = ProAudioPlusBase + 3;

        /// <summary>MMREG product ID for Pro Audio Plus Wave Out.</summary>
        public const ushort ProAudioPlusWaveOut = ProAudioPlusBase + 4;

        /// <summary>MMREG product ID for Pro Audio Plus Wave In.</summary>
        public const ushort ProAudioPlusWaveIn = ProAudioPlusBase + 5;

        /// <summary>MMREG product ID for Pro Audio Plus Mixer.</summary>
        public const ushort ProAudioPlusMixer = ProAudioPlusBase + 6;

        /// <summary>MMREG product ID for Pro Audio Plus auxiliary.</summary>
        public const ushort ProAudioPlusAux = ProAudioPlusBase + 7;

        // ProAudio 16
        /// <summary>MMREG product ID for Pro Audio16.</summary>
        public const ushort ProAudio16 = ProAudio16Base;

        /// <summary>MMREG product ID for Pro Audio16Midi Out.</summary>
        public const ushort ProAudio16MidiOut = ProAudio16Base + 1;

        /// <summary>MMREG product ID for Pro Audio16Midi In.</summary>
        public const ushort ProAudio16MidiIn = ProAudio16Base + 2;

        /// <summary>MMREG product ID for Pro Audio16Synth.</summary>
        public const ushort ProAudio16Synth = ProAudio16Base + 3;

        /// <summary>MMREG product ID for Pro Audio16Wave Out.</summary>
        public const ushort ProAudio16WaveOut = ProAudio16Base + 4;

        /// <summary>MMREG product ID for Pro Audio16Wave In.</summary>
        public const ushort ProAudio16WaveIn = ProAudio16Base + 5;

        /// <summary>MMREG product ID for Pro Audio16Mixer.</summary>
        public const ushort ProAudio16Mixer = ProAudio16Base + 6;

        /// <summary>MMREG product ID for Pro Audio16Aux.</summary>
        public const ushort ProAudio16Aux = ProAudio16Base + 7;

        // Pro Studio 16 (same base value as ProAudio16, but separate logical block)
        /// <summary>MMREG product ID for Pro Studio16.</summary>
        public const ushort ProStudio16 = ProStudio16Base;

        /// <summary>MMREG product ID for Studio16Midi Out.</summary>
        public const ushort Studio16MidiOut = ProStudio16Base + 1;

        /// <summary>MMREG product ID for Studio16Midi In.</summary>
        public const ushort Studio16MidiIn = ProStudio16Base + 2;

        /// <summary>MMREG product ID for Studio16Synth.</summary>
        public const ushort Studio16Synth = ProStudio16Base + 3;

        /// <summary>MMREG product ID for Studio16Wave Out.</summary>
        public const ushort Studio16WaveOut = ProStudio16Base + 4;

        /// <summary>MMREG product ID for Studio16Wave In.</summary>
        public const ushort Studio16WaveIn = ProStudio16Base + 5;

        /// <summary>MMREG product ID for Studio16Mixer.</summary>
        public const ushort Studio16Mixer = ProStudio16Base + 6;

        /// <summary>MMREG product ID for Studio16Aux.</summary>
        public const ushort Studio16Aux = ProStudio16Base + 7;

        // CDPC (reuses base 0x70, but products given with +1,+2,...)
        /// <summary>MMREG product ID for Cdpc.</summary>
        public const ushort Cdpc = CdpcdBase;

        /// <summary>MMREG product ID for Cdpc MIDI Out.</summary>
        public const ushort CdpcMidiOut = CdpcdBase + 1;

        /// <summary>MMREG product ID for Cdpc MIDI In.</summary>
        public const ushort CdpcMidiIn = CdpcdBase + 2;

        /// <summary>MMREG product ID for Cdpc Synth.</summary>
        public const ushort CdpcSynth = CdpcdBase + 3;

        /// <summary>MMREG product ID for Cdpc Wave Out.</summary>
        public const ushort CdpcWaveOut = CdpcdBase + 4;

        /// <summary>MMREG product ID for Cdpc Wave In.</summary>
        public const ushort CdpcWaveIn = CdpcdBase + 5;

        /// <summary>MMREG product ID for Cdpc Mixer.</summary>
        public const ushort CdpcMixer = CdpcdBase + 6;

        /// <summary>MMREG product ID for Cdpc auxiliary.</summary>
        public const ushort CdpcAux = CdpcdBase + 7;

        // Opus 1208
        /// <summary>MMREG product ID for Opus1208.</summary>
        public const ushort Opus1208 = Opus1208Base;

        /// <summary>MMREG product ID for Opus401Midi Out.</summary>
        public const ushort Opus401MidiOut = Opus1208Base + 1;

        /// <summary>MMREG product ID for Opus401Midi In.</summary>
        public const ushort Opus401MidiIn = Opus1208Base + 2;

        /// <summary>MMREG product ID for Opus1208Synth.</summary>
        public const ushort Opus1208Synth = Opus1208Base + 3;

        /// <summary>MMREG product ID for Opus1208Wave Out.</summary>
        public const ushort Opus1208WaveOut = Opus1208Base + 4;

        /// <summary>MMREG product ID for Opus1208Wave In.</summary>
        public const ushort Opus1208WaveIn = Opus1208Base + 5;

        /// <summary>MMREG product ID for Opus1208Mixer.</summary>
        public const ushort Opus1208Mixer = Opus1208Base + 6;

        /// <summary>MMREG product ID for Opus1208Aux.</summary>
        public const ushort Opus1208Aux = Opus1208Base + 7;

        // Opus 1216
        /// <summary>MMREG product ID for Opus1216.</summary>
        public const ushort Opus1216 = Opus1216Base;

        /// <summary>MMREG product ID for Opus1216Midi Out.</summary>
        public const ushort Opus1216MidiOut = Opus1216Base + 1;

        /// <summary>MMREG product ID for Opus1216Midi In.</summary>
        public const ushort Opus1216MidiIn = Opus1216Base + 2;

        /// <summary>MMREG product ID for Opus1216Synth.</summary>
        public const ushort Opus1216Synth = Opus1216Base + 3;

        /// <summary>MMREG product ID for Opus1216Wave Out.</summary>
        public const ushort Opus1216WaveOut = Opus1216Base + 4;

        /// <summary>MMREG product ID for Opus1216Wave In.</summary>
        public const ushort Opus1216WaveIn = Opus1216Base + 5;

        /// <summary>MMREG product ID for Opus1216Mixer.</summary>
        public const ushort Opus1216Mixer = Opus1216Base + 6;

        /// <summary>MMREG product ID for Opus1216Aux.</summary>
        public const ushort Opus1216Aux = Opus1216Base + 7;
    }

    /// <summary>MMREG product IDs assigned to Cyrix.</summary>
    public static class Cyrix
    {
        /// <summary>MMREG product ID for XA Synth.</summary>
        public const ushort XASynth = 1;

        /// <summary>MMREG product ID for XA MIDI In.</summary>
        public const ushort XAMidiIn = 2;

        /// <summary>MMREG product ID for XA MIDI Out.</summary>
        public const ushort XAMidiOut = 3;

        /// <summary>MMREG product ID for XA Wave In.</summary>
        public const ushort XAWaveIn = 4;

        /// <summary>MMREG product ID for XA Wave Out.</summary>
        public const ushort XAWaveOut = 5;

        /// <summary>MMREG product ID for XA auxiliary.</summary>
        public const ushort XAAux = 6;

        /// <summary>MMREG product ID for XA Mixer.</summary>
        public const ushort XAMixer = 7;
    }

    /// <summary>MMREG product IDs assigned to Philips Speech Processing.</summary>
    public static class PhilipsSpeechProcessing
    {
        /// <summary>MMREG product ID for ACM Lpcbb.</summary>
        public const ushort AcmLpcbb = 1;
    }

    /// <summary>MMREG product IDs assigned to Net Xl.</summary>
    public static class NetXl
    {
        /// <summary>MMREG product ID for Xl Video.</summary>
        public const ushort XlVideo = 1;
    }

    /// <summary>MMREG product IDs assigned to Zy Xel.</summary>
    public static class ZyXel
    {
        /// <summary>MMREG product ID for ACM ADPCM.</summary>
        public const ushort AcmAdpcm = 1;
    }

    /// <summary>MMREG product IDs assigned to Aardvark.</summary>
    public static class Aardvark
    {
        /// <summary>MMREG product ID for Studio12Wave Out.</summary>
        public const ushort Studio12WaveOut = 1;

        /// <summary>MMREG product ID for Studio12Wave In.</summary>
        public const ushort Studio12WaveIn = 2;

        /// <summary>MMREG product ID for Studio88Wave Out.</summary>
        public const ushort Studio88WaveOut = 3;

        /// <summary>MMREG product ID for Studio88Wave In.</summary>
        public const ushort Studio88WaveIn = 4;
    }

    /// <summary>MMREG product IDs assigned to Bin Tec.</summary>
    public static class BinTec
    {
        /// <summary>MMREG product ID for Tapi Wave.</summary>
        public const ushort TapiWave = 1;
    }

    /// <summary>MMREG product IDs assigned to Hewlett Packard.</summary>
    public static class HewlettPackard
    {
        /// <summary>MMREG product ID for Cu Codec.</summary>
        public const ushort CuCodec = 1;
    }

    /// <summary>MMREG product IDs assigned to Mitel.</summary>
    public static class Mitel
    {
        /// <summary>MMREG product ID for Talkto Line Wave Out.</summary>
        public const ushort TalktoLineWaveOut = 100;

        /// <summary>MMREG product ID for Talkto Line Wave In.</summary>
        public const ushort TalktoLineWaveIn = 101;

        /// <summary>MMREG product ID for Talkto Handset Wave Out.</summary>
        public const ushort TalktoHandsetWaveOut = 102;

        /// <summary>MMREG product ID for Talkto Handset Wave In.</summary>
        public const ushort TalktoHandsetWaveIn = 103;

        /// <summary>MMREG product ID for Talkto Bridged Wave Out.</summary>
        public const ushort TalktoBridgedWaveOut = 104;

        /// <summary>MMREG product ID for Talkto Bridged Wave In.</summary>
        public const ushort TalktoBridgedWaveIn = 105;

        /// <summary>MMREG product ID for Mpa Handset Wave Out.</summary>
        public const ushort MpaHandsetWaveOut = 200;

        /// <summary>MMREG product ID for Mpa Handset Wave In.</summary>
        public const ushort MpaHandsetWaveIn = 201;

        /// <summary>MMREG product ID for Mpa Handsfree Wave Out.</summary>
        public const ushort MpaHandsfreeWaveOut = 202;

        /// <summary>MMREG product ID for Mpa Handsfree Wave In.</summary>
        public const ushort MpaHandsfreeWaveIn = 203;

        /// <summary>MMREG product ID for Mpa Line1Wave Out.</summary>
        public const ushort MpaLine1WaveOut = 204;

        /// <summary>MMREG product ID for Mpa Line1Wave In.</summary>
        public const ushort MpaLine1WaveIn = 205;

        /// <summary>MMREG product ID for Mpa Line2Wave Out.</summary>
        public const ushort MpaLine2WaveOut = 206;

        /// <summary>MMREG product ID for Mpa Line2Wave In.</summary>
        public const ushort MpaLine2WaveIn = 207;

        /// <summary>MMREG product ID for Mediapath Wave Out.</summary>
        public const ushort MediapathWaveOut = 300;

        /// <summary>MMREG product ID for Mediapath Wave In.</summary>
        public const ushort MediapathWaveIn = 301;
    }

    /// <summary>MMREG product IDs assigned to Sni.</summary>
    public static class Sni
    {
        /// <summary>MMREG product ID for ACM G721.</summary>
        public const ushort AcmG721 = 1;
    }

    /// <summary>MMREG product IDs assigned to Emu.</summary>
    public static class Emu
    {
        /// <summary>MMREG product ID for Aps Synth.</summary>
        public const ushort ApsSynth = 1;

        /// <summary>MMREG product ID for Aps MIDI In.</summary>
        public const ushort ApsMidiIn = 2;

        /// <summary>MMREG product ID for Aps MIDI Out.</summary>
        public const ushort ApsMidiOut = 3;

        /// <summary>MMREG product ID for Aps Wave In.</summary>
        public const ushort ApsWaveIn = 4;

        /// <summary>MMREG product ID for Aps Wave Out.</summary>
        public const ushort ApsWaveOut = 5;
    }

    /// <summary>MMREG product IDs assigned to Artisoft.</summary>
    public static class Artisoft
    {
        /// <summary>MMREG product ID for Sb Wave In.</summary>
        public const ushort SbWaveIn = 1;

        /// <summary>MMREG product ID for Sb Wave Out.</summary>
        public const ushort SbWaveOut = 2;
    }

    /// <summary>MMREG product IDs assigned to Turtle Beach.</summary>
    public static class TurtleBeach
    {
        /// <summary>MMREG product ID for Tropez Wave In.</summary>
        public const ushort TropezWaveIn = 37;

        /// <summary>MMREG product ID for Tropez Wave Out.</summary>
        public const ushort TropezWaveOut = 38;

        /// <summary>MMREG product ID for Tropez Aux1.</summary>
        public const ushort TropezAux1 = 39;

        /// <summary>MMREG product ID for Tropez Aux2.</summary>
        public const ushort TropezAux2 = 40;

        /// <summary>MMREG product ID for Tropez Line.</summary>
        public const ushort TropezLine = 41;
    }

    /// <summary>MMREG product IDs assigned to Ibm.</summary>
    public static class Ibm
    {
        /// <summary>MMREG product ID for Mmotion Wave auxiliary.</summary>
        public const ushort MmotionWaveAux = 1;

        /// <summary>MMREG product ID for Mmotion Wave Out.</summary>
        public const ushort MmotionWaveOut = 2;

        /// <summary>MMREG product ID for Mmotion Wave In.</summary>
        public const ushort MmotionWaveIn = 3;

        /// <summary>MMREG product ID for Pcmcia Wave In.</summary>
        public const ushort PcmciaWaveIn = 11;

        /// <summary>MMREG product ID for Pcmcia Wave Out.</summary>
        public const ushort PcmciaWaveOut = 12;

        /// <summary>MMREG product ID for Pcmcia Synth.</summary>
        public const ushort PcmciaSynth = 13;

        /// <summary>MMREG product ID for Pcmcia MIDI In.</summary>
        public const ushort PcmciaMidiIn = 14;

        /// <summary>MMREG product ID for Pcmcia MIDI Out.</summary>
        public const ushort PcmciaMidiOut = 15;

        /// <summary>MMREG product ID for Pcmcia auxiliary.</summary>
        public const ushort PcmciaAux = 16;

        /// <summary>MMREG product ID for Thinkpad200.</summary>
        public const ushort Thinkpad200 = 17;

        /// <summary>MMREG product ID for Mwave Wave In.</summary>
        public const ushort MwaveWaveIn = 18;

        /// <summary>MMREG product ID for Mwave Wave Out.</summary>
        public const ushort MwaveWaveOut = 19;

        /// <summary>MMREG product ID for Mwave Mixer.</summary>
        public const ushort MwaveMixer = 20;

        /// <summary>MMREG product ID for Mwave MIDI In.</summary>
        public const ushort MwaveMidiIn = 21;

        /// <summary>MMREG product ID for Mwave MIDI Out.</summary>
        public const ushort MwaveMidiOut = 22;

        /// <summary>MMREG product ID for Mwave auxiliary.</summary>
        public const ushort MwaveAux = 23;

        /// <summary>MMREG product ID for Wc MIDI Out.</summary>
        public const ushort WcMidiOut = 30;

        /// <summary>MMREG product ID for Wc Wave Out.</summary>
        public const ushort WcWaveOut = 31;

        /// <summary>MMREG product ID for Wc Mixer Out.</summary>
        public const ushort WcMixerOut = 33;
    }

    /// <summary>MMREG product IDs assigned to Vocaltec.</summary>
    public static class Vocaltec
    {
        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 1;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 2;
    }

    /// <summary>MMREG product IDs assigned to Roland.</summary>
    public static class Roland
    {
        /// <summary>MMREG product ID for Rap10Midi Out.</summary>
        public const ushort Rap10MidiOut = 10;

        /// <summary>MMREG product ID for Rap10Midi In.</summary>
        public const ushort Rap10MidiIn = 11;

        /// <summary>MMREG product ID for Rap10Synth.</summary>
        public const ushort Rap10Synth = 12;

        /// <summary>MMREG product ID for Rap10Wave Out.</summary>
        public const ushort Rap10WaveOut = 13;

        /// <summary>MMREG product ID for Rap10Wave In.</summary>
        public const ushort Rap10WaveIn = 14;

        /// <summary>MMREG product ID for Mpu401Midi Out.</summary>
        public const ushort Mpu401MidiOut = 15;

        /// <summary>MMREG product ID for Mpu401Midi In.</summary>
        public const ushort Mpu401MidiIn = 16;

        /// <summary>MMREG product ID for Smpu MIDI Out A.</summary>
        public const ushort SmpuMidiOutA = 17;

        /// <summary>MMREG product ID for Smpu MIDI Out B.</summary>
        public const ushort SmpuMidiOutB = 18;

        /// <summary>MMREG product ID for Smpu MIDI In A.</summary>
        public const ushort SmpuMidiInA = 19;

        /// <summary>MMREG product ID for Smpu MIDI In B.</summary>
        public const ushort SmpuMidiInB = 20;

        /// <summary>MMREG product ID for Sc7Midi Out.</summary>
        public const ushort Sc7MidiOut = 21;

        /// <summary>MMREG product ID for Sc7Midi In.</summary>
        public const ushort Sc7MidiIn = 22;

        /// <summary>MMREG product ID for Serial MIDI Out.</summary>
        public const ushort SerialMidiOut = 23;

        /// <summary>MMREG product ID for Serial MIDI In.</summary>
        public const ushort SerialMidiIn = 24;

        /// <summary>MMREG product ID for Scp MIDI Out.</summary>
        public const ushort ScpMidiOut = 38;

        /// <summary>MMREG product ID for Scp MIDI In.</summary>
        public const ushort ScpMidiIn = 39;

        /// <summary>MMREG product ID for Scp Wave Out.</summary>
        public const ushort ScpWaveOut = 40;

        /// <summary>MMREG product ID for Scp Wave In.</summary>
        public const ushort ScpWaveIn = 41;

        /// <summary>MMREG product ID for Scp Mixer.</summary>
        public const ushort ScpMixer = 42;

        /// <summary>MMREG product ID for Scp auxiliary.</summary>
        public const ushort ScpAux = 48;
    }

    /// <summary>MMREG product IDs assigned to Dsp Solutions.</summary>
    public static class DspSolutions
    {
        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 1;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 2;

        /// <summary>MMREG product ID for Synth.</summary>
        public const ushort Synth = 3;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = 4;
    }

    /// <summary>MMREG product IDs assigned to Nec.</summary>
    public static class Nec
    {
        /// <summary>MMREG product ID for Nec7386Synth.</summary>
        public const ushort Nec7386Synth = 5;

        /// <summary>MMREG product ID for Nec7386Wave Out.</summary>
        public const ushort Nec7386WaveOut = 6;

        /// <summary>MMREG product ID for Nec7386Wave In.</summary>
        public const ushort Nec7386WaveIn = 7;

        /// <summary>MMREG product ID for Nec26Synth.</summary>
        public const ushort Nec26Synth = 9;

        /// <summary>MMREG product ID for Mpu401Midi Out.</summary>
        public const ushort Mpu401MidiOut = 10;

        /// <summary>MMREG product ID for Mpu401Midi In.</summary>
        public const ushort Mpu401MidiIn = 11;

        /// <summary>MMREG product ID for Joystick.</summary>
        public const ushort Joystick = 12;
    }

    /// <summary>MMREG product IDs assigned to Wang Labs.</summary>
    public static class WangLabs
    {
        /// <summary>MMREG product ID for Wave In1.</summary>
        public const ushort WaveIn1 = 1;

        /// <summary>MMREG product ID for Wave Out1.</summary>
        public const ushort WaveOut1 = 2;
    }

    /// <summary>MMREG product IDs assigned to Tandy.</summary>
    public static class Tandy
    {
        /// <summary>MMREG product ID for Vis Wave In.</summary>
        public const ushort VisWaveIn = 1;

        /// <summary>MMREG product ID for Vis Wave Out.</summary>
        public const ushort VisWaveOut = 2;

        /// <summary>MMREG product ID for Vis Bios Synth.</summary>
        public const ushort VisBiosSynth = 3;

        /// <summary>MMREG product ID for Sens Mma Wave In.</summary>
        public const ushort SensMmaWaveIn = 4;

        /// <summary>MMREG product ID for Sens Mma Wave Out.</summary>
        public const ushort SensMmaWaveOut = 5;

        /// <summary>MMREG product ID for Sens Mma MIDI In.</summary>
        public const ushort SensMmaMidiIn = 6;

        /// <summary>MMREG product ID for Sens Mma MIDI Out.</summary>
        public const ushort SensMmaMidiOut = 7;

        /// <summary>MMREG product ID for Sens Vis Wave Out.</summary>
        public const ushort SensVisWaveOut = 8;

        /// <summary>MMREG product ID for Pssj Wave In.</summary>
        public const ushort PssjWaveIn = 9;

        /// <summary>MMREG product ID for Pssj Wave Out.</summary>
        public const ushort PssjWaveOut = 10;
    }

    /// <summary>MMREG product IDs assigned to Antex.</summary>
    public static class Antex
    {
        /// <summary>MMREG product ID for Sx12Wave In.</summary>
        public const ushort Sx12WaveIn = 1;

        /// <summary>MMREG product ID for Sx12Wave Out.</summary>
        public const ushort Sx12WaveOut = 2;

        /// <summary>MMREG product ID for Sx15Wave In.</summary>
        public const ushort Sx15WaveIn = 3;

        /// <summary>MMREG product ID for Sx15Wave Out.</summary>
        public const ushort Sx15WaveOut = 4;

        /// <summary>MMREG product ID for Vp625Wave In.</summary>
        public const ushort Vp625WaveIn = 5;

        /// <summary>MMREG product ID for Vp625Wave Out.</summary>
        public const ushort Vp625WaveOut = 6;

        /// <summary>MMREG product ID for Audioport22Wave In.</summary>
        public const ushort Audioport22WaveIn = 7;

        /// <summary>MMREG product ID for Audioport22Wave Out.</summary>
        public const ushort Audioport22WaveOut = 8;

        /// <summary>MMREG product ID for Audioport22Feedthru.</summary>
        public const ushort Audioport22Feedthru = 9;
    }

    /// <summary>MMREG product IDs assigned to Intel.</summary>
    public static class Intel
    {
        /// <summary>MMREG product ID for Intelopd Wave In.</summary>
        public const ushort IntelopdWaveIn = 1;

        /// <summary>MMREG product ID for Intelopd Wave Out.</summary>
        public const ushort IntelopdWaveOut = 101;

        /// <summary>MMREG product ID for Intelopd auxiliary.</summary>
        public const ushort IntelopdAux = 401;

        /// <summary>MMREG product ID for Nsp Modem Line In.</summary>
        public const ushort NspModemLineIn = 501;

        /// <summary>MMREG product ID for Nsp Modem Line Out.</summary>
        public const ushort NspModemLineOut = 502;
    }

    /// <summary>MMREG product IDs assigned to Val.</summary>
    public static class Val
    {
        /// <summary>MMREG product ID for Microkey Ap Wave In.</summary>
        public const ushort MicrokeyApWaveIn = 1;

        /// <summary>MMREG product ID for Microkey Ap Wave Out.</summary>
        public const ushort MicrokeyApWaveOut = 2;
    }

    /// <summary>MMREG product IDs assigned to Interactive.</summary>
    public static class Interactive
    {
        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 0x45;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 0x45;
    }

    /// <summary>MMREG product IDs assigned to Yamaha.</summary>
    public static class Yamaha
    {
        /// <summary>MMREG product ID for Gss Synth.</summary>
        public const ushort GssSynth = 0x01;

        /// <summary>MMREG product ID for Gss Wave Out.</summary>
        public const ushort GssWaveOut = 0x02;

        /// <summary>MMREG product ID for Gss Wave In.</summary>
        public const ushort GssWaveIn = 0x03;

        /// <summary>MMREG product ID for Gss MIDI Out.</summary>
        public const ushort GssMidiOut = 0x04;

        /// <summary>MMREG product ID for Gss MIDI In.</summary>
        public const ushort GssMidiIn = 0x05;

        /// <summary>MMREG product ID for Gss auxiliary.</summary>
        public const ushort GssAux = 0x06;

        /// <summary>MMREG product ID for Serial MIDI Out.</summary>
        public const ushort SerialMidiOut = 0x07;

        /// <summary>MMREG product ID for Serial MIDI In.</summary>
        public const ushort SerialMidiIn = 0x08;

        /// <summary>MMREG product ID for Opl3SA Wave Out.</summary>
        public const ushort Opl3SAWaveOut = 0x10;

        /// <summary>MMREG product ID for Opl3SA Wave In.</summary>
        public const ushort Opl3SAWaveIn = 0x11;

        /// <summary>MMREG product ID for Opl3SA Fm Synth.</summary>
        public const ushort Opl3SAFmSynth = 0x12;

        /// <summary>MMREG product ID for Opl3SAY Synth.</summary>
        public const ushort Opl3SAYSynth = 0x13;

        /// <summary>MMREG product ID for Opl3SA MIDI Out.</summary>
        public const ushort Opl3SAMidiOut = 0x14;

        /// <summary>MMREG product ID for Opl3SA MIDI In.</summary>
        public const ushort Opl3SAMidiIn = 0x15;

        /// <summary>MMREG product ID for Opl3SA Mixer.</summary>
        public const ushort Opl3SAMixer = 0x17;

        /// <summary>MMREG product ID for Opl3SA Joystick.</summary>
        public const ushort Opl3SAJoystick = 0x18;

        /// <summary>MMREG product ID for Ymf724Leg MIDI Out.</summary>
        public const ushort Ymf724LegMidiOut = 0x19;

        /// <summary>MMREG product ID for Ymf724Leg MIDI In.</summary>
        public const ushort Ymf724LegMidiIn = 0x1A;

        /// <summary>MMREG product ID for Ymf724Wave Out.</summary>
        public const ushort Ymf724WaveOut = 0x1B;

        /// <summary>MMREG product ID for Ymf724Wave In.</summary>
        public const ushort Ymf724WaveIn = 0x1C;

        /// <summary>MMREG product ID for Ymf724Midi Out.</summary>
        public const ushort Ymf724MidiOut = 0x1D;

        /// <summary>MMREG product ID for Ymf724Aux.</summary>
        public const ushort Ymf724Aux = 0x1E;

        /// <summary>MMREG product ID for Ymf724Mixer.</summary>
        public const ushort Ymf724Mixer = 0x1F;

        /// <summary>MMREG product ID for Ymf724Leg Fm Synth.</summary>
        public const ushort Ymf724LegFmSynth = 0x20;

        /// <summary>MMREG product ID for Ymf724Leg Mixer.</summary>
        public const ushort Ymf724LegMixer = 0x21;

        /// <summary>MMREG product ID for Sxg MIDI Out.</summary>
        public const ushort SxgMidiOut = 0x22;

        /// <summary>MMREG product ID for Sxg Wave Out.</summary>
        public const ushort SxgWaveOut = 0x23;

        /// <summary>MMREG product ID for Sxg Mixer.</summary>
        public const ushort SxgMixer = 0x24;

        /// <summary>MMREG product ID for Acxg Wave In.</summary>
        public const ushort AcxgWaveIn = 0x25;

        /// <summary>MMREG product ID for Acxg Wave Out.</summary>
        public const ushort AcxgWaveOut = 0x26;

        /// <summary>MMREG product ID for Acxg MIDI Out.</summary>
        public const ushort AcxgMidiOut = 0x27;

        /// <summary>MMREG product ID for Acxg Mixer.</summary>
        public const ushort AcxgMixer = 0x28;

        /// <summary>MMREG product ID for Acxg auxiliary.</summary>
        public const ushort AcxgAux = 0x29;
    }

    /// <summary>MMREG product IDs assigned to Everex.</summary>
    public static class Everex
    {
        /// <summary>MMREG product ID for Carrier.</summary>
        public const ushort Carrier = 1;
    }

    /// <summary>MMREG product IDs assigned to Echo.</summary>
    public static class Echo
    {
        /// <summary>MMREG product ID for Synth.</summary>
        public const ushort Synth = 1;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 2;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 3;

        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = 4;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = 5;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = 6;
    }

    /// <summary>MMREG product IDs assigned to Sierra.</summary>
    public static class Sierra
    {
        /// <summary>MMREG product ID for Aria MIDI Out.</summary>
        public const ushort AriaMidiOut = 0x14;

        /// <summary>MMREG product ID for Aria MIDI In.</summary>
        public const ushort AriaMidiIn = 0x15;

        /// <summary>MMREG product ID for Aria Synth.</summary>
        public const ushort AriaSynth = 0x16;

        /// <summary>MMREG product ID for Aria Wave Out.</summary>
        public const ushort AriaWaveOut = 0x17;

        /// <summary>MMREG product ID for Aria Wave In.</summary>
        public const ushort AriaWaveIn = 0x18;

        /// <summary>MMREG product ID for Aria auxiliary.</summary>
        public const ushort AriaAux = 0x19;

        /// <summary>MMREG product ID for Aria Aux2.</summary>
        public const ushort AriaAux2 = 0x20;

        /// <summary>MMREG product ID for Quartet Wave In.</summary>
        public const ushort QuartetWaveIn = 0x50;

        /// <summary>MMREG product ID for Quartet Wave Out.</summary>
        public const ushort QuartetWaveOut = 0x51;

        /// <summary>MMREG product ID for Quartet MIDI In.</summary>
        public const ushort QuartetMidiIn = 0x52;

        /// <summary>MMREG product ID for Quartet MIDI Out.</summary>
        public const ushort QuartetMidiOut = 0x53;

        /// <summary>MMREG product ID for Quartet Synth.</summary>
        public const ushort QuartetSynth = 0x54;

        /// <summary>MMREG product ID for Quartet auxiliary Cd.</summary>
        public const ushort QuartetAuxCd = 0x55;

        /// <summary>MMREG product ID for Quartet auxiliary Line.</summary>
        public const ushort QuartetAuxLine = 0x56;

        /// <summary>MMREG product ID for Quartet auxiliary Modem.</summary>
        public const ushort QuartetAuxModem = 0x57;

        /// <summary>MMREG product ID for Quartet Mixer.</summary>
        public const ushort QuartetMixer = 0x58;
    }

    /// <summary>MMREG product IDs assigned to Cat.</summary>
    public static class Cat
    {
        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 1;
    }

    /// <summary>MMREG product IDs assigned to Dsp Group.</summary>
    public static class DspGroup
    {
        /// <summary>MMREG product ID for True Speech.</summary>
        public const ushort TrueSpeech = 1;
    }

    /// <summary>MMREG product IDs assigned to Melabs.</summary>
    public static class Melabs
    {
        /// <summary>MMREG product ID for Midi2Go.</summary>
        public const ushort Midi2Go = 1;
    }

    /// <summary>MMREG product IDs assigned to Ess.</summary>
    public static class Ess
    {
        /// <summary>MMREG product ID for Am Wave Out.</summary>
        public const ushort AmWaveOut = 0x01;

        /// <summary>MMREG product ID for Am Wave In.</summary>
        public const ushort AmWaveIn = 0x02;

        /// <summary>MMREG product ID for Am auxiliary.</summary>
        public const ushort AmAux = 0x03;

        /// <summary>MMREG product ID for Am Synth.</summary>
        public const ushort AmSynth = 0x04;

        /// <summary>MMREG product ID for Am MIDI Out.</summary>
        public const ushort AmMidiOut = 0x05;

        /// <summary>MMREG product ID for Am MIDI In.</summary>
        public const ushort AmMidiIn = 0x06;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 0x07;

        /// <summary>MMREG product ID for auxiliary Cd.</summary>
        public const ushort AuxCd = 0x08;

        /// <summary>MMREG product ID for Mpu401Midi Out.</summary>
        public const ushort Mpu401MidiOut = 0x09;

        /// <summary>MMREG product ID for Mpu401Midi In.</summary>
        public const ushort Mpu401MidiIn = 0x0A;

        /// <summary>MMREG product ID for Es488Wave Out.</summary>
        public const ushort Es488WaveOut = 0x10;

        /// <summary>MMREG product ID for Es488Wave In.</summary>
        public const ushort Es488WaveIn = 0x11;

        /// <summary>MMREG product ID for Es488Mixer.</summary>
        public const ushort Es488Mixer = 0x12;

        /// <summary>MMREG product ID for Es688Wave Out.</summary>
        public const ushort Es688WaveOut = 0x13;

        /// <summary>MMREG product ID for Es688Wave In.</summary>
        public const ushort Es688WaveIn = 0x14;

        /// <summary>MMREG product ID for Es688Mixer.</summary>
        public const ushort Es688Mixer = 0x15;

        /// <summary>MMREG product ID for Es1488Wave Out.</summary>
        public const ushort Es1488WaveOut = 0x16;

        /// <summary>MMREG product ID for Es1488Wave In.</summary>
        public const ushort Es1488WaveIn = 0x17;

        /// <summary>MMREG product ID for Es1488Mixer.</summary>
        public const ushort Es1488Mixer = 0x18;

        /// <summary>MMREG product ID for Es1688Wave Out.</summary>
        public const ushort Es1688WaveOut = 0x19;

        /// <summary>MMREG product ID for Es1688Wave In.</summary>
        public const ushort Es1688WaveIn = 0x1A;

        /// <summary>MMREG product ID for Es1688Mixer.</summary>
        public const ushort Es1688Mixer = 0x1B;

        /// <summary>MMREG product ID for Es1788Wave Out.</summary>
        public const ushort Es1788WaveOut = 0x1C;

        /// <summary>MMREG product ID for Es1788Wave In.</summary>
        public const ushort Es1788WaveIn = 0x1D;

        /// <summary>MMREG product ID for Es1788Mixer.</summary>
        public const ushort Es1788Mixer = 0x1E;

        /// <summary>MMREG product ID for Es1888Wave Out.</summary>
        public const ushort Es1888WaveOut = 0x1F;

        /// <summary>MMREG product ID for Es1888Wave In.</summary>
        public const ushort Es1888WaveIn = 0x20;

        /// <summary>MMREG product ID for Es1888Mixer.</summary>
        public const ushort Es1888Mixer = 0x21;

        /// <summary>MMREG product ID for Es1868Wave Out.</summary>
        public const ushort Es1868WaveOut = 0x22;

        /// <summary>MMREG product ID for Es1868Wave In.</summary>
        public const ushort Es1868WaveIn = 0x23;

        /// <summary>MMREG product ID for Es1868Mixer.</summary>
        public const ushort Es1868Mixer = 0x24;

        /// <summary>MMREG product ID for Es1878Wave Out.</summary>
        public const ushort Es1878WaveOut = 0x25;

        /// <summary>MMREG product ID for Es1878Wave In.</summary>
        public const ushort Es1878WaveIn = 0x26;

        /// <summary>MMREG product ID for Es1878Mixer.</summary>
        public const ushort Es1878Mixer = 0x27;
    }

    /// <summary>MMREG product IDs assigned to Canopus.</summary>
    public static class Canopus
    {
        /// <summary>MMREG product ID for ACM Dvrex.</summary>
        public const ushort AcmDvrex = 1;
    }

    /// <summary>MMREG product IDs assigned to Epson.</summary>
    public static class Epson
    {
        /// <summary>MMREG product ID for Fm Snd.</summary>
        public const ushort FmSnd = 1;
    }

    /// <summary>MMREG product IDs assigned to Truevision.</summary>
    public static class Truevision
    {
        /// <summary>MMREG product ID for Wave In1.</summary>
        public const ushort WaveIn1 = 1;

        /// <summary>MMREG product ID for Wave Out1.</summary>
        public const ushort WaveOut1 = 2;
    }

    /// <summary>MMREG product IDs assigned to Aztech.</summary>
    public static class Aztech
    {
        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = 3;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = 4;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 17;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 18;

        /// <summary>MMREG product ID for Fm Synth.</summary>
        public const ushort FmSynth = 20;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 21;

        /// <summary>MMREG product ID for Pro16Wave In.</summary>
        public const ushort Pro16WaveIn = 33;

        /// <summary>MMREG product ID for Pro16Wave Out.</summary>
        public const ushort Pro16WaveOut = 34;

        /// <summary>MMREG product ID for Pro16Fm Synth.</summary>
        public const ushort Pro16FmSynth = 38;

        /// <summary>MMREG product ID for Dsp16Wave In.</summary>
        public const ushort Dsp16WaveIn = 65;

        /// <summary>MMREG product ID for Dsp16Wave Out.</summary>
        public const ushort Dsp16WaveOut = 66;

        /// <summary>MMREG product ID for Dsp16Fm Synth.</summary>
        public const ushort Dsp16FmSynth = 68;

        /// <summary>MMREG product ID for Dsp16Wave Synth.</summary>
        public const ushort Dsp16WaveSynth = 70;

        /// <summary>MMREG product ID for Nova16Wave In.</summary>
        public const ushort Nova16WaveIn = 71;

        /// <summary>MMREG product ID for Nova16Wave Out.</summary>
        public const ushort Nova16WaveOut = 72;

        /// <summary>MMREG product ID for Nova16Mixer.</summary>
        public const ushort Nova16Mixer = 73;

        /// <summary>MMREG product ID for Wash16Wave In.</summary>
        public const ushort Wash16WaveIn = 74;

        /// <summary>MMREG product ID for Wash16Wave Out.</summary>
        public const ushort Wash16WaveOut = 75;

        /// <summary>MMREG product ID for Wash16Mixer.</summary>
        public const ushort Wash16Mixer = 76;

        /// <summary>MMREG product ID for auxiliary Cd.</summary>
        public const ushort AuxCd = 401;

        /// <summary>MMREG product ID for auxiliary Line.</summary>
        public const ushort AuxLine = 402;

        /// <summary>MMREG product ID for auxiliary Mic.</summary>
        public const ushort AuxMic = 403;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = 404;
    }

    /// <summary>MMREG product IDs assigned to Videologic.</summary>
    public static class Videologic
    {
        /// <summary>MMREG product ID for Ms Wave In.</summary>
        public const ushort MsWaveIn = 1;

        /// <summary>MMREG product ID for Ms Wave Out.</summary>
        public const ushort MsWaveOut = 2;
    }

    /// <summary>MMREG product IDs assigned to Korg.</summary>
    public static class Korg
    {
        /// <summary>MMREG product ID for Pcif MIDI Out.</summary>
        public const ushort PcifMidiOut = 1;

        /// <summary>MMREG product ID for Pcif MIDI In.</summary>
        public const ushort PcifMidiIn = 2;

        /// <summary>MMREG product ID for Korg1212Io Ms Wave In.</summary>
        public const ushort Korg1212IoMsWaveIn = 3;

        /// <summary>MMREG product ID for Korg1212Io Ms Wave Out.</summary>
        public const ushort Korg1212IoMsWaveOut = 4;
    }

    /// <summary>MMREG product IDs assigned to Apt.</summary>
    public static class Apt
    {
        /// <summary>MMREG product ID for Ace100Cd.</summary>
        public const ushort Ace100Cd = 1;
    }

    /// <summary>MMREG product IDs assigned to Ics.</summary>
    public static class Ics
    {
        /// <summary>MMREG product ID for Wavedeck Wave Out.</summary>
        public const ushort WavedeckWaveOut = 1;

        /// <summary>MMREG product ID for Wavedeck Wave In.</summary>
        public const ushort WavedeckWaveIn = 2;

        /// <summary>MMREG product ID for Wavedeck Mixer.</summary>
        public const ushort WavedeckMixer = 3;

        /// <summary>MMREG product ID for Wavedeck auxiliary.</summary>
        public const ushort WavedeckAux = 4;

        /// <summary>MMREG product ID for Wavedeck Synth.</summary>
        public const ushort WavedeckSynth = 5;

        /// <summary>MMREG product ID for Wavedec Sb Wave Out.</summary>
        public const ushort WavedecSbWaveOut = 6;

        /// <summary>MMREG product ID for Wavedec Sb Wave In.</summary>
        public const ushort WavedecSbWaveIn = 7;

        /// <summary>MMREG product ID for Wavedec Sb Fm MIDI Out.</summary>
        public const ushort WavedecSbFmMidiOut = 8;

        /// <summary>MMREG product ID for Wavedec Sb Mpu401Midi Out.</summary>
        public const ushort WavedecSbMpu401MidiOut = 9;

        /// <summary>MMREG product ID for Wavedec Sb Mpu401Midi In.</summary>
        public const ushort WavedecSbMpu401MidiIn = 10;

        /// <summary>MMREG product ID for Wavedec Sb Mixer.</summary>
        public const ushort WavedecSbMixer = 11;

        /// <summary>MMREG product ID for Wavedec Sb auxiliary.</summary>
        public const ushort WavedecSbAux = 12;

        /// <summary>MMREG product ID for Ics2115Lite MIDI Out.</summary>
        public const ushort Ics2115LiteMidiOut = 13;

        /// <summary>MMREG product ID for Ics2120Lite MIDI Out.</summary>
        public const ushort Ics2120LiteMidiOut = 14;
    }

    /// <summary>MMREG product IDs assigned to Iterated Sys.</summary>
    public static class IteratedSys
    {
        /// <summary>MMREG product ID for Fuf Codec.</summary>
        public const ushort FufCodec = 1;
    }

    /// <summary>MMREG product IDs assigned to Metheus.</summary>
    public static class Metheus
    {
        /// <summary>MMREG product ID for Zipper.</summary>
        public const ushort Zipper = 1;
    }

    /// <summary>MMREG product IDs assigned to Winnov.</summary>
    public static class Winnov
    {
        /// <summary>MMREG product ID for Caviar Wave In.</summary>
        public const ushort CaviarWaveIn = 1;

        /// <summary>MMREG product ID for Caviar Wave Out.</summary>
        public const ushort CaviarWaveOut = 2;

        /// <summary>MMREG product ID for Caviar Vidc.</summary>
        public const ushort CaviarVidc = 3;

        /// <summary>MMREG product ID for Caviar Champagne.</summary>
        public const ushort CaviarChampagne = 4;

        /// <summary>MMREG product ID for Caviar Yuv8.</summary>
        public const ushort CaviarYuv8 = 5;
    }

    /// <summary>MMREG product IDs assigned to Ncr.</summary>
    public static class Ncr
    {
        /// <summary>MMREG product ID for Ba Wave In.</summary>
        public const ushort BaWaveIn = 1;

        /// <summary>MMREG product ID for Ba Wave Out.</summary>
        public const ushort BaWaveOut = 2;

        /// <summary>MMREG product ID for Ba Synth.</summary>
        public const ushort BaSynth = 3;

        /// <summary>MMREG product ID for Ba auxiliary.</summary>
        public const ushort BaAux = 4;

        /// <summary>MMREG product ID for Ba Mixer.</summary>
        public const ushort BaMixer = 5;
    }

    /// <summary>MMREG product IDs assigned to Ast.</summary>
    public static class Ast
    {
        /// <summary>MMREG product ID for Modem Wave Wave In.</summary>
        public const ushort ModemWaveWaveIn = 13;

        /// <summary>MMREG product ID for Modem Wave Wave Out.</summary>
        public const ushort ModemWaveWaveOut = 14;
    }

    /// <summary>MMREG product IDs assigned to Willow Pond.</summary>
    public static class WillowPond
    {
        /// <summary>MMREG product ID for Fm Synth Stereo.</summary>
        public const ushort FmSynthStereo = 20;

        /// <summary>MMREG product ID for Mpu401.</summary>
        public const ushort Mpu401 = 21;

        /// <summary>MMREG product ID for Sndport Wave In.</summary>
        public const ushort SndportWaveIn = 100;

        /// <summary>MMREG product ID for Sndport Wave Out.</summary>
        public const ushort SndportWaveOut = 101;

        /// <summary>MMREG product ID for Sndport Mixer.</summary>
        public const ushort SndportMixer = 102;

        /// <summary>MMREG product ID for Sndport auxiliary.</summary>
        public const ushort SndportAux = 103;

        /// <summary>MMREG product ID for Ph Wave In.</summary>
        public const ushort PhWaveIn = 104;

        /// <summary>MMREG product ID for Ph Wave Out.</summary>
        public const ushort PhWaveOut = 105;

        /// <summary>MMREG product ID for Ph Mixer.</summary>
        public const ushort PhMixer = 106;

        /// <summary>MMREG product ID for Ph auxiliary.</summary>
        public const ushort PhAux = 107;

        /// <summary>MMREG product ID for Sndcomm Wave In.</summary>
        public const ushort SndcommWaveIn = 108;

        /// <summary>MMREG product ID for Sndcomm Wave Out.</summary>
        public const ushort SndcommWaveOut = 109;

        /// <summary>MMREG product ID for Sndcomm Mixer.</summary>
        public const ushort SndcommMixer = 110;

        /// <summary>MMREG product ID for Sndcomm auxiliary.</summary>
        public const ushort SndcommAux = 111;

        /// <summary>MMREG product ID for Generic Wave In.</summary>
        public const ushort GenericWaveIn = 112;

        /// <summary>MMREG product ID for Generic Wave Out.</summary>
        public const ushort GenericWaveOut = 113;

        /// <summary>MMREG product ID for Generic Mixer.</summary>
        public const ushort GenericMixer = 114;

        /// <summary>MMREG product ID for Generic auxiliary.</summary>
        public const ushort GenericAux = 115;
    }

    /// <summary>MMREG product IDs assigned to Vitec.</summary>
    public static class Vitec
    {
        /// <summary>MMREG product ID for V Maker.</summary>
        public const ushort VMaker = 1;

        /// <summary>MMREG product ID for V Mpro.</summary>
        public const ushort VMpro = 2;
    }

    /// <summary>MMREG product IDs assigned to Moscom.</summary>
    public static class Moscom
    {
        /// <summary>MMREG product ID for Vpc2400In.</summary>
        public const ushort Vpc2400In = 1;

        /// <summary>MMREG product ID for Vpc2400Out.</summary>
        public const ushort Vpc2400Out = 2;
    }

    /// <summary>MMREG product IDs assigned to Silicon Soft.</summary>
    public static class SiliconSoft
    {
        /// <summary>MMREG product ID for Sc1Wave In.</summary>
        public const ushort Sc1WaveIn = 1;

        /// <summary>MMREG product ID for Sc1Wave Out.</summary>
        public const ushort Sc1WaveOut = 2;

        /// <summary>MMREG product ID for Sc2Wave In.</summary>
        public const ushort Sc2WaveIn = 3;

        /// <summary>MMREG product ID for Sc2Wave Out.</summary>
        public const ushort Sc2WaveOut = 4;

        /// <summary>MMREG product ID for Sound Jr2Wave Out.</summary>
        public const ushort SoundJr2WaveOut = 5;

        /// <summary>MMREG product ID for Sound Jr2Pr Wave In.</summary>
        public const ushort SoundJr2PrWaveIn = 6;

        /// <summary>MMREG product ID for Sound Jr2Pr Wave Out.</summary>
        public const ushort SoundJr2PrWaveOut = 7;

        /// <summary>MMREG product ID for Sound Jr3Wave Out.</summary>
        public const ushort SoundJr3WaveOut = 8;
    }

    /// <summary>MMREG product IDs assigned to Terra Tec.</summary>
    public static class TerraTec
    {
        /// <summary>MMREG product ID for Tews Wave In.</summary>
        public const ushort TewsWaveIn = 1;

        /// <summary>MMREG product ID for Tews Wave Out.</summary>
        public const ushort TewsWaveOut = 2;

        /// <summary>MMREG product ID for Tews MIDI In.</summary>
        public const ushort TewsMidiIn = 3;

        /// <summary>MMREG product ID for Tews MIDI Out.</summary>
        public const ushort TewsMidiOut = 4;

        /// <summary>MMREG product ID for Tews MIDI Synth.</summary>
        public const ushort TewsMidiSynth = 5;

        /// <summary>MMREG product ID for Tews MIDI Monitor.</summary>
        public const ushort TewsMidiMonitor = 6;

        /// <summary>MMREG product ID for Tews V MIDI In.</summary>
        public const ushort TewsVMidiIn = 7;

        /// <summary>MMREG product ID for Tews V MIDI Out.</summary>
        public const ushort TewsVMidiOut = 8;

        /// <summary>MMREG product ID for Tews auxiliary.</summary>
        public const ushort TewsAux = 9;

        /// <summary>MMREG product ID for Tews Mixer.</summary>
        public const ushort TewsMixer = 10;
    }

    /// <summary>MMREG product IDs assigned to Media Sonic.</summary>
    public static class MediaSonic
    {
        /// <summary>MMREG product ID for ACM G723.</summary>
        public const ushort AcmG723 = 1;

        /// <summary>MMREG product ID for Icom.</summary>
        public const ushort Icom = 2;

        /// <summary>MMREG product ID for Icom Wave In.</summary>
        public const ushort IcomWaveIn = 3;

        /// <summary>MMREG product ID for Icom Wave Out.</summary>
        public const ushort IcomWaveOut = 4;

        /// <summary>MMREG product ID for Icom Mixer.</summary>
        public const ushort IcomMixer = 5;

        /// <summary>MMREG product ID for Icom auxiliary.</summary>
        public const ushort IcomAux = 6;

        /// <summary>MMREG product ID for Icom Line.</summary>
        public const ushort IcomLine = 7;
    }

    /// <summary>MMREG product IDs assigned to Sanyo.</summary>
    public static class Sanyo
    {
        /// <summary>MMREG product ID for ACM Ld ADPCM.</summary>
        public const ushort AcmLdAdpcm = 1;
    }

    /// <summary>MMREG product IDs assigned to Ahead.</summary>
    public static class Ahead
    {
        /// <summary>MMREG product ID for Multi Sound.</summary>
        public const ushort MultiSound = 1;

        /// <summary>MMREG product ID for Sound Blaster.</summary>
        public const ushort SoundBlaster = 2;

        /// <summary>MMREG product ID for Pro Audio.</summary>
        public const ushort ProAudio = 3;

        /// <summary>MMREG product ID for Generic.</summary>
        public const ushort Generic = 4;
    }

    /// <summary>MMREG product IDs assigned to Olivetti.</summary>
    public static class Olivetti
    {
        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 1;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 2;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 3;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = 4;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = 5;

        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = 6;

        /// <summary>MMREG product ID for Synth.</summary>
        public const ushort Synth = 7;

        /// <summary>MMREG product ID for Joystick.</summary>
        public const ushort Joystick = 8;

        /// <summary>MMREG product ID for ACM Gsm.</summary>
        public const ushort AcmGsm = 9;

        /// <summary>MMREG product ID for ACM ADPCM.</summary>
        public const ushort AcmAdpcm = 10;

        /// <summary>MMREG product ID for ACM Celp.</summary>
        public const ushort AcmCelp = 11;

        /// <summary>MMREG product ID for ACM Sbc.</summary>
        public const ushort AcmSbc = 12;

        /// <summary>MMREG product ID for ACM Opr.</summary>
        public const ushort AcmOpr = 13;
    }

    /// <summary>MMREG product IDs assigned to Io Magic.</summary>
    public static class IoMagic
    {
        /// <summary>MMREG product ID for Tempo Wave Out.</summary>
        public const ushort TempoWaveOut = 1;

        /// <summary>MMREG product ID for Tempo Wave In.</summary>
        public const ushort TempoWaveIn = 2;

        /// <summary>MMREG product ID for Tempo Synth.</summary>
        public const ushort TempoSynth = 3;

        /// <summary>MMREG product ID for Tempo MIDI Out.</summary>
        public const ushort TempoMidiOut = 4;

        /// <summary>MMREG product ID for Tempo Mxd Out.</summary>
        public const ushort TempoMxdOut = 5;

        /// <summary>MMREG product ID for Tempo auxiliary Out.</summary>
        public const ushort TempoAuxOut = 6;
    }

    /// <summary>MMREG product IDs assigned to Matsushita.</summary>
    public static class Matsushita
    {
        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 1;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 2;

        /// <summary>MMREG product ID for Fm Synth Stereo.</summary>
        public const ushort FmSynthStereo = 3;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 4;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = 5;
    }

    /// <summary>MMREG product IDs assigned to New Media.</summary>
    public static class NewMedia
    {
        /// <summary>MMREG product ID for Wav Jammer.</summary>
        public const ushort WavJammer = 1;
    }

    /// <summary>MMREG product IDs assigned to Lyrrus.</summary>
    public static class Lyrrus
    {
        /// <summary>MMREG product ID for Bridge Guitar.</summary>
        public const ushort BridgeGuitar = 1;
    }

    /// <summary>MMREG product IDs assigned to Opti.</summary>
    public static class Opti
    {
        /// <summary>MMREG product ID for M16Fm Synth Stereo.</summary>
        public const ushort M16FmSynthStereo = 0x0001;

        /// <summary>MMREG product ID for M16Midi In.</summary>
        public const ushort M16MidiIn = 0x0002;

        /// <summary>MMREG product ID for M16Midi Out.</summary>
        public const ushort M16MidiOut = 0x0003;

        /// <summary>MMREG product ID for M16Wave In.</summary>
        public const ushort M16WaveIn = 0x0004;

        /// <summary>MMREG product ID for M16Wave Out.</summary>
        public const ushort M16WaveOut = 0x0005;

        /// <summary>MMREG product ID for M16Mixer.</summary>
        public const ushort M16Mixer = 0x0006;

        /// <summary>MMREG product ID for M16Aux.</summary>
        public const ushort M16Aux = 0x0007;

        /// <summary>MMREG product ID for P16Fm Synth Stereo.</summary>
        public const ushort P16FmSynthStereo = 0x0010;

        /// <summary>MMREG product ID for P16Midi In.</summary>
        public const ushort P16MidiIn = 0x0011;

        /// <summary>MMREG product ID for P16Midi Out.</summary>
        public const ushort P16MidiOut = 0x0012;

        /// <summary>MMREG product ID for P16Wave In.</summary>
        public const ushort P16WaveIn = 0x0013;

        /// <summary>MMREG product ID for P16Wave Out.</summary>
        public const ushort P16WaveOut = 0x0014;

        /// <summary>MMREG product ID for P16Mixer.</summary>
        public const ushort P16Mixer = 0x0015;

        /// <summary>MMREG product ID for P16Aux.</summary>
        public const ushort P16Aux = 0x0016;

        /// <summary>MMREG product ID for M32Wave In.</summary>
        public const ushort M32WaveIn = 0x0020;

        /// <summary>MMREG product ID for M32Wave Out.</summary>
        public const ushort M32WaveOut = 0x0021;

        /// <summary>MMREG product ID for M32Midi In.</summary>
        public const ushort M32MidiIn = 0x0022;

        /// <summary>MMREG product ID for M32Midi Out.</summary>
        public const ushort M32MidiOut = 0x0023;

        /// <summary>MMREG product ID for M32Synth Stereo.</summary>
        public const ushort M32SynthStereo = 0x0024;

        /// <summary>MMREG product ID for M32Mixer.</summary>
        public const ushort M32Mixer = 0x0025;

        /// <summary>MMREG product ID for M32Aux.</summary>
        public const ushort M32Aux = 0x0026;
    }

    /// <summary>MMREG product IDs assigned to Compaq.</summary>
    public static class Compaq
    {
        /// <summary>MMREG product ID for Bb Wave In.</summary>
        public const ushort BbWaveIn = 1;

        /// <summary>MMREG product ID for Bb Wave Out.</summary>
        public const ushort BbWaveOut = 2;

        /// <summary>MMREG product ID for Bb Wave auxiliary.</summary>
        public const ushort BbWaveAux = 3;
    }

    /// <summary>MMREG product IDs assigned to Mptus.</summary>
    public static class Mptus
    {
        /// <summary>MMREG product ID for Sp Wave Out.</summary>
        public const ushort SpWaveOut = 1;
    }

    /// <summary>MMREG product IDs assigned to Lernout And Hauspie.</summary>
    public static class LernoutAndHauspie
    {
        /// <summary>MMREG product ID for Lh Codec ACM.</summary>
        public const ushort LhCodecAcm = 1;
    }

    /// <summary>MMREG product IDs assigned to Digital.</summary>
    public static class Digital
    {
        /// <summary>MMREG product ID for Av320Wave In.</summary>
        public const ushort Av320WaveIn = 1;

        /// <summary>MMREG product ID for Av320Wave Out.</summary>
        public const ushort Av320WaveOut = 2;

        /// <summary>MMREG product ID for ACM G723.</summary>
        public const ushort AcmG723 = 3;

        /// <summary>MMREG product ID for Icm H263.</summary>
        public const ushort IcmH263 = 4;

        /// <summary>MMREG product ID for Icm H261.</summary>
        public const ushort IcmH261 = 5;
    }

    /// <summary>MMREG product IDs assigned to Motu.</summary>
    public static class Motu
    {
        /// <summary>MMREG product ID for Mtp MIDI Out All.</summary>
        public const ushort MtpMidiOutAll = 100;

        /// <summary>MMREG product ID for Mtp MIDI In1.</summary>
        public const ushort MtpMidiIn1 = 101;

        /// <summary>MMREG product ID for Mtp MIDI Out1.</summary>
        public const ushort MtpMidiOut1 = 101;

        /// <summary>MMREG product ID for Mtp MIDI In2.</summary>
        public const ushort MtpMidiIn2 = 102;

        /// <summary>MMREG product ID for Mtp MIDI Out2.</summary>
        public const ushort MtpMidiOut2 = 102;

        /// <summary>MMREG product ID for Mtp MIDI In3.</summary>
        public const ushort MtpMidiIn3 = 103;

        /// <summary>MMREG product ID for Mtp MIDI Out3.</summary>
        public const ushort MtpMidiOut3 = 103;

        /// <summary>MMREG product ID for Mtp MIDI In4.</summary>
        public const ushort MtpMidiIn4 = 104;

        /// <summary>MMREG product ID for Mtp MIDI Out4.</summary>
        public const ushort MtpMidiOut4 = 104;

        /// <summary>MMREG product ID for Mtp MIDI In5.</summary>
        public const ushort MtpMidiIn5 = 105;

        /// <summary>MMREG product ID for Mtp MIDI Out5.</summary>
        public const ushort MtpMidiOut5 = 105;

        /// <summary>MMREG product ID for Mtp MIDI In6.</summary>
        public const ushort MtpMidiIn6 = 106;

        /// <summary>MMREG product ID for Mtp MIDI Out6.</summary>
        public const ushort MtpMidiOut6 = 106;

        /// <summary>MMREG product ID for Mtp MIDI In7.</summary>
        public const ushort MtpMidiIn7 = 107;

        /// <summary>MMREG product ID for Mtp MIDI Out7.</summary>
        public const ushort MtpMidiOut7 = 107;

        /// <summary>MMREG product ID for Mtp MIDI In8.</summary>
        public const ushort MtpMidiIn8 = 108;

        /// <summary>MMREG product ID for Mtp MIDI Out8.</summary>
        public const ushort MtpMidiOut8 = 108;

        /// <summary>MMREG product ID for Mtpii MIDI Out All.</summary>
        public const ushort MtpiiMidiOutAll = 200;

        /// <summary>MMREG product ID for Mtpii MIDI In Sync.</summary>
        public const ushort MtpiiMidiInSync = 200;

        /// <summary>MMREG product ID for Mtpii MIDI In1.</summary>
        public const ushort MtpiiMidiIn1 = 201;

        /// <summary>MMREG product ID for Mtpii MIDI Out1.</summary>
        public const ushort MtpiiMidiOut1 = 201;

        /// <summary>MMREG product ID for Mtpii MIDI In2.</summary>
        public const ushort MtpiiMidiIn2 = 202;

        /// <summary>MMREG product ID for Mtpii MIDI Out2.</summary>
        public const ushort MtpiiMidiOut2 = 202;

        /// <summary>MMREG product ID for Mtpii MIDI In3.</summary>
        public const ushort MtpiiMidiIn3 = 203;

        /// <summary>MMREG product ID for Mtpii MIDI Out3.</summary>
        public const ushort MtpiiMidiOut3 = 203;

        /// <summary>MMREG product ID for Mtpii MIDI In4.</summary>
        public const ushort MtpiiMidiIn4 = 204;

        /// <summary>MMREG product ID for Mtpii MIDI Out4.</summary>
        public const ushort MtpiiMidiOut4 = 204;

        /// <summary>MMREG product ID for Mtpii MIDI In5.</summary>
        public const ushort MtpiiMidiIn5 = 205;

        /// <summary>MMREG product ID for Mtpii MIDI Out5.</summary>
        public const ushort MtpiiMidiOut5 = 205;

        /// <summary>MMREG product ID for Mtpii MIDI In6.</summary>
        public const ushort MtpiiMidiIn6 = 206;

        /// <summary>MMREG product ID for Mtpii MIDI Out6.</summary>
        public const ushort MtpiiMidiOut6 = 206;

        /// <summary>MMREG product ID for Mtpii MIDI In7.</summary>
        public const ushort MtpiiMidiIn7 = 207;

        /// <summary>MMREG product ID for Mtpii MIDI Out7.</summary>
        public const ushort MtpiiMidiOut7 = 207;

        /// <summary>MMREG product ID for Mtpii MIDI In8.</summary>
        public const ushort MtpiiMidiIn8 = 208;

        /// <summary>MMREG product ID for Mtpii MIDI Out8.</summary>
        public const ushort MtpiiMidiOut8 = 208;

        /// <summary>MMREG product ID for Mtpii Net MIDI In1.</summary>
        public const ushort MtpiiNetMidiIn1 = 209;

        /// <summary>MMREG product ID for Mtpii Net MIDI Out1.</summary>
        public const ushort MtpiiNetMidiOut1 = 209;

        /// <summary>MMREG product ID for Mtpii Net MIDI In2.</summary>
        public const ushort MtpiiNetMidiIn2 = 210;

        /// <summary>MMREG product ID for Mtpii Net MIDI Out2.</summary>
        public const ushort MtpiiNetMidiOut2 = 210;

        /// <summary>MMREG product ID for Mtpii Net MIDI In3.</summary>
        public const ushort MtpiiNetMidiIn3 = 211;

        /// <summary>MMREG product ID for Mtpii Net MIDI Out3.</summary>
        public const ushort MtpiiNetMidiOut3 = 211;

        /// <summary>MMREG product ID for Mtpii Net MIDI In4.</summary>
        public const ushort MtpiiNetMidiIn4 = 212;

        /// <summary>MMREG product ID for Mtpii Net MIDI Out4.</summary>
        public const ushort MtpiiNetMidiOut4 = 212;

        /// <summary>MMREG product ID for Mtpii Net MIDI In5.</summary>
        public const ushort MtpiiNetMidiIn5 = 213;

        /// <summary>MMREG product ID for Mtpii Net MIDI Out5.</summary>
        public const ushort MtpiiNetMidiOut5 = 213;

        /// <summary>MMREG product ID for Mtpii Net MIDI In6.</summary>
        public const ushort MtpiiNetMidiIn6 = 214;

        /// <summary>MMREG product ID for Mtpii Net MIDI Out6.</summary>
        public const ushort MtpiiNetMidiOut6 = 214;

        /// <summary>MMREG product ID for Mtpii Net MIDI In7.</summary>
        public const ushort MtpiiNetMidiIn7 = 215;

        /// <summary>MMREG product ID for Mtpii Net MIDI Out7.</summary>
        public const ushort MtpiiNetMidiOut7 = 215;

        /// <summary>MMREG product ID for Mtpii Net MIDI In8.</summary>
        public const ushort MtpiiNetMidiIn8 = 216;

        /// <summary>MMREG product ID for Mtpii Net MIDI Out8.</summary>
        public const ushort MtpiiNetMidiOut8 = 216;

        /// <summary>MMREG product ID for Mxp MIDI In MIDI Out All.</summary>
        public const ushort MxpMidiInMidiOutAll = 300;

        /// <summary>MMREG product ID for Mxp MIDI In Sync.</summary>
        public const ushort MxpMidiInSync = 300;

        /// <summary>MMREG product ID for Mxp MIDI In1.</summary>
        public const ushort MxpMidiIn1 = 301;

        /// <summary>MMREG product ID for Mxp MIDI Out1.</summary>
        public const ushort MxpMidiOut1 = 301;

        /// <summary>MMREG product ID for Mxp MIDI In2.</summary>
        public const ushort MxpMidiIn2 = 302;

        /// <summary>MMREG product ID for Mxp MIDI Out2.</summary>
        public const ushort MxpMidiOut2 = 302;

        /// <summary>MMREG product ID for Mxp MIDI In3.</summary>
        public const ushort MxpMidiIn3 = 303;

        /// <summary>MMREG product ID for Mxp MIDI Out3.</summary>
        public const ushort MxpMidiOut3 = 303;

        /// <summary>MMREG product ID for Mxp MIDI In4.</summary>
        public const ushort MxpMidiIn4 = 304;

        /// <summary>MMREG product ID for Mxp MIDI Out4.</summary>
        public const ushort MxpMidiOut4 = 304;

        /// <summary>MMREG product ID for Mxp MIDI In5.</summary>
        public const ushort MxpMidiIn5 = 305;

        /// <summary>MMREG product ID for Mxp MIDI Out5.</summary>
        public const ushort MxpMidiOut5 = 305;

        /// <summary>MMREG product ID for Mxp MIDI In6.</summary>
        public const ushort MxpMidiIn6 = 306;

        /// <summary>MMREG product ID for Mxp MIDI Out6.</summary>
        public const ushort MxpMidiOut6 = 306;

        /// <summary>MMREG product ID for Mxp Mpu MIDI Out All.</summary>
        public const ushort MxpMpuMidiOutAll = 400;

        /// <summary>MMREG product ID for Mxp Mpu MIDI In Sync.</summary>
        public const ushort MxpMpuMidiInSync = 400;

        /// <summary>MMREG product ID for Mxp Mpu MIDI In1.</summary>
        public const ushort MxpMpuMidiIn1 = 401;

        /// <summary>MMREG product ID for Mxp Mpu MIDI Out1.</summary>
        public const ushort MxpMpuMidiOut1 = 401;

        /// <summary>MMREG product ID for Mxp Mpu MIDI In2.</summary>
        public const ushort MxpMpuMidiIn2 = 402;

        /// <summary>MMREG product ID for Mxp Mpu MIDI Out2.</summary>
        public const ushort MxpMpuMidiOut2 = 402;

        /// <summary>MMREG product ID for Mxp Mpu MIDI In3.</summary>
        public const ushort MxpMpuMidiIn3 = 403;

        /// <summary>MMREG product ID for Mxp Mpu MIDI Out3.</summary>
        public const ushort MxpMpuMidiOut3 = 403;

        /// <summary>MMREG product ID for Mxp Mpu MIDI In4.</summary>
        public const ushort MxpMpuMidiIn4 = 404;

        /// <summary>MMREG product ID for Mxp Mpu MIDI Out4.</summary>
        public const ushort MxpMpuMidiOut4 = 404;

        /// <summary>MMREG product ID for Mxp Mpu MIDI In5.</summary>
        public const ushort MxpMpuMidiIn5 = 405;

        /// <summary>MMREG product ID for Mxp Mpu MIDI Out5.</summary>
        public const ushort MxpMpuMidiOut5 = 405;

        /// <summary>MMREG product ID for Mxp Mpu MIDI In6.</summary>
        public const ushort MxpMpuMidiIn6 = 406;

        /// <summary>MMREG product ID for Mxp Mpu MIDI Out6.</summary>
        public const ushort MxpMpuMidiOut6 = 406;

        /// <summary>MMREG product ID for Mxn MIDI Out All.</summary>
        public const ushort MxnMidiOutAll = 500;

        /// <summary>MMREG product ID for Mxn MIDI In Sync.</summary>
        public const ushort MxnMidiInSync = 500;

        /// <summary>MMREG product ID for Mxn MIDI In1.</summary>
        public const ushort MxnMidiIn1 = 501;

        /// <summary>MMREG product ID for Mxn MIDI Out1.</summary>
        public const ushort MxnMidiOut1 = 501;

        /// <summary>MMREG product ID for Mxn MIDI In2.</summary>
        public const ushort MxnMidiIn2 = 502;

        /// <summary>MMREG product ID for Mxn MIDI Out2.</summary>
        public const ushort MxnMidiOut2 = 502;

        /// <summary>MMREG product ID for Mxn MIDI In3.</summary>
        public const ushort MxnMidiIn3 = 503;

        /// <summary>MMREG product ID for Mxn MIDI Out3.</summary>
        public const ushort MxnMidiOut3 = 503;

        /// <summary>MMREG product ID for Mxn MIDI In4.</summary>
        public const ushort MxnMidiIn4 = 504;

        /// <summary>MMREG product ID for Mxn MIDI Out4.</summary>
        public const ushort MxnMidiOut4 = 504;

        /// <summary>MMREG product ID for Flyer MIDI In Sync.</summary>
        public const ushort FlyerMidiInSync = 600;

        /// <summary>MMREG product ID for Flyer MIDI In A.</summary>
        public const ushort FlyerMidiInA = 601;

        /// <summary>MMREG product ID for Flyer MIDI Out A.</summary>
        public const ushort FlyerMidiOutA = 601;

        /// <summary>MMREG product ID for Flyer MIDI In B.</summary>
        public const ushort FlyerMidiInB = 602;

        /// <summary>MMREG product ID for Flyer MIDI Out B.</summary>
        public const ushort FlyerMidiOutB = 602;

        /// <summary>MMREG product ID for Pkx MIDI In Sync.</summary>
        public const ushort PkxMidiInSync = 700;

        /// <summary>MMREG product ID for Pkx MIDI In A.</summary>
        public const ushort PkxMidiInA = 701;

        /// <summary>MMREG product ID for Pkx MIDI Out A.</summary>
        public const ushort PkxMidiOutA = 701;

        /// <summary>MMREG product ID for Pkx MIDI In B.</summary>
        public const ushort PkxMidiInB = 702;

        /// <summary>MMREG product ID for Pkx MIDI Out B.</summary>
        public const ushort PkxMidiOutB = 702;

        /// <summary>MMREG product ID for Dtx MIDI In Sync.</summary>
        public const ushort DtxMidiInSync = 800;

        /// <summary>MMREG product ID for Dtx MIDI In A.</summary>
        public const ushort DtxMidiInA = 801;

        /// <summary>MMREG product ID for Dtx MIDI Out A.</summary>
        public const ushort DtxMidiOutA = 801;

        /// <summary>MMREG product ID for Dtx MIDI In B.</summary>
        public const ushort DtxMidiInB = 802;

        /// <summary>MMREG product ID for Dtx MIDI Out B.</summary>
        public const ushort DtxMidiOutB = 802;

        /// <summary>MMREG product ID for Mtp Av MIDI Out All.</summary>
        public const ushort MtpAvMidiOutAll = 900;

        /// <summary>MMREG product ID for Mtp Av MIDI In Sync.</summary>
        public const ushort MtpAvMidiInSync = 900;

        /// <summary>MMREG product ID for Mtp Av MIDI In1.</summary>
        public const ushort MtpAvMidiIn1 = 901;

        /// <summary>MMREG product ID for Mtp Av MIDI Out1.</summary>
        public const ushort MtpAvMidiOut1 = 901;

        /// <summary>MMREG product ID for Mtp Av MIDI In2.</summary>
        public const ushort MtpAvMidiIn2 = 902;

        /// <summary>MMREG product ID for Mtp Av MIDI Out2.</summary>
        public const ushort MtpAvMidiOut2 = 902;

        /// <summary>MMREG product ID for Mtp Av MIDI In3.</summary>
        public const ushort MtpAvMidiIn3 = 903;

        /// <summary>MMREG product ID for Mtp Av MIDI Out3.</summary>
        public const ushort MtpAvMidiOut3 = 903;

        /// <summary>MMREG product ID for Mtp Av MIDI In4.</summary>
        public const ushort MtpAvMidiIn4 = 904;

        /// <summary>MMREG product ID for Mtp Av MIDI Out4.</summary>
        public const ushort MtpAvMidiOut4 = 904;

        /// <summary>MMREG product ID for Mtp Av MIDI In5.</summary>
        public const ushort MtpAvMidiIn5 = 905;

        /// <summary>MMREG product ID for Mtp Av MIDI Out5.</summary>
        public const ushort MtpAvMidiOut5 = 905;

        /// <summary>MMREG product ID for Mtp Av MIDI In6.</summary>
        public const ushort MtpAvMidiIn6 = 906;

        /// <summary>MMREG product ID for Mtp Av MIDI Out6.</summary>
        public const ushort MtpAvMidiOut6 = 906;

        /// <summary>MMREG product ID for Mtp Av MIDI In7.</summary>
        public const ushort MtpAvMidiIn7 = 907;

        /// <summary>MMREG product ID for Mtp Av MIDI Out7.</summary>
        public const ushort MtpAvMidiOut7 = 907;

        /// <summary>MMREG product ID for Mtp Av MIDI In8.</summary>
        public const ushort MtpAvMidiIn8 = 908;

        /// <summary>MMREG product ID for Mtp Av MIDI Out8.</summary>
        public const ushort MtpAvMidiOut8 = 908;

        /// <summary>MMREG product ID for Mtp Av Net MIDI In1.</summary>
        public const ushort MtpAvNetMidiIn1 = 909;

        /// <summary>MMREG product ID for Mtp Av Net MIDI Out1.</summary>
        public const ushort MtpAvNetMidiOut1 = 909;

        /// <summary>MMREG product ID for Mtp Av Net MIDI In2.</summary>
        public const ushort MtpAvNetMidiIn2 = 910;

        /// <summary>MMREG product ID for Mtp Av Net MIDI Out2.</summary>
        public const ushort MtpAvNetMidiOut2 = 910;

        /// <summary>MMREG product ID for Mtp Av Net MIDI In3.</summary>
        public const ushort MtpAvNetMidiIn3 = 911;

        /// <summary>MMREG product ID for Mtp Av Net MIDI Out3.</summary>
        public const ushort MtpAvNetMidiOut3 = 911;

        /// <summary>MMREG product ID for Mtp Av Net MIDI In4.</summary>
        public const ushort MtpAvNetMidiIn4 = 912;

        /// <summary>MMREG product ID for Mtp Av Net MIDI Out4.</summary>
        public const ushort MtpAvNetMidiOut4 = 912;

        /// <summary>MMREG product ID for Mtp Av Net MIDI In5.</summary>
        public const ushort MtpAvNetMidiIn5 = 913;

        /// <summary>MMREG product ID for Mtp Av Net MIDI Out5.</summary>
        public const ushort MtpAvNetMidiOut5 = 913;

        /// <summary>MMREG product ID for Mtp Av Net MIDI In6.</summary>
        public const ushort MtpAvNetMidiIn6 = 914;

        /// <summary>MMREG product ID for Mtp Av Net MIDI Out6.</summary>
        public const ushort MtpAvNetMidiOut6 = 914;

        /// <summary>MMREG product ID for Mtp Av Net MIDI In7.</summary>
        public const ushort MtpAvNetMidiIn7 = 915;

        /// <summary>MMREG product ID for Mtp Av Net MIDI Out7.</summary>
        public const ushort MtpAvNetMidiOut7 = 915;

        /// <summary>MMREG product ID for Mtp Av Net MIDI In8.</summary>
        public const ushort MtpAvNetMidiIn8 = 916;

        /// <summary>MMREG product ID for Mtp Av Net MIDI Out8.</summary>
        public const ushort MtpAvNetMidiOut8 = 916;

        /// <summary>MMREG product ID for Mtp Av MIDI In Adat.</summary>
        public const ushort MtpAvMidiInAdat = 917;

        /// <summary>MMREG product ID for Mtp Av MIDI Out Adat.</summary>
        public const ushort MtpAvMidiOutAdat = 917;

        /// <summary>MMREG product ID for Mxpxt MIDI In Sync.</summary>
        public const ushort MxpxtMidiInSync = 1000;

        /// <summary>MMREG product ID for Mxpxt MIDI Out All.</summary>
        public const ushort MxpxtMidiOutAll = 1000;

        /// <summary>MMREG product ID for Mxpxt MIDI In1.</summary>
        public const ushort MxpxtMidiIn1 = 1001;

        /// <summary>MMREG product ID for Mxpxt MIDI Out1.</summary>
        public const ushort MxpxtMidiOut1 = 1001;

        /// <summary>MMREG product ID for Mxpxt MIDI In2.</summary>
        public const ushort MxpxtMidiIn2 = 1002;

        /// <summary>MMREG product ID for Mxpxt MIDI Out2.</summary>
        public const ushort MxpxtMidiOut2 = 1002;

        /// <summary>MMREG product ID for Mxpxt MIDI In3.</summary>
        public const ushort MxpxtMidiIn3 = 1003;

        /// <summary>MMREG product ID for Mxpxt MIDI Out3.</summary>
        public const ushort MxpxtMidiOut3 = 1003;

        /// <summary>MMREG product ID for Mxpxt MIDI In4.</summary>
        public const ushort MxpxtMidiIn4 = 1004;

        /// <summary>MMREG product ID for Mxpxt MIDI Out4.</summary>
        public const ushort MxpxtMidiOut4 = 1004;

        /// <summary>MMREG product ID for Mxpxt MIDI In5.</summary>
        public const ushort MxpxtMidiIn5 = 1005;

        /// <summary>MMREG product ID for Mxpxt MIDI Out5.</summary>
        public const ushort MxpxtMidiOut5 = 1005;

        /// <summary>MMREG product ID for Mxpxt MIDI In6.</summary>
        public const ushort MxpxtMidiIn6 = 1006;

        /// <summary>MMREG product ID for Mxpxt MIDI Out6.</summary>
        public const ushort MxpxtMidiOut6 = 1006;

        /// <summary>MMREG product ID for Mxpxt MIDI In7.</summary>
        public const ushort MxpxtMidiIn7 = 1007;

        /// <summary>MMREG product ID for Mxpxt MIDI Out7.</summary>
        public const ushort MxpxtMidiOut7 = 1007;

        /// <summary>MMREG product ID for Mxpxt MIDI In8.</summary>
        public const ushort MxpxtMidiIn8 = 1008;

        /// <summary>MMREG product ID for Mxpxt MIDI Out8.</summary>
        public const ushort MxpxtMidiOut8 = 1008;
    }

    /// <summary>MMREG product IDs assigned to Workbit.</summary>
    public static class Workbit
    {
        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 1;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 2;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 3;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = 4;

        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = 5;

        /// <summary>MMREG product ID for Fm Synth.</summary>
        public const ushort FmSynth = 6;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = 7;

        /// <summary>MMREG product ID for Joystick.</summary>
        public const ushort Joystick = 8;
    }

    /// <summary>MMREG product IDs assigned to Ositech.</summary>
    public static class Ositech
    {
        /// <summary>MMREG product ID for Trumpcard.</summary>
        public const ushort Trumpcard = 1;
    }

    /// <summary>MMREG product IDs assigned to Miro.</summary>
    public static class Miro
    {
        /// <summary>MMREG product ID for Movie Pro.</summary>
        public const ushort MoviePro = 1;

        /// <summary>MMREG product ID for Video D1.</summary>
        public const ushort VideoD1 = 2;

        /// <summary>MMREG product ID for Video Dc1Tv.</summary>
        public const ushort VideoDc1Tv = 3;

        /// <summary>MMREG product ID for Video Td.</summary>
        public const ushort VideoTd = 4;

        /// <summary>MMREG product ID for Dc30Wave Out.</summary>
        public const ushort Dc30WaveOut = 5;

        /// <summary>MMREG product ID for Dc30Wave In.</summary>
        public const ushort Dc30WaveIn = 6;

        /// <summary>MMREG product ID for Dc30Mix.</summary>
        public const ushort Dc30Mix = 7;
    }

    /// <summary>MMREG product IDs assigned to Isolution.</summary>
    public static class Isolution
    {
        /// <summary>MMREG product ID for Pascal.</summary>
        public const ushort Pascal = 1;
    }

    /// <summary>MMREG product IDs assigned to Rockwell.</summary>
    public static class Rockwell
    {
        /// <summary>MMREG product ID for Voice Mixer.</summary>
        public const ushort VoiceMixer = 1;

        /// <summary>MMREG product ID for Wa1Wave In.</summary>
        public const ushort Wa1WaveIn = 100;

        /// <summary>MMREG product ID for Wa1Wave Out.</summary>
        public const ushort Wa1WaveOut = 101;

        /// <summary>MMREG product ID for Wa1Synth.</summary>
        public const ushort Wa1Synth = 102;

        /// <summary>MMREG product ID for Wa1Mixer.</summary>
        public const ushort Wa1Mixer = 103;

        /// <summary>MMREG product ID for Wa1Mpu401In.</summary>
        public const ushort Wa1Mpu401In = 104;

        /// <summary>MMREG product ID for Wa1Mpu401Out.</summary>
        public const ushort Wa1Mpu401Out = 105;

        /// <summary>MMREG product ID for Wa2Wave In.</summary>
        public const ushort Wa2WaveIn = 200;

        /// <summary>MMREG product ID for Wa2Wave Out.</summary>
        public const ushort Wa2WaveOut = 201;

        /// <summary>MMREG product ID for Wa2Synth.</summary>
        public const ushort Wa2Synth = 202;

        /// <summary>MMREG product ID for Wa2Mixer.</summary>
        public const ushort Wa2Mixer = 203;

        /// <summary>MMREG product ID for Wa2Mpu401In.</summary>
        public const ushort Wa2Mpu401In = 204;

        /// <summary>MMREG product ID for Wa2Mpu401Out.</summary>
        public const ushort Wa2Mpu401Out = 205;
    }

    /// <summary>MMREG product IDs assigned to Voxware.</summary>
    public static class Voxware
    {
        /// <summary>MMREG product ID for Codec.</summary>
        public const ushort Codec = 1;
    }

    /// <summary>MMREG product IDs assigned to Northern Telecom.</summary>
    public static class NorthernTelecom
    {
        /// <summary>MMREG product ID for Mpxac Wave In.</summary>
        public const ushort MpxacWaveIn = 1;

        /// <summary>MMREG product ID for Mpxac Wave Out.</summary>
        public const ushort MpxacWaveOut = 2;
    }

    /// <summary>MMREG product IDs assigned to Addx.</summary>
    public static class Addx
    {
        /// <summary>MMREG product ID for Pctv Digital Mix.</summary>
        public const ushort PctvDigitalMix = 1;

        /// <summary>MMREG product ID for Pctv Wave In.</summary>
        public const ushort PctvWaveIn = 2;

        /// <summary>MMREG product ID for Pctv Wave Out.</summary>
        public const ushort PctvWaveOut = 3;

        /// <summary>MMREG product ID for Pctv Mixer.</summary>
        public const ushort PctvMixer = 4;

        /// <summary>MMREG product ID for Pctv auxiliary Cd.</summary>
        public const ushort PctvAuxCd = 5;

        /// <summary>MMREG product ID for Pctv auxiliary Line.</summary>
        public const ushort PctvAuxLine = 6;
    }

    /// <summary>MMREG product IDs assigned to Wildcat.</summary>
    public static class Wildcat
    {
        /// <summary>MMREG product ID for Autoscore MIDI In.</summary>
        public const ushort AutoscoreMidiIn = 1;
    }

    /// <summary>MMREG product IDs assigned to Rhetorex.</summary>
    public static class Rhetorex
    {
        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 1;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 2;
    }

    /// <summary>MMREG product IDs assigned to Brooktree.</summary>
    public static class Brooktree
    {
        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 1;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 2;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = 3;

        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = 4;

        /// <summary>MMREG product ID for MIDI Synth.</summary>
        public const ushort MidiSynth = 5;

        /// <summary>MMREG product ID for auxiliary Line.</summary>
        public const ushort AuxLine = 6;

        /// <summary>MMREG product ID for auxiliary Mic.</summary>
        public const ushort AuxMic = 7;

        /// <summary>MMREG product ID for auxiliary Cd.</summary>
        public const ushort AuxCd = 8;

        /// <summary>MMREG product ID for Digital In.</summary>
        public const ushort DigitalIn = 9;

        /// <summary>MMREG product ID for Digital Out.</summary>
        public const ushort DigitalOut = 10;

        /// <summary>MMREG product ID for MIDI Wave Stream.</summary>
        public const ushort MidiWaveStream = 11;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 12;
    }

    /// <summary>MMREG product IDs assigned to Ensoniq.</summary>
    public static class Ensoniq
    {
        private const ushort Base = 0x10;

        /// <summary>MMREG product ID for Soundscape.</summary>
        public const ushort Soundscape = Base;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = Base + 1;

        /// <summary>MMREG product ID for Wave Out auxiliary.</summary>
        public const ushort WaveOutAux = Base + 2;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = Base + 3;

        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = Base + 4;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = Base + 5;

        /// <summary>MMREG product ID for Synth.</summary>
        public const ushort Synth = Base + 6;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = Base + 7;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = Base + 8;
    }

    /// <summary>MMREG product IDs assigned to Nvidia.</summary>
    public static class Nvidia
    {
        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 1;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 2;

        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = 3;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = 4;

        /// <summary>MMREG product ID for Gameport.</summary>
        public const ushort Gameport = 5;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 6;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = 7;
    }

    /// <summary>MMREG product IDs assigned to Oksori.</summary>
    public static class Oksori
    {
        /// <summary>Base value for Oksori product IDs.</summary>
        public const ushort Base = 0;

        /// <summary>MMREG product ID for Osr8Wave Out.</summary>
        public const ushort Osr8WaveOut = Base + 1;

        /// <summary>MMREG product ID for Osr8Wave In.</summary>
        public const ushort Osr8WaveIn = Base + 2;

        /// <summary>MMREG product ID for Osr16Wave Out.</summary>
        public const ushort Osr16WaveOut = Base + 3;

        /// <summary>MMREG product ID for Osr16Wave In.</summary>
        public const ushort Osr16WaveIn = Base + 4;

        /// <summary>MMREG product ID for Fm Opl4.</summary>
        public const ushort FmOpl4 = Base + 5;

        /// <summary>MMREG product ID for Mix Master.</summary>
        public const ushort MixMaster = Base + 6;

        /// <summary>MMREG product ID for Mix Wave.</summary>
        public const ushort MixWave = Base + 7;

        /// <summary>MMREG product ID for Mix Fm.</summary>
        public const ushort MixFm = Base + 8;

        /// <summary>MMREG product ID for Mix Line.</summary>
        public const ushort MixLine = Base + 9;

        /// <summary>MMREG product ID for Mix Cd.</summary>
        public const ushort MixCd = Base + 10;

        /// <summary>MMREG product ID for Mix Mic.</summary>
        public const ushort MixMic = Base + 11;

        /// <summary>MMREG product ID for Mix Echo.</summary>
        public const ushort MixEcho = Base + 12;

        /// <summary>MMREG product ID for Mix Aux1.</summary>
        public const ushort MixAux1 = Base + 13;

        /// <summary>MMREG product ID for Mix Line1.</summary>
        public const ushort MixLine1 = Base + 14;

        /// <summary>MMREG product ID for Ext Mic1.</summary>
        public const ushort ExtMic1 = Base + 15;

        /// <summary>MMREG product ID for Ext Mic2.</summary>
        public const ushort ExtMic2 = Base + 16;

        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = Base + 17;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = Base + 18;

        /// <summary>MMREG product ID for Mpeg Cdvision.</summary>
        public const ushort MpegCdvision = Base + 19;
    }

    /// <summary>MMREG product IDs assigned to Diacoustics.</summary>
    public static class Diacoustics
    {
        /// <summary>MMREG product ID for Drum Action.</summary>
        public const ushort DrumAction = 1;
    }

    /// <summary>MMREG product IDs assigned to Kay Elemetrics.</summary>
    public static class KayElemetrics
    {
        /// <summary>MMREG product ID for Csl.</summary>
        public const ushort Csl = 0x4300;

        /// <summary>MMREG product ID for Csl Dat.</summary>
        public const ushort CslDat = 0x4308;

        /// <summary>MMREG product ID for Csl4Channel.</summary>
        public const ushort Csl4Channel = 0x4309;
    }

    /// <summary>MMREG product IDs assigned to Crystal.</summary>
    public static class Crystal
    {
        /// <summary>MMREG product ID for Cs4232Wave In.</summary>
        public const ushort Cs4232WaveIn = 1;

        /// <summary>MMREG product ID for Cs4232Wave Out.</summary>
        public const ushort Cs4232WaveOut = 2;

        /// <summary>MMREG product ID for Cs4232Wave Mixer.</summary>
        public const ushort Cs4232WaveMixer = 3;

        /// <summary>MMREG product ID for Cs4232Wave Aux1.</summary>
        public const ushort Cs4232WaveAux1 = 4;

        /// <summary>MMREG product ID for Cs4232Wave Aux2.</summary>
        public const ushort Cs4232WaveAux2 = 5;

        /// <summary>MMREG product ID for Cs4232Wave auxiliary Line.</summary>
        public const ushort Cs4232WaveAuxLine = 6;

        /// <summary>MMREG product ID for Cs4232Wave auxiliary Mono.</summary>
        public const ushort Cs4232WaveAuxMono = 7;

        /// <summary>MMREG product ID for Cs4232Wave auxiliary Master.</summary>
        public const ushort Cs4232WaveAuxMaster = 8;

        /// <summary>MMREG product ID for Cs4232Midi In.</summary>
        public const ushort Cs4232MidiIn = 9;

        /// <summary>MMREG product ID for Cs4232Midi Out.</summary>
        public const ushort Cs4232MidiOut = 10;

        /// <summary>MMREG product ID for Cs4232Input Gain Aux1.</summary>
        public const ushort Cs4232InputGainAux1 = 13;

        /// <summary>MMREG product ID for Cs4232Input Gain Loop.</summary>
        public const ushort Cs4232InputGainLoop = 14;

        /// <summary>MMREG product ID for Sound Fusion Wave In.</summary>
        public const ushort SoundFusionWaveIn = 21;

        /// <summary>MMREG product ID for Sound Fusion Wave Out.</summary>
        public const ushort SoundFusionWaveOut = 22;

        /// <summary>MMREG product ID for Sound Fusion Mixer.</summary>
        public const ushort SoundFusionMixer = 23;

        /// <summary>MMREG product ID for Sound Fusion MIDI In.</summary>
        public const ushort SoundFusionMidiIn = 24;

        /// <summary>MMREG product ID for Sound Fusion MIDI Out.</summary>
        public const ushort SoundFusionMidiOut = 25;

        /// <summary>MMREG product ID for Sound Fusion Joystick.</summary>
        public const ushort SoundFusionJoystick = 26;
    }

    /// <summary>MMREG product IDs assigned to Quarterdeck.</summary>
    public static class Quarterdeck
    {
        /// <summary>MMREG product ID for Lh Wave In.</summary>
        public const ushort LhWaveIn = 0;

        /// <summary>MMREG product ID for Lh Wave Out.</summary>
        public const ushort LhWaveOut = 1;
    }

    /// <summary>MMREG product IDs assigned to Tdk.</summary>
    public static class Tdk
    {
        /// <summary>MMREG product ID for MIDI Synth.</summary>
        public const ushort MidiSynth = 1;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = 2;

        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = 3;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 4;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 5;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = 6;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 10;

        /// <summary>MMREG product ID for auxiliary Master.</summary>
        public const ushort AuxMaster = 100;

        /// <summary>MMREG product ID for auxiliary Bass.</summary>
        public const ushort AuxBass = 101;

        /// <summary>MMREG product ID for auxiliary Treble.</summary>
        public const ushort AuxTreble = 102;

        /// <summary>MMREG product ID for auxiliary MIDI Vol.</summary>
        public const ushort AuxMidiVol = 103;

        /// <summary>MMREG product ID for auxiliary Wave Vol.</summary>
        public const ushort AuxWaveVol = 104;

        /// <summary>MMREG product ID for auxiliary Wave Rvb.</summary>
        public const ushort AuxWaveRvb = 105;

        /// <summary>MMREG product ID for auxiliary Wave Chr.</summary>
        public const ushort AuxWaveChr = 106;

        /// <summary>MMREG product ID for auxiliary Vol.</summary>
        public const ushort AuxVol = 107;

        /// <summary>MMREG product ID for auxiliary Rvb.</summary>
        public const ushort AuxRvb = 108;

        /// <summary>MMREG product ID for auxiliary Chr.</summary>
        public const ushort AuxChr = 109;
    }

    /// <summary>MMREG product IDs assigned to Digital Audio Labs.</summary>
    public static class DigitalAudioLabs
    {
        /// <summary>MMREG product ID for Tc.</summary>
        public const ushort Tc = 0x01;

        /// <summary>MMREG product ID for Doc.</summary>
        public const ushort Doc = 0x02;

        /// <summary>MMREG product ID for V8.</summary>
        public const ushort V8 = 0x10;

        /// <summary>MMREG product ID for Cpro.</summary>
        public const ushort Cpro = 0x11;

        /// <summary>MMREG product ID for Vp.</summary>
        public const ushort Vp = 0x12;

        /// <summary>MMREG product ID for Cdlx.</summary>
        public const ushort Cdlx = 0x13;

        /// <summary>MMREG product ID for Ctdif.</summary>
        public const ushort Ctdif = 0x14;
    }

    /// <summary>MMREG product IDs assigned to Seer Sys.</summary>
    public static class SeerSys
    {
        /// <summary>MMREG product ID for Seer Synth.</summary>
        public const ushort SeerSynth = 1;

        /// <summary>MMREG product ID for Seer Wave.</summary>
        public const ushort SeerWave = 2;

        /// <summary>MMREG product ID for Seer Mix.</summary>
        public const ushort SeerMix = 3;

        /// <summary>MMREG product ID for Wave Synth.</summary>
        public const ushort WaveSynth = 4;

        /// <summary>MMREG product ID for Wave Synth Wg.</summary>
        public const ushort WaveSynthWg = 5;

        /// <summary>MMREG product ID for Reality.</summary>
        public const ushort Reality = 6;
    }

    /// <summary>MMREG product IDs assigned to Osprey.</summary>
    public static class Osprey
    {
        /// <summary>MMREG product ID for Osprey1000Wave In.</summary>
        public const ushort Osprey1000WaveIn = 1;

        /// <summary>MMREG product ID for Osprey1000Wave Out.</summary>
        public const ushort Osprey1000WaveOut = 2;
    }

    /// <summary>MMREG product IDs assigned to Soundesigns.</summary>
    public static class Soundesigns
    {
        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 1;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 2;
    }

    /// <summary>MMREG product IDs assigned to Spectrum Signal Processing.</summary>
    public static class SpectrumSignalProcessing
    {
        /// <summary>MMREG product ID for Sndfes Wave In.</summary>
        public const ushort SndfesWaveIn = 1;

        /// <summary>MMREG product ID for Sndfes Wave Out.</summary>
        public const ushort SndfesWaveOut = 2;

        /// <summary>MMREG product ID for Sndfes MIDI In.</summary>
        public const ushort SndfesMidiIn = 3;

        /// <summary>MMREG product ID for Sndfes MIDI Out.</summary>
        public const ushort SndfesMidiOut = 4;

        /// <summary>MMREG product ID for Sndfes Synth.</summary>
        public const ushort SndfesSynth = 5;

        /// <summary>MMREG product ID for Sndfes Mix.</summary>
        public const ushort SndfesMix = 6;

        /// <summary>MMREG product ID for Sndfes auxiliary.</summary>
        public const ushort SndfesAux = 7;
    }

    /// <summary>MMREG product IDs assigned to Ecs.</summary>
    public static class Ecs
    {
        /// <summary>MMREG product ID for Aadf MIDI In.</summary>
        public const ushort AadfMidiIn = 10;

        /// <summary>MMREG product ID for Aadf MIDI Out.</summary>
        public const ushort AadfMidiOut = 11;

        /// <summary>MMREG product ID for Aadf Wave2Midi In.</summary>
        public const ushort AadfWave2MidiIn = 12;
    }

    /// <summary>MMREG product IDs assigned to Amd.</summary>
    public static class Amd
    {
        /// <summary>MMREG product ID for Interwave Wave In.</summary>
        public const ushort InterwaveWaveIn = 1;

        /// <summary>MMREG product ID for Interwave Wave Out.</summary>
        public const ushort InterwaveWaveOut = 2;

        /// <summary>MMREG product ID for Interwave Synth.</summary>
        public const ushort InterwaveSynth = 3;

        /// <summary>MMREG product ID for Interwave Mixer1.</summary>
        public const ushort InterwaveMixer1 = 4;

        /// <summary>MMREG product ID for Interwave Mixer2.</summary>
        public const ushort InterwaveMixer2 = 5;

        /// <summary>MMREG product ID for Interwave Joystick.</summary>
        public const ushort InterwaveJoystick = 6;

        /// <summary>MMREG product ID for Interwave Ex Cd.</summary>
        public const ushort InterwaveExCd = 7;

        /// <summary>MMREG product ID for Interwave MIDI In.</summary>
        public const ushort InterwaveMidiIn = 8;

        /// <summary>MMREG product ID for Interwave MIDI Out.</summary>
        public const ushort InterwaveMidiOut = 9;

        /// <summary>MMREG product ID for Interwave Aux1.</summary>
        public const ushort InterwaveAux1 = 10;

        /// <summary>MMREG product ID for Interwave Aux2.</summary>
        public const ushort InterwaveAux2 = 11;

        /// <summary>MMREG product ID for Interwave auxiliary Mic.</summary>
        public const ushort InterwaveAuxMic = 12;

        /// <summary>MMREG product ID for Interwave auxiliary Cd.</summary>
        public const ushort InterwaveAuxCd = 13;

        /// <summary>MMREG product ID for Interwave Mono In.</summary>
        public const ushort InterwaveMonoIn = 14;

        /// <summary>MMREG product ID for Interwave Mono Out.</summary>
        public const ushort InterwaveMonoOut = 15;

        /// <summary>MMREG product ID for Interwave Ex Telephony.</summary>
        public const ushort InterwaveExTelephony = 16;

        /// <summary>MMREG product ID for Interwave Wave Out Base.</summary>
        public const ushort InterwaveWaveOutBase = 17;

        /// <summary>MMREG product ID for Interwave Wave Out Treble.</summary>
        public const ushort InterwaveWaveOutTreble = 18;

        /// <summary>MMREG product ID for Interwave Stereo Enhanced.</summary>
        public const ushort InterwaveStereoEnhanced = 19;
    }

    /// <summary>MMREG product IDs assigned to Core Dynamics.</summary>
    public static class CoreDynamics
    {
        /// <summary>MMREG product ID for Dynamix Hr.</summary>
        public const ushort DynamixHr = 1;

        /// <summary>MMREG product ID for Dynasonix Synth.</summary>
        public const ushort DynasonixSynth = 2;

        /// <summary>MMREG product ID for Dynasonix MIDI In.</summary>
        public const ushort DynasonixMidiIn = 3;

        /// <summary>MMREG product ID for Dynasonix MIDI Out.</summary>
        public const ushort DynasonixMidiOut = 4;

        /// <summary>MMREG product ID for Dynasonix Wave In.</summary>
        public const ushort DynasonixWaveIn = 5;

        /// <summary>MMREG product ID for Dynasonix Wave Out.</summary>
        public const ushort DynasonixWaveOut = 6;

        /// <summary>MMREG product ID for Dynasonix Audio In.</summary>
        public const ushort DynasonixAudioIn = 7;

        /// <summary>MMREG product ID for Dynasonix Audio Out.</summary>
        public const ushort DynasonixAudioOut = 8;

        /// <summary>MMREG product ID for Dynagrafx Vga.</summary>
        public const ushort DynagrafxVga = 9;

        /// <summary>MMREG product ID for Dynagrafx Wave In.</summary>
        public const ushort DynagrafxWaveIn = 10;

        /// <summary>MMREG product ID for Dynagrafx Wave Out.</summary>
        public const ushort DynagrafxWaveOut = 11;
    }

    /// <summary>MMREG product IDs assigned to Canam.</summary>
    public static class Canam
    {
        /// <summary>MMREG product ID for Cbx Wave Out.</summary>
        public const ushort CbxWaveOut = 1;

        /// <summary>MMREG product ID for Cbx Wave In.</summary>
        public const ushort CbxWaveIn = 2;
    }

    /// <summary>MMREG product IDs assigned to Softsound.</summary>
    public static class Softsound
    {
        /// <summary>MMREG product ID for Codec.</summary>
        public const ushort Codec = 1;
    }

    /// <summary>MMREG product IDs assigned to Norris.</summary>
    public static class Norris
    {
        /// <summary>MMREG product ID for Voice Link.</summary>
        public const ushort VoiceLink = 1;
    }

    /// <summary>MMREG product IDs assigned to Ddd.</summary>
    public static class Ddd
    {
        /// <summary>MMREG product ID for MIDI Link MIDI In.</summary>
        public const ushort MidiLinkMidiIn = 1;

        /// <summary>MMREG product ID for MIDI Link MIDI Out.</summary>
        public const ushort MidiLinkMidiOut = 2;
    }

    /// <summary>MMREG product IDs assigned to Eu Phonics.</summary>
    public static class EuPhonics
    {
        /// <summary>MMREG product ID for auxiliary Cd.</summary>
        public const ushort AuxCd = 1;

        /// <summary>MMREG product ID for auxiliary Line.</summary>
        public const ushort AuxLine = 2;

        /// <summary>MMREG product ID for auxiliary Master.</summary>
        public const ushort AuxMaster = 3;

        /// <summary>MMREG product ID for auxiliary Mic.</summary>
        public const ushort AuxMic = 4;

        /// <summary>MMREG product ID for auxiliary MIDI.</summary>
        public const ushort AuxMidi = 5;

        /// <summary>MMREG product ID for auxiliary Wave.</summary>
        public const ushort AuxWave = 6;

        /// <summary>MMREG product ID for Fm Synth Mono.</summary>
        public const ushort FmSynthMono = 7;

        /// <summary>MMREG product ID for Fm Synth Stereo.</summary>
        public const ushort FmSynthStereo = 8;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = 9;

        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = 10;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 11;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 12;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 13;

        /// <summary>MMREG product ID for Eu Synth.</summary>
        public const ushort EuSynth = 14;
    }

    /// <summary>MMREG product IDs assigned to Crystal Net.</summary>
    public static class CrystalNet
    {
        /// <summary>MMREG product ID for Sfm Codec.</summary>
        public const ushort SfmCodec = 1;
    }

    /// <summary>MMREG product IDs assigned to Chromatic.</summary>
    public static class Chromatic
    {
        /// <summary>MMREG product ID for M1.</summary>
        public const ushort M1 = 0x0001;

        /// <summary>MMREG product ID for M1Wave In.</summary>
        public const ushort M1WaveIn = 0x0002;

        /// <summary>MMREG product ID for M1Wave Out.</summary>
        public const ushort M1WaveOut = 0x0003;

        /// <summary>MMREG product ID for M1Fm Synth.</summary>
        public const ushort M1FmSynth = 0x0004;

        /// <summary>MMREG product ID for M1Mixer.</summary>
        public const ushort M1Mixer = 0x0005;

        /// <summary>MMREG product ID for M1Aux.</summary>
        public const ushort M1Aux = 0x0006;

        /// <summary>MMREG product ID for M1Aux Cd.</summary>
        public const ushort M1AuxCd = 0x0007;

        /// <summary>MMREG product ID for M1Midi In.</summary>
        public const ushort M1MidiIn = 0x0008;

        /// <summary>MMREG product ID for M1Midi Out.</summary>
        public const ushort M1MidiOut = 0x0009;

        /// <summary>MMREG product ID for M1Wt Synth.</summary>
        public const ushort M1WtSynth = 0x0010;

        /// <summary>MMREG product ID for M1Mpeg Wave In.</summary>
        public const ushort M1MpegWaveIn = 0x0011;

        /// <summary>MMREG product ID for M1Mpeg Wave Out.</summary>
        public const ushort M1MpegWaveOut = 0x0012;

        /// <summary>MMREG product ID for M2.</summary>
        public const ushort M2 = 0x0013;

        /// <summary>MMREG product ID for M2Wave In.</summary>
        public const ushort M2WaveIn = 0x0014;

        /// <summary>MMREG product ID for M2Wave Out.</summary>
        public const ushort M2WaveOut = 0x0015;

        /// <summary>MMREG product ID for M2Fm Synth.</summary>
        public const ushort M2FmSynth = 0x0016;

        /// <summary>MMREG product ID for M2Mixer.</summary>
        public const ushort M2Mixer = 0x0017;

        /// <summary>MMREG product ID for M2Aux.</summary>
        public const ushort M2Aux = 0x0018;

        /// <summary>MMREG product ID for M2Aux Cd.</summary>
        public const ushort M2AuxCd = 0x0019;

        /// <summary>MMREG product ID for M2Midi In.</summary>
        public const ushort M2MidiIn = 0x0020;

        /// <summary>MMREG product ID for M2Midi Out.</summary>
        public const ushort M2MidiOut = 0x0021;

        /// <summary>MMREG product ID for M2Wt Synth.</summary>
        public const ushort M2WtSynth = 0x0022;

        /// <summary>MMREG product ID for M2Mpeg Wave In.</summary>
        public const ushort M2MpegWaveIn = 0x0023;

        /// <summary>MMREG product ID for M2Mpeg Wave Out.</summary>
        public const ushort M2MpegWaveOut = 0x0024;
    }

    /// <summary>MMREG product IDs assigned to Vienna Sys.</summary>
    public static class ViennaSys
    {
        /// <summary>MMREG product ID for Tsp Wave Driver.</summary>
        public const ushort TspWaveDriver = 1;
    }

    /// <summary>MMREG product IDs assigned to Connectix.</summary>
    public static class Connectix
    {
        /// <summary>MMREG product ID for Videc Codec.</summary>
        public const ushort VidecCodec = 1;
    }

    /// <summary>MMREG product IDs assigned to Gadget Labs.</summary>
    public static class GadgetLabs
    {
        /// <summary>MMREG product ID for Wave44Wave In.</summary>
        public const ushort Wave44WaveIn = 1;

        /// <summary>MMREG product ID for Wave44Wave Out.</summary>
        public const ushort Wave44WaveOut = 2;

        /// <summary>MMREG product ID for Wave42Wave In.</summary>
        public const ushort Wave42WaveIn = 3;

        /// <summary>MMREG product ID for Wave42Wave Out.</summary>
        public const ushort Wave42WaveOut = 4;

        /// <summary>MMREG product ID for Wave4Midi In.</summary>
        public const ushort Wave4MidiIn = 5;

        /// <summary>MMREG product ID for Wave4Midi Out.</summary>
        public const ushort Wave4MidiOut = 6;
    }

    /// <summary>MMREG product IDs assigned to Frontier.</summary>
    public static class Frontier
    {
        /// <summary>MMREG product ID for Wave Center MIDI In.</summary>
        public const ushort WaveCenterMidiIn = 1;

        /// <summary>MMREG product ID for Wave Center MIDI Out.</summary>
        public const ushort WaveCenterMidiOut = 2;

        /// <summary>MMREG product ID for Wave Center Wave In.</summary>
        public const ushort WaveCenterWaveIn = 3;

        /// <summary>MMREG product ID for Wave Center Wave Out.</summary>
        public const ushort WaveCenterWaveOut = 4;
    }

    /// <summary>MMREG product IDs assigned to Viona.</summary>
    public static class Viona
    {
        /// <summary>MMREG product ID for Qvin Pci Mixer.</summary>
        public const ushort QvinPciMixer = 1;

        /// <summary>MMREG product ID for Qvin Pci Wave In.</summary>
        public const ushort QvinPciWaveIn = 2;

        /// <summary>MMREG product ID for Qvin Pci Wave Out.</summary>
        public const ushort QvinPciWaveOut = 3;

        /// <summary>MMREG product ID for Buster Mixer.</summary>
        public const ushort BusterMixer = 4;

        /// <summary>MMREG product ID for Cinemaster Mixer.</summary>
        public const ushort CinemasterMixer = 5;

        /// <summary>MMREG product ID for Concerto Mixer.</summary>
        public const ushort ConcertoMixer = 6;
    }

    /// <summary>MMREG product IDs assigned to Casio.</summary>
    public static class Casio
    {
        /// <summary>MMREG product ID for Wp150Midi Out.</summary>
        public const ushort Wp150MidiOut = 1;

        /// <summary>MMREG product ID for Wp150Midi In.</summary>
        public const ushort Wp150MidiIn = 2;

        /// <summary>MMREG product ID for Lsg MIDI Out.</summary>
        public const ushort LsgMidiOut = 3;
    }

    /// <summary>MMREG product IDs assigned to Diamond Mm.</summary>
    public static class DiamondMm
    {
        /// <summary>MMREG product ID for Platform.</summary>
        public const ushort Platform = 0;

        /// <summary>MMREG product ID for Dir Sound.</summary>
        public const ushort DirSound = 1;

        /// <summary>MMREG product ID for Virt Mpu.</summary>
        public const ushort VirtMpu = 2;

        /// <summary>MMREG product ID for Virt Sb.</summary>
        public const ushort VirtSb = 3;

        /// <summary>MMREG product ID for Virt Joy.</summary>
        public const ushort VirtJoy = 4;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 5;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 6;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = 7;

        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = 8;

        /// <summary>MMREG product ID for auxiliary Line.</summary>
        public const ushort AuxLine = 9;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 10;

        /// <summary>MMREG product ID for Wss Wave In.</summary>
        public const ushort WssWaveIn = 14;

        /// <summary>MMREG product ID for Wss Wave Out.</summary>
        public const ushort WssWaveOut = 15;

        /// <summary>MMREG product ID for Wss Mixer.</summary>
        public const ushort WssMixer = 17;

        /// <summary>MMREG product ID for Wss auxiliary.</summary>
        public const ushort WssAux = 21;

        /// <summary>MMREG product ID for Wss Synth.</summary>
        public const ushort WssSynth = 76;
    }

    /// <summary>MMREG product IDs assigned to S3.</summary>
    public static class S3
    {
        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 1;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 2;

        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = 3;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = 4;

        /// <summary>MMREG product ID for Fm Synth.</summary>
        public const ushort FmSynth = 5;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 6;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = 7;
    }

    /// <summary>MMREG product IDs assigned to Van Koevering.</summary>
    public static class VanKoevering
    {
        /// <summary>MMREG product ID for Mpu401Midi In.</summary>
        public const ushort Mpu401MidiIn = 0x0100;

        /// <summary>MMREG product ID for Serial MIDI In.</summary>
        public const ushort SerialMidiIn = 0x0101;

        /// <summary>MMREG product ID for Mpu401Midi Out.</summary>
        public const ushort Mpu401MidiOut = 0x0200;

        /// <summary>MMREG product ID for Serial MIDI Out.</summary>
        public const ushort SerialMidiOut = 0x0201;
    }

    /// <summary>MMREG product IDs assigned to Zefiro.</summary>
    public static class Zefiro
    {
        /// <summary>MMREG product ID for Za2.</summary>
        public const ushort Za2 = 2;
    }

    /// <summary>MMREG product IDs assigned to Fraunhofer Iis.</summary>
    public static class FraunhoferIis
    {
        /// <summary>MMREG product ID for Mpeg Layer3Decode.</summary>
        public const ushort MpegLayer3Decode = 9;

        /// <summary>MMREG product ID for Mpeg Layer3.</summary>
        public const ushort MpegLayer3 = 10;

        /// <summary>MMREG product ID for Mpeg Layer3Lite.</summary>
        public const ushort MpegLayer3Lite = 10;

        /// <summary>MMREG product ID for Mpeg Layer3Basic.</summary>
        public const ushort MpegLayer3Basic = 11;

        /// <summary>MMREG product ID for Mpeg Layer3Advanced.</summary>
        public const ushort MpegLayer3Advanced = 12;

        /// <summary>MMREG product ID for Mpeg Layer3Professional.</summary>
        public const ushort MpegLayer3Professional = 13;

        /// <summary>MMREG product ID for Mpeg Layer3Advanced Plus.</summary>
        public const ushort MpegLayer3AdvancedPlus = 14;
    }

    /// <summary>MMREG product IDs assigned to Quicknet.</summary>
    public static class Quicknet
    {
        /// <summary>MMREG product ID for Pj Wave In.</summary>
        public const ushort PjWaveIn = 1;

        /// <summary>MMREG product ID for Pj Wave Out.</summary>
        public const ushort PjWaveOut = 2;
    }

    /// <summary>MMREG product IDs assigned to Sic Resource.</summary>
    public static class SicResource
    {
        /// <summary>MMREG product ID for Sso3d.</summary>
        public const ushort Sso3d = 2;

        /// <summary>MMREG product ID for Ssow3di.</summary>
        public const ushort Ssow3di = 3;
    }

    /// <summary>MMREG product IDs assigned to Neo Magic.</summary>
    public static class NeoMagic
    {
        /// <summary>MMREG product ID for Synth.</summary>
        public const ushort Synth = 1;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 2;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 3;

        /// <summary>MMREG product ID for MIDI Out.</summary>
        public const ushort MidiOut = 4;

        /// <summary>MMREG product ID for MIDI In.</summary>
        public const ushort MidiIn = 5;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = 6;

        /// <summary>MMREG product ID for Mw3dx Wave Out.</summary>
        public const ushort Mw3dxWaveOut = 10;

        /// <summary>MMREG product ID for Mw3dx Wave In.</summary>
        public const ushort Mw3dxWaveIn = 11;

        /// <summary>MMREG product ID for Mw3dx MIDI Out.</summary>
        public const ushort Mw3dxMidiOut = 12;

        /// <summary>MMREG product ID for Mw3dx MIDI In.</summary>
        public const ushort Mw3dxMidiIn = 13;

        /// <summary>MMREG product ID for Mw3dx Fm Synth.</summary>
        public const ushort Mw3dxFmSynth = 14;

        /// <summary>MMREG product ID for Mw3dx Gm Synth.</summary>
        public const ushort Mw3dxGmSynth = 15;

        /// <summary>MMREG product ID for Mw3dx Mixer.</summary>
        public const ushort Mw3dxMixer = 16;

        /// <summary>MMREG product ID for Mw3dx auxiliary.</summary>
        public const ushort Mw3dxAux = 17;

        /// <summary>MMREG product ID for Mwave Wave Out.</summary>
        public const ushort MwaveWaveOut = 20;

        /// <summary>MMREG product ID for Mwave Wave In.</summary>
        public const ushort MwaveWaveIn = 21;

        /// <summary>MMREG product ID for Mwave MIDI Out.</summary>
        public const ushort MwaveMidiOut = 22;

        /// <summary>MMREG product ID for Mwave MIDI In.</summary>
        public const ushort MwaveMidiIn = 23;

        /// <summary>MMREG product ID for Mwave Mixer.</summary>
        public const ushort MwaveMixer = 24;

        /// <summary>MMREG product ID for Mwave auxiliary.</summary>
        public const ushort MwaveAux = 25;
    }

    /// <summary>MMREG product IDs assigned to Merging Technologies.</summary>
    public static class MergingTechnologies
    {
        /// <summary>MMREG product ID for Mpeg L3.</summary>
        public const ushort MpegL3 = 1;
    }

    /// <summary>MMREG product IDs assigned to Xirlink.</summary>
    public static class Xirlink
    {
        /// <summary>MMREG product ID for Vision Link.</summary>
        public const ushort VisionLink = 1;
    }

    /// <summary>MMREG product IDs assigned to Oti.</summary>
    public static class Oti
    {
        /// <summary>MMREG product ID for Oti611Wave In.</summary>
        public const ushort Oti611WaveIn = 5;

        /// <summary>MMREG product ID for Oti611Wave Out.</summary>
        public const ushort Oti611WaveOut = 6;

        /// <summary>MMREG product ID for Oti611Mixer.</summary>
        public const ushort Oti611Mixer = 7;

        /// <summary>MMREG product ID for Oti611Midi In.</summary>
        public const ushort Oti611MidiIn = 0x12;

        /// <summary>MMREG product ID for Oti611Midi Out.</summary>
        public const ushort Oti611MidiOut = 0x13;
    }

    /// <summary>MMREG product IDs assigned to Aureal.</summary>
    public static class Aureal
    {
        /// <summary>MMREG product ID for Au8820.</summary>
        public const ushort Au8820 = 16;

        /// <summary>MMREG product ID for Au8820Synth.</summary>
        public const ushort Au8820Synth = 17;

        /// <summary>MMREG product ID for Au8820Wave Out.</summary>
        public const ushort Au8820WaveOut = 18;

        /// <summary>MMREG product ID for Au8820Wave In.</summary>
        public const ushort Au8820WaveIn = 19;

        /// <summary>MMREG product ID for Au8820Mixer.</summary>
        public const ushort Au8820Mixer = 20;

        /// <summary>MMREG product ID for Au8820Aux.</summary>
        public const ushort Au8820Aux = 21;

        /// <summary>MMREG product ID for Au8820Midi Out.</summary>
        public const ushort Au8820MidiOut = 22;

        /// <summary>MMREG product ID for Au8820Midi In.</summary>
        public const ushort Au8820MidiIn = 23;

        /// <summary>MMREG product ID for Au8830.</summary>
        public const ushort Au8830 = 32;

        /// <summary>MMREG product ID for Au8830Synth.</summary>
        public const ushort Au8830Synth = 33;

        /// <summary>MMREG product ID for Au8830Wave Out.</summary>
        public const ushort Au8830WaveOut = 34;

        /// <summary>MMREG product ID for Au8830Wave In.</summary>
        public const ushort Au8830WaveIn = 35;

        /// <summary>MMREG product ID for Au8830Mixer.</summary>
        public const ushort Au8830Mixer = 36;

        /// <summary>MMREG product ID for Au8830Aux.</summary>
        public const ushort Au8830Aux = 37;

        /// <summary>MMREG product ID for Au8830Midi Out.</summary>
        public const ushort Au8830MidiOut = 38;

        /// <summary>MMREG product ID for Au8830Midi In.</summary>
        public const ushort Au8830MidiIn = 39;
    }

    /// <summary>MMREG product IDs assigned to Vivo.</summary>
    public static class Vivo
    {
        /// <summary>MMREG product ID for Audio Codec.</summary>
        public const ushort AudioCodec = 1;
    }

    /// <summary>MMREG product IDs assigned to Sharp.</summary>
    public static class Sharp
    {
        /// <summary>MMREG product ID for Mdc MIDI Synth.</summary>
        public const ushort MdcMidiSynth = 1;

        /// <summary>MMREG product ID for Mdc MIDI In.</summary>
        public const ushort MdcMidiIn = 2;

        /// <summary>MMREG product ID for Mdc MIDI Out.</summary>
        public const ushort MdcMidiOut = 3;

        /// <summary>MMREG product ID for Mdc Wave In.</summary>
        public const ushort MdcWaveIn = 4;

        /// <summary>MMREG product ID for Mdc Wave Out.</summary>
        public const ushort MdcWaveOut = 5;

        /// <summary>MMREG product ID for Mdc auxiliary.</summary>
        public const ushort MdcAux = 6;

        /// <summary>MMREG product ID for Mdc Mixer.</summary>
        public const ushort MdcMixer = 10;

        /// <summary>MMREG product ID for Mdc auxiliary Master.</summary>
        public const ushort MdcAuxMaster = 100;

        /// <summary>MMREG product ID for Mdc auxiliary Bass.</summary>
        public const ushort MdcAuxBass = 101;

        /// <summary>MMREG product ID for Mdc auxiliary Treble.</summary>
        public const ushort MdcAuxTreble = 102;

        /// <summary>MMREG product ID for Mdc auxiliary MIDI Vol.</summary>
        public const ushort MdcAuxMidiVol = 103;

        /// <summary>MMREG product ID for Mdc auxiliary Wave Vol.</summary>
        public const ushort MdcAuxWaveVol = 104;

        /// <summary>MMREG product ID for Mdc auxiliary Wave Rvb.</summary>
        public const ushort MdcAuxWaveRvb = 105;

        /// <summary>MMREG product ID for Mdc auxiliary Wave Chr.</summary>
        public const ushort MdcAuxWaveChr = 106;

        /// <summary>MMREG product ID for Mdc auxiliary Vol.</summary>
        public const ushort MdcAuxVol = 107;

        /// <summary>MMREG product ID for Mdc auxiliary Rvb.</summary>
        public const ushort MdcAuxRvb = 108;

        /// <summary>MMREG product ID for Mdc auxiliary Chr.</summary>
        public const ushort MdcAuxChr = 109;
    }

    /// <summary>MMREG product IDs assigned to Lucent.</summary>
    public static class Lucent
    {
        /// <summary>MMREG product ID for ACM G723.</summary>
        public const ushort AcmG723 = 0;
    }

    /// <summary>MMREG product IDs assigned to Att.</summary>
    public static class Att
    {
        /// <summary>MMREG product ID for G729a.</summary>
        public const ushort G729a = 1;
    }

    /// <summary>MMREG product IDs assigned to Marian.</summary>
    public static class Marian
    {
        /// <summary>MMREG product ID for Arc44Wave In.</summary>
        public const ushort Arc44WaveIn = 1;

        /// <summary>MMREG product ID for Arc44Wave Out.</summary>
        public const ushort Arc44WaveOut = 2;

        /// <summary>MMREG product ID for Pro Dif24Wave In.</summary>
        public const ushort ProDif24WaveIn = 3;

        /// <summary>MMREG product ID for Pro Dif24Wave Out.</summary>
        public const ushort ProDif24WaveOut = 4;

        /// <summary>MMREG product ID for Arc88Wave In.</summary>
        public const ushort Arc88WaveIn = 5;

        /// <summary>MMREG product ID for Arc88Wave Out.</summary>
        public const ushort Arc88WaveOut = 6;
    }

    /// <summary>MMREG product IDs assigned to Bcb.</summary>
    public static class Bcb
    {
        /// <summary>MMREG product ID for Netboard10.</summary>
        public const ushort Netboard10 = 1;

        /// <summary>MMREG product ID for Tt7510.</summary>
        public const ushort Tt7510 = 2;
    }

    /// <summary>MMREG product IDs assigned to Motion Pixels.</summary>
    public static class MotionPixels
    {
        /// <summary>MMREG product ID for Mvi2.</summary>
        public const ushort Mvi2 = 1;
    }

    /// <summary>MMREG product IDs assigned to Qdesign.</summary>
    public static class Qdesign
    {
        /// <summary>MMREG product ID for ACM Mpeg.</summary>
        public const ushort AcmMpeg = 1;

        /// <summary>MMREG product ID for ACM Qdesign Music.</summary>
        public const ushort AcmQdesignMusic = 2;
    }

    /// <summary>MMREG product IDs assigned to Nmp.</summary>
    public static class Nmp
    {
        /// <summary>MMREG product ID for Ccp Wave In.</summary>
        public const ushort CcpWaveIn = 1;

        /// <summary>MMREG product ID for Ccp Wave Out.</summary>
        public const ushort CcpWaveOut = 2;

        /// <summary>MMREG product ID for ACM Amr.</summary>
        public const ushort AcmAmr = 10;
    }

    /// <summary>MMREG product IDs assigned to Datafusion.</summary>
    public static class Datafusion
    {
        /// <summary>MMREG product ID for Df ACM G726.</summary>
        public const ushort DfAcmG726 = 1;

        /// <summary>MMREG product ID for Df ACM Gsm610.</summary>
        public const ushort DfAcmGsm610 = 2;
    }

    /// <summary>MMREG product IDs assigned to Bercos.</summary>
    public static class Bercos
    {
        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 1;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 2;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 3;
    }

    /// <summary>MMREG product IDs assigned to Onlive.</summary>
    public static class Onlive
    {
        /// <summary>MMREG product ID for Mp Codec.</summary>
        public const ushort MpCodec = 1;
    }

    /// <summary>MMREG product IDs assigned to Phonet.</summary>
    public static class Phonet
    {
        /// <summary>MMREG product ID for Pp Wave Out.</summary>
        public const ushort PpWaveOut = 1;

        /// <summary>MMREG product ID for Pp Wave In.</summary>
        public const ushort PpWaveIn = 2;

        /// <summary>MMREG product ID for Pp Mixer.</summary>
        public const ushort PpMixer = 3;
    }

    /// <summary>MMREG product IDs assigned to Ftr.</summary>
    public static class Ftr
    {
        /// <summary>MMREG product ID for Encoder Wave In.</summary>
        public const ushort EncoderWaveIn = 1;

        /// <summary>MMREG product ID for ACM.</summary>
        public const ushort Acm = 2;
    }

    /// <summary>MMREG product IDs assigned to Enet.</summary>
    public static class Enet
    {
        /// <summary>MMREG product ID for T2000Line In.</summary>
        public const ushort T2000LineIn = 1;

        /// <summary>MMREG product ID for T2000Line Out.</summary>
        public const ushort T2000LineOut = 2;

        /// <summary>MMREG product ID for T2000Handset In.</summary>
        public const ushort T2000HandsetIn = 3;

        /// <summary>MMREG product ID for T2000Handset Out.</summary>
        public const ushort T2000HandsetOut = 4;
    }

    /// <summary>MMREG product IDs assigned to Emagic.</summary>
    public static class Emagic
    {
        /// <summary>MMREG product ID for Unitor8.</summary>
        public const ushort Unitor8 = 1;
    }

    /// <summary>MMREG product IDs assigned to Siprolab.</summary>
    public static class Siprolab
    {
        /// <summary>MMREG product ID for Acelp Net.</summary>
        public const ushort AcelpNet = 1;
    }

    /// <summary>MMREG product IDs assigned to Dictaphone.</summary>
    public static class Dictaphone
    {
        /// <summary>MMREG product ID for G726.</summary>
        public const ushort G726 = 1;
    }

    /// <summary>MMREG product IDs assigned to Rzs.</summary>
    public static class Rzs
    {
        /// <summary>MMREG product ID for ACM Tub Gsm.</summary>
        public const ushort AcmTubGsm = 1;
    }

    /// <summary>MMREG product IDs assigned to Ees.</summary>
    public static class Ees
    {
        /// <summary>MMREG product ID for Pcmidi14.</summary>
        public const ushort Pcmidi14 = 1;

        /// <summary>MMREG product ID for Pcmidi14In.</summary>
        public const ushort Pcmidi14In = 2;

        /// <summary>MMREG product ID for Pcmidi14Out1.</summary>
        public const ushort Pcmidi14Out1 = 3;

        /// <summary>MMREG product ID for Pcmidi14Out2.</summary>
        public const ushort Pcmidi14Out2 = 4;

        /// <summary>MMREG product ID for Pcmidi14Out3.</summary>
        public const ushort Pcmidi14Out3 = 5;

        /// <summary>MMREG product ID for Pcmidi14Out4.</summary>
        public const ushort Pcmidi14Out4 = 6;
    }

    /// <summary>MMREG product IDs assigned to Haftmann.</summary>
    public static class Haftmann
    {
        /// <summary>MMREG product ID for Lpt Dac2.</summary>
        public const ushort LptDac2 = 1;
    }

    /// <summary>MMREG product IDs assigned to Lucid.</summary>
    public static class Lucid
    {
        /// <summary>MMREG product ID for Pci24Wave In.</summary>
        public const ushort Pci24WaveIn = 1;

        /// <summary>MMREG product ID for Pci24Wave Out.</summary>
        public const ushort Pci24WaveOut = 2;
    }

    /// <summary>MMREG product IDs assigned to Headspace.</summary>
    public static class Headspace
    {
        /// <summary>MMREG product ID for Hae Synth.</summary>
        public const ushort HaeSynth = 1;

        /// <summary>MMREG product ID for Hae Wave Out.</summary>
        public const ushort HaeWaveOut = 2;

        /// <summary>MMREG product ID for Hae Wave In.</summary>
        public const ushort HaeWaveIn = 3;

        /// <summary>MMREG product ID for Hae Mixer.</summary>
        public const ushort HaeMixer = 4;
    }

    /// <summary>MMREG product IDs assigned to Unisys.</summary>
    public static class Unisys
    {
        /// <summary>MMREG product ID for ACM Nap.</summary>
        public const ushort AcmNap = 1;
    }

    /// <summary>MMREG product IDs assigned to Luminositi.</summary>
    public static class Luminositi
    {
        /// <summary>MMREG product ID for Sc Wave In.</summary>
        public const ushort ScWaveIn = 1;

        /// <summary>MMREG product ID for Sc Wave Out.</summary>
        public const ushort ScWaveOut = 2;

        /// <summary>MMREG product ID for Sc Wave Mix.</summary>
        public const ushort ScWaveMix = 3;
    }

    /// <summary>MMREG product IDs assigned to Active Voice.</summary>
    public static class ActiveVoice
    {
        /// <summary>MMREG product ID for ACM Vox ADPCM.</summary>
        public const ushort AcmVoxAdpcm = 1;
    }

    /// <summary>MMREG product IDs assigned to Dts.</summary>
    public static class Dts
    {
        /// <summary>MMREG product ID for Ds.</summary>
        public const ushort Ds = 1;
    }

    /// <summary>MMREG product IDs assigned to Softlab Nsk.</summary>
    public static class SoftlabNsk
    {
        /// <summary>MMREG product ID for Frw Wave In.</summary>
        public const ushort FrwWaveIn = 1;

        /// <summary>MMREG product ID for Frw Wave Out.</summary>
        public const ushort FrwWaveOut = 2;

        /// <summary>MMREG product ID for Frw Mixer.</summary>
        public const ushort FrwMixer = 3;

        /// <summary>MMREG product ID for Frw auxiliary.</summary>
        public const ushort FrwAux = 4;
    }

    /// <summary>MMREG product IDs assigned to Fortemedia.</summary>
    public static class Fortemedia
    {
        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 1;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 2;

        /// <summary>MMREG product ID for Fm Sync.</summary>
        public const ushort FmSync = 3;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 4;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = 5;
    }

    /// <summary>MMREG product IDs assigned to Sonorus.</summary>
    public static class Sonorus
    {
        /// <summary>MMREG product ID for Studio.</summary>
        public const ushort Studio = 1;
    }

    /// <summary>MMREG product IDs assigned to I Link.</summary>
    public static class ILink
    {
        /// <summary>MMREG product ID for Voice Coder.</summary>
        public const ushort VoiceCoder = 1;
    }

    /// <summary>MMREG product IDs assigned to Selsius Systems.</summary>
    public static class SelsiusSystems
    {
        /// <summary>MMREG product ID for Rtp Wave Out.</summary>
        public const ushort RtpWaveOut = 1;

        /// <summary>MMREG product ID for Rtp Wave In.</summary>
        public const ushort RtpWaveIn = 2;
    }

    /// <summary>MMREG product IDs assigned to Admos.</summary>
    public static class Admos
    {
        /// <summary>MMREG product ID for Fm Synth.</summary>
        public const ushort FmSynth = 1;

        /// <summary>MMREG product ID for Qs3a MIDI Out.</summary>
        public const ushort Qs3aMidiOut = 2;

        /// <summary>MMREG product ID for Qs3a MIDI In.</summary>
        public const ushort Qs3aMidiIn = 3;

        /// <summary>MMREG product ID for Qs3a Wave Out.</summary>
        public const ushort Qs3aWaveOut = 4;

        /// <summary>MMREG product ID for Qs3a Wave In.</summary>
        public const ushort Qs3aWaveIn = 5;
    }

    /// <summary>MMREG product IDs assigned to Lexicon.</summary>
    public static class Lexicon
    {
        /// <summary>MMREG product ID for Studio Wave Out.</summary>
        public const ushort StudioWaveOut = 1;

        /// <summary>MMREG product ID for Studio Wave In.</summary>
        public const ushort StudioWaveIn = 2;
    }

    /// <summary>MMREG product IDs assigned to Sgi.</summary>
    public static class Sgi
    {
        /// <summary>MMREG product ID for Sgi320Wave In.</summary>
        public const ushort Sgi320WaveIn = 1;

        /// <summary>MMREG product ID for Sgi320Wave Out.</summary>
        public const ushort Sgi320WaveOut = 2;

        /// <summary>MMREG product ID for Sgi320Mixer.</summary>
        public const ushort Sgi320Mixer = 3;

        /// <summary>MMREG product ID for Sgi540Wave In.</summary>
        public const ushort Sgi540WaveIn = 4;

        /// <summary>MMREG product ID for Sgi540Wave Out.</summary>
        public const ushort Sgi540WaveOut = 5;

        /// <summary>MMREG product ID for Sgi540Mixer.</summary>
        public const ushort Sgi540Mixer = 6;

        /// <summary>MMREG product ID for Rad Adat Mono1Wave In.</summary>
        public const ushort RadAdatMono1WaveIn = 7;

        /// <summary>MMREG product ID for Rad Adat Mono2Wave In.</summary>
        public const ushort RadAdatMono2WaveIn = 8;

        /// <summary>MMREG product ID for Rad Adat Mono3Wave In.</summary>
        public const ushort RadAdatMono3WaveIn = 9;

        /// <summary>MMREG product ID for Rad Adat Mono4Wave In.</summary>
        public const ushort RadAdatMono4WaveIn = 10;

        /// <summary>MMREG product ID for Rad Adat Mono5Wave In.</summary>
        public const ushort RadAdatMono5WaveIn = 11;

        /// <summary>MMREG product ID for Rad Adat Mono6Wave In.</summary>
        public const ushort RadAdatMono6WaveIn = 12;

        /// <summary>MMREG product ID for Rad Adat Mono7Wave In.</summary>
        public const ushort RadAdatMono7WaveIn = 13;

        /// <summary>MMREG product ID for Rad Adat Mono8Wave In.</summary>
        public const ushort RadAdatMono8WaveIn = 14;

        /// <summary>MMREG product ID for Rad Adat Stereo12Wave In.</summary>
        public const ushort RadAdatStereo12WaveIn = 15;

        /// <summary>MMREG product ID for Rad Adat Stereo34Wave In.</summary>
        public const ushort RadAdatStereo34WaveIn = 16;

        /// <summary>MMREG product ID for Rad Adat Stereo56Wave In.</summary>
        public const ushort RadAdatStereo56WaveIn = 17;

        /// <summary>MMREG product ID for Rad Adat Stereo78Wave In.</summary>
        public const ushort RadAdatStereo78WaveIn = 18;

        /// <summary>MMREG product ID for Rad Adat8Chan Wave In.</summary>
        public const ushort RadAdat8ChanWaveIn = 19;

        /// <summary>MMREG product ID for Rad Adat Mono1Wave Out.</summary>
        public const ushort RadAdatMono1WaveOut = 20;

        /// <summary>MMREG product ID for Rad Adat Mono2Wave Out.</summary>
        public const ushort RadAdatMono2WaveOut = 21;

        /// <summary>MMREG product ID for Rad Adat Mono3Wave Out.</summary>
        public const ushort RadAdatMono3WaveOut = 22;

        /// <summary>MMREG product ID for Rad Adat Mono4Wave Out.</summary>
        public const ushort RadAdatMono4WaveOut = 23;

        /// <summary>MMREG product ID for Rad Adat Mono5Wave Out.</summary>
        public const ushort RadAdatMono5WaveOut = 24;

        /// <summary>MMREG product ID for Rad Adat Mono6Wave Out.</summary>
        public const ushort RadAdatMono6WaveOut = 25;

        /// <summary>MMREG product ID for Rad Adat Mono7Wave Out.</summary>
        public const ushort RadAdatMono7WaveOut = 26;

        /// <summary>MMREG product ID for Rad Adat Mono8Wave Out.</summary>
        public const ushort RadAdatMono8WaveOut = 27;

        /// <summary>MMREG product ID for Rad Adat Stereo12Wave Out.</summary>
        public const ushort RadAdatStereo12WaveOut = 28;

        /// <summary>MMREG product ID for Rad Adat Stereo32Wave Out.</summary>
        public const ushort RadAdatStereo32WaveOut = 29;

        /// <summary>MMREG product ID for Rad Adat Stereo56Wave Out.</summary>
        public const ushort RadAdatStereo56WaveOut = 30;

        /// <summary>MMREG product ID for Rad Adat Stereo78Wave Out.</summary>
        public const ushort RadAdatStereo78WaveOut = 31;

        /// <summary>MMREG product ID for Rad Adat8Chan Wave Out.</summary>
        public const ushort RadAdat8ChanWaveOut = 32;

        /// <summary>MMREG product ID for Rad Aes Mono1Wave In.</summary>
        public const ushort RadAesMono1WaveIn = 33;

        /// <summary>MMREG product ID for Rad Aes Mono2Wave In.</summary>
        public const ushort RadAesMono2WaveIn = 34;

        /// <summary>MMREG product ID for Rad Aes Stereo Wave In.</summary>
        public const ushort RadAesStereoWaveIn = 35;

        /// <summary>MMREG product ID for Rad Aes Mono1Wave Out.</summary>
        public const ushort RadAesMono1WaveOut = 36;

        /// <summary>MMREG product ID for Rad Aes Mono2Wave Out.</summary>
        public const ushort RadAesMono2WaveOut = 37;

        /// <summary>MMREG product ID for Rad Aes Stereo Wave Out.</summary>
        public const ushort RadAesStereoWaveOut = 38;
    }

    /// <summary>MMREG product IDs assigned to Ipi.</summary>
    public static class Ipi
    {
        /// <summary>MMREG product ID for ACM Hsx.</summary>
        public const ushort AcmHsx = 1;

        /// <summary>MMREG product ID for ACM Rpelp.</summary>
        public const ushort AcmRpelp = 2;

        /// <summary>MMREG product ID for Wf Asss.</summary>
        public const ushort WfAsss = 3;

        /// <summary>MMREG product ID for At Wave Out.</summary>
        public const ushort AtWaveOut = 4;

        /// <summary>MMREG product ID for At Wave In.</summary>
        public const ushort AtWaveIn = 5;

        /// <summary>MMREG product ID for At Mixer.</summary>
        public const ushort AtMixer = 6;
    }

    /// <summary>MMREG product IDs assigned to Ice.</summary>
    public static class Ice
    {
        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 1;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 2;

        /// <summary>MMREG product ID for Mt Wave Out.</summary>
        public const ushort MtWaveOut = 3;

        /// <summary>MMREG product ID for Mt Wave In.</summary>
        public const ushort MtWaveIn = 4;

        /// <summary>MMREG product ID for MIDI Out1.</summary>
        public const ushort MidiOut1 = 5;

        /// <summary>MMREG product ID for MIDI In1.</summary>
        public const ushort MidiIn1 = 6;

        /// <summary>MMREG product ID for MIDI Out2.</summary>
        public const ushort MidiOut2 = 7;

        /// <summary>MMREG product ID for MIDI In2.</summary>
        public const ushort MidiIn2 = 8;

        /// <summary>MMREG product ID for Synth.</summary>
        public const ushort Synth = 9;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 10;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = 11;
    }

    /// <summary>MMREG product IDs assigned to Vqst.</summary>
    public static class Vqst
    {
        /// <summary>MMREG product ID for Vqc1.</summary>
        public const ushort Vqc1 = 1;

        /// <summary>MMREG product ID for Vqc2.</summary>
        public const ushort Vqc2 = 2;
    }

    /// <summary>MMREG product IDs assigned to Etek.</summary>
    public static class Etek
    {
        /// <summary>MMREG product ID for Kwik MIDI MIDI In.</summary>
        public const ushort KwikMidiMidiIn = 1;

        /// <summary>MMREG product ID for Kwik MIDI MIDI Out.</summary>
        public const ushort KwikMidiMidiOut = 2;
    }

    /// <summary>MMREG product IDs assigned to Internet.</summary>
    public static class Internet
    {
        /// <summary>MMREG product ID for Ssw MIDI Out.</summary>
        public const ushort SswMidiOut = 10;

        /// <summary>MMREG product ID for Ssw MIDI In.</summary>
        public const ushort SswMidiIn = 11;

        /// <summary>MMREG product ID for Ssw Wave Out.</summary>
        public const ushort SswWaveOut = 12;

        /// <summary>MMREG product ID for Ssw Wave In.</summary>
        public const ushort SswWaveIn = 13;
    }

    /// <summary>MMREG product IDs assigned to Sony.</summary>
    public static class Sony
    {
        /// <summary>MMREG product ID for ACM Scx.</summary>
        public const ushort AcmScx = 1;
    }

    /// <summary>MMREG product IDs assigned to Uher Informatic.</summary>
    public static class UherInformatic
    {
        /// <summary>MMREG product ID for ACM ADPCM.</summary>
        public const ushort AcmAdpcm = 1;
    }

    /// <summary>MMREG product IDs assigned to Sydec Nv.</summary>
    public static class SydecNv
    {
        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 1;

        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 2;
    }

    /// <summary>MMREG product IDs assigned to Flexion.</summary>
    public static class Flexion
    {
        /// <summary>MMREG product ID for X300Wave In.</summary>
        public const ushort X300WaveIn = 1;

        /// <summary>MMREG product ID for X300Wave Out.</summary>
        public const ushort X300WaveOut = 2;
    }

    /// <summary>MMREG product IDs assigned to Via.</summary>
    public static class Via
    {
        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 1;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 2;

        /// <summary>MMREG product ID for Mixer.</summary>
        public const ushort Mixer = 3;

        /// <summary>MMREG product ID for auxiliary.</summary>
        public const ushort Aux = 4;

        /// <summary>MMREG product ID for Mpu401Midi Out.</summary>
        public const ushort Mpu401MidiOut = 5;

        /// <summary>MMREG product ID for Mpu401Midi In.</summary>
        public const ushort Mpu401MidiIn = 6;

        /// <summary>MMREG product ID for Swfm Synth.</summary>
        public const ushort SwfmSynth = 7;

        /// <summary>MMREG product ID for Wdm Wave Out.</summary>
        public const ushort WdmWaveOut = 8;

        /// <summary>MMREG product ID for Wdm Wave In.</summary>
        public const ushort WdmWaveIn = 9;

        /// <summary>MMREG product ID for Wdm Mixer.</summary>
        public const ushort WdmMixer = 10;

        /// <summary>MMREG product ID for Wdm Mpu401Midi Out.</summary>
        public const ushort WdmMpu401MidiOut = 11;

        /// <summary>MMREG product ID for Wdm Mpu401Midi In.</summary>
        public const ushort WdmMpu401MidiIn = 12;
    }

    /// <summary>MMREG product IDs assigned to Micronas.</summary>
    public static class Micronas
    {
        /// <summary>MMREG product ID for Sc4.</summary>
        public const ushort Sc4 = 1;

        /// <summary>MMREG product ID for Clp833.</summary>
        public const ushort Clp833 = 2;
    }

    /// <summary>MMREG product IDs assigned to Hp.</summary>
    public static class Hp
    {
        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 1;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 2;
    }

    /// <summary>MMREG product IDs assigned to Quick Audio.</summary>
    public static class QuickAudio
    {
        /// <summary>MMREG product ID for Mini MIDI.</summary>
        public const ushort MiniMidi = 1;

        /// <summary>MMREG product ID for Maxi MIDI.</summary>
        public const ushort MaxiMidi = 2;
    }

    /// <summary>MMREG product IDs assigned to Iccc.</summary>
    public static class Iccc
    {
        /// <summary>MMREG product ID for Una3Wave In.</summary>
        public const ushort Una3WaveIn = 1;

        /// <summary>MMREG product ID for Una3Wave Out.</summary>
        public const ushort Una3WaveOut = 2;

        /// <summary>MMREG product ID for Una3Aux.</summary>
        public const ushort Una3Aux = 3;

        /// <summary>MMREG product ID for Una3Mixer.</summary>
        public const ushort Una3Mixer = 4;
    }

    /// <summary>MMREG product IDs assigned to Three Com.</summary>
    public static class ThreeCom
    {
        /// <summary>MMREG product ID for Cb Mixer.</summary>
        public const ushort CbMixer = 1;

        /// <summary>MMREG product ID for Cb Wave In.</summary>
        public const ushort CbWaveIn = 2;

        /// <summary>MMREG product ID for Cb Wave Out.</summary>
        public const ushort CbWaveOut = 3;
    }

    /// <summary>MMREG product IDs assigned to Mindmaker.</summary>
    public static class Mindmaker
    {
        /// <summary>MMREG product ID for Gc Wave In.</summary>
        public const ushort GcWaveIn = 1;

        /// <summary>MMREG product ID for Gc Wave Out.</summary>
        public const ushort GcWaveOut = 2;

        /// <summary>MMREG product ID for Gc Mixer.</summary>
        public const ushort GcMixer = 3;
    }

    /// <summary>MMREG product IDs assigned to Telekol.</summary>
    public static class Telekol
    {
        /// <summary>MMREG product ID for Wave Out.</summary>
        public const ushort WaveOut = 1;

        /// <summary>MMREG product ID for Wave In.</summary>
        public const ushort WaveIn = 2;
    }

    /// <summary>MMREG product IDs assigned to Algo Vision.</summary>
    public static class AlgoVision
    {
        /// <summary>MMREG product ID for Vb80Wave Out.</summary>
        public const ushort Vb80WaveOut = 1;

        /// <summary>MMREG product ID for Vb80Wave In.</summary>
        public const ushort Vb80WaveIn = 2;

        /// <summary>MMREG product ID for Vb80Mixer.</summary>
        public const ushort Vb80Mixer = 3;

        /// <summary>MMREG product ID for Vb80Aux.</summary>
        public const ushort Vb80Aux = 4;

        /// <summary>MMREG product ID for Vb80Aux2.</summary>
        public const ushort Vb80Aux2 = 5;
    }
}