

namespace W2
{
public class TimecountDown
{
	private long mysecond;

	public string tile;

	public bool wantdestroy;

	public short id;

	public short idIcon;

	public sbyte typeCount;

	public TimecountDown(short id, long second, string tile)
	{
		mysecond = mSystem.currentTimeMillis() + second * 1000;
		this.tile = tile;
		this.id = id;
		idIcon = -1;
	}

	public TimecountDown(short id, short idIcon, long second, string tile, sbyte type)
	{
		mysecond = mSystem.currentTimeMillis() + second * 1000;
		this.tile = tile;
		this.id = id;
		this.idIcon = idIcon;
		typeCount = type;
		if (typeCount == 0)
		{
			mysecond = second;
		}
	}

	public void paint(mGraphics g, int x, int y)
	{
		if (idIcon == -1)
		{
			if (typeCount == 1)
			{
				int num = (int)((mysecond - mSystem.currentTimeMillis()) / 1000);
				if (num > 0)
				{
					mFont.tahoma_7.drawString(g, tile + " : " + converSecon2hours(num), x - 5, y + 1, 1);
					mFont.tahoma_7_white.drawString(g, tile + " : " + converSecon2hours(num), x - 4, y, 1);
				}
			}
			else
			{
				mFont.tahoma_7.drawString(g, tile, x + 1, y + 1, 1);
				mFont.tahoma_7_white.drawString(g, tile, x, y, 1);
			}
			return;
		}
		MyImage myImage = (MyImage)SmallImage.imgNew.get(id + string.Empty);
		if (myImage == null)
		{
			myImage = new MyImage();
			myImage.idImage = id;
			SmallImage.imgNew.put(myImage.idImage + string.Empty, myImage);
			myImage.img = SmallImage.checkloadImageres(id);
			if (myImage.img == null)
			{
				myImage.img = Controller.createImage(RMS.loadRMS(id + string.Empty));
				if (myImage.img == null)
				{
					myImage.timerequest = mSystem.currentTimeMillis();
					Service.gI().requestIcon(id);
				}
			}
		}
		else if (myImage.img == null && mSystem.currentTimeMillis() - myImage.timerequest > 60000)
		{
			myImage.timerequest = mSystem.currentTimeMillis();
			Service.gI().requestIcon(id);
		}
		if (myImage != null && myImage.img != null)
		{
			if (typeCount == 0)
			{
				int width = mFont.tahoma_7.getWidth(tile + " : ");
				g.drawImage(myImage.img, x - width - myImage.img.getWidth() * 2, y + mGraphics.getImageHeight(myImage.img) / 4, 0);
				mFont.tahoma_7.drawString(g, tile, x - width - myImage.img.getWidth() * 2 + 1 + mGraphics.getImageWidth(myImage.img), y + 1 + mGraphics.getImageHeight(myImage.img) / 4, 0);
				mFont.tahoma_7_white.drawString(g, tile, x - width - myImage.img.getWidth() * 2 + mGraphics.getImageWidth(myImage.img), y + mGraphics.getImageHeight(myImage.img) / 4, 0);
			}
			else if (typeCount == 1)
			{
				int totalSeconds = (int)((mysecond - mSystem.currentTimeMillis()) / 1000);
				int width2 = mFont.tahoma_7.getWidth(converSecon2hours(totalSeconds) + ":");
				g.drawImage(myImage.img, x - width2 - myImage.img.getWidth() * 2, y + mGraphics.getImageHeight(myImage.img) / 4, 0);
				mFont.tahoma_7.drawString(g, " : " + converSecon2hours(totalSeconds), x - width2 - myImage.img.getWidth() * 2 + 1 + mGraphics.getImageWidth(myImage.img), y + 1 + mGraphics.getImageHeight(myImage.img) / 4, 0);
				mFont.tahoma_7_white.drawString(g, " : " + converSecon2hours(totalSeconds), x - width2 - myImage.img.getWidth() * 2 + mGraphics.getImageWidth(myImage.img), y + mGraphics.getImageHeight(myImage.img) / 4, 0);
			}
		}
	}

	public void setsecond(long second)
	{
		mysecond = mSystem.currentTimeMillis() + second * 1000;
	}

	public void update()
	{
		if (typeCount == 1 && mSystem.currentTimeMillis() - mysecond >= 0)
		{
			wantdestroy = true;
		}
	}

	public static string converSecon2hours(int totalSeconds)
	{
		int num = totalSeconds % 60;
		int num2 = totalSeconds / 60;
		int num3 = num2 % 60;
		int num4 = num2 / 60;
		if (num4 > 0)
		{
			return num4 + ":" + num3;
		}
		if (num3 > 0)
		{
			return num3 + ":" + num;
		}
		if (num < 0)
		{
			return "0:" + num;
		}
		return num + string.Empty;
	}
}
}
