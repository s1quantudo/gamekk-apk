using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	public static void load_GameScr()
	{
		GameCanvas.backitem = GameCanvas.loadImage("/Big4");
		GameCanvas.imgPlus12 = GameCanvas.loadImage("/plus12");
		imgEggMonters = GameCanvas.loadImage("/trung1");
		imgSelect = GameCanvas.loadImage("/u/select");
		imgMatcho = GameCanvas.loadImage("/hd/mat");
		imgFiremoto = GameCanvas.loadImage("/hd/lua");
		imgEffMob = GameCanvas.loadImage("/eff/g132");
		imgEffMob1 = GameCanvas.loadImage("/eff/g10");
		imgEffMob2 = GameCanvas.loadImage("/eff/g6");
		imgEffMob3 = GameCanvas.loadImage("/eff/g99");
		imgsmokeFollow = GameCanvas.loadImage("/eff/g9");
		imgTf = GameCanvas.loadImage("/hd/tf");
		imgMenu1 = GameCanvas.loadImage("/hd/btnlBig0");
		imgMenu2 = GameCanvas.loadImage("/hd/btnlBig1");
		imgButton = GameCanvas.loadImage("/hd/button");
		imgButton2 = GameCanvas.loadImage("/hd/button2");
		imgHpp = GameCanvas.loadImage("/hd/hpp");
		imgMpp = GameCanvas.loadImage("/hd/mpp");
		imgRight = GameCanvas.loadImage("/hd/right");
		imgRight2 = GameCanvas.loadImage("/hd/right2");
		imgSkill = GameCanvas.loadImage("/hd/skill");
		imgLbtn = GameCanvas.loadImage("/hd/btnl");
		mScreen.cmdW = imgLbtn.getWidth();
		imgLbtnFocus = GameCanvas.loadImage("/hd/btnlf");
		mScreen.cmdW = imgLbtn.getWidth();
		imgArrow = GameCanvas.loadImage("/hd/arrow");
		imgArrow2 = GameCanvas.loadImage("/hd/arrow2");
		imgChat = GameCanvas.loadImage("/hd/chat");
		imgFocus = GameCanvas.loadImage("/hd/focus");
		imgMenu = GameCanvas.loadImage("/hd/menu");
		imgGridPhucLoi = GameCanvas.loadImage("/hd/btn-phucloi");
		imgGridHoatDong = GameCanvas.loadImage("/hd/btn-hoatdong");
		imgGridDauGia = GameCanvas.loadImage("/hd/daugia");
		imgGridInventory = GameCanvas.loadImage("/hd/btn-inventory");
		imgGridLuckyDraw = GameCanvas.loadImage("/hd/btn-luckyDraw");
		imgGridChest = GameCanvas.loadImage("/hd/btn-chest");
		imgButtonChange = GameCanvas.loadImage("/hd/buttonChange");
		imgButtonChangeF = GameCanvas.loadImage("/hd/buttonChangeF");
		imgBtnRanked = GameCanvas.loadImage("/hd/btn-Ranked");
		imgBtnRankedF = GameCanvas.loadImage("/hd/btn-RankedF");
		imgBtnStore2 = GameCanvas.loadImage("/hd/btn-Store2");
		imgBtnStore2F = GameCanvas.loadImage("/hd/btn-Store2F");
		imgBtnAnvil2 = GameCanvas.loadImage("/hd/btn-anvil2");
		imgBtnAnvil2F = GameCanvas.loadImage("/hd/btn-anvil2F");
		imgBtnFriend2 = GameCanvas.loadImage("/hd/btn-Friend2");
		imgBtnFriend2F = GameCanvas.loadImage("/hd/btn-Friend2F");
		imgBtnClan2 = GameCanvas.loadImage("/hd/btn-Clan2");
		imgBtnClan2F = GameCanvas.loadImage("/hd/btn-Clan2F");
		imgTopBar = GameCanvas.loadImage("/hd/topbar");
		imgMapBorder = GameCanvas.loadImage("/hd/mapborder");
		imgAnalog1 = GameCanvas.loadImage("/hd/analog1");
		imgAnalog2 = GameCanvas.loadImage("/hd/analog2");
		imgbtnlmini = GameCanvas.loadImage("/hd/btnl-mini");
		imgbtnlfmini = GameCanvas.loadImage("/hd/btnlf-mini");
		imgInvArrow  = GameCanvas.loadImage("/hd/inv-arrow");
		imgInvArrowF = GameCanvas.loadImage("/hd/inv-arrow-f");
		imgFlagKey = GameCanvas.loadImage("/hd/flag-key");
		imgJump = GameCanvas.loadImage("/hd/btn-jump");
		imgJumpf = GameCanvas.loadImage("/hd/btn-jumpf");
		imgChatMini = GameCanvas.loadImage("/hd/mini");
		sbyte[] array = RMS.loadRMS("dataVersion");
		sbyte[] array2 = RMS.loadRMS("mapVersion");
		sbyte[] array3 = RMS.loadRMS("skillVersion");
		sbyte[] array4 = RMS.loadRMS("itemVersion");
		if (array != null)
		{
			vcData = array[0];
		}
		if (array2 != null)
		{
			vcMap = array2[0];
		}
		if (array3 != null)
		{
			vcSkill = array3[0];
		}
		if (array4 != null)
		{
			vcItem = array4[0];
		}
		TinNhan.imgClose       = GameCanvas.loadImage("/hd/close-btn");
		TinNhan.imgCloseFocus  = GameCanvas.loadImage("/hd/close-btn-f");
		VoiceChat.imgVoice       = GameCanvas.loadImage("/hd/voice");
		VoiceChat.imgVoicef      = GameCanvas.loadImage("/hd/voicef");
		VoiceChat.imgKeyBoard    = GameCanvas.loadImage("/hd/keyboard");
		VoiceChat.imgKeyBoardf   = GameCanvas.loadImage("/hd/keyboard-f");
		for (int i = 0; i < VoiceChat.imgVoiceLevels.Length; i++)
		{
			VoiceChat.imgVoiceLevels[i] = GameCanvas.loadImage("/hd/mic-" + i);
		}
		TinNhan.imgKhungAvatar = GameCanvas.loadImage("/hd/khung");
		TinNhan.imgChatBubble  = GameCanvas.loadImage("/hd/tf_chat_9slice");
	}

	public static long getMaxExp(int level)
	{
		long num = 0L;
		for (int i = 0; i <= level; i++)
		{
			num += exps[i];
		}
		return num;
	}

	public static void resetAllvector()
	{
		vCharInMap.removeAllElements();
		vItemMap.removeAllElements();
		vMobSoul.removeAllElements();
		Effect2.vEffect2.removeAllElements();
		Effect2.vAnimateEffect.removeAllElements();
		Effect2.vEffect2Outside.removeAllElements();
		vMobAttack.removeAllElements();
		vSet.removeAllElements();
		vMob.removeAllElements();
		vNpc.removeAllElements();
		vBuNhin.removeAllElements();
		Char.getMyChar().vMovePoints.removeAllElements();
		serverReviveLuongCost = -1;
	}

	public void readPart()
	{
		DataInputStream dataInputStream = null;
		try
		{
			dataInputStream = new DataInputStream(RMS.loadRMS("nj_part"));
			int num = dataInputStream.readShort();
			parts = new Part[num];
			for (int i = 0; i < num; i++)
			{
				int type = dataInputStream.readByte();
				parts[i] = new Part(type);
				for (int j = 0; j < parts[i].pi.Length; j++)
				{
					parts[i].pi[j] = new PartImage();
					parts[i].pi[j].id = dataInputStream.readShort();
					parts[i].pi[j].dx = dataInputStream.readByte();
					parts[i].pi[j].dy = dataInputStream.readByte();
				}
			}
		}
		catch (Exception ex)
		{
			Out.println(" loi doc part ");
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			try
			{
				dataInputStream.close();
			}
			catch (Exception ex2)
			{
				Out.println(ex2.Message + ex2.StackTrace);
			}
		}
	}

	public void readEfect()
	{
		DataInputStream dataInputStream = null;
		try
		{
			dataInputStream = new DataInputStream(RMS.loadRMS("nj_effect"));
			int num = dataInputStream.readShort();
			efs = new EffectCharPaint[num];
			for (int i = 0; i < num; i++)
			{
				efs[i] = new EffectCharPaint();
				efs[i].idEf = dataInputStream.readShort();
				efs[i].arrEfInfo = new EffectInfoPaint[dataInputStream.readByte()];
				for (int j = 0; j < efs[i].arrEfInfo.Length; j++)
				{
					efs[i].arrEfInfo[j] = new EffectInfoPaint();
					efs[i].arrEfInfo[j].idImg = dataInputStream.readShort();
					efs[i].arrEfInfo[j].dx = dataInputStream.readByte();
					efs[i].arrEfInfo[j].dy = dataInputStream.readByte();
				}
			}
		}
		catch (Exception ex)
		{
			Out.println("loi doc eff");
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			try
			{
				dataInputStream.close();
			}
			catch (Exception ex2)
			{
				Out.println(ex2.Message + ex2.StackTrace);
			}
		}
	}

	public void readArrow()
	{
		DataInputStream dataInputStream = null;
		try
		{
			dataInputStream = new DataInputStream(RMS.loadRMS("nj_arrow"));
			int num = dataInputStream.readShort();
			arrs = new Arrowpaint[num];
			for (int i = 0; i < num; i++)
			{
				arrs[i] = new Arrowpaint();
				arrs[i].id = dataInputStream.readShort();
				arrs[i].imgId[0] = dataInputStream.readShort();
				arrs[i].imgId[1] = dataInputStream.readShort();
				arrs[i].imgId[2] = dataInputStream.readShort();
			}
		}
		catch (Exception ex)
		{
			Out.println(" loi doc arr");
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			try
			{
				dataInputStream.close();
			}
			catch (Exception ex2)
			{
				Out.println(ex2.Message + ex2.StackTrace);
			}
		}
	}

	public void readSkill()
	{
		DataInputStream dataInputStream = null;
		try
		{
			dataInputStream = new DataInputStream(RMS.loadRMS("nj_skill"));
			int num = dataInputStream.readShort();
			int num2 = 0;
			for (int i = 0; i < nClasss.Length; i++)
			{
				num2 += nClasss[i].skillTemplates.Length;
			}
			sks = new SkillPaint[num2];
			for (int j = 0; j < num; j++)
			{
				short num3 = dataInputStream.readShort();
				sks[num3] = new SkillPaint();
				sks[num3].id = num3;
				sks[num3].effId = dataInputStream.readShort();
				sks[num3].numEff = dataInputStream.readByte();
				sks[num3].skillStand = new SkillInfoPaint[dataInputStream.readByte()];
				for (int k = 0; k < sks[num3].skillStand.Length; k++)
				{
					sks[num3].skillStand[k] = new SkillInfoPaint();
					sks[num3].skillStand[k].status = dataInputStream.readByte();
					sks[num3].skillStand[k].effS0Id = dataInputStream.readShort();
					sks[num3].skillStand[k].e0dx = dataInputStream.readShort();
					sks[num3].skillStand[k].e0dy = dataInputStream.readShort();
					sks[num3].skillStand[k].effS1Id = dataInputStream.readShort();
					sks[num3].skillStand[k].e1dx = dataInputStream.readShort();
					sks[num3].skillStand[k].e1dy = dataInputStream.readShort();
					sks[num3].skillStand[k].effS2Id = dataInputStream.readShort();
					sks[num3].skillStand[k].e2dx = dataInputStream.readShort();
					sks[num3].skillStand[k].e2dy = dataInputStream.readShort();
					sks[num3].skillStand[k].arrowId = dataInputStream.readShort();
					sks[num3].skillStand[k].adx = dataInputStream.readShort();
					sks[num3].skillStand[k].ady = dataInputStream.readShort();
				}
				sks[num3].skillfly = new SkillInfoPaint[dataInputStream.readByte()];
				for (int l = 0; l < sks[num3].skillfly.Length; l++)
				{
					sks[num3].skillfly[l] = new SkillInfoPaint();
					sks[num3].skillfly[l].status = dataInputStream.readByte();
					sks[num3].skillfly[l].effS0Id = dataInputStream.readShort();
					sks[num3].skillfly[l].e0dx = dataInputStream.readShort();
					sks[num3].skillfly[l].e0dy = dataInputStream.readShort();
					sks[num3].skillfly[l].effS1Id = dataInputStream.readShort();
					sks[num3].skillfly[l].e1dx = dataInputStream.readShort();
					sks[num3].skillfly[l].e1dy = dataInputStream.readShort();
					sks[num3].skillfly[l].effS2Id = dataInputStream.readShort();
					sks[num3].skillfly[l].e2dx = dataInputStream.readShort();
					sks[num3].skillfly[l].e2dy = dataInputStream.readShort();
					sks[num3].skillfly[l].arrowId = dataInputStream.readShort();
					sks[num3].skillfly[l].adx = dataInputStream.readShort();
					sks[num3].skillfly[l].ady = dataInputStream.readShort();
				}
			}
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			try
			{
				dataInputStream.close();
			}
			catch (Exception ex2)
			{
				Out.println(ex2.Message + ex2.StackTrace);
			}
		}
	}

	public static long[] getLevelExp(long exp)
	{
		long num = exp;
		int num2 = 0;
		for (num2 = 0; num2 < exps.Length && num >= exps[num2]; num2++)
		{
			num -= exps[num2];
		}
		return new long[2] { num2, num };
	}

	public static void setLevel_Exp(long exp, bool value)
	{
		long[] levelExp = getLevelExp(exp);
		if (value)
		{
			Char.getMyChar().clevel = (int)levelExp[0];
		}
		Char.getMyChar().cExpR = levelExp[1];
	}

	public static GameScr gI()
	{
		if (instance == null)
		{
			instance = new GameScr();
		}
		return instance;
	}

	public static void clearGameScr()
	{
		instance = null;
		arrItemUpPeal = (arrItemUpGrade = (arrItemSplit = (arrItemTradeMe = (arrItemTradeOrder = null))));
		itemUpGrade = (itemSplit = null);
	}

	public void loadGameScr()
	{
		loadSplash();
		loadCmdBar();
		Res.init();
	}

	public void updateTime()
	{
		for (int i = 0; i < VecTime.size(); i++)
		{
			TimecountDown timecountDown = (TimecountDown)VecTime.elementAt(i);
			if (timecountDown != null)
			{
				timecountDown.update();
				if (timecountDown.wantdestroy)
				{
					VecTime.removeElement(timecountDown);
				}
			}
		}
	}

	public override void update()
	{   

        UpdateAkSchedule();

        HutVP();
		AutoLatHinh.Update();
		AutoUpgrade.Update();
		updateLocalAutoUseAndSell();
		updateTime();
		VoiceChat.UpdateAutoPlay();
		bool tabVisible = IsTabVisible();
		if (tabVisible)
		{
			if (scrollChatSummary != null)
			{
				scrollChatSummary.updatecm();
			}
			if (hudCharScroll != null)
			{
				hudCharScroll.updatecm();
			}
		}
		if (isAutoPK)
		{
			if (!_autoPkSyncedOnce && Char.getMyChar() != null)
			{
				int desiredPk = ((autoPkMode == 0) ? 0 : ((autoPkMode == 1) ? Char.PK_NHOM : Char.PK_DOSAT));
				Service.gI().changePk(desiredPk);
				_autoPkSyncedOnce = true;
				
			}
		}
		else
		{ 
			_autoPkSyncedOnce = false;
		}
		if (charcountdonw != null)
		{
			charcountdonw.update();
			if (charcountdonw.WantDestroy)
			{
				charcountdonw = null;
			}
		}
		runArrow++;
		if (runArrow > 3)
		{
			runArrow = 0;
		}
		if (tabVisible)
		{
			updateCamera();
		}
		if (indexMenu == 4 && GameCanvas.isTouch && mScreen.getCmdPointerLast(cmdTrangbi2) && cmdTrangbi2 != null)
		{
			GameCanvas.isPointerJustRelease = false;
			GameCanvas.keyPressedz[5] = false;
			mScreen.keyTouch = -1;
			cmdTrangbi2.performAction();
		}
		if (GameCanvas.gameTick % 200 == 0)
		{
			Char.SetRemove();
		}
		if (tabVisible)
		{
			ChatTextField.gI().update();
			TileMap.updateCmMiniMap();
			GameCanvas.gI().updateBallEffect();
			TileMap.updateMusic();
		}
		if (GameCanvas.isGPRS)
		{
			MyVector myVector = new MyVector();
			long currentTimeMillis = mSystem.getCurrentTimeMillis();
			for (int i = 0; i < vCharInMap.size(); i++)
			{
				Char obj = (Char)vCharInMap.elementAt(i);
				if (obj == null)
				{
					continue;
				}
				obj.update();
				if (obj.isPaint())
				{
					if (obj.isDirtyPostion && currentTimeMillis - obj.lastUpdateTime > 10000 && currentTimeMillis - lastSendUpdatePostion > 10000)
					{
						obj.isDirtyPostion = false;
						obj.lastUpdateTime = currentTimeMillis;
						myVector.addElement(obj);
					}
				}
				else
				{
					obj.lastUpdateTime = currentTimeMillis;
					obj.isDirtyPostion = true;
				}
			}
			if (myVector.size() > 0)
			{
				Service.gI().requestPlayerInfo(myVector);
				lastSendUpdatePostion = currentTimeMillis;
			}
		}
		else
		{
			for (int i = 0; i < vCharInMap.size(); i++)
			{
				Char obj2 = (Char)vCharInMap.elementAt(i);
				if (obj2 != null)
				{
					obj2.update();
				}
			}
		}
		GameCanvas.debug("E5", 0);
		Char.getMyChar().update();
		GameCanvas.debug("E5x", 0);
		for (int i = 0; i < vMob.size(); i++)
		{
			Mob mob = (Mob)vMob.elementAt(i);
			if (mob != null)
			{
				mob.update();
			}
		}
		GameCanvas.debug("E6", 0);
		if (tabVisible || (GameCanvas.gameTick & 3) == 0)
		{
			for (int i = 0; i < vNpc.size(); i++)
			{
				Npc npc = (Npc)vNpc.elementAt(i);
				if (npc != null)
				{
					npc.update();
				}
			}
		}
		GameCanvas.debug("E7", 0);
		if (tabVisible)
		{
			GameCanvas.gI().updateDust();
			GameCanvas.debug("E8", 0);
			updateFlyText();
			updateLanterns();
			updateSplash();
			updateSS();
			GameCanvas.updateBG();
		}
		GameCanvas.debug("E9", 0);
		for (int i = 0; i < vMobAttack.size(); i++)
		{
			MobAttack mobAttack = (MobAttack)vMobAttack.elementAt(i);
			if (mobAttack != null)
			{
				mobAttack.update();
			}
		}
		GameCanvas.debug("E10", 0);
		for (int i = 0; i < vItemMap.size(); i++)
		{
			ItemMap itemMap = (ItemMap)vItemMap.elementAt(i);
			if (itemMap != null)
			{
				itemMap.update();
			}
		}
		if (tabVisible)
		{
			for (int i = 0; i < vMobSoul.size(); i++)
			{
				((MobSoul)vMobSoul.elementAt(i)).update();
			}
			if (tfText != null && tfText.isFocus)
			{
				tfText.update();
			}
			GameCanvas.debug("E11", 0);
			for (int i = 0; i < vSet.size(); i++)
			{
				Set set = (Set)vSet.elementAt(i);
				if (set != null)
				{
					set.update();
				}
			}
		}
		else
		{
			if (vMobSoul.size() > 0)
			{
				vMobSoul.removeAllElements();
			}
			if (vSet.size() > 0)
			{
				vSet.removeAllElements();
			}
		}
		GameCanvas.debug("E12", 0);
		if (tabVisible && (TileMap.tmw * TileMap.sizeMiniMap >= TileMap.wMiniMap || TileMap.tmh * TileMap.sizeMiniMap >= TileMap.hMiniMap) && mSystem.getCurrentTimeMillis() / 100 - TileMap.timeTranMini > 20)
		{
			TileMap.updateMiniMap();
		}
		GameCanvas.debug("E13", 0);
		for (int i = Effect2.vRemoveEffect2.size() - 1; i >= 0; i--)
		{
			Effect2.vEffect2.removeElement(Effect2.vRemoveEffect2.elementAt(i));
			Effect2.vRemoveEffect2.removeElementAt(i);
		}
		for (int i = 0; i < Effect2.vEffect2.size(); i++)
		{
			Effect2 effect = (Effect2)Effect2.vEffect2.elementAt(i);
			if (effect != null)
			{
				effect.update();
			}
		}
		for (int i = 0; i < Effect2.vEffect2Outside.size(); i++)
		{
			Effect2 effect2 = (Effect2)Effect2.vEffect2Outside.elementAt(i);
			if (effect2 != null)
			{
				effect2.update();
			}
		}
		if (tabVisible)
		{
			for (int i = 0; i < Effect2.vAnimateEffect.size(); i++)
			{
				Effect2 effect3 = (Effect2)Effect2.vAnimateEffect.elementAt(i);
				if (effect3 != null)
				{
					effect3.update();
				}
			}
		}
		for (int i = 0; i < Mob.vEggMonter.size(); i++)
		{
			EggMonters eggMonters = (EggMonters)Mob.vEggMonter.elementAt(i);
			if (eggMonters == null)
			{
				continue;
			}
			eggMonters.update();
			if (eggMonters.frame == 6)
			{
				if (EggMonters.ownerEgg != null)
				{
					EggMonters.ownerEgg.status = 5;
				}
				Mob.vEggMonter.removeElementAt(i);
			}
		}
		if (GameCanvas.gameTick % 120 == 0)
		{
			SmallImage.checkTimeUseImg();
		}
		autoFocus();
		Info.update();
		InfoMe.update();
		if (currentCharViewInfo != null && currentCharViewInfo.charID != Char.getMyChar().charID)
		{
			currentCharViewInfo.update();
		}
		if (isPaintRankedList)
		{
			indexSize = 40;
		}
		else
		{
			indexSize = 28;
		}
		if (GameCanvas.gameTick % 120 == 0)
		{
			EffectAuto.checkTimeUseImg();
			EffectAuto.checkTimeUseData();
		}
		if (GameCanvas.isKiemduyet_info)
		{
			GameCanvas.regScr.switchToMe();
		}
	}

	public void perform(int idAction, object p)
	{
		if (idAction == 9999)
		{
			GameCanvas.instance.resetToLoginScr();
		}
		if (idAction == 11087)
		{
			GameScr.gI().doOpenUI(40);
			_autoTabIndex = 2;
		}
	}

	public void showViewInfo()
	{
		setLCR();
		indexMenu = 3;
		isPaintInfoMe = true;
		setPopupSize(FRAME_L_W, FRAME_L_H);
		right = cmdCloseAll;
	}

	private void domenuPrivateLock()
	{
		MyVector myVector = new MyVector();
		if (typeActive == 0)
		{
			myVector.addElement(new Command(mResources.ENABLE, 11000671));
		}
		else if (typeActive == 1)
		{
			myVector.addElement(new Command(mResources.UNLOCK, 11000672));
		}
		if (typeActive == 1 || typeActive == 2)
		{
			myVector.addElement(new Command(mResources.CANCEL_PRIVATE_PROTECT, 11000674));
			myVector.addElement(new Command(mResources.CHANGE_PRIVATE_PASS, 11000673));
		}
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void actBagSplitItem()
	{
		if (Char.getMyChar().arrItemBag[indexSelect] != null && Char.getMyChar().arrItemBag[indexSelect].quantity > 1)
		{
			GameCanvas.inputDlg.show(mResources.INPUT_NUMSPLIT, new Command("OK", GameCanvas.instance, 88835, indexSelect + string.Empty), TField.INPUT_TYPE_NUMERIC);
		}
	}

	private void domenuTeamLeft()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.CREATE_TEAM, 110471));
		myVector.addElement(new Command(mResources.ACTIONS[4], 1100061));
		GameCanvas.menu.startAt(myVector, 0);
	}

	private void domenuFriendLeft()
	{
		MyVector myVector = new MyVector();
		myVector.addElement(new Command(mResources.ADDNEW, 110441));
		myVector.addElement(new Command(mResources.CLAN_MENU[0] + ": " + ((!isViewClanMemOnline) ? mResources.ON : mResources.OFF), 140071));
		GameCanvas.menu.startAt(myVector, 0);
	}
}
