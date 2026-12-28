using System;
using System.Text;
using UnityEngine;

public static partial class MultiTabManager
{
    public static void PrepareRenderCurrent()
    {
        int tab = currentTab;
        if (tab < 0 || tab >= MAX_TAB || !booted[tab]) return;
        using (GameContext.Enter(Tabs[tab]))
        {
            TileMap.PrepareStaticTileCacheIfNeeded();
        }
    }

    public static void PaintCurrent()
    {
        int tab = currentTab;
        EnsureBoot(tab);
        if (tab < 0 || tab >= MAX_TAB || !booted[tab]) return;
        using (GameContext.Enter(Tabs[tab]))
        {
            if (Main.canvas != null && Main.g != null)
            {
                if (J2meKeypadOverlay.IsActive)
                {
                    if (J2meKeypadOverlay.GameViewportTopPx > 0)
                    {
                        GUI.DrawTexture(
                            new Rect(0f, 0f, Screen.width, J2meKeypadOverlay.GameViewportTopPx),
                            Texture2D.whiteTexture, ScaleMode.StretchToFill, false, 0f, Color.black, Vector4.zero, 0f);
                    }
                    Rect vpRect = J2meKeypadOverlay.GameViewportRect;
                    GUI.BeginGroup(vpRect);
                    GkkQuadBatcher.BeginFrame(true, vpRect);
                    try
                    {
                        Main.canvas.paint(Main.g);
                        Main.g.reset();
                    }
                    finally
                    {
                        GkkQuadBatcher.EndFrame();
                        GUI.EndGroup();
                    }
                }
                else
                {
                    GkkQuadBatcher.BeginFrame(false, default(Rect));
                    try
                    {
                        Main.canvas.paint(Main.g);
                        Main.g.reset();
                    }
                    finally
                    {
                        GkkQuadBatcher.EndFrame();
                    }
                }
            }
        }
    }

    public static void UpdateNetworkAll()
    {
        ProcessPendingSwitch();
        for (int i = 0; i < MAX_TAB; i++)
        {
            if (!booted[i]) continue;
            try
            {
                using (GameContext.Enter(Tabs[i]))
                {
                    Session_ME.update();
                }
            }
            catch (Exception e)
            {
                Debug.LogError("MultiTab net tab " + (i + 1) + " error: " + e);
            }
        }
    }

    private static bool IsTabActiveInGame(int tab)
    {
        if (tab < 0 || tab >= MAX_TAB || !booted[tab]) return false;
        using (GameContext.Enter(Tabs[tab]))
        {
            return Session_ME.connected && GameCanvas.currentScreen is GameScr;
        }
    }

    public static void FixedUpdateAll()
    {
        logicTick++;
        // Tab đang nhìn update đủ. Tab ẩn đang trong game cũng chạy đủ nhịp logic để auto chạy mượt khi chuyển tab.
        FixedUpdateTab(currentTab);
        for (int i = 0; i < MAX_TAB; i++)
        {
            if (i == currentTab || !booted[i]) continue;
            if (IsTabActiveInGame(i) || (logicTick % 2) == 0)
                FixedUpdateTab(i);
        }
    }

    private static void FixedUpdateTab(int tab)
    {
        if (tab < 0 || tab >= MAX_TAB || !booted[tab]) return;
        try
        {
            using (GameContext.Enter(Tabs[tab]))
            {
                ipKeyboard.update();
                Main.canvas.update();
                RMS.update();
                Image.update();
                DataInputStream.update();
                SMS.update();
                Net.update();
                Sound.update();
                Functions.Auto.Handle.Fixed();
            }
        }
        catch (Exception e)
        {
            Debug.LogError("MultiTab fixed tab " + (tab + 1) + " error: " + e);
        }
    }

    public static void PointerPressed(int x, int y)
    {
        int tab = currentTab;
        EnsureBoot(tab);
        if (!booted[tab]) return;
        using (GameContext.Enter(Tabs[tab])) { Main.canvas.pointerPressed(x, y); }
    }

    public static void PointerDragged(int x, int y)
    {
        int tab = currentTab;
        if (!booted[tab]) return;
        using (GameContext.Enter(Tabs[tab])) { Main.canvas.pointerDragged(x, y); }
    }

    public static void PointerReleased(int x, int y)
    {
        int tab = currentTab;
        if (!booted[tab]) return;
        using (GameContext.Enter(Tabs[tab])) { Main.canvas.pointerReleased(x, y); }
    }

    public static bool IsChatShow()
    {
        int tab = currentTab;
        if (!booted[tab]) return false;
        using (GameContext.Enter(Tabs[tab])) { return ChatTextField.gI().isShow; }
    }

    public static void SetKeyAsciiPress(int v)
    {
        int tab = currentTab;
        if (!booted[tab]) return;
        using (GameContext.Enter(Tabs[tab])) { GameCanvas.keyAsciiPress = v; }
    }

    public static void ChatKeyPressed(int key)
    {
        int tab = currentTab;
        if (!booted[tab]) return;
        using (GameContext.Enter(Tabs[tab])) { ChatTextField.gI().keyPressed(key); }
    }

    public static void PasteChatText(string clip)
    {
        int tab = currentTab;
        if (!booted[tab]) return;
        using (GameContext.Enter(Tabs[tab])) { ChatTextField.gI().tfChat?.PasteFromPcClipboard(clip); }
    }

    public static bool HasFocusedPcTField()
    {
        int tab = currentTab;
        if (!booted[tab]) return false;
        using (GameContext.Enter(Tabs[tab])) { return Main.canvas != null && Main.canvas.HasFocusedPcTField(); }
    }

    public static void FocusedPcTFieldKeyPressed(int key)
    {
        int tab = currentTab;
        if (!booted[tab]) return;
        using (GameContext.Enter(Tabs[tab])) { Main.canvas?.FocusedPcTFieldKeyPressed(key); }
    }

    public static void PasteFocusedPcTField(string clip)
    {
        int tab = currentTab;
        if (!booted[tab]) return;
        using (GameContext.Enter(Tabs[tab])) { Main.canvas?.PasteFocusedPcTField(clip); }
    }

    public static void KeyPressed(int key)
    {
        int tab = currentTab;
        if (!booted[tab]) return;
        using (GameContext.Enter(Tabs[tab])) { Main.canvas.keyPressed(key); }
    }

    public static void KeyReleased(int key)
    {
        int tab = currentTab;
        if (!booted[tab]) return;
        using (GameContext.Enter(Tabs[tab])) { Main.canvas.keyReleased(key); }
    }

    public static void CloseAll()
    {
        for (int i = 0; i < MAX_TAB; i++)
        {
            if (!booted[i]) continue;
            try
            {
                using (GameContext.Enter(Tabs[i]))
                {
                    Functions.Auto.Handle.Stop();
                    Session_ME.gI().close();
                }
            }
            catch { }
        }
    }
}
