using System.Collections.Generic;
using W4.AutoX6;

namespace W4
{
public class Skill
{
	public const sbyte ATT_STAND = 0;

	public const sbyte ATT_FLY = 1;

	public const sbyte SKILL_AUTO_USE = 0;

	public const sbyte SKILL_CLICK_USE_ATTACK = 1;

	public const sbyte SKILL_CLICK_USE_BUFF = 2;

	public const sbyte SKILL_CLICK_NPC = 3;

	public const sbyte SKILL_CLICK_LIVE = 4;

	public SkillTemplate template;

	public short skillId;

	public int point;

	public int level;

	public int coolDown;

	public long lastTimeUseThisSkill;

	public int dx;

	public int dy;

	public int maxFight;

	public int manaUse;

	public SkillOption[] options;

	public bool paintCanNotUseSkill;

	public static Skill me;

	public static Skill gI()
	{
		return (me != null) ? me : (me = new Skill());
	}

	public string strTimeReplay()
	{
		if (coolDown % 1000 == 0)
		{
			return coolDown / 1000 + string.Empty;
		}
		int num = coolDown % 1000;
		return coolDown / 1000 + "." + ((num % 100 != 0) ? (num / 10) : (num / 100));
	}

	private static readonly Dictionary<int, int> resolvedButtonIconCache = new Dictionary<int, int>();

	private static int ResolveButtonIconId(int rawIconId)
	{
		if (rawIconId <= 0)
		{
			return rawIconId;
		}
		int key = (mGraphics.zoomLevel << 24) | (rawIconId & 0xFFFFFF);
		int cached;
		if (resolvedButtonIconCache.TryGetValue(key, out cached))
		{
			return cached;
		}
		int btnIconId = (rawIconId < 1000) ? (30000 + rawIconId) : ((rawIconId < 10000) ? (300000 + rawIconId) : -1);
		int resolved = rawIconId;
		if (btnIconId > 0 && GameCanvas.loadImage("/x" + mGraphics.zoomLevel + "/Small" + btnIconId) != null)
		{
			resolved = btnIconId;
		}
		resolvedButtonIconCache[key] = resolved;
		return resolved;
	}

	public void paint(int x, int y, mGraphics g)
	{
		if (template != null)
		{
			SmallImage.drawSmallImage(g, ResolveButtonIconId(template.iconId), x, y, 0, StaticObj.VCENTER_HCENTER);
		}
		long currentTimeMillis = mSystem.getCurrentTimeMillis();
		long elapsed = currentTimeMillis - lastTimeUseThisSkill;
		if (elapsed < coolDown)
		{
			// Hiển thị icon trạng thái hồi skill (302238) đè lên icon skill
			SmallImage.drawSmallImage(g, 302238, x, y, 0, StaticObj.VCENTER_HCENTER);
			// Tính thời gian còn lại (ms) và hiển thị dạng x.x
			long remaining = coolDown - elapsed;
			int totalTenths = (int)(remaining / 100); // đơn vị 0.1 giây
			int secs = totalTenths / 10;
			int tenths = totalTenths % 10;
			string timeStr = secs + "." + tenths;
			mFont.tahoma_7b_white.drawString(g, timeStr, x + 3, y - 8, mFont.CENTER);
		}
		else
		{
			paintCanNotUseSkill = false;
		}
	}

	public bool isCooldown()
	{
		long currentTimeMillis = mSystem.getCurrentTimeMillis();
		long num = currentTimeMillis - lastTimeUseThisSkill;
		if (num < coolDown)
		{
			return true;
		}
		return false;
	}

	public bool isCooldown(long add)
	{
		return mSystem.getCurrentTimeMillis() - lastTimeUseThisSkill < coolDown + add;
	}

	public void Paint(int type = 0)
	{
		PaintCore(type, false);
	}

	internal void PaintAfterQueuedAkAttack(int type = 0)
	{
		PaintCore(type, true);
	}

    internal void PaintLocalAkMob(Mob localMob, bool alreadyQueued, int type = 0)
    {
        Char actor = Char.getMyChar();
        lastTimeUseThisSkill = mSystem.currentTimeMillis();
        paintCanNotUseSkill = true;
        if (actor == null || template == null || GameScr.sks == null ||
            template.id < 0 || template.id >= GameScr.sks.Length || GameScr.sks[template.id] == null) return;
        actor.setAutoSkillPaint(GameScr.sks[template.id], type, alreadyQueued);
        actor.effPaints = null;
        int index = actor.skillPaint.effId - 1;
        if (localMob == null || GameScr.efs == null || index < 0 || index >= GameScr.efs.Length) return;
        actor.effPaints = new[] { new EffectPaint { effCharPaint = GameScr.efs[index], eMob = localMob } };
    }

    // Paint only the exact W4-local targets already queued by the direct AK send.
    internal void PaintLocalAkMobs(MyVector sentTargets, int type = 0)
    {
        Char actor = Char.getMyChar();
        lastTimeUseThisSkill = mSystem.currentTimeMillis();
        paintCanNotUseSkill = true;
        if (actor == null || template == null || GameScr.sks == null ||
            template.id < 0 || template.id >= GameScr.sks.Length || GameScr.sks[template.id] == null) return;
        actor.setAutoSkillPaint(GameScr.sks[template.id], type, true);
        actor.effPaints = null;
        int index = actor.skillPaint.effId - 1;
        int count = sentTargets == null ? 0 : sentTargets.size();
        if (count <= 0 || GameScr.efs == null || index < 0 || index >= GameScr.efs.Length) return;
        actor.effPaints = new EffectPaint[count];
        for (int i = 0; i < count; i++)
        {
            actor.effPaints[i] = new EffectPaint
            {
                effCharPaint = GameScr.efs[index],
                eMob = sentTargets.elementAt(i) as Mob
            };
        }

    }

	private void PaintCore(int type, bool alreadyQueuedAkAttack)
	{
		Char myChar = Char.getMyChar();
		lastTimeUseThisSkill = mSystem.currentTimeMillis();
		paintCanNotUseSkill = true;
		if (myChar == null || template == null || GameScr.sks == null || template.id < 0 || template.id >= GameScr.sks.Length || GameScr.sks[template.id] == null)
		{
			return;
		}
		myChar.setAutoSkillPaint(GameScr.sks[template.id], type, alreadyQueuedAkAttack);
		if (myChar.skillPaint == null || GameScr.efs == null || myChar.skillPaint.effId <= 0 || myChar.skillPaint.effId - 1 >= GameScr.efs.Length)
		{
			return;
		}
		myChar.effPaints = new EffectPaint[Auto.Quai.size() + Auto.Nguoi.size()];
		for (int i = 0; i < Auto.Quai.size(); i++)
		{
			myChar.effPaints[i] = new EffectPaint();
			myChar.effPaints[i].effCharPaint = GameScr.efs[myChar.skillPaint.effId - 1];
			myChar.effPaints[i].eMob = (Mob)Auto.Quai.elementAt(i);
		}
		for (int j = 0; j < Auto.Nguoi.size(); j++)
		{
			myChar.effPaints[j + Auto.Quai.size()] = new EffectPaint();
			myChar.effPaints[j + Auto.Quai.size()].effCharPaint = GameScr.efs[myChar.skillPaint.effId - 1];
			myChar.effPaints[j + Auto.Quai.size()].eChar = (Char)Auto.Nguoi.elementAt(j);
		}
		GameCanvas.debug("Sk8", 0);
		if (myChar.effPaints.Length <= 1)
		{
			return;
		}
		EPosition firstPos = new EPosition();
		if (myChar.effPaints[0].eMob != null)
		{
			firstPos = new EPosition(myChar.effPaints[0].eMob.x, myChar.effPaints[0].eMob.y);
		}
		else if (myChar.effPaints[0].eChar != null)
		{
			firstPos = new EPosition(myChar.effPaints[0].eChar.cx, myChar.effPaints[0].eChar.cy);
		}
		MyVector myVector = new MyVector();
		for (int k = 1; k < myChar.effPaints.Length; k++)
		{
			if (myChar.effPaints[k].eMob != null)
			{
				myVector.addElement(new EPosition(myChar.effPaints[k].eMob.x, myChar.effPaints[k].eMob.y));
			}
			else if (myChar.effPaints[k].eChar != null)
			{
				myVector.addElement(new EPosition(myChar.effPaints[k].eChar.cx, myChar.effPaints[k].eChar.cy));
			}
			if (k > 5)
			{
				break;
			}
		}
		Lightning.addLight(myVector, firstPos, isContinue: true, myChar.getClassColor());
	}
}
}
