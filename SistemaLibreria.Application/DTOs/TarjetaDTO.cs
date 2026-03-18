using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class TarjetaDTO
    {
        [Required(ErrorMessage = "El titular de la tarjeta es requerido")]
        [StringLength(30, ErrorMessage = "Máximo 30 caracteres")]
        public string Titular { get; set; } = null!;

        [Required(ErrorMessage = "El número de tarjeta es requerido")]
        [RegularExpression(@"^[0-9]{16}$", ErrorMessage = "El número de tarjeta debe tener 16 dígitos")]
        
        public string NumeroTarjeta { get; set; } = null!;

        [Required(ErrorMessage = "La fecha de expiración es requerida")]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/([0-9]{2})$",
            ErrorMessage = "Formato debe ser MM/AA")]
        public string FechaExpiracion { get; set; } = null!;

        [Required(ErrorMessage = "El CVV es requerido")]
        [RegularExpression(@"^[0-9]{3,4}$", ErrorMessage = "CVV debe tener 3 o 4 dígitos")]
        public string CVV { get; set; } = null!;

        public bool EsValido()
        {
            return !string.IsNullOrEmpty(Titular) &&
                   !string.IsNullOrEmpty(NumeroTarjeta) &&
                   !string.IsNullOrEmpty(FechaExpiracion) &&
                   !string.IsNullOrEmpty(CVV);
        }
    }
}
