namespace API_Proyecto_PrograV.Models
{
    public class VacacionModel
    {
        public int IdVacacion { get; set; }
        public int IdEmpleado { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public int DiasSolicitados { get; set; }
        public DateTime? FechaInicio { get; set; }  // Nullable: coincide con DB y tu Service
        public DateTime? FechaFin { get; set; }     // Nullable: coincide con DB y tu Service
        public byte Estado { get; set; }            // 0=Pendiente,1=Aprobado,2=Rechazado
        public string? Observaciones { get; set; }
    }
}
