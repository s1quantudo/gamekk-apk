using Functions.Auto;
using System;
using UnityEngine;

public partial class Service
{
	public void saleItem2(int indexUI, int quantity)
    {
        Message message = null;
        try
        {
            message = new Message((sbyte)14);
            message.writer().writeByte(indexUI);
            if (quantity > 1)
            {
                message.writer().writeInt(quantity);
            }
            session.sendMessage(message);
        }
        catch (Exception ex)
        {
            Out.println(ex.Message + ex.StackTrace);
        }
        finally
        {
            message.cleanup();
        }
    }

	public void syncOnlineLootFilter(bool lootNothing, bool lootGood, bool lootAll, bool lootById, string lootItemIds)
	{
		Message message = null;
		try
		{
			if (session == null || !session.isConnected())
			{
				return;
			}
			message = new Message((sbyte)(-124));
			message.writer().writeByte(12);
			message.writer().writeBoolean(lootNothing);
			message.writer().writeBoolean(lootGood);
			message.writer().writeBoolean(lootAll);
			message.writer().writeBoolean(lootById);
			message.writer().writeUTF(lootItemIds ?? string.Empty);
			session.sendMessage(message);
		}
		catch (Exception)
		{
		}
		finally
		{
			if (message != null)
			{
				message.cleanup();
			}
		}
	}

	public void requestModTemplate(int modTemplateId)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-108);
			message.writer().writeShort(modTemplateId);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void requestNpcTemplate(int npcTemplateId)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-107);
			message.writer().writeByte(npcTemplateId);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void requestSkill(int skillId)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-110);
			message.writer().writeShort(skillId);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void requestItemInfo(int typeUI, int indexUI)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)42);
			message.writer().writeByte(typeUI);
			message.writer().writeByte(indexUI);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void requestItemPlayer(int charId, int indexUI)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)94);
			message.writer().writeInt(charId);
			message.writer().writeByte(indexUI);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void upPotential(int index, int point)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-109);
			message.writer().writeByte(index);
			message.writer().writeShort(point);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void upSkill(int skillTemplateId, int point)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-108);
			message.writer().writeShort(skillTemplateId);
			message.writer().writeByte(point);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void itemBodyToBag(int indexUI)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)15);
			message.writer().writeByte(indexUI);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void itemMonToBag(int indexUI)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)108);
			message.writer().writeByte(indexUI);
			session.sendMessage(message);
		}
		catch (Exception)
		{
		}
		finally
		{
			message.cleanup();
		}
	}

	public void itemBoxToBag(int indexUI)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)16);
			message.writer().writeByte(indexUI);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void itemBagToBox(int indexUI)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)17);
			message.writer().writeByte(indexUI);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void useItem(int indexUI)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)11);
			message.writer().writeByte(indexUI);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
		if (Char.getMyChar().arrItemBag[indexUI] != null && Char.getMyChar().arrItemBag[indexUI].template.type == 24)
		{
			GameScr.gI().resetButton();
			InfoDlg.showWait(string.Empty);
		}
	}

	public void saleItem(int indexUI, int quantity)
	{
		if (session == null || !session.isConnected())
		{
			return;
		}
		if (GameCanvas.msgdlg != null && GameCanvas.currentDialog == GameCanvas.msgdlg && GameCanvas.msgdlg.isWait)
		{
			return;
		}
		GameCanvas.msgdlg.pleasewait();
		Message message = null;
		try
		{
			message = new Message((sbyte)14);
			message.writer().writeByte(indexUI);
			if (quantity > 1)
			{
				message.writer().writeInt(quantity);
			}
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
			GameCanvas.endDlg();
		}
		finally
		{
			if (message != null)
			{
				message.cleanup();
			}
		}
	}

	public void buyItem(int typeUI, int indexUI, int quantity)
	{
		GameCanvas.msgdlg.pleasewait();
		Message message = null;
		try
		{
			message = new Message((sbyte)13);
			message.writer().writeByte(typeUI);
			message.writer().writeByte(indexUI);
			if (quantity > 1)
			{
				message.writer().writeInt(quantity);
			}
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void selectSkill(int skillTemplateId)
	{
		Message message = null;
		try
		{
			int actorRevision = Session_ME.CombatActorRevision;
			Char actor = Char.getMyChar();
			int actorId = actor.charID;
			message = new Message((sbyte)41);
			message.writer().writeShort(skillTemplateId);
			if (session is Session_ME activeSession)
				activeSession.TryQueueCombatMessage(message, actor, actorId, actorRevision, skillTemplateId, true);
			else
				session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void requestItem(int typeUI)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-103);
			message.writer().writeByte(typeUI);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void bagSort()
	{  
		  Handle.bagshort = true;
		Message message = null;
		try
		{
			message = messageSubCommand(-107);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void boxSort()
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-106);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void boxCoinIn(long coinIn)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-105);
			message.writer().writeLong(coinIn);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void boxCoinOut(long coinOut)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-104);
			message.writer().writeLong(coinOut);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void crystalCollect(Item[] items)
	{
		GameCanvas.msgdlg.pleasewait();
		Message message = null;
		try
		{
			message = new Message((sbyte)19);
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i] != null)
				{
					message.writer().writeByte(items[i].indexUI);
				}
			}
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void upgradeItem(Item item, Item[] items, bool isGold)
	{
		GameCanvas.msgdlg.pleasewait();
		Message message = null;
		try
		{
			message = new Message((sbyte)21);
			message.writer().writeBoolean(isGold);
			message.writer().writeByte(item.indexUI);
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i] != null)
				{
					message.writer().writeByte(items[i].indexUI);
				}
			}
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void upgradeItemAuto(Item item, Item[] items, bool isGold)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)21);
			message.writer().writeBoolean(isGold);
			message.writer().writeByte(item.indexUI);
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i] != null)
				{
					message.writer().writeByte(items[i].indexUI);
				}
			}
			message.writer().writeByte((sbyte)(-1));
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			if (message != null)
			{
				message.cleanup();
			}
		}
	}

	public void crystalCollectLock(Item[] items)
	{
		GameCanvas.msgdlg.pleasewait();
		Message message = null;
		try
		{
			message = new Message((sbyte)20);
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i] != null)
				{
					message.writer().writeByte(items[i].indexUI);
				}
			}
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void splitItem(Item item)
	{
		GameCanvas.msgdlg.pleasewait();
		Message message = null;
		try
		{
			message = new Message((sbyte)22);
			message.writer().writeByte(item.indexUI);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}
}
