using API_Proyecto_PrograV.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;

namespace API_Proyecto_PrograV.Services
{
    public class RolService
    {
        private readonly string _cs;
        public RolService(IConfiguration configuration)
        {
            _cs = configuration.GetConnectionString("MiConexion")
                  ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<List<RolModel>> ObtenerRolesAsync()
        {
            var list = new List<RolModel>();
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("ObtenerRoles", con) { CommandType = CommandType.StoredProcedure };
            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new RolModel
                {
                    IdRol = (int)rd["IdRol"],
                    Nombre = rd["Nombre"]?.ToString() ?? string.Empty,
                    Descripcion = rd["Descripcion"] == DBNull.Value ? null : rd["Descripcion"]?.ToString()
                });
            }
            return list;
        }
    }
}
