public class Skills
{

    public sealed class __TabState
    {
        public mHashtable skills;
    }

    private static void _InitTabState(__TabState s)
    {
        s.skills = new mHashtable();
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Skills;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Skills = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref mHashtable skills => ref _S.skills;

	public static void add(Skill skill)
	{
		skills.put(skill.skillId, skill);
	}

	public static Skill get(short skillId)
	{
		return (Skill)skills.get(skillId);
	}
}
