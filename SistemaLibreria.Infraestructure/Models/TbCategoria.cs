using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbCategoria
{
    public int IdCategoria { get; set; }

    public string NombreCategoria { get; set; } = null!;


    public virtual ICollection<TbPromocionCategoria>? TbPromocionCategoria { get; set; } 

    public virtual ICollection<TbSubCategoria>? TbSubCategoria { get; set; }
}
