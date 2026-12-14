using System;

namespace W1
{
public class Readmsg
{
	public const sbyte SUB2_LOAD_VI_THU = 0;

	public const sbyte SUB2_CHANGE_VI_THU = 1;

	public const sbyte SUB2_TIME_COUNT_DOWN = 2;

	public void onSubmsg(Message msg)
	{
		try
		{
			switch (msg.reader().readByte())
			{
			case 0:
				onVithuInfo(msg);
				break;
			case 1:
				onChangeVithu(msg);
				break;
			case 2:
				onCountDown(msg);
				break;
			}
		}
		catch (Exception)
		{
		}
	}

	public void onChangeVithu(Message msg)
	{
		try
		{
			Char obj = null;
			int num = msg.reader().readInt();
			obj = ((Char.getMyChar().charID != num) ? GameScr.findCharInMap(num) : Char.getMyChar());
			if (obj != null)
			{
				int num2 = msg.reader().readShort();
				sbyte b = msg.reader().readByte();
				if (num2 > 0)
				{
					short pointx = (short)obj.cx;
					short pointy = (short)(obj.cy - 40);
					obj.mobVithu = new Mob(-1, false, false, false, false, false, num2, 1, 0, 0, 0, pointx, pointy, 4, 0, (b != 0) ? true : false, false);
					obj.mobVithu.status = 5;
				}
				else
				{
					obj.mobVithu = null;
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public void onVithuInfo(Message msg)
	{
		try
		{
			Char obj = null;
			int num = msg.reader().readInt();
			obj = ((Char.getMyChar().charID != num) ? GameScr.findCharInMap(num) : Char.getMyChar());
			if (obj == null)
			{
				return;
			}
			obj.arrItemViThu = new Item[5];
			for (int i = 0; i < obj.arrItemViThu.Length; i++)
			{
				short num2 = msg.reader().readShort();
				if (num2 > -1)
				{
					obj.arrItemViThu[i] = new Item();
					obj.arrItemViThu[i].indexUI = i;
					obj.arrItemViThu[i].typeUI = 51;
					obj.arrItemViThu[i].template = ItemTemplates.get(num2);
					obj.arrItemViThu[i].upgrade = msg.reader().readByte();
					long expViThu = msg.reader().readLong();
					obj.arrItemViThu[i].expires = (expViThu == 0L) ? -1L : expViThu;
					obj.arrItemViThu[i].sys = msg.reader().readByte();
					sbyte b = msg.reader().readByte();
					obj.arrItemViThu[i].options = new MyVector();
					for (int j = 0; j < b; j++)
					{
						obj.arrItemViThu[i].options.addElement(new ItemOption(msg.reader().readUnsignedByte(), msg.reader().readInt()));
					}
				}
			}
		}
		catch (Exception)
		{
		}
	}

	public TimecountDown findTime(int id)
	{
		for (int i = 0; i < GameScr.VecTime.size(); i++)
		{
			TimecountDown timecountDown = (TimecountDown)GameScr.VecTime.elementAt(i);
			if (timecountDown != null && timecountDown.id == id)
			{
				return timecountDown;
			}
		}
		return null;
	}

	public void onCountDown(Message msg)
	{
		try
		{
			short id = msg.reader().readShort();
			string tile = msg.reader().readUTF();
			int num = msg.reader().readInt();
			short idIcon = msg.reader().readShort();
			sbyte b = msg.reader().readByte();
			if (num < 0)
			{
				return;
			}
			TimecountDown timecountDown = findTime(id);
			int num2 = num;
			if (timecountDown == null)
			{
				timecountDown = new TimecountDown(id, idIcon, num2, tile, b);
				GameScr.VecTime.addElement(timecountDown);
			}
			if (timecountDown != null)
			{
				timecountDown.tile = tile;
				timecountDown.idIcon = idIcon;
				timecountDown.setsecond(num2);
				if (b == -2)
				{
					timecountDown.wantdestroy = true;
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
}
