
namespace W3
{
public class ItemStands
{
	public Item item;

	public long price;

	public int timeEnd;

	public int timeStart;

	public string seller = string.Empty;

	public ItemStands(Item item, string seller, long price)
	{
		this.item = item;
		this.seller = seller;
		this.price = price;
	}

	public ItemStands()
	{
	}
}

}
