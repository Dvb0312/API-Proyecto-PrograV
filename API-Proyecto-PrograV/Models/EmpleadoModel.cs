namespace API_Proyecto_PrograV.Models
{
    public class EmpleadoModel
        {
            public int IdEmpleado { get; set; }
            public string? Nombre { get; set; }
            public string? Apellido { get; set; }
            public string? Puesto { get; set; }
            public DateTime FechaContratacion { get; set; }
            public decimal Salario { get; set; }
            public string? CorreoElectronico { get; set; }
            public string? Telefono { get; set; }
            public int IdDepartamento { get; set; }
            public int IdRol { get; set; }
            public byte Estado { get; set; } // 1=Activo, 0=Inactivo
        }
    }

