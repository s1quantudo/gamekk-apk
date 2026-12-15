using UnityEngine;

public static class NsoFPS
{
    public const int FPS_60 = 60;
    public const int FPS_90 = 90;
    public const int FPS_120 = 120;
    public const string RMS_KEY = "nso_target_fps";
    private const string PREF_KEY = "nso_target_fps_int";

    public static int CurrentFPS = FPS_60;

    public static int Normalize(int fps)
    {
        if (fps == FPS_60 || fps == FPS_90 || fps == FPS_120) return fps;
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
        if (!X6Manager.IsResetting)
        {
            PlayerPrefs.SetInt(PREF_KEY, normalized);
            PlayerPrefs.Save();
        }
        return normalized;
    }

    public static void ApplyLoaded()
    {
        Apply(Load(), false);
    }

    public static void ReapplyRuntime()
    {
        Apply(CurrentFPS, false);
    }

    public static void Apply(int fps)
    {
        Apply(fps, true);
    }

    public static void Apply(int fps, bool save)
    {
        CurrentFPS = Normalize(fps);
        if (save && !X6Manager.IsResetting)
        {
            PlayerPrefs.SetInt(PREF_KEY, CurrentFPS);
            if (CurrentFPS >= 0 && CurrentFPS <= 127)
            {
                RMS.saveRMSInt(RMS_KEY, CurrentFPS);
            }
            PlayerPrefs.Save();
        }
        QualitySettings.vSyncCount = 0;
        Application.runInBackground = true;
        Application.targetFrameRate = CurrentFPS;
        // Không để 0.5f vì 0.5 = FixedUpdate 2 lần/giây, gây giật/lag nặng.
        Time.fixedDeltaTime = 1f / 30f;
    }

    public static string Label()
    {
        return CurrentFPS + " FPS";
    }
}
