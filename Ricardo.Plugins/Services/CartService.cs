using Blazored.LocalStorage;
using Ricardo.Models;
using Ricardo.Plugins.Services.Interfaces;

namespace Ricardo.Plugins.Services;

public class CartService(ILocalStorageService localStorage) : ICartService
{
    private readonly ILocalStorageService _localStorage = localStorage;
    private const string CartKey = "cart";

    private List<Item> _items = [];
    private bool _isInitialized;

    public IReadOnlyList<Item> Items => _items;

    public async Task InitializeAsync()
    {
        _items = await _localStorage.GetItemAsync<List<Item>>(CartKey)
                 ?? new List<Item>();

        _isInitialized = true;
    }

    private async Task EnsureInitializedAsync()
    {
        if (_isInitialized)
            return;

        await InitializeAsync();
    }

    public async Task<List<Item>> GetCartItemsAsync()
    {
        await EnsureInitializedAsync();
        return _items.ToList();
    }

    public async Task AddItemAsync(Item item)
    {
        await EnsureInitializedAsync();

        // Prevent duplicates (matches "disable/filter items already in cart")
        if (_items.Any(x => x.Id == item.Id))
            return;

        _items.Add(item);
        await SaveAsync();
    }

    public async Task RemoveItemAsync(int productId)
    {
        await EnsureInitializedAsync();

        var item = _items.FirstOrDefault(x => x.Id == productId);
        if (item is null)
            return;

        _items.Remove(item);
        await SaveAsync();
    }

    private async Task SaveAsync()
    {
        await _localStorage.SetItemAsync(CartKey, _items);
    }
}
