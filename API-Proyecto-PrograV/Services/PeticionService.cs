using API_Proyecto_PrograV.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;

namespace API_Proyecto_PrograV.Services
{
    public class PeticionService
    {
        private readonly string _cs;
        public PeticionService(IConfiguration configuration)
        {
            _cs = configuration.GetConnectionString("MiConexion")
                  ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<List<PeticionModel>> ObtenerPeticionesAsync(int? idEmpleado = null, string? tipo = null, byte? estado = null)
        {
            var list = new List<PeticionModel>();
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("ObtenerPeticiones", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdEmpleado", (object?)idEmpleado ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Tipo", (object?)tipo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Estado", (object?)estado ?? DBNull.Value);

            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new PeticionModel
                {
                    IdPeticion = (int)rd["IdPeticion"],
                    IdEmpleado = (int)rd["IdEmpleado"],
                    Tipo = rd["Tipo"]?.ToString() ?? string.Empty,
                    FechaSolicitud = (DateTime)rd["FechaSolicitud"],
                    Estado = (byte)rd["Estado"],
                    DatosJson = rd["DatosJson"] == DBNull.Value ? null : rd["DatosJson"]?.ToString()
                });
            }
            return list;
        }

        public async Task<int> InsertarPeticionAsync(PeticionModel p)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("InsertarPeticion", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdEmpleado", p.IdEmpleado);
            cmd.Parameters.AddWithValue("@Tipo", p.Tipo);
            cmd.Parameters.AddWithValue("@DatosJson", (object?)p.DatosJson ?? DBNull.Value);

            var outId = new SqlParameter("@IdNuevo", SqlDbType.Int) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(outId);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
            return (int)outId.Value;
        }

        public async Task<bool> ActualizarEstadoPeticionAsync(int idPeticion, byte estado)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("ActualizarEstadoPeticion", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdPeticion", idPeticion);
            cmd.Parameters.AddWithValue("@Estado", estado);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
