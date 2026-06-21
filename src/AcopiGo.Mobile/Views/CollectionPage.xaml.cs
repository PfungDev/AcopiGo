using AcopiGo.Mobile.Data;
using AcopiGo.Mobile.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace AcopiGo.Mobile.Views
{
    public partial class CollectionPage : ContentPage
    {
        private List<LocalFarmer> _farmers = new List<LocalFarmer>();
        private List<LocalField> _allFields = new List<LocalField>();
        private List<LocalProduct> _products = new List<LocalProduct>();
        private List<LocalTransportUnit> _transports = new List<LocalTransportUnit>();

        // ObservableCollection to bind to CollectionView list
        private ObservableCollection<LocalAcopioDetail> _details = new ObservableCollection<LocalAcopioDetail>();

        public CollectionPage()
        {
            InitializeComponent();
            BagsList.ItemsSource = _details;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadMastersFromLocalDb();
        }

        private async Task LoadMastersFromLocalDb()
        {
            try
            {
                using (var db = new LocalDbContext())
                {
                    _farmers = await db.Farmers.OrderBy(f => f.Name).ToListAsync();
                    _allFields = await db.Fields.OrderBy(f => f.Name).ToListAsync();
                    _products = await db.Products.OrderBy(p => p.Name).ToListAsync();
                    _transports = await db.TransportUnits.OrderBy(t => t.PlateNumber).ToListAsync();
                }

                // Populate Pickers
                FarmerPicker.ItemsSource = _farmers.Select(f => f.Name).ToList();
                ProductPicker.ItemsSource = _products.Select(p => p.Name).ToList();
                TransportPicker.ItemsSource = _transports.Select(t => $"{t.PlateNumber} - {t.DriverName}").ToList();

                // Select default tare
                TareEntry.Text = "0.5";
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"No se pudieron cargar los catálogos locales: {ex.Message}", "OK");
            }
        }

        private void OnFarmerSelected(object sender, EventArgs e)
        {
            var selectedIndex = FarmerPicker.SelectedIndex;
            if (selectedIndex < 0)
            {
                FieldPicker.ItemsSource = null;
                return;
            }

            var selectedFarmer = _farmers[selectedIndex];
            
            // Filter fields for this farmer
            var farmerFields = _allFields.Where(f => f.FarmerId == selectedFarmer.Id).ToList();
            FieldPicker.ItemsSource = farmerFields.Select(f => f.Name).ToList();

            if (farmerFields.Count > 0)
            {
                FieldPicker.SelectedIndex = 0;
            }
        }

        private void OnTareChanged(object sender, TextChangedEventArgs e)
        {
            RecalculateTotals();
        }

        private void OnAddBagClicked(object sender, EventArgs e)
        {
            var weightStr = WeightEntry.Text?.Trim();
            if (string.IsNullOrEmpty(weightStr) || !decimal.TryParse(weightStr, out var weight) || weight <= 0)
            {
                DisplayAlert("Entrada Inválida", "Por favor ingrese un peso válido para el saco.", "OK");
                return;
            }

            var newDetail = new LocalAcopioDetail
            {
                Id = Guid.NewGuid(),
                BagNumber = _details.Count + 1,
                Weight = weight
            };

            _details.Add(newDetail);

            // Clear entry & refocus
            WeightEntry.Text = string.Empty;
            WeightEntry.Focus();

            RecalculateTotals();
        }

        private void OnDeleteBagClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var detail = button?.CommandParameter as LocalAcopioDetail;
            
            if (detail != null)
            {
                _details.Remove(detail);
                
                // Re-sequence bag numbers
                for (int i = 0; i < _details.Count; i++)
                {
                    _details[i].BagNumber = i + 1;
                }

                RecalculateTotals();
            }
        }

        private void RecalculateTotals()
        {
            var totalBags = _details.Count;
            
            decimal.TryParse(TareEntry.Text, out var tarePerBag);
            if (tarePerBag < 0) tarePerBag = 0;

            var grossWeight = _details.Sum(d => d.Weight);
            var totalTare = totalBags * tarePerBag;
            var netWeight = Math.Max(0, grossWeight - totalTare);

            TotalBagsLabel.Text = totalBags.ToString();
            GrossWeightLabel.Text = $"{grossWeight:N2} Kg";
            TotalTareLabel.Text = $"{totalTare:N2} Kg";
            NetWeightLabel.Text = $"{netWeight:N2} Kg";

            NextBagLabel.Text = $"Saco N° {totalBags + 1}";
        }

        private async void OnContinueToSignatureClicked(object sender, EventArgs e)
        {
            // Validations
            if (FarmerPicker.SelectedIndex < 0)
            {
                await DisplayAlert("Validación", "Debe seleccionar un agricultor.", "OK");
                return;
            }

            if (FieldPicker.SelectedIndex < 0)
            {
                await DisplayAlert("Validación", "Debe seleccionar un campo.", "OK");
                return;
            }

            if (ProductPicker.SelectedIndex < 0)
            {
                await DisplayAlert("Validación", "Debe seleccionar un producto.", "OK");
                return;
            }

            if (TransportPicker.SelectedIndex < 0)
            {
                await DisplayAlert("Validación", "Debe seleccionar un vehículo de transporte.", "OK");
                return;
            }

            if (!_details.Any())
            {
                await DisplayAlert("Validación", "Debe registrar el pesaje de al menos un saco.", "OK");
                return;
            }

            decimal.TryParse(TareEntry.Text, out var tarePerBag);

            var selectedFarmer = _farmers[FarmerPicker.SelectedIndex];
            var farmerFields = _allFields.Where(f => f.FarmerId == selectedFarmer.Id).ToList();
            var selectedField = farmerFields[FieldPicker.SelectedIndex];
            var selectedProduct = _products[ProductPicker.SelectedIndex];
            var selectedTransport = _transports[TransportPicker.SelectedIndex];

            var grossWeight = _details.Sum(d => d.Weight);
            var totalBags = _details.Count;
            var totalTare = totalBags * tarePerBag;
            var netWeight = grossWeight - totalTare;

            // Generate sequential ticket number locally
            var randomSerial = new Random().Next(1000, 9999);
            var ticketNumber = $"AC-{DateTime.Now:yyMMdd}-{randomSerial}";

            // Structure ticket model
            var ticket = new LocalAcopioTicket
            {
                Id = Guid.NewGuid(),
                TicketNumber = ticketNumber,
                SupervisorId = App.SyncService.SupervisorId,
                
                FarmerId = selectedFarmer.Id,
                FarmerName = selectedFarmer.Name,
                
                FieldId = selectedField.Id,
                FieldName = selectedField.Name,
                
                ProductId = selectedProduct.Id,
                ProductName = selectedProduct.Name,
                UnitOfMeasure = selectedProduct.UnitOfMeasure,
                
                TransportUnitId = selectedTransport.Id,
                PlateNumber = selectedTransport.PlateNumber,
                
                Date = DateTime.Now,
                TarePerBag = tarePerBag,
                TotalBags = totalBags,
                GrossWeight = grossWeight,
                TotalTare = totalTare,
                NetWeight = netWeight,
                
                IsSynced = false,
                WhatsAppStatus = "Pending",
                SunatStatus = "Pending",
                
                Details = _details.ToList()
            };

            // Set link in details
            foreach (var detail in ticket.Details)
            {
                detail.LocalAcopioTicketId = ticket.Id;
            }

            // Navigate to signature page
            await Navigation.PushAsync(new SignaturePage(ticket));
        }
    }
}
