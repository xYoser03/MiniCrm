namespace CrmFrontend.Models;

// Modelo de datos para las Empresas en el cliente
public class Empresa
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Industria { get; set; } = "";
    public string Direccion { get; set; } = "";
}
