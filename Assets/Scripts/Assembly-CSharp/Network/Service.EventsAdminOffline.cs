using Functions.Auto;
using System;
using UnityEngine;

public partial class Service
{

	// ── Đấu Giá (DauGia.cs) ──────────────────────────────────────────────────

	/// <summary>
	/// Sub=1 : Yêu cầu danh sách phiên đấu giá theo tab.
	/// tabKind: 0=Gia Tộc, 1=Thế Giới, 2=Sự Kiện  //DauGia.cs
	/// </summary>
	public void requestAuctionList(int tabKind)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.DAU_GIA);
			message.writer().writeByte(1);
			message.writer().writeByte(tabKind);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	/// <summary>
	/// Sub=3 : Gửi lệnh trả giá. Server tự tính newPrice = price + step.  //DauGia.cs
	/// </summary>
	public void placeBid(int itemId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.DAU_GIA);
			message.writer().writeByte(3);
			message.writer().writeInt(itemId);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	/// <summary>
	/// Sub=5 : Gửi lệnh mua đứt. Server kiểm tra và trừ lượng.  //DauGia.cs
	/// </summary>
	public void buyout(int itemId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.DAU_GIA);
			message.writer().writeByte(5);
			message.writer().writeInt(itemId);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	/// <summary>
	/// Feature=1 (Phúc Lợi) — Giao thức Đợt 3 qua CMD -124.
	/// </summary>
	public void requestPhucLoi()
	{
		sendPhucLoiSimpleAction(1);
	}

	public void sendPhucLoiBuyStarter()
	{
		sendPhucLoiSimpleAction(2);
	}

	public void sendPhucLoiVipCheckin()
	{
		sendPhucLoiSimpleAction(3);
	}

	public void sendPhucLoiClaimVipFree(int vipLevel)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(1);
			message.writer().writeByte(4);
			message.writer().writeByte(vipLevel);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendPhucLoiClaimVipDonate(int tier)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(1);
			message.writer().writeByte(5);
			message.writer().writeByte(tier);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendPhucLoiClaimGiftCode(string code)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(1);
			message.writer().writeByte(6);
			message.writer().writeUTF(code ?? string.Empty);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendPhucLoiRestoreLinhKhi()
	{
		sendPhucLoiSimpleAction(7);
	}

	public void sendPhucLoiClaimLinhKhiDaily()
	{
		sendPhucLoiSimpleAction(8);
	}

	private void sendPhucLoiSimpleAction(int action)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(1);
			message.writer().writeByte(action);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void requestPhucLoiBuy(int tab, int sub, int pkg)
	{
		requestPhucLoi();
	}

	/// <summary>
	/// Feature=2 (Hoạt Động) — Giao thức Đợt 3 qua CMD -124.
	/// </summary>
	public void requestHoatDongAll()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(2);
			message.writer().writeByte(1);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendHoatDongBuyEventShop(int offerIdx, int quantity)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(2);
			message.writer().writeByte(2);
			message.writer().writeByte(offerIdx);
			message.writer().writeInt(quantity);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendHoatDongShopDoiExchange(int recipeIdx)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(2);
			message.writer().writeByte(3);
			message.writer().writeByte(recipeIdx);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendHoatDongClaimWarReward(int groupIdx, int bucketIdx)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(2);
			message.writer().writeByte(4);
			message.writer().writeByte(groupIdx);
			message.writer().writeByte(bucketIdx);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendHoatDongClaimTopLevel()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(2);
			message.writer().writeByte(5);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendHoatDongClaimTopDame()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(2);
			message.writer().writeByte(6);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendHoatDongClaimMilestone(int milestoneId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(2);
			message.writer().writeByte(7);
			message.writer().writeByte(milestoneId);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendHoatDongClaimAllMilestones()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(2);
			message.writer().writeByte(8);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendHoatDongClaimDailyQuest(int questId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(2);
			message.writer().writeByte(9);
			message.writer().writeByte(questId);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendHoatDongBuySeasonShop(string seasonId, string pkgCode, int quantity)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(2);
			message.writer().writeByte(10);
			message.writer().writeUTF(seasonId ?? string.Empty);
			message.writer().writeUTF(pkgCode ?? string.Empty);
			message.writer().writeInt(quantity);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void requestHoatDongData(int tab, int sub)
	{
		requestHoatDongAll();
	}

	public void requestHoatDongAction(int action, int index)
	{
		requestHoatDongAll();
	}

	public void requestRankingData(int tab, int sub)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(3); // Feature: Ranking
			message.writer().writeByte(1); // Action: Request Data
			message.writer().writeByte(tab);
			message.writer().writeByte(sub);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void requestRankingConfig()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(3); // Feature: Ranking
			message.writer().writeByte(0); // Action: Request Config
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void requestMailList()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.MAIL_FEATURE);
			message.writer().writeByte(1);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void requestMailOpen(int id)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.MAIL_FEATURE);
			message.writer().writeByte(2);
			message.writer().writeInt(id);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void requestMailClaim(int id)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.MAIL_FEATURE);
			message.writer().writeByte(3);
			message.writer().writeInt(id);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void requestMailDelete(int id)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.MAIL_FEATURE);
			message.writer().writeByte(4);
			message.writer().writeInt(id);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void requestMailDeleteClaimed()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.MAIL_FEATURE);
			message.writer().writeByte(5);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendFlySwordState(bool isFlying, sbyte dirAngle)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.FLY_SWORD_FEATURE);
			message.writer().writeByte(2);
			message.writer().writeBoolean(isFlying);
			message.writer().writeByte(dirAngle);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendFlySwordSkin(sbyte skinTier)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.FLY_SWORD_FEATURE);
			message.writer().writeByte(3);
			message.writer().writeByte(skinTier);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendFlySwordCultivateBatch(int[] bagIdxs, int[] itemIds, int[] qtys)
	{
		if (bagIdxs == null || itemIds == null || qtys == null || bagIdxs.Length == 0)
		{
			return;
		}
		Message message = null;
		try
		{
			int count = System.Math.Min(bagIdxs.Length, System.Math.Min(itemIds.Length, qtys.Length));
			if (count > 24) count = 24;
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.FLY_SWORD_FEATURE);
			message.writer().writeByte(5);
			message.writer().writeByte((sbyte)count);
			for (int i = 0; i < count; i++)
			{
				message.writer().writeShort((short)bagIdxs[i]);
				message.writer().writeShort((short)itemIds[i]);
				message.writer().writeInt(qtys[i]);
			}
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void requestMailDeleteAll()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.MAIL_FEATURE);
			message.writer().writeByte(6);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void requestCurrencyRoleSync()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.CURRENCY_ROLE_SYNC_FEATURE);
			message.writer().writeByte(1);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminStatusRequest()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(0);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminVerifyPin(string pin)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(1);
			message.writer().writeUTF(pin ?? string.Empty);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminDepositCoin(string target, long coinAmount, bool addTongNap)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(2);
			message.writer().writeUTF(target ?? string.Empty);
			message.writer().writeLong(coinAmount);
			message.writer().writeBoolean(addTongNap);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminBuffCurrencyOrLevel(string target, sbyte buffType, long value)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(3);
			message.writer().writeUTF(target ?? string.Empty);
			message.writer().writeByte(buffType);
			message.writer().writeLong(value);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}


	public bool sendAdminLevelV1(string targetChar, int mode, int value)
	{
		targetChar = (targetChar ?? string.Empty).Trim();
		if (targetChar.Length == 0 || targetChar.Length > 64 || mode < 0 || mode > 2 || value < 1 || value > 160)
			return false;
		return sendAdminScopedV1(8, targetChar, mode, value);
	}

	public bool sendAdminResetV1(string targetChar, int mask)
	{
		targetChar = (targetChar ?? string.Empty).Trim();
		if (targetChar.Length == 0 || targetChar.Length > 64 || (mask != 1 && mask != 2 && mask != 4 && mask != 8 && mask != 15))
			return false;
		return sendAdminScopedV1(9, targetChar, mask, 0);
	}

	private bool sendAdminScopedV1(int action, string targetChar, int selector, int level)
	{
		if (!AdminPanel.IsAdminPanelReady(Char.getMyChar()))
			return false;
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(action);
			message.writer().writeByte(1);
			message.writer().writeUTF(targetChar);
			message.writer().writeByte(selector);
			if (action == 8) message.writer().writeInt(level);
			session.sendMessage(message);
			return true;
		}
		catch (global::System.Exception) { return false; }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminSendItem(string targetChar, int itemId, int quantity, sbyte upgrade, int expireDays, bool isLock)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(4);
			message.writer().writeUTF(targetChar ?? string.Empty);
			message.writer().writeInt(itemId);
			message.writer().writeInt(quantity);
			message.writer().writeByte(upgrade);
			message.writer().writeInt(expireDays);
			message.writer().writeBoolean(isLock);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminMintWhitelist(sbyte subOp, string target, string ownerNote)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(5);
			message.writer().writeByte(subOp);
			message.writer().writeUTF(target ?? string.Empty);
			message.writer().writeUTF(ownerNote ?? string.Empty);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminAccountActivation(sbyte subOp, string targetsRaw)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(11); // ACT_ACCOUNT_ACTIVATION
			message.writer().writeByte(subOp);
			message.writer().writeUTF(targetsRaw ?? string.Empty);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminSystemAccount(sbyte sysOp, string param1, string param2, int intParam1, int intParam2, bool flagParam = true)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(6);
			message.writer().writeByte(sysOp);
			message.writer().writeUTF(param1 ?? string.Empty);
			message.writer().writeUTF(param2 ?? string.Empty);
			message.writer().writeInt(intParam1);
			message.writer().writeInt(intParam2);
			message.writer().writeBoolean(flagParam);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminAuctionList()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(7);
			message.writer().writeByte(0);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminAuctionCreate(int itemId, int quantity, sbyte upgrade, bool isLock, sbyte currencyType, long startPrice, long stepPrice, long buyoutPrice, int durationMinutes)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(7);
			message.writer().writeByte(1);
			message.writer().writeInt(itemId);
			message.writer().writeInt(quantity);
			message.writer().writeByte(upgrade);
			message.writer().writeBoolean(isLock);
			message.writer().writeByte(currencyType);
			message.writer().writeLong(startPrice);
			message.writer().writeLong(stepPrice);
			message.writer().writeLong(buyoutPrice);
			message.writer().writeInt(durationMinutes);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminAuctionCancel(int auctionId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(7);
			message.writer().writeByte(2);
			message.writer().writeInt(auctionId);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminAuctionEnqueue(int itemId, int qty, sbyte upgrade, bool isLock, sbyte currencyType, long startPrice, long stepPrice, long buyoutPrice)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(7);
			message.writer().writeByte(3);
			message.writer().writeInt(itemId);
			message.writer().writeInt(qty);
			message.writer().writeByte(upgrade);
			message.writer().writeBoolean(isLock);
			message.writer().writeByte(currencyType);
			message.writer().writeLong(startPrice);
			message.writer().writeLong(stepPrice);
			message.writer().writeLong(buyoutPrice);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminAuctionQueueOp(int queueId, sbyte queueAct)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(7);
			message.writer().writeByte(4);
			message.writer().writeInt(queueId);
			message.writer().writeByte(queueAct);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendAdminRaceOp(sbyte subOp, sbyte raceType, string textParam, bool flagParam)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.ADMIN_PANEL_FEATURE);
			message.writer().writeByte(10); // ACT_RACE_ADMIN
			message.writer().writeByte(subOp);
			message.writer().writeByte(raceType);
			message.writer().writeUTF(textParam ?? string.Empty);
			message.writer().writeBoolean(flagParam);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendDameLogSubmit()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.DAME_LOG_FEATURE);
			message.writer().writeByte(1);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendOfflineAutoOpen()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.OFFLINE_AUTO_FEATURE);
			message.writer().writeByte(OfflineAutoScr.ACT_OPEN);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendOfflineAutoBuyHours(int hours)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.OFFLINE_AUTO_FEATURE);
			message.writer().writeByte(OfflineAutoScr.ACT_BUY_HOURS);
			message.writer().writeInt(hours);
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}

	public void sendOfflineAutoStart()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)Cmd.SUB_COMMAND_NEW);
			message.writer().writeByte(Cmd.OFFLINE_AUTO_FEATURE);
			message.writer().writeByte(OfflineAutoScr.ACT_START);
			message.writer().writeBoolean(true);
			message.writer().writeBoolean(OfflineAutoScr.cfgStopOnMaxDeaths);
			message.writer().writeShort((short)OfflineAutoScr.cfgMaxDeaths);
			message.writer().writeBoolean(OfflineAutoScr.cfgAutoHpMp);
			message.writer().writeByte(OfflineAutoScr.cfgHpPercent);
			message.writer().writeByte(OfflineAutoScr.cfgMpPercent);
			message.writer().writeBoolean(OfflineAutoScr.cfgAutoFood);
			message.writer().writeShort((short)OfflineAutoScr.cfgFoodLevel);
			message.writer().writeBoolean(OfflineAutoScr.cfgAutoBuffSkills);
			message.writer().writeBoolean(OfflineAutoScr.cfgUseClone);
			message.writer().writeBoolean(OfflineAutoScr.cfgSuicideOnNoMp);
			message.writer().writeShort((short)OfflineAutoScr.cfgAttackSkillId);
			message.writer().writeBoolean(OfflineAutoScr.cfgAutoUseItems);
			message.writer().writeUTF(OfflineAutoScr.cfgAutoUseItemIds ?? string.Empty);
			message.writer().writeBoolean(OfflineAutoScr.cfgUseMobIdFilter);
			message.writer().writeUTF(OfflineAutoScr.cfgMobIds ?? string.Empty);
			message.writer().writeBoolean(OfflineAutoScr.cfgHitNormal);
			message.writer().writeBoolean(OfflineAutoScr.cfgHitElite);
			message.writer().writeBoolean(OfflineAutoScr.cfgHitChief);
			message.writer().writeBoolean(OfflineAutoScr.cfgHitTaThu);
			message.writer().writeBoolean(OfflineAutoScr.cfgHitBoss);
			message.writer().writeBoolean(OfflineAutoScr.cfgLootNothing);
			message.writer().writeBoolean(OfflineAutoScr.cfgLootGood);
			message.writer().writeBoolean(OfflineAutoScr.cfgLootAll);
			message.writer().writeBoolean(OfflineAutoScr.cfgLootById);
			message.writer().writeUTF(OfflineAutoScr.cfgLootItemIds ?? string.Empty);
			if (OfflineAutoScr.serverSupportsV2)
			{
				int[] farmZones;
				if (OfflineAutoScr.TryGetValidatedFarmZonesForSend(out farmZones))
				{
					message.writer().writeByte(2);
					message.writer().writeShort((short)(farmZones.Length + 2));
					message.writer().writeByte(1);
					message.writer().writeByte((sbyte)farmZones.Length);
					for (int i = 0; i < farmZones.Length; i++)
					{
						message.writer().writeByte((sbyte)farmZones[i]);
					}
				}
				else
				{
					message.writer().writeByte(2);
					message.writer().writeShort(2);
					message.writer().writeByte(0);
					message.writer().writeByte(0);
				}
			}
			session.sendMessage(message);
		}
		catch (Exception ex) { Out.println(ex.Message + ex.StackTrace); }
		finally { if (message != null) message.cleanup(); }
	}
}
