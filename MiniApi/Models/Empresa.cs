namespace MiniApi.Models;

// Representa una empresa dentro del sistema CRM
public class Empresa
{
    // Identificador único de la empresa (Clave Primaria)
    public int Id { get; set; }
    // Nombre legal o comercial de la empresa
    public string Nombre { get; set; } = "";
    // Sector al que pertenece (Tecnología, Retail, Salud, etc.)
    public string Industria { get; set; } = "";  // Tecnología, Retail, Salud...
    // Dirección física de las oficinas de la empresa
    public string Direccion { get; set; } = "";
}