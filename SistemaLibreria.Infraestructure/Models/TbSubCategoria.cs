using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbSubCategoria
{
    public int IdSubCategoria { get; set; }

    public string NombreSub { get; set; } = null!;

    public int? IdCategoria { get; set; }

    public virtual TbCategoria? IdCategoriaNavigation { get; set; }


    public virtual ICollection<TbProducto>? TbProducto { get; set; } 
}
