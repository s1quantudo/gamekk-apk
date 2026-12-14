

namespace W3
{
public class Party
{
	public int charId;

	public sbyte classId;

	public int level;

	public short iconId;

	public string name;

	public string clanName;

	public bool isLock;

	public Char c;

	public int size;

	public static short getClassIcon(int classId)
	{
		switch (classId)
		{
		case 0:
			return 647;
		case 1:
			return 1182;
		case 2:
			return 1181;
		case 3:
			return 643;
		case 4:
			return 645;
		case 5:
			return 676;
		case 6:
			return 1119;
		default:
			return -1;
		}
	}

	public Party(sbyte classId, int level, string name, int size)
	{
		this.classId = classId;
		iconId = getClassIcon(classId);
		this.name = name;
		this.level = level;
		this.size = size;
	}

	public Party(int charId, sbyte classId, string name, bool isLock)
	{
		this.charId = charId;
		this.classId = classId;
		this.isLock = isLock;
		iconId = getClassIcon(classId);
		this.name = name;
		if (charId == Char.getMyChar().charID)
		{
			c = Char.getMyChar();
		}
		else
		{
			c = GameScr.findCharInMap(charId);
		}
	}

	public static void refreshAll()
	{
		for (int i = 0; i < GameScr.vParty.size(); i++)
		{
			Party party = (Party)GameScr.vParty.elementAt(i);
			if (party.charId != Char.getMyChar().charID)
			{
				party.c = GameScr.findCharInMap(party.charId);
			}
		}
	}

	public static void refresh(Char cc)
	{
		for (int i = 0; i < GameScr.vParty.size(); i++)
		{
			Party party = (Party)GameScr.vParty.elementAt(i);
			if (party.charId == cc.charID)
			{
				party.c = cc;
				break;
			}
		}
	}

	public static void clear(int charId)
	{
		for (int i = 0; i < GameScr.vParty.size(); i++)
		{
			Party party = (Party)GameScr.vParty.elementAt(i);
			if (party.charId == charId)
			{
				party.c = null;
				break;
			}
		}
	}
}
}
