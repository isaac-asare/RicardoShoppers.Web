using Ricardo.Models;

namespace Ricardo.UseCases
{
    public class GetInventory
    {
        public static IEnumerable<Item> Query { get; set; } = new List<Item>
        {
            new Item
            {
                Id = 1,
                Name = "Gold Cross",
                Image = "/images/image1.jpg",
                InventoryQuantity = 20,
                Price = 20
            },
            new Item
            {
                Id = 2,
                Name = "Clock",
                Image="/images/image2.jpg",
                InventoryQuantity = 12,
                Price = 6
            },
            new Item
            {
                Id = 3,
                Name = "Globe",
                Image="/images/image3.jpg",
                InventoryQuantity = 7,
                Price = 8
          },
            new Item
            {
                Id = 4,
                Name = "Watch",
                Image="/images/image4.webp",
                InventoryQuantity = 15,
                Price = 16
            },
            new Item
            {
                Id = 5,
                Name = "Parker Pen",
                Image="/images/image5.jpg",
                InventoryQuantity = 15,
                Price = 12
            }
        };

    }
}
