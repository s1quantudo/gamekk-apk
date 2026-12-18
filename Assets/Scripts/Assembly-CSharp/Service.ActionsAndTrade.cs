using Functions.Auto;
using System;
using UnityEngine;

public partial class Service
{

	public void openFindParty()
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-77);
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

	public void openUIZone()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)36);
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

	public void requestSelfDie()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-109));
			message.writer().writeByte(1);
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

	public void useItemChangeMap(int indexUI, int indexMenu)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)12);
			message.writer().writeByte(indexUI);
			message.writer().writeByte(indexMenu);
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

	public void openMenu(int npcId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)40);
			message.writer().writeShort(npcId);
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

	public void menu(sbyte typeclose, int npcId, int menuId, int optionId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)29);
			message.writer().writeByte(typeclose);
			message.writer().writeByte(npcId);
			message.writer().writeByte(menuId);
			message.writer().writeByte(optionId);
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

	public void menuId(short menuId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)34);
			message.writer().writeShort(menuId);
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

	public void textBoxId(short menuId, string str)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)92);
			message.writer().writeShort(menuId);
			message.writer().writeUTF(str);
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

	public void acceptInviteTrade(int playerMapId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)44);
			message.writer().writeInt(playerMapId);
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

	public void acceptInviteTestDun(int playerMapId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)99);
			message.writer().writeInt(playerMapId);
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

	public void acceptInviteTestGT(int playerMapId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)106);
			message.writer().writeInt(playerMapId);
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

	public void sendUIConfirmID(int Id)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)107);
			message.writer().writeByte(Id);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.StackTrace);
		}
		finally
		{
			message.cleanup();
		}
	}

	public void acceptInviteTest(int playerMapId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)66);
			message.writer().writeInt(playerMapId);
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

	public void cancelInviteTrade()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)56);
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

	public void cancelTrade()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)57);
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

	public void tradeAccept()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)46);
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

	public void tradeItemLock(long coin, Item[] items)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)45);
			message.writer().writeLong(coin);
			int num = 0;
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i] != null)
				{
					num++;
				}
			}
			message.writer().writeByte(num);
			for (int j = 0; j < items.Length; j++)
			{
				if (items[j] != null)
				{
					message.writer().writeByte(items[j].indexUI);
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

	public void sendPlayerAttack(MyVector vMob, MyVector vChar, int type)
	{
		TrySendPlayerAttack(vMob, vChar, type);
	}

	internal bool TrySendPlayerAttack(MyVector vMob, MyVector vChar, int type)
	{
		int actorRevision = Session_ME.CombatActorRevision;
		try
		{
			Message message = null;
			if (type == 0)
			{
				return false;
			}
			if (vMob.size() > 0 && vChar.size() > 0)
			{
				switch (type)
				{
				case 1:
					message = new Message((sbyte)4);
					break;
				case 2:
					message = new Message((sbyte)73);
					break;
				}
				message.writer().writeByte(vMob.size());
				for (int i = 0; i < vMob.size(); i++)
				{
					Mob mob = (Mob)vMob.elementAt(i);
					message.writer().writeByte(mob.mobId);
				}
				for (int j = 0; j < vChar.size(); j++)
				{
					Char obj = (Char)vChar.elementAt(j);
					if (obj != null)
					{
						message.writer().writeInt(obj.charID);
					}
					else
					{
						message.writer().writeInt(-1);
					}
				}
			}
			else if (vMob.size() > 0)
			{
				message = new Message((sbyte)60);
				for (int k = 0; k < vMob.size(); k++)
				{
					Mob mob2 = (Mob)vMob.elementAt(k);
					message.writer().writeByte(mob2.mobId);
				}
			}
			else if (vChar.size() > 0)
			{
				message = new Message((sbyte)61);
				for (int l = 0; l < vChar.size(); l++)
				{
					Char obj2 = (Char)vChar.elementAt(l);
					message.writer().writeInt(obj2.charID);
				}
			}
			if (message == null) return false;
			if (message.command == 60 && session is Session_ME activeSession)
			{
				// Use only the selected, learned PvE skill; an unknown/unusable skill is not replaced.
				Char actor = Char.getMyChar();
				int actorId = actor.charID;
				Skill skill = actor.myskill;
				int skillId = skill != null && skill.template != null && skill.template.type == 1 &&
					skill.template.id >= 0 && (skill.template.maxPoint == 0 || (skill.template.maxPoint > 0 && skill.point > 0)) &&
					actor.vSkillFight != null && actor.vSkillFight.contains(skill) ? skill.template.id : -1;
				return activeSession.TryQueueCombatMessage(message, actor, actorId, actorRevision, skillId, false);
			}
			session.sendMessage(message);
			return true;
		}
		catch (Exception)
		{
			Out.println("loi send attt ");
			return false;
		}
	}

	public void pickItem(int itemMapId)
	{
		Message message = null;
		ItemMap itemMap = null;
		for (int i = 0; i < GameScr.vItemMap.size(); i++)
		{
			itemMap = (ItemMap)GameScr.vItemMap.elementAt(i);
		}
		try
		{
			message = new Message((sbyte)(-14));
			message.writer().writeShort(itemMapId);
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

	public void throwItem(int index)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-12));
			message.writer().writeByte(index);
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

	public void returnTownFromDead()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-9));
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

	public void wakeUpFromDead()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-10));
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

	public void getTask(int npcTemplateId, int menuId, int optionId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)47);
			message.writer().writeByte(npcTemplateId);
			message.writer().writeByte(menuId);
			if (optionId >= 0)
			{
				message.writer().writeByte(optionId);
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

	public void chat(string text)
	{
		chat(text, false, -1, -1);
	}

	public void chat(string text, bool hasItem, sbyte itemSource, int itemIndex)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-23));
			message.writer().writeUTF(text);
			if (hasItem)
			{
				message.writer().writeByte(1);
				message.writer().writeByte(itemSource);
				message.writer().writeByte(itemIndex);
			}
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


	public void updateData()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-122);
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

	public void updateMap()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-121);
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

	public void updateSkill()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-120);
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

	public void updateItem()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-119);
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

	public void clientOk()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-101);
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

	public void tradeInvite(int charId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)43);
			message.writer().writeInt(charId);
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
