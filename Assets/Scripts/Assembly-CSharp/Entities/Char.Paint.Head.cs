using Functions.Auto;
using System;
using System.Collections;

public partial class Char
{

	private int getHeadId()
	{
		dxHead = (dyHead = 0);
		Part part = GameScr.parts[head];
		CharPartInfo charPartInfo = null;
		if (statusMe == 3)
		{
			charPartInfo = (CharPartInfo)CharPartInfo.head_jump.get(head + string.Empty);
			if (charPartInfo != null)
			{
				CharPartInfo charPartInfo2 = (CharPartInfo)charPartInfo.item.get(arrItemMounts[4].template.id + string.Empty);
				if (charPartInfo2 != null)
				{
					dxHead = charPartInfo2.dx;
					dyHead = charPartInfo2.dy;
					return (part == null) ? charPartInfo.idSmall : part.pi[frameFix].id;
				}
			}
			switch (head)
			{
			case 2:
				dxHead = 0;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 33;
			case 11:
				dxHead = 0;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 147;
			case 23:
				dxHead = 1;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 427;
			case 24:
				dxHead = 1;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 430;
			case 25:
				dxHead = 3;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 433;
			case 26:
				dxHead = 0;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 436;
			case 27:
				dxHead = 0;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 439;
			case 28:
				dxHead = 0;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 442;
			case 112:
				dxHead = 1;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 148;
			case 113:
				dxHead = -1;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 443;
			case 124:
				dxHead = 1;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1235;
			case 125:
				dxHead = -1;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1237;
			case 126:
				dxHead = -1;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1255;
			case 127:
				dxHead = -1;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1257;
			case 137:
				dxHead = 0;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1309;
			case 138:
				dxHead = 0;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1311;
			case 139:
				dxHead = 2;
				dyHead = -5;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1315;
			case 140:
				dxHead = 3;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1313;
			case 146:
				dxHead = 1;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1416;
			case 147:
				dxHead = -2;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1418;
			case 148:
				dxHead = 0;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1422;
			case 149:
				dxHead = -2;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1424;
			case 150:
				dxHead = 0;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1441;
			case 151:
				dxHead = -2;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1439;
			case 152:
				dxHead = 1;
				dyHead = -4;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1447;
			case 153:
				dxHead = 0;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1445;
			case 158:
				dxHead = -2;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1585;
			case 159:
				dxHead = 0;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1589;
			case 160:
				dxHead = 2;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1587;
			case 161:
				dxHead = 3;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1595;
			case 162:
				dxHead = -5;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1597;
			case 163:
				dxHead = -3;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1604;
			case 179:
				dxHead = 3;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 1978;
			case 182:
				dxHead = 3;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 2006;
			case 185:
				dxHead = -4;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 2129;
			case 188:
				dxHead = 0;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 2156;
			case 205:
				dxHead = 0;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 2451;
			case 210:
				dxHead = 0;
				dyHead = -5;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 2519;
			case 211:
				dxHead = -1;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 2521;
			case 212:
				dxHead = -2;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 2523;
			case 213:
				dxHead = 0;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 2525;
			case 214:
				dxHead = 1;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 2526;
			default:
				dxHead = 2;
				dyHead = -5;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dxHead -= 2;
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 7;
						dyHead--;
					}
				}
				return 33;
			}
		}
		if (!isBocdau)
		{
			charPartInfo = (CharPartInfo)CharPartInfo.head_normal.get(head + string.Empty);
			if (charPartInfo != null)
			{
				CharPartInfo charPartInfo3 = (CharPartInfo)charPartInfo.item.get(arrItemMounts[4].template.id + string.Empty);
				if (charPartInfo3 != null)
				{
					dxHead = charPartInfo3.dx;
					dyHead = charPartInfo3.dy;
					return (part == null) ? charPartInfo.idSmall : part.pi[frameFix].id;
				}
			}
			switch (head)
			{
			case 2:
				dxHead = -1;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 33;
			case 11:
				dxHead = -2;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 147;
			case 23:
				dxHead = -1;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 427;
			case 24:
				dxHead = -1;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 430;
			case 25:
				dxHead = 1;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 433;
			case 26:
				dxHead = -2;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 436;
			case 27:
				dxHead = -2;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 439;
			case 28:
				dxHead = -2;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 442;
			case 112:
				dxHead = -1;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 148;
			case 113:
				dxHead = -3;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 443;
			case 124:
				dxHead = -1;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1235;
			case 125:
				dxHead = -1;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1237;
			case 126:
				dxHead = -1;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1255;
			case 127:
				dxHead = -3;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1257;
			case 137:
				dxHead = -2;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1309;
			case 138:
				dxHead = -2;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1311;
			case 139:
				dxHead = 0;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1315;
			case 140:
				dxHead = 1;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1313;
			case 146:
				dxHead = -1;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1416;
			case 147:
				dxHead = -4;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1418;
			case 148:
				dxHead = -2;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1422;
			case 149:
				dxHead = -4;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1424;
			case 150:
				dxHead = -2;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1441;
			case 151:
				dxHead = -4;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1439;
			case 152:
				dxHead = -1;
				dyHead = -2;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1447;
			case 153:
				dxHead = -2;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1445;
			case 158:
				dxHead = -4;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1585;
			case 159:
				dxHead = -2;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1589;
			case 160:
				dxHead = 0;
				dyHead = 0;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1587;
			case 161:
				dxHead = 1;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1595;
			case 162:
				dxHead = -7;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1597;
			case 163:
				dxHead = -5;
				dyHead = 0;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1604;
			case 179:
				dxHead = 1;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 1978;
			case 182:
				dxHead = 1;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 2006;
			case 185:
				dxHead = -6;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 2129;
			case 188:
				dxHead = -2;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 2156;
			case 205:
				dxHead = -2;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 2451;
			case 210:
				dxHead = -2;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 2519;
			case 211:
				dxHead = -3;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 2521;
			case 212:
				dxHead = -4;
				dyHead = 0;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 2523;
			case 213:
				dxHead = 0;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 2525;
			case 214:
				dxHead = -1;
				dyHead = -1;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 2526;
			default:
				dxHead = -1;
				dyHead = -3;
				if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
				{
					if (arrItemMounts[4].template.id == 485)
					{
						dyHead++;
					}
					else if (arrItemMounts[4].template.id == 524)
					{
						dxHead -= 5;
						dyHead--;
					}
				}
				return 33;
			}
		}
		charPartInfo = (CharPartInfo)CharPartInfo.head_boc_dau.get(head + string.Empty);
		if (charPartInfo != null)
		{
			CharPartInfo charPartInfo4 = (CharPartInfo)charPartInfo.item.get(arrItemMounts[4].template.id + string.Empty);
			if (charPartInfo4 != null)
			{
				dxHead = charPartInfo4.dx;
				dyHead = charPartInfo4.dy;
				return (part == null) ? charPartInfo.idSmall : part.pi[frameFix].id;
			}
		}
		switch (head)
		{
		case 2:
			dxHead = 2;
			dyHead = -5;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 33;
		case 11:
			dxHead = 0;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 147;
		case 23:
			dxHead = 1;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 427;
		case 24:
			dxHead = 1;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 430;
		case 25:
			dxHead = 3;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 433;
		case 26:
			dxHead = 0;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 436;
		case 27:
			dxHead = 0;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 439;
		case 28:
			dxHead = 0;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 442;
		case 112:
			dxHead = 1;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 148;
		case 113:
			dxHead = -1;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 443;
		case 124:
			dxHead = 1;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1235;
		case 125:
			dxHead = -1;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1237;
		case 126:
			dxHead = -1;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1255;
		case 127:
			dxHead = -1;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1257;
		case 137:
			dxHead = 0;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1309;
		case 138:
			dxHead = 0;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1311;
		case 139:
			dxHead = 2;
			dyHead = -5;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1315;
		case 140:
			dxHead = 3;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1313;
		case 146:
			dxHead = 1;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1416;
		case 147:
			dxHead = -2;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1418;
		case 148:
			dxHead = 0;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1422;
		case 149:
			dxHead = -2;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1424;
		case 150:
			dxHead = 0;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1441;
		case 151:
			dxHead = -2;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1439;
		case 152:
			dxHead = 1;
			dyHead = -4;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1447;
		case 153:
			dxHead = 0;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1445;
		case 158:
			dxHead = -2;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1585;
		case 159:
			dxHead = 0;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1589;
		case 160:
			dxHead = 2;
			dyHead = -2;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1587;
		case 161:
			dxHead = 3;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1595;
		case 162:
			dxHead = -5;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1597;
		case 163:
			dxHead = -3;
			dyHead = -2;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1604;
		case 179:
			dxHead = 3;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 1978;
		case 182:
			dxHead = 3;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 2006;
		case 185:
			dxHead = -4;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 2129;
		case 188:
			dxHead = 0;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 2156;
		case 205:
			dxHead = 0;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 2451;
		case 210:
			dxHead = 0;
			dyHead = -5;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 2519;
		case 211:
			dxHead = -1;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 2521;
		case 212:
			dxHead = -2;
			dyHead = -2;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 2523;
		case 213:
			dxHead = 0;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 2525;
		case 214:
			dxHead = 1;
			dyHead = -3;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 2526;
		default:
			dxHead = 2;
			dyHead = -5;
			if (arrItemMounts[4].template.id != 443 && arrItemMounts[4].template.id != 523)
			{
				if (arrItemMounts[4].template.id == 485)
				{
					dxHead -= 2;
					dyHead++;
				}
				else if (arrItemMounts[4].template.id == 524)
				{
					dxHead -= 7;
					dyHead--;
				}
			}
			return 33;
		}
	}
}
