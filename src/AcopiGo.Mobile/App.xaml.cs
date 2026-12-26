using Microsoft.Extensions.DependencyInjection;

namespace AcopiGo.Mobile;

public partial class App : Application
{
    public static Services.SyncService SyncService { get; } = new Services.SyncService();

    public App()
    {
        InitializeComponent();
        UserAppTheme = AppTheme.Light;
        
        // Start directly with LoginPage inside NavigationPage for simple stacks
        MainPage = new NavigationPage(new Views.LoginPage());
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(MainPage ?? new NavigationPage(new Views.LoginPage()));
    }
}
