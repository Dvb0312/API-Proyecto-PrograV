using API_Proyecto_PrograV.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;

namespace API_Proyecto_PrograV.Services
{
    public class DepartamentoService
    {
        private readonly string _cs;
        public DepartamentoService(IConfiguration configuration)
        {
            _cs = configuration.GetConnectionString("MiConexion")
                  ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<List<DepartamentoModel>> ObtenerDepartamentosAsync()
        {
            var list = new List<DepartamentoModel>();
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("ObtenerDepartamentos", con) { CommandType = CommandType.StoredProcedure };
            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new DepartamentoModel
                {
                    IdDepartamento = (int)rd["IdDepartamento"],
                    Nombre = rd["Nombre"]?.ToString() ?? string.Empty,
                    Descripcion = rd["Descripcion"] == DBNull.Value ? null : rd["Descripcion"]?.ToString()
                });
            }
            return list;
        }
    }
}

