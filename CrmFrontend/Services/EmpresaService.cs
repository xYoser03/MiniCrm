using System.Net.Http.Json;
using CrmFrontend.Models;

namespace CrmFrontend.Services;

// Servicio que maneja la comunicación con el endpoint de Empresas de la API
public class EmpresaService
{
    private readonly HttpClient _http;

    public EmpresaService(HttpClient http)
    {
        _http = http;
    }

    // Obtiene todas las empresas desde la API
    public async Task<List<Empresa>> GetEmpresasAsync()
    {
        return await _http.GetFromJsonAsync<List<Empresa>>("api/Empresa") ?? new();
    }

    // Obtiene una sola empresa por su ID
    public async Task<Empresa?> GetEmpresaByIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<Empresa>($"api/Empresa/{id}");
    }

    // Envía una nueva empresa a la API para ser guardada
    public async Task CreateEmpresaAsync(Empresa empresa)
    {
        await _http.PostAsJsonAsync("api/Empresa", empresa);
    }

    // Actualiza una empresa existente a través de la API
    public async Task UpdateEmpresaAsync(int id, Empresa empresa)
    {
        await _http.PutAsJsonAsync($"api/Empresa/{id}", empresa);
    }

    // Solicita a la API eliminar una empresa
    public async Task DeleteEmpresaAsync(int id)
    {
        await _http.DeleteAsync($"api/Empresa/{id}");
    }
}
