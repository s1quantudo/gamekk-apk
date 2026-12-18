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

	public void RecalculateLayout()
	{
		int cmdY = GameCanvas.getCmdBarY();
		int btnW = (mScreen.cmdW > 0) ? mScreen.cmdW : 72;
		int safeL = GameCanvas.getSafeLeftPad();
		if (tfChat != null)
		{
			tfChat.x = safeL;
			tfChat.width = GameCanvas.getVisibleWidth() - safeL - GameCanvas.getSafeRightPad();
			tfChat.y = cmdY - tfChat.getVisualHeight() - 6;
		}
		if (left != null)
		{
			left.x = safeL;
			left.y = cmdY;
		}
		if (right != null)
		{
			right.x = GameCanvas.getSafeRightX(btnW);
			right.y = cmdY;
		}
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
		this.to = to;
		if (GameCanvas.currentDialog == null)
		{
			isShow = true;
		}
		tfChat.setText(string.Empty);
		tfChat.title_Null = to;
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
