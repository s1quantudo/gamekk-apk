using System;
using System.Text;
using UnityEngine;

public static partial class X6Manager
{

    public static void PaintCurrent()
    {
        EnsureBoot(currentTab);
        switch (currentTab)
        {
            case 1: W1.Main.canvas.paint(W1.Main.g); W1.Main.g.reset(); break;
            case 2: W2.Main.canvas.paint(W2.Main.g); W2.Main.g.reset(); break;
            case 3: W3.Main.canvas.paint(W3.Main.g); W3.Main.g.reset(); break;
            case 4: W4.Main.canvas.paint(W4.Main.g); W4.Main.g.reset(); break;
            case 5: W5.Main.canvas.paint(W5.Main.g); W5.Main.g.reset(); break;
            default: Main.canvas.paint(Main.g); Main.g.reset(); break;
        }
    }

    public static void UpdateNetworkAll()
    {
        ProcessPendingSwitch();
        if (booted[0]) Session_ME.update();
        if (booted[1]) W1.Session_ME.update();
        if (booted[2]) W2.Session_ME.update();
        if (booted[3]) W3.Session_ME.update();
        if (booted[4]) W4.Session_ME.update();
        if (booted[5]) W5.Session_ME.update();
    }

    private static bool IsTabActiveInGame(int tab)
    {
        switch (tab)
        {
            case 1: return W1.Session_ME.connected && W1.GameCanvas.currentScreen is W1.GameScr;
            case 2: return W2.Session_ME.connected && W2.GameCanvas.currentScreen is W2.GameScr;
            case 3: return W3.Session_ME.connected && W3.GameCanvas.currentScreen is W3.GameScr;
            case 4: return W4.Session_ME.connected && W4.GameCanvas.currentScreen is W4.GameScr;
            case 5: return W5.Session_ME.connected && W5.GameCanvas.currentScreen is W5.GameScr;
            default: return Session_ME.connected && GameCanvas.currentScreen is GameScr;
        }
    }

    public static void FixedUpdateAll()
    {
        logicTick++;
        // Tab đang nhìn update đủ. Tab ẩn đang trong game cũng chạy đủ nhịp logic (đã bỏ phần vẽ/hiệu ứng thừa) để auto chạy mượt khi chuyển tab.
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
        try
        {
            switch (tab)
            {
                case 1: W1.ipKeyboard.update(); W1.Main.canvas.update(); W1.RMS.update(); W1.Image.update(); W1.DataInputStream.update(); W1.SMS.update(); W1.Net.update(); W1.Sound.update(); W1.AutoX6.Handle.Fixed(); break;
                case 2: W2.ipKeyboard.update(); W2.Main.canvas.update(); W2.RMS.update(); W2.Image.update(); W2.DataInputStream.update(); W2.SMS.update(); W2.Net.update(); W2.Sound.update(); W2.AutoX6.Handle.Fixed(); break;
                case 3: W3.ipKeyboard.update(); W3.Main.canvas.update(); W3.RMS.update(); W3.Image.update(); W3.DataInputStream.update(); W3.SMS.update(); W3.Net.update(); W3.Sound.update(); W3.AutoX6.Handle.Fixed(); break;
                case 4: W4.ipKeyboard.update(); W4.Main.canvas.update(); W4.RMS.update(); W4.Image.update(); W4.DataInputStream.update(); W4.SMS.update(); W4.Net.update(); W4.Sound.update(); W4.AutoX6.Handle.Fixed(); break;
                case 5: W5.ipKeyboard.update(); W5.Main.canvas.update(); W5.RMS.update(); W5.Image.update(); W5.DataInputStream.update(); W5.SMS.update(); W5.Net.update(); W5.Sound.update(); W5.AutoX6.Handle.Fixed(); break;
                default: ipKeyboard.update(); Main.canvas.update(); RMS.update(); Image.update(); DataInputStream.update(); SMS.update(); Net.update(); Sound.update(); Functions.Auto.Handle.Fixed(); break;
            }
        }
        catch (Exception e)
        {
            Debug.LogError("X6 fixed tab " + (tab + 1) + " error: " + e);
        }
    }

    public static void PointerPressed(int x, int y){ EnsureBoot(currentTab); switch(currentTab){case 1: W1.Main.canvas.pointerPressed(x,y); break; case 2: W2.Main.canvas.pointerPressed(x,y); break; case 3: W3.Main.canvas.pointerPressed(x,y); break; case 4: W4.Main.canvas.pointerPressed(x,y); break; case 5: W5.Main.canvas.pointerPressed(x,y); break; default: Main.canvas.pointerPressed(x,y); break;} }
    public static void PointerDragged(int x, int y){ switch(currentTab){case 1: W1.Main.canvas.pointerDragged(x,y); break; case 2: W2.Main.canvas.pointerDragged(x,y); break; case 3: W3.Main.canvas.pointerDragged(x,y); break; case 4: W4.Main.canvas.pointerDragged(x,y); break; case 5: W5.Main.canvas.pointerDragged(x,y); break; default: Main.canvas.pointerDragged(x,y); break;} }
    public static void PointerReleased(int x, int y){ switch(currentTab){case 1: W1.Main.canvas.pointerReleased(x,y); break; case 2: W2.Main.canvas.pointerReleased(x,y); break; case 3: W3.Main.canvas.pointerReleased(x,y); break; case 4: W4.Main.canvas.pointerReleased(x,y); break; case 5: W5.Main.canvas.pointerReleased(x,y); break; default: Main.canvas.pointerReleased(x,y); break;} }

    public static bool IsChatShow(){ switch(currentTab){case 1: return W1.ChatTextField.gI().isShow; case 2: return W2.ChatTextField.gI().isShow; case 3: return W3.ChatTextField.gI().isShow; case 4: return W4.ChatTextField.gI().isShow; case 5: return W5.ChatTextField.gI().isShow; default: return ChatTextField.gI().isShow;} }
    public static void SetKeyAsciiPress(int v){ switch(currentTab){case 1: W1.GameCanvas.keyAsciiPress=v; break; case 2: W2.GameCanvas.keyAsciiPress=v; break; case 3: W3.GameCanvas.keyAsciiPress=v; break; case 4: W4.GameCanvas.keyAsciiPress=v; break; case 5: W5.GameCanvas.keyAsciiPress=v; break; default: GameCanvas.keyAsciiPress=v; break;} }
    public static void ChatKeyPressed(int key){ switch(currentTab){case 1: W1.ChatTextField.gI().keyPressed(key); break; case 2: W2.ChatTextField.gI().keyPressed(key); break; case 3: W3.ChatTextField.gI().keyPressed(key); break; case 4: W4.ChatTextField.gI().keyPressed(key); break; case 5: W5.ChatTextField.gI().keyPressed(key); break; default: ChatTextField.gI().keyPressed(key); break;} }
    public static void PasteChatText(string clip){ switch(currentTab){case 1: W1.ChatTextField.gI().tfChat?.PasteFromPcClipboard(clip); break; case 2: W2.ChatTextField.gI().tfChat?.PasteFromPcClipboard(clip); break; case 3: W3.ChatTextField.gI().tfChat?.PasteFromPcClipboard(clip); break; case 4: W4.ChatTextField.gI().tfChat?.PasteFromPcClipboard(clip); break; case 5: W5.ChatTextField.gI().tfChat?.PasteFromPcClipboard(clip); break; default: ChatTextField.gI().tfChat?.PasteFromPcClipboard(clip); break;} }
    public static bool HasFocusedPcTField(){ switch(currentTab){case 1: return W1.Main.canvas!=null && W1.Main.canvas.HasFocusedPcTField(); case 2: return W2.Main.canvas!=null && W2.Main.canvas.HasFocusedPcTField(); case 3: return W3.Main.canvas!=null && W3.Main.canvas.HasFocusedPcTField(); case 4: return W4.Main.canvas!=null && W4.Main.canvas.HasFocusedPcTField(); case 5: return W5.Main.canvas!=null && W5.Main.canvas.HasFocusedPcTField(); default: return Main.canvas!=null && Main.canvas.HasFocusedPcTField();} }
    public static void FocusedPcTFieldKeyPressed(int key){ switch(currentTab){case 1: W1.Main.canvas?.FocusedPcTFieldKeyPressed(key); break; case 2: W2.Main.canvas?.FocusedPcTFieldKeyPressed(key); break; case 3: W3.Main.canvas?.FocusedPcTFieldKeyPressed(key); break; case 4: W4.Main.canvas?.FocusedPcTFieldKeyPressed(key); break; case 5: W5.Main.canvas?.FocusedPcTFieldKeyPressed(key); break; default: Main.canvas?.FocusedPcTFieldKeyPressed(key); break;} }
    public static void PasteFocusedPcTField(string clip){ switch(currentTab){case 1: W1.Main.canvas?.PasteFocusedPcTField(clip); break; case 2: W2.Main.canvas?.PasteFocusedPcTField(clip); break; case 3: W3.Main.canvas?.PasteFocusedPcTField(clip); break; case 4: W4.Main.canvas?.PasteFocusedPcTField(clip); break; case 5: W5.Main.canvas?.PasteFocusedPcTField(clip); break; default: Main.canvas?.PasteFocusedPcTField(clip); break;} }
    public static void KeyPressed(int key){ switch(currentTab){case 1: W1.Main.canvas.keyPressed(key); break; case 2: W2.Main.canvas.keyPressed(key); break; case 3: W3.Main.canvas.keyPressed(key); break; case 4: W4.Main.canvas.keyPressed(key); break; case 5: W5.Main.canvas.keyPressed(key); break; default: Main.canvas.keyPressed(key); break;} }
    public static void KeyReleased(int key){ switch(currentTab){case 1: W1.Main.canvas.keyReleased(key); break; case 2: W2.Main.canvas.keyReleased(key); break; case 3: W3.Main.canvas.keyReleased(key); break; case 4: W4.Main.canvas.keyReleased(key); break; case 5: W5.Main.canvas.keyReleased(key); break; default: Main.canvas.keyReleased(key); break;} }

    public static void CloseAll()
    {
        try { if (booted[0]) Session_ME.gI().close(); } catch {}
        try { if (booted[1]) W1.Session_ME.gI().close(); } catch {}
        try { if (booted[2]) W2.Session_ME.gI().close(); } catch {}
        try { if (booted[3]) W3.Session_ME.gI().close(); } catch {}
        try { if (booted[4]) W4.Session_ME.gI().close(); } catch {}
        try { if (booted[5]) W5.Session_ME.gI().close(); } catch {}
    }
}
