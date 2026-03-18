using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbEtiquetaProducto
{
    public int IdEtiquetaProducto { get; set; }

    public int IdProducto { get; set; }

    public int IdCategoriaEtiqueta { get; set; }

    public virtual TbCategoriaEtiqueta IdCategoriaEtiquetaNavigation { get; set; } = null!;

    public virtual TbProducto IdProductoNavigation { get; set; } = null!;
}
