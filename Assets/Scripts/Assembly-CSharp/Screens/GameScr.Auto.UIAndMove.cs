using Functions;
using Functions.Auto;
using System;
using System.Threading;
using System.Text;
using UnityEngine;

public partial class GameScr
{

	private void autoFocus()
	{
		if (cLastFocusID >= 0 && vCharInMap.size() > 0)
		{
			int indexChar = Char.getIndexChar(cLastFocusID);
			if (indexChar >= 0 && indexChar < vCharInMap.size())
			{
				Char obj = (Char)vCharInMap.elementAt(indexChar);
				if (obj != null && Char.isCharInScreen(obj) && !obj.isNhanbanz())
				{
					Char.getMyChar().mobFocus = null;
					Char.getMyChar().deFocusNPC();
					Char.getMyChar().itemFocus = null;
					Char.isManualFocus = true;
					Char.getMyChar().charFocus = obj;
				}
			}
			else
			{
				cLastFocusID = -1;
				Char.getMyChar().charFocus = null;
			}
		}
		else
		{
			cLastFocusID = -1;
		}
	}

	public void setCharJumpAtt()
	{
		Char.getMyChar().cvy = ((!Char.getMyChar().canJumpHigh) ? (-8) : (-10));
		Char.getMyChar().statusMe = 3;
		Char.getMyChar().cp1 = 0;
	}

	public void setCharJump(int cvx)
	{
		Char.getMyChar().cvy = ((!Char.getMyChar().canJumpHigh) ? (-8) : (-10));
		Char.getMyChar().cvx = cvx;
		Char.getMyChar().statusMe = 3;
		Char.getMyChar().cp1 = 0;
	}

	public void updateOpen()
	{
		if (isstarOpen)
		{
			if (moveUp > -3)
			{
				moveUp -= 4;
			}
			else
			{
				moveUp = -2;
			}
			if (moveDow < GameCanvas.h + 3)
			{
				moveDow += 4;
			}
			else
			{
				moveDow = GameCanvas.h + 2;
			}
			if (moveUp <= -2 && moveDow >= GameCanvas.h + 2)
			{
				isstarOpen = false;
			}
		}
	}
	public static void HutVP()
	{
		if (!HutVatPham || Char.isNoAutoPickBossZone())
		{
			return;
		}
		try
		{
			long now = mSystem.currentTimeMillis();
			if (now - thoigian <= 600)
			{
				return;
			}
			thoigian = now;
			Char myChar = Char.getMyChar();
			if (myChar == null || Char.isANoPick || (!Char.isAPickYen && !Char.isAPickNL))
			{
				return;
			}
			bool bagFull = gI().isBagFull();
			for (int i = 0; i < vItemMap.size(); i++)
			{
				ItemMap itemMap = (ItemMap)vItemMap.elementAt(i);
				if (itemMap == null || itemMap.template == null || itemMap.status == 2 || (itemMap.isWait && !itemMap.isNoMyItem()))
				{
					continue;
				}
				if (bagFull && itemMap.template.type != Item.TYPE_MONEY)
				{
					continue;
				}
				if (!Char.shouldPickItemMap(itemMap))
				{
					continue;
				}
				int dx = itemMap.x - myChar.cx;
				int dy = itemMap.y - myChar.cy;
				if (dx * dx + dy * dy <= 70 * 70)
				{
					Service.gI().pickItem(itemMap.itemMapID);
				}
			}
		}
		catch (Exception)
		{
		}
	}
    public static void TuDanhNguoi()
    {
        try
        {
            MyVector myVector = new MyVector();
            myVector.addElement(Char.getMyChar().charFocus);
            Service.gI().sendPlayerAttack(new MyVector(), myVector, 2);
        }
        catch
        {
        }
    }

    public static void TuDanhQuai()
    {
        TryTuDanhQuai();
    }

    private static bool TryTuDanhQuai()
    {
        try
        {
            Char actor = Char.getMyChar();
            Skill skill = actor.myskill;
            Mob focus = actor.mobFocus;
            MyVector mobs = vMob;
            int map = TileMap.mapID;
            int zone = TileMap.zoneID;
            if (skill == null || skill.template == null || skill.maxFight <= 0 || skill.dx <= 0 || mobs == null ||
                Char.ischangingMap || GameCanvas.isLoading)
                return false;

            bool IsCurrentLiveMob(Mob mob)
            {
                // +60 encodes unsigned byte slots; 127 resolves to the server's own summoned mob.
                if (mob == null || mob.hp <= 0 || mob.status == 0 || mob.status == 1 ||
                    mob.mobId < 0 || mob.mobId > byte.MaxValue || mob.mobId == 127 ||
                    !global::System.Object.ReferenceEquals(Mob.get_Mob(mob.mobId), mob))
                    return false;

                int id = mob.templateId;
                int faction = actor.cTypePk;
                return !(faction == Char.PK_PHE1 && (id == 97 || id == 98 || id == 167 || id == 200) ||
                    faction == Char.PK_PHE2 && (id == 96 || id == 99 || id == 166 || id == 199) ||
                    faction == Char.PK_PHE3 && id == 198);
            }

            bool WithinPrimaryRange(Mob mob)
            {
                // Preserve the original AK primary-target X range and guard vertical distance to prevent firing across floors.
                return IsCurrentLiveMob(mob)
                    && global::System.Math.Abs((long)mob.x - actor.cx) < skill.dx * 1.5
                    && global::System.Math.Abs((long)mob.y - actor.cy) <= skill.dy + 120;
            }

            if (!WithinPrimaryRange(focus)) return false;

            int maxTargets = global::System.Math.Min(skill.maxFight, (int)byte.MaxValue);
            MyVector targets = new MyVector();
            targets.addElement(focus);

            if (maxTargets > 1)
            {
                int skillId = skill.template.id;
                bool usesFullVerticalRange = (actor.nClass != null && actor.isUseLongRangeWeapon()) ||
                    skillId == 24 || skillId == 40 || skillId == 42;

                bool IsInExtraRange(Mob mob)
                {
                    // Native setAttack group around focus plus the existing native player/skill range.
                    return global::System.Math.Abs((long)mob.x - focus.x) <= 100 &&
                        global::System.Math.Abs((long)mob.y - focus.y) <= 50 &&
                        global::System.Math.Abs((long)mob.x - actor.cx) <= skill.dx &&
                        global::System.Math.Abs((long)mob.y - actor.cy) <= skill.dy &&
                        (usesFullVerticalRange || (long)mob.y - actor.cy <= 10);
                }

                var usedSlots = new global::System.Collections.Generic.HashSet<short> { focus.mobId };
                for (int i = 0; i < mobs.size() && targets.size() < maxTargets; i++)
                {
                    Mob candidate = mobs.elementAt(i) as Mob;
                    if (candidate != null && !usedSlots.Contains(candidate.mobId) &&
                        IsInExtraRange(candidate) && IsCurrentLiveMob(candidate) && usedSlots.Add(candidate.mobId))
                        targets.addElement(candidate);
                }
                // Focus and other actors can move; an extra no longer eligible is not sent.
                for (int i = targets.size() - 1; i > 0; i--)
                {
                    Mob candidate = targets.elementAt(i) as Mob;
                    if (!IsCurrentLiveMob(candidate) || !IsInExtraRange(candidate))
                        targets.removeElementAt(i);
                }
            }

            if (map != TileMap.mapID || zone != TileMap.zoneID || Char.ischangingMap || GameCanvas.isLoading ||
                !global::System.Object.ReferenceEquals(mobs, vMob) ||
                !global::System.Object.ReferenceEquals(actor, Char.getMyChar()) ||
                !global::System.Object.ReferenceEquals(skill, actor.myskill) ||
                !global::System.Object.ReferenceEquals(focus, actor.mobFocus) || !WithinPrimaryRange(focus))
                return false;

            return Service.gI().TrySendPlayerAttack(targets, new MyVector(), 1);
        }
        catch
        {
            return false;
        }
    }

    private static long AkMonotonicMs()
    {
        return (long)(global::System.Diagnostics.Stopwatch.GetTimestamp() * (1000.0 / global::System.Diagnostics.Stopwatch.Frequency));
    }

    private static void UpdateAkSchedule()
    {
        if (!isTudanh || !Session_ME.connected || Char.ischangingMap || GameCanvas.isLoading)
        {
            // Invalidate the pending check, not the previous attack cooldown.
            akObservedActor = null;
            akNextCheckMs = 0;
            return;
        }
        Char actor = Char.getMyChar();
        if (actor == null) return;
        if (!global::System.Object.ReferenceEquals(akObservedActor, actor)
            || akObservedMap != TileMap.mapID || akObservedZone != TileMap.zoneID)
        {
            akObservedActor = actor;
            akObservedMap = TileMap.mapID;
            akObservedZone = TileMap.zoneID;
            akNextCheckMs = 0;
        }
        long now = AkMonotonicMs();
        if (now < akNextCheckMs) return;
        akNextCheckMs = now + 50;
        TuDanh();
    }

    private static void RememberAkAttack(long now, long delay)
    {
        akLastAttackMs = now;
        akLastDelayMs = delay;
        akNextCheckMs = now + delay;
    }

    private static bool IsLocalAkCommand(string value)
    {
        if (string.IsNullOrEmpty(value)) return false;
        string trimmed = value.Trim();
        int nameLength = 0;
        while (nameLength < trimmed.Length)
        {
            char c = trimmed[nameLength];
            if (c == ' ' || (c >= '0' && c <= '9')) break;
            nameLength++;
        }
        // Same command-word boundary and culture used by Handle.ChatMod.
        return nameLength == 2 && trimmed.Substring(0, nameLength).ToLower().Equals("ak");
    }

    //public static bool isTudanh;
        // Hidden background tabs are never painted, and the skill animation only advances in paint
    // (indexSkill++). Without this, the first AK attack leaves skillPaint set forever and
    // AK stops as soon as the user switches to another tab.
    private static bool AkSkillPaintBusy(Char me)
    {
        if (me.skillPaint == null) return false;
        if (global::MultiTabManager.currentTab == global::GameContext.Current.TabId) return true;
        return !me.ClearHiddenAkVisual();
    }

    public static void TuDanh()
    {
        Char me = Char.getMyChar();
        if (!isTudanh || !Session_ME.connected || Char.ischangingMap || GameCanvas.isLoading
            || me == null || me.myskill == null || me.cHP <= 0 || me.statusMe == 14 || me.statusMe == 5
            || me.isLockAttack || Char.isLockKey || InfoDlg.isLock || me.isBlinking || AkSkillPaintBusy(me))
        {
            return;
        }
        Skill myskill = me.myskill;
        long now = AkMonotonicMs();
        // Legacy elapsed > coolDown + 100, converted to an inclusive integer deadline.
        long minimumDelay = global::System.Math.Max(0L, (long)myskill.coolDown) + 101L;
        if (akLastAttackMs >= 0)
        {
            long eligibleAt = akLastAttackMs + global::System.Math.Max(akLastDelayMs, minimumDelay);
            if (now < eligibleAt)
            {
                akNextCheckMs = eligibleAt;
                return;
            }
        }
        // Do not undercut a skill just used through manual input or another local path.
        long lastSkillUse = myskill.lastTimeUseThisSkill;
        long manualAge = mSystem.currentTimeMillis() - lastSkillUse;
        if (lastSkillUse > 0 && manualAge >= 0 && manualAge < minimumDelay) return;
        {
            if (me.mobFocus != null && me.mobFocus.hp > 0 && me.mobFocus.status != 0 && me.mobFocus.status != 1 && global::System.Object.ReferenceEquals(Mob.get_Mob(me.mobFocus.mobId), me.mobFocus) && (double)Math.abs(me.mobFocus.x - me.cx) < (double)myskill.dx * 1.5 && Math.abs(me.mobFocus.y - me.cy) <= myskill.dy + 120)
            {
                RememberAkAttack(now, minimumDelay);
                bool attackQueued = TryTuDanhQuai();
                if (!Auto.Actions.HideSkill)
                {
                    if (attackQueued) myskill.PaintAfterQueuedAkAttack();
                    else myskill.Paint();
                }
                else
                {
                    myskill.lastTimeUseThisSkill = mSystem.currentTimeMillis();
                    myskill.paintCanNotUseSkill = true;
                }
                TimeAk = mSystem.currentTimeMillis();
            }
            else if (me.charFocus != null && me.isMeCanAttackOtherPlayer(me.charFocus) && (double)Math.abs(me.charFocus.cx - me.cx) < (double)myskill.dx * 1.5)
            {
                RememberAkAttack(now, minimumDelay);
                TuDanhNguoi();
                if (!Auto.Actions.HideSkill)
                {
                    myskill.Paint();
                }
                else
                {
                    myskill.lastTimeUseThisSkill = mSystem.currentTimeMillis();
                    myskill.paintCanNotUseSkill = true;
                }
                TimeAk = mSystem.currentTimeMillis();
            }
        }
    }

	private void paintOcdMiniBtn(mGraphics g, string text, int x, int y, int w, int h, bool accentGold)
	{
		g.fillRoundRectAlpha(x, y, w, h, 6, accentGold ? 0x3D2B12 : 0x1A2940, 0.96f);
		g.setColor(accentGold ? 0xE8BC58 : 0x8FA9C8);
		g.drawRoundRect(x, y, w, h, 6, 6);
		mFont f = accentGold ? mFont.tahoma_7b_yellow : mFont.tahoma_7_white;
		f.drawStringVCenter(g, text, x + w / 2, y, h, mFont.CENTER);
	}

	private void paintUIAutoPortrait(mGraphics g, int boxX, int boxY, int boxW, int boxH)
	{
		int rowCount = (_autoTabIndex == 0) ? 21 : ((_autoTabIndex == 1) ? 12 : ((_autoTabIndex == 2) ? 6 : 7));
		scrMain.setStyle(rowCount, PORTRAIT_AUTO_ROW_STEP, boxX + 1, boxY + 1, boxW - 2, boxH - 2, true, 1);
		scrMain.setClip(g, boxX + 1, boxY + 1, boxW - 2, boxH - 2);

		int lx = boxX + 8;
		int rightEdge = boxX + boxW - 8;
		int y0 = boxY + 6;
		int hitW = System.Math.Max(110, rightEdge - lx - 48);

		if (_autoTabIndex == 0)
		{
			indexRowMax = -1;
			paintCheckBoxAt(g, "Âm thanh", Sound.isSound, string.Empty, lx, y0 + 0 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Chế độ đêm", isNightMode, string.Empty, lx, y0 + 1 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Giảm đồ họa", GameCanvas.lowGraphic, string.Empty, lx, y0 + 2 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Tốc độ game", isGameSpeed, gameSpeedValue + string.Empty, lx, y0 + 3 * PORTRAIT_AUTO_ROW_STEP, rightEdge - lx - 32, 32);

			int yJoy = y0 + 4 * PORTRAIT_AUTO_ROW_STEP;
			paintCheckBoxAt(g, "Hiển thị joystick", !isTouchKey, string.Empty, lx, yJoy, rightEdge - lx - 46, 25);
			if (!Main.isPC)
			{
				paintOcdMiniBtn(g, "Chỉnh", rightEdge - 42, yJoy - 1, 42, 16, true);
			}

			paintCheckBoxAt(g, "Voice riêng", isVoicePrivate, string.Empty, lx, y0 + 5 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Voice công cộng", isVoicePublic, string.Empty, lx, y0 + 6 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Voice thế giới", isVoiceWorld, string.Empty, lx, y0 + 7 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);

			int yPk = y0 + 8 * PORTRAIT_AUTO_ROW_STEP;
			bool pkHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(lx, yPk - 2, 110, 18);
			GameCanvas.paintz.paintCheckPass(g, lx + 2, yPk + 2, isAutoPK, pkHold);
			(isAutoPK ? mFont.tahoma_7_white : mFont.tahoma_7_silver).drawString(g, "Auto PK", lx + 18, yPk, 0);
			if (isAutoPK)
			{
				string[] modes = new string[] { "T.Thường", "T.Phe", "T.Đ.Sát" };
				int modeIdx = (autoPkMode >= 0 && autoPkMode < modes.Length) ? autoPkMode : 0;
				paintOcdMiniBtn(g, modes[modeIdx], rightEdge - 56, yPk - 1, 56, 16, false);
			}

			paintCheckBoxAt(g, "Bật nhân vật", nhanvat, string.Empty, lx, y0 + 9 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "SP next map", true, spNextMap + string.Empty, lx, y0 + 10 * PORTRAIT_AUTO_ROW_STEP, rightEdge - lx - 38, 38);

			paintCheckBoxAt(g, "Ẩn người chơi", isHidePlayer, string.Empty, lx, y0 + 11 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ẩn tin nhắn", !isPaintChatSummary, string.Empty, lx, y0 + 12 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ẩn VK thời trang", isHideWeaponFashion, string.Empty, lx, y0 + 13 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ẩn mặt nạ", isHideMask, string.Empty, lx, y0 + 14 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ẩn trang phục", isHideFashion, string.Empty, lx, y0 + 15 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ẩn thú cưỡi", isHideMount, string.Empty, lx, y0 + 16 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Tắt thanh thông báo", isHideNotifyBar, string.Empty, lx, y0 + 17 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "NV Spine (mình)", global::CharSpineRenderer.IsEnabled, string.Empty, lx, y0 + 18 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);

			int yLoad = y0 + 19 * PORTRAIT_AUTO_ROW_STEP;
			int loadW = System.Math.Min(156, boxW - 20);
			paintOcdMiniBtn(g, "LoadSetting (Tab 1)", boxX + (boxW - loadW) / 2, yLoad, loadW, 18, true);
		}
		else if (_autoTabIndex == 1)
		{
			indexRowMax = 3;
			int yHpMp = y0 + 0 * PORTRAIT_AUTO_ROW_STEP;
			bool hpMpOn = Char.isAHP;
			int hpBoxX = rightEdge - 66;
			int mpBoxX = rightEdge - 32;
			bool hpMpHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(lx, yHpMp - 2, hpBoxX - lx - 4, 18);
			GameCanvas.paintz.paintCheckPass(g, lx + 2, yHpMp + 2, hpMpOn, hpMpHold);
			(hpMpOn ? mFont.tahoma_7_white : mFont.tahoma_7_silver).drawString(g, "Dùng HP, MP", lx + 18, yHpMp, 0);
			bool hpValHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(hpBoxX, yHpMp - 2, 30, 18);
			Paint.PaintObsidianInputBox(g, hpBoxX, yHpMp, 30, 15, hpMpOn, Paint.OBSIDIAN_GOLD_BORDER, hpValHold);
			(hpMpOn ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, Char.aHpValue + "%", hpBoxX + 15, yHpMp, 15, mFont.CENTER);
			bool mpValHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(mpBoxX, yHpMp - 2, 30, 18);
			Paint.PaintObsidianInputBox(g, mpBoxX, yHpMp, 30, 15, hpMpOn, Paint.OBSIDIAN_GOLD_BORDER, mpValHold);
			(hpMpOn ? mFont.tahoma_7_blue1 : mFont.tahoma_7_silver).drawStringVCenter(g, Char.aMpValue + "%", mpBoxX + 15, yHpMp, 15, mFont.CENTER);

			paintCheckBoxAt(g, mResources.AUTO_TEXT[2], Char.isAFood, Char.aFoodValue + string.Empty, lx, y0 + 1 * PORTRAIT_AUTO_ROW_STEP, rightEdge - lx - 36, 36);
			paintCheckBoxAt(g, "Auto Reconnect", autoReconnect, string.Empty, lx, y0 + 2 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Dùng chiêu hỗ trợ", Char.isABuff, string.Empty, lx, y0 + 3 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Dùng khiên mana", isAutoManaShield, string.Empty, lx, y0 + 4 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Dùng đốt & ẩn thân", isAutoBurnAndHide, string.Empty, lx, y0 + 5 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Dùng phân thân", isAutoClone, string.Empty, lx, y0 + 6 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);

			int yAutoItem = y0 + 7 * PORTRAIT_AUTO_ROW_STEP;
			paintCheckBoxAt(g, "Auto dùng item", isAutoUseItem, string.Empty, lx, yAutoItem, rightEdge - lx - 48, 25);
			paintOcdMiniBtn(g, "Chỉnh", rightEdge - 44, yAutoItem - 1, 44, 16, true);

			paintCheckBoxAt(g, "Tự sát khi hết MP", cfgDieMP, string.Empty, lx, y0 + 8 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Quay lại map", cfgReMap, string.Empty, lx, y0 + 9 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Hồi Sinh Lượng", HoiSinhLuong, string.Empty, lx, y0 + 10 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Hết quái chuyển khu", cfgChuyenMapHetBoss, string.Empty, lx, y0 + 11 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
		}
		else if (_autoTabIndex == 2)
		{
			indexRowMax = 6;
			paintCheckBoxAt(g, "Không nhặt gì", Char.isANoPick, string.Empty, lx, y0 + 0 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Nhặt đồ xịn", Char.cfgLootGood, string.Empty, lx, y0 + 1 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Nhặt tất cả", Char.cfgLootAll, string.Empty, lx, y0 + 2 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);

			int yById = y0 + 3 * PORTRAIT_AUTO_ROW_STEP;
			string idSuffix = string.IsNullOrEmpty(Char.cfgLootItemIds) ? string.Empty : (" (" + Char.cfgLootItemIds.Split(new char[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries).Length + ")");
			paintCheckBoxAt(g, "Nhặt theo ID" + idSuffix, Char.cfgLootById, string.Empty, lx, yById, rightEdge - lx - 60, 25);
			paintOcdMiniBtn(g, "Nhập ID", rightEdge - 56, yById - 1, 56, 16, !Char.isANoPick);

			paintCheckBoxAt(g, "Hút vật phẩm", HutVatPham, string.Empty, lx, y0 + 4 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);

			int ySell = y0 + 5 * PORTRAIT_AUTO_ROW_STEP;
			paintCheckBoxAt(g, "Auto Bán Item", cfgAutoSellItem, string.Empty, lx, ySell, rightEdge - lx - 66, 25);
			paintOcdMiniBtn(g, "Danh Sách", rightEdge - 62, ySell - 1, 62, 16, true);
		}
		else if (_autoTabIndex == 3)
		{
			indexRowMax = 7;
			paintCheckBoxAt(g, "Đánh quái thường", cfgDanhQuai, string.Empty, lx, y0 + 0 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Đánh tinh anh", cfgTinhAnh, string.Empty, lx, y0 + 1 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Đánh thủ lĩnh", cfgThuLinh, string.Empty, lx, y0 + 2 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ưu tiên boss", cfgPriorityBoss, string.Empty, lx, y0 + 3 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ưu tiên người", cfgPriorityPlayer, string.Empty, lx, y0 + 4 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Đóng băng", cfgDongBang, string.Empty, lx, y0 + 5 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
			paintCheckBoxAt(g, "Ẩn skill", cfgHideSkill, string.Empty, lx, y0 + 6 * PORTRAIT_AUTO_ROW_STEP, hitW, 25);
		}
		resetTranslate(g);
		mFont.tahoma_7_green.drawString2(g, (!GameCanvas.isTouch) ? mResources.AUTO_TIP1 : mResources.AUTO_TIP2, popupX + popupW / 2, popupY + popupH - 15, mFont.CENTER, 6.2f);
	}

	private void paintUIAuto(mGraphics g)
	{
		if (!isPaintAuto)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintSimpleTabs(g, AUTO_UI_TABS, _autoTabIndex, popupX, popupW, popupY + 6, _autoTabW, _autoTabH, _autoTabGap);
		Paint.paintCloseButtonX(g, popupX, popupY, popupW, Paint.isDownCloseButtonX(popupX, popupY, popupW));

		int boxX = popupX + 7;
		int boxY = popupY + 32;
		int boxW = popupW - 14;
		int boxH = popupH - 53;

		Paint.paintSubFrame(g, boxX, boxY, boxW, boxH, 6);

		if (GameCanvas.isPortraitUI())
		{
			paintUIAutoPortrait(g, boxX, boxY, boxW, boxH);
			return;
		}

		int maxRow = (_autoTabIndex == 0) ? 7 : ((_autoTabIndex == 1) ? 5 : ((_autoTabIndex == 2) ? 5 : 4));
		scrMain.setStyle(maxRow, AUTO_UI_ROW_STEP, boxX + 1, boxY + 1, boxW - 2, boxH - 2, true, 1);
		scrMain.setClip(g, boxX + 1, boxY + 1, boxW - 2, boxH - 2);

		xstart = popupX + 17;
		ystart = popupY + 39;

		if (_autoTabIndex == 0)
		{
			indexRowMax = -1;
			int col1X = popupX + 14;
			int col2X = popupX + popupW / 3 + 6;
			int col3X = popupX + (popupW * 2) / 3 + 4;

			// Cột 1: Hệ thống + LoadSetting
			paintCheckBoxAt(g, "Âm thanh", Sound.isSound, string.Empty, col1X, ystart + 0 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Chế độ đêm", isNightMode, string.Empty, col1X, ystart + 1 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Giảm đồ họa", GameCanvas.lowGraphic, string.Empty, col1X, ystart + 2 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Tốc độ game", isGameSpeed, gameSpeedValue + string.Empty, col1X, ystart + 3 * AUTO_UI_ROW_STEP, 86, 25);
			int yJoy = ystart + 4 * AUTO_UI_ROW_STEP;
			paintCheckBoxAt(g, "Hiển thị joystick", !isTouchKey, string.Empty, col1X, yJoy, 86, 25);
			if (!Main.isPC)
			{
				paintOcdMiniBtn(g, "Chỉnh", col1X + 92, yJoy - 1, 34, 15, true);
			}
			paintCheckBoxAt(g, "NV Spine (mình)", global::CharSpineRenderer.IsEnabled, string.Empty, col1X, ystart + 5 * AUTO_UI_ROW_STEP, 86, 25);
			int yLoad = ystart + 6 * AUTO_UI_ROW_STEP;
			paintOcdMiniBtn(g, "LoadSetting", col1X + 2, yLoad - 2, 96, 18, true);

			// Cột 2: 3 mục Voice liền nhau + Auto PK + Bật nhân vật + SP next map
			paintCheckBoxAt(g, "Voice riêng", isVoicePrivate, string.Empty, col2X, ystart + 0 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Voice công cộng", isVoicePublic, string.Empty, col2X, ystart + 1 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Voice thế giới", isVoiceWorld, string.Empty, col2X, ystart + 2 * AUTO_UI_ROW_STEP, 86, 25);
			int yPk = ystart + 3 * AUTO_UI_ROW_STEP;
			bool pkHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(col2X, yPk - 2, 58, 18);
			GameCanvas.paintz.paintCheckPass(g, col2X + 2, yPk + 2, isAutoPK, pkHold);
			mFont mFpk = (!isAutoPK) ? mFont.tahoma_7_silver : mFont.tahoma_7_white;
			mFpk.drawString(g, "Auto PK", col2X + 18, yPk, 0);
			if (isAutoPK)
			{
				string[] modes = new string[] { "T.Thường", "T.Phe", "T.Đ.Sát" };
				int modeIdx = (autoPkMode >= 0 && autoPkMode < modes.Length) ? autoPkMode : 0;
				paintOcdMiniBtn(g, modes[modeIdx], col2X + 62, yPk - 1, 48, 15, false);
			}
			paintCheckBoxAt(g, "Bật nhân vật", nhanvat, string.Empty, col2X, ystart + 4 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "SP next map", true, spNextMap + string.Empty, col2X, ystart + 5 * AUTO_UI_ROW_STEP, 86, 30);

			// Cột 3: Nhóm các mục Ẩn... xếp liền nhau
			paintCheckBoxAt(g, "Ẩn người chơi", isHidePlayer, string.Empty, col3X, ystart + 0 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Ẩn tin nhắn", !isPaintChatSummary, string.Empty, col3X, ystart + 1 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Ẩn VK thời trang", isHideWeaponFashion, string.Empty, col3X, ystart + 2 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Ẩn mặt nạ", isHideMask, string.Empty, col3X, ystart + 3 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Ẩn trang phục", isHideFashion, string.Empty, col3X, ystart + 4 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Ẩn thú cưỡi", isHideMount, string.Empty, col3X, ystart + 5 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Tắt thanh thông báo", isHideNotifyBar, string.Empty, col3X, ystart + 6 * AUTO_UI_ROW_STEP, 86, 25);
		}
		else if (_autoTabIndex == 1)
		{
			indexRowMax = 3;
			int col1X = popupX + 14;
			int col2X = popupX + popupW / 3 + 6;
			int col3X = popupX + (popupW * 2) / 3 - 2;

			// Cột 1: Gộp Dùng HP, MP chung 1 ô tích + 2 ô % HP / MP
			int yHpMp = ystart + 0 * AUTO_UI_ROW_STEP;
			bool hpMpOn = Char.isAHP;
			bool hpMpHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(col1X, yHpMp - 2, 74, 18);
			GameCanvas.paintz.paintCheckPass(g, col1X + 2, yHpMp + 2, hpMpOn, hpMpHold);
			mFont fHpMp = hpMpOn ? mFont.tahoma_7_white : mFont.tahoma_7_silver;
			fHpMp.drawString(g, "Dùng HP,MP", col1X + 18, yHpMp, 0);
			// Ô %HP
			bool hpValHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(col1X + 75, yHpMp - 2, 28, 18);
			Paint.PaintObsidianInputBox(g, col1X + 76, yHpMp, 26, 14, hpMpOn, Paint.OBSIDIAN_GOLD_BORDER, hpValHold);
			(hpMpOn ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, Char.aHpValue + "%", col1X + 89, yHpMp, 14, mFont.CENTER);
			// Ô %MP
			bool mpValHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(col1X + 103, yHpMp - 2, 28, 18);
			Paint.PaintObsidianInputBox(g, col1X + 104, yHpMp, 26, 14, hpMpOn, Paint.OBSIDIAN_GOLD_BORDER, mpValHold);
			(hpMpOn ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver).drawStringVCenter(g, Char.aMpValue + "%", col1X + 117, yHpMp, 14, mFont.CENTER);

			paintCheckBoxAt(g, mResources.AUTO_TEXT[2], Char.isAFood, Char.aFoodValue + string.Empty, col1X, ystart + 1 * AUTO_UI_ROW_STEP, 86, 26);
			paintCheckBoxAt(g, "Auto Reconnect", autoReconnect, string.Empty, col1X, ystart + 2 * AUTO_UI_ROW_STEP, 86, 26);

			// Cột 2: Kỹ năng hỗ trợ
			paintCheckBoxAt(g, "Dùng chiêu hỗ trợ", Char.isABuff, string.Empty, col2X, ystart + 0 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Dùng khiên mana", isAutoManaShield, string.Empty, col2X, ystart + 1 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Dùng đốt & ẩn thân", isAutoBurnAndHide, string.Empty, col2X, ystart + 2 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Dùng phân thân", isAutoClone, string.Empty, col2X, ystart + 3 * AUTO_UI_ROW_STEP, 86, 25);

			// Cột 3: Auto dùng item + nút Chỉnh + tùy chọn chiến thuật
			int yAutoItem = ystart + 0 * AUTO_UI_ROW_STEP;
			paintCheckBoxAt(g, "Auto dùng item", isAutoUseItem, string.Empty, col3X, yAutoItem, 86, 25);
			paintOcdMiniBtn(g, "Chỉnh", col3X + 92, yAutoItem - 1, 36, 15, true);

			paintCheckBoxAt(g, "Tự sát khi hết MP", cfgDieMP, string.Empty, col3X, ystart + 1 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Quay lại map", cfgReMap, string.Empty, col3X, ystart + 2 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Hồi Sinh Lượng", HoiSinhLuong, string.Empty, col3X, ystart + 3 * AUTO_UI_ROW_STEP, 86, 25);
			paintCheckBoxAt(g, "Hết quái chuyển khu", cfgChuyenMapHetBoss, string.Empty, col3X, ystart + 4 * AUTO_UI_ROW_STEP, 86, 25);
		}
		else if (_autoTabIndex == 2)
		{
			indexRowMax = 5;
			int col2X = popupX + popupW / 2 + 4;
			paintCheckBoxAt(g, "Không nhặt gì", Char.isANoPick, string.Empty, xstart, ystart + 0 * AUTO_UI_ROW_STEP, 108, 25);
			paintCheckBoxAt(g, "Nhặt đồ xịn", Char.cfgLootGood, string.Empty, xstart, ystart + 1 * AUTO_UI_ROW_STEP, 92, 25);
			paintCheckBoxAt(g, "Nhặt tất cả", Char.cfgLootAll, string.Empty, col2X, ystart + 1 * AUTO_UI_ROW_STEP, 92, 25);
			int yById = ystart + 2 * AUTO_UI_ROW_STEP;
			paintCheckBoxAt(g, "Nhặt theo ID", Char.cfgLootById, string.Empty, xstart, yById, 92, 25);
			paintOcdMiniBtn(g, "Nhập ID", xstart + 94, yById - 1, 52, 15, !Char.isANoPick);
			if (!string.IsNullOrEmpty(Char.cfgLootItemIds))
			{
				string idPreview = Char.cfgLootItemIds.Length > 18 ? (Char.cfgLootItemIds.Substring(0, 18) + "...") : Char.cfgLootItemIds;
				mFont.tahoma_7_yellow.drawString(g, idPreview, xstart + 152, yById + 1, 0);
			}
			paintCheckBoxAt(g, "Hút vật phẩm", HutVatPham, string.Empty, xstart, ystart + 3 * AUTO_UI_ROW_STEP, 92, 25);
			int ySell = ystart + 4 * AUTO_UI_ROW_STEP;
			paintCheckBoxAt(g, "Auto Bán Item", cfgAutoSellItem, string.Empty, xstart, ySell, 92, 25);
			paintOcdMiniBtn(g, "Danh Sách", xstart + 94, ySell - 1, 56, 15, true);
		}
		else if (_autoTabIndex == 3)
		{
			indexRowMax = 4;
			int col2X = popupX + popupW / 2 + 4;
			paintCheckBoxAt(g, "Đánh quái thường", cfgDanhQuai, string.Empty, xstart, ystart + 0 * AUTO_UI_ROW_STEP, 92, 25);
			paintCheckBoxAt(g, "Ưu tiên người", cfgPriorityPlayer, string.Empty, col2X, ystart + 0 * AUTO_UI_ROW_STEP, 92, 25);

			paintCheckBoxAt(g, "Đánh tinh anh", cfgTinhAnh, string.Empty, xstart, ystart + 1 * AUTO_UI_ROW_STEP, 92, 25);
			paintCheckBoxAt(g, "Đóng băng", cfgDongBang, string.Empty, col2X, ystart + 1 * AUTO_UI_ROW_STEP, 92, 25);

			paintCheckBoxAt(g, "Đánh thủ lĩnh", cfgThuLinh, string.Empty, xstart, ystart + 2 * AUTO_UI_ROW_STEP, 92, 25);
			paintCheckBoxAt(g, "Ẩn skill", cfgHideSkill, string.Empty, col2X, ystart + 2 * AUTO_UI_ROW_STEP, 92, 25);

			paintCheckBoxAt(g, "Ưu tiên boss", cfgPriorityBoss, string.Empty, xstart, ystart + 3 * AUTO_UI_ROW_STEP, 92, 25);
		}

		if (indexTitle == 1 && indexRow >= 0 && !GameCanvas.isTouch)
		{
			SmallImage.drawSmallImage(g, 942, xstart - 8, ystart + 2 + indexRow * AUTO_UI_ROW_STEP, 0, StaticObj.TOP_LEFT);
		}
		resetTranslate(g);
		mFont.tahoma_7_green.drawString(g, (!GameCanvas.isTouch) ? mResources.AUTO_TIP1 : mResources.AUTO_TIP2, popupX + popupW / 2, popupY + popupH - 16, mFont.CENTER);
	}

	private void paintCheckBoxAt(mGraphics g, string title, bool isCheck, string value, int x, int y, int valOffsetX, int valW)
	{
		bool cbHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x, y - 2, valOffsetX - 2, 18);
		GameCanvas.paintz.paintCheckPass(g, x + 2, y + 2, isCheck, cbHold);
		mFont mFont2 = ((!isCheck) ? mFont.tahoma_7_silver : mFont.tahoma_7_white);
		mFont2.drawString(g, title, x + 18, y, 0);
		if (!value.Equals(string.Empty))
		{
			bool valHold = GameCanvas.isPointerDown && GameCanvas.isPointerHoldIn(x + valOffsetX - 2, y - 2, valW + 4, 18);
			Paint.PaintObsidianInputBox(g, x + valOffsetX, y, valW, 14, isCheck, Paint.OBSIDIAN_GOLD_BORDER, valHold);
			mFont valFont = isCheck ? mFont.tahoma_7_yellow : mFont.tahoma_7_silver;
			valFont.drawStringVCenter(g, value, x + valOffsetX + valW / 2, y, 14, mFont.CENTER);
		}
	}

	private void paintCheckBox(mGraphics g, string title, bool isCheck, string value, int x, int y)
	{
		paintCheckBoxAt(g, title, isCheck, value, x, y, 92, 25);
	}

	private static string buildAutoUseIdText()
	{
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		for (int i = 0; i < ItemAutoUse.size(); i++)
		{
			if (i > 0) sb.Append(' ');
			sb.Append((int)ItemAutoUse.elementAt(i));
		}
		return sb.ToString();
	}

	private void openAutoUseIdInputDlg()
	{
		GameCanvas.inputDlg.show("Nhập ID vật phẩm cách nhau dấu cách (VD: 275 276)", new Command(mResources.OK, 15160), TField.INPUT_TYPE_ANY);
		GameCanvas.inputDlg.tfInput.setText(buildAutoUseIdText());
	}

	private void openAutoUseConfigModal()
	{
		isPaintAuto = false;
		isPaintAutoUseConfig = true;
		indexRow = 0;
		scrMain.clear();
		setPopupSize(FRAME_L_W, FRAME_L_H);
		left = new Command("Nhập ID", 15162);
		center = null;
		right = new Command(mResources.CLOSE, 15161);
	}

	private void paintAutoUseConfig(mGraphics g)
	{
		if (!isPaintAutoUseConfig)
		{
			return;
		}
		resetTranslate(g);
		GameCanvas.paintz.paintFrame(popupX, popupY, popupW, popupH, g);
		paintTitle(g, "AUTO DÙNG ITEM", false);

		int padX = popupX + 10;
		int barY = popupY + 33;
		int barW = popupW - 20;

		// Khung hiển thị chuỗi ID hiện tại + nút Nhập ID & Xoá hết
		int inputBoxW = barW - 104;
		g.fillRoundRectAlpha(padX, barY, inputBoxW, 20, 6, Paint.OBSIDIAN_INPUT_BG, 0.96f);
		g.setColor(0xC8A45D);
		g.drawRoundRect(padX, barY, inputBoxW, 20, 6, 6);
		string idStr = buildAutoUseIdText();
		if (string.IsNullOrEmpty(idStr))
		{
			mFont.tahoma_7_grey.drawStringVCenter(g, "Chạm để nhập ID: id1 id2 id3...", padX + 6, barY, 20, mFont.LEFT);
		}
		else
		{
			string shown = idStr;
			if (mFont.tahoma_7_yellow.getWidth(shown) > inputBoxW - 12 && shown.Length > 28)
			{
				shown = shown.Substring(0, 26) + "...";
			}
			mFont.tahoma_7_yellow.drawStringVCenter(g, "ID: " + shown, padX + 6, barY, 20, mFont.LEFT);
		}
		paintOcdMiniBtn(g, "Nhập ID", padX + inputBoxW + 4, barY + 1, 48, 18, true);
		paintOcdMiniBtn(g, "Xoá hết", padX + inputBoxW + 56, barY + 1, 48, 18, false);

		int listX = padX;
		int listY = barY + 24;
		int listW = barW;
		int listH = popupH - 65;

		Paint.PaintObsidianSubBox(g, listX, listY, listW, listH, 6);

		int count = ItemAutoUse.size();
		if (count == 0)
		{
			mFont.tahoma_7_grey.drawStringVCenter(g, "Chưa có vật phẩm nào trong danh sách tự dùng", popupX + popupW / 2, listY, listH, mFont.CENTER);
			return;
		}

		const int ROW_H = 24;
		scrMain.setStyle(count, ROW_H, listX + 2, listY + 2, listW - 4, listH - 4, true, 1);
		scrMain.setClip(g, listX + 2, listY + 2, listW - 4, listH - 4);

		Char me = Char.getMyChar();
		for (int i = 0; i < count; i++)
		{
			int tplId = (int)ItemAutoUse.elementAt(i);
			ItemTemplate tpl = ItemTemplates.get((short)tplId);
			int ry = listY + 3 + i * ROW_H;
			int rw = listW - 8;
			g.fillRoundRectAlpha(listX + 4, ry, rw, ROW_H - 2, 5, (i % 2 == 0) ? Paint.OBSIDIAN_CARD_BG : Paint.OBSIDIAN_BG, 0.95f);
			g.setColor(0x476184);
			g.drawRoundRect(listX + 4, ry, rw, ROW_H - 2, 5, 5);

			if (tpl != null)
			{
				SmallImage.drawSmallImage(g, tpl.iconID, listX + 16, ry + (ROW_H - 2) / 2, 0, mGraphics.VCENTER | mGraphics.HCENTER);
				string label = tpl.name + " [" + tplId + "]";
				int maxLblW = System.Math.Max(60, rw - 88);
				if (mFont.tahoma_7_white.getWidth(label) > maxLblW && label.Length > 10)
				{
					while (label.Length > 8 && mFont.tahoma_7_white.getWidth(label + "..") > maxLblW)
					{
						label = label.Substring(0, label.Length - 1);
					}
					label += "..";
				}
				mFont.tahoma_7_white.drawStringVCenter(g, label, listX + 30, ry, ROW_H - 2, mFont.LEFT);
			}
			else
			{
				mFont.tahoma_7_yellow.drawStringVCenter(g, "Vật phẩm [ID: " + tplId + "]", listX + 12, ry, ROW_H - 2, mFont.LEFT);
			}

			int qty = 0;
			if (me != null && me.arrItemBag != null)
			{
				for (int b = 0; b < me.arrItemBag.Length; b++)
				{
					Item bit = me.arrItemBag[b];
					if (bit != null && bit.template != null && bit.template.id == tplId)
					{
						qty += (bit.quantity > 0) ? bit.quantity : 1;
					}
				}
			}
			mFont fQty = (qty > 0) ? mFont.tahoma_7_green : mFont.tahoma_7_grey;
			fQty.drawStringVCenter(g, "SL:" + qty, listX + rw - 28, ry, ROW_H - 2, mFont.RIGHT);
			paintOcdMiniBtn(g, "X", listX + rw - 20, ry + 3, 18, 16, false);
		}
		resetTranslate(g);
	}

	private void updateAutoUseConfig()
	{
		if (!isPaintAutoUseConfig || GameCanvas.currentDialog != null)
		{
			return;
		}
		if (!GameCanvas.isTouch)
		{
			return;
		}
		int padX = popupX + 10;
		int barY = popupY + 33;
		int barW = popupW - 20;
		int inputBoxW = barW - 104;

		if (GameCanvas.isPointerClick && GameCanvas.isPointerJustRelease)
		{
			// Chạm vào ô ID hoặc nút Nhập ID
			if (GameCanvas.px >= padX && GameCanvas.px <= padX + inputBoxW + 52 && GameCanvas.py >= barY && GameCanvas.py <= barY + 21)
			{
				GameCanvas.isPointerDown = GameCanvas.isPointerClick = GameCanvas.isPointerJustRelease = false;
				Sound.play(Sound.MBClick, 0.5f);
				openAutoUseIdInputDlg();
				return;
			}
			// Nút Xoá hết
			if (GameCanvas.px >= padX + inputBoxW + 56 && GameCanvas.px <= padX + barW && GameCanvas.py >= barY && GameCanvas.py <= barY + 21)
			{
				GameCanvas.isPointerDown = GameCanvas.isPointerClick = GameCanvas.isPointerJustRelease = false;
				ItemAutoUse.removeAllElements();
				SaveAutoSettings();
				Sound.play(Sound.MBClick, 0.5f);
				return;
			}
		}

		int listX = padX;
		int listY = barY + 24;
		int listW = barW;
		int listH = popupH - 65;
		int count = ItemAutoUse.size();
		if (count <= 0)
		{
			return;
		}
		ScrollResult sr = scrMain.updateKey();
		if (sr.isFinish && !scrMain.isDownWhenRunning)
		{
			int rw = listW - 8;
			if (GameCanvas.px >= listX + rw - 24 && GameCanvas.px <= listX + rw + 4 && GameCanvas.py >= listY && GameCanvas.py <= listY + listH)
			{
				int row = (GameCanvas.py - (listY + 3) + scrMain.cmy) / 24;
				if (row >= 0 && row < count)
				{
					GameCanvas.isPointerDown = GameCanvas.isPointerClick = GameCanvas.isPointerJustRelease = false;
					ItemAutoUse.removeElementAt(row);
					SaveAutoSettings();
					Sound.play(Sound.MBClick, 0.5f);
				}
			}
		}
	}

	public static bool checkAutouse(int var0)
    {
        return ItemAutoUse.contains(var0);
    }
    public static void addAutoUse(int var0)
    {
        if (!ItemAutoUse.contains(var0))
        {
            ItemAutoUse.addElement(var0);
        }
        isAutoUseItem = true;
        SaveAutoSettings();
        ItemTemplate tpl = ItemTemplates.get((short)var0);
        string nm = (tpl != null && !string.IsNullOrEmpty(tpl.name)) ? tpl.name : ("ID " + var0);
        InfoMe.addInfo("Đã bật Tự dùng: " + nm, 20, mFont.tahoma_7_yellow);
    }
    public static void removeAutoUse(int var0)
    {
        ItemAutoUse.removeElement(var0);
        SaveAutoSettings();
        ItemTemplate tpl = ItemTemplates.get((short)var0);
        string nm = (tpl != null && !string.IsNullOrEmpty(tpl.name)) ? tpl.name : ("ID " + var0);
        InfoMe.addInfo("Đã tắt Tự dùng: " + nm, 20, mFont.tahoma_7_yellow);
    }

    public static void StartAutoUseThread(Item item)
    {
        global::GameContext.StartThread(() => Handle.atcAutoUse(item), isBackground: true);
    }

	public static void updateAutoMovetoMob()
	{
		fardistandsX = new int[vMob.size()];
		fardistandsY = new int[vMob.size()];
		for (int i = 0; i < vMob.size(); i++)
		{
			if (i != index)
			{
				Mob mob = (Mob)vMob.elementAt(i);
				if (!isAllmap)
				{
					int num = Math.abs(mob.xFirst - pointCenterX);
					fardistandsX[i] = num;
					int num2 = Math.abs(mob.yFirst - pointCenterY);
					fardistandsY[i] = num2;
				}
				else
				{
					int num3 = Math.abs(mob.xFirst - Char.getMyChar().cx);
					fardistandsX[i] = num3;
					int num4 = Math.abs(mob.yFirst - Char.getMyChar().cy);
					fardistandsY[i] = num4;
					rangeSearch = 700;
				}
			}
		}
		moveFast();
	}

	public static void autoPickItem()
	{
		if (!isUseitemAuto || Char.isNoAutoPickBossZone())
		{
			return;
		}
		if (GameCanvas.currentDialog == GameCanvas.msgdlg && GameCanvas.msgdlg != null && GameCanvas.msgdlg.isWait)
		{
			return;
		}
		long now = mSystem.currentTimeMillis();
		for (int i = 0; i < vItemMap.size(); i++)
		{
			ItemMap itemMap = (ItemMap)vItemMap.elementAt(i);
			if (itemMap == null || itemMap.template == null || now - itemMap.lastPickRequestTime < 300L)
			{
				continue;
			}
			if (Math.abs(Char.getMyChar().cx - itemMap.x) <= 320 && Math.abs(Char.getMyChar().cy - itemMap.y) <= 320)
			{
				isItemNearMe = true;
				if (Char.getMyChar().arrItemBag[Char.getMyChar().arrItemBag.Length - 1] != null)
				{
					if (!itemMap.template.isUpToUp)
					{
						isItemNearMe = false;
						break;
					}
					itemMap.lastPickRequestTime = now;
					Service.gI().pickItem(itemMap.itemMapID);
				}
				else
				{
					itemMap.lastPickRequestTime = now;
					Service.gI().pickItem(itemMap.itemMapID);
				}
				continue;
			}
			isItemNearMe = false;
			break;
		}
	}

	public static int findnearMe(int[] list)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < list.Length; i++)
		{
			if (i != num2 && num > list[i])
			{
				num = list[i];
			}
		}
		return num;
	}

	public static int findlocat(int[] list)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < list.Length; i++)
		{
			if (i != num2 && num > list[i])
			{
				num = list[i];
				num2 = i;
			}
		}
		return num2;
	}

	public static void moveFast()
	{
		if (auto != 1 || Char.getMyChar().mobFocus != null || Char.getMyChar().npcFocus != null || Char.getMyChar().mobFocus != null || Char.getMyChar().statusMe == 14 || Char.getMyChar().cMP <= 0 || isItemNearMe || Char.getMyChar().itemFocus != null || mSystem.currentTimeMillis() - lastAutoMove + 2000 < 0)
		{
			return;
		}
		if (!isAllmap && Char.getMyChar().mobFocus != null && (Char.getMyChar().cx < pointCenterX - rangeSearch || Char.getMyChar().cy > pointCenterX + rangeSearch || Char.getMyChar().cy < pointCenterY - rangeSearch || Char.getMyChar().cy > pointCenterY + rangeSearch))
		{
			Char.getMyChar().cx = pointCenterX;
			Char.getMyChar().cy = pointCenterY;
		}
		for (int i = 0; i < vMob.size(); i++)
		{
			if (i != index && fardistandsX[i] < rangeSearch && fardistandsY[i] < rangeSearch && Char.getMyChar().mobFocus == null)
			{
				Mob mob = (Mob)vMob.elementAt(i);
				if (mob.hp > 0 && mob.status != 0 && mob.status != 1 && ((!mob.isBoss && mob.levelBoss != 3) || cfgPriorityBoss))
				{
					ServerEffect.addServerEffect(141, Char.getMyChar().cx, Char.getMyChar().cy, 2);
					Char.getMyChar().cx = mob.xFirst;
					Char.getMyChar().cy = mob.yFirst;
					Char.getMyChar().statusMe = 4;
					Char.getMyChar().mobFocus = mob;
					ServerEffect.addServerEffect(141, Char.getMyChar().cx, Char.getMyChar().cy, 2);
					Char.getMyChar().cxSend = mob.xFirst;
					Char.getMyChar().cySend = mob.yFirst;
					Service.gI().sendAttackMobFast(mob.mobId);
					index = i;
					lastAutoMove = mSystem.currentTimeMillis();
				}
			}
		}
	}
}
