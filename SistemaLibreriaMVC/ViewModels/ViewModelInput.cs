using System.ComponentModel.DataAnnotations;

namespace SistemaLibreriaMVC.ViewModels
{
    public class ViewModelInput
    {
        [Display(Name = "Cedula")]
        [Required(ErrorMessage = "{0} es un dato requerido")]
        public int? Cedula { get; set; }
        [Required(ErrorMessage = "{0} es un dato requerido")]
        public string? Nombre { get; set; }
        [Required(ErrorMessage = "{0} es un dato requerido")]
        public int? Edad { get; set; }
        [Required(ErrorMessage = "{0} es un dato requerido")]
        public int? Telefono { get; set; }
        [Required(ErrorMessage = "{0} es un dato requerido")]
        public string? Correo { get; set; }
        [Required(ErrorMessage = "{0} es un dato requerido")]
        public int? Estado { get; set; }
    }
}
