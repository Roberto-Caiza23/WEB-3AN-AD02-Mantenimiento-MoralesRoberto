using System.ComponentModel.DataAnnotations;

namespace Vehiculo3CapasAN.Models
{
    public class Mantenimiento
    {
        // Estados permitidos (se muestran como radio buttons y se validan en el servidor)
        public static readonly string[] Estados = { "Pendiente", "En proceso", "Completado" };

        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un vehículo")]
        public int IdVehiculo { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Seleccione un tipo de mantenimiento")]
        public int IdTipoMantenimiento { get; set; }

        [Required(ErrorMessage = "Ingrese la fecha")]
        public DateTime? Fecha { get; set; }

        [Required(ErrorMessage = "Ingrese la hora")]
        public TimeSpan? Hora { get; set; }

        [Required(ErrorMessage = "Ingrese el kilometraje")]
        [Range(0, 2000000, ErrorMessage = "El kilometraje debe estar entre 0 y 2000000")]
        public int? Kilometraje { get; set; }

        [Required(ErrorMessage = "Seleccione el estado")]
        public string Estado { get; set; } = "Pendiente";

        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar 500 caracteres")]
        public string? Observaciones { get; set; }

        // Datos de solo lectura que vienen del JOIN (para el listado)
        public string? PlacaVehiculo { get; set; }
        public string? NombreTipo { get; set; }
    }
}
