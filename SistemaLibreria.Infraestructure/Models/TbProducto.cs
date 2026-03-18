using System;
using System.Collections.Generic;

namespace SistemaLibreria.Infraestructure.Models;

public partial class TbProducto
{
    public int IdProducto { get; set; }

    public string NombreProducto { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }

    public int IdSubCategoria { get; set; }

    public int Stock { get; set; }

    public bool? Activo { get; set; }

    public virtual TbSubCategoria IdSubCategoriaNavigation { get; set; } = null!;

    public virtual ICollection<TbDetalleCompra> TbDetalleCompra { get; set; } = new List<TbDetalleCompra>();

    public virtual ICollection<TbEtiquetaProducto> TbEtiquetaProducto { get; set; } = new List<TbEtiquetaProducto>();

    public virtual ICollection<TbImagenProducto> TbImagenProducto { get; set; } = new List<TbImagenProducto>();

    public virtual ICollection<TbItemCarrito> TbItemCarrito { get; set; } = new List<TbItemCarrito>();

    public virtual ICollection<TbPromocionProducto> TbPromocionProducto { get; set; } = new List<TbPromocionProducto>();

    public virtual ICollection<TbResena> TbResena { get; set; } = new List<TbResena>();
}
