using Microsoft.EntityFrameworkCore;
using MiniApi.Data;
using MiniApi.Models;
using MiniApi.Services.Interfaces;

namespace MiniApi.Services.Implementations;

// Implementación del registro de Actividades (seguimiento)
public class ActividadServices : IActividadServices
{
    private readonly CrmDbContext _context;

    public ActividadServices(CrmDbContext context)
    {
        _context = context;
    }

    // Devuelve todas las actividades registradas
    public async Task<List<Actividad>> GetAll()
    {
        return await _context.Actividades.ToListAsync();
    }

    // Busca una actividad particular por Id
    public async Task<Actividad?> GetById(int id)
    {
        return await _context.Actividades.FindAsync(id);
    }

    // Busca todas las interacciones realizadas con un contacto específico
    public async Task<List<Actividad>> GetByContactoId(int contactoId)
    {
        return await _context.Actividades
            .Where(a => a.ContactoId == contactoId)
            .ToListAsync();
    }

    // Guarda una nueva actividad en el historial
    public async Task<Actividad> Create(Actividad actividad)
    {
        _context.Actividades.Add(actividad);
        await _context.SaveChangesAsync();
        return actividad;
    }

    // Actualiza datos de una actividad (notas, tipo, etc.)
    public async Task<bool> Update(Actividad actividad)
    {
        var existing = await _context.Actividades.FindAsync(actividad.Id);
        if (existing == null) return false;

        existing.Tipo = actividad.Tipo;
        existing.Notas = actividad.Notas;
        existing.Fecha = actividad.Fecha;
        existing.ContactoId = actividad.ContactoId;

        await _context.SaveChangesAsync();
        return true;
    }

    // Elimina una actividad del registro
    public async Task<bool> Delete(int id)
    {
        var actividad = await _context.Actividades.FindAsync(id);
        if (actividad == null) return false;

        _context.Actividades.Remove(actividad);
        await _context.SaveChangesAsync();
        return true;
    }
}


