

namespace W2
{
public class ChatTab
{
	public int type;

	public string ownerName;

	public MyVector contents = new MyVector();

	public MyVector itemContents = new MyVector();

	public MyVector voiceContents = new MyVector();

	public long lastMessageTime;

	public ChatTab(string ownerName, int type)
	{
		this.ownerName = ownerName;
		this.type = type;
		lastMessageTime = mSystem.currentTimeMillis();
	}

	public void addChat(string whoChat, string text)
	{
		addChat(whoChat, text, null);
	}

	public void addChat(string whoChat, string text, Item item)
	{
		addChat(whoChat, text, item, null);
	}

	public void addChat(string whoChat, string text, Item item, VoiceChatData voice)
	{
		lastMessageTime = mSystem.currentTimeMillis();
		contents.addElement("@" + whoChat + ":");
		itemContents.addElement(null);
		voiceContents.addElement(null);
		MyVector lines = mFont.tahoma_7_white.splitFontVector(text, 500);
		for (int i = 0; i < lines.size(); i++)
		{
			contents.addElement(lines.elementAt(i));
			itemContents.addElement(item != null ? item.clone() : null);
			voiceContents.addElement(i == 0 ? voice : null);
		}
		clear();
	}

	private void clear()
	{
		while (contents.size() > 50)
		{
			contents.removeElementAt(0);
			if (itemContents.size() > 0) itemContents.removeElementAt(0);
			if (voiceContents.size() > 0) voiceContents.removeElementAt(0);
		}
	}

	public void addInfo(string text)
	{
		lastMessageTime = mSystem.currentTimeMillis();
		MyVector lines = mFont.tahoma_7_white.splitFontVector(text, 500);
		for (int i = 0; i < lines.size(); i++)
		{
			contents.addElement(lines.elementAt(i));
			itemContents.addElement(null);
			voiceContents.addElement(null);
		}
		clear();
	}

	public Item getItemAt(int index)
	{
		if (index < 0 || index >= itemContents.size()) return null;
		return (Item)itemContents.elementAt(index);
	}

	public VoiceChatData getVoiceAt(int index)
	{
		if (index < 0 || index >= voiceContents.size()) return null;
		return (VoiceChatData)voiceContents.elementAt(index);
	}
}
}
