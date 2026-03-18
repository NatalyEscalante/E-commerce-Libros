using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbItemCarrito
{
    public int IdItem { get; set; }

    public int IdCarrito { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal? Descuento { get; set; }

    public DateTime? FechaAgregado { get; set; }

    public virtual TbCarrito IdCarritoNavigation { get; set; } = null!;

    public virtual TbProducto IdProductoNavigation { get; set; } = null!;
}
