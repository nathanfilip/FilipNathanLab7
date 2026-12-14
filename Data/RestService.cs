using System.Diagnostics;
using System.Text;
using Newtonsoft.Json;
using FilipNathanLab7.Models;

namespace FilipNathanLab7.Data;

public class RestService : IRestService
{
    HttpClient client;

    public List<ShopList> Items { get; private set; }

    public RestService()
    {
        client = new HttpClient();
        Items = new List<ShopList>();
    }

    public async Task<List<ShopList>> RefreshDataAsync()
    {
        Items = new List<ShopList>();

        Uri uri = new Uri(string.Format(Constants.RestUrl, string.Empty));
        try
        {
            HttpResponseMessage response = await client.GetAsync(uri);
            if (response.IsSuccessStatusCode)
            {
                string content = await response.Content.ReadAsStringAsync();
                Items = JsonConvert.DeserializeObject<List<ShopList>>(content) ?? new List<ShopList>();
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(@"\tERROR {0}", ex.Message);
        }

        return Items;
    }

    public async Task SaveShopListAsync(ShopList item, bool isNewItem = true)
    {
        Uri uri = isNewItem
            ? new Uri(string.Format(Constants.RestUrl, string.Empty))
            : new Uri(string.Format(Constants.RestUrl, item.ID));

        try
        {
            string json = JsonConvert.SerializeObject(item);
            StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

            HttpResponseMessage response = isNewItem
                ? await client.PostAsync(uri, content)
                : await client.PutAsync(uri, content);

            if (response.IsSuccessStatusCode)
            {
                Debug.WriteLine(@"\tShopList successfully saved.");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(@"\tERROR {0}", ex.Message);
        }
    }

    public async Task DeleteShopListAsync(int id)
    {
        Uri uri = new Uri(string.Format(Constants.RestUrl, id));

        try
        {
            HttpResponseMessage response = await client.DeleteAsync(uri);
            if (response.IsSuccessStatusCode)
            {
                Debug.WriteLine(@"\tShopList successfully deleted.");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(@"\tERROR {0}", ex.Message);
        }
    }
}
