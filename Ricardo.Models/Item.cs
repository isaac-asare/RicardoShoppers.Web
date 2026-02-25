namespace Ricardo.Models
{
    public class Item : Product
    {
        public decimal Price { get; set; }
        public decimal InventoryQuantity { get; set; } = 0;
    }
}
