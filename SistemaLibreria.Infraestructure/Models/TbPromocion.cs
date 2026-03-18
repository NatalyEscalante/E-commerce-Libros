using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbPromocion
{
    public int IdPromocion { get; set; }

    public string NombrePromocion { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Descuento { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public string? TipoPromocion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<TbPromocionCategoria> TbPromocionCategoria { get; set; } = new List<TbPromocionCategoria>();

    public virtual ICollection<TbPromocionProducto> TbPromocionProducto { get; set; } = new List<TbPromocionProducto>();
}
