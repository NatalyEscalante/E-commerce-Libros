using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbResena
{
    public int IdResena { get; set; }

    public int IdUsuario { get; set; }

    public int IdProducto { get; set; }

    public string? Comentario { get; set; }

    public byte Valoracion { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public virtual TbProducto IdProductoNavigation { get; set; } = null!;

    public virtual TbUsuario IdUsuarioNavigation { get; set; } = null!;
}
