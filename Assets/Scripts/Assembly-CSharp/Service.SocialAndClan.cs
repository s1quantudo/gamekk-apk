using Functions.Auto;
using System;
using UnityEngine;

public partial class Service
{

	public void addFriend(string name)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)59);
			message.writer().writeUTF(name);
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

	public void addPartyAccept(int charId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)80);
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

	public void addPartyCancel(int charId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)81);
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

	public void testInvite(int charId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)65);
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

	public void addCuuSat(int charId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)68);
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

	public void buffLive(int charId)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-79);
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

	public void addParty(string name)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)79);
			message.writer().writeUTF(name);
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

	public void requestMaptemplate(int maptemplateId)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-109);
			message.writer().writeByte(maptemplateId);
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

	public void changePk(int typePk)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-93);
			message.writer().writeByte(typePk);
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

	public void changeTeamLeader(int index)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-87);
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

	public void moveMember(int index)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-86);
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

	public void sendUseSkillMyBuff()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)74);
			message.writer().writeByte(Char.getMyChar().cdir);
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

	public void createParty()
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-88);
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

	public void lockParty(bool isLock)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-76);
			message.writer().writeBoolean(isLock);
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

	public void outParty()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)83);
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

	public void requestFriend()
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-85);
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

	public void requestMatchInfo(int zoneid)
	{
		Message message = null;
		try
		{
			Out.println("zone id: " + zoneid);
			message = new Message((sbyte)100);
			message.writer().writeByte(zoneid);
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

	public void requestPlayerInfo(MyVector chars)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)25);
			message.writer().writeByte(chars.size());
			for (int i = 0; i < chars.size(); i++)
			{
				Char obj = (Char)chars.elementAt(i);
				message.writer().writeInt(obj.charID);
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

	public void requestEnemies()
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-84);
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

	public void removeFriend(string name)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-83);
			message.writer().writeUTF(name);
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

	public void pleaseInputParty(string str)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)23);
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

	public void acceptPleaseParty(string str)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)24);
			message.writer().writeUTF(str);
			message.writer().writeBoolean(true);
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

	public void rejectPleaseParty(string str)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)24);
			message.writer().writeUTF(str);
			message.writer().writeBoolean(false);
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

	private void writeChatItemRequest(Message message, bool hasItem, sbyte itemSource, int itemIndex)
	{
		message.writer().writeByte(hasItem ? 1 : 0);
		if (hasItem)
		{
			message.writer().writeByte(itemSource);
			message.writer().writeByte(itemIndex);
		}
	}

	private void writeChatVoicePayload(Message message, short durationMs, sbyte codec, byte[] audioData)
	{
		message.writer().writeByte(VoiceChatData.EXTRA_TYPE);
		message.writer().writeByte(codec);
		message.writer().writeShort(durationMs);
		message.writer().writeShort(audioData.Length);
		message.writer().writeUnsignedByte(audioData);
	}

	public void chatVoicePublic(short durationMs, sbyte codec, byte[] audioData)
	{
		chatVoice((sbyte)(-23), null, durationMs, codec, audioData);
	}

	public void chatVoiceParty(short durationMs, sbyte codec, byte[] audioData)
	{
		chatVoice((sbyte)(-20), null, durationMs, codec, audioData);
	}

	public void chatVoiceGlobal(short durationMs, sbyte codec, byte[] audioData)
	{
		chatVoice((sbyte)(-21), null, durationMs, codec, audioData);
	}

	public void chatVoiceClan(short durationMs, sbyte codec, byte[] audioData)
	{
		chatVoice((sbyte)(-19), null, durationMs, codec, audioData);
	}

	public void chatVoicePrivate(string to, short durationMs, sbyte codec, byte[] audioData)
	{
		chatVoice((sbyte)(-22), to, durationMs, codec, audioData);
	}

	private void chatVoice(sbyte command, string to, short durationMs, sbyte codec, byte[] audioData)
	{
		Message message = null;
		try
		{
			if (audioData == null || audioData.Length <= 0 || audioData.Length > VoiceChatData.MAX_ENCODED_BYTES)
			{
				return;
			}
			int seconds = System.Math.Max(1, ((int)durationMs + 999) / 1000);
			message = new Message(command);
			if (command == -22)
			{
				message.writer().writeUTF(to);
			}
			message.writer().writeUTF(seconds + "\"");
			writeChatItemRequest(message, false, -1, -1);
			writeChatVoicePayload(message, durationMs, codec, audioData);
			session.sendMessage(message);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		finally
		{
			if (message != null) message.cleanup();
		}
	}

	public void chatParty(string text, bool hasItem, sbyte itemSource, int itemIndex)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-20));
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

	public void chatGlobal(string text, bool hasItem, sbyte itemSource, int itemIndex)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-21));
			message.writer().writeUTF(text);
			if (hasItem)
			{
				message.writer().writeByte(2);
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

	public void chatPrivate(string to, string text, bool hasItem, sbyte itemSource, int itemIndex)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-22));
			message.writer().writeUTF(to);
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

	public void sendCardInfo(string NAP, string PIN)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-99);
			message.writer().writeUTF(NAP);
			message.writer().writeUTF(PIN);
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

	public void saveRms(string key, sbyte[] data, sbyte type)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-67);
			message.writer().writeUTF(key);
			message.writer().writeInt(data.Length);
			message.writer().write(data);
			message.writer().writeByte(type);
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

	public void loadRMS(string key)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-65);
			message.writer().writeUTF(key);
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

	public void acceptPleaseClan(int playerMapId)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-60);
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

	public void changeClanType(string name, int type)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-94);
			message.writer().writeUTF(name);
			message.writer().writeByte(type);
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

	public void changeClanAlert(string str)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-95);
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

	public void inputCoinClan(int coin)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-90);
			message.writer().writeInt(coin);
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

	public void outputCoinClan(int coin)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-89);
			message.writer().writeInt(coin);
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

	public void requestClanItem()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-111);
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

	public void requestClanLog()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-114);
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

	public void moveOutClan(string name)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-93);
			message.writer().writeUTF(name);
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

	public void outClan()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-92);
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

	public void clanUpLevel()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-91);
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

	public void viewInfo(string cName)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)93);
			message.writer().writeUTF(cName);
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

	public void inviteClanDun(string name)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-87);
			message.writer().writeUTF(name);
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

	public void doConvertUpgrade(int index1, int index2, int index3)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-88);
			message.writer().writeByte(index1);
			message.writer().writeByte(index2);
			message.writer().writeByte(index3);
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

	public void openLockAccProtect(int pass2)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-103);
			message.writer().writeInt(pass2);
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

	public void inviteClanBattlefield(string name)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-70);
			message.writer().writeUTF(name);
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

	public void acceptClanBattlefield()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-68);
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

	public void inviteClanBattlefieldAll()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-69);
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

	public void unlockClanItem()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-62);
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

	public void inputNumSplit(int indexItem, int numSplit)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-85);
			message.writer().writeByte(indexItem);
			message.writer().writeInt(numSplit);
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

	public void activeAccProtect(int pass)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-105);
			message.writer().writeInt(pass);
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

	public void updateActive(int passOld, int passNew)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-104);
			message.writer().writeInt(passOld);
			message.writer().writeInt(passNew);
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

	public void clearAccProtect(int pass)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-102);
			message.writer().writeInt(pass);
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

	public void rewardPB()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-82);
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

	public void adminChat(string text)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-78);
			message.writer().writeUTF(text);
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

	public void rewardCT()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-79);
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

	public void sendToSaleItem(Item item, long value)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)102);
			message.writer().writeByte(item.indexUI);
			message.writer().writeLong(value);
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

	public void requestItemAuction(int itemId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)104);
			message.writer().writeInt(itemId);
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

	public void buyItemAuction(int itemId)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)105);
			message.writer().writeInt(itemId);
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

	public void selectCard()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-72);
			message.writer().writeByte(GameScr.indexSelect);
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

	public void sendClanItem(string name)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-61);
			message.writer().writeByte(GameScr.indexSelect);
			message.writer().writeUTF(name);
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

	public void useClanItem()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-60);
			message.writer().writeByte(GameScr.indexSelect);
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

	public void luyenthach(Item[] items)
	{
		GameCanvas.msgdlg.pleasewait();
		Message message = null;
		try
		{
			message = new Message((sbyte)110);
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i] != null && (items[i].template.id == 10 || items[i].template.id == 11))
				{
					message.writer().writeByte(items[i].indexUI);
					break;
				}
			}
			for (int j = 0; j < items.Length; j++)
			{
				if (items[j] != null && (items[j].template.id == 455 || items[j].template.id == 456))
				{
					message.writer().writeByte(items[j].indexUI);
				}
			}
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

	public void tinhluyen(Item it, Item[] items)
	{
		GameCanvas.msgdlg.pleasewait();
		Message message = null;
		try
		{
			message = new Message((sbyte)111);
			message.writer().writeByte(it.indexUI);
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i] != null && (items[i].template.id == 455 || items[i].template.id == 456 || items[i].template.id == 457))
				{
					message.writer().writeByte(items[i].indexUI);
				}
			}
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

	public void dichchuyen(Item it, Item[] items)
	{
		GameCanvas.msgdlg.pleasewait();
		Message message = null;
		try
		{
			message = new Message((sbyte)112);
			message.writer().writeByte(it.indexUI);
			int num = 0;
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i] != null && items[i].template.id == 454)
				{
					message.writer().writeByte(items[i].indexUI);
					num++;
				}
			}
			if (num < 20)
			{
				GameCanvas.startOKDlg(mResources.NOT_ENOUGH_DICHCHUYEN);
			}
			else
			{
				session.sendMessage(message);
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			message.cleanup();
		}
	}

	public void sendCatkeo(int id)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)113);
			message.writer().writeShort(id);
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

	public void ChucTet(string to, string loichuc, byte type)
	{
		Message message = null;
		string value = to + " " + loichuc;
		try
		{
			message = new Message((sbyte)(-21));
			message.writer().writeUTF(value);
			message.writer().writeByte(0);
			message.writer().writeByte(type);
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

	public void SendCapcha(short idRe, string capcha)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)118);
			message.writer().writeUTF(capcha);
			message.writer().writeShort(idRe);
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

	public void sendAttackMobFast(short idMonter)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)119);
			message.writer().writeByte(idMonter);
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

	public void requestRegister(string username, string pass, string email)
	{
		try
		{
			Message message = messageNotLogin(-123);
			message.writer().writeUTF(username);
			message.writer().writeUTF(pass);
			message.writer().writeUTF(email);
			session.sendMessage(message);
			message.cleanup();
		}
		catch (Exception)
		{
		}
	}

	public void requestChangePass(string username, string oldpass, string newpass)
	{
		try
		{
			Message message = messageNotLogin(120);
			message.writer().writeUTF(username);
			message.writer().writeUTF(oldpass);
			message.writer().writeUTF(newpass);
			session.sendMessage(message);
			message.cleanup();
		}
		catch (Exception)
		{
		}
	}

	public void requestForgetPassByIMEI(string username, string email, string IMEI2, string IMEI3, string IMEI4)
	{
		try
		{
			Message message = messageNotLogin(-121);
			message.writer().writeUTF(username);
			message.writer().writeUTF(email);
			message.writer().writeUTF(IMEI2);
			message.writer().writeUTF(IMEI3);
			message.writer().writeUTF(IMEI4);
			session.sendMessage(message);
			message.cleanup();
		}
		catch (Exception)
		{
		}
	}

	public void requestRegister(string IMEI1)
	{
		try
		{
			Message message = messageNotLogin(-126);
			message.writer().writeUTF(IMEI1);
			session.sendMessage(message);
			message.cleanup();
		}
		catch (Exception)
		{
		}
	}

	public void requestRegisterIME(string username, string pass, string email)
	{
		try
		{
			Message message = messageNotLogin(-123);
			message.writer().writeUTF(username);
			message.writer().writeUTF(pass);
			message.writer().writeUTF(email);
			session.sendMessage(message);
			message.cleanup();
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void requestRanked(sbyte index, string name)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)121);
			message.writer().writeByte(index);
			message.writer().writeUTF(name);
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

	public void request_imgEffAuto(sbyte type, short id)
	{
		Message message = null;
		try
		{
			message = messageNotMap(122);
			message.writer().writeByte(type);
			message.writer().writeByte(id);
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

	public void luckyDraw(short type, string money, sbyte typeLucky)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)92);
			message.writer().writeShort(type);
			message.writer().writeUTF(money);
			message.writer().writeByte(typeLucky);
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

	public void info_Kiemduyet(string name, string ngaysinh, string diachi, string cmnd, string ngaycap, string noicap, string email)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)123);
			message.writer().writeUTF(name);
			message.writer().writeUTF(ngaysinh);
			message.writer().writeUTF(diachi);
			message.writer().writeUTF(cmnd);
			message.writer().writeUTF(ngaycap);
			message.writer().writeUTF(noicap);
			message.writer().writeUTF(email);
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

	public void send_Captcha(sbyte type)
	{
		Message message = null;
		try
		{
			message = messageNotMap(122);
			message.writer().writeByte(4);
			message.writer().writeByte(type);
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

	public void ngockham(sbyte type, Item item, Item ngoc, Item[] items)
	{
		GameCanvas.msgdlg.pleasewait();
		Message message = null;
		try
		{
			message = new Message((sbyte)124);
			message.writer().writeByte(type);
			if (type == 0)
			{
				message.writer().writeByte(item.indexUI);
				message.writer().writeByte(ngoc.indexUI);
				for (int i = 0; i < items.Length; i++)
				{
					if (items[i] != null)
					{
						message.writer().writeByte(items[i].indexUI);
					}
				}
			}
			else if (type == 1)
			{
				message.writer().writeByte(ngoc.indexUI);
				for (int j = 0; j < items.Length; j++)
				{
					if (items[j] != null)
					{
						message.writer().writeByte(items[j].indexUI);
					}
				}
			}
			else if (type == 2 || type == 3)
			{
				message.writer().writeByte(ngoc.indexUI);
			}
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

	public void giaodo(Item[] items)
	{
		GameCanvas.msgdlg.pleasewait();
		Message message = null;
		try
		{
			message = new Message((sbyte)126);
			for (int i = 0; i < items.Length; i++)
			{
				if (items[i] != null)
				{
					message.writer().writeByte(items[i].indexUI);
				}
			}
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

	public void doGetImgIcon(short id)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)125);
			message.writer().writeByte(1);
			message.writer().writeShort(id);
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

	public void doGetByteData(int id)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)125);
			message.writer().writeByte(2);
			message.writer().writeShort(id);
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

	public void sendGPS()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-59);
			message.writer().writeUTF(GameMidlet.longitude);
			message.writer().writeUTF(GameMidlet.latitude);
			session.sendMessage(message);
		}
		catch (Exception)
		{
		}
	}

	public void doRemoveVithu(int id)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)117);
			message.writer().writeByte((sbyte)0);
			message.writer().writeByte(id);
			session.sendMessage(message);
		}
		catch (Exception)
		{
		}
	}
}
