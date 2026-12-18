public class ItemTemplates
{

    public sealed class __TabState
    {
        public mHashtable itemTemplates;
    }

    private static void _InitTabState(__TabState s)
    {
        s.itemTemplates = new mHashtable();
    }

    private static __TabState _S
    {
        get
        {
            var ctx = global::GameContext.Current;
            var s = ctx.__S_ItemTemplates;
            if (s == null)
            {
                s = new __TabState();
                ctx.__S_ItemTemplates = s;
                _InitTabState(s);
            }
            return s;
        }
    }
    public static ref mHashtable itemTemplates => ref _S.itemTemplates;

	public static void add(ItemTemplate it)
	{
		itemTemplates.put(it.id, it);
	}

	public static ItemTemplate get(short id)
	{
		return (ItemTemplate)itemTemplates.get(id);
	}

	public static short getPart(short itemTemplateID)
	{
		return get(itemTemplateID).part;
	}

	public static short getIcon(short itemTemplateID)
	{
		return get(itemTemplateID).iconID;
	}
}
