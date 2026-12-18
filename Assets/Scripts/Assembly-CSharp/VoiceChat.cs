using System;
using UnityEngine;

public static class VoiceChat
{

    public sealed class __TabState
    {
        public Image imgVoice;
        public Image imgVoicef;
        public Image imgKeyBoard;
        public Image imgKeyBoardf;
        public Image[] imgVoiceLevels;
        public Image[] imgSpeakerFrames;
        public bool isMode;
        public long _voiceSendCooldownUntil;
        public AudioClip _voiceRecordClip;
        public string _voiceDeviceName;
        public long _voiceRecordStartMs;
        public bool _isVoiceRecording;
        public bool _voicePressActive;
        public bool _voiceAwaitRelease;
        public bool _voicePendingStart;
        public long _voicePressStartMs;
        public int _voiceLevelFrame;
        public long _voiceMeterLastSmoothMs;
        public float[] _voiceLevelSamples;
        public VoiceChatData _playingVoice;
        public AudioSource _voiceAudioSource;
        public MyVector _autoPlayQueue;
    }

    private static void _InitTabState(__TabState s)
    {
        s.imgVoiceLevels = new Image[7];
        s.imgSpeakerFrames = new Image[4];
        s._voiceLevelSamples = new float[128];
        s._autoPlayQueue = new MyVector();
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_VoiceChat;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_VoiceChat = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref Image imgVoice => ref _S.imgVoice;
    public static ref Image imgVoicef => ref _S.imgVoicef;
    public static ref Image imgKeyBoard => ref _S.imgKeyBoard;
    public static ref Image imgKeyBoardf => ref _S.imgKeyBoardf;
    public static ref Image[] imgVoiceLevels => ref _S.imgVoiceLevels;
    public static ref Image[] imgSpeakerFrames => ref _S.imgSpeakerFrames;
    public static ref bool isMode => ref _S.isMode;

    private const int VOICE_SEND_COOLDOWN_MS = 5000;
    public const int VOICE_RECORD_MAX_MS = 15000;
    private const int VOICE_RECORD_MIN_MS = 1000;
    private const int VOICE_HOLD_START_DELAY_MS = 180;
    private const int VOICE_SAMPLE_RATE = 16000;
    private const int VOICE_METER_STEP_MS = 55;
    private const float VOICE_METER_RMS_GAIN = 32f;
    private const float VOICE_METER_CURVE_POW = 0.42f;
    public const int SPEAKER_VISUAL_W = 9;
    public const int SPEAKER_GAP = 2;
    public const int BUBBLE_MIN_CONTENT_W = 24;
    private static ref long _voiceSendCooldownUntil => ref _S._voiceSendCooldownUntil;
    private static ref AudioClip _voiceRecordClip => ref _S._voiceRecordClip;
    private static ref string _voiceDeviceName => ref _S._voiceDeviceName;
    private static ref long _voiceRecordStartMs => ref _S._voiceRecordStartMs;
    private static ref bool _isVoiceRecording => ref _S._isVoiceRecording;
    private static ref bool _voicePressActive => ref _S._voicePressActive;
    private static ref bool _voiceAwaitRelease => ref _S._voiceAwaitRelease;
    private static ref bool _voicePendingStart => ref _S._voicePendingStart;
    private static ref long _voicePressStartMs => ref _S._voicePressStartMs;
    private static ref int _voiceLevelFrame => ref _S._voiceLevelFrame;
    private static ref long _voiceMeterLastSmoothMs => ref _S._voiceMeterLastSmoothMs;
    private static float[] _voiceLevelSamples => _S._voiceLevelSamples;
    private static ref VoiceChatData _playingVoice => ref _S._playingVoice;
    private static ref AudioSource _voiceAudioSource => ref _S._voiceAudioSource;
    private static ref MyVector _autoPlayQueue => ref _S._autoPlayQueue;

    private class AutoPlayEntry
    {
        public int chatType;
        public string ownerName;
        public string sender;
        public VoiceChatData voice;
    }

    public static bool IsRecording { get { return _isVoiceRecording; } }
    public static bool IsActive { get { return _voicePressActive || _voicePendingStart || _isVoiceRecording; } }
    public static bool IsPendingStart { get { return _voicePendingStart; } }
    public static long RecordStartMs { get { return _voiceRecordStartMs; } }

    public static void EnqueueAutoPlay(int chatType, string ownerName, string sender, VoiceChatData voice)
    {
        if (voice == null) return;
        if (!CanAutoPlay(chatType, ownerName)) return;
        _autoPlayQueue.addElement(new AutoPlayEntry
        {
            chatType = chatType,
            ownerName = ownerName,
            sender = sender,
            voice = voice
        });
    }

    public static void UpdateAutoPlay()
    {
        UpdatePlayback();
        if (IsPlaybackBusy()) return;

        while (_autoPlayQueue.size() > 0)
        {
            AutoPlayEntry entry = (AutoPlayEntry)_autoPlayQueue.elementAt(0);
            _autoPlayQueue.removeElementAt(0);
            if (entry == null || entry.voice == null) continue;
            if (!CanAutoPlay(entry.chatType, entry.ownerName)) continue;
            Play(entry.voice);
            return;
        }
    }

    public static void ResetPressState()
    {
        _voicePressActive = false;
        _voicePendingStart = false;
        _voicePressStartMs = 0L;
    }

    public static void ResetState()
    {
        StopRecording(true, false, true);
        _voiceAwaitRelease = false;
        _voicePendingStart = false;
        _voicePressStartMs = 0L;
        _voiceLevelFrame = 0;
    }

    public static void ToggleMode(TField tf)
    {
        if (_isVoiceRecording) StopRecording(true, false);
        isMode = !isMode;
        _voicePressActive = false;
        _voicePendingStart = false;
        _voiceAwaitRelease = false;
        _voicePressStartMs = 0L;
        if (tf != null)
        {
            if (isMode) tf.setFocus(false);
            else tf.setFocusWithKb(true);
        }
    }

    public static void ExitMode(TField tf)
    {
        if (_isVoiceRecording) StopRecording(true, false);
        isMode = false;
        if (tf != null) tf.setFocusWithKb(true);
    }

    public static void StopRecording(bool discard, bool notifyTooShort, bool suppressDiscardMessage = false)
    {
        _voicePendingStart = false;
        bool wasRecording = _isVoiceRecording;
        if (!wasRecording)
        {
            _voicePressActive = false;
            _voiceLevelFrame = 0;
            _voiceMeterLastSmoothMs = 0L;
            return;
        }

        int recordedSamples = 0;
        try
        {
            if (!string.IsNullOrEmpty(_voiceDeviceName))
                recordedSamples = Microphone.GetPosition(_voiceDeviceName);
        }
        catch { }

        AudioClip recordedClip = _voiceRecordClip;

        try
        {
            if (!string.IsNullOrEmpty(_voiceDeviceName))
                Microphone.End(_voiceDeviceName);
        }
        catch { }

        int recordedMs = recordedSamples > 0
            ? recordedSamples * 1000 / VOICE_SAMPLE_RATE
            : (int)(mSystem.currentTimeMillis() - _voiceRecordStartMs);

        _voiceRecordClip = null;
        _voiceDeviceName = null;
        _voiceRecordStartMs = 0L;
        _isVoiceRecording = false;
        _voicePressActive = false;
        _voicePressStartMs = 0L;
        _voiceLevelFrame = 0;
        _voiceMeterLastSmoothMs = 0L;

        if (discard)
        {
            if (!suppressDiscardMessage)
                InfoMe.addInfo("Đã hủy ghi âm", 15, mFont.tahoma_7_yellow);
            return;
        }
        if (notifyTooShort && recordedMs < VOICE_RECORD_MIN_MS)
        {
            InfoMe.addInfo("Voice Quá Ngắn", 15, mFont.tahoma_7_red);
        }
        if (!(notifyTooShort && recordedMs < VOICE_RECORD_MIN_MS))
            SendRecordedVoice(recordedClip, recordedSamples, recordedMs);
    }

    private static void SendRecordedVoice(AudioClip recordedClip, int recordedSamples, int recordedMs)
    {
        try
        {
            long voiceCooldown = GetVoiceSendCooldownRemaining(true);
            if (voiceCooldown > 0)
            {
                InfoMe.addInfo("Voice " + voiceCooldown + "s", 15, mFont.tahoma_7_red);
                return;
            }
            if (recordedClip == null || recordedSamples <= 0 || recordedMs <= 0) return;
            if (recordedMs > VOICE_RECORD_MAX_MS) recordedMs = VOICE_RECORD_MAX_MS;
            byte[] encoded = VoiceAdpcmCodec.EncodeFromClip(recordedClip, recordedSamples);
            if (encoded == null || encoded.Length <= 0)
            {
                InfoMe.addInfo("Khong the ma hoa voice", 15, mFont.tahoma_7_red);
                return;
            }
            if (encoded.Length > VoiceChatData.MAX_ENCODED_BYTES)
            {
                InfoMe.addInfo("Voice qua lon", 15, mFont.tahoma_7_red);
                return;
            }
            string blockMsg;
            if (IsInputBlocked(out blockMsg))
            {
                if (!string.IsNullOrEmpty(blockMsg)) InfoMe.addInfo(blockMsg, 15, mFont.tahoma_7_red);
                return;
            }
            SendVoiceToCurrentTarget((short)recordedMs, VoiceChatData.CODEC_IMA_ADPCM, encoded);
            TinNhan.StartSendCooldown();
            _voiceSendCooldownUntil = mSystem.currentTimeMillis() + VOICE_SEND_COOLDOWN_MS;
        }
        catch (Exception ex)
        {
            Out.LogError("SendRecordedVoice Error: " + ex.Message);
        }
    }

    private static void SendVoiceToCurrentTarget(short durationMs, sbyte codec, byte[] encoded)
    {
        string target = GetSendTarget();
        switch (TinNhan.selectedTabIndex)
        {
            case 2:
                Service.gI().chatVoiceGlobal(durationMs, codec, encoded);
                break;
            case 3:
                Service.gI().chatVoiceClan(durationMs, codec, encoded);
                break;
            case 4:
                Service.gI().chatVoiceParty(durationMs, codec, encoded);
                break;
            case 6:
                if (TinNhan.activePrivateTab != null)
                {
                    Char privateSender = Char.getMyChar();
                    VoiceChatData voice = new VoiceChatData(codec, durationMs, encoded);
                    ChatManager.gI().addChat(TinNhan.activePrivateTab.ownerName, privateSender != null ? privateSender.cName : string.Empty, voice.DurationSeconds + "\"", null, voice);
                    Service.gI().chatVoicePrivate(TinNhan.activePrivateTab.ownerName, durationMs, codec, encoded);
                }
                break;
            default:
                Service.gI().chatVoicePublic(durationMs, codec, encoded);
                break;
        }

        var me = Char.getMyChar();
        if (me != null && IsTrackedChatTarget(target))
        {
            TinNhan.SetCharMeta(me.cName, me.clevel, me.head);
        }
        TinNhan.InvalidateMessageCache();
    }

    private static bool TryStartRecording()
    {
        if (_isVoiceRecording || _voiceAwaitRelease)
        {
            return _isVoiceRecording;
        }

        string[] devices = null;
        try { devices = Microphone.devices; }
        catch { }

        if (devices == null || devices.Length == 0 || string.IsNullOrEmpty(devices[0]))
        {
            InfoMe.addInfo("Không thể khởi động microphone", 15, mFont.tahoma_7_red);
            _voicePressActive = false;
            _voiceAwaitRelease = true;
            return false;
        }

        try
        {
            _voiceDeviceName = devices[0];
            _voiceRecordClip = Microphone.Start(_voiceDeviceName, false, (VOICE_RECORD_MAX_MS / 1000) + 1, VOICE_SAMPLE_RATE);
            if (_voiceRecordClip == null)
                throw new Exception("Microphone.Start returned null");

            _voiceRecordStartMs = mSystem.currentTimeMillis();
            _isVoiceRecording = true;
            _voicePendingStart = false;
            _voiceLevelFrame = 0;
            _voiceMeterLastSmoothMs = 0L;
            return true;
        }
        catch (Exception)
        {
            _voiceRecordClip = null;
            _voiceDeviceName = null;
            _voiceRecordStartMs = 0L;
            _isVoiceRecording = false;
            _voicePressActive = false;
            _voicePendingStart = false;
            _voicePressStartMs = 0L;
            _voiceAwaitRelease = true;
            InfoMe.addInfo("Không thể khởi động microphone", 15, mFont.tahoma_7_red);
            return false;
        }
    }

    private static bool EnsureMicrophoneReady()
    {
        string[] devices = null;
        try { devices = Microphone.devices; }
        catch { }

        if (devices == null || devices.Length == 0 || string.IsNullOrEmpty(devices[0]))
        {
            InfoMe.addInfo("Không thể khởi động microphone", 15, mFont.tahoma_7_red);
            _voicePendingStart = false;
            _voicePressActive = false;
            _voicePressStartMs = 0L;
            _voiceAwaitRelease = true;
            return false;
        }

        return true;
    }

    private static int GetLevelMeterTarget()
    {
        if (!_isVoiceRecording || _voiceRecordClip == null || string.IsNullOrEmpty(_voiceDeviceName)) return 0;

        try
        {
            int pos = Microphone.GetPosition(_voiceDeviceName);
            if (pos <= 0) return 0;

            int sampleCount = _voiceLevelSamples.Length;
            int start = pos - sampleCount;
            if (start < 0) start = 0;
            _voiceRecordClip.GetData(_voiceLevelSamples, start);

            double sumSq = 0.0;
            for (int i = 0; i < sampleCount; i++)
            {
                float s = _voiceLevelSamples[i];
                sumSq += (double)s * (double)s;
            }

            float rms = (float)System.Math.Sqrt(sumSq / sampleCount);
            float boosted = Mathf.Clamp01(rms * VOICE_METER_RMS_GAIN);
            float curved = Mathf.Pow(boosted, VOICE_METER_CURVE_POW);
            int frame = (int)(curved * 6.01f);
            if (frame < 0) frame = 0;
            if (frame > 6) frame = 6;
            return frame;
        }
        catch
        {
            return 0;
        }
    }

    public static Image GetLevelImage(int frame)
    {
        if (frame < 0 || frame >= imgVoiceLevels.Length) return null;
        if (imgVoiceLevels[frame] == null)
            imgVoiceLevels[frame] = GameCanvas.loadImage("/hd/mic-" + frame);
        return imgVoiceLevels[frame];
    }

    public static Image GetSpeakerImage(int frame)
    {
        if (frame < 0) frame = 0;
        if (frame > 3) frame = 3;
        if (imgSpeakerFrames[frame] == null)
            imgSpeakerFrames[frame] = GameCanvas.loadImage("/hd/speaker-" + frame);
        return imgSpeakerFrames[frame];
    }

    private static AudioSource GetAudioSource()
    {
        if (_voiceAudioSource != null) return _voiceAudioSource;
        if (Main.main == null) return null;
        _voiceAudioSource = Main.main.gameObject.AddComponent<AudioSource>();
        _voiceAudioSource.loop = false;
        return _voiceAudioSource;
    }

    public static bool IsPlaying(VoiceChatData voice)
    {
        return voice != null && _playingVoice == voice && _voiceAudioSource != null && _voiceAudioSource.isPlaying;
    }

    public static void UpdatePlayback()
    {
        if (_playingVoice != null && (_voiceAudioSource == null || !_voiceAudioSource.isPlaying))
            _playingVoice = null;
    }

    public static void TogglePlayback(VoiceChatData voice)
    {
        if (voice == null) return;
        if (IsPlaying(voice))
        {
            AudioSource source = GetAudioSource();
            if (source == null) return;
            source.Stop();
            _playingVoice = null;
            return;
        }
        Play(voice);
    }

    private static void Play(VoiceChatData voice)
    {
        if (voice == null) return;
        AudioSource source = GetAudioSource();
        if (source == null) return;
        if (source.isPlaying) source.Stop();
        if (voice.clip == null) voice.clip = VoiceAdpcmCodec.DecodeToClip(voice);
        if (voice.clip == null)
        {
            InfoMe.addInfo("Khong the phat voice", 15, mFont.tahoma_7_red);
            return;
        }
        source.clip = voice.clip;
        source.Play();
        _playingVoice = voice;
    }

    private static bool IsPlaybackBusy()
    {
        return (_voiceAudioSource != null && _voiceAudioSource.isPlaying) ||
               _isVoiceRecording || _voicePressActive || _voicePendingStart;
    }

    public static void UpdateRecordingState()
    {
        if (!_isVoiceRecording) return;

        int targetFrame = GetLevelMeterTarget();
        long now = mSystem.currentTimeMillis();
        if (now - _voiceMeterLastSmoothMs >= VOICE_METER_STEP_MS)
        {
            _voiceMeterLastSmoothMs = now;
            if (_voiceLevelFrame < targetFrame)
                _voiceLevelFrame = System.Math.Min(_voiceLevelFrame + 2, targetFrame);
            else if (_voiceLevelFrame > targetFrame)
                _voiceLevelFrame = System.Math.Max(_voiceLevelFrame - 1, targetFrame);
        }

        long elapsed = mSystem.currentTimeMillis() - _voiceRecordStartMs;
        if (elapsed >= VOICE_RECORD_MAX_MS)
        {
            StopRecording(false, true);
            _voiceAwaitRelease = true;
        }
    }

    public static void PaintRecordingOverlay(mGraphics g, int x, int y, int w, int h)
    {
        if (!isMode || (!_voicePressActive && !_voicePendingStart && !_isVoiceRecording)) return;

        int meterFrame = _isVoiceRecording ? _voiceLevelFrame : 0;
        Image meter = GetLevelImage(meterFrame);
        if (meter == null) return;

        int centerX = x + w / 2;
        int centerY = y + h / 2 - 6;
        g.drawImage(meter, centerX, centerY, mGraphics.HCENTER | mGraphics.VCENTER);

        string label = _isVoiceRecording ? "Thả tay để kết thúc" : "Giữ để nói";
        mFont.tahoma_7b_white.drawString(g, label, centerX, centerY + 26, mFont.CENTER);
    }

    public static bool HandleHoldInput(int sendX, int inputY, int sendW, int inputH)
    {
        if (!isMode) return false;

        bool isInArea = GameCanvas.isPointerHoldIn(sendX, inputY, sendW, inputH);

        if (_voiceAwaitRelease && !GameCanvas.isPointerDown)
        {
            _voiceAwaitRelease = false;
            return false;
        }

        if (_voiceAwaitRelease)
        {
            return true;
        }

        bool isHoldingVoiceButton = GameCanvas.isPointerDown && isInArea;

        if (isHoldingVoiceButton && !_voicePressActive)
        {
            if (!EnsureMicrophoneReady()) return true;
            _voicePressActive = true;
            _voicePendingStart = true;
            _voicePressStartMs = mSystem.currentTimeMillis();
            return true;
        }

        if (isHoldingVoiceButton && _voicePressActive && _voicePendingStart && !_isVoiceRecording)
        {
            if (mSystem.currentTimeMillis() - _voicePressStartMs >= VOICE_HOLD_START_DELAY_MS)
            {
                TryStartRecording();
            }
            return true;
        }

        if (GameCanvas.isPointerDown && _voicePressActive && !isHoldingVoiceButton)
        {
            _voicePendingStart = false;
            StopRecording(true, false);
            _voiceAwaitRelease = true;
            return true;
        }

        if (!GameCanvas.isPointerDown && _voicePressActive)
        {
            if (_voicePendingStart && !_isVoiceRecording)
            {
                ClearPointer();
                _voicePendingStart = false;
                _voicePressActive = false;
                _voicePressStartMs = 0L;
                return false;
            }
            StopRecording(false, true);
            ClearPointer();
            return false;
        }

        return _voicePressActive || _voicePendingStart || _isVoiceRecording;
    }

    private static long GetVoiceSendCooldownRemaining(bool roundToSeconds = false)
    {
        long remaining = _voiceSendCooldownUntil - mSystem.currentTimeMillis();
        if (remaining <= 0) return 0;
        return roundToSeconds ? ((remaining + 999) / 1000) : remaining;
    }

    private static string GetSendTarget()
    {
        switch (TinNhan.selectedTabIndex)
        {
            case 2: return mResources.GLOBALCHAT[0];
            case 3: return mResources.CLANCHAT[0];
            case 4: return mResources.PARTYCHAT[0];
            case 6: return TinNhan.activePrivateTab != null ? TinNhan.activePrivateTab.ownerName : mResources.PUBLICCHAT[0];
            default: return mResources.PUBLICCHAT[0];
        }
    }

    private static bool IsTrackedChatTarget(string target)
    {
        return !string.IsNullOrEmpty(target) &&
               (target.Equals(mResources.PUBLICCHAT[0]) ||
                target.Equals(mResources.GLOBALCHAT[0]) ||
                target.Equals(mResources.CLANCHAT[0]) ||
                target.Equals(mResources.PARTYCHAT[0]) ||
                target.Equals(mResources.SERVER_ALERT));
    }

    private static bool IsInputBlocked(out string msg)
    {
        msg = null;
        var me = Char.getMyChar();
        if (TinNhan.selectedTabIndex == 0)
            { msg = "! Kênh hiện không thể nhập hãy đổi kênh khác"; return true; }
        if (TinNhan.selectedTabIndex == 5) return true;
        if (TinNhan.selectedTabIndex == 3 && me != null && me.cClanName.Equals(string.Empty))
            { msg = "! Hiện không có gia tộc"; return true; }
        if (TinNhan.selectedTabIndex == 4 && (GameScr.vParty == null || GameScr.vParty.size() == 0))
            { msg = "! Hiện không có nhóm"; return true; }
        if (TinNhan.selectedTabIndex == 2 && me != null)
        {
            if (me.clevel < 10) { msg = "! Yêu cầu đạt cấp độ 10 để phát ngôn"; return true; }
            if (me.luong  < 5)  { msg = "! Yêu cầu có ít nhất 5 lượng";         return true; }
        }
        return false;
    }

    private static bool CanAutoPlay(int chatType, string ownerName)
    {
        switch (chatType)
        {
            case 0:
            case 1:
            case 4:
                return GameScr.isVoicePublic;
            case 2:
                return GameScr.isVoicePrivate &&
                       TinNhan.activePrivateTab != null &&
                       !string.IsNullOrEmpty(ownerName) &&
                       ownerName.Equals(TinNhan.activePrivateTab.ownerName);
            case 3: return GameScr.isVoiceWorld;
            default: return false;
        }
    }

    private static void ClearPointer()
    {
        GameCanvas.isPointerDown        = false;
        GameCanvas.isPointerClick       = false;
        GameCanvas.isPointerJustRelease = false;
    }
}
