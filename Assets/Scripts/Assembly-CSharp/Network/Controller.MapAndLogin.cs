using Functions;
using Functions.Auto;
using System;
using UnityEngine;

public partial class Controller
{



	public void messageNotMap(Message msg)
	{
		GameCanvas.debug("SA6", 2);
		try
		{
			switch (msg.reader().readByte())
			{
			case -59:
				GameMidlet.instance.CheckPerGPS();
				break;
			case -98:
				Char.getMyChar().clearTask();
				break;
			case -99:
			{
				GameCanvas.input2Dlg.setTitle(mResources.SERI_NUM, mResources.CARD_CODE);
				string info = msg.reader().readUTF();
				GameCanvas.input2Dlg.show(info, new Command(mResources.CLOSE, GameCanvas.instance, 8882, null), new Command(mResources.CHARGE, GameCanvas.instance, 88816, null), TField.INPUT_TYPE_ANY, TField.INPUT_TYPE_NUMERIC);
				break;
			}
			case -97:
			{
				GameCanvas.isLoading = false;
				GameCanvas.endDlg();
				int num5 = msg.reader().readInt();
				GameCanvas.inputDlg.show(mResources.NAME_CHANGE, new Command("OK", GameCanvas.instance, 88829, num5), TField.INPUT_TYPE_ANY);
				break;
			}
			case -115:
			{
				int id = msg.reader().readInt();
				sbyte[] data = NinjaUtil.readByteArray(msg);
				SmallImage.reciveImage(id, data);
				break;
			}
			case -117:
				Char.getMyChar().cPk = msg.reader().readByte();
				Info.addInfo(mResources.PK_NOW + " " + Char.getMyChar().cPk, 15, mFont.tahoma_7_yellow);
				Char.getMyChar().callEffTask(21);
				break;
			case -96:
				Char.getMyChar().cClanName = msg.reader().readUTF();
				Char.getMyChar().ctypeClan = 4;
				Char.getMyChar().luong = msg.reader().readLong();
				Char.getMyChar().callEffTask(21);
				break;
			case -113:
				Out.println("vao REQUEST_CLAN_INFO roi ");
				if (Char.clan == null)
				{
					Char.clan = new Clan();
				}
				Char.clan.name = msg.reader().readUTF();
				Char.clan.main_name = msg.reader().readUTF();
				Char.clan.assist_name = msg.reader().readUTF();
				Char.clan.total = msg.reader().readShort();
				Char.clan.openDun = msg.reader().readByte();
				Char.clan.level = msg.reader().readByte();
				Char.clan.exp = msg.reader().readInt();
				Char.clan.expNext = msg.reader().readInt();
				Char.clan.coin = msg.reader().readInt();
				Char.clan.freeCoin = msg.reader().readInt();
				Char.clan.coinUp = msg.reader().readInt();
				Char.clan.reg_date = msg.reader().readUTF();
				Char.clan.alert = msg.reader().readUTF();
				Char.clan.use_card = msg.reader().readInt();
				Char.clan.itemLevel = msg.reader().readByte();
				break;
			case -93:
			{
				int num = msg.reader().readInt();
				if (num == Char.getMyChar().charID)
				{
					GameScr.vClan.removeAllElements();
					Char.getMyChar().cClanName = string.Empty;
					Char.getMyChar().ctypeClan = -1;
					Char.clan = null;
				}
				else
				{
					GameScr.vClan.removeAllElements();
					Char obj3 = GameScr.findCharInMap(num);
					obj3.cClanName = string.Empty;
					obj3.ctypeClan = -1;
				}
				break;
			}
			case -114:
				if (Char.clan == null)
				{
					Char.clan = new Clan();
				}
				Char.clan.writeLog(msg.reader().readUTF());
				break;
			case -62:
				Char.clan.itemLevel = msg.reader().readByte();
				break;
			case -81:
				Char.pointChienTruong = msg.reader().readShort();
				break;
			case -77:
				TileMap.bgID = msg.reader().readByte();
				GameCanvas.loadBG(TileMap.bgID);
				break;
			case -70:
			{
				string replacement = msg.reader().readUTF();
				GameCanvas.startYesNoDlg(NinjaUtil.replace(mResources.INVITE_TO_CBT, "#", replacement), new Command(mResources.YES, GameCanvas.instance, 88842, null), new Command(mResources.NO, GameCanvas.instance, 8882, null));
				break;
			}
			case -72:
			{
				string[] nextYenValue = new string[9];
				short[] nextCards = new short[9];
				if (GameScr.indexSelect < 0 || GameScr.indexSelect > 8)
				{
					GameScr.indexSelect = (GameScr.indexCard = 0);
				}
				if (GameScr.indexCard < 0 || GameScr.indexCard > 8)
				{
					GameScr.indexCard = GameScr.indexSelect;
				}
				for (int k = 0; k < 9; k++)
				{
					nextCards[k] = msg.reader().readShort();
					nextYenValue[k] = GameScr.gI().YenCards[NinjaUtil.randomNumber(6)];
				}
				GameScr.gI().yenValue = nextYenValue;
				GameScr.arrItemSprin = nextCards;
				GameScr.gI().left = new Command(mResources.CONTINUE, null, 1506, null);
				GameScr.gI().timePoint = mSystem.getCurrentTimeMillis();
				GameScr.gI().numSprinLeft--;
				GameCanvas.endDlg();
				Functions.Auto.AutoLatHinh.OnServerFlipResponse();
				break;
			}
			case -88:
			{
				GameScr.gI().resetButton();
				Item item = Char.getMyChar().arrItemBag[msg.reader().readByte()];
				item.clearExpire();
				item.isLock = true;
				item.upgrade = msg.reader().readByte();
				Item item2 = Char.getMyChar().arrItemBag[msg.reader().readByte()];
				item2.clearExpire();
				item2.isLock = true;
				item2.upgrade = msg.reader().readByte();
				Info.addInfo(mResources.CONVERT_OK, 20, mFont.tahoma_7b_yellow);
				break;
			}
			case -112:
			{
				GameScr.vClan.removeAllElements();
				int num2 = msg.reader().readShort();
				for (int i = 0; i < num2; i++)
				{
					GameScr.vClan.addElement(new Member(msg.reader().readByte(), msg.reader().readByte(), msg.reader().readByte(), msg.reader().readUTF(), msg.reader().readInt(), msg.reader().readBoolean()));
				}
				try
				{
					for (int j = 0; j < num2; j++)
					{
						((Member)GameScr.vClan.elementAt(j)).pointClanWeek = msg.reader().readInt();
					}
				}
				catch (Exception)
				{
				}
				GameScr.gI().sortClan();
				break;
			}
			case -111:
			{
				Char.clan.items = new Item[30];
				int num3 = msg.reader().readByte();
				for (int num15 = 0; num15 < num3; num15++)
				{
					Char.clan.items[num15] = new Item();
					Char.clan.items[num15].typeUI = 39;
					Char.clan.items[num15].indexUI = num15;
					Char.clan.items[num15].quantity = msg.reader().readInt();
					Char.clan.items[num15].template = ItemTemplates.get(msg.reader().readShort());
				}
				GameScr.gI().clearVecThanThu();
				sbyte b3 = msg.reader().readByte();
				for (int num16 = 0; num16 < b3; num16++)
				{
					string name = msg.reader().readUTF();
					short idIconItem = msg.reader().readShort();
					short idThanThu = msg.reader().readShort();
					int num17 = msg.reader().readInt();
					string str_trungno = string.Empty;
					MyVector myVector = new MyVector();
					int curExp = -1;
					int maxExp = -1;
					sbyte b4 = msg.reader().readByte();
					if (num17 >= 0)
					{
						str_trungno = msg.reader().readUTF();
					}
					else
					{
						for (int num18 = 0; num18 < b4; num18++)
						{
							string o = msg.reader().readUTF();
							myVector.addElement(o);
						}
						curExp = msg.reader().readInt();
						maxExp = msg.reader().readInt();
					}
					sbyte stars = msg.reader().readByte();
					GameScr.gI().addInfo_ThanThu(new Clan_ThanThu(name, stars, idIconItem, idThanThu, num17, str_trungno, myVector, curExp, maxExp));
				}
				break;
			}
			case -116:
				Char.getMyChar().xu = msg.reader().readLong();
				Char.clan.coin = msg.reader().readInt();
				break;
			case -90:
				Char.getMyChar().xu = msg.reader().readLong();
				GameScr.gI().resetButton();
				break;
			case -86:
			{
				GameCanvas.endDlg();
				GameScr.gI().resetButton();
				string text86 = msg.reader().readUTF();
				InfoMe.addInfo(text86, 20, mFont.tahoma_7_yellow);
				global::Functions.Auto.Handle.OnAutoUseServerNotice(text86, false);
				global::Functions.Auto.Handle.OnAutoSellServerNotice(text86, false);
				break;
			}
			case -106:
				GameScr.typeActive = msg.reader().readByte();
				Out.println("load Me Active: " + GameScr.typeActive);
				break;
			case -84:
				Char.pointPB = msg.reader().readShort();
				break;
			case -80:
				GameScr.gI().showAlert(mResources.RESULT, msg.reader().readUTF(), false);
				if (msg.reader().readBoolean())
				{
					GameScr.gI().left = new Command(mResources.REWARD, 2000);
				}
				break;
			case -83:
			{
				int num11 = msg.reader().readShort();
				int num12 = msg.reader().readShort();
				int num13 = msg.reader().readByte();
				int num14 = msg.reader().readShort();
				if (num11 == 0)
				{
					GameScr.gI().showAlert(mResources.REVIEW, "          " + mResources.EMPTY_INFO, false);
					break;
				}
				string text = mResources.PROPERTY + ": " + num11 + "\n\n";
				string text2;
				if (num12 == 0)
				{
					text = text + mResources.NOT_FINISH + "\n\n";
				}
				else
				{
					text2 = text;
					text = text2 + mResources.TIME_FINISH + ": " + NinjaUtil.getTime(num12) + "\n\n";
				}
				text2 = text;
				text = text2 + mResources.TEAMWORK + ": " + num13 + "\n\n";
				text2 = text;
				text = text2 + mResources.REWARD + ": " + num14 + " " + mResources.LUCKY_GIFT + "\n\n";
				GameScr.gI().showAlert(mResources.REVIEW, text, false);
				if (num14 > 0)
				{
					GameScr.gI().left = new Command(mResources.REWARD, 1000);
				}
				break;
			}
			case -95:
				if (Char.clan != null)
				{
					Char.clan.alert = msg.reader().readUTF();
				}
				break;
			case -126:
			{
				GameCanvas.debug("SA7", 2);
				int num3 = msg.reader().readByte();
				LoginScr.isLoggingIn = false;
				SelectCharScr.gI().initSelectChar();
				for (sbyte b = 0; b < num3; b++)
				{
					SelectCharScr.gI().gender[b] = msg.reader().readByte();
					SelectCharScr.gI().name[b] = msg.reader().readUTF();
					SelectCharScr.gI().phai[b] = msg.reader().readUTF();
					SelectCharScr.gI().level[b] = msg.reader().readUnsignedByte();
					SelectCharScr.gI().parthead[b] = msg.reader().readShort();
					SelectCharScr.gI().partWp[b] = msg.reader().readShort();
					SelectCharScr.gI().partbody[b] = msg.reader().readShort();
					SelectCharScr.gI().partleg[b] = msg.reader().readShort();
					if (SelectCharScr.gI().partWp[b] == -1)
					{
						SelectCharScr.gI().partWp[b] = 15;
					}
					if (SelectCharScr.gI().partbody[b] == -1)
					{
						if (SelectCharScr.gI().gender[b] == 0)
						{
							SelectCharScr.gI().partbody[b] = 10;
						}
						else
						{
							SelectCharScr.gI().partbody[b] = 1;
						}
					}
					if (SelectCharScr.gI().partleg[b] == -1)
					{
						if (SelectCharScr.gI().gender[b] == 0)
						{
							SelectCharScr.gI().partleg[b] = 9;
						}
						else
						{
							SelectCharScr.gI().partleg[b] = 0;
						}
					}
				}
				SelectCharScr.gI().switchToMe();
				GameCanvas.endDlg();
				Session_ME.huyLock();
				break;
			}
			case -123:
				GameCanvas.debug("SA8", 2);
				GameScr.vsData = msg.reader().readByte();
				GameScr.vsMap = msg.reader().readByte();
				GameScr.vsSkill = msg.reader().readByte();
				GameScr.vsItem = msg.reader().readByte();
				if (GameScr.vsData != GameScr.vcData)
				{
					Service.gI().updateData();
				}
				else
				{
					try
					{
						DataInputStream dataInputStream = new DataInputStream(RMS.loadRMS("data"));
						createData(dataInputStream.r);
					}
					catch (Exception)
					{
						GameScr.vcData = -1;
						Service.gI().updateData();
					}
				}
				if (GameScr.vsMap != GameScr.vcMap)
				{
					Service.gI().updateMap();
				}
				else
				{
					try
					{
						DataInputStream dataInputStream2 = new DataInputStream(RMS.loadRMS("map_v64"));
						createMap(dataInputStream2.r);
					}
					catch (Exception)
					{
						GameScr.vcMap = -1;
						Service.gI().updateMap();
					}
				}
				if (GameScr.vsSkill != GameScr.vcSkill)
				{
					Service.gI().updateSkill();
				}
				else
				{
					try
					{
						DataInputStream dataInputStream3 = new DataInputStream(RMS.loadRMS("skill"));
						createSkill(dataInputStream3.r);
					}
					catch (Exception)
					{
						GameScr.vcSkill = -1;
						Service.gI().updateSkill();
					}
				}
				if (GameScr.vsItem != GameScr.vcItem)
				{
					Service.gI().updateItem();
				}
				else
				{
					try
					{
						DataInputStream dataInputStream4 = new DataInputStream(RMS.loadRMS("item"));
						createItem(dataInputStream4.r);
					}
					catch (Exception)
					{
						GameScr.vcItem = -1;
						Service.gI().updateItem();
					}
				}
				if (GameScr.vsData == GameScr.vcData && GameScr.vsMap == GameScr.vcMap && GameScr.vsSkill == GameScr.vcSkill && GameScr.vsItem == GameScr.vcItem)
				{
					GameScr.gI().readEfect();
					GameScr.gI().readArrow();
					GameScr.gI().readSkill();
					Service.gI().clientOk();
				}
				CharPartInfo.doSetInfo(msg);
				break;
			case -122:
			{
				Out.println("GET UPDATE_DATA " + msg.reader().available() + " sbytes");
				msg.reader().mark(100000);
				createData(msg.reader());
				msg.reader().reset();
				sbyte[] data4 = new sbyte[msg.reader().available()];
				msg.reader().readFully(ref data4);
				RMS.saveRMS("data", data4);
				sbyte[] data5 = new sbyte[1] { GameScr.vcData };
				RMS.saveRMS("dataVersion", data5);
				if (GameScr.vsData == GameScr.vcData && GameScr.vsMap == GameScr.vcMap && GameScr.vsSkill == GameScr.vcSkill && GameScr.vsItem == GameScr.vcItem)
				{
					GameScr.gI().readEfect();
					GameScr.gI().readArrow();
					GameScr.gI().readSkill();
					Service.gI().clientOk();
				}
				break;
			}
			case -121:
			{
				Out.println("GET UPDATE_MAP " + msg.reader().available() + " sbytes");
				msg.reader().mark(100000);
				createMap(msg.reader());
				msg.reader().reset();
				sbyte[] data2 = new sbyte[msg.reader().available()];
				msg.reader().readFully(ref data2);
				RMS.saveRMS("map_v64", data2);
				sbyte[] data3 = new sbyte[1] { GameScr.vcMap };
				RMS.saveRMS("mapVersion", data3);
				if (GameScr.vsData == GameScr.vcData && GameScr.vsMap == GameScr.vcMap && GameScr.vsSkill == GameScr.vcSkill && GameScr.vsItem == GameScr.vcItem)
				{
					GameScr.gI().readEfect();
					GameScr.gI().readArrow();
					GameScr.gI().readSkill();
					Service.gI().clientOk();
				}
				break;
			}
			case -120:
			{
				Out.println("GET UPDATE_SKILL " + msg.reader().available() + " sbytes");
				msg.reader().mark(100000);
				createSkill(msg.reader());
				msg.reader().reset();
				sbyte[] data8 = new sbyte[msg.reader().available()];
				msg.reader().readFully(ref data8);
				if (Char.getMyChar().isHumanz())
				{
					RMS.saveRMS("skill", data8);
				}
				else
				{
					RMS.saveRMS("skillnhanban", data8);
				}
				sbyte[] data9 = new sbyte[1] { GameScr.vcSkill };
				RMS.saveRMS("skillVersion", data9);
				if (GameScr.vsData == GameScr.vcData && GameScr.vsMap == GameScr.vcMap && GameScr.vsSkill == GameScr.vcSkill && GameScr.vsItem == GameScr.vcItem)
				{
					GameScr.gI().readEfect();
					GameScr.gI().readArrow();
					GameScr.gI().readSkill();
					Service.gI().clientOk();
				}
				break;
			}
			case -119:
			{
				Out.println("GET UPDATE_ITEM " + msg.reader().available() + " sbytes");
				msg.reader().mark(100000);
				createItem(msg.reader());
				msg.reader().reset();
				sbyte[] data6 = new sbyte[msg.reader().available()];
				msg.reader().readFully(ref data6);
				RMS.saveRMS("item", data6);
				sbyte[] data7 = new sbyte[1] { GameScr.vcItem };
				RMS.saveRMS("itemVersion", data7);
				if (GameScr.vsData == GameScr.vcData && GameScr.vsMap == GameScr.vcMap && GameScr.vsSkill == GameScr.vcSkill && GameScr.vsItem == GameScr.vcItem)
				{
					GameScr.gI().readEfect();
					GameScr.gI().readArrow();
					GameScr.gI().readSkill();
					Service.gI().clientOk();
				}
				break;
			}
			case -108:
			{
				int num6 = msg.reader().readShort();
				try
				{
					sbyte typeFly = msg.reader().readByte();
					Mob.arrMobTemplate[num6].typeFly = typeFly;
				}
				catch (Exception)
				{
				}
				sbyte b2 = msg.reader().readByte();
				Mob.arrMobTemplate[num6].imgs = new Image[b2];
				if (num6 == 98 || num6 == 99)
				{
					Mob.arrMobTemplate[num6].imgs = new Image[3];
					Image image = createImage(NinjaUtil.readByteArray(msg));
					for (int m = 0; m < Mob.arrMobTemplate[num6].imgs.Length; m++)
					{
						Mob.arrMobTemplate[num6].imgs[m] = image;
					}
				}
				else
				{
					for (int n = 0; n < Mob.arrMobTemplate[num6].imgs.Length; n++)
					{
						sbyte[] arr = NinjaUtil.readByteArray(msg);
						Mob.arrMobTemplate[num6].imgs[n] = createImage(arr);
					}
				}
				if (msg.reader().readBoolean())
				{
					int num3 = msg.reader().readByte();
					Mob.arrMobTemplate[num6].frameBossMove = new sbyte[num3];
					for (int num7 = 0; num7 < num3; num7++)
					{
						Mob.arrMobTemplate[num6].frameBossMove[num7] = msg.reader().readByte();
					}
					num3 = msg.reader().readByte();
					Mob.arrMobTemplate[num6].frameBossAttack = new sbyte[num3][];
					for (int num8 = 0; num8 < num3; num8++)
					{
						Mob.arrMobTemplate[num6].frameBossAttack[num8] = new sbyte[msg.reader().readByte()];
						for (int num9 = 0; num9 < Mob.arrMobTemplate[num6].frameBossAttack[num8].Length; num9++)
						{
							Mob.arrMobTemplate[num6].frameBossAttack[num8][num9] = msg.reader().readByte();
						}
					}
				}
				int num10 = msg.reader().readInt();
				if (num10 > 0)
				{
					if (num6 < 236)
					{
						readDataMobOld(msg, num6);
					}
					else
					{
						readDataMobNew(msg, num6);
					}
				}
				break;
			}
			case -109:
				try
				{
					GameCanvas.isLoading = true;
					TileMap.maps = null;
					TileMap.types = null;
					GameCanvas.debug("SA99", 2);
					TileMap.tmw = msg.reader().readUnsignedByte(); // GKK-PATCH
					TileMap.tmh = msg.reader().readUnsignedByte();
					TileMap.maps = new char[TileMap.tmw * TileMap.tmh];
					for (int l = 0; l < TileMap.maps.Length; l++)
					{
						int num4 = msg.reader().readByte();
						if (num4 < 0)
						{
							num4 += 256;
						}
						TileMap.maps[l] = (char)num4;
					}
					TileMap.types = new int[TileMap.maps.Length];
					msg = messWait;
					loadInfoMap(msg);
				}
				catch (Exception)
				{
					Out.println(" loi tai cmd  " + msg.command);
				}
				msg.cleanup();
				messWait.cleanup();
				msg = (messWait = null);
				break;
			case -107:
				GameCanvas.debug("SA10", 2);
				break;
			case -110:
				GameCanvas.debug("SA11", 2);
				break;
			case -67:
			{
				Mob mob = null;
				try
				{
					int iD = msg.reader().readUnsignedByte();
					mob = Mob.get_Mob(iD);
				}
				catch (Exception)
				{
				}
				if (mob == null)
				{
					break;
				}
				int num = msg.reader().readInt();
				if (num == Char.getMyChar().charID)
				{
					GameScr.vMobSoul.addElement(new MobSoul(mob.x, mob.y, Char.getMyChar()));
					break;
				}
				Char obj2 = GameScr.findCharInMap(num);
				if (obj2 != null)
				{
					GameScr.vMobSoul.addElement(new MobSoul(mob.x, mob.y, obj2));
				}
				break;
			}
			case -66:
			{
				int num = msg.reader().readInt();
				if (Char.getMyChar().charID == num)
				{
					GameScr.vMobSoul.addElement(new MobSoul(Char.getMyChar().cx, Char.getMyChar().cy));
					break;
				}
				Char obj = GameScr.findCharInMap(num);
				if (obj != null)
				{
					GameScr.vMobSoul.addElement(new MobSoul(obj.cx, obj.cy));
				}
				break;
			}
			case -125:
			case -124:
			case -118:
			case -105:
			case -104:
			case -103:
			case -102:
			case -101:
			case -100:
			case -94:
			case -92:
			case -91:
			case -89:
			case -87:
			case -85:
			case -82:
			case -79:
			case -78:
			case -76:
			case -75:
			case -74:
			case -73:
			case -71:
			case -69:
			case -68:
			case -65:
			case -64:
			case -63:
			case -61:
			case -60:
				break;
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			if (msg != null)
			{
				msg.cleanup();
			}
		}
	}

	public void messageSubNew(Message msg)
	{
		try
		{
			sbyte feature = msg.reader().readByte();
			switch (feature) // Feature ID
			{
				case 1: PhucLoi.onMessage(msg); break; // Phúc Lợi  //PhucLoi.cs
				case 2: HoatDong.onMessage(msg); break; // Hoạt Động //HoatDong.cs
				case 3: Ranking.onMessage(msg); break;  // Ranking.cs
				case 4: ClanList.onMessage(msg); break; // Danh sách gia tộc //ClanList.cs
				case 5: DCTK.onMessage(msg); break;     // DCTK.cs
				case Cmd.CURRENCY_ROLE_SYNC_FEATURE: AdminPanel.onCurrencyRoleSyncMessage(msg); break; // Coin, CoinGKK & Admin Sync
				case Cmd.ADMIN_PANEL_FEATURE: AdminPanel.onAdminMessage(msg); break; // Menu Admin APK
				case Cmd.DAME_LOG_FEATURE: DameLogScr.onMessage(msg); break; // Bảng LOG 30 đòn Bù Nhìn Làng Tone
				case Cmd.MAIL_FEATURE: TinNhanMail.onMessage(msg); break; // Hộp thư //TinNhanMail.cs
				case Cmd.OFFLINE_AUTO_FEATURE: OfflineAutoScr.onMessage(msg); break; // Treo OFF //OfflineAutoScr.cs
				case Cmd.EQUIP3_SYNC_FEATURE: onEquip3SyncMessage(msg); break; // Trang bị 3
				case Cmd.FLY_SWORD_FEATURE: FlySwordVisuals.onMessage(msg); break; // Ngự Kiếm Phi Hành
				case Cmd.WORLD_VIP_BOSS_FEATURE: WorldVipBossVisuals.onMessage(msg); break; // Boss Độc Cô Cầu Bại
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			if (msg != null)
			{
				msg.cleanup();
			}
		}
	}

	private static void onEquip3SyncMessage(Message msg)
	{
		try
		{
			sbyte action = msg.reader().readByte();
			int targetCharId = msg.reader().readInt();
			if (action == 3)
			{
				short maskFashion = msg.reader().readShort();
				Char myC = Char.getMyChar();
				if (myC != null && myC.charID == targetCharId)
				{
					myC.equip3MaskFashion = maskFashion;
				}
				if (GameScr.vCharInMap != null)
				{
					for (int i = 0; i < GameScr.vCharInMap.size(); i++)
					{
						Char ch = (Char)GameScr.vCharInMap.elementAt(i);
						if (ch != null && ch.charID == targetCharId)
						{
							ch.equip3MaskFashion = maskFashion;
							break;
						}
					}
				}
				return;
			}
			Char target = (action == 1) ? Char.getMyChar() : GameScr.currentCharViewInfo;
			if (target == null || (action == 2 && target.charID != targetCharId))
			{
				return;
			}
			if (target.arrItemBody == null || target.arrItemBody.Length < 48)
			{
				Item[] expanded = new Item[48];
				if (target.arrItemBody != null)
				{
					int copyLen = Math.Min(target.arrItemBody.Length, 32);
					Array.Copy(target.arrItemBody, 0, expanded, 0, copyLen);
				}
				target.arrItemBody = expanded;
			}
			for (int i = 0; i < 16; i++)
			{
				target.arrItemBody[32 + i] = null;
			}
			for (int i = 0; i < 16; i++)
			{
				short tplId = msg.reader().readShort();
				if (tplId != -1)
				{
					ItemTemplate tpl = ItemTemplates.get(tplId);
					sbyte upgrade = msg.reader().readByte();
					sbyte sys = msg.reader().readByte();
					if (tpl != null && tpl.type >= 0 && tpl.type < 16)
					{
						int slot = 32 + tpl.type;
						Item it = new Item();
						it.indexUI = slot;
						it.typeUI = 5;
						it.template = tpl;
						it.isLock = true;
						it.upgrade = upgrade;
						it.sys = sys;
						target.arrItemBody[slot] = it;
					}
				}
			}
			if (action == 1 && target.arrItemBody[43] == null)
			{
				target.equip3MaskFashion = -1;
			}
		}
		catch (Exception)
		{
		}
	}

	public void messageNotLogin(Message msg)
	{
		try
		{
			switch (msg.reader().readByte())
			{
			case -124:
			{
				string text = msg.reader().readUTF();
				string data = msg.reader().readUTF();
				GameMidlet.sendSMSRe(data, "sms://" + text, new Command(string.Empty, GameCanvas.gI(), 88825, null), new Command(string.Empty, GameCanvas.gI(), 88826, null));
				break;
			}
			case 2:
				RMS.clearRMS();
				break;
			}
		}
		catch (Exception)
		{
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
