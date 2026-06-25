using AcopiGo.Mobile.Data;
using AcopiGo.Mobile.Models;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace AcopiGo.Mobile.Views
{
    public partial class SignaturePage : ContentPage
    {
        private readonly LocalAcopioTicket _ticket;

        public SignaturePage(LocalAcopioTicket ticket)
        {
            InitializeComponent();
            _ticket = ticket;
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            
            FarmerLabel.Text = $"Agricultor: {_ticket.FarmerName}";
            BagsLabel.Text = $"Sacos: {_ticket.TotalBags}";
            WeightLabel.Text = $"Peso Neto: {_ticket.NetWeight:N2} Kg";
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            DrawingCanvas.Lines.Clear();
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            // Verify if drawing has lines
            if (!DrawingCanvas.Lines.Any())
            {
                bool saveWithoutSig = await DisplayAlert("Sin Firma", "¿Desea guardar el ticket sin firma de conformidad del agricultor?", "Sí, Guardar", "No, Firmar");
                if (!saveWithoutSig) return;
            }

            try
            {
                string base64Signature = string.Empty;

                if (DrawingCanvas.Lines.Any())
                {
                    // Generate image stream from drawing canvas (size: 400x200)
                    using (var stream = await DrawingCanvas.GetImageStream(400, 200))
                    {
                        if (stream != null)
                        {
                            using (var memoryStream = new MemoryStream())
                            {
                                await stream.CopyToAsync(memoryStream);
                                var bytes = memoryStream.ToArray();
                                base64Signature = Convert.ToBase64String(bytes);
                            }
                        }
                    }
                }

                _ticket.SignatureBase64 = base64Signature;

                // Save to local SQLite database
                using (var db = new LocalDbContext())
                {
                    await db.Database.EnsureCreatedAsync();

                    db.AcopioTickets.Add(_ticket);
                    await db.SaveChangesAsync();
                }

                await DisplayAlert("Éxito", "Ticket guardado localmente en la tablet de campo. Recuerde sincronizar para enviar la carga al servidor central.", "OK");

                // Navigate directly back to DashboardPage (which is two pages back in stack)
                var dashboard = Navigation.NavigationStack.FirstOrDefault(p => p is DashboardPage);
                if (dashboard != null)
                {
                    // Remove all intermediate pages in the stack synchronously to avoid concurrent pop crashes
                    var pagesToRemove = Navigation.NavigationStack
                        .SkipWhile(p => p != dashboard)
                        .Skip(1) // Keep dashboard
                        .SkipLast(1) // Keep current page (SignaturePage)
                        .ToList();

                    foreach (var page in pagesToRemove)
                    {
                        Navigation.RemovePage(page);
                    }

                    // Now safely pop the current page to land on DashboardPage
                    await Navigation.PopAsync();
                }
                else
                {
                    await Navigation.PopToRootAsync();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error de Guardado", $"No se pudo guardar el pesaje: {ex.Message}", "OK");
            }
        }
    }
}
