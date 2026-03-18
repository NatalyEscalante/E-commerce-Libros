using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbCategoriaEtiqueta
{
    public int IdCategoriaEtiqueta { get; set; }

    public string NombreEtiqueta { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<TbEtiquetaProducto> TbEtiquetaProducto { get; set; } = new List<TbEtiquetaProducto>();
}
