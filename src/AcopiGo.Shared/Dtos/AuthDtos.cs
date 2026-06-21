using System.ComponentModel.DataAnnotations;

namespace AcopiGo.Shared.Dtos
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "El correo o usuario es requerido.")]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es requerida.")]
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
        public string Role { get; set; } = string.Empty;
        public string TenantId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }

    public class RegisterTenantRequest
    {
        [Required(ErrorMessage = "El nombre de la empresa es requerido.")]
        public string TenantName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El RUC es requerido.")]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "El RUC debe tener 11 dígitos.")]
        public string Ruc { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre completo del administrador es requerido.")]
        public string AdminFullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo electrónico es requerido.")]
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
        public string AdminEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es requerida.")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
        public string AdminPassword { get; set; } = string.Empty;
    }

    public class RegisterTenantResponse
    {
        public bool Success { get; set; }
        public string TenantId { get; set; } = string.Empty;
        public string AdminUserId { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }
}
