public class ChatTextField : IActionListener
{

    public sealed class __TabState
    {
        public ChatTextField instance;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_ChatTextField;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_ChatTextField = s;
            }
            return s;
        }
    }
    private static ref ChatTextField instance => ref _S.instance;

	public TField tfChat;

	public bool isShow;

	public IChatable parentScreen;

	private long lastChatTime;

	public Command left;

	public Command right;

	public Command cmdChat;

	public Command cmdFireChat;

	public Command center;

	private string to;

	private bool isPublic;

	protected ChatTextField()
	{
		int cmdY = GameCanvas.getCmdBarY();
		int btnW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
		left = new Command(mResources.CHAT, this, 8000, null, GameCanvas.getSafeLeftPad(), cmdY);
		right = new Command(mResources.DELETE, this, 8001, null, GameCanvas.getSafeRightX(btnW), cmdY);
		tfChat = new TField();
		cmdFireChat = new Command(mResources.CHAT, this, 8002, null, GameCanvas.getSafeLeftPad(), cmdY);
		tfChat.cmdDoneAction = cmdFireChat;
		tfChat.x = 16;
		tfChat.width = GameCanvas.w - 32;
		tfChat.height = mScreen.ITEM_HEIGHT + 2;
		tfChat.setMaxTextLenght(80);
		tfChat.showSubTextField = false;
		tfChat.setText(string.Empty);
		tfChat.setIputType(TField.INPUT_TYPE_ANY);
		cmdChat = new Command();
		ActionChat actionChat = delegate(string str)
		{
			tfChat.justReturnFromTextBox = false;
			tfChat.clearTextAndKb(true);
			right.caption = mResources.CLOSE;
			if (parentScreen != null)
			{
				parentScreen.onChatFromMe(str, to);
			}
		};
		cmdChat.actionChat = actionChat;
	}

	public void keyPressed(int keyCode)
	{
		if (isShow)
		{
			tfChat.keyPressed(keyCode);
		}
		right.caption = mResources.CLOSE;
	}

	public void close()
	{
		tfChat.clearTextAndKb(true);
		isShow = false;
	}

	private bool isPortrait4ChannelMode()
	{
		if (!GameCanvas.isPortraitUI() || !isShow)
		{
			return false;
		}
		if (string.IsNullOrEmpty(to))
		{
			return true;
		}
		return to.Equals(mResources.PUBLICCHAT[0])
			|| to.Equals(mResources.GLOBALCHAT[0])
			|| to.Equals(mResources.CLANCHAT[0])
			|| to.Equals(mResources.PARTYCHAT[0]);
	}

	private void getPortraitChatBoxLayout(out int boxX, out int boxY, out int boxW, out int boxH, out int tabY, out int tabH, out int pad)
	{
		int cmdY = GameCanvas.getCmdBarY();
		int safeL = GameCanvas.getSafeLeftPad();
		pad = 5;
		tabH = 18;
		int tfH = (tfChat != null) ? tfChat.getVisualHeight() : 22;
		boxX = safeL;
		boxW = GameCanvas.getVisibleWidth() - safeL - GameCanvas.getSafeRightPad();
		boxH = pad + tabH + 4 + tfH + pad;
		boxY = cmdY - boxH - 4;
		tabY = boxY + pad;
	}

	private void syncChatRects()
	{
		int cmdY = GameCanvas.getCmdBarY();
		int btnW = GameCanvas.getCmdButtonW();
		int btnH = GameCanvas.getCmdButtonH();
		int safeL = GameCanvas.getSafeLeftPad();
		if (tfChat != null)
		{
			if (GameCanvas.isPortraitUI() && (string.IsNullOrEmpty(to)
				|| to.Equals(mResources.PUBLICCHAT[0])
				|| to.Equals(mResources.GLOBALCHAT[0])
				|| to.Equals(mResources.CLANCHAT[0])
				|| to.Equals(mResources.PARTYCHAT[0])))
			{
				int boxX, boxY, boxW, boxH, tabY, tabH, pad;
				getPortraitChatBoxLayout(out boxX, out boxY, out boxW, out boxH, out tabY, out tabH, out pad);
				tfChat.x = boxX + pad;
				tfChat.width = boxW - pad * 2;
				tfChat.y = tabY + tabH + 4;
			}
			else
			{
				tfChat.x = safeL;
				tfChat.width = GameCanvas.getVisibleWidth() - safeL - GameCanvas.getSafeRightPad();
				tfChat.y = cmdY - tfChat.getVisualHeight() - 6;
			}
		}
		if (left != null)
		{
			left.x = safeL;
			left.y = cmdY;
			left.w = btnW;
			left.h = btnH;
		}
		if (right != null)
		{
			right.x = GameCanvas.getSafeRightX(btnW);
			right.y = cmdY;
			right.w = btnW;
			right.h = btnH;
		}
	}

	public void RecalculateLayout()
	{
		syncChatRects();
	}

	public static ChatTextField gI()
	{
		return (instance != null) ? instance : (instance = new ChatTextField());
	}

	public void startChat(int firstCharacter, IChatable parentScreen, string to)
	{
		right.caption = mResources.CLOSE;
		this.to = to;
		tfChat.keyPressed(firstCharacter);
		if (!tfChat.getText().Equals(string.Empty) && GameCanvas.currentDialog == null)
		{
			this.parentScreen = parentScreen;
			isShow = true;
		}
		tfChat.setText(string.Empty);
		tfChat.title_Null = to;
		tfChat.isFocus = true;
		tfChat.clearAll();
	}

	public void keyPresbs(int keyCode)
	{
		if (tfChat.isFocus)
		{
			tfChat.keyPressed(keyCode);
		}
	}

	public void startChat(IChatable parentScreen, string to)
	{
		this.parentScreen = parentScreen;
		this.to = string.IsNullOrEmpty(to) ? mResources.PUBLICCHAT[0] : to;
		syncChatRects();
		if (right != null)
		{
			right.caption = mResources.CLOSE;
		}
		if (GameCanvas.currentDialog == null)
		{
			isShow = true;
		}
		tfChat.setText(string.Empty);
		tfChat.title_Null = this.to;
		tfChat.clearAll();
		tfChat.isFocus = true;
		tfChat.cmdDoneAction = cmdFireChat;
		if (!Main.isMayTinh)
		{
			// APK không có phím Enter cứng, nên dùng bàn phím mobile gắn trực tiếp vào TField.
			// Như vậy chữ đang gõ hiện ngay trong khung chat và nút Trò chuyện có thể gửi được.
			tfChat.setFocusWithKb(true);
		}
		isPublic = false;
	}

	public void startChatPC(IChatable parentScreen, string to, bool isPublic)
	{
		this.parentScreen = parentScreen;
		int cmdY = GameCanvas.getCmdBarY();
		int btnW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
		int safeL = GameCanvas.getSafeLeftPad();
		tfChat.x = safeL;
		tfChat.width = GameCanvas.getVisibleWidth() - safeL - GameCanvas.getSafeRightPad();
		tfChat.y = cmdY - tfChat.getVisualHeight() - 6;
		if (left != null)
		{
			left.x = safeL;
			left.y = cmdY;
		}
		if (right != null)
		{
			right.x = GameCanvas.getSafeRightX(btnW);
			right.y = cmdY;
			right.caption = mResources.CLOSE;
		}
		GameCanvas.clearKeyHold();
		GameCanvas.clearKeyPressed();
		this.to = to;
		if (GameCanvas.currentDialog == null)
		{
			isShow = true;
		}
		tfChat.setText(string.Empty);
		tfChat.title_Null = to;
		tfChat.clearAll();
		this.isPublic = isPublic;
	}

	public void update()
	{
		if (isShow)
		{
			if (isPortrait4ChannelMode() && GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
			{
				int boxX, boxY, boxW, boxH, tabY, tabH, pad;
				getPortraitChatBoxLayout(out boxX, out boxY, out boxW, out boxH, out tabY, out tabH, out pad);
				const int gap = 3;
				int innerW = boxW - pad * 2;
				int tabW = (innerW - gap * 3) / 4;
				string[] chTargets = new string[]
				{
					mResources.PUBLICCHAT[0],
					mResources.GLOBALCHAT[0],
					mResources.CLANCHAT[0],
					mResources.PARTYCHAT[0]
				};
				for (int i = 0; i < 4; i++)
				{
					int tx = boxX + pad + i * (tabW + gap);
					if (GameCanvas.isPointerHoldIn(tx, tabY - 2, tabW, tabH + 4))
					{
						to = chTargets[i];
						tfChat.title_Null = to;
						Sound.play(Sound.MBClick, 0.45f);
						GameCanvas.isPointerClick = false;
						GameCanvas.isPointerJustRelease = false;
						break;
					}
				}
			}
			tfChat.update();
			tfChat.isFocus = true;
			if (tfChat.justReturnFromTextBox)
			{
				tfChat.justReturnFromTextBox = false;
				string chatStr = tfChat.getText();
				tfChat.clearTextAndKb(true);
				right.caption = mResources.CLOSE;
				if (parentScreen != null)
				{
					parentScreen.onChatFromMe(chatStr, to);
				}
			}
		}
	}

	public void paint(mGraphics g)
	{
		g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
		if (isShow)
		{
			if (isPortrait4ChannelMode())
			{
				syncChatRects();
				int boxX, boxY, boxW, boxH, tabY, tabH, pad;
				getPortraitChatBoxLayout(out boxX, out boxY, out boxW, out boxH, out tabY, out tabH, out pad);
				g.fillRoundRectAlpha(boxX, boxY + 1, boxW, boxH, 8, 0x000000, 0.45f);
				g.fillRoundRectAlpha(boxX, boxY, boxW, boxH, 8, Paint.OBSIDIAN_BG, 0.96f);
				g.setColor(Paint.OBSIDIAN_GOLD_BORDER);
				g.drawRoundRect(boxX, boxY, boxW, boxH, 8, 8);

				const int gap = 3;
				int innerW = boxW - pad * 2;
				int tabW = (innerW - gap * 3) / 4;
				string[] chLabels = new string[] { "Công cộng", "Thế giới", "Gia tộc", "Nhóm" };
				string[] chTargets = new string[]
				{
					mResources.PUBLICCHAT[0],
					mResources.GLOBALCHAT[0],
					mResources.CLANCHAT[0],
					mResources.PARTYCHAT[0]
				};
				string curTo = string.IsNullOrEmpty(to) ? mResources.PUBLICCHAT[0] : to;
				for (int i = 0; i < 4; i++)
				{
					int tx = boxX + pad + i * (tabW + gap);
					bool active = curTo.Equals(chTargets[i]);
					Paint.PaintObsidianButton(g, tx, tabY, tabW, tabH, active, 4);
					(active ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white).drawStringVCenter(g, chLabels[i], tx + tabW / 2, tabY, tabH, mFont.CENTER);
				}
			}
			tfChat.paint(g);
		}
	}

	public void perform(int idAction, object p)
	{
		switch (idAction)
		{
		case 8000:
		{
			string chatMsg8000 = tfChat.getText();
			tfChat.clearTextAndKb(true);
			right.caption = mResources.CLOSE;
			isShow = false;
			if (parentScreen != null && !chatMsg8000.Trim().Equals(string.Empty))
			{
				long currentTimeMillis2 = mSystem.getCurrentTimeMillis();
				if (currentTimeMillis2 - lastChatTime >= 1000)
				{
					lastChatTime = currentTimeMillis2;
					parentScreen.onChatFromMe(chatMsg8000, to);
				}
			}
			if (parentScreen != null)
			{
				parentScreen.onCancelChat();
			}
			break;
		}
		case 8001:
			tfChat.clearTextAndKb(true);
			isShow = false;
			if (parentScreen != null)
			{
				parentScreen.onCancelChat();
			}
			break;
		case 8002:
		{
			string chatMsg8002 = tfChat.getText();
			tfChat.clearTextAndKb(true);
			right.caption = mResources.CLOSE;
			isShow = false;
			if (parentScreen != null && !chatMsg8002.Trim().Equals(string.Empty))
			{
				long currentTimeMillis = mSystem.getCurrentTimeMillis();
				if (currentTimeMillis - lastChatTime >= 1000)
				{
					lastChatTime = currentTimeMillis;
					parentScreen.onChatFromMe(chatMsg8002, to);
				}
			}
			if (parentScreen != null)
			{
				parentScreen.onCancelChat();
			}
			break;
		}
		}
	}
}
