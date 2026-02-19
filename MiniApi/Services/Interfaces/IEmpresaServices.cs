using MiniApi.Models;

namespace MiniApi.Services.Interfaces;

// Interfaz que define las operaciones de negocio para las Empresas
public interface IEmpresaServices
{
    // Obtiene todas las empresas registradas
    Task<List<Empresa>> GetAll();

    // Obtiene una empresa por su ID
    Task<Empresa?> GetById(int id);

    // Crea una nueva empresa en el sistema
    Task<Empresa> Create(Empresa empresa);

    // Actualiza los datos de una empresa existente
    Task<bool> Update(Empresa empresa);

    // Elimina una empresa del sistema por su ID
    Task<bool> Delete(int id);
}
