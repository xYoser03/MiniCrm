using Microsoft.EntityFrameworkCore;
using MiniApi.Data;
using MiniApi.Models;
using MiniApi.Services.Interfaces;

namespace MiniApi.Services.Implementations;

// Implementación de los servicios para Empresas usando Entity Framework
public class EmpresaServices : IEmpresaServices
{
    private readonly CrmDbContext _context;

    public EmpresaServices(CrmDbContext context)
    {
        _context = context;
    }

    // Retorna todas las empresas de la base de datos
    public async Task<List<Empresa>> GetAll()
    {
        return await _context.Empresas.ToListAsync();
    }

    // Busca una empresa por ID, devuelve null si no existe
    public async Task<Empresa?> GetById(int id)
    {
        return await _context.Empresas.FindAsync(id);
    }

    // Agrega una nueva empresa y guarda los cambios
    public async Task<Empresa> Create(Empresa empresa)
    {
        _context.Empresas.Add(empresa);
        await _context.SaveChangesAsync();
        return empresa;
    }

    // Busca la empresa existente, actualiza sus campos y guarda
    public async Task<bool> Update(Empresa empresa)
    {
        var existing = await _context.Empresas.FindAsync(empresa.Id);
        if (existing == null) return false;

        existing.Nombre = empresa.Nombre;
        existing.Industria = empresa.Industria;
        existing.Direccion = empresa.Direccion;

        await _context.SaveChangesAsync();
        return true;
    }

    // Busca la empresa y la remueve de la base de datos
    public async Task<bool> Delete(int id)
    {
        var empresa = await _context.Empresas.FindAsync(id);
        if (empresa == null) return false;

        _context.Empresas.Remove(empresa);
        await _context.SaveChangesAsync();
        return true;
    }
}
