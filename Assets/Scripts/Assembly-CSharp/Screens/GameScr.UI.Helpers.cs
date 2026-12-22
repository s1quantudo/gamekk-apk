using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public void showAlert(string title, string str, bool withMenuShow)
	{
		InfoDlg.hide();
		isPaintAlert = true;
		isLockKey = true;
		indexRow = 0;
		int targetH = withMenuShow ? System.Math.Max(95, FRAME_S_H - 40) : FRAME_S_H;
		setPopupSize(FRAME_S_W, targetH);
		right = new Command(mResources.CLOSE, 3);
		left = (center = null);
		textsTitle = title;
		texts = mFont.tahoma_7.splitFontVector(str, popupW - 30);
	}

	public void doCloseAlert()
	{
		isPaintAlert = false;
		textsTitle = null;
		texts = null;
		center = null;
		resetButton();
	}

	public void scrollDownAlert()
	{
		indexRowMax = texts.size();
		scrMain.setStyle(indexRowMax, 12, popupX, ystart + 12, popupW, popupH - 42 - ((textsTitle != null) ? 10 : 0), true, 1);
		indexRow = texts.size() - 1;
		scrMain.moveTo(indexRow * scrMain.ITEM_SIZE);
	}

	public void paintAlert(mGraphics g)
	{
		if (texts == null || !isPaintAlert)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		if (textsTitle != null)
		{
			paintTitle(g, textsTitle, false);
		}
		xstart = popupX + 15;
		ystart = popupY + 15;
		if (textsTitle != null)
		{
			ystart += 10;
		}
		indexRowMax = texts.size();
		scrMain.setStyle(indexRowMax, 12, popupX, ystart + 12, popupW, popupH - 42 - ((textsTitle != null) ? 10 : 0), true, 1);
		scrMain.setClip(g);
		yPaint = ystart;
		mFont mFont2 = mFont.tahoma_7_white;
		for (int i = 0; i < texts.size(); i++)
		{
			string text = (string)texts.elementAt(i);
			if (text == null || texts == null || mFont2 == null)
			{
				break;
			}
			if (text.StartsWith("c"))
			{
				if (text.StartsWith("c0"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_white;
				}
				else if (text.StartsWith("c1"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_yellow;
				}
				else if (text.StartsWith("c2"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_white;
				}
				else if (text.StartsWith("c3"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_yellow;
				}
				else if (text.StartsWith("c4"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_red;
				}
				else if (text.StartsWith("c5"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_red;
				}
				else if (text.StartsWith("c6"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_grey;
				}
				else if (text.StartsWith("c7"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7b_blue;
				}
				else if (text.StartsWith("c8"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_blue;
				}
				else if (text.StartsWith("c9"))
				{
					text = text.Substring(2);
					mFont2 = mFont.tahoma_7_green;
				}
			}
			mFont2.drawString(g, text, xstart + 5, yPaint += 12, 0);
		}
		if (indexRow >= 0)
		{
			SmallImage.drawSmallImage(g, 942, xstart - 5, ystart + 12 + 2 + indexRow * 12, 0, StaticObj.TOP_LEFT);
		}
	}

	private void setInfoFrameForLargeScreen()
	{
		if (!GameCanvas.isTouchControlLargeScreen || (isPaintClan && indexMenu == 0))
		{
			return;
		}
		inforX = popupX + 178;
		inforW = popupW - 184;
		inforY = popupY + 34;
		inforH = System.Math.Max(138, popupH - 64);
		if (isPaintTrade && indexMenu == 0)
		{
			inforX = popupX + 6 + 3 * indexSize;
			inforW = popupW - (11 + 6 * indexSize);
		}
		if (isPaintInfoMe)
		{
			if (indexMenu == 4)
			{
				int num = indexSize - 2;
				int stepY = num + 3;
				int frameH_kb = popupH - 40;
				int totalItemsH_kb = 5 * stepY + num;
				int verticalMargin_kb = (frameH_kb - totalItemsH_kb) / 2;
				int rightColX = popupX + 2 * verticalMargin_kb + 6 * (num + 3) - 2;
				inforX = rightColX + 6;
				inforY = popupY + 36;
				inforW = popupX + popupW - inforX - 7;
				inforH = 4 * stepY + num - 1;
				
			}
			else if (indexMenu == 5 || indexMenu == 6)
			{
				inforH = popupH - 39;
			}
		}
	}

	public void setLCR()
	{
		center = null;
		if (indexTitle == 0 && (indexMenu == 1 || indexMenu == 3 || indexMenu == 4))
		{
			left = null;
			if (indexMenu == 1 && indexTiemNang >= 1)
			{
				left = new Command(mResources.UPPOINT, 11084);
			}
			return;
		}
		switch (indexMenu)
		{
		case 0:
		{
			if (indexTitle != 1)
			{
				break;
			}
			Item item = getItemFocus(3);
			if (item != null)
			{
				left = cmdBagSelectItem;
				if (!hasLiveItemInfoPane())
				{
					center = cmdBagViewItemInfo;
				}
				else if (!isPaintItemInfo || itemFocus != item)
				{
					updateItemInfo(3, item);
				}
			}
			else
			{
				isPaintItemInfo = false;
				left = cmdBagSortItem;
			}
			break;
		}
		case 1:
		{
			if (indexTitle != 1)
			{
				if (indexTiemNang >= 1)
				{
					left = new Command(mResources.UPPOINT, 11084);
				}
				break;
			}
			left = null;
			if (indexSelect < 0)
			{
				if (indexTiemNang >= 1)
				{
					left = new Command(mResources.UPPOINT, 11084);
				}
				break;
			}
			SkillTemplate skillTemplate3 = Char.getMyChar().nClass.skillTemplates[indexSelect];
			Skill skill3 = Char.getMyChar().getSkill(skillTemplate3);
			if (skill3 != null)
			{
				if (skill3.point < skillTemplate3.maxPoint)
				{
					left = new Command(mResources.UPPOINT, 14001);
				}
				if (skill3.template.type == 1 || skill3.template.type == 4 || skill3.template.type == 2 || skill3.template.type == 3)
				{
					center = new Command(mResources.SHORCUT, 11081, skillTemplate3);
				}
				else
				{
					center = null;
				}
			}
			break;
		}
		case 2:
			if (indexTitle >= 1)
			{
				left = new Command(mResources.UPPOINT, 11084);
				center = new Command(string.Empty, 11084);
			}
			break;
		case 3:
			left = null;
			// center = new Command(mResources.CHANGE, 110854);
			break;
		case 4:
		{
			if (indexTitle != 1)
			{
				break;
			}
			left = null;
			Item item2 = getItemFocus(5);
			if (item2 != null)
			{
				if (currentCharViewInfo.charID == Char.getMyChar().charID)
				{
					left = new Command(mResources.SELECT, 11082);
					if (hasLiveItemInfoPane())
					{
						updateItemInfo(5, item2);
					}
					else
					{
						center = new Command(mResources.VIEW, 11083);
					}
				}
				else if (hasLiveItemInfoPane())
				{
					updateItemInfo(5, item2);
				}
				else
				{
					center = new Command(mResources.VIEW, 11083);
				}
			}
			else
			{
				isPaintItemInfo = false;
				if (!GameCanvas.isTouch && indextabTrangbi > 0)
				{
					left = new Command((indextabTrangbi == 16) ? mResources.tbi3 : mResources.tbi1, 2003);
				}
			}
			break;
		}
		case 5:
			left = null;
			if (indexTitle == 1 && indexSelect >= 0 && currentCharViewInfo.arrItemMounts[indexSelect] != null)
			{
				if (Char.getMyChar().charID == currentCharViewInfo.charID)
				{
					left = new Command(mResources.MOVEOUT, 1516);
				}
				center = new Command((!hasLiveItemInfoPane()) ? mResources.VIEW : string.Empty, 1515);
				if (hasLiveItemInfoPane() && (!isPaintItemInfo || itemFocus != currentCharViewInfo.arrItemMounts[indexSelect]))
				{
					updateItemInfo(41, currentCharViewInfo.arrItemMounts[indexSelect]);
				}
			}
			break;
		case 6:
		{
			if (indexBijuuMenu == 0)
			{
				left = null;
				if (indexTitle == 1 && indexSelect >= 0 && currentCharViewInfo.arrItemViThu[indexSelect] != null)
				{
					if (Char.getMyChar().charID == currentCharViewInfo.charID)
					{
						left = new Command(mResources.MOVEOUT, 508);
					}
					center = new Command((!hasLiveItemInfoPane()) ? mResources.VIEW : string.Empty, 503);
					if (hasLiveItemInfoPane() && (!isPaintItemInfo || itemFocus != currentCharViewInfo.arrItemViThu[indexSelect]))
					{
						updateItemInfo(51, currentCharViewInfo.arrItemViThu[indexSelect]);
					}
				}
				break;
			}
			if (indexBijuuMenu == 1)
			{
				if (indexTitle >= 1)
				{
					left = new Command(mResources.UPPOINT, 504);
				}
				break;
			}
			if (indexTitle == 1)
			{
				left = null;
				if (indexSelect >= 0)
				{
					SkillTemplate skillTemplate = Char.getMyChar().nClass.skillTemplates[indexSelect];
					Skill skill = Char.getMyChar().getSkill(skillTemplate);
					if (skill != null)
					{
						if (skill.point < skillTemplate.maxPoint)
						{
							left = new Command(mResources.UPPOINT, 14001);
						}
						if (skill.template.type == 1 || skill.template.type == 4 || skill.template.type == 2 || skill.template.type == 3)
						{
							center = new Command(mResources.SHORCUT, 11081, skillTemplate);
						}
						else
						{
							center = null;
						}
					}
				}
			}
			if (indexTitle != 1)
			{
				break;
			}
			left = null;
			if (indexSelect < 0)
			{
				break;
			}
			SkillTemplate skillTemplate2 = Char.getMyChar().nClass.skillTemplates[indexSelect];
			Skill skill2 = Char.getMyChar().getSkill(skillTemplate2);
			if (skill2 != null)
			{
				if (skill2.point < skillTemplate2.maxPoint)
				{
					left = new Command(mResources.UPPOINT, 505);
				}
				center = null;
			}
			break;
		}
		}
		if (indexMenu == 6)
		{
			right = cmdCloseAll;
		}
		else if (currentCharViewInfo.charID == Char.getMyChar().charID)
		{
			right = new Command(mResources.BACK, 11086);
		}
		else
		{
			right = cmdCloseAll;
		}
	}

	public void doOpenUI(int typeUI)
	{
		bool preserveBoxFocus = (typeUI == 4 && isPaintBox);
		int savedBoxSelect = indexSelect;
		if (typeUI != 4)
		{
			svTitle = string.Empty;
			svAction = string.Empty;
		}
		resetButton();
		if (preserveBoxFocus && savedBoxSelect >= 0)
		{
			indexSelect = savedBoxSelect;
		}
		indexTitle = 0;
		right = cmdCloseAll;
		switch (typeUI)
		{
		case 52:
			isPaintStore = true;
			indexMenu = 52;
			if (arrItemFashion == null)
			{
				Service.gI().requestItem(32);
			}
			break;
		case 40:
			isPaintAuto = true;
			indexTitle = 1;
			_autoTabIndex = 0;
			indexRow = 0;
			scrMain.clear();
			right = null;
			updateCommandForUI();
			setPopupSize(FRAME_XL_W, FRAME_XL_H);
			break;
		case 38:
			arrItemSprin = null;
			isPaintLuckySpin = true;
			indexTitle = 1;
			updateCommandForUI();
			break;
		case 14:
			isPaintStore = true;
			indexMenu = 0;
			if (arrItemStore == null)
			{
				Service.gI().requestItem(14);
			}
			break;
		case 35:
			isPaintEliteShop = true;
			indexMenu = 0;
			if (arrItemElites == null)
			{
				Service.gI().requestItem(35);
			}
			break;
		case 15:
			isPaintStore = true;
			indexMenu = 1;
			if (arrItemBook == null)
			{
				Service.gI().requestItem(15);
			}
			break;
		case 32:
			isPaintStore = true;
			indexMenu = 2;
			if (arrItemFashion == null)
			{
				Service.gI().requestItem(32);
			}
			break;
		case 34:
			isPaintStore = true;
			indexMenu = 3;
			if (arrItemClanShop == null)
			{
				Service.gI().requestItem(34);
			}
			break;
		case 2:
			indexMenu = 0;
			isPaintWeapon = true;
			if (arrItemWeapon == null)
			{
				Service.gI().requestItem(2);
			}
			break;
		case 20:
			indexMenu = 0;
			isPaintNonNam = true;
			if (arrItemNonNam == null)
			{
				Service.gI().requestItem(20);
			}
			break;
		case 21:
			indexMenu = 0;
			isPaintNonNu = true;
			if (arrItemNonNu == null)
			{
				Service.gI().requestItem(21);
			}
			break;
		case 22:
			indexMenu = 0;
			isPaintAoNam = true;
			if (arrItemAoNam == null)
			{
				Service.gI().requestItem(22);
			}
			break;
		case 23:
			indexMenu = 0;
			isPaintAoNu = true;
			if (arrItemAoNu == null)
			{
				Service.gI().requestItem(23);
			}
			break;
		case 24:
			indexMenu = 0;
			isPaintGangTayNam = true;
			if (arrItemGangTayNam == null)
			{
				Service.gI().requestItem(24);
			}
			break;
		case 25:
			indexMenu = 0;
			isPaintGangTayNu = true;
			if (arrItemGangTayNu == null)
			{
				Service.gI().requestItem(25);
			}
			break;
		case 26:
			indexMenu = 0;
			isPaintQuanNam = true;
			if (arrItemQuanNam == null)
			{
				Service.gI().requestItem(26);
			}
			break;
		case 27:
			indexMenu = 0;
			isPaintQuanNu = true;
			if (arrItemQuanNu == null)
			{
				Service.gI().requestItem(27);
			}
			break;
		case 28:
			indexMenu = 0;
			isPaintGiayNam = true;
			if (arrItemGiayNam == null)
			{
				Service.gI().requestItem(28);
			}
			break;
		case 29:
			indexMenu = 0;
			isPaintGiayNu = true;
			if (arrItemGiayNu == null)
			{
				Service.gI().requestItem(29);
			}
			break;
		case 16:
			indexMenu = 0;
			isPaintLien = true;
			if (arrItemLien == null)
			{
				Service.gI().requestItem(16);
			}
			break;
		case 17:
			indexMenu = 0;
			isPaintNhan = true;
			if (arrItemNhan == null)
			{
				Service.gI().requestItem(17);
			}
			break;
		case 18:
			indexMenu = 0;
			isPaintNgocBoi = true;
			if (arrItemNgocBoi == null)
			{
				Service.gI().requestItem(18);
			}
			break;
		case 19:
			indexMenu = 0;
			isPaintPhu = true;
			if (arrItemPhu == null)
			{
				Service.gI().requestItem(19);
			}
			break;
		case 6:
			indexMenu = 0;
			isPaintStack = true;
			if (arrItemStack == null)
			{
				Service.gI().requestItem(6);
			}
			break;
		case 7:
			indexMenu = 0;
			isPaintStackLock = true;
			if (arrItemStackLock == null)
			{
				Service.gI().requestItem(7);
			}
			break;
		case 8:
			indexMenu = 0;
			isPaintGrocery = true;
			if (arrItemGrocery == null)
			{
				Service.gI().requestItem(8);
			}
			break;
		case 9:
			indexMenu = 0;
			isPaintGroceryLock = true;
			if (arrItemGroceryLock == null)
			{
				Service.gI().requestItem(9);
			}
			break;
		case 4:
			indexMenu = 0;
			isPaintBox = true;
			if (Char.getMyChar().arrItemBox == null)
			{
				Service.gI().requestItem(4);
			}
			break;
		case 10:
			indexMenu = 0;
			isPaintUpGrade = true;
			arrItemUpGrade = new Item[18];
			break;
		case 36:
			indexMenu = 0;
			openItemSaleUI();
			break;
		case 37:
			isPaintAuctionBuy = true;
			updateCommandForUI();
			break;
		case 33:
			indexMenu = 0;
			isPaintConvert = true;
			arrItemConvert = new Item[3];
			break;
		case 31:
			indexMenu = 0;
			isPaintUpGrade = true;
			isPaintUpGradeGold = true;
			arrItemUpGrade = new Item[18];
			break;
		case 11:
			indexMenu = 0;
			isPaintUpPearl = true;
			isTypeXu = true;
			arrItemUpPeal = new Item[24];
			break;
		case 12:
			indexMenu = 0;
			isPaintUpPearl = true;
			isTypeXu = false;
			arrItemUpPeal = new Item[24];
			break;
		case 13:
			indexMenu = 0;
			setPopupSize(FRAME_L_W, FRAME_L_H);
			isPaintSplit = true;
			arrItemSplit = new Item[24];
			break;
		case 43:
			indexMenu = 0;
			isPaintLuyenThach = true;
			arrItemUpPeal = new Item[24];
			break;
		case 44:
			indexMenu = 0;
			isPaintTinhluyen = true;
			arrItemSplit = new Item[24];
			break;
		case 45:
			indexMenu = 0;
			isPaintDichChuyen = true;
			arrItemSplit = new Item[24];
			break;
		case 46:
			indexMenu = 0;
			isPaintLuyenNgoc = true;
			arrItemSplit = new Item[24];
			break;
		case 47:
			indexMenu = 0;
			isPaintKhamNgoc = true;
			arrItemUpGrade = new Item[18];
			break;
		case 48:
			indexMenu = 0;
			isPaintGiaoDo = true;
			arrItemSplit = new Item[18];
			break;
		case 49:
			indexMenu = 0;
			openGotNgocUI();
			break;
		case 50:
			indexMenu = 0;
			openThaoNgocUI();
			break;
		}
		if (!isPaintAuto)
		{
			setPopupSize(FRAME_L_W, FRAME_L_H);
		}
	}

	private void openItemSaleUI()
	{
		isPaintAuctionSale = true;
		itemSell = null;
		tfText = new TField();
		tfText.setMaxTextLenght(15);
		tfText.setIputType(TField.INPUT_TYPE_NUMERIC);
		tfText.width = 100;
		int num = ((!Main.isPC) ? (130 - indexSize) : 130);
		tfText.height = mScreen.ITEM_HEIGHT + 2;
	}

	public static Char findCharInMap(int charId)
	{
		for (int i = 0; i < vCharInMap.size(); i++)
		{
			Char obj = (Char)vCharInMap.elementAt(i);
			if (obj.charID == charId)
			{
				return obj;
			}
		}
		return null;
	}

	public static Char findCharInMap(string name)
	{
		if (name == null)
		{
			return null;
		}
		for (int i = 0; i < vCharInMap.size(); i++)
		{
			Char obj = (Char)vCharInMap.elementAt(i);
			if (obj != null && obj.cName != null && obj.cName.Equals(name))
			{
				return obj;
			}
		}
		return null;
	}


	public static BuNhin findBuNhinInMap(int index)
	{
		if (vBuNhin.size() > 0)
		{
			return (BuNhin)vBuNhin.elementAt(index);
		}
		return null;
	}
}
