using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbPromocionProducto
{
    public int IdPromocionProducto { get; set; }

    public int IdPromocion { get; set; }

    public int IdProducto { get; set; }

    public virtual TbProducto IdProductoNavigation { get; set; } = null!;

    public virtual TbPromocion IdPromocionNavigation { get; set; } = null!;
}
