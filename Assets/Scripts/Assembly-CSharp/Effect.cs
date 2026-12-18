public class Effect
{

    public sealed class __TabState
    {
        public EffectTemplate[] effTemplates;
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_Effect;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_Effect = s;
            }
            return s;
        }
    }
    public static ref EffectTemplate[] effTemplates => ref _S.effTemplates;

	public const sbyte EFF_ME = 0;

	public const sbyte EFF_FRIEND = 1;

	public int timeStart;

	public int timeLenght;

	public short param;

	public EffectTemplate template;

	public Effect(sbyte templateId, int timeStart, int timeLenght, short param)
	{
		template = effTemplates[templateId];
		this.timeStart = timeStart;
		this.timeLenght = timeLenght / 1000;
		this.param = param;
	}
}
