using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbPromocionCategoria
{
    public int IdPromocionCategoria { get; set; }

    public int IdPromocion { get; set; }

    public int IdCategoria { get; set; }

    public virtual TbCategoria IdCategoriaNavigation { get; set; } = null!;

    public virtual TbPromocion IdPromocionNavigation { get; set; } = null!;
}
