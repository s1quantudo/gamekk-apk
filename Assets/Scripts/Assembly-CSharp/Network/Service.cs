using Functions.Auto;
using System;
using UnityEngine;

public partial class Service
{

    public sealed class __TabState
    {
        public Service instance;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Service;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Service = s;
            }
            return s;
        }
    }
	private ISession session = Session_ME.gI();
    protected static ref Service instance => ref _S.instance;

	private int xx;

	private int yy;

	public const sbyte KHAMNGOC = 0;

	public const sbyte LUYENNGOC = 1;

	public const sbyte GOTNGOC = 2;

	public const sbyte THAONGOC = 3;

	public static Service gI()
	{
		if (instance == null)
		{
			instance = new Service();
		}
		return instance;
	}


	public void featurePanelAction(sbyte feature, sbyte tab, sbyte action, short index)
	{
		Message message = null;
		try
		{
			message = new Message(Cmd.FEATURE_UI_ACTION);
			message.writer().writeByte(feature);
			message.writer().writeByte(tab);
			message.writer().writeByte(action);
			message.writer().writeShort(index);
			session.sendMessage(message);
		}
		catch (System.Exception ex)
		{
			Out.println("featurePanelAction " + ex.ToString());
		}
		finally
		{
			if (message != null)
			{
				message.cleanup();
			}
		}
	}

	public void chatClan(string text, bool hasItem, sbyte itemSource, int itemIndex)
	{
		Message message = null;
		try
		{
			message = new Message((sbyte)(-19));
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

	public void clearTask()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-98);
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

	public void clanPlease(int charId)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-61);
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

	public void acceptInviteClan(int playerMapId)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-62);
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

	public void clanInvite(int charId)
	{
		Message message = null;
		try
		{
			message = messageSubCommand(-63);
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

	public void requestClanInfo()
	{
		Message message = null;
		try
		{
			message = messageNotMap(-113);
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

	public Message messageNotLogin(sbyte command)
	{
		Message message = new Message((sbyte)(-29));
		message.writer().writeByte(command);
		return message;
	}

	public Message messageNotMap(sbyte command)
	{
		Message message = new Message((sbyte)(-28));
		message.writer().writeByte(command);
		return message;
	}

	public void changeName(string name, int id)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-97);
			message.writer().writeInt(id);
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

	public void requestIcon(int id)
	{
		Message message = null;
		try
		{
			message = messageNotMap(-115);
			message.writer().writeInt(id);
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

	public static Message messageSubCommand(sbyte command)
	{
		Message message = new Message((sbyte)(-30));
		message.writer().writeByte(command);
		return message;
	}

	public void setClientType()
	{
		try
		{
			Message message = messageNotLogin(-125);
			GameMidlet.CLIENT_TYPE = 4;
			if (mGraphics.zoomLevel == 1)
			{
				GameMidlet.CLIENT_TYPE = 0;
			}
			message.writer().writeByte(GameMidlet.CLIENT_TYPE);
			message.writer().writeByte(mGraphics.zoomLevel);
			message.writer().writeBoolean(GameCanvas.isGPRS);
			message.writer().writeInt(GameCanvas.w);
			message.writer().writeInt(GameCanvas.h);
			message.writer().writeBoolean(TField.isQwerty);
			message.writer().writeBoolean(GameCanvas.isTouch);
			message.writer().writeUTF("iphone platform xxx|GameKK_UnifiedAPK");
			message.writer().writeInt(0);
			message.writer().writeByte(0);
			message.writer().writeByte(mResources.languageID);
			message.writer().writeInt(GameMidlet.userProvider);
			OfflineAutoScr.ResetServerCaps();
			message.writer().writeUTF(GameMidlet.clientAgent);
			message.writer().writeInt(0x474B4B58);
			message.writer().writeByte(2);
			message.writer().writeByte(1);
			session.sendMessage(message);
			message.cleanup();
		}
		catch (Exception ex)
		{
			Out.println(ex.Message + ex.StackTrace);
		}
	}

}
