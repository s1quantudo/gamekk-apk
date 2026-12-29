public class ChatPopup : Effect2, IActionListener
{

    public new sealed class __TabState
    {
        public ChatPopup currentMultilineChatPopup;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_ChatPopup;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_ChatPopup = s;
            }
            return s;
        }
    }
	public int sayWidth = 100;

	public int delay;

	public int sayRun;

	public string[] says;

	private int cx;

	private int cy;

	private int ch;

	public Char c;

	private bool outSide;

	private int currentLine;

	private string[] lines;

	public byte type;

	public Command cmdNextLine;
    public static ref ChatPopup currentMultilineChatPopup => ref _S.currentMultilineChatPopup;

	public static void addChatPopupMultiLine(string chat, int howLong, Char c)
	{
		addChatPopupMultiLine(chat, howLong, c, 0);
	}

	public static void addChatPopupMultiLine(string chat, int howLong, Char c, byte type)
	{
		string[] array = Res.split(chat, "\n", 0);
		if (array.Length == 1)
		{
			addChatPopup(array[0], howLong, c, type);
			return;
		}
		currentMultilineChatPopup = addChatPopup(array[0], howLong, c, type);
		currentMultilineChatPopup.currentLine = 0;
		currentMultilineChatPopup.lines = array;
		currentMultilineChatPopup.cmdNextLine = new Command(mResources.NEXT, currentMultilineChatPopup, 8000, null);
	}

	public static ChatPopup addChatPopupOutSide(string chat, int howLong, Char c)
	{
		return addChatPopupOutSide(chat, howLong, c, 0);
	}

	public static ChatPopup addChatPopupOutSide(string chat, int howLong, Char c, byte type)
	{
		ChatPopup chatPopup = new ChatPopup();
		chatPopup.type = (byte)((type < 0) ? 0 : ((type > 1) ? 1 : type));
		if (chat.Length < 10)
		{
			chatPopup.sayWidth = 64;
		}
		if (GameCanvas.w == 128)
		{
			chatPopup.sayWidth = 128;
		}
		chatPopup.says = splitFontArrayEmoji(mFont.tahoma_7_red, chat, chatPopup.sayWidth - 10);
		chatPopup.delay = howLong;
		chatPopup.c = c;
		chatPopup.cx = c.cx;
		chatPopup.cy = c.cy;
		c.chatPopup = chatPopup;
		chatPopup.sayRun = 7;
		chatPopup.outSide = true;
		Effect2.vEffect2Outside.addElement(chatPopup);
		return chatPopup;
	}

	public static ChatPopup addChatPopup(string chat, int howLong, Char c)
	{
		return addChatPopup(chat, howLong, c, 0);
	}

	public static ChatPopup addChatPopup(string chat, int howLong, Char c, byte type)
	{
		ChatPopup chatPopup = new ChatPopup();
		chatPopup.type = (byte)((type < 0) ? 0 : ((type > 1) ? 1 : type));
		if (chat.Length < 10)
		{
			chatPopup.sayWidth = 64;
		}
		if (GameCanvas.w == 128)
		{
			chatPopup.sayWidth = 128;
		}
		chatPopup.says = splitFontArrayEmoji(mFont.tahoma_7_red, chat, chatPopup.sayWidth - 10);
		chatPopup.delay = howLong;
		chatPopup.c = c;
		chatPopup.cx = c.cx;
		chatPopup.cy = c.cy;
		c.chatPopup = chatPopup;
		chatPopup.sayRun = 7;
		Effect2.vEffect2.addElement(chatPopup);
		return chatPopup;
	}

	public static void addChatPopup(string chat, int howLong, int x, int y)
	{
		addChatPopup(chat, howLong, x, y, 0);
	}

	public static void addChatPopup(string chat, int howLong, int x, int y, byte type)
	{
		ChatPopup chatPopup = new ChatPopup();
		chatPopup.type = (byte)((type < 0) ? 0 : ((type > 1) ? 1 : type));
		if (chat.Length < 10)
		{
			chatPopup.sayWidth = 60;
		}
		if (GameCanvas.w == 128)
		{
			chatPopup.sayWidth = 128;
		}
		chatPopup.says = splitFontArrayEmoji(mFont.tahoma_7_red, chat, chatPopup.sayWidth - 10);
		chatPopup.delay = howLong;
		chatPopup.c = null;
		chatPopup.cx = x;
		chatPopup.cy = y;
		chatPopup.sayRun = 7;
		Effect2.vEffect2.addElement(chatPopup);
	}

	public override void update()
	{
		if (c != null)
		{
			c.getEffectiveVisualOffset(out int effDx, out int effDy);
			cx = c.cx + effDx;
			cy = c.cy;
			ch = c.getOverheadBaseHeight() + effDy + 14;
		}
		if (delay > 0)
		{
			delay--;
		}
		if (sayRun > 1)
		{
			sayRun--;
		}
		if ((c != null && c.chatPopup != null && c.chatPopup != this) || (c != null && c.chatPopup == null) || delay == 0)
		{
			Effect2.vEffect2Outside.removeElement(this);
			Effect2.vEffect2.removeElement(this);
		}
	}

	public override void paint(mGraphics g)
	{
		int num = cx;
		int num2 = cy;
		if (outSide)
		{
			num -= GameScr.cmx;
			num2 -= GameScr.cmy;
			num2 += 35;
		}
		int num3 = num - sayWidth / 2 - 1;
		int num4 = num2 - ch - 15 + sayRun - says.Length * 12 - 10;
		int num5 = sayWidth + 1;
		int num6 = (says.Length + 1) * 12;
		int fillColor = (type == 1) ? 16773580 : 16777215;
		int borderColor = (type == 1) ? 14957056 : 0;
		g.setColor(fillColor);
		g.fillRoundRect(num3, num4, num5, num6, 12, 12);
		g.setColor(borderColor);
		g.drawRoundRect(num3, num4, num5, num6, 12, 12);
		int num7 = (type == 1) ? 302239 : 941;
		SmallImage.drawSmallImage(g, num7, num - 3, num4 + num6, 0, mGraphics.TOP | mGraphics.HCENTER);
		for (int i = 0; i < says.Length; i++)
		{
			TinNhan.DrawTextWithEmoji(g, says[i], num, num2 - ch - 15 + sayRun + i * 12 - says.Length * 12 - 4, 2, mFont.tahoma_7, 26);
		}
	}

	public void updateKey()
	{
		if (GameCanvas.keyPressedz[5] || GameCanvas.keyPressedz[20] || mScreen.getCmdPointerLast(GameCanvas.currentScreen.center))
		{
			GameCanvas.keyPressedz[5] = false;
			GameCanvas.keyPressedz[20] = false;
			mScreen.keyTouch = -1;
			cmdNextLine.performAction();
		}
		if (GameCanvas.keyPressedz[5] || mScreen.getCmdPointerLast(GameCanvas.currentScreen.center))
		{
			GameCanvas.keyPressedz[5] = false;
			mScreen.keyTouch = -1;
			cmdNextLine.performAction();
		}
	}

	public void paintCmd(mGraphics g)
	{
		g.translate(-g.getTranslateX(), -g.getTranslateY());
		g.setClip(0, 0, GameCanvas.w, GameCanvas.h);
		GameCanvas.paintz.paintCmdBar(g, null, cmdNextLine, null);
	}

	public void perform(int idAction, object p)
	{
		if (idAction == 8000)
		{
			int num = currentMultilineChatPopup.currentLine;
			num++;
			if (num >= currentMultilineChatPopup.lines.Length)
			{
				currentMultilineChatPopup.c.chatPopup = null;
				currentMultilineChatPopup = null;
				return;
			}
			ChatPopup chatPopup = addChatPopup(currentMultilineChatPopup.lines[num], currentMultilineChatPopup.delay, currentMultilineChatPopup.c, currentMultilineChatPopup.type);
			chatPopup.currentLine = num;
			chatPopup.lines = currentMultilineChatPopup.lines;
			chatPopup.cmdNextLine = currentMultilineChatPopup.cmdNextLine;
			currentMultilineChatPopup = chatPopup;
		}
	}
	public static string[] splitFontArrayEmoji(mFont font, string src, int lineWidth)
	{
		return TinNhan.SplitWithEmoji(src, font, lineWidth, 26);
	}
}
