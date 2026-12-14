using UnityEngine;

public static class NsoFPS
{
    public const int FPS_60 = 60;
    public const int FPS_90 = 90;
    public const int FPS_120 = 120;
    public const string RMS_KEY = "nso_target_fps";

    public static int CurrentFPS = FPS_60;

    public static int Normalize(int fps)
    {
        if (fps == FPS_60 || fps == FPS_90 || fps == FPS_120) return fps;
        return FPS_60;
    }

    public static int Load()
    {
        int fps = RMS.loadRMSInt(RMS_KEY);
        if (fps <= 0) fps = FPS_60;
        return Normalize(fps);
    }

    public static void ApplyLoaded()
    {
        Apply(Load(), false);
    }

    public static void Apply(int fps)
    {
        Apply(fps, true);
    }

    public static void Apply(int fps, bool save)
    {
        CurrentFPS = Normalize(fps);
        if (save) RMS.saveRMSInt(RMS_KEY, CurrentFPS);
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
