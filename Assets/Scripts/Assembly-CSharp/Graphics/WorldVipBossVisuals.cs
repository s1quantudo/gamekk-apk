using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Client-side visual & top-most priority dialogue controller for World VIP Boss Độc Cô Cầu Bại (mobId 231).
/// Wire protocol: CMD -124 (SUB_COMMAND_NEW), feature = 14 (Cmd.WORLD_VIP_BOSS_FEATURE).
/// Isolated per GameContext.Current.TabId for X6 multi-tab safety.
/// </summary>
public static class WorldVipBossVisuals
{
    private const sbyte ACT_SYNC_HP = 1;
    private const sbyte ACT_SPEECH_QUEUE = 2;
    private const sbyte ACT_AOE_WARN = 3;
    private const sbyte ACT_AOE_DETONATE = 4;
    private const sbyte ACT_ABSORB_STATE = 5;
    private const sbyte ACT_WIPE_WARN = 6;
    private const sbyte ACT_CLEAR_ALL = 7;

    private const sbyte SYNC_REASON_PLAYER_SCALE = 1;
    private const sbyte SYNC_REASON_ABSORB_HEAL = 2;

    private const sbyte MOOD_AOE = 1;
    private const sbyte MOOD_ABSORB = 2;
    private const sbyte MOOD_WIPE = 3;

    private struct DangerZone
    {
        public int X;
        public int Y;
        public int Radius;
    }

    private sealed class TabState
    {
        public int LastMapId = -999;
        public int LastZoneId = -999;

        // Top-most priority speech queue (5s per sentence, above all UI layers)
        public string SpeechBossName;
        public sbyte SpeechMood;
        public float SpeechSecPerLine = 5f;
        public string[] SpeechLines;
        public float SpeechStartTime;

        // 75/50/25 AoE ground warning zones (3s telegraph)
        public int AoeMobId = -1;
        public float AoeStartTime;
        public float AoeEndTime;
        public DangerZone[] AoeZones;

        // Detonation flash feedback (short 0.4s pulse)
        public float DetonateFlashStart;
        public float DetonateFlashEnd;
        public bool DetonateIsFullMap;
        public DangerZone[] DetonateZones;

        // 40% Absorption shield (30s)
        public int AbsorbMobId = -1;
        public bool AbsorbActive;
        public float AbsorbEndTime;

        // 5% Full-map wipe warning (3s)
        public int WipeMobId = -1;
        public float WipeStartTime;
        public float WipeEndTime;

        // Top-center Raid Boss HP bar smooth trailing animation
        public float SmoothHpFrac = -1f;
        public float LastHpBarTime;

        public void ClearAll()
        {
            SpeechLines = null;
            SpeechStartTime = 0f;
            AoeMobId = -1;
            AoeEndTime = 0f;
            AoeZones = null;
            DetonateFlashEnd = 0f;
            DetonateZones = null;
            AbsorbMobId = -1;
            AbsorbActive = false;
            AbsorbEndTime = 0f;
            WipeMobId = -1;
            WipeEndTime = 0f;
            SmoothHpFrac = -1f;
            LastHpBarTime = 0f;
        }
    }

    private static readonly int[] MILESTONE_PCTS = new int[] { 5, 25, 40, 50, 75 };
    private static readonly Dictionary<int, TabState> _tabs = new Dictionary<int, TabState>();
    private static Texture2D _discTex;
    private static Texture2D _ringTex;

    private static TabState GetState()
    {
        int tabId = (GameContext.Current != null) ? GameContext.Current.TabId : 0;
        TabState st;
        if (!_tabs.TryGetValue(tabId, out st))
        {
            st = new TabState();
            _tabs[tabId] = st;
        }
        return st;
    }

    public static void ClearCurrentTab()
    {
        TabState st = GetState();
        st.ClearAll();
    }

    private static void SyncMapGuard(TabState st)
    {
        int curMap = TileMap.mapID;
        int curZone = TileMap.zoneID;
        if (st.LastMapId != curMap || st.LastZoneId != curZone)
        {
            st.LastMapId = curMap;
            st.LastZoneId = curZone;
            st.ClearAll();
        }
    }

    private static void EnsureCircleTextures()
    {
        if (_discTex == null)
        {
            const int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color32[] px = new Color32[size * size];
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                float dy = (y - half) / half;
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01((1f - dist) * 28f);
                    px[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            _discTex = tex;
        }

        if (_ringTex == null)
        {
            const int size = 128;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            Color32[] px = new Color32[size * size];
            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                float dy = (y - half) / half;
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    float outer = Mathf.Clamp01((1f - dist) * 32f);
                    float inner = Mathf.Clamp01((dist - 0.88f) * 26f);
                    float a = outer * inner;
                    px[y * size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            _ringTex = tex;
        }
    }

    private static string FormatCompactNumber(long val)
    {
        long abs = (val < 0L) ? -val : val;
        if (abs >= 1_000_000_000L)
        {
            double b = abs / 1_000_000_000.0;
            return b.ToString((b == System.Math.Floor(b)) ? "0" : "0.##") + " Tỷ";
        }
        if (abs >= 1_000_000L)
        {
            double m = abs / 1_000_000.0;
            return m.ToString("0.#") + "M";
        }
        if (abs >= 1_000L)
        {
            double k = abs / 1_000.0;
            return k.ToString("0.#") + "K";
        }
        return abs.ToString();
    }

    public static void onMessage(Message msg)
    {
        try
        {
            TabState st = GetState();
            st.LastMapId = TileMap.mapID;
            st.LastZoneId = TileMap.zoneID;
            float now = Time.realtimeSinceStartup;

            sbyte action = msg.reader().readByte();
            switch (action)
            {
                case ACT_SYNC_HP:
                {
                    int mobId = msg.reader().readUnsignedByte();
                    long hp = msg.reader().readLong();
                    long maxHp = msg.reader().readLong();
                    long delta = msg.reader().readLong();
                    sbyte reason = msg.reader().readByte();
                    Mob mob = Mob.get_Mob(mobId);
                    if (mob != null)
                    {
                        mob.hp = hp;
                        mob.maxHp = maxHp;
                        if (reason == SYNC_REASON_PLAYER_SCALE && delta > 0L)
                        {
                            GameScr.startFlyText("+" + FormatCompactNumber(delta) + " HP", mob.x, mob.y - mob.h - 10, 0, -2, mFont.YELLOW);
                        }
                        else if (reason == SYNC_REASON_ABSORB_HEAL && delta > 0L)
                        {
                            GameScr.startFlyText("+" + FormatCompactNumber(delta) + " HẤP THỤ", mob.x, mob.y - mob.h - 10, 0, -2, mFont.GREEN);
                        }
                    }
                    break;
                }
                case ACT_SPEECH_QUEUE:
                {
                    string bossName = msg.reader().readUTF();
                    sbyte mood = msg.reader().readByte();
                    int msPerLine = msg.reader().readInt();
                    int count = msg.reader().readUnsignedByte();
                    if (count > 0 && count <= 16)
                    {
                        string[] lines = new string[count];
                        for (int i = 0; i < count; i++)
                        {
                            lines[i] = msg.reader().readUTF();
                        }
                        st.SpeechBossName = string.IsNullOrEmpty(bossName) ? "Độc Cô Cầu Bại" : bossName;
                        st.SpeechMood = mood;
                        st.SpeechSecPerLine = Mathf.Max(1.0f, msPerLine / 1000f);
                        st.SpeechLines = lines;
                        st.SpeechStartTime = now;
                    }
                    break;
                }
                case ACT_AOE_WARN:
                {
                    int mobId = msg.reader().readUnsignedByte();
                    int durMs = msg.reader().readInt();
                    int count = msg.reader().readUnsignedByte();
                    if (count > 0 && count <= 16)
                    {
                        DangerZone[] arr = new DangerZone[count];
                        for (int i = 0; i < count; i++)
                        {
                            arr[i].X = msg.reader().readShort();
                            arr[i].Y = msg.reader().readShort();
                            arr[i].Radius = msg.reader().readShort();
                        }
                        st.AoeMobId = mobId;
                        st.AoeZones = arr;
                        st.AoeStartTime = now;
                        st.AoeEndTime = now + Mathf.Max(0.25f, durMs / 1000f);
                    }
                    break;
                }
                case ACT_AOE_DETONATE:
                {
                    int mobId = msg.reader().readUnsignedByte();
                    bool isFullMap = msg.reader().readByte() != 0;
                    int count = msg.reader().readUnsignedByte();
                    DangerZone[] arr = (count > 0 && count <= 16) ? new DangerZone[count] : null;
                    for (int i = 0; i < count && i < 16; i++)
                    {
                        arr[i].X = msg.reader().readShort();
                        arr[i].Y = msg.reader().readShort();
                        arr[i].Radius = msg.reader().readShort();
                    }
                    if (isFullMap)
                    {
                        st.WipeEndTime = 0f;
                    }
                    else
                    {
                        st.AoeEndTime = 0f;
                        st.AoeZones = null;
                    }
                    st.DetonateIsFullMap = isFullMap;
                    st.DetonateZones = arr;
                    st.DetonateFlashStart = now;
                    st.DetonateFlashEnd = now + (isFullMap ? 0.65f : 0.40f);
                    break;
                }
                case ACT_ABSORB_STATE:
                {
                    int mobId = msg.reader().readUnsignedByte();
                    bool active = msg.reader().readBoolean();
                    int remMs = msg.reader().readInt();
                    st.AbsorbMobId = mobId;
                    st.AbsorbActive = active && remMs > 0;
                    st.AbsorbEndTime = st.AbsorbActive ? (now + remMs / 1000f) : 0f;
                    break;
                }
                case ACT_WIPE_WARN:
                {
                    int mobId = msg.reader().readUnsignedByte();
                    int durMs = msg.reader().readInt();
                    st.WipeMobId = mobId;
                    st.WipeStartTime = now;
                    st.WipeEndTime = now + Mathf.Max(0.25f, durMs / 1000f);
                    break;
                }
                case ACT_CLEAR_ALL:
                {
                    int mobId = msg.reader().readUnsignedByte();
                    if (st.AoeMobId == mobId) { st.AoeEndTime = 0f; st.AoeZones = null; }
                    if (st.AbsorbMobId == mobId) { st.AbsorbActive = false; st.AbsorbEndTime = 0f; }
                    if (st.WipeMobId == mobId) { st.WipeEndTime = 0f; }
                    break;
                }
            }
        }
        catch (Exception)
        {
        }
    }

    /// <summary>
    /// Draws world-space AoE warning danger zones (right after TileMap, under characters & mobs).
    /// </summary>
    public static void PaintWorldGroundTelegraph(mGraphics g)
    {
        TabState st = GetState();
        SyncMapGuard(st);
        float now = Time.realtimeSinceStartup;

        // 1. Active 3-second warning rings (75% / 50% / 25%)
        if (st.AoeZones != null && st.AoeZones.Length > 0 && now < st.AoeEndTime)
        {
            EnsureCircleTextures();
            float dur = Mathf.Max(0.1f, st.AoeEndTime - st.AoeStartTime);
            float progress = Mathf.Clamp01((now - st.AoeStartTime) / dur);
            float remSec = Mathf.Max(0f, st.AoeEndTime - now);
            float pulse = 0.5f + 0.5f * Mathf.Sin(now * 14f);

            for (int i = 0; i < st.AoeZones.Length; i++)
            {
                DangerZone dz = st.AoeZones[i];
                float diam = dz.Radius * 2f;
                // Base danger area footprint (flattened slightly on Y? No: server checks circular Euclidean distance dx^2+dy^2<=r^2,
                // so a true circle matches the exact server hitbox 1:1!)
                g.drawTextureRotated(_discTex, dz.X, dz.Y, diam, diam, 0f, false, new Color(0.90f, 0.08f, 0.08f, 0.16f + 0.06f * pulse));
                // Expanding inner charge disc showing exact 3s detonation timing
                float innerDiam = Mathf.Max(8f, diam * progress);
                g.drawTextureRotated(_discTex, dz.X, dz.Y, innerDiam, innerDiam, 0f, false, new Color(1.0f, 0.22f, 0.10f, 0.18f + 0.14f * progress));
                // Crisp outer perimeter ring
                g.drawTextureRotated(_ringTex, dz.X, dz.Y, diam, diam, 0f, false, new Color(1.0f, 0.30f + 0.35f * pulse, 0.20f, 0.88f));

                string cdText = "NGUY HIỂM! " + remSec.ToString("0.0") + "s";
                mFont.tahoma_7b_yellow.drawString(g, cdText, dz.X, dz.Y - 12, mFont.CENTER, mFont.tahoma_7_red);
            }
        }
        else if (st.AoeZones != null && now >= st.AoeEndTime)
        {
            st.AoeZones = null;
        }

        // 2. Short detonation flash at AoE zone centers
        if (!st.DetonateIsFullMap && st.DetonateZones != null && now < st.DetonateFlashEnd)
        {
            EnsureCircleTextures();
            float t = Mathf.Clamp01((now - st.DetonateFlashStart) / Mathf.Max(0.05f, st.DetonateFlashEnd - st.DetonateFlashStart));
            float alpha = (1f - t);
            for (int i = 0; i < st.DetonateZones.Length; i++)
            {
                DangerZone dz = st.DetonateZones[i];
                float diam = dz.Radius * 2f * (0.95f + 0.12f * t);
                g.drawTextureRotated(_discTex, dz.X, dz.Y, diam, diam, 0f, false, new Color(1.0f, 0.45f, 0.18f, 0.38f * alpha));
                g.drawTextureRotated(_ringTex, dz.X, dz.Y, diam, diam, 0f, false, new Color(1.0f, 0.85f, 0.45f, 0.85f * alpha));
            }
        }
    }

    /// <summary>
    /// Draws world-space 40% Absorption aura ring & overhead warning label directly on Boss 231.
    /// </summary>
    public static void PaintWorldBossHud(mGraphics g)
    {
        TabState st = GetState();
        SyncMapGuard(st);
        float now = Time.realtimeSinceStartup;
        if (!st.AbsorbActive || now >= st.AbsorbEndTime)
        {
            st.AbsorbActive = false;
            return;
        }
        Mob mob = Mob.get_Mob(st.AbsorbMobId);
        if (mob == null || mob.status == 0 || mob.hp <= 0)
        {
            st.AbsorbActive = false;
            return;
        }

        EnsureCircleTextures();
        float pulse = 0.5f + 0.5f * Mathf.Sin(now * 9f);
        int cx = mob.x;
        int cy = mob.y - mob.h / 2;
        float shieldSize = Mathf.Max(78f, Mathf.Max(mob.w, mob.h) + 26f + pulse * 6f);
        g.drawTextureRotated(_discTex, cx, cy, shieldSize, shieldSize, 0f, false, new Color(0.18f, 0.92f, 0.52f, 0.14f + 0.08f * pulse));
        g.drawTextureRotated(_ringTex, cx, cy, shieldSize, shieldSize, 0f, false, new Color(0.35f, 1.0f, 0.65f, 0.85f));

        int remSec = Mathf.CeilToInt(st.AbsorbEndTime - now);
        string tag = "HẤP THỤ (" + remSec + "s) — NGỪNG ĐÁNH!";
        int tw = mFont.tahoma_7b_yellow.getWidth(tag) + 12;
        int bx = cx - tw / 2;
        int by = mob.y - mob.h - 32;
        g.fillRoundRectAlpha(bx, by, tw, 15, 6, 0x092418, 0.90f);
        g.setColor(0x45FF9E);
        g.drawRoundRect(bx, by, tw, 15, 6, 6);
        mFont.tahoma_7b_yellow.drawStringVCenter(g, tag, cx, by, 15, mFont.CENTER);
    }

    private static bool TryGetAliveBoss231(out Mob boss)
    {
        boss = null;
        if (GameScr.vMob == null)
        {
            return false;
        }
        int n = GameScr.vMob.size();
        for (int i = 0; i < n; i++)
        {
            Mob m = (Mob)GameScr.vMob.elementAt(i);
            if (m != null && m.templateId == 231 && m.status != 0 && m.status != 1 && m.hp > 0L && m.maxHp > 0L)
            {
                boss = m;
                return true;
            }
        }
        return false;
    }

    private static void ComputeTopBossBarRect(int visW, out int x, out int y, out int w, out int h)
    {
        bool isPort = GameCanvas.isPortraitUI();
        if (isPort)
        {
            int bx, by, bw, bh, mx, my, mw, mh;
            GameScr.getPortraitHudBarRect(out bx, out by, out bw, out bh, out mx, out my, out mw, out mh);
            y = my + mh + 3;
            w = System.Math.Min(248, System.Math.Max(120, visW - 12));
            x = (visW - w) / 2;
            h = 28;
            return;
        }
        int topSafeY = (!GameCanvas.isKiemduyet) ? Info.hI : 16;
        int leftBound = 160;
        int rightBound = GameScr.getTopTrayToggleX() - 8;
        int halfW = visW / 2;
        int symHalf = System.Math.Min(halfW - leftBound, rightBound - halfW);
        int symW = symHalf * 2;
        h = 30;
        if (symW >= 210)
        {
            w = System.Math.Min(340, symW);
            x = (visW - w) / 2;
            y = topSafeY + 3;
        }
        else
        {
            w = System.Math.Min(320, System.Math.Max(160, visW - 24));
            x = (visW - w) / 2;
            y = topSafeY + 38;
        }
    }

    /// <summary>
    /// Top-center rounded Raid Boss HP bar for Độc Cô Cầu Bại (mobId 231).
    /// Drawn on GameScr HUD layer (beneath menus/dialogs/popups, above gameplay & minimap).
    /// Shows boss name + active ultimate status, percentage, smooth trailing HP fill,
    /// 5 milestone notches (75/50/40/25/5%), and centered detailed HP numbers.
    /// </summary>
    public static void PaintTopBossHpBar(mGraphics g)
    {
        if (GameCanvas.currentScreen != GameScr.instance || Char.ischangingMap)
        {
            return;
        }
        TabState st = GetState();
        SyncMapGuard(st);

        Mob boss;
        if (!TryGetAliveBoss231(out boss))
        {
            st.SmoothHpFrac = -1f;
            st.LastHpBarTime = 0f;
            return;
        }

        int visW = GameCanvas.w;
        int visH = GameCanvas.h;
        if (visW <= 0 || visH <= 0)
        {
            return;
        }

        float now = Time.realtimeSinceStartup;
        int x, y, w, h;
        ComputeTopBossBarRect(visW, out x, out y, out w, out h);

        g.translate(-g.getTranslateX(), -g.getTranslateY());
        g.setClip(0, 0, visW, visH);

        long hp = boss.hp;
        long maxHp = (boss.maxHp > hp) ? boss.maxHp : hp;
        double hpRatio = (maxHp > 0L) ? ((double)hp / (double)maxHp) : 0.0;
        float hpFrac = Mathf.Clamp01((float)hpRatio);

        float dt = (st.LastHpBarTime > 0f) ? Mathf.Clamp(now - st.LastHpBarTime, 0f, 0.2f) : 0.016f;
        st.LastHpBarTime = now;
        if (st.SmoothHpFrac < 0f || hpFrac > st.SmoothHpFrac)
        {
            st.SmoothHpFrac = hpFrac;
        }
        else
        {
            st.SmoothHpFrac = Mathf.MoveTowards(st.SmoothHpFrac, hpFrac, dt * 0.22f);
        }

        bool absorbActive = st.AbsorbActive && now < st.AbsorbEndTime;
        bool wipeActive = st.WipeEndTime > 0f && now < st.WipeEndTime;
        float pulse = 0.5f + 0.5f * Mathf.Sin(now * 10f);

        int bgCol = wipeActive ? 0x2A060B : (absorbActive ? 0x062016 : 0x16070A);
        int borderCol = wipeActive
            ? ((pulse > 0.5f) ? 0xFF4757 : 0xCC1E2E)
            : (absorbActive ? ((pulse > 0.5f) ? 0x52FFA8 : 0x2BD17F) : 0xD99B32);
        int fillCol = absorbActive ? 0x1EC977 : ((hpFrac <= 0.25f) ? 0xE82A1E : 0xC91C28);
        int sheenCol = absorbActive ? 0x8AFFC6 : 0xFF6B74;

        // Outer rounded container with drop shadow + glass highlight
        g.fillRoundRectAlpha(x + 1, y + 2, w, h, 12, 0x000000, 0.55f);
        g.fillRoundRectAlpha(x, y, w, h, 12, bgCol, 0.90f);
        g.setColor(0xFFFFFF, 0.12f);
        g.fillRect(x + 8, y + 1, w - 16, 1);
        g.setColor(borderCol);
        g.drawRoundRect(x, y, w, h, 12, 12);

        // Header row: Left = boss name (+ active status), Right = exact % HP
        double pctVal = hpRatio * 100.0;
        if (hp > 0L && pctVal < 0.01)
        {
            pctVal = 0.01;
        }
        string pctText = pctVal.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + "%";
        int pctW = mFont.tahoma_7b_white.getWidth(pctText);
        int maxTitleW = System.Math.Max(40, w - 18 - pctW);

        string bossTitle = "ĐỘC CÔ CẦU BẠI";
        if (wipeActive)
        {
            string remStr = Mathf.Max(0f, st.WipeEndTime - now).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + "s";
            string fullTitle = "ĐỘC CÔ CẦU BẠI • DIỆT THẾ " + remStr;
            bossTitle = (mFont.tahoma_7b_yellow.getWidth(fullTitle) <= maxTitleW)
                ? fullTitle
                : ("ĐỘC CÔ • DIỆT THẾ " + remStr);
        }
        else if (absorbActive)
        {
            string remStr = Mathf.CeilToInt(st.AbsorbEndTime - now) + "s";
            string fullTitle = "ĐỘC CÔ CẦU BẠI • HẤP THỤ " + remStr;
            bossTitle = (mFont.tahoma_7b_yellow.getWidth(fullTitle) <= maxTitleW)
                ? fullTitle
                : ("ĐỘC CÔ • HẤP THỤ " + remStr);
        }

        mFont.tahoma_7b_yellow.drawStringVCenter(g, bossTitle, x + 7, y + 1, 12, mFont.LEFT);
        mFont pctFont = wipeActive ? mFont.tahoma_7b_red : (absorbActive ? mFont.tahoma_7b_green : mFont.tahoma_7b_white);
        pctFont.drawStringVCenter(g, pctText, x + w - 7, y + 1, 12, mFont.RIGHT);

        // Inner rounded HP bar
        int barX = x + 6;
        int barY = y + 13;
        int barW = w - 12;
        int barH = h - 17;

        g.fillRoundRectAlpha(barX, barY, barW, barH, 8, 0x0A0305, 0.96f);

        int fillW = (hp > 0L) ? System.Math.Max(2, Mathf.RoundToInt(barW * hpFrac)) : 0;
        int trailW = Mathf.RoundToInt(barW * st.SmoothHpFrac);
        if (trailW > fillW)
        {
            g.fillRoundRectAlpha(barX, barY, trailW, barH, System.Math.Min(8, trailW), 0xFFE08A, 0.85f);
        }
        if (fillW > 0)
        {
            g.fillRoundRectAlpha(barX, barY, fillW, barH, System.Math.Min(8, fillW), fillCol, 1f);
            if (fillW >= 6)
            {
                g.fillRoundRectAlpha(barX + 1, barY + 1, fillW - 2, System.Math.Max(2, barH / 3), 4, sheenCol, 0.35f);
            }
        }

        // 5 milestone ticks: 75/50/25/5% wipe (gold) + 40% absorb (emerald)
        for (int i = 0; i < MILESTONE_PCTS.Length; i++)
        {
            int mp = MILESTONE_PCTS[i];
            int tx = barX + Mathf.RoundToInt(barW * (mp / 100f));
            if (tx <= barX + 2 || tx >= barX + barW - 2)
            {
                continue;
            }
            bool passed = (hpRatio * 100.0) <= mp;
            if (mp == 40)
            {
                g.setColor(0x42F59B, passed ? 0.28f : 0.92f);
            }
            else
            {
                g.setColor(0xFFD56B, passed ? 0.25f : 0.80f);
            }
            g.fillRect(tx, barY + 1, 1, barH - 2);
        }

        g.setColor(0x000000, 0.65f);
        g.drawRoundRect(barX, barY, barW, barH, 8, 8);

        // Detailed HP numbers centered inside the HP bar
        string fullHpText = NinjaUtil.numberToString(hp.ToString()) + " / " + NinjaUtil.numberToString(maxHp.ToString());
        string hpLabel = (mFont.tahoma_7_white.getWidth(fullHpText) <= barW - 8)
            ? fullHpText
            : (FormatCompactNumber(hp) + " / " + FormatCompactNumber(maxHp));
        mFont.tahoma_7_white.drawStringVCenter(g, hpLabel, barX + barW / 2, barY, barH, mFont.CENTER, mFont.tahoma_7_grey);
    }

    /// <summary>
    /// TOP-MOST PRIORITY screen overlay rendered at the very end of GameCanvas.paint(mGraphics g),
    /// strictly ABOVE all screens, HUD, popups, dialogs, menus, and chats.
    /// Renders:
    ///   - 5% full-map wipe crimson warning border + detonation flash
    ///   - 40% absorption compact top alert bar
    ///   - Boss priority speech banner (5s per line, highest visual priority)
    /// </summary>
    public static void PaintTopMostOverlay(mGraphics g)
    {
        if (GameCanvas.currentScreen != GameScr.instance || Char.ischangingMap)
        {
            return;
        }
        TabState st = GetState();
        SyncMapGuard(st);
        float now = Time.realtimeSinceStartup;

        int visW = GameCanvas.w;
        int visH = GameCanvas.h;
        if (visW <= 0 || visH <= 0)
        {
            return;
        }

        g.translate(-g.getTranslateX(), -g.getTranslateY());
        g.setClip(0, 0, visW, visH);

        // 1. 5% Full-Map Wipe crimson screen edge alert (3s)
        bool wipeWarnActive = (st.WipeEndTime > 0f && now < st.WipeEndTime);
        if (wipeWarnActive)
        {
            float pulse = 0.5f + 0.5f * Mathf.Sin(now * 18f);
            int border = GameCanvas.isPortraitUI() ? 6 : 10;
            float a = 0.35f + 0.30f * pulse;
            g.setColor(0xD90B1C, a);
            g.fillRect(0, 0, visW, border);
            g.fillRect(0, visH - border, visW, border);
            g.fillRect(0, border, border, visH - border * 2);
            g.fillRect(visW - border, border, border, visH - border * 2);
        }

        // 2. Full-map detonation flash
        if (st.DetonateIsFullMap && now < st.DetonateFlashEnd)
        {
            float t = Mathf.Clamp01((now - st.DetonateFlashStart) / Mathf.Max(0.05f, st.DetonateFlashEnd - st.DetonateFlashStart));
            g.setColor(0xFF1A1A, 0.58f * (1f - t));
            g.fillRect(0, 0, visW, visH);
        }

        bool isPort = GameCanvas.isPortraitUI();
        int nextY = isPort ? 34 : 22;
        Mob aliveBoss;
        if (TryGetAliveBoss231(out aliveBoss))
        {
            int bx, by, bw, bh;
            ComputeTopBossBarRect(visW, out bx, out by, out bw, out bh);
            nextY = System.Math.Max(nextY, by + bh + 4);
        }

        // 3. TOP-MOST PRIORITY BOSS SPEECH BANNER (5s per sentence)
        if (st.SpeechLines != null && st.SpeechLines.Length > 0)
        {
            float elapsed = now - st.SpeechStartTime;
            float lineDur = Mathf.Max(1f, st.SpeechSecPerLine);
            int idx = Mathf.FloorToInt(elapsed / lineDur);
            if (idx >= 0 && idx < st.SpeechLines.Length)
            {
                string lineText = st.SpeechLines[idx];
                float lineRemFrac = Mathf.Clamp01(1f - ((elapsed - idx * lineDur) / lineDur));

                int maxBoxW = isPort ? Mathf.Min(visW - 10, 232) : Mathf.Min(visW - 40, 350);
                int padX = isPort ? 8 : 12;
                int wrapW = Mathf.Max(100, maxBoxW - padX * 2);
                string[] wrapped = mFont.tahoma_7_white.splitFontArray(lineText, wrapW);
                int lineH = 11;
                int headerH = 13;
                int boxH = headerH + wrapped.Length * lineH + 10;
                int boxX = (visW - maxBoxW) / 2;
                int boxY = nextY;

                int bgCol;
                int borderCol;
                int barCol;
                if (st.SpeechMood == MOOD_WIPE)
                {
                    bgCol = 0x26060B;
                    borderCol = 0xFF384A;
                    barCol = 0xFF4252;
                }
                else if (st.SpeechMood == MOOD_ABSORB)
                {
                    bgCol = 0x072116;
                    borderCol = 0x42F59B;
                    barCol = 0x42F59B;
                }
                else
                {
                    bgCol = 0x1E0B0E;
                    borderCol = 0xFFAE42;
                    barCol = 0xFF8C32;
                }

                // Soft shadow + dark high-contrast obsidian panel + glowing border
                g.fillRoundRectAlpha(boxX + 1, boxY + 2, maxBoxW, boxH, 10, 0x000000, 0.55f);
                g.fillRoundRectAlpha(boxX, boxY, maxBoxW, boxH, 10, bgCol, 0.94f);
                g.setColor(borderCol);
                g.drawRoundRect(boxX, boxY, maxBoxW, boxH, 10, 10);

                string bossNameUpper = (st.SpeechBossName ?? "ĐỘC CÔ CẦU BẠI").ToUpper();
                string header = (st.SpeechLines.Length > 1)
                    ? ("★ " + bossNameUpper + " (" + (idx + 1) + "/" + st.SpeechLines.Length + ") ★")
                    : ("★ " + bossNameUpper + " ★");
                mFont.tahoma_7b_yellow.drawString(g, header, visW / 2, boxY + 3, mFont.CENTER);

                int textY = boxY + headerH + 2;
                for (int i = 0; i < wrapped.Length; i++)
                {
                    mFont.tahoma_7_white.drawString(g, wrapped[i], visW / 2, textY + i * lineH, mFont.CENTER, mFont.tahoma_7_grey);
                }

                // 5-second countdown progress strip at bottom of banner
                int progW = Mathf.Max(2, Mathf.RoundToInt((maxBoxW - 16) * lineRemFrac));
                int progY = boxY + boxH - 4;
                g.setColor(0x000000, 0.45f);
                g.fillRect(boxX + 8, progY, maxBoxW - 16, 2);
                g.setColor(barCol);
                g.fillRect(boxX + 8, progY, progW, 2);

                nextY = boxY + boxH + 4;
            }
            else if (idx >= st.SpeechLines.Length)
            {
                st.SpeechLines = null;
            }
        }

        // 4. Compact alert strip for 5% Wipe countdown or 40% Absorb countdown right under speech banner
        if (wipeWarnActive)
        {
            float rem = Mathf.Max(0f, st.WipeEndTime - now);
            string wText = "ĐỘC CÔ TUYỆT DIỆT — TOÀN MAP HI SINH: " + rem.ToString("0.0") + "s";
            int pillW = Mathf.Min(visW - 12, mFont.tahoma_7b_yellow.getWidth(wText) + 18);
            int pillX = (visW - pillW) / 2;
            g.fillRoundRectAlpha(pillX, nextY, pillW, 16, 8, 0x5C060E, 0.94f);
            g.setColor(0xFF4252);
            g.drawRoundRect(pillX, nextY, pillW, 16, 8, 8);
            mFont.tahoma_7b_yellow.drawStringVCenter(g, wText, visW / 2, nextY, 16, mFont.CENTER);
            nextY += 19;
        }
        if (st.AbsorbActive && now < st.AbsorbEndTime)
        {
            int rem = Mathf.CeilToInt(st.AbsorbEndTime - now);
            string aText = "HẤP THỤ SÁT THƯƠNG: " + rem + "s — NGỪNG ĐÁNH BOSS!";
            int pillW = Mathf.Min(visW - 12, mFont.tahoma_7b_yellow.getWidth(aText) + 18);
            int pillX = (visW - pillW) / 2;
            g.fillRoundRectAlpha(pillX, nextY, pillW, 16, 8, 0x07291A, 0.92f);
            g.setColor(0x42F59B);
            g.drawRoundRect(pillX, nextY, pillW, 16, 8, 8);
            mFont.tahoma_7b_yellow.drawStringVCenter(g, aText, visW / 2, nextY, 16, mFont.CENTER);
        }
    }
}
