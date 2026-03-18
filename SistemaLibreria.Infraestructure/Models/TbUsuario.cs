using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbUsuario
{
    public int IdUsuario { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Contrasena { get; set; } = null!;

    public int IdRol { get; set; }

    public string? Pais { get; set; }

    public string? Telefono { get; set; }

    public bool? Activo { get; set; }

    public virtual TbRol IdRolNavigation { get; set; } = null!;

    public virtual TbCarrito? TbCarrito { get; set; }

    public virtual ICollection<TbCompra> TbCompras { get; set; } = new List<TbCompra>();

    public virtual ICollection<TbResena> TbResenas { get; set; } = new List<TbResena>();
}
