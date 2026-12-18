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
}
