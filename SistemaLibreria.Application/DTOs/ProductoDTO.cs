using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaLibreria.Application.DTOs
{
    public class  ProductoDTO
    {
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "Es un dato requerido")]
        public string? NombreProducto { get; set; } = null!;
        [Required(ErrorMessage = "Es un dato requerido")]
        public string? Descripcion { get; set; }
        [Required(ErrorMessage = "Es un dato requerido")]
        public decimal Precio { get; set; }
        [Required(ErrorMessage = "Es un dato requerido")]
        public int IdSubCategoria { get; set; }
        [Required(ErrorMessage = "Es un dato requerido")]
        public int Stock { get; set; }
        [Required(ErrorMessage = "Es un dato requerido")]
        public bool? Activo { get; set; }

        public virtual SubCategoriaDTO? IdSubCategoriaNavigation { get; set; }

        public virtual ICollection<TbDetalleCompra> TbDetalleCompra { get; set; } = new List<TbDetalleCompra>();

        public virtual ICollection<EtiquetaProductoDTO> TbEtiquetaProducto { get; set; } = new List<EtiquetaProductoDTO>();

        public virtual ICollection<ImagenProductoDTO> TbImagenProducto { get; set; } = new List<ImagenProductoDTO>();

        public virtual ICollection<PromocionProductoDTO> TbPromocionProducto { get; set; } = new List<PromocionProductoDTO>();

        public virtual ICollection<ResenaDTO> TbResena { get; set; } = new List<ResenaDTO>();

    }

}

