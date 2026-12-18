using System.Collections;
using System.Text;

public class ChatSummaryLine
{
	public string prefix;

	public string sender;

	public string content;

	public sbyte colorPrefix;

	public sbyte colorSender;

	public sbyte colorContent;

	public ChatSummaryLine(string prefix, string sender, string content, sbyte colorPrefix, sbyte colorSender, sbyte colorContent)
	{
		this.prefix = prefix;
		this.sender = sender;
		this.content = content;
		this.colorPrefix = colorPrefix;
		this.colorSender = colorSender;
		this.colorContent = colorContent;
	}
}

public class ChatManager
{

    public sealed class __TabState
    {
        public ChatManager instance;
        public bool blockGlobalChat;
        public bool blockPrivateChat;
        public bool isMessageClan;
        public bool isMessagePt;
        public Hashtable widthCache;
    }

    private static void _InitTabState(__TabState s)
    {
        s.widthCache = new Hashtable();
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_ChatManager;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_ChatManager = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	public MyVector chatTabs;

	public int isNewMessage;
    private static ref ChatManager instance => ref _S.instance;

	public int currentTabIndex;
    public static ref bool blockGlobalChat => ref _S.blockGlobalChat;
    public static ref bool blockPrivateChat => ref _S.blockPrivateChat;
    public static ref bool isMessageClan => ref _S.isMessageClan;
    public static ref bool isMessagePt => ref _S.isMessagePt;

	public MyVector waitList = new MyVector();

	public MyVector recentChats = new MyVector();

	private Hashtable tabMap = new Hashtable();
    private static ref Hashtable widthCache => ref _S.widthCache;

	public ChatManager()
	{
		chatTabs = new MyVector();
		addTabToMap(new ChatTab("Hệ Thống", 5));
		addTabToMap(new ChatTab(mResources.PUBLICCHAT[0], 0));
		addTabToMap(new ChatTab(mResources.PARTYCHAT[0], 1));
		addTabToMap(new ChatTab(mResources.GLOBALCHAT[0], 3));
		addTabToMap(new ChatTab(mResources.CLANCHAT[0], 4));
	}

	private void addTabToMap(ChatTab tab)
	{
		chatTabs.addElement(tab);
		if (!tabMap.ContainsKey(tab.ownerName))
		{
			tabMap.Add(tab.ownerName, tab);
		}
	}

	public void switchToNextTab()
	{
		currentTabIndex++;
		if (currentTabIndex > chatTabs.size() - 1)
		{
			currentTabIndex = 0;
		}
	}

	public void switchToPreviousTab()
	{
		currentTabIndex--;
		if (currentTabIndex < 0)
		{
			currentTabIndex = chatTabs.size() - 1;
		}
	}

	public void switchToTab(int index)
	{
		currentTabIndex = index;
	}

	public void switchToTab(ChatTab t)
	{
		currentTabIndex = chatTabs.indexOf(t);
	}

	public void switchToLastTab()
	{
		currentTabIndex = chatTabs.size() - 1;
	}

	public bool findWaitPerson(string nick)
	{
		for (int i = 0; i < waitList.size(); i++)
		{
			if (((string)waitList.elementAt(i)).Equals(nick))
			{
				return true;
			}
		}
		return false;
	}

	public static ChatManager gI()
	{
		return (instance != null) ? instance : (instance = new ChatManager());
	}

	public ChatTab findTab(string ownerName)
	{
		if (tabMap.ContainsKey(ownerName))
		{
			return (ChatTab)tabMap[ownerName];
		}
		return null;
	}

	public void addChat(string ownerName, string whoChat, string text)
	{
		addChat(ownerName, whoChat, text, null);
	}

	public void addChat(string ownerName, string whoChat, string text, Item item)
	{
		addChat(ownerName, whoChat, text, item, null);
	}

	public void addChat(string ownerName, string whoChat, string text, Item item, VoiceChatData voice)
	{
		ChatTab chatTab = findTab(ownerName);
		if (chatTab == null)
		{
			chatTab = addNewTab(ownerName);
		}
		chatTab.addChat(whoChat, text, item, voice);
		sbyte colorPrefix = 4;
		sbyte colorSender = 11;
		sbyte colorContent = 11;
		string prefix = string.Empty;
		bool isSelf = whoChat.Equals(Char.getMyChar().cName);
		if (voice != null && !isSelf)
		{
			VoiceChat.EnqueueAutoPlay(chatTab.type, chatTab.ownerName, whoChat, voice);
		}
		if (chatTab.type == 3)
		{
			prefix = "[TG]";
			colorPrefix = 11;
			colorSender = 11;
			colorContent = 11;
		}
		else if (chatTab.type == 1)
		{
			prefix = "[PT]";
			colorPrefix = 15;
			colorSender = 15;
			colorContent = 15;
		}
		else if (chatTab.type == 4)
		{
			prefix = "[GT]";
			colorPrefix = 14;
			colorSender = 14;
			colorContent = 14;
		}
		else if (chatTab.type == 2)
		{
			prefix = "[IB]";
			colorPrefix = 9;
			colorSender = 9;
			colorContent = 9;
		}
		else if (chatTab.type == 0)
		{
			prefix = "[CC]";
			colorPrefix = 10;
			colorSender = 10;
			colorContent = 10;
		}
		if (isSelf)
		{
			colorSender = 10;
		}
		if (whoChat.Equals(mResources.SERVER_ALERT))
		{
			prefix = "[SV]";
			colorPrefix = 13;
			colorSender = 11;
			colorContent = 11;
		}
		if (item != null)
		{
			colorContent = 11;
		}
		if (!string.IsNullOrEmpty(prefix))
		{
			addChatSummary(prefix, whoChat, text, colorPrefix, colorSender, colorContent);
		}
	}

	public void addChatSummary(string prefix, string sender, string content, sbyte colorPrefix, sbyte colorSender, sbyte colorContent)
	{
		int maxW = 165;
		int firstMaxW = maxW;
		if (!string.IsNullOrEmpty(prefix))
		{
			firstMaxW -= getWidthCached(prefix) + 2;
		}
		if (!string.IsNullOrEmpty(sender) && !sender.Equals(string.Empty))
		{
			firstMaxW -= getWidthCached("@" + sender + ": ");
		}
		if (TinNhan.GetTextWidthWithEmoji(content, mFont.tahoma_7, 26) <= firstMaxW)
		{
			recentChats.addElement(new ChatSummaryLine(prefix, sender, content, colorPrefix, colorSender, colorContent));
		}
		else
		{
			string[] words = content.Split(' ');
			string line1 = string.Empty;
			int wordIdx = 0;
			for (; wordIdx < words.Length; wordIdx++)
			{
				string test = (line1 == string.Empty) ? words[wordIdx] : (line1 + " " + words[wordIdx]);
				if (TinNhan.GetTextWidthWithEmoji(test, mFont.tahoma_7, 26) > firstMaxW)
				{
					break;
				}
				line1 = test;
			}
			if (wordIdx == 0 && words.Length > 0)
			{
				recentChats.addElement(new ChatSummaryLine(prefix, sender, string.Empty, colorPrefix, colorSender, colorContent));
			}
			else
			{
				recentChats.addElement(new ChatSummaryLine(prefix, sender, line1, colorPrefix, colorSender, colorContent));
			}
			StringBuilder sb = new StringBuilder();
			for (int i = wordIdx; i < words.Length; i++)
			{
				sb.Append(words[i]);
				if (i < words.Length - 1)
				{
					sb.Append(" ");
				}
			}
			string rest = sb.ToString();
			if (!string.IsNullOrEmpty(rest))
			{
				string[] array = TinNhan.SplitWithEmoji(rest, mFont.tahoma_7, maxW, 26);
				for (int j = 0; j < array.Length; j++)
				{
					recentChats.addElement(new ChatSummaryLine(string.Empty, string.Empty, array[j], colorPrefix, colorSender, colorContent));
				}
			}
		}
		while (recentChats.size() > 50)
		{
			recentChats.removeElementAt(0);
		}
		if (GameScr.gI() != null && GameScr.gI().scrollChatSummary != null)
		{
			GameScr.gI().updateScrollChatSummary();
		}
	}

	private int getWidthCached(string s)
	{
		if (widthCache.ContainsKey(s))
		{
			return (int)widthCache[s];
		}
		int width = mFont.tahoma_7.getWidth(s);
		if (widthCache.Count < 500)
		{
			widthCache.Add(s, width);
		}
		return width;
	}

	public void addPublicInfo(string text)
	{
		ChatTab chatTab = findTab(mResources.PUBLICCHAT[0]);
		if (chatTab != null)
		{
			chatTab.addInfo(text);
		}
	}

	public ChatTab getCurrentChatTab()
	{
		return (ChatTab)chatTabs.elementAt(currentTabIndex);
	}

	public ChatTab addNewTab(string friendName)
	{
		ChatTab chatTab = new ChatTab(friendName, 2);
		if (!GameCanvas.isTouch)
		{
			chatTab.addInfo("c2" + mResources.CLOSE_CURTAB);
		}
		addTabToMap(chatTab);
		return chatTab;
	}

	public void addWaitList(string nick)
	{
		for (int i = 0; i < waitList.size(); i++)
		{
			if (((string)waitList.elementAt(i)).Equals(nick))
			{
				return;
			}
		}
		waitList.addElement(nick);
	}

	public int postWaitPerson()
	{
		int result = -1;
		for (int i = 3; i < chatTabs.size(); i++)
		{
			ChatTab chatTab = (ChatTab)chatTabs.elementAt(i);
			for (int j = 0; j < waitList.size(); j++)
			{
				if (chatTab.ownerName.Equals(waitList.elementAt(j).ToString()))
				{
					return i;
				}
			}
		}
		return result;
	}

	public void removeFromWaitList(string nick)
	{
		for (int i = 0; i < waitList.size(); i++)
		{
			if (((string)waitList.elementAt(i)).Equals(nick))
			{
				waitList.removeElementAt(i);
				break;
			}
		}
	}

	public void removePrivateTab(ChatTab tab)
	{
		if (tab == null || tab.type != 2)
		{
			return;
		}
		chatTabs.removeElement(tab);
		if (tabMap.ContainsKey(tab.ownerName))
		{
			tabMap.Remove(tab.ownerName);
		}
		removeFromWaitList(tab.ownerName);
		if (currentTabIndex >= chatTabs.size())
		{
			currentTabIndex = chatTabs.size() - 1;
		}
		if (currentTabIndex < 0)
		{
			currentTabIndex = 0;
		}
	}

	public void removeAllPrivateTabs()
	{
		for (int i = chatTabs.size() - 1; i >= 0; i--)
		{
			ChatTab tab = (ChatTab)chatTabs.elementAt(i);
			if (tab != null && tab.type == 2)
			{
				if (tabMap.ContainsKey(tab.ownerName))
				{
					tabMap.Remove(tab.ownerName);
				}
				chatTabs.removeElementAt(i);
			}
		}
		waitList.removeAllElements();
		if (currentTabIndex >= chatTabs.size())
		{
			currentTabIndex = chatTabs.size() - 1;
		}
		if (currentTabIndex < 0)
		{
			currentTabIndex = 0;
		}
	}

	public void clear()
	{
		instance = null;
	}
}
