using FilipNathanLab7.Models;

namespace FilipNathanLab7.Data;

public interface IRestService
{
    Task<List<ShopList>> RefreshDataAsync();

    Task SaveShopListAsync(ShopList item, bool isNewItem);

    Task DeleteShopListAsync(int id);
}
