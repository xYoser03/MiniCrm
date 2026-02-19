using MiniApi.Models;

namespace MiniApi.Services.Interfaces;

// Interfaz para la gestión de actividades y seguimiento de clientes
public interface IActividadServices
{
    // Lista todas las actividades registradas en el CRM
    Task<List<Actividad>> GetAll();

    // Obtiene el detalle de una actividad puntual
    Task<Actividad?> GetById(int id);

    // Recupera el historial de actividades de un contacto específico
    Task<List<Actividad>> GetByContactoId(int contactoId);

    // Registra una nueva interacción (Llamada, Email, etc.)
    Task<Actividad> Create(Actividad actividad);

    // Actualiza una actividad ya registrada
    Task<bool> Update(Actividad actividad);

    // Elimina un registro de actividad
    Task<bool> Delete(int id);
}
