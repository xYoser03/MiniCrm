using Microsoft.EntityFrameworkCore;
using MiniApi.Data;
using MiniApi.Models;
using MiniApi.Services.Interfaces;

namespace MiniApi.Services.Implementations;

// Implementación de la gestión de Contactos
public class ContactoServices : IContactoServices
{
    private readonly CrmDbContext _context;

    public ContactoServices(CrmDbContext context)
    {
        _context = context;
    }

    // Obtiene todos los contactos registrados
    public async Task<List<Contacto>> GetAll()
    {
        return await _context.Contactos.ToListAsync();
    }

    // Busca un contacto por su Id
    public async Task<Contacto?> GetById(int id)
    {
        return await _context.Contactos.FindAsync(id);
    }

    // Busca todos los contactos vinculados a una empresa específica
    public async Task<List<Contacto>> GetByEmpresaId(int empresaId)
    {
        return await _context.Contactos
            .Where(c => c.EmpresaId == empresaId)
            .ToListAsync();
    }

    // Inserta un nuevo contacto en la BD
    public async Task<Contacto> Create(Contacto contacto)
    {
        _context.Contactos.Add(contacto);
        await _context.SaveChangesAsync();
        return contacto;
    }

    // Actualiza los datos de un contacto si este existe
    public async Task<bool> Update(Contacto contacto)
    {
        var existing = await _context.Contactos.FindAsync(contacto.Id);
        if (existing == null) return false;

        existing.Nombre = contacto.Nombre;
        existing.Email = contacto.Email;
        existing.Telefono = contacto.Telefono;
        existing.Cargo = contacto.Cargo;
        existing.EmpresaId = contacto.EmpresaId;
        existing.Activo = contacto.Activo;

        await _context.SaveChangesAsync();
        return true;
    }

    // Elimina permanentemente a un contacto por su Id
    public async Task<bool> Delete(int id)
    {
        var contacto = await _context.Contactos.FindAsync(id);
        if (contacto == null) return false;

        _context.Contactos.Remove(contacto);
        await _context.SaveChangesAsync();
        return true;
    }
}
