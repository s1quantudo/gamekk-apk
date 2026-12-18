using Functions.Auto;
using System;
using UnityEngine;

public partial class Service
{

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
