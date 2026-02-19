using System.Net.Http.Json;
using CrmFrontend.Models;

namespace CrmFrontend.Services;

// Servicio para interactuar con los endpoints de Contactos
public class ContactoService
{
    private readonly HttpClient _http;

    public ContactoService(HttpClient http)
    {
        _http = http;
    }

    // Solicita la lista de contactos a la API
    public async Task<List<Contacto>> GetContactosAsync()
    {
        return await _http.GetFromJsonAsync<List<Contacto>>("api/Contacto") ?? new();
    }

    // Busca un contacto por ID
    public async Task<Contacto?> GetContactoByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<Contacto>($"api/Contacto/{id}");
    }

    // Envía los datos para crear un nuevo contacto
    public async Task CreateContactoAsync(Contacto contacto)
    {
        await _http.PostAsJsonAsync("api/Contacto", contacto);
    }

    // Actualiza los datos de un contacto existente
    public async Task UpdateContactoAsync(int id, Contacto contacto)
    {
        await _http.PutAsJsonAsync($"api/Contacto/{id}", contacto);
    }

    // Borra un contacto del sistema
    public async Task DeleteContactoAsync(int id)
    {
        await _http.DeleteAsync($"api/Contacto/{id}");
    }
}
