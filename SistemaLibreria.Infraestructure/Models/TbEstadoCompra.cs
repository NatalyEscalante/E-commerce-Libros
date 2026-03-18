using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbEstadoCompra
{
    public int IdEstado { get; set; }

    public string NombreEstado { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<TbCompra> TbCompra { get; set; } = new List<TbCompra>();
}
