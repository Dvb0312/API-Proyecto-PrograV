using API_Proyecto_PrograV.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;

namespace API_Proyecto_PrograV.Services
{
    public class EmpleadoService
    {
        private readonly string _cs;

        public EmpleadoService(IConfiguration configuration)
        {
            _cs = configuration.GetConnectionString("MiConexion")
                  ?? throw new ArgumentNullException(nameof(configuration),
                        "La cadena de conexión 'MiConexion' no está configurada.");
        }

        public async Task<List<EmpleadoModel>> ObtenerEmpleadosAsync()
        {
            var list = new List<EmpleadoModel>();
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("ObtenerEmpleados", con) { CommandType = CommandType.StoredProcedure };

            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            while (await rd.ReadAsync())
            {
                list.Add(MapEmpleado(rd));
            }
            return list;
        }

        public async Task<EmpleadoModel?> ObtenerEmpleadoPorIdAsync(int id)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("ObtenerEmpleadoPorId", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdEmpleado", id);

            await con.OpenAsync();
            using var rd = await cmd.ExecuteReaderAsync();
            return await rd.ReadAsync() ? MapEmpleado(rd) : null;
        }

        public async Task<int> CrearEmpleadoAsync(EmpleadoModel e)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("InsertarEmpleado", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@Nombre", e.Nombre);
            cmd.Parameters.AddWithValue("@Apellido", e.Apellido);
            cmd.Parameters.AddWithValue("@Puesto", e.Puesto);
            cmd.Parameters.AddWithValue("@FechaContratacion", e.FechaContratacion);
            cmd.Parameters.AddWithValue("@Salario", e.Salario);
            cmd.Parameters.AddWithValue("@CorreoElectronico", e.CorreoElectronico);
            cmd.Parameters.AddWithValue("@Telefono", (object?)e.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IdDepartamento", e.IdDepartamento);
            cmd.Parameters.AddWithValue("@IdRol", e.IdRol);

            var outId = new SqlParameter("@IdNuevo", SqlDbType.Int) { Direction = ParameterDirection.Output };
            cmd.Parameters.Add(outId);

            await con.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
            return (int)outId.Value;
        }

        public async Task<bool> ActualizarEmpleadoAsync(int id, EmpleadoModel e)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("ActualizarEmpleado", con) { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.AddWithValue("@IdEmpleado", id);
            cmd.Parameters.AddWithValue("@Nombre", e.Nombre);
            cmd.Parameters.AddWithValue("@Apellido", e.Apellido);
            cmd.Parameters.AddWithValue("@Puesto", e.Puesto);
            cmd.Parameters.AddWithValue("@FechaContratacion", e.FechaContratacion);
            cmd.Parameters.AddWithValue("@Salario", e.Salario);
            cmd.Parameters.AddWithValue("@CorreoElectronico", e.CorreoElectronico);
            cmd.Parameters.AddWithValue("@Telefono", (object?)e.Telefono ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@IdDepartamento", e.IdDepartamento);
            cmd.Parameters.AddWithValue("@IdRol", e.IdRol);
            cmd.Parameters.AddWithValue("@Estado", e.Estado);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarEmpleadoAsync(int id)
        {
            using var con = new SqlConnection(_cs);
            using var cmd = new SqlCommand("EliminarEmpleado", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@IdEmpleado", id);

            await con.OpenAsync();
            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        private static EmpleadoModel MapEmpleado(SqlDataReader rd)
        {
            return new EmpleadoModel
            {
                IdEmpleado = (int)rd["IdEmpleado"],
                Nombre = rd["Nombre"]?.ToString() ?? string.Empty,
                Apellido = rd["Apellido"]?.ToString() ?? string.Empty,
                Puesto = rd["Puesto"]?.ToString() ?? string.Empty,
                FechaContratacion = (DateTime)rd["FechaContratacion"],
                Salario = (decimal)rd["Salario"],
                CorreoElectronico = rd["CorreoElectronico"]?.ToString() ?? string.Empty,
                Telefono = rd["Telefono"] == DBNull.Value ? null : rd["Telefono"]?.ToString(),
                IdDepartamento = (int)rd["IdDepartamento"],
                IdRol = (int)rd["IdRol"],
                Estado = (byte)rd["Estado"]
            };
        }
    }
}

