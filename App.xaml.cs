using FilipNathanLab7.Data;

namespace FilipNathanLab7;

public partial class App : Application
{
    static ShoppingListDatabase? database;

    public static ShoppingListDatabase Database
    {
        get
        {
            if (database == null)
            {
                database = new ShoppingListDatabase(new RestService());
            }
            return database;
        }
    }

    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
