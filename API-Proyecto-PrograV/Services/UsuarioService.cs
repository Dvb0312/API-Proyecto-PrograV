using API_Proyecto_PrograV.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace API_Proyecto_PrograV.Services
{
    public class UsuarioService
    {
        private readonly string _cs;

        public UsuarioService(IConfiguration configuration)
        {
            _cs = configuration.GetConnectionString("MiConexion")
                  ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<UsuarioModel?> ObtenerPorCorreoAsync(string correo)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("ObtenerUsuarioPorCorreo", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@Correo", correo);

            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            if (await rd.ReadAsync())
            {
                return new UsuarioModel
                {
                    IdUsuario = (int)rd["IdUsuario"],
                    IdEmpleado = rd["IdEmpleado"] as int?,
                    Correo = rd["Correo"]?.ToString() ?? string.Empty,
                    ClaveHash = rd["ClaveHash"]?.ToString() ?? string.Empty,
                    IdRol = (int)rd["IdRol"],
                    Estado = (byte)rd["Estado"]
                };
            }
            return null;
        }

        public static bool VerifyPassword(string passwordPlano, string hashBase64)
        {
            return GenerarHash(passwordPlano) == hashBase64;
        }

        private static string GenerarHash(string clave)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(clave);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
    }
}
