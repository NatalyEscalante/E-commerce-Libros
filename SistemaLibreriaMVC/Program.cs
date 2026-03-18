using Microsoft.EntityFrameworkCore;
using SistemaLibreria.Application.Profiles;
using SistemaLibreria.Application.Services.Implementations;
using SistemaLibreria.Application.Services.Interfaces;
using SistemaLibreria.Infraestructure.Data;
using SistemaLibreria.Infraestructure.Repository.Implementations;
using SistemaLibreria.Infraestructure.Repository.Interfaces;

using SistemaLibreriaMVC.Middleware;
using Serilog;
using Serilog.Events;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using SistemaLibreria.Application.Config;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<AppConfig>(builder.Configuration);
builder.Services.AddHttpClient();

// Add services to the container.
builder.Services.AddControllersWithViews();


// Configurar D.I.
//Repository
builder.Services.AddTransient<IRepositoryUsuario, RepositoryUsuario>();
builder.Services.AddTransient<IRepositoryRol, RepositoryRol>();
builder.Services.AddTransient<IRepositoryProducto, RepositoryProducto>();
builder.Services.AddTransient<IRepositorySubCategoria, RepositorySubCategoria>();
builder.Services.AddTransient<IRepositoryPromocion, RepositoryPromocion>();
builder.Services.AddTransient<IRepositoryResenas, RepositoryResenas>();
builder.Services.AddTransient<IRepositoryEtiquetaProducto, RepositoryEtiquetaProducto>();
builder.Services.AddTransient<IRepositoryEtiqueta,  RepositoryEtiqueta>();
builder.Services.AddTransient<IRepositoryImagenProducto, RepositoryImagenProducto>();
builder.Services.AddTransient<IRepositoryPromocionCategoria, RepositoryPromocionCategoria>();
builder.Services.AddTransient<IRepositoryPromocionProducto, RepositoryPromocionProducto>();
builder.Services.AddTransient<IRepositoryCategoria, RepositoryCategoria>();
builder.Services.AddTransient<IRepositoryUsuario, RepositoryUsuario>();
builder.Services.AddTransient<IRepositoryCarrito, RepositoryCarrito>();
builder.Services.AddTransient<IRepositoryItemCarrito, RepositoryItemCarrito>();
builder.Services.AddTransient<IRepositoryDetalleCompra, RepositoryDetalleCompra>();
builder.Services.AddTransient<IRepositoryCompra, RepositoryCompra>();
builder.Services.AddTransient<IRepositoryMetodoPago, RepositoryMetodoPago>();


//Services
builder.Services.AddTransient<IServiceUsuario, ServiceUsuario>();
builder.Services.AddTransient<IServiceRol, ServiceRol>();
builder.Services.AddTransient<IServiceProducto, ServiceProducto>();
builder.Services.AddTransient<IServiceSubCategoria, ServiceSubCategoria>();
builder.Services.AddTransient<IServicePromocion, ServicePromocion>();

builder.Services.AddTransient<IServiceResenas, ServiceResenas>();
builder.Services.AddTransient<IServiceEtiquetaProducto, ServiceEtiquetaProducto>();
builder.Services.AddTransient<IServiceEtiqueta,  ServiceEtiqueta>();
builder.Services.AddTransient<IServiceImagenProducto,  ServiceImagenProducto>();
builder.Services.AddTransient<IServicePromocionCategoria, ServicePromocionCategoria>();
builder.Services.AddTransient<IServicePromocionProducto, ServicePromocionProducto>();
builder.Services.AddTransient<IServiceCategoria, ServiceCategoria>();
builder.Services.AddTransient<IServiceUsuario, ServiceUsuario>();
builder.Services.AddTransient<IServiceCarrito, ServiceCarrito>();
builder.Services.AddTransient<IServiceItemCarrito, ServiceItemCarrito>();
builder.Services.AddTransient<IServiceDetalleCompra, ServiceDetalleCompra>();
builder.Services.AddTransient<IServiceCompra, ServiceCompra>();
builder.Services.AddTransient<IServiceMetodoPago, ServiceMetodoPago>();



builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/Index";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        options.AccessDeniedPath = "/Login/Forbidden/";
    });

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(
            new ResponseCacheAttribute
            {
                NoStore = true,
                Location = ResponseCacheLocation.None,
            }
        );
});



//Configurar Automapper
builder.Services.AddAutoMapper(config =>
{
    config.AddProfile<UsuarioProfile>();
    config.AddProfile<RolProfile>();
    config.AddProfile<ProductoProfile>();
    config.AddProfile<SubCategoriaProfile>();
    config.AddProfile<PromocionProfile>();
    config.AddProfile<ResenasProfile>();
    config.AddProfile<EtiquetaProductoProfile>();
    config.AddProfile<EtiquetaProfile>();
    config.AddProfile<PromocionCategoriaProfile>();
    config.AddProfile<PromocionProductoProfile>();
    config.AddProfile<CategoriaProfile>();
   config.AddProfile<ImagenProductoProfile>();
    config.AddProfile<UsuarioProfile>();
    config.AddProfile<CarritoProfile>();
    config.AddProfile<ItemCarritoProfile>();
    config.AddProfile<DetalleCompraProfile>();
    config.AddProfile<CompraProfile>();
    config.AddProfile<MetodoPagoProfile>();
    config.AddProfile<EstadoCompraProfile>();
});

// Configuar Conexión a la Base de Datos SQL
builder.Services.AddDbContext<LibreriaContext>(options =>
{
    // it read appsettings.json file
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlServerDataBase"));
    if (builder.Environment.IsDevelopment())
        options.EnableSensitiveDataLogging();
});




//Configuración Serilog
// Logger. P.E. Verbose = muestra SQl Statement
var logger = new LoggerConfiguration()
// Limitar la información de depuración
.MinimumLevel.Override("Microsoft", LogEventLevel.Error)
.Enrich.FromLogContext()
// Log LogEventLevel.Verbose muestra mucha información,pero no es necesaria solo para el proceso de depuración
.WriteTo.Console(LogEventLevel.Information)
.WriteTo.Logger(l => l.Filter.ByIncludingOnly(e => e.Level == LogEventLevel.Information).WriteTo.File(@"Logs\Info-.log", shared: true, encoding: Encoding.ASCII, rollingInterval: RollingInterval.Day))
.WriteTo.Logger(l => l.Filter.ByIncludingOnly(e => e.Level == LogEventLevel.Debug).WriteTo.File(@"Logs\Debug-.log", shared: true, encoding: System.Text.Encoding.ASCII, rollingInterval: RollingInterval.Day))
.WriteTo.Logger(l => l.Filter.ByIncludingOnly(e => e.Level == LogEventLevel.Warning).WriteTo.File(@"Logs\Warning-.log", shared: true, encoding: System.Text.Encoding.ASCII, rollingInterval: RollingInterval.Day))
.WriteTo.Logger(l => l.Filter.ByIncludingOnly(e => e.Level == LogEventLevel.Error).WriteTo.File(@"Logs\Error-.log", shared: true, encoding: Encoding.ASCII, rollingInterval: RollingInterval.Day))
.WriteTo.Logger(l => l.Filter.ByIncludingOnly(e => e.Level == LogEventLevel.Fatal).WriteTo.File(@"Logs\Fatal-.log", shared: true, encoding: Encoding.ASCII, rollingInterval: RollingInterval.Day))
.CreateLogger();
builder.Host.UseSerilog(logger);
//***************************

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();


app.UseAntiforgery();

app.MapControllerRoute(
    name: "default",
   pattern: "{controller=Home}/{action=Index}/{id?}");

app.UseAuthentication();
app.UseAuthorization();


app.Run();
