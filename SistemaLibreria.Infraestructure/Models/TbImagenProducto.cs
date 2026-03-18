using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbImagenProducto
{
    public int IdImagen { get; set; }

    public int IdProducto { get; set; }

    public bool? EsPrincipal { get; set; }

    public byte[]? UrlImagen { get; set; }

    public virtual TbProducto IdProductoNavigation { get; set; } = null!;
}
