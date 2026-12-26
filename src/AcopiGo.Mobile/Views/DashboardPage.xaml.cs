using AcopiGo.Mobile.Data;
using AcopiGo.Mobile.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace AcopiGo.Mobile.Views
{
    public partial class DashboardPage : ContentPage
    {
        public DashboardPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            
            WelcomeLabel.Text = $"Hola, {App.SyncService.SupervisorName}";
            
            await RefreshLocalStats();
        }

        private async Task RefreshLocalStats()
        {
            try
            {
                using (var db = new LocalDbContext())
                {
                    await db.Database.EnsureCreatedAsync();

                    var tickets = await db.AcopioTickets.OrderByDescending(t => t.Date).ToListAsync();
                    
                    TicketsList.ItemsSource = tickets;
                    
                    var unsyncedCount = tickets.Count(t => !t.IsSynced);
                    UnsyncedLabel.Text = unsyncedCount.ToString();
                    
                    var today = DateTime.Today;
                    var todayCount = tickets.Count(t => t.Date.Date == today);
                    TotalLocalLabel.Text = todayCount.ToString();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error Local", $"No se pudieron cargar los datos de la tablet: {ex.Message}", "OK");
            }
        }

        private async void OnNewCollectionClicked(object sender, EventArgs e)
        {
            // Verify if there are products and farmers loaded
            using (var db = new LocalDbContext())
            {
                var hasFarmers = await db.Farmers.AnyAsync();
                var hasProducts = await db.Products.AnyAsync();

                if (!hasFarmers || !hasProducts)
                {
                    await DisplayAlert("Sin Datos", "Debe realizar una sincronización para descargar los catálogos antes de registrar un pesaje.", "OK");
                    return;
                }
            }

            await Navigation.PushAsync(new CollectionPage());
        }

        private async void OnSyncClicked(object sender, EventArgs e)
        {
            SyncBtn.IsEnabled = false;
            SyncStatusLabel.Text = "Sincronizando con el servidor central...";

            try
            {
                var syncService = App.SyncService;
                
                // 1. Push local tickets first
                var pushSuccess = await syncService.PushTicketsAsync();
                
                // 2. Pull latest masters
                var pullSuccess = await syncService.PullMastersAsync();

                if (pushSuccess && pullSuccess)
                {
                    SyncStatusLabel.Text = $"Sincronización completada: {DateTime.Now:HH:mm:ss}";
                    await DisplayAlert("Éxito", "Sincronización bidireccional exitosa. Catálogos actualizados y pesajes locales subidos.", "OK");
                }
                else
                {
                    SyncStatusLabel.Text = "Sincronización fallida parcial o total.";
                    await DisplayAlert("Advertencia", "Ocurrió un error al sincronizar. Verifique su conexión a internet.", "OK");
                }

                await RefreshLocalStats();
            }
            catch (Exception ex)
            {
                SyncStatusLabel.Text = "Error en sync.";
                await DisplayAlert("Error", $"Fallo en la comunicación: {ex.Message}", "OK");
            }
            finally
            {
                SyncBtn.IsEnabled = true;
            }
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool logout = await DisplayAlert("Cerrar Sesión", "¿Seguro que desea salir?", "Sí", "No");
            if (logout)
            {
                await Navigation.PopToRootAsync();
            }
        }
    }
    private void OnToggleThemeClicked(object sender, EventArgs e)
    {
        if (Application.Current is { } app)
            app.UserAppTheme = app.UserAppTheme == AppTheme.Dark ? AppTheme.Light : AppTheme.Dark;
    }
}
