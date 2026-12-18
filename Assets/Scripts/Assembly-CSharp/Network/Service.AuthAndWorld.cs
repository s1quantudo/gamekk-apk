using Functions.Auto;
using System;
using UnityEngine;

public partial class Service
{

	public void adminMove(int mapId)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-70);
			message.writer().writeByte(mapId);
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

	public void requestClanMember()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-112);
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

	/// <summary>Gửi yêu cầu danh sách gia tộc lên server (feature 4 trong messageSubNew).</summary>
	public void requestClanList()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-124));
			message.writer().writeByte(4); // feature = 4
			message.writer().writeByte(1);             // action = 1: request list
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

	/// <summary>Gửi yêu cầu xin vào gia tộc theo tên (feature 4, action 2).</summary>
	public void requestJoinClan(string clanName)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-124));
			message.writer().writeByte(4); // feature = 4
			message.writer().writeByte(2); // action = 2: xin vào
			message.writer().writeUTF(clanName);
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

	public void requestClanJoinList()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-124));
			message.writer().writeByte(4); // feature = 4
			message.writer().writeByte(3); // action = 3: danh sach xin vao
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

	public void clearClanJoinList()
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-124));
			message.writer().writeByte(4); // feature = 4
			message.writer().writeByte(4); // action = 4: xoa danh sach xin vao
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

	public void answerClanJoinRequest(string name, bool accept)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-124));
			message.writer().writeByte(4); // feature = 4
			message.writer().writeByte(5); // action = 5: duyet/tu choi
			message.writer().writeUTF(name);
			message.writer().writeBoolean(accept);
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

	/// <summary>Gửi yêu cầu thông tin phiên DCTK (feature 5, action 1).</summary>
	public void requestDCTKInfo(sbyte type)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-124));
			message.writer().writeByte(5); // feature = 5
			message.writer().writeByte(1); // action = 1: info
			message.writer().writeByte(type);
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

	/// <summary>Gửi yêu cầu đặt cược DCTK (feature 5, action 2).</summary>
	public void requestDCTKBet(sbyte type, sbyte choice, int money)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-124));
			message.writer().writeByte(5); // feature = 5
			message.writer().writeByte(2); // action = 2: bet
			message.writer().writeByte(type);
			message.writer().writeByte(choice);
			message.writer().writeInt(money);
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

	/// <summary>Gửi yêu cầu lịch sử DCTK (feature 5, action 3).</summary>
	public void requestDCTKHistory(sbyte type)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-124));
			message.writer().writeByte(5); // feature = 5
			message.writer().writeByte(3); // action = 3: history
			message.writer().writeByte(type);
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
	public void login(string username, string pass, string version)
	{
		gI().setClientType();
		try
		{
			Message message = messageNotLogin(-127);
			message.writer().writeUTF(username);
			message.writer().writeUTF(pass);
			message.writer().writeUTF(version);
			message.writer().writeUTF(string.Empty);
			message.writer().writeUTF(string.Empty);
			string clientRandom = RMS.loadRMSString("random");
			message.writer().writeUTF(clientRandom);
			message.writer().writeByte(GameMidlet.serverLogin);
			session.sendMessage(message);
			message.cleanup();
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void requestRegisterNew(string username, string pass, string email)
	{
		try
		{
			Message message = new Message((sbyte)118);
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

	public void requestForgetPass(string username)
	{
		try
		{
			Message message = messageNotLogin(-122);
			message.writer().writeUTF(username);
			session.sendMessage(message);
			message.cleanup();
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void requestForgetPassByIMEI(string username, string IMEI, string newpass)
	{
		try
		{
			Message message = messageNotLogin(-121);
			message.writer().writeUTF(username);
			message.writer().writeUTF(IMEI);
			message.writer().writeUTF(newpass);
			session.sendMessage(message);
			message.cleanup();
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

	public void requestChangeMap()
	{
		if (global::Functions.Auto.CaveFarmPort.Local.TryPrepareNative(global::Functions.Auto.Handle.T as global::Functions.Auto.TanSat, out int caveX, out int caveY)) charMove(caveX, caveY);
		Message message = new Message((sbyte)(-17));
		try // GKK-PATCH
		{
			message.writer().writeByte(TileMap.mapID);
			message.writer().writeShort(Char.getMyChar().cx);
			message.writer().writeShort(Char.getMyChar().cy);
		}
		catch (Exception)
		{
		}
		session.sendMessage(message);
		message.cleanup();
	}

	public void requestChangeZone(int zoneId, int indexUI)
	{
		Message message = new Message((sbyte)28);
		try
		{
			message.writer().writeByte(zoneId);
			message.writer().writeByte(indexUI);
			session.sendMessage(message);
			message.cleanup();
		}
		catch (Exception)
		{
		}
	}

	public void syncLastMove(int x, int y)
	{
		xx = x;
		yy = y;
	}

	public void charMove(int xSend, int ySend)
    {
        try
        {
            if (xSend - xx != 0 || ySend - yy != 0)
            {
                Message message = new Message(1);
                message.writer().writeShort(xSend);
                message.writer().writeShort(ySend);
                xx = xSend;
                yy = ySend;
                session.sendMessage(message);
                message.cleanup();
            }
        }
        catch (Exception)
        {
        }
    }

	public void charMove(string pos, int xSend, int ySend)
	{
		try
		{
			if (xSend - xx != 0 || ySend - yy != 0)
			{
				Message message = new Message((sbyte)1);
				message.writer().writeShort(xSend);
				message.writer().writeShort(ySend);
				xx = xSend;
				yy = ySend;
				session.sendMessage(message);
				message.cleanup();
			}
		}
		catch (Exception)
		{
		}
	}

	public void selectCharToPlay(string charname)
	{
		Message message = new Message((sbyte)(-28));
		try
		{
			message.writer().writeByte((sbyte)(-126));
			message.writer().writeUTF(charname);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		session.sendMessage(message);
	}

	public void selectZone(sbyte sub, int value)
	{
	}

	public void createChar(string name, int gender, int hair)
	{
		Message message = new Message((sbyte)(-28));
		try
		{
			message.writer().writeByte((sbyte)(-125));
			message.writer().writeUTF(name);
			message.writer().writeByte(gender);
			message.writer().writeByte(hair);
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
		session.sendMessage(message);
	}
}
