namespace API_Proyecto_PrograV.Models
{
    public class UsuarioModel
    {
        public int IdUsuario { get; set; }
        public int? IdEmpleado { get; set; }
        public string Correo { get; set; } = string.Empty;
        public string ClaveHash { get; set; } = string.Empty; // Hash de la contraseña en Base64
        public int IdRol { get; set; }
        public byte Estado { get; set; }
    }

    public class LoginRequest
    {
        public string Correo { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public string? Token { get; set; }
        public int IdUsuario { get; set; }
        public int? IdEmpleado { get; set; }
        public int IdRol { get; set; }
        public string Correo { get; set; } = string.Empty;
    }
}
