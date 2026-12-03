using Vehiculo3CapasAN.Datos;
using Vehiculo3CapasAN.Negocio;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<VehiculoRepositorio>();
builder.Services.AddScoped<VehiculoServicio>();
builder.Services.AddScoped<TipoMantenimientoRepositorio>();
builder.Services.AddScoped<MantenimientoRepositorio>();
builder.Services.AddScoped<MantenimientoServicio>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    //app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Vehiculo}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
