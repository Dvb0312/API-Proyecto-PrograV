namespace API_Proyecto_PrograV.Models
{
        public class PeticionModel
        {
                public int IdPeticion { get; set; }
                public int IdEmpleado { get; set; }
                public string Tipo { get; set; } // "ConstanciaSalario","Liquidacion","Otro"
                public DateTime FechaSolicitud { get; set; }
                public byte Estado { get; set; } // 0=Pendiente,1=Procesada,2=Rechazada
                public string? DatosJson { get; set; }
            }
    }

