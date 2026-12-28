using Functions;
using Functions.Auto;
using System;
using UnityEngine;

public partial class Controller
{

	public void onMessage(Message msg)
	{
		GameCanvas.debugSession.removeAllElements();
		GameCanvas.debug("SA1", 2);
		Friend friend = null;
		Char obj = null;
		Char obj2 = null;
		int num = 0;
		Mob mob = null;
		try
		{
		switch (msg.command)
			{
		case Cmd.OPEN_FEATURE_UI:
			FeaturePanel.read(msg);
			break;
		case Cmd.DAU_GIA: //DauGia.cs
			{
				int subDG = msg.reader().readUnsignedByte();
				switch (subDG)
				{
					case 2: DauGiaScr.onAuctionList(msg);     break; // S→C danh sách tab
					case 4: DauGiaScr.onBidResult(msg);       break; // S→C kết quả bid
					case 6: DauGiaScr.onBuyoutResult(msg);    break; // S→C kết quả buyout
					case 7: DauGiaScr.onAuctionUpdate(msg);   break; // S→C broadcast giá mới
					case 8: DauGiaScr.onAuctionFinished(msg); break; // S→C phiên kết thúc
				}
				break;
			}
		case 125:
			{
				sbyte b4 = msg.reader().readByte();
				if (b4 == 0)
				{
					addEffect(msg);
				}
				else if (b4 == 1)
				{
					getImgEffect(msg);
				}
				else if (b4 == 2)
				{
					getDataEffect(msg);
				}
				break;
			}
			case 124:
				khamngoc(msg);
				break;
			case 123:
			{
				sbyte b6 = msg.reader().readByte();
				if (b6 == 0)
				{
					GameCanvas.isKiemduyet_info = true;
				}
				else if (b6 == 1)
				{
					GameCanvas.isKiemduyet_info = false;
				}
				else if (b6 == 2)
				{
					RMS.saveRMSInt("isKiemduyet", 0);
					GameCanvas.isKiemduyet = true;
				}
				else
				{
					RMS.saveRMSInt("isKiemduyet", 1);
					GameCanvas.isKiemduyet = false;
				}
				break;
			}
			case 122:
			{
				sbyte b10 = msg.reader().readByte();
				if (b10 == 0)
				{
					addMob(msg);
				}
				else if (b10 == 1)
				{
					addEffAuto(msg);
				}
				else if (b10 == 2)
				{
					getImgEffAuto(msg);
				}
				else if (b10 == 3)
				{
					getDataEffAuto(msg);
				}
				break;
			}
			case 121:
			{
				GameScr.vList.removeAllElements();
				int num46 = msg.reader().readUnsignedByte();
				Ranked ranked = null;
				for (int num74 = 0; num74 < num46; num74++)
				{
					try
					{
						ranked = new Ranked();
						ranked.name = msg.reader().readUTF();
						ranked.ranked = msg.reader().readInt();
						ranked.stt = msg.reader().readUTF();
						GameScr.vList.addElement(ranked);
					}
					catch (Exception)
					{
					}
				}
				GameScr.gI().doShowRankedListUI();
				break;
			}
			case 119:
			{
				sbyte b5 = msg.reader().readByte();
				if (b5 == -1)
				{
					GameScr.isUseitemAuto = true;
					GameScr.rangeSearch = msg.reader().readInt();
					if (GameScr.rangeSearch > 360)
					{
						GameScr.isAllmap = true;
						break;
					}
					GameScr.isAllmap = false;
					GameScr.pointCenterX = Char.getMyChar().cx;
					GameScr.pointCenterY = Char.getMyChar().cy;
				}
				else if (b5 == 0)
				{
					int charId3 = msg.reader().readInt();
					Char obj5 = GameScr.findCharInMap(charId3);
					if (obj5 != null)
					{
						ServerEffect.addServerEffect(141, obj5.cx, obj5.cy, 2);
						short cxMoveLast = msg.reader().readShort();
						obj5.cxMoveLast = cxMoveLast;
						short cyMoveLast = msg.reader().readShort();
						obj5.cyMoveLast = cyMoveLast;
						ServerEffect.addServerEffect(141, obj5.cx, obj5.cy, 2);
					}
				}
				else
				{
					GameScr.isUseitemAuto = false;
					GameScr.auto = 0;
				}
				break;
			}
			case 118:
			{
				string text8 = msg.reader().readUTF();
				RMS.saveRMSString("acc", text8);
				string text9 = msg.reader().readUTF();
				RMS.saveRMSString("pass", text9);
				SelectServerScr.uname = text8;
				SelectServerScr.pass = text9;
				SelectServerScr.unameChange = string.Empty;
				SelectServerScr.passChange = string.Empty;
				if (!text8.StartsWith("tmpusr"))
				{
					GameScr.gI().switchToMe();
				}
				break;
			}
			case 117:
				try
				{
					sbyte b3 = msg.reader().readByte();
					if (b3 == -1)
					{
						GameCanvas.readMessenge.onSubmsg(msg);
						return;
					}
					Mob.vEggMonter.removeAllElements();
					TileMap.itemMap.clear();
					GameScr.vItemTreeBehind.removeAllElements();
					GameScr.vItemTreeBetwen.removeAllElements();
					GameScr.vItemTreeFront.removeAllElements();
					for (int num43 = 0; num43 < b3; num43++)
					{
						short num44 = msg.reader().readShort();
						string k2 = num44 + string.Empty;
						int num45 = msg.reader().readInt();
						sbyte[] array2 = new sbyte[num45];
						msg.reader().readz(array2);
						object v = createImage(array2);
						TileMap.itemMap.put(k2, v);
					}
					int num46 = msg.reader().readUnsignedByte();
					for (int num47 = 0; num47 < num46; num47++)
					{
						int idTree = msg.reader().readUnsignedByte();
						int x = msg.reader().readUnsignedByte();
						int y = msg.reader().readUnsignedByte();
						ItemTree itemTree = new ItemTree(x, y);
						itemTree.idTree = idTree;
						GameScr.vItemTreeBehind.addElement(itemTree);
					}
					num46 = msg.reader().readUnsignedByte();
					for (int num48 = 0; num48 < num46; num48++)
					{
						int idTree2 = msg.reader().readUnsignedByte();
						int x2 = msg.reader().readUnsignedByte();
						int y2 = msg.reader().readUnsignedByte();
						ItemTree itemTree2 = new ItemTree(x2, y2);
						itemTree2.idTree = idTree2;
						GameScr.vItemTreeBetwen.addElement(itemTree2);
					}
					num46 = msg.reader().readUnsignedByte();
					for (int num49 = 0; num49 < num46; num49++)
					{
						int idTree3 = msg.reader().readUnsignedByte();
						int x3 = msg.reader().readUnsignedByte();
						int y3 = msg.reader().readUnsignedByte();
						ItemTree itemTree3 = new ItemTree(x3, y3);
						itemTree3.idTree = idTree3;
						GameScr.vItemTreeFront.addElement(itemTree3);
					}
				}
				catch (Exception)
				{
				}
				break;
			case -21:
			{
				string text4 = msg.reader().readUTF();
				string text5 = msg.reader().readUTF();
				short level;
				short headPart;
				Item chatItem2;
				VoiceChatData voice2;
				readExtendedChatPayload(msg, text4, out level, out headPart, out chatItem2, out voice2);
				TinNhan.SetCharMeta(text4, level, headPart);
				if (MainFuctions.showktg)
				{
					ChatManager.gI().addChat(mResources.GLOBALCHAT[0], text4, text5, chatItem2, voice2);
					if (!ChatManager.blockGlobalChat)
					{
						Info.addInfo(text4 + ": " + text5, 80, mFont.tahoma_7b_yellow);
					}
				}
				break;
			}
			case -20:
			{
				string whoChat = msg.reader().readUTF();
				string text14 = msg.reader().readUTF();
				short level2;
				short headPart2;
				Item chatItem3;
				VoiceChatData voice3;
				readExtendedChatPayload(msg, whoChat, out level2, out headPart2, out chatItem3, out voice3);
				TinNhan.SetCharMeta(whoChat, level2, headPart2);
				ChatManager.gI().addChat(mResources.PARTYCHAT[0], whoChat, text14, chatItem3, voice3);
				if (!GameScr.isPaintTinNhan || TinNhan.selectedTabIndex != 4)
				{
					ChatManager.isMessagePt = true;
				}
				global::Functions.Auto.Handle.OnPartyOrPrivateChat(whoChat, text14, true);
				break;
			}

			case -23:
			{
				GameCanvas.debug("SA91", 2);
				int charId = msg.reader().readInt();
				string text = msg.reader().readUTF();
				Char myCh = Char.getMyChar();
				Char ch = (myCh != null && myCh.charID == charId) ? myCh : GameScr.findCharInMap(charId);

				sbyte type = 0;
				short level4 = (ch != null) ? (short)ch.clevel : (short)0;
				short headPart4 = (ch != null) ? ch.head : (short)(-1);
				Item chatItem = null;
				VoiceChatData voice = null;

				if (msg.reader().available() > 0)
				{
					try
					{
						type = msg.reader().readByte();
					}
					catch (Exception)
					{
						type = 0;
					}
				}
				if (msg.reader().available() >= 4)
				{
					try
					{
						short srvLv = msg.reader().readShort();
						short srvHead = msg.reader().readShort();
						if (srvLv > 0) level4 = srvLv;
						if (srvHead >= 0) headPart4 = srvHead;
					}
					catch (Exception)
					{
					}
				}
				if (msg.reader().available() > 0)
				{
					try
					{
						if (msg.reader().readByte() == 1 && msg.reader().available() > 0)
						{
							chatItem = readChatItem(msg);
						}
					}
					catch (Exception)
					{
					}
				}
				if (msg.reader().available() > 0)
				{
					try
					{
						voice = readChatVoice(msg);
					}
					catch (Exception)
					{
					}
				}

				if (ch != null)
				{
					ChatPopup.addChatPopup(text, 100, ch, (byte)type);
					TinNhan.SetCharMeta(ch.cName, level4, headPart4);
					ChatManager.gI().addChat(mResources.PUBLICCHAT[0], ch.cName, text, chatItem, voice);
				}
				break;
			}
			case -22:
			{
				string text10 = msg.reader().readUTF();
				string text11 = msg.reader().readUTF();
				short level3;
				short headPart3;
				Item chatItem4;
				VoiceChatData voice4;
				readExtendedChatPayload(msg, text10, out level3, out headPart3, out chatItem4, out voice4);
				TinNhan.SetCharMeta(text10, level3, headPart3);
				ChatManager.gI().addChat(text10, text10, text11, chatItem4, voice4);
				if ((!GameScr.isPaintTinNhan || (TinNhan.selectedTabIndex != 6 && TinNhan.selectedTabIndex != 5) || (TinNhan.selectedTabIndex == 6 && TinNhan.activePrivateTab != null && !TinNhan.activePrivateTab.ownerName.Equals(text10))) && !ChatManager.blockPrivateChat)
				{
					ChatManager.gI().addWaitList(text10);
				}
				global::Functions.Auto.Handle.OnPartyOrPrivateChat(text10, text11, false);
				break;
			}
			case -19:
			{
				string whoChat2 = msg.reader().readUTF();
				string text17 = msg.reader().readUTF();
				short level;
				short headPart;
				Item chatItem5;
				VoiceChatData voice5;
				readExtendedChatPayload(msg, whoChat2, out level, out headPart, out chatItem5, out voice5);
				TinNhan.SetCharMeta(whoChat2, level, headPart);
				ChatManager.gI().addChat(mResources.CLANCHAT[0], whoChat2, text17, chatItem5, voice5);
				if (!GameScr.isPaintTinNhan || TinNhan.selectedTabIndex != 3)
				{
					ChatManager.isMessageClan = true;
				}
				break;
			}
			 case -26:
			 global::Functions.Auto.CaveFarmPort.Local.Rejected();
                    GameCanvas.debug("SA2", 2);
                    string var91 = msg.reader().readUTF();
                    GameCanvas.startOKDlg(var91);
                    AutoUpgrade.OnServerError(var91);
                    global::Functions.Auto.Handle.OnAutoUseServerNotice(var91, true);
                    global::Functions.Auto.Handle.OnAutoSellServerNotice(var91, true);
                    bool var153 = false;
                    bool var105 = false;
                    int var3 = 0;
                    if (var91.StartsWith(c[0]))
                    {
                        var3 = 0;

                        try
                        {
                            int startIndex = c[0].Length;
                            int endIndex = var91.IndexOf(c[1]);
                            if (endIndex > startIndex)
                            {
                                var3 = int.Parse(var91.Substring(startIndex, endIndex - startIndex).Trim());
                            }
                        }
                        catch (Exception)
                        {
                            //var123.printStackTrace();
                        }

                        Session_ME.gI().close();
                        Session_ME.isRelogin = false;
                        Session_ME.huyLock();
                        GameCanvas.secondRemain = var3;
                        GameCanvas.currT = GameCanvas.lastT = mSystem.currentTimeMillis();
                        return;
                    }
                    if (!string.IsNullOrEmpty(var91))
                    {
                        string lowerDlg = var91.ToLower();
                        if (lowerDlg.Contains("không thể") && lowerDlg.Contains("chuyển khu"))
                        {
                            BossScanHelper.MarkMapZoneBlocked(TileMap.mapID);
                            Clock.HuyLockZone();
                            if (TileMap.isLockMap || Clock.isAutoZoneRequest)
                            {
                                GameCanvas.endDlg();
                                TileMap.HuyLockMap();
                                break;
                            }
                        }
                        else if (TileMap.isLockMap && lowerDlg.Contains("quá nhanh"))
                        {
                            GameCanvas.endDlg();
                            TileMap.HuyLockMap();
                            break;
                        }
                    }
                    if (!TileMap.isLockMap || !var91.Equals(d) && !(var153 = var91.Equals(e)) && !(var105 = var91.Equals(f)) && !var91.Equals(h) && !var91.StartsWith(g))
                    {
                        return;
                    }

                    if (Handle.T != null && TileMap.isHD(TileMap.mapID))
                    {
                        if (var153)
                        {
                            if ((var3 = TileMap.i(Handle.T.mapID)) > 0)
                            {
                                Handle.T.mapID = var3;
                            }


                        }
                        else if (var105)
                        {
                            if ((var3 = TileMap.h(Handle.T.mapID)) > 0)
                            {
                                Handle.T.mapID = var3;
                            }


                        }
                    }

                    GameCanvas.endDlg();

                    TileMap.HuyLockMap();
                    break;
			case -24:
			{
				GameCanvas.debug("SA3", 2);
				string text12 = msg.reader().readUTF();
				InfoMe.addInfo(text12, 50, mFont.tahoma_7_yellow);
				global::Functions.Auto.Handle.OnAutoUseServerNotice(text12, false);
				global::Functions.Auto.Handle.OnAutoSellServerNotice(text12, false);
				break;
			}
			case -25:
			{
				GameCanvas.debug("SA3", 2);
				string text6 = msg.reader().readUTF();
				Info.addInfo(text6, 150, mFont.tahoma_7b_yellow);
				ChatManager.gI().addChat(mResources.GLOBALCHAT[0], mResources.SERVER_ALERT, text6);
				break;
			}
			case 53:
			{
				GameCanvas.debug("SA4", 2);
				GameScr.gI().resetButton();
				string text16 = msg.reader().readUTF();
				if (!text16.Equals("typemoi"))
				{
					string str = msg.reader().readUTF();
					GameScr.gI().showAlert(text16, str, false);
					break;
				}
				string title = msg.reader().readUTF();
				short time = msg.reader().readShort();
				string totalMoney = msg.reader().readUTF();
				short percentWin = msg.reader().readShort();
				string percentWin2 = msg.reader().readUTF();
				short numPlayer = msg.reader().readShort();
				string winnerInfo = msg.reader().readUTF();
				sbyte typeLucky = msg.reader().readByte();
				string myMoney = msg.reader().readUTF();
				GameScr.gI().showLucky_Draw(title, time, totalMoney, percentWin, percentWin2, numPlayer, winnerInfo, myMoney, typeLucky);
				break;
			}
			case 54:
				GameCanvas.debug("SA44", 2);
				GameCanvas.gI().openWeb(msg.reader().readUTF(), msg.reader().readUTF(), msg.reader().readUTF(), msg.reader().readUTF());
				break;
			case 55:
				GameCanvas.debug("SA444", 2);
				GameCanvas.gI().sendSms(msg.reader().readUTF(), msg.reader().readUTF(), msg.reader().readShort(), msg.reader().readUTF(), msg.reader().readUTF());
				break;
			case 57:
				GameCanvas.debug("SA44444", 2);
				GameCanvas.endDlg();
				GameScr.gI().resetButton();
				break;
			case 58:
				GameCanvas.debug("SA444444", 2);
				GameScr.arrItemTradeMe = null;
				GameScr.arrItemTradeOrder = null;
				if (GameScr.gI().coinTradeOrder > 0)
				{
					GameScr gameScr2 = GameScr.gI();
					string tradeItemName = gameScr2.tradeItemName;
					gameScr2.tradeItemName = tradeItemName + ", " + GameScr.gI().coinTradeOrder + " " + mResources.XU;
					GameScr.startFlyText("+" + GameScr.gI().coinTradeOrder, Char.getMyChar().cx, Char.getMyChar().cy - Char.getMyChar().ch - 10, 0, -2, mFont.ADDMONEY);
				}
				GameScr.gI().coinTrade = (GameScr.gI().coinTradeOrder = 0L);
				GameScr.gI().resetButton();
				Char.getMyChar().xu = msg.reader().readLong();
				InfoDlg.hide();
				if (!GameScr.gI().tradeItemName.Equals(string.Empty))
				{
					InfoMe.addInfo(mResources.RECEIVE + " " + GameScr.gI().tradeItemName);
				}
				break;
			case 59:
			{
				GameCanvas.debug("SA48888", 2);
				string text7 = msg.reader().readUTF();
				Friend o = new Friend(text7, 4);
				GameScr.vFriendWait.addElement(o);
				InfoMe.addInfo(text7 + " " + mResources.FRIEND_ADDED, 20, mFont.tahoma_7_white);
				if (!GameScr.isPaintFriend)
				{
					break;
				}
				bool flag2 = false;
				for (int num61 = 0; num61 < GameScr.vFriend.size(); num61++)
				{
					friend = (Friend)GameScr.vFriend.elementAt(num61);
					if (friend.friendName.Equals(text7))
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					GameScr.vFriend.addElement(o);
					GameScr.gI().sortList(0);
					GameScr.indexRow = 0;
					GameScr.scrMain.clear();
				}
				break;
			}
			case 79:
			{
				GameCanvas.debug("SA4888888", 2);
				int num68 = msg.reader().readInt();
				string text12 = msg.reader().readUTF();
				if (!global::Functions.Auto.Handle.TryAutoAcceptSavedPartyInvite(num68, text12))
				{
					GameCanvas.startYesNoDlg(text12 + " " + mResources.INVITEPARTY, 8887, num68, 8888, num68);
				}
				break;
			}
			case 82:
			{
				GameCanvas.debug("SXX1", 2);
				GameScr.vParty.removeAllElements();
				bool isLock = msg.reader().readBoolean();
				try
				{
					for (int num62 = 0; num62 < 6; num62++)
					{
						GameScr.vParty.addElement(new Party(msg.reader().readInt(), msg.reader().readByte(), msg.reader().readUTF(), isLock));
					}
				}
				catch (Exception)
				{
				}
				GameScr.gI().refreshTeam();
				break;
			}
			case 83:
				GameCanvas.debug("SXX2", 2);
				GameScr.vParty.removeAllElements();
				GameScr.gI().refreshTeam();
				break;
			case 84:
				GameCanvas.debug("SXX3", 2);
				friend = new Friend(msg.reader().readUTF(), msg.reader().readByte());
				GameScr.gI().actRemoveWaitAcceptFriend(friend.friendName);
				if (friend.type == 0)
				{
					InfoMe.addInfo(mResources.YOU_ADD + " " + friend.friendName + " " + mResources.TO_LIST);
					GameScr.vFriend.addElement(friend);
				}
				else if (friend.type == 1)
				{
					for (int num88 = 0; num88 < GameScr.vFriend.size(); num88++)
					{
						if (((Friend)GameScr.vFriend.elementAt(num88)).friendName.Equals(friend.friendName))
						{
							GameScr.vFriend.removeElementAt(num88);
							break;
						}
					}
					InfoMe.addInfo(mResources.YOU_AND + " " + friend.friendName + " " + mResources.BE_FRIEND);
					friend.type = 3;
					GameScr.vFriend.insertElementAt(friend, 0);
				}
				if (GameScr.isPaintFriend)
				{
					GameScr.gI().sortList(0);
					GameScr.indexRow = 0;
					GameScr.scrMain.clear();
				}
				break;
			case 107:
			{
				int num86 = msg.reader().readByte();
				GameCanvas.startYesNoDlg(msg.reader().readUTF(), 8890, num86, 8891, null);
				break;
			}
			case 85:
			{
				GameCanvas.debug("SXX4", 2);
				int iD = msg.reader().readUnsignedByte();
				Mob mob3 = Mob.get_Mob(iD);
				bool isDisable = msg.reader().readBoolean();
				if (mob3 != null)
				{
					mob3.isDisable = isDisable;
				}
				break;
			}
			case 86:
			{
				GameCanvas.debug("SXX5", 2);
				int iD = msg.reader().readUnsignedByte();
				Mob mob3 = Mob.get_Mob(iD);
				bool isDontMove = msg.reader().readBoolean();
				if (mob3 != null)
				{
					mob3.isDontMove = isDontMove;
				}
				break;
			}
			case 89:
			{
				GameCanvas.debug("SXX5", 2);
				int iD = msg.reader().readUnsignedByte();
				Mob mob3 = Mob.get_Mob(iD);
				bool isFire = msg.reader().readBoolean();
				if (mob3 != null)
				{
					mob3.isFire = isFire;
				}
				break;
			}
			case 90:
			{
				GameCanvas.debug("SXX5", 2);
				int iD = msg.reader().readUnsignedByte();
				Mob mob3 = Mob.get_Mob(iD);
				bool isIce = msg.reader().readBoolean();
				if (mob3 != null)
				{
					mob3.isIce = isIce;
					if (!mob3.isIce)
					{
						ServerEffect.addServerEffect(77, mob3.x, mob3.y - 9, 1);
					}
				}
				break;
			}
			case 91:
			{
				GameCanvas.debug("SXX5", 2);
				int iD = msg.reader().readUnsignedByte();
				Mob mob3 = Mob.get_Mob(iD);
				bool isWind = msg.reader().readBoolean();
				if (mob3 != null)
				{
					mob3.isWind = isWind;
				}
				break;
			}
			case 62:
			{
				GameCanvas.debug("SS_T6", 2);
				int num9 = msg.reader().readInt();
				Char obj4;
				if (num9 == Char.getMyChar().charID)
				{
					obj4 = Char.getMyChar();
					obj4.cHP = msg.reader().readInt();
					int num10 = msg.reader().readInt();
					int num11 = 0;
					try
					{
						obj4.cMP = msg.reader().readInt();
						num11 = msg.reader().readInt();
					}
					catch (Exception)
					{
					}
					num10 += num11;
					if (num10 == 0)
					{
						GameScr.startFlyText(string.Empty, obj4.cx, obj4.cy - obj4.ch, 0, -2, mFont.MISS_ME);
					}
					else if (num10 < 0)
					{
						num10 *= -1;
						GameScr.startFlyText("-" + num10, obj4.cx, obj4.cy - obj4.ch, 0, -2, mFont.FATAL_ME);
					}
					else
					{
						GameScr.startFlyText("-" + num10, obj4.cx, obj4.cy - obj4.ch, 0, -2, mFont.RED);
					}
					break;
				}
				obj4 = GameScr.findCharInMap(num9);
				if (obj4 == null)
				{
					return;
				}
				obj4.cHP = msg.reader().readInt();
				int num12 = msg.reader().readInt();
				int num13 = 0;
				try
				{
					obj4.cMP = msg.reader().readInt();
					num13 = msg.reader().readInt();
				}
				catch (Exception)
				{
				}
				num12 += num13;
				if (num12 == 0)
				{
					GameScr.startFlyText(string.Empty, obj4.cx, obj4.cy - obj4.ch, 0, -2, mFont.PVP_MISS);
				}
				else if (num12 < 0)
				{
					num12 *= -1;
					GameScr.startFlyText("-" + num12, obj4.cx, obj4.cy - obj4.ch, 0, -2, mFont.PVP_FATAL);
				}
				else
				{
					GameScr.startFlyText("-" + num12, obj4.cx, obj4.cy - obj4.ch, 0, -2, mFont.PVP_NORMAL);
				}
				break;
			}
			case 23:
			{
				GameCanvas.debug("SXX7", 2);
				string text3 = msg.reader().readUTF();
				Party partyRequest = null;
				try
				{
					int charId = msg.reader().readInt();
					sbyte classId = msg.reader().readByte();
					int level = msg.reader().readUnsignedByte();
					string clanName = msg.reader().readUTF();
					partyRequest = new Party(classId, level, text3, 0);
					partyRequest.charId = charId;
					partyRequest.clanName = clanName;
				}
				catch (Exception)
				{
					partyRequest = new Party((sbyte)-1, 0, text3, 0);
				}
				GameScr.addPartyRequest(partyRequest);
				if (GameScr.isPaintTeam)
				{
					GameScr.gI().refreshTeam();
				}
				else
				{
					InfoMe.addInfo(text3 + " " + mResources.PLEASE_PARTY);
				}
				break;
			}
			case 87:
			{
				GameCanvas.debug("SXX8", 2);
				int num9 = msg.reader().readInt();
				Char obj4 = ((num9 != Char.getMyChar().charID) ? GameScr.findCharInMap(num9) : Char.getMyChar());
				if (obj4 == null)
				{
					return;
				}
				int iD = msg.reader().readUnsignedByte();
				short idSkill_atk = msg.reader().readShort();
				sbyte typeAtk = msg.reader().readByte();
				sbyte typeTool = msg.reader().readByte();
				sbyte b9 = 0;
				int charId5 = -1;
				try
				{
					b9 = msg.reader().readByte();
					if (b9 == 1)
					{
						charId5 = msg.reader().readInt();
					}
				}
				catch (Exception)
				{
				}
				if (obj4.mobMe != null)
				{
					if (b9 == 0)
					{
						Mob mobToAttack = Mob.get_Mob(iD);
						obj4.mobMe.attackOtherMob(mobToAttack);
					}
					else
					{
						Char charToAttack = GameScr.findCharInMap(charId5);
						obj4.mobMe.attackOtherChar(charToAttack);
					}
				}
				obj4.mobMe.setTypeAtk(idSkill_atk, typeAtk, typeTool);
				break;
			}
			case 88:
			{
				int num9 = msg.reader().readInt();
				Char obj4;
				if (num9 == Char.getMyChar().charID)
				{
					obj4 = Char.getMyChar();
				}
				else
				{
					obj4 = GameScr.findCharInMap(num9);
					if (obj4 == null)
					{
						return;
					}
				}
				obj4.cHP = obj4.cMaxHP;
				obj4.cMP = obj4.cMaxMP;
				obj4.cx = msg.reader().readShort();
				obj4.cy = msg.reader().readShort();
				obj4.liveFromDead();
				break;
			}
			case 52:
				GameCanvas.debug("SA5", 2);
				Char.ischangingMap = false;
				Char.isLockKey = false;
				global::Functions.Auto.CaveFarmPort.Local.Rejected();
				Char.getMyChar().cx = msg.reader().readShort();
				Char.getMyChar().cy = msg.reader().readShort();
				Char.getMyChar().cxSend = Char.getMyChar().cx;
				Char.getMyChar().cySend = Char.getMyChar().cy;
				Char.getMyChar().cvx = 0;
				Char.getMyChar().cvy = 0;
				Char.getMyChar().statusMe = 1;
				if (Char.getMyChar().isSwordFlying)
				{
					Char.getMyChar().isSwordFlying = false;
					Char.getMyChar().flySwordDirAngle = 0;
					Char.getMyChar().flySwordSmoothPitch = 0f;
					Char.getMyChar().flyHoverStartMs = 0L;
					Char.getMyChar().flyTrailCount = 0;
					Char.getMyChar().syncFlySwordStateToServer(true);
				}
				Service.gI().syncLastMove(Char.getMyChar().cx, Char.getMyChar().cy);
				break;
			case -29:
				messageNotLogin(msg);
				break;
			case -28:
				messageNotMap(msg);
				break;
			case -30:
				messageSubCommand(msg);
				break;
			case -124:
				messageSubNew(msg);
				break;
			case -126:
			{
				int bagLen = msg.reader().readUnsignedByte();
				Char.getMyChar().arrItemBag = new Item[bagLen];
				GameScr.hpPotion = (GameScr.mpPotion = 0);
				for (int bi = 0; bi < bagLen; bi++)
				{
					short tplId = msg.reader().readShort();
					if (tplId != -1)
					{
						Item itBag = new Item();
						itBag.typeUI = 3;
						itBag.indexUI = bi;
						itBag.template = ItemTemplates.get(tplId);
						itBag.isLock = msg.reader().readBoolean();
						if (itBag.isTypeBody() || itBag.isTypeMounts() || itBag.isTypeNgocKham())
						{
							itBag.upgrade = msg.reader().readByte();
						}
						itBag.isExpires = msg.reader().readBoolean();
						itBag.quantity = msg.reader().readInt();
						Char.getMyChar().arrItemBag[bi] = itBag;
						if (itBag.template != null && itBag.template.type == 16)
						{
							GameScr.hpPotion += itBag.quantity;
						}
						if (itBag.template != null && itBag.template.type == 17)
						{
							GameScr.mpPotion += itBag.quantity;
						}
					}
				}
				break;
			}
			case -127:
			{
				int boxLen = msg.reader().readUnsignedByte();
				Char.getMyChar().arrItemBox = new Item[boxLen];
				for (int xi = 0; xi < boxLen; xi++)
				{
					short tplId = msg.reader().readShort();
					if (tplId != -1)
					{
						Item itBox = new Item();
						itBox.typeUI = 4;
						itBox.indexUI = xi;
						itBox.template = ItemTemplates.get(tplId);
						itBox.isLock = msg.reader().readBoolean();
						if (itBox.isTypeBody() || itBox.isTypeMounts() || itBox.isTypeNgocKham())
						{
							itBox.upgrade = msg.reader().readByte();
						}
						itBox.isExpires = msg.reader().readBoolean();
						itBox.quantity = msg.reader().readInt();
						Char.getMyChar().arrItemBox[xi] = itBox;
					}
				}
				break;
			}
			case 8:
			{
				GameCanvas.debug("SA37", 2);
				int num8 = msg.reader().readUnsignedByte();
				if (Char.getMyChar().arrItemBag == null || num8 < 0 || num8 >= Char.getMyChar().arrItemBag.Length)
				{
					break;
				}
				Char.getMyChar().arrItemBag[num8] = new Item();
				Char.getMyChar().arrItemBag[num8].typeUI = 3;
				Char.getMyChar().arrItemBag[num8].indexUI = num8;
				Char.getMyChar().arrItemBag[num8].template = ItemTemplates.get(msg.reader().readShort());
				Char.getMyChar().arrItemBag[num8].isLock = msg.reader().readBoolean();
				if (Char.getMyChar().arrItemBag[num8].isTypeBody() || Char.getMyChar().arrItemBag[num8].isTypeNgocKham())
				{
					Char.getMyChar().arrItemBag[num8].upgrade = msg.reader().readByte();
				}
				Char.getMyChar().arrItemBag[num8].isExpires = msg.reader().readBoolean();
				try
				{
					Char.getMyChar().arrItemBag[num8].quantity = msg.reader().readInt();
				}
				catch (Exception)
				{
					Char.getMyChar().arrItemBag[num8].quantity = 1;
				}
				if (Char.getMyChar().arrItemBag[num8].template.type == 16)
				{
					GameScr.hpPotion += Char.getMyChar().arrItemBag[num8].quantity;
				}
				if (Char.getMyChar().arrItemBag[num8].template.type == 17)
				{
					GameScr.mpPotion += Char.getMyChar().arrItemBag[num8].quantity;
				}
				if (Char.getMyChar().arrItemBag[num8].template.id == 340)
				{
					GameScr.gI().numSprinLeft += Char.getMyChar().arrItemBag[num8].quantity;
				}
				Clock.HuyLockBuy();
				if (GameScr.isPaintTrade)
				{
					if (GameScr.gI().tradeItemName.Equals(string.Empty))
					{
						GameScr.gI().tradeItemName += Char.getMyChar().arrItemBag[num8].template.name;
						break;
					}
					GameScr gameScr = GameScr.gI();
					gameScr.tradeItemName = gameScr.tradeItemName + ", " + Char.getMyChar().arrItemBag[num8].template.name;
				}
				else if (Char.getMyChar().arrItemBag[num8].template.type != 20)
				{
					InfoMe.addInfo(mResources.RECEIVE + " " + Char.getMyChar().arrItemBag[num8].template.name);
				}
				break;
			}
			case 10:
			{
				GameCanvas.debug("SA38", 2);
				int num8 = msg.reader().readUnsignedByte();
				if (Char.getMyChar().arrItemBag != null && num8 >= 0 && num8 < Char.getMyChar().arrItemBag.Length && Char.getMyChar().arrItemBag[num8] != null)
				{
					if (Char.getMyChar().arrItemBag[num8].template.type == 16)
					{
						GameScr.hpPotion -= Char.getMyChar().arrItemBag[num8].quantity;
					}
					if (Char.getMyChar().arrItemBag[num8].template.type == 17)
					{
						GameScr.mpPotion -= Char.getMyChar().arrItemBag[num8].quantity;
					}
					Char.getMyChar().arrItemBag[num8] = null;
				}
				if (GameScr.isPaintInfoMe)
				{
					GameScr.gI().setLCR();
				}
				else if (GameScr.gI().isPaintUI())
				{
					GameScr.gI().left = (GameScr.gI().center = null);
					GameScr.gI().updateCommandForUI();
				}
				break;
			}
			case 18:
			{
				GameCanvas.debug("SYA9", 2);
				int num8 = msg.reader().readUnsignedByte();
				int num4 = 1;
				try
				{
					num4 = msg.reader().readInt();
				}
				catch (Exception)
				{
				}
				if (Char.getMyChar().arrItemBag == null || num8 < 0 || num8 >= Char.getMyChar().arrItemBag.Length || Char.getMyChar().arrItemBag[num8] == null)
				{
					break;
				}
				if (Char.getMyChar().arrItemBag[num8].template.type == 24)
				{
					InfoDlg.hide();
				}
				if (Char.getMyChar().arrItemBag[num8].template.type == 16)
				{
					GameScr.hpPotion--;
				}
				if (Char.getMyChar().arrItemBag[num8].template.type == 17)
				{
					GameScr.mpPotion--;
				}
				if (Char.getMyChar().arrItemBag[num8].quantity > num4)
				{
					Char.getMyChar().arrItemBag[num8].quantity -= num4;
				}
				else
				{
					Char.getMyChar().arrItemBag[num8] = null;
				}
				if (GameScr.isPaintInfoMe)
				{
					GameScr.gI().setLCR();
				}
				break;
			}
			case 9:
			{
				GameCanvas.debug("SA39", 2);
				Item item4 = Char.getMyChar().arrItemBag[msg.reader().readUnsignedByte()];
				int num4 = 0;
				try
				{
					num4 = msg.reader().readInt();
				}
				catch (Exception)
				{
					num4 = 1;
				}
				item4.quantity += num4;
				if (item4.template.type == 16)
				{
					GameScr.hpPotion += num4;
				}
				if (item4.template.type == 17)
				{
					GameScr.mpPotion += num4;
				}
				if (item4.template.id == 340)
				{
					GameScr.gI().numSprinLeft += num4;
				}
				GameCanvas.endDlg();
				if (GameScr.isPaintTrade)
				{
					if (GameScr.gI().tradeItemName.Equals(string.Empty))
					{
						GameScr.gI().tradeItemName += item4.template.name;
						break;
					}
					GameScr gameScr3 = GameScr.gI();
					gameScr3.tradeItemName = gameScr3.tradeItemName + ", " + item4.template.name;
				}
				else if (item4.template.type != 20)
				{
					InfoMe.addInfo(mResources.RECEIVE + " " + item4.template.name);
				}
				break;
			}
			case 15:
				GameCanvas.debug("SA40", 2);
				Char.getMyChar().itemBodyToBag(msg);
				break;
			case 16:
				GameCanvas.debug("SA41", 2);
				Char.getMyChar().itemBoxToBag(msg);
				break;
			case 108:
				Char.getMyChar().itemMonToBag(msg);
				break;
			case 114:
				GameScr.gI().typeba = msg.reader().readSByte();
				break;
			case 17:
				GameCanvas.debug("SA42", 2);
				Char.getMyChar().itemBagToBox(msg);
				break;
			case 19:
				GameCanvas.debug("SA43", 2);
				Char.getMyChar().crystalCollect(msg, true);
				break;
			case 20:
				GameCanvas.debug("SA44", 2);
				Char.getMyChar().crystalCollect(msg, false);
				break;
			case 21:
			{
				GameCanvas.debug("SA45", 2);
				int num50 = msg.reader().readByte();
				Char.getMyChar().luong = msg.reader().readLong();
				Char.getMyChar().xu = msg.reader().readLong();
				Char.getMyChar().yen = msg.reader().readLong();
				if (GameScr.itemUpGrade != null)
				{
					GameScr.itemUpGrade.upgrade = msg.reader().readByte();
					GameScr.itemUpGrade.isLock = true;
					GameScr.itemUpGrade.clearExpire();
					if (num50 == 1)
					{
						GameScr.effUpok = GameScr.efs[53];
						GameScr.indexEff = 0;
					}
				}
				if (GameScr.arrItemUpGrade != null)
				{
					for (int num51 = 0; num51 < GameScr.arrItemUpGrade.Length; num51++)
					{
						GameScr.arrItemUpGrade[num51] = null;
					}
				}
				if (num50 == 5 || num50 == 6)
				{
					if (GameScr.itemSplit != null)
					{
						GameScr.itemSplit = null;
					}
					if (GameScr.arrItemSplit != null)
					{
						for (int num52 = 0; num52 < GameScr.arrItemSplit.Length; num52++)
						{
							GameScr.arrItemSplit[num52] = null;
						}
					}
				}
				GameScr.gI().left = (GameScr.gI().center = null);
				GameScr.gI().updateKeyBuyItemUI();
				GameCanvas.endDlg();
				switch (num50)
				{
				case 5:
					InfoMe.addInfo(mResources.TYPEKHAMNGOC[0] + GameScr.itemUpGrade.upgrade, 20, mFont.tahoma_7_white);
					break;
				case 6:
					InfoMe.addInfo(mResources.TYPEKHAMNGOC[1] + GameScr.itemUpGrade.upgrade, 20, mFont.tahoma_7_red);
					break;
				case 1:
					InfoMe.addInfo(mResources.TYPEUPGRADE[0] + GameScr.itemUpGrade.upgrade, 20, mFont.tahoma_7_white);
					break;
				default:
					InfoMe.addInfo(mResources.TYPEUPGRADE[1] + GameScr.itemUpGrade.upgrade, 20, mFont.tahoma_7_red);
					break;
				}
				AutoUpgrade.OnUpgradeResponse(num50 == 1);
				break;
			}
			case 112:
			{
				Item item3 = Char.getMyChar().arrItemBag[msg.reader().readByte()];
				item3.upgrade = msg.reader().readByte();
				item3.expires = 0L;
				break;
			}
			case 22:
			{
				GameCanvas.debug("SA46", 2);
				int num15 = msg.reader().readByte();
				string text2 = mResources.SPLIT_ITEM_NAME;
				for (int j = 0; j < GameScr.arrItemSplit.Length; j++)
				{
					GameScr.arrItemSplit[j] = null;
				}
				for (int k = 0; k < num15; k++)
				{
					Item item2 = new Item();
					item2.typeUI = 3;
					item2.indexUI = msg.reader().readByte();
					item2.template = ItemTemplates.get(msg.reader().readShort());
					item2.expires = -1L;
					item2.quantity = 1;
					item2.isLock = GameScr.itemSplit.isLock;
					Char.getMyChar().arrItemBag[item2.indexUI] = item2;
					text2 += item2.template.name;
					if (k < num15 - 1)
					{
						text2 += ", ";
					}
				}
				GameScr.itemSplit.upgrade = 0;
				GameScr.itemSplit.clearExpire();
				GameScr.gI().left = (GameScr.gI().center = null);
				GameScr.gI().updateCommandForUI();
				GameCanvas.endDlg();
				InfoMe.addInfo(text2);
				GameScr.effUpok = GameScr.efs[66];
				GameScr.indexEff = 0;
				break;
			}
			case 11:
			{
				int num8 = msg.reader().readUnsignedByte();
				Item[] bagArr = Char.getMyChar().arrItemBag;
				if (bagArr != null && num8 >= 0 && num8 < bagArr.Length && bagArr[num8] != null && bagArr[num8].template != null && bagArr[num8].template.type == 24)
				{
					InfoDlg.hide();
				}
				Char.getMyChar().useItem(num8);
				Char.getMyChar().readParam(msg, "Cmd.ITEM_USE");
				Char.getMyChar().eff5BuffHp = msg.reader().readShort();
				Char.getMyChar().eff5BuffMp = msg.reader().readShort();
				GameScr.gI().setLCR();
				break;
			}
			case 43:
			{
				GameCanvas.debug("SA48", 2);
				int num96 = msg.reader().readInt();
				Char obj11 = GameScr.findCharInMap(num96);
				if (obj11 != null)
				{
					GameCanvas.startYesNoDlg(obj11.cName + " " + mResources.INVITETRADE, 88810, num96, 88811, null);
				}
				break;
			}
			case 65:
			{
				GameCanvas.debug("SA48", 2);
				Char obj10 = GameScr.findCharInMap(msg.reader().readInt());
				if (obj10 != null)
				{
					GameCanvas.startYesNoDlg(obj10.cName + " " + mResources.INVITETEST, 88812, obj10, 8882, null);
				}
				break;
			}
			case 99:
			{
				Out.println("Vao DUN >>>>>");
				GameCanvas.debug("SA48", 2);
				Char obj10 = GameScr.findCharInMap(msg.reader().readInt());
				if (obj10 != null)
				{
					GameCanvas.startYesNoDlg(obj10.cName + " " + mResources.INVITETESTDUN, 88840, obj10, 8882, null);
				}
				break;
			}
			case 106:
			{
				GameCanvas.debug("SA48", 2);
				Char obj10 = GameScr.findCharInMap(msg.reader().readInt());
				if (obj10 != null)
				{
					GameCanvas.startYesNoDlg(obj10.cName + " " + mResources.INVITETESTGT, 88841, obj10, 8882, null);
				}
				break;
			}
			case 100:
			{
				GameScr.vList.removeAllElements();
				int num46 = msg.reader().readByte();
				DunItem dunItem = null;
				for (int num85 = 0; num85 < num46; num85++)
				{
					try
					{
						dunItem = new DunItem();
						dunItem.id = msg.reader().readByte();
						dunItem.name1 = msg.reader().readUTF();
						dunItem.name2 = msg.reader().readUTF();
						GameScr.vList.addElement(dunItem);
					}
					catch (Exception)
					{
					}
				}
				GameScr.gI().doShowListUI();
				break;
			}
			case 66:
			{
				GameCanvas.debug("SZ1", 2);
				int num5 = msg.reader().readInt();
				int num6 = msg.reader().readInt();
				if (num5 != Char.getMyChar().charID && num6 != Char.getMyChar().charID)
				{
					GameScr.findCharInMap(num5).testCharId = num6;
					GameScr.findCharInMap(num6).testCharId = num5;
				}
				else if (num5 == Char.getMyChar().charID)
				{
					Char.getMyChar().testCharId = num6;
					Char.getMyChar().npcFocus = null;
					Char.getMyChar().mobFocus = null;
					Char.getMyChar().itemFocus = null;
					Char.getMyChar().charFocus = GameScr.findCharInMap(Char.getMyChar().testCharId);
					Char.getMyChar().charFocus.testCharId = Char.getMyChar().charID;
					GameScr.gI().cPreFocusID = GameScr.gI().cLastFocusID;
					GameScr.gI().cLastFocusID = num6;
					Char.isManualFocus = true;
				}
				else if (num6 == Char.getMyChar().charID)
				{
					Char.getMyChar().testCharId = num5;
					Char.getMyChar().npcFocus = null;
					Char.getMyChar().mobFocus = null;
					Char.getMyChar().itemFocus = null;
					Char.getMyChar().charFocus = GameScr.findCharInMap(Char.getMyChar().testCharId);
					Char.getMyChar().charFocus.testCharId = Char.getMyChar().charID;
					GameScr.gI().cPreFocusID = GameScr.gI().cLastFocusID;
					GameScr.gI().cLastFocusID = num5;
					Char.isManualFocus = true;
				}
				break;
			}
			case 67:
			{
				GameCanvas.debug("SZ2", 2);
				int num5 = msg.reader().readInt();
				int num6 = msg.reader().readInt();
				int num7 = 0;
				try
				{
					num7 = msg.reader().readInt();
				}
				catch (Exception)
				{
				}
				if (num5 == Char.getMyChar().charID)
				{
					Char obj4 = GameScr.findCharInMap(num6);
					if (num7 > 0)
					{
						InfoMe.addInfo(mResources.replace(mResources.YOU_LOST, obj4.cName));
						Char.getMyChar().cHP = num7;
						Char.getMyChar().resultTest = 29;
						if (obj4 != null)
						{
							obj4.resultTest = 89;
						}
					}
					else
					{
						if (obj4 != null)
						{
							obj4.resultTest = 59;
						}
						Char.getMyChar().resultTest = 59;
						InfoMe.addInfo(mResources.replace(mResources.TEST_END, obj4.cName));
					}
					Char.getMyChar().testCharId = -9999;
					Char.getMyChar().charFocus = null;
					if (GameScr.gI().cPreFocusID >= 0)
					{
						GameScr.gI().cLastFocusID = GameScr.gI().cPreFocusID;
						GameScr.gI().cPreFocusID = -1;
					}
					else
					{
						GameScr.gI().cLastFocusID = -1;
					}
					if (obj4 != null)
					{
						obj4.testCharId = -9999;
					}
					break;
				}
				if (num6 == Char.getMyChar().charID)
				{
					Char obj4 = GameScr.findCharInMap(num5);
					if (num7 > 0)
					{
						if (obj4 != null)
						{
							obj4.cHP = num7;
						}
						if (obj4 != null)
						{
							obj4.resultTest = 29;
						}
						Char.getMyChar().resultTest = 89;
						InfoMe.addInfo(mResources.replace(mResources.YOU_WIN, obj4.cName));
					}
					else
					{
						if (obj4 != null)
						{
							obj4.resultTest = 59;
						}
						Char.getMyChar().resultTest = 59;
						InfoMe.addInfo(mResources.replace(mResources.TEST_END, obj4.cName));
					}
					if (obj4 != null)
					{
						obj4.testCharId = -9999;
					}
					Char.getMyChar().testCharId = -9999;
					Char.getMyChar().charFocus = null;
					if (GameScr.gI().cPreFocusID >= 0)
					{
						GameScr.gI().cLastFocusID = GameScr.gI().cPreFocusID;
						GameScr.gI().cPreFocusID = -1;
					}
					else
					{
						GameScr.gI().cLastFocusID = -1;
					}
					break;
				}
				obj = GameScr.findCharInMap(num5);
				obj2 = GameScr.findCharInMap(num6);
				if (num7 > 0)
				{
					if (obj != null)
					{
						obj.cHP = num7;
					}
					if (obj != null)
					{
						obj.resultTest = 29;
					}
					if (obj2 != null)
					{
						obj2.resultTest = 89;
					}
				}
				else
				{
					if (obj != null)
					{
						obj.resultTest = 59;
					}
					if (obj2 != null)
					{
						obj2.resultTest = 59;
					}
				}
				if (obj != null)
				{
					obj.testCharId = -9999;
				}
				if (obj2 != null)
				{
					obj2.testCharId = -9999;
				}
				break;
			}
			case 68:
			{
				GameCanvas.debug("SZ3", 2);
				Char obj4 = GameScr.findCharInMap(msg.reader().readInt());
				if (obj4 != null)
				{
					obj4.killCharId = Char.getMyChar().charID;
					Char.getMyChar().npcFocus = null;
					Char.getMyChar().mobFocus = null;
					Char.getMyChar().itemFocus = null;
					Char.getMyChar().charFocus = obj4;
					Char.isManualFocus = true;
					InfoMe.addInfo(obj4.cName + mResources.CUU_SAT, 20, mFont.tahoma_7_red);
				}
				break;
			}
			case 69:
				GameCanvas.debug("SZ4", 2);
				Char.getMyChar().killCharId = msg.reader().readInt();
				Char.getMyChar().npcFocus = null;
				Char.getMyChar().mobFocus = null;
				Char.getMyChar().itemFocus = null;
				Char.getMyChar().charFocus = GameScr.findCharInMap(Char.getMyChar().killCharId);
				Char.isManualFocus = true;
				break;
			case 70:
			{
				GameCanvas.debug("SZ5", 2);
				Char obj4 = Char.getMyChar();
				try
				{
					obj4 = GameScr.findCharInMap(msg.reader().readInt());
				}
				catch (Exception)
				{
				}
				obj4.killCharId = -9999;
				break;
			}
			case 46:
				GameCanvas.debug("SA49", 2);
				GameScr.gI().typeTradeOrder = 2;
				if (GameScr.gI().typeTrade >= 2 && GameScr.gI().typeTradeOrder >= 2)
				{
					InfoDlg.showWait();
				}
				break;
			case 45:
			{
				GameCanvas.debug("SA50", 2);
				GameScr.gI().typeTradeOrder = 1;
				GameScr.gI().coinTradeOrder = msg.reader().readLong();
				GameScr.arrItemTradeOrder = new Item[12];
				int num89 = msg.reader().readByte();
				for (int num90 = 0; num90 < num89; num90++)
				{
					GameScr.arrItemTradeOrder[num90] = new Item();
					GameScr.arrItemTradeOrder[num90].typeUI = 3;
					GameScr.arrItemTradeOrder[num90].indexUI = num90;
					GameScr.arrItemTradeOrder[num90].template = ItemTemplates.get(msg.reader().readShort());
					GameScr.arrItemTradeOrder[num90].isLock = false;
					if (GameScr.arrItemTradeOrder[num90].isTypeBody() || GameScr.arrItemTradeOrder[num90].isTypeNgocKham())
					{
						GameScr.arrItemTradeOrder[num90].upgrade = msg.reader().readByte();
					}
					GameScr.arrItemTradeOrder[num90].isExpires = msg.reader().readBoolean();
					GameScr.arrItemTradeOrder[num90].quantity = msg.reader().readInt();
				}
				if (GameScr.gI().typeTrade == 1 && GameScr.gI().typeTradeOrder == 1)
				{
					GameScr.gI().timeTrade = (int)(mSystem.getCurrentTimeMillis() / 1000 + 5);
				}
				break;
			}
			case 63:
			{
				GameCanvas.debug("SZ6", 2);
				MyVector myVector = new MyVector();
				while (true)
				{
					try
					{
						myVector.addElement(new Command(msg.reader().readUTF(), GameCanvas.instance, 88817, null));
					}
					catch (Exception)
					{
						break;
					}
				}
				GameCanvas.menu.startAt(myVector, 3);
				break;
			}
			case 27:
			{
				GameCanvas.debug("SZ7", 2);
				int iD = msg.reader().readUnsignedByte();
				Mob mob4 = Mob.get_Mob(iD);
				int num9 = msg.reader().readInt();
				if (mob4 != null)
				{
					Char obj4 = ((num9 != Char.getMyChar().charID) ? GameScr.findCharInMap(num9) : Char.getMyChar());
					if (obj4 != null)
					{
						obj4.moveFast = new short[3];
						obj4.moveFast[0] = 0;
						obj4.moveFast[1] = (short)mob4.x;
						obj4.moveFast[2] = (short)mob4.y;
					}
				}
				break;
			}
			case 64:
			{
				GameCanvas.debug("SZ7", 2);
				int num9 = msg.reader().readInt();
				obj = ((num9 != Char.getMyChar().charID) ? GameScr.findCharInMap(num9) : Char.getMyChar());
				obj.moveFast = new short[3];
				obj.moveFast[0] = 0;
				short num83 = msg.reader().readShort();
				short num84 = msg.reader().readShort();
				obj.moveFast[1] = num83;
				obj.moveFast[2] = num84;
				try
				{
					num9 = msg.reader().readInt();
					obj2 = ((num9 != Char.getMyChar().charID) ? GameScr.findCharInMap(num9) : Char.getMyChar());
					obj2.cx = num83;
					obj2.cy = num84;
				}
				catch (Exception)
				{
					Out.println(" loi tai cmd   " + msg.command);
				}
				break;
			}
			case 92:
			{
				string info = msg.reader().readUTF();
				short num82 = msg.reader().readShort();
				GameCanvas.inputDlg.show(info, new Command(mResources.ACCEPT, GameCanvas.instance, 88818, num82), TField.INPUT_TYPE_ANY);
				break;
			}
			case 34:
			{
				MyVector myVector = new MyVector();
				string text15 = msg.reader().readUTF();
				if (!text15.Equals(string.Empty))
				{
					GameScr.gI().showAlert(null, text15, true);
				}
				int num46 = msg.reader().readByte();
				for (int num80 = 0; num80 < num46; num80++)
				{
					string caption = msg.reader().readUTF();
					short num81 = msg.reader().readShort();
					myVector.addElement(new Command(caption, GameCanvas.instance, 88819, num81));
				}
				Clock.HuyLockTypeUI(num46);
				GameCanvas.menu.startAt(myVector, 3);
				break;
			}
			case 40:
			{
				GameCanvas.debug("SA51", 2);
				InfoDlg.hide();
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				MyVector myVector = new MyVector();
				try
				{
					while (true)
					{
						myVector.addElement(new Command(msg.reader().readUTF(), GameCanvas.instance, 88822, null));
					}
				}
				catch (Exception)
				{
				}
				if (Char.getMyChar().npcFocus == null)
				{
					return;
				}
				for (int num79 = 0; num79 < Char.getMyChar().npcFocus.template.menu.Length; num79++)
				{
					string[] array7 = Char.getMyChar().npcFocus.template.menu[num79];
					myVector.addElement(new Command(array7[0], GameCanvas.instance, 88820, array7));
				}
				GameCanvas.menu.startAt(myVector, 3);
				GameCanvas.menu.showbyServer = true;
				break;
			}
			case 109:
			{
				GameCanvas.debug("SA51", 2);
				InfoDlg.hide();
				GameCanvas.clearKeyHold();
				GameCanvas.clearKeyPressed();
				MyVector myVector = new MyVector();
				try
				{
					int num76 = msg.reader().readByte();
					for (int num77 = 0; num77 < num76; num77++)
					{
						string[] array6 = new string[msg.reader().readByte()];
						for (int num78 = 0; num78 < array6.Length; num78++)
						{
							array6[num78] = msg.reader().readUTF();
						}
						myVector.addElement(new Command(array6[0], GameCanvas.instance, 88820, array6));
					}
				}
				catch (Exception)
				{
				}
				if (Char.getMyChar().npcFocus == null)
				{
					return;
				}
				GameCanvas.menu.startAt(myVector, 3);
				break;
			}
			case 47:
			{
				GameCanvas.debug("SA52", 2);
				GameCanvas.taskTick = 150;
				short taskId = msg.reader().readShort();
				sbyte index = msg.reader().readByte();
				string name = msg.reader().readUTF();
				string detail = msg.reader().readUTF();
				string[] array3 = new string[msg.reader().readByte()];
				short[] array4 = new short[array3.Length];
				short count = -1;
				for (int num70 = 0; num70 < array3.Length; num70++)
				{
					string text13 = msg.reader().readUTF();
					array4[num70] = -1;
					if (!text13.Equals(string.Empty))
					{
						array3[num70] = text13;
					}
				}
				try
				{
					count = msg.reader().readShort();
					for (int num71 = 0; num71 < array3.Length; num71++)
					{
						array4[num71] = msg.reader().readShort();
					}
				}
				catch (Exception)
				{
				}
				Char.getMyChar().taskMaint = new Task(taskId, index, name, detail, array3, array4, count);
				Char.getMyChar().callEffTask(21);
				if (Char.getMyChar().npcFocus != null)
				{
					Npc.clearEffTask();
				}
                break;
			}
			case 48:
				GameCanvas.debug("SA53", 2);
				GameCanvas.taskTick = 100;
				Char.getMyChar().taskMaint.index++;
				Char.getMyChar().taskMaint.count = 0;
				if (Char.getMyChar().npcFocus != null && Char.getMyChar().npcFocus.chatPopup != null && Char.getMyChar().taskMaint.index >= 2)
				{
					Char.getMyChar().npcFocus.chatPopup = null;
				}
				if (Char.getMyChar().taskMaint.index >= Char.getMyChar().taskMaint.subNames.Length - 1)
				{
					Char.getMyChar().callEffTask(61);
				}
				else
				{
					Char.getMyChar().callEffTask(21);
				}
				Npc.clearEffTask();
				break;
			case 49:
				GameCanvas.debug("SA54", 2);
				Char.getMyChar().ctaskId++;
				Char.getMyChar().clearTask();
				break;
			case 50:
				GameCanvas.taskTick = 50;
				GameCanvas.debug("SA55", 2);
				Char.getMyChar().taskMaint.count = msg.reader().readShort();
				if (Char.getMyChar().npcFocus != null)
				{
					Npc.clearEffTask();
				}
				break;
			case 93:
			{
				int num9 = msg.reader().readInt();
				GameScr.currentCharViewInfo = new Char();
				if (Char.getMyChar().charID == num9)
				{
					GameScr.currentCharViewInfo = Char.getMyChar();
				}
				else
				{
					Char obj4 = GameScr.findCharInMap(num9);
					if (obj4 == null)
					{
						GameScr.currentCharViewInfo = new Char();
					}
					else
					{
						GameScr.currentCharViewInfo = obj4;
					}
					GameScr.currentCharViewInfo.charID = num9;
					GameScr.currentCharViewInfo.statusMe = 1;
					GameScr.gI().showViewInfo();
				}
				GameScr.currentCharViewInfo.cName = msg.reader().readUTF();
				GameScr.currentCharViewInfo.head = msg.reader().readShort();
				GameScr.currentCharViewInfo.cgender = msg.reader().readByte();
				int num55 = msg.reader().readByte();
				GameScr.currentCharViewInfo.nClass = GameScr.nClasss[num55];
				GameScr.currentCharViewInfo.cPk = msg.reader().readByte();
				GameScr.currentCharViewInfo.cHP = msg.reader().readInt();
				GameScr.currentCharViewInfo.cMaxHP = msg.reader().readInt();
				GameScr.currentCharViewInfo.cMP = msg.reader().readInt();
				GameScr.currentCharViewInfo.cMaxMP = msg.reader().readInt();
				GameScr.currentCharViewInfo.cspeed = msg.reader().readByte();
				GameScr.currentCharViewInfo.cResFire = msg.reader().readShort();
				GameScr.currentCharViewInfo.cResIce = msg.reader().readShort();
				GameScr.currentCharViewInfo.cResWind = msg.reader().readShort();
				GameScr.currentCharViewInfo.cdame = msg.reader().readInt();
				GameScr.currentCharViewInfo.cdameDown = msg.reader().readInt();
				GameScr.currentCharViewInfo.cExactly = msg.reader().readShort();
				GameScr.currentCharViewInfo.cMiss = msg.reader().readShort();
				GameScr.currentCharViewInfo.cFatal = msg.reader().readShort();
				GameScr.currentCharViewInfo.cReactDame = msg.reader().readShort();
				GameScr.currentCharViewInfo.sysUp = msg.reader().readShort();
				GameScr.currentCharViewInfo.sysDown = msg.reader().readShort();
				GameScr.currentCharViewInfo.clevel = msg.reader().readUnsignedByte();
				GameScr.currentCharViewInfo.pointUydanh = msg.reader().readShort();
				GameScr.currentCharViewInfo.cClanName = msg.reader().readUTF();
				if (!GameScr.currentCharViewInfo.cClanName.Equals(string.Empty))
				{
					GameScr.currentCharViewInfo.ctypeClan = msg.reader().readByte();
				}
				GameScr.currentCharViewInfo.pointUydanh = msg.reader().readShort();
				GameScr.currentCharViewInfo.pointNon = msg.reader().readShort();
				GameScr.currentCharViewInfo.pointAo = msg.reader().readShort();
				GameScr.currentCharViewInfo.pointGangtay = msg.reader().readShort();
				GameScr.currentCharViewInfo.pointQuan = msg.reader().readShort();
				GameScr.currentCharViewInfo.pointGiay = msg.reader().readShort();
				GameScr.currentCharViewInfo.pointVukhi = msg.reader().readShort();
				GameScr.currentCharViewInfo.pointLien = msg.reader().readShort();
				GameScr.currentCharViewInfo.pointNhan = msg.reader().readShort();
				GameScr.currentCharViewInfo.pointNgocboi = msg.reader().readShort();
				GameScr.currentCharViewInfo.pointPhu = msg.reader().readShort();
				GameScr.currentCharViewInfo.countFinishDay = msg.reader().readByte();
				GameScr.currentCharViewInfo.countLoopBoos = msg.reader().readByte();
				GameScr.currentCharViewInfo.countPB = msg.reader().readByte();
				GameScr.currentCharViewInfo.limitTiemnangso = msg.reader().readByte();
				GameScr.currentCharViewInfo.limitKynangso = msg.reader().readByte();
				GameScr.currentCharViewInfo.arrItemBody = new Item[48];
				try
				{
					GameScr.currentCharViewInfo.setDefaultPart();
					for (int num56 = 0; num56 < 16; num56++)
					{
						short num57 = msg.reader().readShort();
						if (num57 > -1)
						{
							ItemTemplate itemTemplate = ItemTemplates.get(num57);
							int num8 = itemTemplate.type;
							GameScr.currentCharViewInfo.arrItemBody[num8] = new Item();
							GameScr.currentCharViewInfo.arrItemBody[num8].indexUI = num8;
							GameScr.currentCharViewInfo.arrItemBody[num8].typeUI = 5;
							GameScr.currentCharViewInfo.arrItemBody[num8].template = itemTemplate;
							GameScr.currentCharViewInfo.arrItemBody[num8].isLock = true;
							GameScr.currentCharViewInfo.arrItemBody[num8].upgrade = msg.reader().readByte();
							GameScr.currentCharViewInfo.arrItemBody[num8].sys = msg.reader().readByte();
							switch (num8)
							{
							case 1:
								GameScr.currentCharViewInfo.wp = GameScr.currentCharViewInfo.arrItemBody[num8].template.part;
								break;
							case 2:
								GameScr.currentCharViewInfo.body = GameScr.currentCharViewInfo.arrItemBody[num8].template.part;
								break;
							case 6:
								GameScr.currentCharViewInfo.leg = GameScr.currentCharViewInfo.arrItemBody[num8].template.part;
								break;
							}
						}
					}
				}
				catch (Exception)
				{
				}
				try
				{
					for (int num58 = 0; num58 < 16; num58++)
					{
						short num59 = msg.reader().readShort();
						if (num59 > -1)
						{
							ItemTemplate itemTemplate2 = ItemTemplates.get(num59);
							int num8 = itemTemplate2.type + 16;
							GameScr.currentCharViewInfo.arrItemBody[num8] = new Item();
							GameScr.currentCharViewInfo.arrItemBody[num8].indexUI = num8;
							GameScr.currentCharViewInfo.arrItemBody[num8].typeUI = 5;
							GameScr.currentCharViewInfo.arrItemBody[num8].template = itemTemplate2;
							GameScr.currentCharViewInfo.arrItemBody[num8].isLock = true;
							GameScr.currentCharViewInfo.arrItemBody[num8].upgrade = msg.reader().readByte();
							GameScr.currentCharViewInfo.arrItemBody[num8].sys = msg.reader().readByte();
							switch (num8)
							{
							case 1:
								GameScr.currentCharViewInfo.wp = GameScr.currentCharViewInfo.arrItemBody[num8].template.part;
								break;
							case 2:
								GameScr.currentCharViewInfo.body = GameScr.currentCharViewInfo.arrItemBody[num8].template.part;
								break;
							case 6:
								GameScr.currentCharViewInfo.leg = GameScr.currentCharViewInfo.arrItemBody[num8].template.part;
								break;
							}
						}
					}
				}
				catch (Exception)
				{
				}
				break;
			}
			case 101:
				try
				{
					GameScr.currentCharViewInfo.pointTinhTu = msg.reader().readInt();
					GameScr.currentCharViewInfo.limitPhongLoi = msg.reader().readByte();
					GameScr.currentCharViewInfo.limitBangHoa = msg.reader().readByte();
				}
				catch (Exception)
				{
				}
				break;
			case 42:
				GameCanvas.debug("SA57", 2);
				requestItemInfo(msg);
				break;
			case 94:
				GameCanvas.debug("SA577", 2);
				requestItemPlayer(msg);
				break;
			case 36:
				GameCanvas.debug("SA58", 2);
				GameScr.gI().openUIZone(msg);
				BossScanHelper.OnZoneListReceived(TileMap.mapID, GameScr.gI().zones);
				Clock.HuyLockZone();
				break;
			case 37:
				GameCanvas.debug("SA59", 2);
				GameScr.gI().tradeName = msg.reader().readUTF();
				GameScr.gI().openUITrade();
				break;
			case -15:
			{
				GameCanvas.debug("SA60", 2);
				short num18 = msg.reader().readShort();
				for (int num53 = 0; num53 < GameScr.vItemMap.size(); num53++)
				{
					ItemMap itemMap5 = (ItemMap)GameScr.vItemMap.elementAt(num53);
					if (itemMap5 != null && itemMap5.itemMapID == num18)
					{
						GameScr.vItemMap.removeElementAt(num53);
						ItemMap.d();
						break;
					}
				}
				break;
			}
			case -14:
			{
				GameCanvas.debug("SA61", 2);
				Char.getMyChar().itemFocus = null;
				short num18 = msg.reader().readShort();
				for (int n = 0; n < GameScr.vItemMap.size(); n++)
				{
					ItemMap itemMap3 = (ItemMap)GameScr.vItemMap.elementAt(n);
					if (itemMap3.itemMapID != num18)
					{
						continue;
					}
					itemMap3.setPoint(Char.getMyChar().cx, Char.getMyChar().cy - 10);
					if (itemMap3.template.type == 19)
					{
						num = msg.reader().readInt();
						Char.getMyChar().yen += num;
						if (itemMap3.template.id != 238)
						{
							InfoMe.addInfo(mResources.RECEIVE + " " + num + " " + mResources.YEN);
						}
					}
					else if (itemMap3.template.type == 25 && itemMap3.template.id != 238)
					{
						InfoMe.addInfo(mResources.RECEIVE + " " + itemMap3.template.name, 15, mFont.tahoma_7_yellow);
					}
					ItemMap.d();
					break;
				}
				break;
			}
			case -13:
			{
				GameCanvas.debug("SA62", 2);
				short num18 = msg.reader().readShort();
				for (int m = 0; m < GameScr.vItemMap.size(); m++)
				{
					ItemMap itemMap2 = (ItemMap)GameScr.vItemMap.elementAt(m);
					if (itemMap2 == null || itemMap2.itemMapID != num18)
					{
						continue;
					}
					Char obj4 = GameScr.findCharInMap(msg.reader().readInt());
					if (obj4 == null)
					{
						return;
					}
					itemMap2.setPoint(obj4.cx, obj4.cy - 10);
					if (itemMap2.x < obj4.cx)
					{
						obj4.cdir = -1;
					}
					else if (itemMap2.x > obj4.cx)
					{
						obj4.cdir = 1;
					}
					ItemMap.d();
					break;
				}
				break;
			}
			case -12:
			{
				GameCanvas.debug("SA63", 2);
				int num8 = msg.reader().readByte();
				GameScr.vItemMap.addElement(new ItemMap(msg.reader().readShort(), Char.getMyChar().arrItemBag[num8].template.id, Char.getMyChar().cx, Char.getMyChar().cy, msg.reader().readShort(), msg.reader().readShort()));
				Char.getMyChar().arrItemBag[num8] = null;
				break;
			}
			case 6:
			{
				GameCanvas.debug("SA6333", 2);
				ItemMap itemMap = new ItemMap(msg.reader().readShort(), msg.reader().readShort(), msg.reader().readShort(), msg.reader().readShort());
				sbyte[] array = NinjaUtil.readByteArray_Int(msg);
				if (array != null && array.Length > 0)
				{
					itemMap.imgCaptcha = new MyImage();
					itemMap.imgCaptcha.img = createImage(array);
				}
				GameScr.vItemMap.addElement(itemMap);
				break;
			}
			case 7:
				GameCanvas.debug("SA633355", 2);
				Char.getMyChar().arrItemBag[msg.reader().readByte()].quantity = msg.reader().readInt();
				break;
			case 75:
			{
				GameCanvas.debug("SA6333e55", 2);
				BuNhin buNhin = new BuNhin(msg.reader().readUTF(), msg.reader().readShort(), msg.reader().readShort());
				GameScr.vBuNhin.addElement(buNhin);
				ServerEffect.addServerEffect(60, buNhin.x, buNhin.y, 1);
				break;
			}
			case 76:
			{
				GameCanvas.debug("SA6333e155", 2);
				int iD = msg.reader().readUnsignedByte();
				Mob mob2 = Mob.get_Mob(iD);
				if (mob2 != null)
				{
					BuNhin buNhin = GameScr.findBuNhinInMap(msg.reader().readShort());
					if (buNhin == null)
					{
						return;
					}
					short idSkill_atk = msg.reader().readShort();
					sbyte typeAtk = msg.reader().readByte();
					sbyte typeTool = msg.reader().readByte();
					mob2.setAttack(buNhin);
					mob2.setTypeAtk(idSkill_atk, typeAtk, typeTool);
				}
				break;
			}
			case 77:
			{
				GameCanvas.debug("SA6333e255", 2);
				BuNhin buNhin = (BuNhin)GameScr.vBuNhin.elementAt(msg.reader().readShort());
				if (buNhin != null)
				{
					GameScr.vBuNhin.removeElement(buNhin);
					ServerEffect.addServerEffect(60, buNhin.x, buNhin.y, 1);
				}
				break;
			}
			case -6:
			{
				GameCanvas.debug("SA64", 2);
				Char obj4 = GameScr.findCharInMap(msg.reader().readInt());
				if (obj4 == null)
				{
					return;
				}
				GameScr.vItemMap.addElement(new ItemMap(msg.reader().readShort(), msg.reader().readShort(), obj4.cx, obj4.cy, msg.reader().readShort(), msg.reader().readShort()));
				break;
			}
			case -16:
				GameCanvas.debug("SA65", 2);
				Char.isLockKey = true;
				Char.ischangingMap = true;
				global::Functions.Auto.CaveFarmPort.Local.LeavingMap();
				Mob.vEggMonter.removeAllElements();
				if (!Main.isPC)
				{
					GameCanvas.startWaitDlgIpad(mResources.PLEASEWAIT, true);
				}
				GameScr.gI().timeStartMap = 0;
				GameScr.gI().timeLengthMap = 0;
				Char.getMyChar().mobFocus = null;
				Char.getMyChar().npcFocus = null;
				Char.getMyChar().charFocus = null;
				Char.getMyChar().itemFocus = null;
				Char.getMyChar().focus.removeAllElements();
				Char.getMyChar().testCharId = -9999;
				Char.getMyChar().killCharId = -9999;
				GameScr.resetAllvector();
				GameCanvas.resetBg();
				if (GameScr.vParty.size() <= 1)
				{
					GameScr.vParty.removeAllElements();
				}
				GameScr.gI().resetButton();
				GameScr.gI().center = null;
				break;
			case 30:
			{
				sbyte b11 = msg.reader().readByte();
				GameScr.svTitle = string.Empty;
				GameScr.svAction = string.Empty;
				try
				{
					GameScr.svTitle = msg.reader().readUTF();
					GameScr.svAction = msg.reader().readUTF();
				}
				catch (Exception)
				{
				}
				GameScr.gI().doOpenUI(b11);
				break;
			}
			case 38:
			{
				GameCanvas.debug("SA67", 2);
				int num93 = msg.reader().readShort();
                        string text;
				for (int num97 = 0; num97 < GameScr.vNpc.size(); num97++)
				{
					Npc npc2 = (Npc)GameScr.vNpc.elementAt(num97);
					if (npc2 != null && npc2.template.npcTemplateId == num93 && npc2.Equals(Char.getMyChar().npcFocus))
					{
						ChatPopup.addChatPopupMultiLine(text = msg.reader().readUTF(), 1000, npc2);
                                if (npc2.template.npcTemplateId != 0)
                                {
                                    if (npc2.template.npcTemplateId == 5)
                                    {
                                        if (!text.Equals("Tốt lắm, ngươi đã chọn nơi này làm nơi trở về khi bị trọng thương"))
                                        {
                                            return;
                                        }
                                        return;
                                    }

                                    if (npc2.template.npcTemplateId != 25)
                                    {
                                        return;
                                    }

                                    if (Handle.T is AutoNVHN)
                                    {
                                        AutoNVHN.checkText(text);
                                    }
                                    else if (text.Equals("Hôm nay con đã làm hết nhiệm vụ ta giao. Hãy quay lại vào ngày hôm sau."))
                                    {

                                        return;
                                    }

                                    return;
                                }
						break;
					}
				}
				break;
			}
			case 39:
			{
				GameCanvas.debug("SA68", 2);
				int num93 = msg.reader().readShort();
				for (int num94 = 0; num94 < GameScr.vNpc.size(); num94++)
				{
					Npc npc = (Npc)GameScr.vNpc.elementAt(num94);
					if (npc != null && npc.template.npcTemplateId == num93 && npc.Equals(Char.getMyChar().npcFocus))
					{
						ChatPopup.addChatPopup(msg.reader().readUTF(), 1000, npc);
						string[] array9 = new string[msg.reader().readByte()];
						for (int num95 = 0; num95 < array9.Length; num95++)
						{
							array9[num95] = msg.reader().readUTF();
						}
						GameScr.gI().createMenu(array9, npc);
						break;
					}
				}
				break;
			}
			case 31:
			{
				GameCanvas.debug("SA69", 2);
				long boxHeaderValue = msg.reader().readLong();
				if (GameScr.svTitle != null && GameScr.svTitle.Length > 0)
				{
					GameScr.virtualBoxBalance = boxHeaderValue;
				}
				else
				{
					Char.getMyChar().xuInBox = boxHeaderValue;
				}
				Char.getMyChar().arrItemBox = new Item[msg.reader().readUnsignedByte()];
				for (int num91 = 0; num91 < Char.getMyChar().arrItemBox.Length; num91++)
				{
					short num92 = msg.reader().readShort();
					if (num92 != -1)
					{
						Char.getMyChar().arrItemBox[num91] = new Item();
						Char.getMyChar().arrItemBox[num91].typeUI = 4;
						Char.getMyChar().arrItemBox[num91].indexUI = num91;
						Char.getMyChar().arrItemBox[num91].template = ItemTemplates.get(num92);
						Char.getMyChar().arrItemBox[num91].isLock = msg.reader().readBoolean();
						if (Char.getMyChar().arrItemBox[num91].isTypeBody() || Char.getMyChar().arrItemBox[num91].isTypeNgocKham())
						{
							Char.getMyChar().arrItemBox[num91].upgrade = msg.reader().readByte();
						}
						Char.getMyChar().arrItemBox[num91].isExpires = msg.reader().readBoolean();
						Char.getMyChar().arrItemBox[num91].quantity = msg.reader().readInt();
					}
				}
				if (GameScr.isPaintBox && Char.getMyChar().arrItemBox != null)
				{
					if (GameScr.indexSelect < 0 || GameScr.indexSelect >= Char.getMyChar().arrItemBox.Length
						|| Char.getMyChar().arrItemBox[GameScr.indexSelect] == null)
					{
						GameScr.indexSelect = 0;
					}
				}
				break;
			}
			case 13:
				GameCanvas.debug("SA70", 2);
				Char.getMyChar().xu = msg.reader().readLong();
				Char.getMyChar().yen = msg.reader().readLong();
				Char.getMyChar().luong = msg.reader().readLong();
				GameCanvas.endDlg();
				break;
			case 33:
			{
				GameCanvas.debug("SA72", 2);
				sbyte b2 = msg.reader().readByte();
				if (b2 == 14)
				{
					GameScr.arrItemStore = new Item[msg.reader().readByte()];
					for (int num19 = 0; num19 < GameScr.arrItemStore.Length; num19++)
					{
						GameScr.arrItemStore[num19] = new Item();
						GameScr.arrItemStore[num19].typeUI = 14;
						GameScr.arrItemStore[num19].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemStore[num19].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 15)
				{
					GameScr.arrItemBook = new Item[msg.reader().readByte()];
					for (int num20 = 0; num20 < GameScr.arrItemBook.Length; num20++)
					{
						GameScr.arrItemBook[num20] = new Item();
						GameScr.arrItemBook[num20].typeUI = 15;
						GameScr.arrItemBook[num20].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemBook[num20].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 32)
				{
					GameScr.arrItemFashion = new Item[msg.reader().readByte()];
					for (int num21 = 0; num21 < GameScr.arrItemFashion.Length; num21++)
					{
						GameScr.arrItemFashion[num21] = new Item();
						GameScr.arrItemFashion[num21].typeUI = 32;
						GameScr.arrItemFashion[num21].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemFashion[num21].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 34)
				{
					GameScr.arrItemClanShop = new Item[msg.reader().readByte()];
					for (int num22 = 0; num22 < GameScr.arrItemClanShop.Length; num22++)
					{
						GameScr.arrItemClanShop[num22] = new Item();
						GameScr.arrItemClanShop[num22].typeUI = 34;
						GameScr.arrItemClanShop[num22].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemClanShop[num22].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 35)
				{
					GameScr.arrItemElites = new Item[msg.reader().readByte()];
					for (int num23 = 0; num23 < GameScr.arrItemElites.Length; num23++)
					{
						GameScr.arrItemElites[num23] = new Item();
						GameScr.arrItemElites[num23].typeUI = 35;
						GameScr.arrItemElites[num23].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemElites[num23].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 20)
				{
					GameScr.arrItemNonNam = new Item[msg.reader().readByte()];
					for (int num24 = 0; num24 < GameScr.arrItemNonNam.Length; num24++)
					{
						GameScr.arrItemNonNam[num24] = new Item();
						GameScr.arrItemNonNam[num24].typeUI = b2;
						GameScr.arrItemNonNam[num24].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemNonNam[num24].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 21)
				{
					GameScr.arrItemNonNu = new Item[msg.reader().readByte()];
					for (int num25 = 0; num25 < GameScr.arrItemNonNu.Length; num25++)
					{
						GameScr.arrItemNonNu[num25] = new Item();
						GameScr.arrItemNonNu[num25].typeUI = b2;
						GameScr.arrItemNonNu[num25].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemNonNu[num25].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 22)
				{
					GameScr.arrItemAoNam = new Item[msg.reader().readByte()];
					for (int num26 = 0; num26 < GameScr.arrItemAoNam.Length; num26++)
					{
						GameScr.arrItemAoNam[num26] = new Item();
						GameScr.arrItemAoNam[num26].typeUI = b2;
						GameScr.arrItemAoNam[num26].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemAoNam[num26].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 23)
				{
					GameScr.arrItemAoNu = new Item[msg.reader().readByte()];
					for (int num27 = 0; num27 < GameScr.arrItemAoNu.Length; num27++)
					{
						GameScr.arrItemAoNu[num27] = new Item();
						GameScr.arrItemAoNu[num27].typeUI = b2;
						GameScr.arrItemAoNu[num27].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemAoNu[num27].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 24)
				{
					GameScr.arrItemGangTayNam = new Item[msg.reader().readByte()];
					for (int num28 = 0; num28 < GameScr.arrItemGangTayNam.Length; num28++)
					{
						GameScr.arrItemGangTayNam[num28] = new Item();
						GameScr.arrItemGangTayNam[num28].typeUI = b2;
						GameScr.arrItemGangTayNam[num28].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemGangTayNam[num28].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 25)
				{
					GameScr.arrItemGangTayNu = new Item[msg.reader().readByte()];
					for (int num29 = 0; num29 < GameScr.arrItemGangTayNu.Length; num29++)
					{
						GameScr.arrItemGangTayNu[num29] = new Item();
						GameScr.arrItemGangTayNu[num29].typeUI = b2;
						GameScr.arrItemGangTayNu[num29].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemGangTayNu[num29].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 26)
				{
					GameScr.arrItemQuanNam = new Item[msg.reader().readByte()];
					for (int num30 = 0; num30 < GameScr.arrItemQuanNam.Length; num30++)
					{
						GameScr.arrItemQuanNam[num30] = new Item();
						GameScr.arrItemQuanNam[num30].typeUI = b2;
						GameScr.arrItemQuanNam[num30].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemQuanNam[num30].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 27)
				{
					GameScr.arrItemQuanNu = new Item[msg.reader().readByte()];
					for (int num31 = 0; num31 < GameScr.arrItemQuanNu.Length; num31++)
					{
						GameScr.arrItemQuanNu[num31] = new Item();
						GameScr.arrItemQuanNu[num31].typeUI = b2;
						GameScr.arrItemQuanNu[num31].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemQuanNu[num31].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 28)
				{
					GameScr.arrItemGiayNam = new Item[msg.reader().readByte()];
					for (int num32 = 0; num32 < GameScr.arrItemGiayNam.Length; num32++)
					{
						GameScr.arrItemGiayNam[num32] = new Item();
						GameScr.arrItemGiayNam[num32].typeUI = b2;
						GameScr.arrItemGiayNam[num32].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemGiayNam[num32].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 29)
				{
					GameScr.arrItemGiayNu = new Item[msg.reader().readByte()];
					for (int num33 = 0; num33 < GameScr.arrItemGiayNu.Length; num33++)
					{
						GameScr.arrItemGiayNu[num33] = new Item();
						GameScr.arrItemGiayNu[num33].typeUI = b2;
						GameScr.arrItemGiayNu[num33].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemGiayNu[num33].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 16)
				{
					GameScr.arrItemLien = new Item[msg.reader().readByte()];
					for (int num34 = 0; num34 < GameScr.arrItemLien.Length; num34++)
					{
						GameScr.arrItemLien[num34] = new Item();
						GameScr.arrItemLien[num34].typeUI = b2;
						GameScr.arrItemLien[num34].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemLien[num34].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 17)
				{
					GameScr.arrItemNhan = new Item[msg.reader().readByte()];
					for (int num35 = 0; num35 < GameScr.arrItemNhan.Length; num35++)
					{
						GameScr.arrItemNhan[num35] = new Item();
						GameScr.arrItemNhan[num35].typeUI = b2;
						GameScr.arrItemNhan[num35].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemNhan[num35].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 18)
				{
					GameScr.arrItemNgocBoi = new Item[msg.reader().readByte()];
					for (int num36 = 0; num36 < GameScr.arrItemNgocBoi.Length; num36++)
					{
						GameScr.arrItemNgocBoi[num36] = new Item();
						GameScr.arrItemNgocBoi[num36].typeUI = b2;
						GameScr.arrItemNgocBoi[num36].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemNgocBoi[num36].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 19)
				{
					GameScr.arrItemPhu = new Item[msg.reader().readByte()];
					for (int num37 = 0; num37 < GameScr.arrItemPhu.Length; num37++)
					{
						GameScr.arrItemPhu[num37] = new Item();
						GameScr.arrItemPhu[num37].typeUI = b2;
						GameScr.arrItemPhu[num37].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemPhu[num37].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 2)
				{
					GameScr.arrItemWeapon = new Item[msg.reader().readByte()];
					for (int num38 = 0; num38 < GameScr.arrItemWeapon.Length; num38++)
					{
						GameScr.arrItemWeapon[num38] = new Item();
						GameScr.arrItemWeapon[num38].typeUI = b2;
						GameScr.arrItemWeapon[num38].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemWeapon[num38].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 6)
				{
					GameScr.arrItemStack = new Item[msg.reader().readByte()];
					for (int num39 = 0; num39 < GameScr.arrItemStack.Length; num39++)
					{
						GameScr.arrItemStack[num39] = new Item();
						GameScr.arrItemStack[num39].typeUI = b2;
						GameScr.arrItemStack[num39].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemStack[num39].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 7)
				{
					GameScr.arrItemStackLock = new Item[msg.reader().readByte()];
					for (int num40 = 0; num40 < GameScr.arrItemStackLock.Length; num40++)
					{
						GameScr.arrItemStackLock[num40] = new Item();
						GameScr.arrItemStackLock[num40].typeUI = b2;
						GameScr.arrItemStackLock[num40].isLock = true;
						GameScr.arrItemStackLock[num40].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemStackLock[num40].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 8)
				{
					GameScr.arrItemGrocery = new Item[msg.reader().readByte()];
					for (int num41 = 0; num41 < GameScr.arrItemGrocery.Length; num41++)
					{
						GameScr.arrItemGrocery[num41] = new Item();
						GameScr.arrItemGrocery[num41].typeUI = b2;
						GameScr.arrItemGrocery[num41].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemGrocery[num41].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				else if (b2 == 9)
				{
					GameScr.arrItemGroceryLock = new Item[msg.reader().readByte()];
					for (int num42 = 0; num42 < GameScr.arrItemGroceryLock.Length; num42++)
					{
						GameScr.arrItemGroceryLock[num42] = new Item();
						GameScr.arrItemGroceryLock[num42].typeUI = b2;
						GameScr.arrItemGroceryLock[num42].isLock = true;
						GameScr.arrItemGroceryLock[num42].indexUI = msg.reader().readUnsignedByte();
						GameScr.arrItemGroceryLock[num42].template = ItemTemplates.get(msg.reader().readShort());
					}
				}
				break;
			}
			case 103:
			{
				// Shinwa/gian hàng: server trả về tab đang xem trước, nhưng doOpenUI(37)
				// gọi resetButton() nên sẽ reset indexMenu về 0 nếu set trực tiếp trước đó.
				// Lưu tab + data vào biến tạm, mở UI xong mới gán lại để bấm Nón/Vũ khí/...
				// không bị quay về tab Đá.
				int auctionTab = msg.reader().readByte();
				ItemStands[] auctionItems = new ItemStands[msg.reader().readInt()];
				for (int l = 0; l < auctionItems.Length; l++)
				{
					auctionItems[l] = new ItemStands();
					auctionItems[l].item = new Item();
					auctionItems[l].item.itemId = msg.reader().readInt();
					auctionItems[l].timeStart = (int)(mSystem.getCurrentTimeMillis() / 1000);
					auctionItems[l].timeEnd = msg.reader().readInt();
					auctionItems[l].item.quantity = msg.reader().readInt();
					auctionItems[l].seller = msg.reader().readUTF();
					auctionItems[l].price = msg.reader().readLong();
					auctionItems[l].item.template = ItemTemplates.get(msg.reader().readShort());
				}
				GameScr.gI().doOpenUI(37);
				GameScr.indexMenu = auctionTab;
				GameScr.arrItemStands = auctionItems;
				GameScr.indexSelect = -1;
				GameScr.indexRow = -1;
				GameScr.scrMain.clear();
				GameScr.gI().updateCommandForUI();
				break;
			}
			case 104:
				viewItemAuction(msg);
				break;
			case 102:
			{
				GameCanvas.debug("SA74565", 2);
				Item item = Char.getMyChar().arrItemBag[msg.reader().readByte()];
				if (item != null)
				{
					GameScr.itemSell = item;
				}
				Char.getMyChar().xu = msg.reader().readLong();
				if (GameScr.itemSell != null)
				{
					if (GameScr.itemSell.template.type == 16)
					{
						GameScr.hpPotion -= GameScr.itemSell.quantity;
					}
					if (GameScr.itemSell.template.type == 17)
					{
						GameScr.mpPotion -= GameScr.itemSell.quantity;
					}
					Char.getMyChar().arrItemBag[GameScr.itemSell.indexUI] = null;
					GameScr.itemSell = null;
					GameScr.gI().resetButton();
					InfoMe.addInfo(mResources.SALE_INFO);
				}
				GameCanvas.endDlg();
				break;
			}
			case 14:
			{
				int bagIdx = msg.reader().readUnsignedByte();
				Char.getMyChar().yen = msg.reader().readLong();
				int num4 = 0;
				try
				{
					num4 = msg.reader().readInt();
				}
				catch (Exception)
				{
					num4 = 1;
				}
				Item[] bagArr = Char.getMyChar().arrItemBag;
				Item item = (bagArr != null && bagIdx >= 0 && bagIdx < bagArr.Length) ? bagArr[bagIdx] : null;
				if (item != null)
				{
					item.quantity -= num4;
					if (item.template != null && item.template.type == 16)
					{
						GameScr.hpPotion -= num4;
					}
					if (item.template != null && item.template.type == 17)
					{
						GameScr.mpPotion -= num4;
					}
					if (item.quantity <= 0)
					{
						bagArr[bagIdx] = null;
					}
				}
				if (GameScr.isPaintInfoMe)
				{
					GameScr.gI().setLCR();
				}
				else if (GameScr.gI().isPaintUI())
				{
					GameScr.gI().left = (GameScr.gI().center = null);
					GameScr.gI().updateCommandForUI();
				}
				global::Functions.Auto.Handle.OnAutoSellSuccess();
				if (GameCanvas.msgdlg != null && GameCanvas.currentDialog == GameCanvas.msgdlg && (GameCanvas.msgdlg.isWait || (GameCanvas.msgdlg.left == null && GameCanvas.msgdlg.center == null && GameCanvas.msgdlg.right == null)))
				{
					GameCanvas.endDlg();
				}
				break;
			}
			case -18:
				GameCanvas.isLoading = true;
				GameScr.resetAllvector();
				TileMap.vGo.removeAllElements();
				TileMap.mapID = msg.reader().readUnsignedByte();
				TileMap.tileID = msg.reader().readByte();
				TileMap.bgID = msg.reader().readByte();
				TileMap.typeMap = msg.reader().readByte();
				TileMap.mapName = msg.reader().readUTF();
				TileMap.zoneID = msg.reader().readByte();
				try
				{
					throw new Exception("GKK: load terrain from server"); // GKK-PATCH
				}
				catch (Exception)
				{
					Out.println("load map from server: " + TileMap.mapID);
					Service.gI().requestMaptemplate(TileMap.mapID);
					messWait = msg;
					return;
				}
				Resources.UnloadUnusedAssets();
				GC.Collect();
				loadInfoMap(msg);
				if (Char.getMyChar().mobMe != null)
				{
					Char.getMyChar().mobMe.x = Char.getMyChar().cx;
					Char.getMyChar().mobMe.y = Char.getMyChar().cy - 40;
				}
				break;
			case 4:
			{
				GameCanvas.debug("SA76", 2);
				Char obj4 = GameScr.findCharInMap(msg.reader().readInt());
				if (obj4 == null)
				{
					return;
				}
				GameCanvas.debug("SA76v1", 2);
				if ((TileMap.tileTypeAtPixel(obj4.cx, obj4.cy) & TileMap.T_TOP) == TileMap.T_TOP)
				{
					obj4.setSkillPaint(GameScr.sks[msg.reader().readByte()], 0);
				}
				else
				{
					obj4.setSkillPaint(GameScr.sks[msg.reader().readByte()], 1);
				}
				if (obj4.isWolf)
				{
					obj4.isWolf = false;
					obj4.timeSummon = mSystem.currentTimeMillis();
					if (obj4.vitaWolf >= 500)
					{
						ServerEffect.addServerEffect(60, obj4, 1);
					}
				}
				if (obj4.isMoto)
				{
					obj4.isMoto = false;
					obj4.isMotoBehind = true;
				}
				GameCanvas.debug("SA76v2", 2);
				int num46 = msg.reader().readByte();
				obj4.attMobs = new Mob[num46];
				for (int num87 = 0; num87 < obj4.attMobs.Length; num87++)
				{
					int iD = msg.reader().readUnsignedByte();
					mob = Mob.get_Mob(iD);
					obj4.attMobs[num87] = mob;
					if (num87 == 0)
					{
						if (obj4.cx <= mob.x)
						{
							obj4.cdir = 1;
						}
						else
						{
							obj4.cdir = -1;
						}
					}
				}
				GameCanvas.debug("SA76v3", 2);
				obj4.mobFocus = obj4.attMobs[0];
				Char[] array5 = new Char[10];
				int num75 = 0;
				try
				{
					for (num75 = 0; num75 < array5.Length; num75++)
					{
						int num9 = msg.reader().readInt();
						Char obj9 = (array5[num75] = ((num9 != Char.getMyChar().charID) ? GameScr.findCharInMap(num9) : Char.getMyChar()));
						if (num75 == 0)
						{
							if (obj4.cx <= obj9.cx)
							{
								obj4.cdir = 1;
							}
							else
							{
								obj4.cdir = -1;
							}
						}
					}
				}
				catch (Exception)
				{
				}
				GameCanvas.debug("SA76v4", 2);
				if (num75 > 0)
				{
					obj4.attChars = new Char[num75];
					for (num75 = 0; num75 < obj4.attChars.Length; num75++)
					{
						obj4.attChars[num75] = array5[num75];
					}
					obj4.charFocus = obj4.attChars[0];
				}
				GameCanvas.debug("SA76v5", 2);
				break;
			}
			case 60:
			{
				GameCanvas.debug("SA769991", 2);
				Char obj4 = GameScr.findCharInMap(msg.reader().readInt());
				if (obj4 == null)
				{
					return;
				}
				sbyte b8 = msg.reader().readByte();
				int sType60 = ((TileMap.tileTypeAtPixel(obj4.cx, obj4.cy) & TileMap.T_TOP) == TileMap.T_TOP) ? 0 : 1;
				if (GameScr.sks != null && b8 >= 0 && b8 < GameScr.sks.Length && GameScr.sks[b8] != null)
				{
					obj4.setSkillPaint(GameScr.sks[b8], sType60);
				}
				if (Mob.interestChar != null && Mob.interestChar.myskill != null && Mob.interestChar.myskill.template != null)
				{
					Mob.interestChar.myskill.template.id = b8;
				}
				GameCanvas.debug("SA769991v2", 2);
				if (obj4.isWolf)
				{
					obj4.isWolf = false;
					obj4.timeSummon = mSystem.currentTimeMillis();
					if (obj4.vitaWolf >= 500)
					{
						ServerEffect.addServerEffect(60, obj4, 1);
					}
				}
				if (obj4.isMoto)
				{
					obj4.isMoto = false;
					obj4.isMotoBehind = true;
					ServerEffect.addServerEffect(60, obj4, 1);
				}
				Mob[] array8 = new Mob[10];
				int num75 = 0;
				try
				{
					for (int mIdx = 0; mIdx < array8.Length; mIdx++)
					{
						if (msg.reader().available() <= 0)
						{
							break;
						}
						int iD = msg.reader().readUnsignedByte();
						mob = Mob.get_Mob(iD);
						if (mob == null)
						{
							continue;
						}
						array8[num75] = mob;
						if (num75 == 0)
						{
							if (obj4.cx <= mob.x)
							{
								obj4.cdir = 1;
							}
							else
							{
								obj4.cdir = -1;
							}
						}
						num75++;
					}
				}
				catch (Exception)
				{
					Out.println("bi vang ra");
				}
				GameCanvas.debug("SA769992", 2);
				if (num75 > 0)
				{
					obj4.attMobs = new Mob[num75];
					for (int mCopy = 0; mCopy < obj4.attMobs.Length; mCopy++)
					{
						obj4.attMobs[mCopy] = array8[mCopy];
					}
					obj4.mobFocus = obj4.attMobs[0];
				}
				break;
			}
			case 61:
			{
				GameCanvas.debug("SA7666", 2);
				Char obj4 = GameScr.findCharInMap(msg.reader().readInt());
				if (obj4 == null)
				{
					return;
				}
				if ((TileMap.tileTypeAtPixel(obj4.cx, obj4.cy) & TileMap.T_TOP) == TileMap.T_TOP)
				{
					sbyte b8 = msg.reader().readByte();
					obj4.setSkillPaint(GameScr.sks[b8], 0);
				}
				else
				{
					sbyte b8 = msg.reader().readByte();
					obj4.setSkillPaint(GameScr.sks[b8], 1);
				}
				if (obj4.isWolf)
				{
					obj4.isWolf = false;
					obj4.timeSummon = mSystem.getCurrentTimeMillis();
					if (obj4.vitaWolf >= 500)
					{
						ServerEffect.addServerEffect(60, obj4, 1);
					}
				}
				if (obj4.isMoto)
				{
					obj4.isMoto = false;
					obj4.isMotoBehind = true;
					ServerEffect.addServerEffect(60, obj4, 1);
				}
				Char[] array5 = new Char[10];
				int num75 = 0;
				try
				{
					for (num75 = 0; num75 < array5.Length; num75++)
					{
						int num9 = msg.reader().readInt();
						Char obj8 = (array5[num75] = ((num9 != Char.getMyChar().charID) ? GameScr.findCharInMap(num9) : Char.getMyChar()));
						if (num75 == 0)
						{
							if (obj4.cx <= obj8.cx)
							{
								obj4.cdir = 1;
							}
							else
							{
								obj4.cdir = -1;
							}
						}
					}
				}
				catch (Exception)
				{
				}
				GameCanvas.debug("SA7666x7", 2);
				if (num75 > 0)
				{
					obj4.attChars = new Char[num75];
					for (num75 = 0; num75 < obj4.attChars.Length; num75++)
					{
						obj4.attChars[num75] = array5[num75];
					}
					obj4.charFocus = obj4.attChars[0];
				}
				break;
			}
			case -8:
			{
				GameCanvas.debug("SA77", 22);
				long num73 = msg.reader().readLong();
				Char.getMyChar().yen += num73;
				GameScr.gI().yenTemp = num73;
				GameScr.startFlyText((num73 <= 0L) ? (string.Empty + num73) : ("+" + num73), Char.getMyChar().cx, Char.getMyChar().cy - Char.getMyChar().ch - 10, 0, -2, mFont.YELLOW);
				break;
			}
			case 95:
			{
				GameCanvas.debug("SA77", 22);
				long num72 = msg.reader().readLong();
				Char.getMyChar().xu += num72;
				GameScr.startFlyText((num72 <= 0L) ? (string.Empty + num72) : ("+" + num72), Char.getMyChar().cx, Char.getMyChar().cy - Char.getMyChar().ch - 10, 0, -2, mFont.YELLOW);
				break;
			}
			case 96:
				GameCanvas.debug("SA77a", 22);
				Char.getMyChar().taskOrders.addElement(new TaskOrder(msg.reader().readByte(), msg.reader().readInt(), msg.reader().readInt(), msg.reader().readUTF(), msg.reader().readUTF(), msg.reader().readUnsignedByte(), msg.reader().readUnsignedByte()));
				Char.getMyChar().callEffTask(21);
				 Clock.CancelLock();
				break;
			case 97:
			{
				sbyte b7 = msg.reader().readByte();
				for (int num69 = 0; num69 < Char.getMyChar().taskOrders.size(); num69++)
				{
					TaskOrder taskOrder2 = (TaskOrder)Char.getMyChar().taskOrders.elementAt(num69);
					if (taskOrder2 != null && taskOrder2.taskId == b7)
					{
						taskOrder2.count = msg.reader().readInt();
						if (taskOrder2.count == taskOrder2.maxCount)
						{
							Char.getMyChar().callEffTask(61);
						}
                                if (taskOrder2.taskId == 0)
                                {
                                    AutoNVHN.start = true;
                                }
						break;
					}
				}
				break;
			}
			case 98:
			{
				sbyte b7 = msg.reader().readByte();
				for (int num67 = 0; num67 < Char.getMyChar().taskOrders.size(); num67++)
				{
					TaskOrder taskOrder = (TaskOrder)Char.getMyChar().taskOrders.elementAt(num67);
					if (taskOrder != null && taskOrder.taskId == b7)
					{
						Char.getMyChar().taskOrders.removeElementAt(num67);
						break;
					}
				}
				Char.getMyChar().callEffTask(21);
				break;
			}
			case -7:
			{
				GameCanvas.debug("SA77", 222);
				long exchXu = msg.reader().readLong();
				Char.getMyChar().xu += exchXu;
				Char.getMyChar().yen -= exchXu;
				GameScr.startFlyText("+" + exchXu, Char.getMyChar().cx, Char.getMyChar().cy - Char.getMyChar().ch - 10, 0, -2, mFont.YELLOW);
				break;
			}
			case 5:
			{
				GameCanvas.debug("SA78", 2);
				long num66 = msg.reader().readLong();
				Char.getMyChar().cExpDown = 0L;
				Char.getMyChar().cEXP += num66;
				int clevel = Char.getMyChar().clevel;
				GameScr.setLevel_Exp(Char.getMyChar().cEXP, true);
				if (clevel != Char.getMyChar().clevel)
				{
					ServerEffect.addServerEffect(58, Char.getMyChar(), 1);
				}
				GameScr.startFlyText("+" + num66, Char.getMyChar().cx, Char.getMyChar().cy - Char.getMyChar().ch, 0, -2, mFont.GREEN);
				if (num66 >= 1000000)
				{
					InfoMe.addInfo(mResources.RECEIVE + " " + num66 + " " + mResources.EXP, 20, mFont.tahoma_7_yellow);
				}
				break;
			}
			case 71:
			{
				long num66 = msg.reader().readLong();
				Char.getMyChar().cExpDown -= num66;
				GameScr.startFlyText("+" + num66, Char.getMyChar().cx, Char.getMyChar().cy - Char.getMyChar().ch, 0, -2, mFont.GREEN);
				break;
			}
			case 116:
			{
				int charId4 = msg.reader().readInt();
				Char obj4 = GameScr.findCharInMap(charId4);
				if (obj4 != null)
				{
					readCharInfo(obj4, msg);
				}
				break;
			}
			case 3:
			{
				GameCanvas.debug("SA79", 2);
				Char obj4 = new Char();
				obj4.charID = msg.reader().readInt();
				if (readCharInfo(obj4, msg))
				{
					GameScr.vCharInMap.addElement(obj4);
				}
				break;
			}
			case 1:
			{
				GameCanvas.debug("SA80", 2);
				int num63 = msg.reader().readInt();
				for (int num65 = 0; num65 < GameScr.vCharInMap.size(); num65++)
				{
					Char obj7 = null;
					try
					{
						obj7 = (Char)GameScr.vCharInMap.elementAt(num65);
					}
					catch (Exception)
					{
					}
					if (obj7 == null)
					{
						break;
					}
					if (obj7.charID == num63)
					{
						GameCanvas.debug("SA8x2y" + num65, 2);
						obj7.cxMoveLast = msg.reader().readShort();
						obj7.cyMoveLast = msg.reader().readShort();
						obj7.moveTo(obj7.cxMoveLast, obj7.cyMoveLast);
						obj7.lastUpdateTime = mSystem.getCurrentTimeMillis();
						break;
					}
				}
				GameCanvas.debug("SA80x3", 2);
				break;
			}
			case 2:
			{
				GameCanvas.debug("SA81", 2);
				int num63 = msg.reader().readInt();
				for (int num64 = 0; num64 < GameScr.vCharInMap.size(); num64++)
				{
					Char obj6 = (Char)GameScr.vCharInMap.elementAt(num64);
					if (obj6 != null && obj6.charID == num63)
					{
						if (!obj6.isInvisible)
						{
							ServerEffect.addServerEffect(60, obj6.cx, obj6.cy, 1);
						}
						GameScr.vCharInMap.removeElementAt(num64);
						Party.clear(num63);
						return;
					}
				}
				break;
			}
			case -5:
				GameCanvas.debug("SA82", 2);
				try
				{
					int iD = msg.reader().readUnsignedByte();
					mob = Mob.get_Mob(iD);
					mob.sys = msg.reader().readByte();
					mob.levelBoss = msg.reader().readByte();
					mob.x = mob.xFirst;
					mob.y = mob.yFirst;
					mob.status = 5;
					mob.injureThenDie = false;
					mob.hp = msg.reader().readLong();
					mob.maxHp = mob.hp;
					if (mob.getTemplate().mobTemplateId == 202)
					{
						ServerEffect.addServerEffect(148, mob.x, mob.y, 0);
					}
					else
					{
						ServerEffect.addServerEffect(60, mob.x, mob.y, 1);
					}
				}
				catch (Exception)
				{
				}
				break;
			case -1:
			{
				GameCanvas.debug("SA83", 2);
				mob = null;
				try
				{
					int iD = msg.reader().readUnsignedByte();
					mob = Mob.get_Mob(iD);
				}
				catch (Exception)
				{
				}
				GameCanvas.debug("SA83v1", 2);
				if (mob == null)
				{
					break;
				}
				mob.hp = msg.reader().readLong();
				long num60 = msg.reader().readLong();
				if (num60 < 0L)
				{
					num60 = System.Math.Abs(num60) + 32767L;
				}
				bool flag = msg.reader().readBoolean();
				try
				{
					if (msg.reader().available() > 0)
					{
						mob.levelBoss = msg.reader().readByte();
					}
					mob.maxHp = msg.reader().readLong();
				}
				catch (Exception)
				{
				}
				if (flag)
				{
					GameScr.startFlyText("-" + num60, mob.x, mob.y - mob.h, 0, -2, mFont.FATAL);
				}
				else
				{
					GameScr.startFlyText("-" + num60, mob.x, mob.y - mob.h, 0, -2, mFont.ORANGE);
				}
				break;
			}
			case 51:
				mob = null;
				try
				{
					int iD = msg.reader().readUnsignedByte();
					mob = Mob.get_Mob(iD);
				}
				catch (Exception)
				{
				}
				if (mob != null)
				{
					mob.hp = msg.reader().readLong();
					GameScr.startFlyText(string.Empty, mob.x, mob.y - mob.h, 0, -2, mFont.MISS);
				}
				break;
			case -4:
				mob = null;
				try
				{
					int iD = msg.reader().readUnsignedByte();
					mob = Mob.get_Mob(iD);
				}
				catch (Exception)
				{
				}
				if (mob == null || mob.status == 0 || mob.status == 0)
				{
					break;
				}
				mob.startDie();
				if (Char.getMyChar() != null && Char.getMyChar().mobFocus == mob)
				{
					Char.getMyChar().mobFocus = null;
				}
				try
				{
					long num54 = msg.reader().readLong();
					if (num54 < 0L)
					{
						num54 = System.Math.Abs(num54) + 32767L;
					}
					if (msg.reader().readBoolean())
					{
						GameScr.startFlyText("-" + num54, mob.x, mob.y - mob.h, 0, -2, mFont.FATAL);
					}
					else
					{
						GameScr.startFlyText("-" + num54, mob.x, mob.y - mob.h, 0, -2, mFont.ORANGE);
					}
					ItemMap itemMap6 = new ItemMap(msg.reader().readShort(), msg.reader().readShort(), mob.x, mob.y, msg.reader().readShort(), msg.reader().readShort());
					GameScr.vItemMap.addElement(itemMap6);
					if (Res.abs(itemMap6.y - Char.getMyChar().cy) < 24 && Res.abs(itemMap6.x - Char.getMyChar().cx) < 24)
					{
						Char.getMyChar().charFocus = null;
					}
				}
				catch (Exception)
				{
				}
				break;
			case 78:
				GameCanvas.debug("SA85", 2);
				mob = null;
				try
				{
					int iD = msg.reader().readUnsignedByte();
					mob = Mob.get_Mob(iD);
				}
				catch (Exception)
				{
				}
				if (mob != null && mob.status != 0 && mob.status != 0)
				{
					mob.status = 0;
					ServerEffect.addServerEffect(60, mob.x, mob.y, 1);
					if (Char.getMyChar() != null && Char.getMyChar().mobFocus == mob)
					{
						Char.getMyChar().mobFocus = null;
					}
					if (msg.reader().available() >= 8)
					{
						ItemMap itemMap4 = new ItemMap(msg.reader().readShort(), msg.reader().readShort(), mob.x, mob.y, msg.reader().readShort(), msg.reader().readShort());
						GameScr.vItemMap.addElement(itemMap4);
						if (Res.abs(itemMap4.y - Char.getMyChar().cy) < 24 && Res.abs(itemMap4.x - Char.getMyChar().cx) < 24)
						{
							Char.getMyChar().charFocus = null;
						}
					}
				}
				break;
			case -3:
				GameCanvas.debug("SA86", 2);
				mob = null;
				try
				{
					int iD = msg.reader().readUnsignedByte();
					mob = Mob.get_Mob(iD);
				}
				catch (Exception)
				{
				}
				if (mob != null)
				{
					int num16 = msg.reader().readInt();
					int num17;
					try
					{
						num17 = msg.reader().readInt();
					}
					catch (Exception)
					{
						num17 = 0;
					}
					if (mob.isBusyAttackSomeOne)
					{
						Char.getMyChar().doInjure(num16, num17, false, -1);
						mob.attackOtherInRange();
					}
					else
					{
						mob.dame = num16;
						mob.dameMp = num17;
						mob.setAttack(Char.getMyChar());
					}
					short idSkill_atk = msg.reader().readShort();
					sbyte typeAtk = msg.reader().readByte();
					sbyte typeTool = msg.reader().readByte();
					mob.setTypeAtk(idSkill_atk, typeAtk, typeTool);
				}
				break;
			case -2:
			{
				GameCanvas.debug("SA87", 2);
				mob = null;
				try
				{
					int iD = msg.reader().readUnsignedByte();
					mob = Mob.get_Mob(iD);
				}
				catch (Exception)
				{
				}
				int charId2 = msg.reader().readInt();
				int num14 = msg.reader().readInt();
				GameCanvas.debug("SA87x1", 2);
				if (mob != null)
				{
					GameCanvas.debug("SA87x2", 2);
					Char obj4 = GameScr.findCharInMap(charId2);
					if (obj4 == null)
					{
						return;
					}
					GameCanvas.debug("SA87x3", 2);
					mob.dame = obj4.cHP - num14;
					obj4.cHpNew = num14;
					GameCanvas.debug("SA87x4", 2);
					try
					{
						obj4.cMP = msg.reader().readInt();
					}
					catch (Exception)
					{
					}
					GameCanvas.debug("SA87x5", 2);
					if (mob.isBusyAttackSomeOne)
					{
						obj4.doInjure(mob.dame, 0, false, -1);
						mob.attackOtherInRange();
					}
					else
					{
						mob.setAttack(obj4);
					}
					short idSkill_atk = msg.reader().readShort();
					sbyte typeAtk = msg.reader().readByte();
					sbyte typeTool = msg.reader().readByte();
					mob.setTypeAtk(idSkill_atk, typeAtk, typeTool);
					GameCanvas.debug("SA87_6", 2);
				}
				break;
			}
			case -11:
				GameCanvas.debug("SA88", 2);
				GameScr.serverReviveLuongCost = -1;
				Char.getMyChar().cPk = msg.reader().readByte();
				Char.getMyChar().waitToDie(msg.reader().readShort(), msg.reader().readShort());
				try
				{
					Char.getMyChar().cEXP = msg.reader().readLong();
					GameScr.setLevel_Exp(Char.getMyChar().cEXP, true);
					if (msg.reader().available() >= 4)
					{
						int srvReviveCost = msg.reader().readInt();
						if (srvReviveCost >= 0)
						{
							GameScr.serverReviveLuongCost = srvReviveCost;
						}
					}
				}
				catch (Exception)
				{
				}
				Char.getMyChar().countKill = 0;
				break;
			case 72:
				GameCanvas.debug("SA88", 2);
				GameScr.serverReviveLuongCost = -1;
				Char.getMyChar().cPk = msg.reader().readByte();
				Char.getMyChar().waitToDie(msg.reader().readShort(), msg.reader().readShort());
				Char.getMyChar().cEXP = GameScr.getMaxExp(Char.getMyChar().clevel - 1);
				Char.getMyChar().cExpDown = msg.reader().readLong();
				GameScr.setLevel_Exp(Char.getMyChar().cEXP, true);
				try
				{
					if (msg.reader().available() >= 4)
					{
						int srvReviveCost2 = msg.reader().readInt();
						if (srvReviveCost2 >= 0)
						{
							GameScr.serverReviveLuongCost = srvReviveCost2;
						}
					}
				}
				catch (Exception)
				{
				}
				break;
			case 0:
			{
				GameCanvas.debug("SA89", 2);
				Char obj4 = GameScr.findCharInMap(msg.reader().readInt());
				if (obj4 == null)
				{
					return;
				}
				obj4.cPk = msg.reader().readByte();
				if (obj4.charID == Char.aCID)
				{
					Char.isAFocusDie = true;
				}
				obj4.waitToDie(msg.reader().readShort(), msg.reader().readShort());
				if (Char.getMyChar().charFocus == obj4)
				{
					Char.getMyChar().charFocus = null;
				}
				break;
			}
			case -10:
				GameCanvas.debug("SA90", 2);
				if (Char.getMyChar().wdx != 0 || Char.getMyChar().wdy != 0)
				{
					Char.getMyChar().cx = Char.getMyChar().wdx;
					Char.getMyChar().cy = Char.getMyChar().wdy;
					Char.getMyChar().wdx = (Char.getMyChar().wdy = 0);
				}
				Char.getMyChar().liveFromDead();
				Char.isLockKey = false;
				break;

			case 25:
			{
				sbyte b = msg.reader().readByte();
				for (int i = 0; i < b; i++)
				{
					int charId = msg.reader().readInt();
					int cx = msg.reader().readShort();
					int cy = msg.reader().readShort();
					int hPShow = msg.reader().readInt();
					Char obj3 = GameScr.findCharInMap(charId);
					if (obj3 != null)
					{
						obj3.cx = cx;
						obj3.cy = cy;
						obj3.cHP = (obj3.HPShow = hPShow);
						obj3.lastUpdateTime = mSystem.getCurrentTimeMillis();
					}
				}
				break;
			}
			case 26:
				Char.getMyChar().countKill = msg.reader().readUnsignedShort();
				Char.getMyChar().countKillMax = msg.reader().readUnsignedShort();
				break;
			case 126:
			{
				int num2 = msg.reader().readByte();
				GameCanvas.endDlg();
				TileMap.HuyLockMap();
				if (num2 == 0)
				{
					GameScr.instance.resetButton();
				}
				break;
			}
			}
			GameCanvas.debug("SA92", 2);
		}
		catch (Exception ex40)
		{
			Out.println("loi tai cmd " + msg.command + " ly do >> " + ex40.ToString());
		}
		finally
		{
			if (msg != null)
			{
				msg.cleanup();
			}
		}
	}
}
