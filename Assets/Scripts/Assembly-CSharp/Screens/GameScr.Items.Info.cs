using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public bool updateFeaturePanelItemInfoKey()
	{
		if (!featurePanelInfoItem || !isPaintItemInfo)
		{
			return false;
		}
		ScrollResult scrollResult = scrInfo.updateKey();
		if (scrollResult.isDowning || scrollResult.isFinish)
		{
			if (indexRow != scrollResult.selected)
			{
				indexRow = scrollResult.selected;
			}
			return true;
		}
		return false;
	}

	public void paintItemInfo(mGraphics g)
	{
		g.setClip(0, -200, GameCanvas.w, 200 + GameCanvas.h);
		if (isPaintInfoHelpNotIphone)
		{
			return;
		}
		if (GameCanvas.isTouchControlLargeScreen && !isSmallUI() && (isOpenUI() || isPaintPopup() || isPaintUI()))
		{
			setInfoFrameForLargeScreen();
			paintInforFrame(g);
			resetTranslate(g);
			paintMultiLine(g, mFont.tahoma_7_white, mResources.CHOOSE_ITEM, inforX + inforW / 2, inforY + inforH / 2 - 20, 2);
		}
		else if (isPortraitDockedInfo())
		{
			setInfoFrameForPortrait();
			if (!isPaintItemInfo || itemFocus == null || itemFocus.template == null)
			{
				paintInforFrame(g);
				resetTranslate(g);
				mFont.tahoma_7_grey.drawStringVCenter(g, mResources.CHOOSE_ITEM, inforX + inforW / 2, inforY, inforH, mFont.CENTER);
			}
		}
		if (!isPaintItemInfo || itemFocus == null || itemFocus.template == null)
		{
			return;
		}
		Item item = itemFocus;
		if (isViewNext && !isPaintClan && !itemFocus.isUpMax() && indexMenu == 0)
		{
			item = itemFocus.viewNext(itemFocus.upgrade + 1);
		}
		if (isPaintConvert && indexMenu == 0 && indexTitle == 1 && item.isTypeBody() && item.upgrade == 0 && arrItemConvert[0] != null && arrItemConvert[0].template.type == arrItemConvert[1].template.type && arrItemConvert[1].template.level >= arrItemConvert[0].template.level)
		{
			item = itemFocus.viewNext(arrItemConvert[0].upgrade);
		}
		bool isChatItemInfo = isPaintTinNhan && !isMailItemInfo;
		bool portraitDocked = isPortraitDockedInfo();
		resetTranslate(g);
		int num;
		if (!hasLiveItemInfoPane() && item.expires != 0 && item.options != null && item.options.size() > 0)
		{
			for (int i = 0; i < item.options.size(); i++)
			{
				ItemOption itemOption = (ItemOption)item.options.elementAt(i);
				num = itemOption.getOptionString().Length * 5;
				if (num > inforW)
				{
					inforW = num;
				}
			}
		}
		num = mFont.tahoma_7b_white.getWidth(item.template.name + ((item.upgrade <= 0) ? string.Empty : (" +" + item.upgrade))) + 20;
		if (num > inforW && !hasLiveItemInfoPane())
		{
			inforW = num;
		}
		if (GameCanvas.isPortraitUI() && !portraitDocked && !isChatItemInfo && !(isPaintClan && indexMenu == 0))
		{
			int visW = GameCanvas.getVisibleWidth();
			int maxH = System.Math.Max(110, GameCanvas.getCmdBarY() - 16);
			inforW = System.Math.Min(visW - 12, System.Math.Max(inforW, 210));
			inforH = System.Math.Min(maxH, System.Math.Max(inforH, 165));
		}
		if (inforW > GameCanvas.w - 4)
		{
			inforW = GameCanvas.w - 4;
		}
		if (inforH > GameCanvas.h - 4)
		{
			inforH = GameCanvas.h - 4;
		}
		if (isPaintClan && indexMenu == 0)
		{
			inforW = 160;
			inforH = 110;
			if (inforW > GameCanvas.w - 4)
			{
				inforW = GameCanvas.w - 4;
			}
			if (inforH > GameCanvas.h - 4)
			{
				inforH = GameCanvas.h - 4;
			}
		}
		if (isChatItemInfo)
		{
			inforW = 220;
			inforH = 185;
		}
		// Default: center tooltip cleanly above command bar.
		inforX = gW / 2 - inforW / 2;
		inforY = GameCanvas.isPortraitUI()
			? System.Math.Max(6, (GameCanvas.getCmdBarY() - inforH) / 2)
			: (gH / 2 - inforH / 2);

		if (isDauGia)
		{
			int ix2 = dauGiaItemRectX;
			int iy2 = dauGiaItemRectY;
			int iw2 = dauGiaItemRectW;
			int ih2 = dauGiaItemRectH;
			if (iw2 <= 0) iw2 = indexSize;
			if (ih2 <= 0) ih2 = indexSize;
			if (ix2 > 0 || iy2 > 0)
			{
				int itemRight2 = ix2 + iw2;
				int itemBottom2 = iy2 + ih2;
				int itemTop2 = iy2;
				int tx2 = itemRight2;
				int ty2 = itemBottom2;
				if (ty2 + inforH > GameCanvas.h - 2)
				{
					tx2 = itemRight2;
					ty2 = itemTop2 - inforH;
				}
				if (tx2 + inforW > GameCanvas.w - 2)
				{
					tx2 = ix2 - inforW;
				}
				if (tx2 < 2) tx2 = 2;
				if (ty2 < 2) ty2 = 2;
				if (ty2 + inforH > GameCanvas.h - 2) ty2 = GameCanvas.h - inforH - 2;
				inforX = tx2;
				inforY = ty2;
			}
		}
		else if (isPaintPhucLoi || isPaintHoatDong)
		{
			int ix3 = phucLoiItemRectX;
			int iy3 = phucLoiItemRectY;
			int iw3 = phucLoiItemRectW;
			int ih3 = phucLoiItemRectH;
			if (iw3 <= 0) iw3 = indexSize;
			if (ih3 <= 0) ih3 = indexSize;
			if (ix3 > 0 || iy3 > 0)
			{
				int itemRight3 = ix3 + iw3;
				int itemBottom3 = iy3 + ih3;
				int itemTop3 = iy3;
				int tx3 = itemRight3;
				int ty3 = itemBottom3;
				if (ty3 + inforH > GameCanvas.h - 2)
				{
					tx3 = itemRight3;
					ty3 = itemTop3 - inforH;
				}
				if (tx3 + inforW > GameCanvas.w - 2)
				{
					tx3 = ix3 - inforW;
				}
				if (tx3 < 2) tx3 = 2;
				if (ty3 < 2) ty3 = 2;
				if (ty3 + inforH > GameCanvas.h - 2) ty3 = GameCanvas.h - inforH - 2;
				inforX = tx3;
				inforY = ty3;
			}
		}
		else if (isMailItemInfo)
		{
			int ix = mailItemRectX;
			int iy = mailItemRectY;
			int iw = mailItemRectW;
			int ih = mailItemRectH;
			if (iw <= 0) iw = indexSize;
			if (ih <= 0) ih = indexSize;
			if (ix > 0 || iy > 0)
			{
				int tx = ix + iw;
				int ty = iy - inforH;

				if (tx + inforW > GameCanvas.w - 2) tx = GameCanvas.w - 2 - inforW;
				if (ty < 2) ty = 2;
				if (tx < 2) tx = 2;
				if (ty + inforH > GameCanvas.h - 2) ty = GameCanvas.h - 2 - inforH;
				inforX = tx;
				inforY = ty;
			}
		}
		else if (isChatItemInfo)
		{
			inforX = gW / 2 - inforW / 2;
			inforY = gH / 2 - inforH / 2;
		}
		else if (portraitDocked)
		{
			setInfoFrameForPortrait();
		}
		else
		{
			setInfoFrameForLargeScreen();
		}

		if (inforX < 2)
		{
			inforX = 2;
		}
		if (inforY < 2)
		{
			inforY = 2;
		}
		if (featurePanelInfoItem)
		{
			inforX = featureInfoX;
			inforY = featureInfoY;
			inforW = featureInfoW;
			inforH = featureInfoH;
		}
		paintInforFrame(g);
		if (isPaintClan && indexMenu == 0 && item.template.id == 0)
		{
			int num2 = indexSelect;
			if (num2 < 0)
			{
				num2 = 0;
			}
			if (num2 >= mResources.CLAN_ITEM.Length)
			{
				num2 = mResources.CLAN_ITEM.Length - 1;
			}
			bool flag4 = Char.clan != null && num2 <= Char.clan.itemLevel - 1;
			string[] array = flag4 ? mResources.CLAN_ITEM2[num2] : mResources.CLAN_ITEM[num2];
			mFont mFont3 = flag4 ? mFont.tahoma_7_yellow : mFont.tahoma_7_white;
			yPaint = inforY - 9;
			indexRowMax = array.Length;
			scrInfo.setClip(g, inforX, inforY + 2, inforW, inforH - 2);
			for (int j = 0; j < array.Length; j++)
			{
				mFont3.drawString(g, array[j], inforX + 8, yPaint += 12, mFont.LEFT);
			}
			scrInfo.setStyle(indexRowMax, 12, inforX, inforY + 2, inforW, inforH - 4, true, 1);
			return;
		}
		scrInfo.setClip(g, inforX, inforY + 2, inforW, inforH - 2);

		indexRowMax = 3;
		yPaint = inforY + 3;
		mFont mFont2 = mFont.tahoma_7b_white;
		if (item.isTypeMounts())
		{
			if (item.sys >= 1 && item.sys < 4)
			{
				mFont2 = mFont.tahoma_7b_blue;
			}
			else if (item.sys >= 4 && item.sys < 8)
			{
				mFont2 = mFont.tahoma_7b_green;
			}
			else if (item.sys >= 8 && item.sys < 12)
			{
				mFont2 = mFont.tahoma_7b_yellow;
			}
			else if (item.sys >= 12 && item.sys < 15)
			{
				mFont2 = mFont.tahoma_7b_purple;
			}
			else if (item.sys >= 15)
			{
				mFont2 = mFont.tahoma_7b_red;
			}
		}
		if (item.upgrade >= 1 && item.upgrade < 4)
		{
			mFont2 = mFont.tahoma_7b_blue;
		}
		else if (item.upgrade >= 4 && item.upgrade < 8)
		{
			mFont2 = mFont.tahoma_7b_green;
		}
		else if (item.upgrade >= 8 && item.upgrade < 12)
		{
			mFont2 = mFont.tahoma_7b_yellow;
		}
		else if (item.upgrade >= 12 && item.upgrade < 15)
		{
			mFont2 = mFont.tahoma_7b_purple;
		}
		else if (item.upgrade >= 15)
		{
			mFont2 = mFont.tahoma_7b_red;
		}
		if (item.img != null)
		{
			g.drawRegion(item.img, 0, 0, mGraphics.getImageWidth(item.img), mGraphics.getImageHeight(item.img), 0, inforX + inforW / 2, yPaint + inforH - 10, mGraphics.BOTTOM | mGraphics.HCENTER);
		}
		isChop = (GameCanvas.gameTick / 5 % 2 == 0);
		string nameToPaint = (item.isTypeMounts()) ? (item.template.name + " + " + (item.sys + 1)) : (item.template.name + ((item.upgrade <= 0) ? string.Empty : (" +" + item.upgrade)));
		mFont fontToPaint = mFont2;
		if (item.upgrade >= 15 && !isChop && !item.isTypeMounts())
		{
			fontToPaint = mFont.tahoma_7b_white;
		}
		paintMultiLine(g, fontToPaint, nameToPaint, inforX + 8, yPaint, mFont.LEFT);
		if (item.isTypeBody())
		{
			yPaint += 12;
			indexRowMax++;
			int num2 = item.upgrade / 2 + 1;
			if (item.upgrade == 0)
			{
				for (int k = 0; k < num2; k++)
				{
					SmallImage.drawSmallImage(g, 633, inforX + 12 + k * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
			}
			else if (item.upgrade >= 1 && item.upgrade < 4)
			{
				for (int l = 0; l < num2; l++)
				{
					SmallImage.drawSmallImage(g, 625, inforX + 12 + l * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
				if (item.upgrade == 3)
				{
					SmallImage.drawSmallImage(g, 635, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
			}
			else if (item.upgrade >= 4 && item.upgrade < 8)
			{
				for (int m = 0; m < num2; m++)
				{
					SmallImage.drawSmallImage(g, 626, inforX + 12 + m * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
				if (item.upgrade % 2 != 0)
				{
					SmallImage.drawSmallImage(g, 636, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
				}
			}
			else if (item.upgrade >= 8 && item.upgrade < 12)
			{
				for (int n = 0; n < num2; n++)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 627, inforX + 12 + n * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 628, inforX + 12 + n * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
				if (item.upgrade % 2 != 0)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 637, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 638, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
			}
			else if (item.upgrade >= 12 && item.upgrade < 15)
			{
				for (int num3 = 0; num3 < num2; num3++)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 629, inforX + 12 + num3 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 630, inforX + 12 + num3 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
				if (item.upgrade % 2 != 0)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 639, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 640, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
			}
			else
			{
				for (int num4 = 0; num4 < num2; num4++)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 631, inforX + 12 + num4 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 632, inforX + 12 + num4 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
				if (item.upgrade % 2 != 0)
				{
					if (isChop)
					{
						SmallImage.drawSmallImage(g, 641, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
					else
					{
						SmallImage.drawSmallImage(g, 642, inforX + 12 + num2 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
					}
				}
			}
		}
		else if (item.isTypeMounts())
		{
			yPaint += 12;
			int num5 = item.sys + 1;
			for (int num6 = 0; num6 < num5; num6++)
			{
				SmallImage.drawSmallImage(g, 633, inforX + 12 + num6 * 10, yPaint + 5, 0, StaticObj.VCENTER_HCENTER);
			}
		}
		mFont.tahoma_7_white.drawString(g, item.getLockString(), inforX + 8, yPaint += 12, mFont.LEFT);
		if (item.isTypeBody())
		{
			string upgradeString = item.getUpgradeString();
			if (upgradeString != null)
			{
				paintMultiLine(g, mFont.tahoma_7_white, upgradeString, inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
		}
		if (item.template.gender == 0 || item.template.gender == 1)
		{
			if (item.template.gender == Char.getMyChar().cgender)
			{
				mFont.tahoma_7_white.drawString(g, mResources.GENDER[item.template.gender], inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.GENDER[item.template.gender], inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
		}
		if (Char.getMyChar().clevel != -1)
		{
			if (Char.getMyChar().clevel >= item.template.level)
			{
				paintMultiLine(g, mFont.tahoma_7_white, mResources.LEVELNEED + " " + item.template.level, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				paintMultiLine(g, mFont.tahoma_7_red, mResources.LEVELNEED + " " + item.template.level, inforX + 8, yPaint += 12, mFont.LEFT);
			}
		}
		if ((item.template.id >= 40 && item.template.id <= 48) || item.template.id == 311 || item.template.id == 375 || item.template.id == 397 || item.template.id == 552 || item.template.id == 558)
		{
			int num7 = 1;
			if (Char.getMyChar().nClass.classId == num7)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num7].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num7].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 49 && item.template.id <= 57) || item.template.id == 312 || item.template.id == 376 || item.template.id == 398 || item.template.id == 553 || item.template.id == 559)
		{
			int num8 = 2;
			if (Char.getMyChar().nClass.classId == num8)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num8].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num8].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 58 && item.template.id <= 66) || item.template.id == 313 || item.template.id == 377 || item.template.id == 399 || item.template.id == 554 || item.template.id == 560)
		{
			int num9 = 3;
			if (Char.getMyChar().nClass.classId == num9)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num9].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num9].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 67 && item.template.id <= 75) || item.template.id == 314 || item.template.id == 378 || item.template.id == 400 || item.template.id == 555 || item.template.id == 561)
		{
			int num10 = 4;
			if (Char.getMyChar().nClass.classId == num10)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num10].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num10].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 76 && item.template.id <= 84) || item.template.id == 315 || item.template.id == 379 || item.template.id == 401 || item.template.id == 556 || item.template.id == 562)
		{
			int num11 = 5;
			if (Char.getMyChar().nClass.classId == num11)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num11].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num11].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		else if ((item.template.id >= 85 && item.template.id <= 93) || item.template.id == 316 || item.template.id == 380 || item.template.id == 402 || item.template.id == 557 || item.template.id == 563)
		{
			int num12 = 6;
			if (Char.getMyChar().nClass.classId == num12)
			{
				mFont.tahoma_7_white.drawString(g, mResources.CLASSNEED + " " + nClasss[num12].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_red.drawString(g, mResources.CLASSNEED + " " + nClasss[num12].name, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		if (!item.isTypeMounts())
		{
			if (item.template.id == 420)
			{
				if (Char.getMyChar().nClass.classId == 1 || Char.getMyChar().nClass.classId == 2)
				{
					mFont.tahoma_7_white.drawString(g, mResources.SYSITEM[1], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_red.drawString(g, mResources.SYSITEM[1], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
			else if (item.template.id == 421)
			{
				if (Char.getMyChar().nClass.classId == 3 || Char.getMyChar().nClass.classId == 4)
				{
					mFont.tahoma_7_white.drawString(g, mResources.SYSITEM[2], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_red.drawString(g, mResources.SYSITEM[2], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
			else if (item.template.id == 422)
			{
				if (Char.getMyChar().nClass.classId == 5 || Char.getMyChar().nClass.classId == 6)
				{
					mFont.tahoma_7_white.drawString(g, mResources.SYSITEM[3], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_red.drawString(g, mResources.SYSITEM[3], inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
		}
		if (item.quantity > 1)
		{
			string qtyText = "Số lượng: " + NinjaUtil.numberToString(string.Empty + item.quantity);
			num = mFont.tahoma_7_yellow.getWidth(qtyText) + 12;
			if (num > inforW && !hasLiveItemInfoPane())
			{
				inforW = num;
			}
			mFont.tahoma_7_yellow.drawString(g, qtyText, inforX + 8, yPaint += 12, mFont.LEFT);
			indexRowMax++;
		}
		if (item.expires > 0)
		{
			if (item.isTypeUIShop() || item.isTypeUIShopLock() || item.isTypeUIStore() || item.isTypeUIBook() || item.isTypeUIFashion() || item.isTypeUIClanShop() || item.isTypeUIClan() || isDauGia || isPaintPhucLoi || isPaintHoatDong)
			{
				num = mFont.tahoma_7.getWidth(mResources.EXPIRES + ": " + item.getExpiresShopString()) + 10;
				if (num > inforW && !hasLiveItemInfoPane())
				{
					inforW = num;
				}
				paintMultiLine(g, mFont.tahoma_7_yellow, mResources.EXPIRES + ": " + item.getExpiresShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
			}
			else
			{
				num = mFont.tahoma_7.getWidth(mResources.EXPIRES + ": " + item.getExpiresString()) + 10;
				if (num > inforW && !hasLiveItemInfoPane())
				{
					inforW = num;
				}
				paintMultiLine(g, mFont.tahoma_7_yellow, mResources.EXPIRES + ": " + item.getExpiresString(), inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		if (!item.template.description.Equals(string.Empty))
		{
			paintMultiLine(g, mFont.tahoma_7_white, item.template.description, inforX + 8, yPaint += 12, mFont.LEFT);
			indexRowMax++;
		}
		if (item.isTypeUIMe() || item.typeUI == 37 )
		{
			mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COIN_LOCK_SALE, NinjaUtil.numberToString(string.Empty + item.saleCoinLock)), inforX + 8, yPaint += 12, mFont.LEFT);
			indexRowMax++;
		}
		else if (item.isTypeUIShop() || item.isTypeUIShopLock() || item.isTypeUIStore() || item.isTypeUIBook() || item.isTypeUIFashion() || item.isTypeUIClanShop())
		{
			if (item.buyCoin > 0)
			{
				if (item.isTypeUIClanShop())
				{
					num = mFont.tahoma_7.getWidth(mResources.replace(mResources.COIN_BUY_CLAN, NinjaUtil.numberToString(string.Empty + item.buyCoin))) + 10;
					if (num > inforW && !hasLiveItemInfoPane())
					{
						inforW = num;
					}
					mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COIN_BUY_CLAN, NinjaUtil.numberToString(string.Empty + item.buyCoin)), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COIN_BUY, NinjaUtil.numberToString(string.Empty + item.buyCoin)), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
			else if (item.buyCoinLock > 0)
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.COIN_LOCK_BUY, NinjaUtil.numberToString(string.Empty + item.buyCoinLock)), inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
			else if (item.buyGold > 0)
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.replace(mResources.GOLD_BUY, NinjaUtil.numberToString(string.Empty + item.buyGold)), inforX + 8, yPaint += 12, mFont.LEFT);
				indexRowMax++;
			}
		}
		if (item.isTypeBody() && item.sys != 0)
		{
			mFont.tahoma_7_blue1.drawString(g, mResources.SYSITEM[item.sys], inforX + 8, yPaint += 12, mFont.LEFT);
			indexRowMax++;
		}
		if (item.expires != 0 && item.options != null && item.options.size() > 0)
		{
			bool flag = false;
			bool flag2 = false;
			for (int num13 = 0; num13 < item.options.size(); num13++)
			{
				ItemOption itemOption2 = (ItemOption)item.options.elementAt(num13);
				if (!flag && itemOption2.optionTemplate.type == 2)
				{
					flag = true;
					string text = mResources.LINE[0] + ": ";
					if (item.template.type == 1)
					{
						string text2 = text;
						text = text2 + mResources.BODY[item.template.type] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 0)
					{
						string text2 = text;
						text = text2 + mResources.BODY[6] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[5] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 6)
					{
						string text2 = text;
						text = text2 + mResources.BODY[0] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[5] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 5)
					{
						string text2 = text;
						text = text2 + mResources.BODY[0] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[6] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 2)
					{
						string text2 = text;
						text = text2 + mResources.BODY[8] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[7] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 8)
					{
						string text2 = text;
						text = text2 + mResources.BODY[2] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[7] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 7)
					{
						string text2 = text;
						text = text2 + mResources.BODY[2] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[8] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 4)
					{
						string text2 = text;
						text = text2 + mResources.BODY[3] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[9] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 3)
					{
						string text2 = text;
						text = text2 + mResources.BODY[4] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[9] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					else if (item.template.type == 9)
					{
						string text2 = text;
						text = text2 + mResources.BODY[4] + "(" + mResources.KICKSYS[itemFocus.sys] + "), " + mResources.BODY[3] + "(" + mResources.KICKSYS[itemFocus.sys] + ")";
					}
					num = mFont.tahoma_7_white.getWidth(text) + 15;
					if (num > inforW && !hasLiveItemInfoPane())
					{
						inforW = num;
					}
					paintMultiLine(g, mFont.tahoma_7_white, text, inforX + 8, yPaint += 12, mFont.LEFT);
					indexRowMax++;
				}
				if (!flag2 && itemOption2.optionTemplate.type > 2 && itemOption2.optionTemplate.type < 8)
				{
					flag2 = true;
					mFont.tahoma_7_white.drawString(g, mResources.LINE[1], inforX + 8, yPaint += 12, mFont.LEFT);
					indexRowMax++;
				}
				if (itemOption2.optionTemplate.id == 65)
				{
					paintMultiLine(g, mFont.tahoma_7_blue, (item.template.id != 485) ? itemOption2.getOptionString() : NinjaUtil.replace(itemOption2.getOptionString(), mResources.EXP, mResources.MACHINE), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.id == 66)
				{
					paintMultiLine(g, mFont.tahoma_7_blue1, (item.template.id != 485) ? itemOption2.getOptionString() : NinjaUtil.replace(itemOption2.getOptionString(), mResources.VITALITY, mResources.POWER), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.type == 0)
				{
					paintMultiLine(g, mFont.tahoma_7_blue1, (!item.isTypeUIShopView()) ? itemOption2.getOptionString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.type == 1)
				{
					paintMultiLine(g, mFont.tahoma_7_green, (!item.isTypeUIShopView()) ? itemOption2.getOptionString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.type == 8)
				{
					if (itemOption2.optionTemplate.id == 85)
					{
						paintMultiLine(g, mFont.tahoma_7_yellow, (!item.isTypeUIShopView()) ? itemOption2.getOptionShopString1() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
					}
					else
					{
						paintMultiLine(g, mFont.tahoma_7b_blue, (!item.isTypeUIShopView()) ? itemOption2.getOptionShopString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
					}
				}
				else if ((itemOption2.optionTemplate.type == 2 && item.typeUI == 5 && itemOption2.active == 1) || (itemOption2.optionTemplate.type == 3 && item.upgrade >= 4) || (itemOption2.optionTemplate.type == 4 && item.upgrade >= 8) || (itemOption2.optionTemplate.type == 5 && item.upgrade >= 12) || (itemOption2.optionTemplate.type == 6 && item.upgrade >= 14) || (itemOption2.optionTemplate.type == 7 && item.upgrade >= 16))
				{
					paintMultiLine(g, mFont.tahoma_7_green, (!item.isTypeUIShopView()) ? itemOption2.getOptionString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else if (itemOption2.optionTemplate.id >= 106 && itemOption2.optionTemplate.id <= 112)
				{
					paintMultiLine(g, mFont.tahoma_7_blue, itemOption2.optionTemplate.name + " [" + itemOption2.param + "]", inforX + 8, yPaint += 12, mFont.LEFT);
				}
				else
				{
					paintMultiLine(g, mFont.tahoma_7_grey, (!item.isTypeUIShopView()) ? itemOption2.getOptionString() : itemOption2.getOptionShopString(), inforX + 8, yPaint += 12, mFont.LEFT);
				}
				indexRowMax++;
			}
		}
		if (isPaintLuckySpin)
		{
			if (item.template.id == 12)
			{
				mFont.tahoma_7_red.drawString(g, NinjaUtil.numberToString(yenValue[indexSelect]) + " " + mResources.YEN, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			if (item.template.type >= 0 && item.template.type <= 9)
			{
				mFont.tahoma_7_yellow.drawString(g, mResources.MAX_OPTIONS, inforX + 8, yPaint += 12, mFont.LEFT);
			}
			indexRowMax++;
		}
		if (indexRow >= 0 && (!GameCanvas.isTouch || (GameCanvas.isTouch && GameCanvas.w < 320)))
		{
			SmallImage.drawSmallImage(g, 942, inforX + 1, inforY + 5 + indexRow * 12, 0, StaticObj.TOP_LEFT);
		}
		scrInfo.setStyle(indexRowMax, 12, inforX, inforY + 2, inforW, inforH - 4, true, 1);
	}

	private void paintInforFrame(mGraphics g)
	{
		int num = 0;
		if ((indexMenu == 4 && !isPaintAuctionBuy) || indexMenu == 5 || indexMenu == 6)
		{
			num = 0;
		}
		if (isPaintSplit && indexMenu == 0)
		{
			num = -2;
		}
		resetTranslate(g);
		Paint.paintSubFrame(g, inforX - 1, inforY - 1, inforW + 2, inforH + 2 - num, 6);
	}

	private void actdoUpPoint()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.UPPOINT, 110841));
		myVector.addElement(new Command(mResources.UPPOINTS, 110842));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actTrangBiSelect()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.MOVETOBAG, 110821));
		if (!GameCanvas.isTouch)
		{
			if (indextabTrangbi == 0)
			{
				myVector.addElement(new Command(mResources.tbi2, 2003));
			}
			else if (indextabTrangbi == 16)
			{
				myVector.addElement(new Command(mResources.tbi3, 2003));
			}
			else
			{
				myVector.addElement(new Command(mResources.tbi1, 2003));
			}
		}
		GameCanvas.menu.startAt(myVector, 3);
	}

	private SkillTemplate resolveSelectedSkillTemplate(object p)
	{
		if (p is SkillTemplate tpl)
		{
			return tpl;
		}
		Char myChar = Char.getMyChar();
		if (myChar != null && myChar.nClass != null && myChar.nClass.skillTemplates != null
			&& indexSelect >= 0 && indexSelect < myChar.nClass.skillTemplates.Length)
		{
			return myChar.nClass.skillTemplates[indexSelect];
		}
		return null;
	}

	private void actdoGan(SkillTemplate skillTemplate = null)
	{
		SkillTemplate tpl = skillTemplate ?? resolveSelectedSkillTemplate(null);
		if (tpl == null)
		{
			return;
		}
		Skill sk = Char.getMyChar().getSkill(tpl);
		if (sk == null)
		{
			InfoMe.addInfo("Kỹ năng chưa được học.", 20, mFont.tahoma_7_yellow);
			return;
		}
		if (sk.template != null && sk.template.maxPoint > 0 && sk.point <= 0)
		{
			InfoMe.addInfo("Cần cộng ít nhất 1 điểm kỹ năng trước khi gán.", 20, mFont.tahoma_7_yellow);
			return;
		}
		if (Main.isPC)
		{
			doSetOnScreenSkill(tpl);
			return;
		}
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.ASSIGN_KEY[0], 110811, tpl));
		myVector.addElement(new Command(mResources.ASSIGN_KEY[1], 110812, tpl));
		GameCanvas.menu.startAt(myVector, 0);
	}
}
