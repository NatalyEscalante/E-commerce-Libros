using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using SistemaLibreria.Infraestructure.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace SistemaLibreria.Application.DTOs
{
    public class PromocionDTO
    {
        public int IdPromocion { get; set; }
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(20, ErrorMessage = "Máximo 20 caracteres")]
        public string NombrePromocion { get; set; } = null!;
        [Required(ErrorMessage = "Es un dato requerido")]
        public string? Descripcion { get; set; }
        [Required(ErrorMessage = "Es un dato requerido")]
        public decimal Descuento { get; set; }
        [Required(ErrorMessage = "Es un dato requerido")]
        public DateTime FechaInicio { get; set; }
        [Required(ErrorMessage = "Es un dato requerido")]
        public DateTime FechaFin { get; set; }
        [Required(ErrorMessage = "Es un dato requerido")]
        public string? TipoPromocion { get; set; }
        [Required(ErrorMessage = "Es un dato requerido")]
        public bool? Activo { get; set; }
        public virtual ICollection<TbPromocionCategoria> TbPromocionCategoria { get; set; } = new List<TbPromocionCategoria>();

        public virtual ICollection<TbPromocionProducto> TbPromocionProducto { get; set; } = new List<TbPromocionProducto>();


        // Propiedad calculada para el estado
        public string Estado
        {
            get
            {
                var now = DateTime.Now;
                if (now >= FechaInicio && now <= FechaFin) return "Vigente";
                if (now > FechaFin) return "Aplicado";
                return "Pendiente";
            }
        }
        


    }
}