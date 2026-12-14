namespace FilipNathanLab7.Data;

public static class Constants
{
    public const string DatabaseFilename = "ShoppingList.db3";

    public const SQLite.SQLiteOpenFlags Flags =
        // deschide baza de date pentru citire și scriere
        SQLite.SQLiteOpenFlags.ReadWrite |
        // creează baza de date dacă nu există
        SQLite.SQLiteOpenFlags.Create |
        // permite accesul din mai multe fire de execuție
        SQLite.SQLiteOpenFlags.SharedCache;

    public static string DatabasePath =>
        Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);

    public static string RestUrl = DeviceInfo.Platform == DevicePlatform.Android
        ? "http://10.0.2.2:5155/api/ShopLists/{0}"
        : "http://localhost:5155/api/ShopLists/{0}";
}
