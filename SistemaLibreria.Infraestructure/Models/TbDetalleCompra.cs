using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbDetalleCompra
{
    public int IdDetalle { get; set; }

    public int IdCompra { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal? DescuentoAplicado { get; set; }

    public virtual TbCompra IdCompraNavigation { get; set; } = null!;

    public virtual TbProducto IdProductoNavigation { get; set; } = null!;
}
