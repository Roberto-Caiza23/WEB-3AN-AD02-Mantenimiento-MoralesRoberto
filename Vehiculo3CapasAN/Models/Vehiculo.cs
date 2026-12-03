using System.ComponentModel.DataAnnotations;

namespace Vehiculo3CapasAN.Models
{
    public class Vehiculo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingrese la placa")]
        [StringLength(10, ErrorMessage = "La placa no puede superar 10 caracteres")]
        public string Placa { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la marca")]
        [StringLength(100, ErrorMessage = "La marca no puede superar 100 caracteres")]
        public string Marca { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el modelo")]
        [StringLength(100, ErrorMessage = "El modelo no puede superar 100 caracteres")]
        public string Modelo { get; set; } = string.Empty;

        [Range(1900, 2100, ErrorMessage = "El año debe estar entre 1900 y 2100")]
        public int Anio { get; set; }

        [Range(0, 2000000, ErrorMessage = "El kilometraje debe estar entre 0 y 2000000")]
        public int Kilometraje { get; set; }
    }
}
