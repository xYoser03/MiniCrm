using Microsoft.EntityFrameworkCore;
using MiniApi.Models;


namespace MiniApi.Data;
// Contexto de Base de Datos que configura la conexión con SQL Server usando Entity Framework Core
public class CrmDbContext : DbContext
{
    public CrmDbContext(DbContextOptions<CrmDbContext> options) : base(options)
    {
    }

    // Tabla de Contactos
    public DbSet<Contacto> Contactos { get; set; }

    // Tabla de Empresas
    public DbSet<Empresa> Empresas { get; set; }

    // Tabla de Actividades
    public DbSet<Actividad> Actividades { get; set; }
}