using Microsoft.AspNetCore.Http;
using SistemaLibreria.Application.DTOs;
using SistemaLibreria.Infraestructure.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaLibreria.Application.DTOs
{
    public class ImagenProductoDTO
    {
        public int IdImagen { get; set; }
        public byte[] UrlImagen { get; set; } = null!;
        public bool EsPrincipal { get; set; }
        public int IdProducto { get; set; }

        public virtual ProductoDTO IdProductoNavigation { get; set; } = null!;


        /* Propiedad calculada para la URL base64
        public string UrlImagenBase64 =>
            ImagenBytes != null ? $"data:image/jpeg;base64,{Convert.ToBase64String(ImagenBytes)}" : string.Empty;*/
    }
}