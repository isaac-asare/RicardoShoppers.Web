using Ricardo.Models;

namespace Ricardo.Plugins.Services.Interfaces
{
    public interface ICartService
    {
        IReadOnlyList<Item> Items { get; }

        Task AddItemAsync(Item item);
        Task<List<Item>> GetCartItemsAsync();
        Task InitializeAsync();
        Task RemoveItemAsync(int productId);
    }
}