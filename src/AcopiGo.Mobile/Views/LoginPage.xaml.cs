using System;
using Microsoft.Maui.Controls;

namespace AcopiGo.Mobile.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void OnLoginClicked(object sender, EventArgs e)
        {
            var server = ServerEntry.Text?.Trim();
            var username = UsernameEntry.Text?.Trim();
            var password = PasswordEntry.Text?.Trim();

            if (string.IsNullOrEmpty(server) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ErrorLabel.Text = "Todos los campos son obligatorios.";
                ErrorLabel.IsVisible = true;
                return;
            }

            ErrorLabel.IsVisible = false;
            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;

            try
            {
                // Access singleton SyncService
                var syncService = App.SyncService;
                syncService.ConfigureConnection(server);

                var response = await syncService.LoginAsync(username, password);

                if (response.Success)
                {
                    // Successful login, navigate to Dashboard
                    await Navigation.PushAsync(new DashboardPage());
                }
                else
                {
                    ErrorLabel.Text = response.ErrorMessage;
                    ErrorLabel.IsVisible = true;
                }
            }
            catch (Exception ex)
            {
                ErrorLabel.Text = $"Error de conexión: {ex.Message}";
                ErrorLabel.IsVisible = true;
            }
            finally
            {
                LoadingIndicator.IsVisible = false;
                LoadingIndicator.IsRunning = false;
            }
        }
    }
    private void OnToggleThemeClicked(object sender, EventArgs e)
    {
        if (Application.Current is { } app)
            app.UserAppTheme = app.UserAppTheme == AppTheme.Dark ? AppTheme.Light : AppTheme.Dark;
    }
}
