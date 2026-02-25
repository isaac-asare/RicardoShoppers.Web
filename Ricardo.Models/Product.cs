namespace Ricardo.Models
{
    public abstract class Product
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required string? Image { get; set; }
    }
}
