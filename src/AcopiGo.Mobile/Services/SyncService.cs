using AcopiGo.Mobile.Data;
using AcopiGo.Mobile.Models;
using AcopiGo.Shared.Dtos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace AcopiGo.Mobile.Services
{
    public class SyncService
    {
        private readonly HttpClient _httpClient;
        private string _baseUrl = "http://localhost:5003/"; // Fallback for Windows desktop run
        private string? _token;
        
        public string BaseUrl
        {
            get => _baseUrl;
            set => _baseUrl = value.EndsWith("/") ? value : value + "/";
        }

        public string? Token => _token;
        public string SupervisorId { get; set; } = string.Empty;
        public string SupervisorName { get; set; } = string.Empty;

        public SyncService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(15);
        }

        public void ConfigureConnection(string ipAddressOrUrl, string? token = null)
        {
            if (string.IsNullOrWhiteSpace(ipAddressOrUrl)) return;

            if (ipAddressOrUrl.StartsWith("http://") || ipAddressOrUrl.StartsWith("https://"))
            {
                BaseUrl = ipAddressOrUrl;
            }
            else
            {
                BaseUrl = $"http://{ipAddressOrUrl}:5003/";
            }

            if (!string.IsNullOrEmpty(token))
            {
                _token = token;
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            }
        }

        public async Task<LoginResponse> LoginAsync(string username, string password)
        {
            try
            {
                var loginUrl = $"{BaseUrl}api/auth/login";
                var response = await _httpClient.PostAsJsonAsync(loginUrl, new LoginRequest
                {
                    Username = username,
                    Password = password
                });

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                    if (result != null && result.Success)
                    {
                        _token = result.Token;
                        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
                        
                        // Decode username or claims from token or use basic response
                        SupervisorName = result.FullName;
                        SupervisorId = username; // Use username as key for now
                        
                        return result;
                    }
                }

                var err = await response.Content.ReadFromJsonAsync<LoginResponse>();
                return err ?? new LoginResponse { Success = false, ErrorMessage = "Error en credenciales o de red." };
            }
            catch (Exception ex)
            {
                return new LoginResponse { Success = false, ErrorMessage = $"No se pudo conectar al servidor: {ex.Message}" };
            }
        }

        public async Task<bool> PullMastersAsync()
        {
            if (string.IsNullOrEmpty(_token)) return false;

            try
            {
                var pullUrl = $"{BaseUrl}api/sync/pull";
                var response = await _httpClient.GetAsync(pullUrl);
                if (!response.IsSuccessStatusCode) return false;

                var data = await response.Content.ReadFromJsonAsync<SyncPullResponse>();
                if (data == null) return false;

                using (var db = new LocalDbContext())
                {
                    // Recreate or clean local tables
                    await db.Database.EnsureCreatedAsync();

                    // Farmers
                    var oldFarmers = await db.Farmers.ToListAsync();
                    db.Farmers.RemoveRange(oldFarmers);
                    db.Farmers.AddRange(data.Farmers.Select(f => new LocalFarmer
                    {
                        Id = f.Id,
                        DocumentNumber = f.DocumentNumber,
                        Name = f.Name,
                        Phone = f.Phone,
                        Email = f.Email
                    }));

                    // Fields
                    var oldFields = await db.Fields.ToListAsync();
                    db.Fields.RemoveRange(oldFields);
                    db.Fields.AddRange(data.Fields.Select(f => new LocalField
                    {
                        Id = f.Id,
                        FarmerId = f.FarmerId,
                        FarmerName = f.FarmerName,
                        Name = f.Name,
                        Location = f.Location
                    }));

                    // Products
                    var oldProducts = await db.Products.ToListAsync();
                    db.Products.RemoveRange(oldProducts);
                    db.Products.AddRange(data.Products.Select(p => new LocalProduct
                    {
                        Id = p.Id,
                        Name = p.Name,
                        UnitOfMeasure = p.UnitOfMeasure,
                        BasePricePerKg = p.BasePricePerKg
                    }));

                    // TransportUnits
                    var oldTransport = await db.TransportUnits.ToListAsync();
                    db.TransportUnits.RemoveRange(oldTransport);
                    db.TransportUnits.AddRange(data.TransportUnits.Select(t => new LocalTransportUnit
                    {
                        Id = t.Id,
                        PlateNumber = t.PlateNumber,
                        DriverName = t.DriverName,
                        DriverLicense = t.DriverLicense,
                        BrandModel = t.BrandModel
                    }));

                    await db.SaveChangesAsync();
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al sincronizar catálogos: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> PushTicketsAsync()
        {
            if (string.IsNullOrEmpty(_token)) return false;

            try
            {
                using (var db = new LocalDbContext())
                {
                    // Select unsynced tickets
                    var unsyncedTickets = await db.AcopioTickets
                        .Include(t => t.Details)
                        .Where(t => !t.IsSynced)
                        .ToListAsync();

                    if (!unsyncedTickets.Any()) return true; // Nothing to sync, success

                    var pushRequest = new SyncPushRequest
                    {
                        Tickets = unsyncedTickets.Select(t => new AcopioTicketDto
                        {
                            Id = t.Id,
                            TicketNumber = t.TicketNumber,
                            SupervisorId = t.SupervisorId,
                            FarmerId = t.FarmerId,
                            FarmerName = t.FarmerName,
                            FieldId = t.FieldId,
                            FieldName = t.FieldName,
                            ProductId = t.ProductId,
                            ProductName = t.ProductName,
                            UnitOfMeasure = t.UnitOfMeasure,
                            TransportUnitId = t.TransportUnitId,
                            PlateNumber = t.PlateNumber,
                            Date = t.Date,
                            TarePerBag = t.TarePerBag,
                            TotalBags = t.TotalBags,
                            GrossWeight = t.GrossWeight,
                            TotalTare = t.TotalTare,
                            NetWeight = t.NetWeight,
                            SignatureBase64 = t.SignatureBase64,
                            IsSynced = false,
                            Details = t.Details.Select(d => new AcopioDetailDto
                            {
                                Id = d.Id,
                                AcopioTicketId = d.LocalAcopioTicketId,
                                BagNumber = d.BagNumber,
                                Weight = d.Weight
                            }).ToList()
                        }).ToList()
                    };

                    var pushUrl = $"{BaseUrl}api/sync/push";
                    var response = await _httpClient.PostAsJsonAsync(pushUrl, pushRequest);

                    if (response.IsSuccessStatusCode)
                    {
                        var result = await response.Content.ReadFromJsonAsync<SyncPushResponse>();
                        if (result != null && result.Success)
                        {
                            // Update local tickets to Synced
                            foreach (var ticket in unsyncedTickets)
                            {
                                ticket.IsSynced = true;
                                if (result.SyncedTicketGreNumbers.TryGetValue(ticket.Id, out var greNumber))
                                {
                                    ticket.SunatGreNumber = greNumber;
                                    ticket.SunatStatus = "Processed";
                                }
                            }
                            await db.SaveChangesAsync();
                            return true;
                        }
                    }

                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al subir tickets: {ex.Message}");
                return false;
            }
        }
    }
}
