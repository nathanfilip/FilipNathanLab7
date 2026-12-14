using FilipNathanLab7.Models;

namespace FilipNathanLab7.Data;

public class ShoppingListDatabase
{
    readonly IRestService restService;

    public ShoppingListDatabase(IRestService service)
    {
        restService = service;
    }

    public Task<List<ShopList>> GetShopListsAsync()
    {
        return restService.RefreshDataAsync();
    }

    public async Task<ShopList?> GetShopListAsync(int id)
    {
        var items = await restService.RefreshDataAsync();
        return items.FirstOrDefault(s => s.ID == id);
    }

    public Task SaveShopListAsync(ShopList slist)
    {
        return restService.SaveShopListAsync(slist, slist.ID == 0);
    }

    public Task SaveShopListAsync(ShopList slist, bool isNewItem)
    {
        return restService.SaveShopListAsync(slist, isNewItem);
    }

    public Task DeleteShopListAsync(ShopList slist)
    {
        return restService.DeleteShopListAsync(slist.ID);
    }

    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        var items = await restService.RefreshDataAsync();
        if (string.IsNullOrWhiteSpace(text))
            return items;

        return items
            .Where(s => s.Description != null &&
                        s.Description.Contains(text, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(s => s.Date)
            .ToList();
    }
}
