namespace Ricardo.Models
{
	public class OrderItem
	{
		public Item Item { get; }
		public decimal Quantity { get; set; }
		public decimal Total => Item.Price * Quantity;
		public OrderItem(Item item, decimal quantity)
		{
			Item = item;
			Quantity = quantity;
		}

	}
}
