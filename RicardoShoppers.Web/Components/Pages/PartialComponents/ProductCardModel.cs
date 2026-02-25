namespace RicardoShoppers.Web.Components.Pages.PartialComponents
{
    public class ProductCardModel
    {
        public required int ItemId { get; set; }
        public required string ItemName { get; set; }
        public required string Description { get; set; }
        public required decimal Price { get; set; }
        public required string? Image { get; set; }
    }
}
