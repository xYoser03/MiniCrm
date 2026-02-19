using MiniApi.Models;

namespace MiniApi.Services.Interfaces;

// Interfaz para gestionar la lógica de negocio de los Contactos
public interface IContactoServices
{
    // Obtiene la lista completa de contactos
    Task<List<Contacto>> GetAll();

    // Busca un contacto específico por su identificador
    Task<Contacto?> GetById(int id);

    // Filtra contactos que pertenecen a una empresa específica
    Task<List<Contacto>> GetByEmpresaId(int empresaId);

    // Registra un nuevo contacto
    Task<Contacto> Create(Contacto contacto);

    // Modifica la información de un contacto existente
    Task<bool> Update(Contacto contacto);

    // Borra un contacto del sistema
    Task<bool> Delete(int id);
}
