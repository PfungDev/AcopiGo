using AcopiGo.Shared.Dtos;
using AcopiGo.Web.Helpers;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace AcopiGo.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly LocalStorageHelper _localStorage;
        private string? _cachedToken;
        private string? _role;
        private string? _fullName;
        private string? _tenantId;

        public ApiService(HttpClient httpClient, LocalStorageHelper localStorage)
        {
            _httpClient = httpClient;
            _localStorage = localStorage;
        }

        public string Role => _role ?? string.Empty;
        public string FullName => _fullName ?? string.Empty;
        public string TenantId => _tenantId ?? string.Empty;

        public async Task InitializeAsync()
        {
            _cachedToken = await _localStorage.GetItemAsync("jwt_token");
            _role = await _localStorage.GetItemAsync("user_role");
            _fullName = await _localStorage.GetItemAsync("user_fullname");
            _tenantId = await _localStorage.GetItemAsync("user_tenantid");

            if (!string.IsNullOrEmpty(_cachedToken))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _cachedToken);
            }
        }

        public async Task<bool> IsAuthenticatedAsync()
        {
            if (string.IsNullOrEmpty(_cachedToken))
            {
                await InitializeAsync();
            }
            return !string.IsNullOrEmpty(_cachedToken);
        }

        public async Task<LoginResponse> LoginAsync(string username, string password)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/auth/login", new LoginRequest
                {
                    Username = username,
                    Password = password
                });

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
                    if (result != null && result.Success)
                    {
                        _cachedToken = result.Token;
                        _role = result.Role;
                        _fullName = result.FullName;
                        _tenantId = result.TenantId;

                        await _localStorage.SetItemAsync("jwt_token", _cachedToken);
                        await _localStorage.SetItemAsync("user_role", _role);
                        await _localStorage.SetItemAsync("user_fullname", _fullName);
                        await _localStorage.SetItemAsync("user_tenantid", _tenantId);

                        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _cachedToken);
                        return result;
                    }
                }

                var errResult = await response.Content.ReadFromJsonAsync<LoginResponse>();
                return errResult ?? new LoginResponse { Success = false, ErrorMessage = "Error de conexión." };
            }
            catch (Exception ex)
            {
                return new LoginResponse { Success = false, ErrorMessage = ex.Message };
            }
        }

        public async Task LogoutAsync()
        {
            _cachedToken = null;
            _role = null;
            _fullName = null;
            _tenantId = null;

            await _localStorage.RemoveItemAsync("jwt_token");
            await _localStorage.RemoveItemAsync("user_role");
            await _localStorage.RemoveItemAsync("user_fullname");
            await _localStorage.RemoveItemAsync("user_tenantid");

            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        // Helper to ensure authorization header is set before making calls
        private async Task EnsureAuthHeaderAsync()
        {
            if (string.IsNullOrEmpty(_cachedToken))
            {
                await InitializeAsync();
            }
        }

        #region Dashboard & Reports
        public async Task<dynamic?> GetDashboardStatsAsync()
        {
            await EnsureAuthHeaderAsync();
            try
            {
                return await _httpClient.GetFromJsonAsync<dynamic>("api/reports/dashboard");
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<AcopioTicketDto>> GetTicketsAsync()
        {
            await EnsureAuthHeaderAsync();
            try
            {
                var result = await _httpClient.GetFromJsonAsync<List<AcopioTicketDto>>("api/sync/tickets");
                return result ?? new List<AcopioTicketDto>();
            }
            catch
            {
                return new List<AcopioTicketDto>();
            }
        }
        #endregion

        #region Farmers CRUD
        public async Task<List<FarmerDto>> GetFarmersAsync()
        {
            await EnsureAuthHeaderAsync();
            try
            {
                var result = await _httpClient.GetFromJsonAsync<List<FarmerDto>>("api/masters/farmers");
                return result ?? new List<FarmerDto>();
            }
            catch
            {
                return new List<FarmerDto>();
            }
        }

        public async Task<bool> CreateFarmerAsync(FarmerDto dto)
        {
            await EnsureAuthHeaderAsync();
            var res = await _httpClient.PostAsJsonAsync("api/masters/farmers", dto);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateFarmerAsync(Guid id, FarmerDto dto)
        {
            await EnsureAuthHeaderAsync();
            var res = await _httpClient.PutAsJsonAsync($"api/masters/farmers/{id}", dto);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteFarmerAsync(Guid id)
        {
            await EnsureAuthHeaderAsync();
            var res = await _httpClient.DeleteAsync($"api/masters/farmers/{id}");
            return res.IsSuccessStatusCode;
        }
        #endregion

        #region Fields CRUD
        public async Task<List<FieldDto>> GetFieldsAsync()
        {
            await EnsureAuthHeaderAsync();
            try
            {
                var result = await _httpClient.GetFromJsonAsync<List<FieldDto>>("api/masters/fields");
                return result ?? new List<FieldDto>();
            }
            catch
            {
                return new List<FieldDto>();
            }
        }

        public async Task<bool> CreateFieldAsync(FieldDto dto)
        {
            await EnsureAuthHeaderAsync();
            var res = await _httpClient.PostAsJsonAsync("api/masters/fields", dto);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateFieldAsync(Guid id, FieldDto dto)
        {
            await EnsureAuthHeaderAsync();
            var res = await _httpClient.PutAsJsonAsync($"api/masters/fields/{id}", dto);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteFieldAsync(Guid id)
        {
            await EnsureAuthHeaderAsync();
            var res = await _httpClient.DeleteAsync($"api/masters/fields/{id}");
            return res.IsSuccessStatusCode;
        }
        #endregion

        #region Products CRUD
        public async Task<List<ProductDto>> GetProductsAsync()
        {
            await EnsureAuthHeaderAsync();
            try
            {
                var result = await _httpClient.GetFromJsonAsync<List<ProductDto>>("api/masters/products");
                return result ?? new List<ProductDto>();
            }
            catch
            {
                return new List<ProductDto>();
            }
        }

        public async Task<bool> CreateProductAsync(ProductDto dto)
        {
            await EnsureAuthHeaderAsync();
            var res = await _httpClient.PostAsJsonAsync("api/masters/products", dto);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateProductAsync(Guid id, ProductDto dto)
        {
            await EnsureAuthHeaderAsync();
            var res = await _httpClient.PutAsJsonAsync($"api/masters/products/{id}", dto);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteProductAsync(Guid id)
        {
            await EnsureAuthHeaderAsync();
            var res = await _httpClient.DeleteAsync($"api/masters/products/{id}");
            return res.IsSuccessStatusCode;
        }
        #endregion

        #region TransportUnits CRUD
        public async Task<List<TransportUnitDto>> GetTransportUnitsAsync()
        {
            await EnsureAuthHeaderAsync();
            try
            {
                var result = await _httpClient.GetFromJsonAsync<List<TransportUnitDto>>("api/masters/transportunits");
                return result ?? new List<TransportUnitDto>();
            }
            catch
            {
                return new List<TransportUnitDto>();
            }
        }

        public async Task<bool> CreateTransportUnitAsync(TransportUnitDto dto)
        {
            await EnsureAuthHeaderAsync();
            var res = await _httpClient.PostAsJsonAsync("api/masters/transportunits", dto);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> UpdateTransportUnitAsync(Guid id, TransportUnitDto dto)
        {
            await EnsureAuthHeaderAsync();
            var res = await _httpClient.PutAsJsonAsync($"api/masters/transportunits/{id}", dto);
            return res.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteTransportUnitAsync(Guid id)
        {
            await EnsureAuthHeaderAsync();
            var res = await _httpClient.DeleteAsync($"api/masters/transportunits/{id}");
            return res.IsSuccessStatusCode;
        }
        #endregion
    }
}
