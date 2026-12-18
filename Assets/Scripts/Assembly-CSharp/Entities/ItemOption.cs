public class ItemOption
{
	public int param;

	public sbyte active;

	public ItemOptionTemplate optionTemplate;

	private int _cachedOptParam = int.MinValue;
	private ItemOptionTemplate _cachedOptTpl;
	private string _cachedOptStr;
	private string _cachedShopStr;
	private string _cachedShopStr1;

	public ItemOption()
	{
	}

	public ItemOption(int optionTemplateId, int param)
	{
		this.param = param;
		optionTemplate = GameScr.iOptionTemplates[optionTemplateId];
	}

	private void EnsureCacheFresh()
	{
		if (_cachedOptParam != param || !object.ReferenceEquals(_cachedOptTpl, optionTemplate))
		{
			_cachedOptParam = param;
			_cachedOptTpl = optionTemplate;
			_cachedOptStr = null;
			_cachedShopStr = null;
			_cachedShopStr1 = null;
		}
	}

	public string getOptionString()
	{
		EnsureCacheFresh();
		if (_cachedOptStr != null)
		{
			return _cachedOptStr;
		}
		if (optionTemplate.type == 9)
		{
			string valuePercent = getValuePercent(param);
			_cachedOptStr = NinjaUtil.replace(optionTemplate.name, "#", valuePercent);
		}
		else
		{
			_cachedOptStr = NinjaUtil.replace(optionTemplate.name, "#", param + string.Empty);
		}
		return _cachedOptStr;
	}

	public string getValuePercent(int value)
	{
		if (value % 100 == 0)
		{
			return value / 100 + string.Empty;
		}
		if (value % 10 == 0)
		{
			return value / 100 + "." + value % 100 / 10;
		}
		return value / 100 + "." + value % 100 / 10 + string.Empty + value % 10;
	}

	public string getOptionShopString()
	{
		EnsureCacheFresh();
		if (_cachedShopStr != null)
		{
			return _cachedShopStr;
		}
		int num = 0;
		if (optionTemplate.id == 0 || optionTemplate.id == 1 || optionTemplate.id == 21 || optionTemplate.id == 22 || optionTemplate.id == 23 || optionTemplate.id == 24 || optionTemplate.id == 25 || optionTemplate.id == 26)
		{
			num = param - 50 + 1;
			_cachedShopStr = NinjaUtil.replace(optionTemplate.name, "#", param + string.Empty) + " (" + num + "-" + param + ")";
		}
		else if (optionTemplate.id == 6 || optionTemplate.id == 7 || optionTemplate.id == 8 || optionTemplate.id == 9 || optionTemplate.id == 19)
		{
			num = param - 10 + 1;
			_cachedShopStr = NinjaUtil.replace(optionTemplate.name, "#", param + string.Empty) + " (" + num + "-" + param + ")";
		}
		else if (optionTemplate.id == 2 || optionTemplate.id == 3 || optionTemplate.id == 4 || optionTemplate.id == 5 || optionTemplate.id == 10 || optionTemplate.id == 11 || optionTemplate.id == 12 || optionTemplate.id == 13 || optionTemplate.id == 14 || optionTemplate.id == 15 || optionTemplate.id == 17 || optionTemplate.id == 18 || optionTemplate.id == 20)
		{
			num = param - 5 + 1;
			_cachedShopStr = NinjaUtil.replace(optionTemplate.name, "#", param + string.Empty) + " (" + num + "-" + param + ")";
		}
		else if (optionTemplate.id == 16)
		{
			num = param - 3 + 1;
			_cachedShopStr = NinjaUtil.replace(optionTemplate.name, "#", param + string.Empty) + " (" + num + "-" + param + ")";
		}
		else
		{
			_cachedShopStr = NinjaUtil.replace(optionTemplate.name, "#", param + string.Empty);
		}
		return _cachedShopStr;
	}

	public string getOptionShopString1()
	{
		EnsureCacheFresh();
		if (_cachedShopStr1 != null)
		{
			return _cachedShopStr1;
		}
		_cachedShopStr1 = NinjaUtil.replace(optionTemplate.name, "#", param + string.Empty);
		return _cachedShopStr1;
	}
}
