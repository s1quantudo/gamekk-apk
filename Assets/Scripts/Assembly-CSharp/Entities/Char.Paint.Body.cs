using Functions.Auto;
using System;
using System.Collections;

public partial class Char
{

	private int getBodyPaintId()
	{
		dxBody = 0;
		dyBody = 0;
		CharPartInfo charPartInfo = null;
		Part part = GameScr.parts[body];
		if (statusMe == 3)
		{
			charPartInfo = (CharPartInfo)CharPartInfo.body_jump.get(body + string.Empty);
			if (charPartInfo != null)
			{
				CharPartInfo charPartInfo2 = (CharPartInfo)charPartInfo.item.get(arrItemMounts[4].template.id + string.Empty);
				if (charPartInfo2 != null)
				{
					dxBody = charPartInfo2.dx;
					dyBody = charPartInfo2.dy;
					return (part == null) ? charPartInfo.idSmall : part.pi[frameFix].id;
				}
			}
			switch (body)
			{
			case 1:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 4;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 4;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -8;
					dyBody = -6;
				}
				return 13;
			case 3:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 4;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 4;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -8;
					dyBody = -6;
				}
				return 45;
			case 5:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 4;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 4;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -9;
					dyBody = -7;
				}
				return 73;
			case 7:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 4;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 4;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -9;
					dyBody = -7;
				}
				return 101;
			case 10:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 4;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 4;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -9;
					dyBody = -7;
				}
				return 137;
			case 18:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 4;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 4;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -9;
					dyBody = -7;
				}
				return 365;
			case 20:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 4;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 4;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -9;
					dyBody = -7;
				}
				return 391;
			case 22:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 4;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 4;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -9;
					dyBody = -7;
				}
				return 417;
			case 29:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 1;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 1;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -3;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -11;
					dyBody = -6;
				}
				return 472;
			case 32:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 1;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 1;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -3;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -11;
					dyBody = -6;
				}
				return 506;
			case 34:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 3;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 3;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -8;
					dyBody = -7;
				}
				return 531;
			case 36:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 3;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 3;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -8;
					dyBody = -7;
				}
				return 559;
			case 38:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 3;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 3;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -8;
					dyBody = -7;
				}
				return 798;
			case 42:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 3;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 3;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -8;
					dyBody = -7;
				}
				return 970;
			case 94:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -4;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -12;
					dyBody = -7;
				}
				return 1142;
			case 141:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 3;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 3;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -9;
					dyBody = -7;
				}
				return 1348;
			case 154:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = -3;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = -3;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -8;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -15;
					dyBody = -3;
				}
				return 1487;
			case 156:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 1;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 1;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -4;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -10;
					dyBody = -7;
				}
				return 1507;
			case 157:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 4;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 4;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -8;
					dyBody = -7;
				}
				return 1812;
			case 173:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 4;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 4;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -8;
					dyBody = -7;
				}
				return 1838;
			case 180:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 4;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 4;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -8;
					dyBody = -7;
				}
				return 1959;
			case 183:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 4;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 4;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -8;
					dyBody = -7;
				}
				return 1987;
			case 186:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = -3;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = -3;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -6;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -14;
					dyBody = -5;
				}
				return 2117;
			case 189:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = -3;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = -3;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -6;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -14;
					dyBody = -5;
				}
				return 2144;
			case 206:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -5;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -10;
					dyBody = -6;
				}
				return 2459;
			case 197:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -5;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -10;
					dyBody = -6;
				}
				return 2342;
			case 199:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = -1;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -5;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -10;
					dyBody = -6;
				}
				return 2373;
			default:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 3;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 3;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = 0;
					dyBody = -4;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -7;
					dyBody = -6;
				}
				return 13;
			}
		}
		if (!isBocdau)
		{
			charPartInfo = (CharPartInfo)CharPartInfo.body_normal.get(body + string.Empty);
			if (charPartInfo != null)
			{
				CharPartInfo charPartInfo3 = (CharPartInfo)charPartInfo.item.get(arrItemMounts[4].template.id + string.Empty);
				if (charPartInfo3 != null)
				{
					dxBody = charPartInfo3.dx;
					dyBody = charPartInfo3.dy;
					return (part == null) ? charPartInfo.idSmall : part.pi[frameFix].id;
				}
			}
			switch (body)
			{
			case 1:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 2;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 2;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = 0;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -5;
					dyBody = -2;
				}
				return 9;
			case 3:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -3;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -5;
					dyBody = -3;
				}
				return 41;
			case 5:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -6;
					dyBody = -2;
				}
				return 70;
			case 7:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -6;
					dyBody = -2;
				}
				return 97;
			case 10:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -6;
					dyBody = -2;
				}
				return 133;
			case 18:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -6;
					dyBody = -2;
				}
				return 369;
			case 20:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -6;
					dyBody = -2;
				}
				return 395;
			case 22:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -6;
					dyBody = -2;
				}
				return 421;
			case 29:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -6;
					dyBody = -2;
				}
				return 468;
			case 32:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -6;
					dyBody = -2;
				}
				return 502;
			case 34:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -5;
					dyBody = -2;
				}
				return 540;
			case 36:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -5;
					dyBody = -2;
				}
				return 555;
			case 38:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -5;
					dyBody = -2;
				}
				return 794;
			case 42:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -5;
					dyBody = -2;
				}
				return 966;
			case 94:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -5;
					dyBody = -2;
				}
				return 1139;
			case 141:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = -2;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = -2;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -3;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -7;
					dyBody = -1;
				}
				return 1343;
			case 154:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = 0;
					dyBody = 1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -3;
					dyBody = -1;
				}
				return 1479;
			case 156:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 3;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 3;
					dyBody = -2;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = 0;
					dyBody = 2;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -3;
					dyBody = 0;
				}
				return 1502;
			case 157:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -6;
					dyBody = -2;
				}
				return 1808;
			case 173:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -6;
					dyBody = -2;
				}
				return 1834;
			case 180:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -6;
					dyBody = -2;
				}
				return 1955;
			case 183:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -1;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -6;
					dyBody = -2;
				}
				return 1983;
			case 186:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -2;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -8;
					dyBody = -2;
				}
				return 2135;
			case 189:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 0;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -2;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -8;
					dyBody = -2;
				}
				return 2135;
			case 206:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = -3;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = -3;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -4;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -9;
					dyBody = -1;
				}
				return 2456;
			case 197:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = -3;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = -3;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -4;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -5;
					dyBody = -1;
				}
				return 2337;
			case 199:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = -3;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = -3;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = -4;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -5;
					dyBody = -1;
				}
				return 2363;
			default:
				if (arrItemMounts[4].template.id == 443)
				{
					dxBody = 2;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 523)
				{
					dxBody = 2;
					dyBody = -1;
				}
				else if (arrItemMounts[4].template.id == 485)
				{
					dxBody = 0;
					dyBody = 0;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxBody = -5;
					dyBody = -2;
				}
				return 9;
			}
		}
		charPartInfo = (CharPartInfo)CharPartInfo.body_boc_dau.get(body + string.Empty);
		if (charPartInfo != null)
		{
			CharPartInfo charPartInfo4 = (CharPartInfo)charPartInfo.item.get(arrItemMounts[4].template.id + string.Empty);
			if (charPartInfo4 != null)
			{
				dxBody = charPartInfo4.dx;
				dyBody = charPartInfo4.dy;
				return (part == null) ? charPartInfo.idSmall : part.pi[frameFix].id;
			}
		}
		switch (body)
		{
		case 1:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 3;
				dyBody = -3;
				dxBody = 4;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 3;
				dyBody = -3;
				dxBody = 4;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -8;
				dyBody = -6;
			}
			return 13;
		case 3:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 4;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 4;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -8;
				dyBody = -6;
			}
			return 45;
		case 5:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 4;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 4;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -9;
				dyBody = -7;
			}
			return 73;
		case 7:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 4;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 4;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -9;
				dyBody = -7;
			}
			return 101;
		case 10:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 4;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 4;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -9;
				dyBody = -7;
			}
			return 137;
		case 18:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 4;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 4;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -9;
				dyBody = -7;
			}
			return 365;
		case 20:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 4;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 4;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -9;
				dyBody = -7;
			}
			return 391;
		case 22:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 4;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 4;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -9;
				dyBody = -7;
			}
			return 417;
		case 29:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 1;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 1;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -3;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -11;
				dyBody = -6;
			}
			return 472;
		case 32:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 1;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 1;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -3;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -11;
				dyBody = -6;
			}
			return 506;
		case 34:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 3;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 3;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -8;
				dyBody = -7;
			}
			return 531;
		case 36:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 3;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 3;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -8;
				dyBody = -7;
			}
			return 559;
		case 38:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 3;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 3;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -8;
				dyBody = -7;
			}
			return 798;
		case 42:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 3;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 3;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -8;
				dyBody = -7;
			}
			return 970;
		case 94:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 0;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 0;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -4;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -12;
				dyBody = -7;
			}
			return 1142;
		case 141:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 3;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 3;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -9;
				dyBody = -7;
			}
			return 1348;
		case 154:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = -3;
				dyBody = 0;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = -3;
				dyBody = 0;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -8;
				dyBody = 0;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -15;
				dyBody = -3;
			}
			return 1487;
		case 156:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 1;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 1;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -4;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -10;
				dyBody = -7;
			}
			return 1507;
		case 157:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 4;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 4;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -8;
				dyBody = -7;
			}
			return 1812;
		case 173:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 4;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 4;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -8;
				dyBody = -7;
			}
			return 1838;
		case 180:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 4;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 4;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -8;
				dyBody = -7;
			}
			return 1959;
		case 183:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 4;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 4;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -8;
				dyBody = -7;
			}
			return 1987;
		case 186:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = -3;
				dyBody = -2;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = -3;
				dyBody = -2;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -6;
				dyBody = -2;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -14;
				dyBody = -5;
			}
			return 2117;
		case 189:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = -3;
				dyBody = -2;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = -3;
				dyBody = -2;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -6;
				dyBody = -2;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -14;
				dyBody = -5;
			}
			return 2144;
		case 206:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -5;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -10;
				dyBody = -6;
			}
			return 2459;
		case 197:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -5;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -10;
				dyBody = -6;
			}
			return 2342;
		case 199:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = -1;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = -5;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -10;
				dyBody = -6;
			}
			return 2373;
		default:
			if (arrItemMounts[4].template.id == 443)
			{
				dxBody = 3;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 523)
			{
				dxBody = 3;
				dyBody = -3;
			}
			else if (arrItemMounts[4].template.id == 485)
			{
				dxBody = 0;
				dyBody = -4;
			}
			else if (arrItemMounts[4].template.id == 524)
			{
				dxBody = -7;
				dyBody = -6;
			}
			return 13;
		}
	}
}
