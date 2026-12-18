using System;

public class GameData
{

    public sealed class __TabState
    {
        public GameData me;
        public FrameImage imgSkillIcon;
        public mHashtable listImgIcon;
        public mHashtable listbyteData;
    }

    private static void _InitTabState(__TabState s)
    {
        s.listImgIcon = new mHashtable();
        s.listbyteData = new mHashtable();
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_GameData;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_GameData = s;
                _InitTabState(s);
            }
            return s;
        }
    }
	public static int ID_START_SKILL = 0;
    private static ref GameData me => ref _S.me;
    public static ref FrameImage imgSkillIcon => ref _S.imgSkillIcon;
    public static ref mHashtable listImgIcon => ref _S.listImgIcon;
    public static ref mHashtable listbyteData => ref _S.listbyteData;

	private bool loadData;

	public static GameData gI()
	{
		return (me != null) ? me : (me = new GameData());
	}

	public static ImageIcon getImgIcon(short id)
	{
		ImageIcon imageIcon = (ImageIcon)listImgIcon.get(id + string.Empty);
		if (imageIcon == null || (imageIcon != null && imageIcon.img == null))
		{
			if (imageIcon == null)
			{
				imageIcon = new ImageIcon();
				listImgIcon.put(id + string.Empty, imageIcon);
			}
			imageIcon.id = id;
			imageIcon.isLoad = true;
			imageIcon.img = Controller.createImage(RMS.loadRMS("effect " + id));
			if (imageIcon.img == null && mSystem.currentTimeMillis() / 1000 - imageIcon.timeGetBack > 10)
			{
				imageIcon.timeGetBack = (int)(mSystem.currentTimeMillis() / 1000);
				if (id >= ID_START_SKILL)
				{
					imageIcon.img = GameCanvas.loadImage("/eff_auto/" + (id - ID_START_SKILL) + ".png");
				}
				if (imageIcon.img == null)
				{
					if (Session_ME.gI().isConnected())
					{
						Service.gI().doGetImgIcon(id);
						imageIcon.timeGetBack = (int)(mSystem.currentTimeMillis() / 1000);
					}
				}
				else
				{
					imageIcon.isLoad = false;
				}
				imageIcon.timeRemove = (int)(mSystem.currentTimeMillis() / 1000);
			}
		}
		else
		{
			imageIcon.timeRemove = (int)(mSystem.currentTimeMillis() / 1000);
		}
		return imageIcon;
	}

	public static void setImgIcon(short id, sbyte[] data)
	{
		try
		{
			ImageIcon imageIcon = (ImageIcon)listImgIcon.get(id + string.Empty);
			if (imageIcon == null)
			{
				imageIcon = new ImageIcon();
				imageIcon.id = id;
				imageIcon.isLoad = false;
			}
			listImgIcon.put(id + string.Empty, imageIcon);
			if (data.Length > 0)
			{
				imageIcon.img = Image.createImage(data, 0, data.Length);
			}
			else
			{
				imageIcon.timeGetBack = (int)(mSystem.currentTimeMillis() / 1000);
				imageIcon.isLoad = true;
			}
			imageIcon.timeRemove = (int)(mSystem.currentTimeMillis() / 1000);
		}
		catch (Exception)
		{
		}
	}
}
