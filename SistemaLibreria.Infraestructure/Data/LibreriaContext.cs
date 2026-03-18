using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SistemaLibreria.Infraestructure.Models;

namespace SistemaLibreria.Infraestructure.Data;

public partial class LibreriaContext : DbContext
{
  
    public LibreriaContext(DbContextOptions<LibreriaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Configuracion> Configuracions { get; set; }

    public virtual DbSet<TbCarrito> TbCarrito { get; set; }

    public virtual DbSet<TbCategoriaEtiqueta> TbCategoriaEtiqueta { get; set; }

    public virtual DbSet<TbCategoria> TbCategoria { get; set; }

    public virtual DbSet<TbCompra> TbCompra { get; set; }

    public virtual DbSet<TbDetalleCompra> TbDetalleCompra { get; set; }

    public virtual DbSet<TbEstadoCompra> TbEstadoCompra { get; set; }

    public virtual DbSet<TbEtiquetaProducto> TbEtiquetaProducto { get; set; }

    public virtual DbSet<TbImagenProducto> TbImagenProducto { get; set; }

    public virtual DbSet<TbItemCarrito> TbItemCarrito { get; set; }

    public virtual DbSet<TbMetodoPago> TbMetodoPago { get; set; }

    public virtual DbSet<TbProducto> TbProducto { get; set; }

    public virtual DbSet<TbPromocion> TbPromocion { get; set; }

    public virtual DbSet<TbPromocionCategoria> TbPromocionCategoria { get; set; }

    public virtual DbSet<TbPromocionProducto> TbPromocionProducto { get; set; }

    public virtual DbSet<TbResena> TbResena { get; set; }

    public virtual DbSet<TbRol> TbRol { get; set; }

    public virtual DbSet<TbSubCategoria> TbSubCategoria { get; set; }

    public virtual DbSet<TbUsuario> TbUsuario { get; set; }

  
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Configuracion>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Configuracion");

            entity.Property(e => e.Propiedad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("propiedad");
            entity.Property(e => e.Recurso)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("recurso");
            entity.Property(e => e.Valor)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("valor");
        });

        modelBuilder.Entity<TbCarrito>(entity =>
        {
            entity.HasKey(e => e.IdCarrito).HasName("PK__tb_Carri__7AF85448FA47DEE4");

            entity.ToTable("tb_Carrito");

            entity.HasIndex(e => e.IdUsuario, "UQ__tb_Carri__645723A7FA34DAB5").IsUnique();

            entity.Property(e => e.IdCarrito).HasColumnName("idCarrito");
            entity.Property(e => e.FechaActualizacion)
                .HasColumnType("datetime")
                .HasColumnName("fechaActualizacion");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaCreacion");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.TbCarrito)
                .HasForeignKey<TbCarrito>(d => d.IdUsuario)
                .HasConstraintName("FK__tb_Carrit__idUsu__3E1D39E1");
        });

        modelBuilder.Entity<TbCategoriaEtiqueta>(entity =>
        {
            entity.HasKey(e => e.IdCategoriaEtiqueta).HasName("PK__tb_Categ__63F9EC57A482AFB4");

            entity.ToTable("tb_CategoriaEtiqueta");

            entity.HasIndex(e => e.NombreEtiqueta, "UQ__tb_Categ__02638C4402F09E4A").IsUnique();

            entity.Property(e => e.IdCategoriaEtiqueta).HasColumnName("id_CategoriaEtiqueta");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.NombreEtiqueta)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombreEtiqueta");
        });

        modelBuilder.Entity<TbCategoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PK__tb_Categ__8A3D240CB0B3C265");

            entity.ToTable("tb_Categoria");

            entity.HasIndex(e => e.NombreCategoria, "UQ__tb_Categ__788BF0FAEEE5F779").IsUnique();

            entity.Property(e => e.IdCategoria).HasColumnName("id_Categoria");
            entity.Property(e => e.NombreCategoria)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombreCategoria");
        });

        modelBuilder.Entity<TbCompra>(entity =>
        {
            entity.HasKey(e => e.IdCompra).HasName("PK__tb_Compr__B7AC341D13B55F47");

            entity.ToTable("tb_Compra");

            entity.Property(e => e.IdCompra).HasColumnName("id_Compra");
            entity.Property(e => e.DireccionEnvio)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("direccionEnvio");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaCreacion");
            entity.Property(e => e.IdEstado).HasColumnName("id_Estado");
            entity.Property(e => e.IdMetodoPago).HasColumnName("id_MetodoPago");
            entity.Property(e => e.IdUsuario).HasColumnName("id_Usuario");
            entity.Property(e => e.Impuesto)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("impuesto");
            entity.Property(e => e.Subtotal)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("subtotal");
            entity.Property(e => e.Total)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("total");

            entity.HasOne(d => d.IdEstadoNavigation).WithMany(p => p.TbCompra)
                .HasForeignKey(d => d.IdEstado)
                .HasConstraintName("fk_EstadoCompra");

            entity.HasOne(d => d.IdMetodoPagoNavigation).WithMany(p => p.TbCompra)
                .HasForeignKey(d => d.IdMetodoPago)
                .HasConstraintName("fk_MetodoPago");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.TbCompras)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("fk_UsuarioCompra");
        });

        modelBuilder.Entity<TbDetalleCompra>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("PK__tb_Detal__8BEB6E7491E10B50");

            entity.ToTable("tb_DetalleCompra");

            entity.Property(e => e.IdDetalle).HasColumnName("id_Detalle");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.DescuentoAplicado)
                .HasDefaultValue(0.00m)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("descuentoAplicado");
            entity.Property(e => e.IdCompra).HasColumnName("id_Compra");
            entity.Property(e => e.IdProducto).HasColumnName("id_Producto");
            entity.Property(e => e.PrecioUnitario)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("precioUnitario");

            entity.HasOne(d => d.IdCompraNavigation).WithMany(p => p.TbDetalleCompra)
                .HasForeignKey(d => d.IdCompra)
                .HasConstraintName("fk_CompraDetalle");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.TbDetalleCompra)
                .HasForeignKey(d => d.IdProducto)
                .HasConstraintName("fk_ProductoCompraDetalle");
        });

        modelBuilder.Entity<TbEstadoCompra>(entity =>
        {
            entity.HasKey(e => e.IdEstado).HasName("PK__tb_Estad__2319EB0204AAB27D");

            entity.ToTable("tb_EstadoCompra");

            entity.HasIndex(e => e.NombreEstado, "UQ__tb_Estad__F272D1EEBF5FE6B2").IsUnique();

            entity.Property(e => e.IdEstado).HasColumnName("id_Estado");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.NombreEstado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombreEstado");
        });

        modelBuilder.Entity<TbEtiquetaProducto>(entity =>
        {
            entity.HasKey(e => e.IdEtiquetaProducto).HasName("PK__tb_Etiqu__DD7B0A416051D710");

            entity.ToTable("tb_EtiquetaProducto");

            entity.Property(e => e.IdEtiquetaProducto).HasColumnName("id_EtiquetaProducto");
            entity.Property(e => e.IdCategoriaEtiqueta).HasColumnName("id_CategoriaEtiqueta");
            entity.Property(e => e.IdProducto).HasColumnName("id_Producto");

            entity.HasOne(d => d.IdCategoriaEtiquetaNavigation).WithMany(p => p.TbEtiquetaProducto)
                .HasForeignKey(d => d.IdCategoriaEtiqueta)
                .HasConstraintName("fk_Etiqueta");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.TbEtiquetaProducto)
                .HasForeignKey(d => d.IdProducto)
                .HasConstraintName("fk_ProductoEtiqueta");
        });

        modelBuilder.Entity<TbImagenProducto>(entity =>
        {
            entity.HasKey(e => e.IdImagen).HasName("PK__tb_Image__F363388E1F59252F");

            entity.ToTable("tb_ImagenProducto");

            entity.Property(e => e.IdImagen).HasColumnName("id_Imagen");
            entity.Property(e => e.EsPrincipal).HasColumnName("esPrincipal");
            entity.Property(e => e.IdProducto).HasColumnName("id_Producto");
            entity.Property(e => e.UrlImagen).HasColumnName("urlImagen");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.TbImagenProducto)
                .HasForeignKey(d => d.IdProducto)
                .HasConstraintName("fk_ProductoImg");
        });

        modelBuilder.Entity<TbItemCarrito>(entity =>
        {
            entity.HasKey(e => e.IdItem).HasName("PK__tb_ItemC__AD19426853F9CCBF");

            entity.ToTable("tb_ItemCarrito");

            entity.Property(e => e.IdItem).HasColumnName("idItem");
            entity.Property(e => e.Cantidad)
                .HasDefaultValue(1)
                .HasColumnName("cantidad");
            entity.Property(e => e.Descuento)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("descuento");
            entity.Property(e => e.FechaAgregado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaAgregado");
            entity.Property(e => e.IdCarrito).HasColumnName("idCarrito");
            entity.Property(e => e.IdProducto).HasColumnName("idProducto");
            entity.Property(e => e.PrecioUnitario)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("precioUnitario");

            entity.HasOne(d => d.IdCarritoNavigation).WithMany(p => p.TbItemCarrito)
                .HasForeignKey(d => d.IdCarrito)
                .HasConstraintName("FK__tb_ItemCa__idCar__43D61337");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.TbItemCarrito)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__tb_ItemCa__idPro__44CA3770");
        });

        modelBuilder.Entity<TbMetodoPago>(entity =>
        {
            entity.HasKey(e => e.IdMetodoPago).HasName("PK__tb_Metod__1D3E3428B2BB2C16");

            entity.ToTable("tb_MetodoPago");

            entity.Property(e => e.IdMetodoPago).HasColumnName("id_MetodoPago");
            entity.Property(e => e.Metodo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("metodo");
        });

        modelBuilder.Entity<TbProducto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK__tb_Produ__DB05CEDBCDE83832");

            entity.ToTable("tb_Producto");

            entity.Property(e => e.IdProducto).HasColumnName("id_Producto");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.IdSubCategoria).HasColumnName("id_SubCategoria");
            entity.Property(e => e.NombreProducto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombreProducto");
            entity.Property(e => e.Precio)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("precio");
            entity.Property(e => e.Stock).HasColumnName("stock");

            entity.HasOne(d => d.IdSubCategoriaNavigation).WithMany(p => p.TbProducto)
                .HasForeignKey(d => d.IdSubCategoria)
                .HasConstraintName("fk_SubCategoria");
        });

        modelBuilder.Entity<TbPromocion>(entity =>
        {
            entity.HasKey(e => e.IdPromocion).HasName("PK__tb_Promo__FC69B676012B5E34");

            entity.ToTable("tb_Promocion");

            entity.Property(e => e.IdPromocion).HasColumnName("id_Promocion");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("descripcion");
            entity.Property(e => e.Descuento)
                .HasColumnType("decimal(5, 2)")
                .HasColumnName("descuento");
            entity.Property(e => e.FechaFin)
                .HasColumnType("datetime")
                .HasColumnName("fechaFin");
            entity.Property(e => e.FechaInicio)
                .HasColumnType("datetime")
                .HasColumnName("fechaInicio");
            entity.Property(e => e.NombrePromocion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombrePromocion");
            entity.Property(e => e.TipoPromocion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("tipoPromocion");
        });

        modelBuilder.Entity<TbPromocionCategoria>(entity =>
        {
            entity.HasKey(e => e.IdPromocionCategoria).HasName("PK__tb_Promo__EFAF3FA2EC816115");

            entity.ToTable("tb_PromocionCategoria");

            entity.HasIndex(e => new { e.IdPromocion, e.IdCategoria }, "UQ_Promocion_Categoria").IsUnique();

            entity.Property(e => e.IdPromocionCategoria).HasColumnName("id_PromocionCategoria");
            entity.Property(e => e.IdCategoria).HasColumnName("id_Categoria");
            entity.Property(e => e.IdPromocion).HasColumnName("id_Promocion");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.TbPromocionCategoria)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionCategoria_Categoria");

            entity.HasOne(d => d.IdPromocionNavigation).WithMany(p => p.TbPromocionCategoria)
                .HasForeignKey(d => d.IdPromocion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionCategoria_Promocion");
        });

        modelBuilder.Entity<TbPromocionProducto>(entity =>
        {
            entity.HasKey(e => e.IdPromocionProducto).HasName("PK__tb_Promo__D5DFA02279F6CF23");

            entity.ToTable("tb_PromocionProducto");

            entity.HasIndex(e => new { e.IdPromocion, e.IdProducto }, "UQ_Promocion_Producto").IsUnique();

            entity.Property(e => e.IdPromocionProducto).HasColumnName("id_PromocionProducto");
            entity.Property(e => e.IdProducto).HasColumnName("id_Producto");
            entity.Property(e => e.IdPromocion).HasColumnName("id_Promocion");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.TbPromocionProducto)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionProducto_Producto");

            entity.HasOne(d => d.IdPromocionNavigation).WithMany(p => p.TbPromocionProducto)
                .HasForeignKey(d => d.IdPromocion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PromocionProducto_Promocion");
        });

        modelBuilder.Entity<TbResena>(entity =>
        {
            entity.HasKey(e => e.IdResena).HasName("PK__tb_Resen__0AB9DA15534C211D");

            entity.ToTable("tb_Resena");

            entity.Property(e => e.IdResena).HasColumnName("id_Resena");
            entity.Property(e => e.Comentario)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("comentario");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("fechaCreacion");
            entity.Property(e => e.IdProducto).HasColumnName("id_Producto");
            entity.Property(e => e.IdUsuario).HasColumnName("id_Usuario");
            entity.Property(e => e.Valoracion).HasColumnName("valoracion");

            entity.HasOne(d => d.IdProductoNavigation).WithMany(p => p.TbResena)
                .HasForeignKey(d => d.IdProducto)
                .HasConstraintName("fk_ProductoResena");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.TbResenas)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("fk_UsuarioResena");
        });

        modelBuilder.Entity<TbRol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__tb_Rol__76482FD2B39DC6B0");

            entity.ToTable("tb_Rol");

            entity.HasIndex(e => e.NombreRol, "UQ__tb_Rol__2787B00C1E808777").IsUnique();

            entity.Property(e => e.IdRol).HasColumnName("id_Rol");
            entity.Property(e => e.NombreRol)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nombreRol");
        });

        modelBuilder.Entity<TbSubCategoria>(entity =>
        {
            entity.HasKey(e => e.IdSubCategoria).HasName("PK__tb_SubCa__91E7B7636831F491");

            entity.ToTable("tb_SubCategoria");

            entity.HasIndex(e => e.NombreSub, "UQ__tb_SubCa__274949C096063851").IsUnique();

            entity.Property(e => e.IdSubCategoria).HasColumnName("id_SubCategoria");
            entity.Property(e => e.IdCategoria).HasColumnName("id_Categoria");
            entity.Property(e => e.NombreSub)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombreSub");

            entity.HasOne(d => d.IdCategoriaNavigation).WithMany(p => p.TbSubCategoria)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("fk_Categoria");
        });

        modelBuilder.Entity<TbUsuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__tb_Usuar__645723A6D0E1E455");

            entity.ToTable("tb_Usuario");

            entity.HasIndex(e => e.Correo, "UQ__tb_Usuar__2A586E0BAF714478").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("id_Usuario");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Contrasena)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("contrasena");
            entity.Property(e => e.Correo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("correo");
            entity.Property(e => e.IdRol).HasColumnName("id_Rol");
            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombreUsuario");
            entity.Property(e => e.Pais)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("pais");
            entity.Property(e => e.Telefono)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("telefono");

            entity.HasOne(d => d.IdRolNavigation).WithMany(p => p.TbUsuarios)
                .HasForeignKey(d => d.IdRol)
                .HasConstraintName("fk_Rol");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
