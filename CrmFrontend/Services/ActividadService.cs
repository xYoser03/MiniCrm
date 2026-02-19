using System.Net.Http.Json;
using CrmFrontend.Models;

namespace CrmFrontend.Services;

// Servicio para la gestión de actividades y seguimiento
public class ActividadService
{
    private readonly HttpClient _http;

    public ActividadService(HttpClient http)
    {
        _http = http;
    }

    // Lista todas las actividades desde la API
    public async Task<List<Actividad>> GetActividadesAsync()
    {
        return await _http.GetFromJsonAsync<List<Actividad>>("api/Actividad") ?? new();
    }

    // Obtiene una actividad específica
    public async Task<Actividad?> GetActividadByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<Actividad>($"api/Actividad/{id}");
    }

    // Registra una nueva actividad en el servidor
    public async Task CreateActividadAsync(Actividad actividad)
    {
        await _http.PostAsJsonAsync("api/Actividad", actividad);
    }

    // Actualiza una actividad registrada
    public async Task UpdateActividadAsync(int id, Actividad actividad)
    {
        await _http.PutAsJsonAsync($"api/Actividad/{id}", actividad);
    }

    // Elimina una actividad del historial
    public async Task DeleteActividadAsync(int id)
    {
        await _http.DeleteAsync($"api/Actividad/{id}");
    }
}
