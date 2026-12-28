using System;
using UnityEngine;

public static class NsoFPS
{
    public const int FPS_30 = 30;
    public const int FPS_60 = 60;
    public const int FPS_90 = 90;
    public const int FPS_120 = 120;
    public const int FPS_BACKGROUND_PC = 15;
    public const string RMS_KEY = "nso_target_fps";
    private const string PREF_KEY = "nso_target_fps_int";

    public static int CurrentFPS = FPS_60;
    private static bool _backgroundThrottled;

    public static bool IsBackgroundThrottled => _backgroundThrottled;

    public static int Normalize(int fps)
    {
        if (fps == FPS_30 || fps == FPS_60 || fps == FPS_90 || fps == FPS_120) return fps;
        return FPS_60;
    }

    public static int Load()
    {
        if (PlayerPrefs.HasKey(PREF_KEY))
        {
            return Normalize(PlayerPrefs.GetInt(PREF_KEY, FPS_60));
        }
        int fps = RMS.loadRMSInt(RMS_KEY);
        if (fps <= 0) fps = FPS_60;
        int normalized = Normalize(fps);
        if (!MultiTabManager.IsResetting)
        {
            PlayerPrefs.SetInt(PREF_KEY, normalized);
            PlayerPrefs.Save();
        }
        return normalized;
    }

    public static void ApplyLoaded()
    {
        _backgroundThrottled = false;
        Apply(Load(), false);
    }

    public static void ReapplyRuntime()
    {
        ApplyRuntimeFramePacing();
    }

    public static void SetBackgroundThrottle(bool throttled)
    {
        if (!Main.isPC) throttled = false;
        if (_backgroundThrottled == throttled) return;
        _backgroundThrottled = throttled;
        ApplyRuntimeFramePacing();
    }

    public static void Apply(int fps)
    {
        Apply(fps, true);
    }

    public static void Apply(int fps, bool save)
    {
        CurrentFPS = Normalize(fps);
        if (save && !MultiTabManager.IsResetting)
        {
            PlayerPrefs.SetInt(PREF_KEY, CurrentFPS);
            if (CurrentFPS >= 0 && CurrentFPS <= 127)
            {
                RMS.saveRMSInt(RMS_KEY, CurrentFPS);
            }
            PlayerPrefs.Save();
        }
        ApplyRuntimeFramePacing();
    }

    private static void ApplyRuntimeFramePacing()
    {
        QualitySettings.antiAliasing = 0;
        Application.runInBackground = true;
        // Không để 0.5f vì 0.5 = FixedUpdate 2 lần/giây, gây giật/lag nặng.
        Time.fixedDeltaTime = 1f / 30f;

        if (Main.isPC)
        {
            if (_backgroundThrottled)
            {
                // Hạ render xuống 15 FPS khi cửa sổ PC không focus/thu nhỏ (Auto/Logic FixedUpdate vẫn giữ 100% tốc độ)
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = FPS_BACKGROUND_PC;
                return;
            }

            // Dùng Hardware VSync khi tần số quét màn hình chia hết CurrentFPS để tránh Unity spin-wait đốt 1 core CPU
            double refreshHz = Screen.currentResolution.refreshRateRatio.value;
            if (refreshHz >= 25.0 && refreshHz <= 480.0)
            {
                int divisor = Mathf.RoundToInt((float)(refreshHz / CurrentFPS));
                if (divisor >= 1 && divisor <= 4 && System.Math.Abs(refreshHz / divisor - CurrentFPS) <= 2.5)
                {
                    QualitySettings.vSyncCount = divisor;
                    Application.targetFrameRate = -1;
                    return;
                }
            }
        }

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = CurrentFPS;
    }

    public static string Label()
    {
        return CurrentFPS + " FPS";
    }
}
