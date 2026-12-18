using UnityEngine;

public class VoiceChatData
{

    public sealed class __TabState
    {
        public int _nextId;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_VoiceChatData;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_VoiceChatData = s;
            }
            return s;
        }
    }
    public const sbyte EXTRA_TYPE = 1;
    public const sbyte CODEC_IMA_ADPCM = 1;
    public const int SAMPLE_RATE = 8000;
    public const int MAX_DURATION_MS = 15000;
    public const int MAX_ENCODED_BYTES = 64000;

    public sbyte codec;
    public short durationMs;
    public byte[] data;
    public AudioClip clip;
    public string id;
    private static ref int _nextId => ref _S._nextId;

    public VoiceChatData(sbyte codec, short durationMs, byte[] data)
    {
        this.codec = codec;
        this.durationMs = durationMs;
        this.data = data;
        id = "voice_" + (++_nextId);
    }

    public int DurationSeconds
    {
        get
        {
            int ms = durationMs;
            if (ms < 0) ms += 65536;
            return System.Math.Max(1, (ms + 999) / 1000);
        }
    }
}

public static class VoiceAdpcmCodec
{
    private static readonly int[] StepTable =
    {
        7, 8, 9, 10, 11, 12, 13, 14, 16, 17, 19, 21, 23, 25, 28, 31,
        34, 37, 41, 45, 50, 55, 60, 66, 73, 80, 88, 97, 107, 118, 130, 143,
        157, 173, 190, 209, 230, 253, 279, 307, 337, 371, 408, 449, 494, 544,
        598, 658, 724, 796, 876, 963, 1060, 1166, 1282, 1411, 1552, 1707,
        1878, 2066, 2272, 2499, 2749, 3024, 3327, 3660, 4026, 4428, 4871, 5358,
        5894, 6484, 7132, 7845, 8630, 9493, 10442, 11487, 12635, 13899, 15289,
        16818, 18500, 20350, 22385, 24623, 27086, 29794, 32767
    };

    private static readonly int[] IndexTable = { -1, -1, -1, -1, 2, 4, 6, 8 };

    public static byte[] EncodeFromClip(AudioClip clip, int sampleCount)
    {
        if (clip == null || sampleCount <= 0) return null;
        int channels = clip.channels;
        int frequency = clip.frequency;
        float[] src = new float[sampleCount * channels];
        clip.GetData(src, 0);
        int outSamples = System.Math.Max(1, sampleCount * VoiceChatData.SAMPLE_RATE / frequency);
        short[] pcm = new short[outSamples];
        for (int i = 0; i < outSamples; i++)
        {
            int srcFrame = i * frequency / VoiceChatData.SAMPLE_RATE;
            if (srcFrame >= sampleCount) srcFrame = sampleCount - 1;
            float mixed = 0f;
            int baseIdx = srcFrame * channels;
            for (int ch = 0; ch < channels; ch++) mixed += src[baseIdx + ch];
            mixed /= channels;
            mixed = Mathf.Clamp(mixed, -1f, 1f);
            pcm[i] = (short)(mixed * 32767f);
        }
        return EncodePcm16(pcm);
    }

    public static AudioClip DecodeToClip(VoiceChatData voice)
    {
        if (voice == null || voice.codec != VoiceChatData.CODEC_IMA_ADPCM || voice.data == null) return null;
        float[] samples = DecodeToFloat(voice.data);
        if (samples == null || samples.Length == 0) return null;
        AudioClip clip = AudioClip.Create(voice.id, samples.Length, 1, VoiceChatData.SAMPLE_RATE, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private static byte[] EncodePcm16(short[] pcm)
    {
        if (pcm == null || pcm.Length == 0) return null;
        byte[] output = new byte[4 + ((pcm.Length - 1) + 1) / 2];
        int predictor = pcm[0];
        int index = 0;
        output[0] = (byte)(predictor & 0xFF);
        output[1] = (byte)((predictor >> 8) & 0xFF);
        output[2] = (byte)index;
        output[3] = 0;
        int outPos = 4;
        bool highNibble = false;
        byte packed = 0;
        for (int i = 1; i < pcm.Length; i++)
        {
            int code = EncodeNibble(pcm[i], ref predictor, ref index);
            if (!highNibble)
            {
                packed = (byte)(code & 0x0F);
                highNibble = true;
            }
            else
            {
                output[outPos++] = (byte)(packed | ((code & 0x0F) << 4));
                highNibble = false;
            }
        }
        if (highNibble) output[outPos++] = packed;
        if (outPos == output.Length) return output;
        byte[] trimmed = new byte[outPos];
        System.Array.Copy(output, trimmed, outPos);
        return trimmed;
    }

    private static int EncodeNibble(short sample, ref int predictor, ref int index)
    {
        int step = StepTable[index];
        int diff = sample - predictor;
        int code = 0;
        if (diff < 0)
        {
            code = 8;
            diff = -diff;
        }
        int tempStep = step;
        if (diff >= tempStep) { code |= 4; diff -= tempStep; }
        tempStep >>= 1;
        if (diff >= tempStep) { code |= 2; diff -= tempStep; }
        tempStep >>= 1;
        if (diff >= tempStep) code |= 1;
        ApplyNibble(code, ref predictor, ref index);
        return code;
    }

    private static float[] DecodeToFloat(byte[] data)
    {
        if (data.Length < 4) return null;
        int predictor = (short)(data[0] | (data[1] << 8));
        int index = data[2];
        if (index < 0) index = 0;
        if (index > 88) index = 88;
        int sampleCount = 1 + (data.Length - 4) * 2;
        float[] samples = new float[sampleCount];
        samples[0] = predictor / 32768f;
        int outPos = 1;
        for (int i = 4; i < data.Length; i++)
        {
            int b = data[i];
            DecodeNibbleToFloat(b & 0x0F, ref predictor, ref index, samples, ref outPos);
            DecodeNibbleToFloat((b >> 4) & 0x0F, ref predictor, ref index, samples, ref outPos);
        }
        return samples;
    }

    private static void DecodeNibbleToFloat(int code, ref int predictor, ref int index, float[] samples, ref int outPos)
    {
        if (outPos >= samples.Length) return;
        ApplyNibble(code, ref predictor, ref index);
        samples[outPos++] = predictor / 32768f;
    }

    private static void ApplyNibble(int code, ref int predictor, ref int index)
    {
        int step = StepTable[index];
        int diffq = step >> 3;
        if ((code & 4) != 0) diffq += step;
        if ((code & 2) != 0) diffq += step >> 1;
        if ((code & 1) != 0) diffq += step >> 2;
        predictor += ((code & 8) != 0) ? -diffq : diffq;
        if (predictor > 32767) predictor = 32767;
        if (predictor < -32768) predictor = -32768;
        index += IndexTable[code & 7];
        if (index < 0) index = 0;
        if (index > 88) index = 88;
    }
}
