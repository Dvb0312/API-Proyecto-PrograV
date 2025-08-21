using API_Proyecto_PrograV.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;

namespace API_Proyecto_PrograV.Services
{
    public class VacacionService
    {
        private readonly string _cs;
        public VacacionService(IConfiguration configuration)
        {
            _cs = configuration.GetConnectionString("MiConexion")
                  ?? throw new ArgumentNullException(nameof(configuration));
        }

        public async Task<List<VacacionModel>> ObtenerVacacionesAsync(int? idEmpleado = null)
        {
            var list = new List<VacacionModel>();
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("ObtenerVacaciones", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdEmpleado", (object?)idEmpleado ?? DBNull.Value);
            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(new VacacionModel
                {
                    IdVacacion = (int)rd["IdVacacion"],
                    IdEmpleado = (int)rd["IdEmpleado"],
                    FechaSolicitud = (DateTime)rd["FechaSolicitud"],
                    DiasSolicitados = (int)rd["DiasSolicitados"],
                    FechaInicio = rd["FechaInicio"] == DBNull.Value ? null : (DateTime?)rd["FechaInicio"],
                    FechaFin = rd["FechaFin"] == DBNull.Value ? null : (DateTime?)rd["FechaFin"],
                    Estado = (byte)rd["Estado"],
                    Observaciones = rd["Observaciones"] == DBNull.Value ? null : rd["Observaciones"]?.ToString()
                });
            }
            return list;
        }

        public async Task<int> InsertarVacacionAsync(VacacionModel v)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("InsertarVacacion", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdEmpleado", v.IdEmpleado);
            cmd.Parameters.AddWithValue("@DiasSolicitados", v.DiasSolicitados);
            cmd.Parameters.AddWithValue("@FechaInicio", (object?)v.FechaInicio ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@FechaFin", (object?)v.FechaFin ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)v.Observaciones ?? DBNull.Value);

            var outId = new SqlParameter("@IdNuevo", SqlDbType.Int) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(outId);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
            return (int)outId.Value;
        }

        public async Task<bool> ActualizarEstadoVacacionAsync(int idVacacion, byte estado, string? observaciones = null)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("ActualizarEstadoVacacion", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdVacacion", idVacacion);
            cmd.Parameters.AddWithValue("@Estado", estado);
            cmd.Parameters.AddWithValue("@Observaciones", (object?)observaciones ?? DBNull.Value);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }
    }
}
