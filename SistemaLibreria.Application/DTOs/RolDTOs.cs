using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class RolDTOs
    {
        public int IdRol { get; set; }
        public string NombreRol { get; set; } = null!;
        public virtual ICollection<UsuarioDTO> TbUsuario { get; set; } = new List<UsuarioDTO>();
    }
}
