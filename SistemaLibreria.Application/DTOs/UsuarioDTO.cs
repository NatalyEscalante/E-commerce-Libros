using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaLibreria.Infraestructure.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;


namespace SistemaLibreria.Application.DTOs
{
    public class UsuarioDTO
    {
        public int IdUsuario { get; set; }

        [Required(ErrorMessage = "El nombre es un dato requerido")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]+$", ErrorMessage = "El nombre debe contener solo letras")]
        public string NombreUsuario { get; set; } = null!;

        [Required(ErrorMessage = "El correo es un dato requerido")]
        [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido")]
        public string Correo { get; set; } = null!;

        [Required(ErrorMessage = "La contraseña es un dato requerido")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public string Contrasena { get; set; } = null!;

        // IdRol por defecto
        public int IdRol { get; set; } = 2;

        public string? Pais { get; set; }

        [Required(ErrorMessage = "El teléfono es un dato requerido")]
        [RegularExpression(@"^\d+$", ErrorMessage = "El teléfono debe contener solo números")]
        public string? Telefono { get; set; }

        public bool? Activo { get; set; }

        
        [ValidateNever]
        public virtual RolDTOs? IdRolNavigation { get; set; }

        public virtual ICollection<TbCompra> TbCompra { get; set; } = new List<TbCompra>();
        public virtual ICollection<ResenaDTO> TbResena { get; set; } = new List<ResenaDTO>();
    }
}
