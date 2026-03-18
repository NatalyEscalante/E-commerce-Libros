using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbCompra
{
    public int IdCompra { get; set; }

    public int IdUsuario { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Impuesto { get; set; }

    public decimal Total { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public int IdEstado { get; set; }

    public string DireccionEnvio { get; set; } = null!;

    public int? IdMetodoPago { get; set; }

    public virtual TbEstadoCompra IdEstadoNavigation { get; set; } = null!;

    public virtual TbMetodoPago? IdMetodoPagoNavigation { get; set; }

    public virtual TbUsuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<TbDetalleCompra> TbDetalleCompra { get; set; } = new List<TbDetalleCompra>();
}
