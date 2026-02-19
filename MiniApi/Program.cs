using Microsoft.EntityFrameworkCore;
using MiniApi.Data;
using MiniApi.Services.Implementations;
using MiniApi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuración de servicios (Inyección de Dependencias)
builder.Services.AddControllers();

// Configuración de la Base de Datos SQL Server
builder.Services.AddDbContext<CrmDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registro de los servicios de negocio para que puedan ser usados en los controladores
builder.Services.AddScoped<IEmpresaServices, EmpresaServices>();
builder.Services.AddScoped<IContactoServices, ContactoServices>();
builder.Services.AddScoped<IActividadServices, ActividadServices>();

// Configuración de CORS: Permite que el frontend (Blazor) se comunique con esta API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

builder.Services.AddOpenApi();

var app = builder.Build();

// 2. Configuración del Pipeline de solicitudes HTTP
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Habilitar la política de CORS definida arriba
app.UseCors("AllowAll");

app.UseAuthorization();

// Mapear los controladores para que los endpoints sean accesibles
app.MapControllers();

// Iniciar la aplicación
app.Run();

