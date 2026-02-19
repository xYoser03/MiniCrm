namespace CrmFrontend.Models;

// Modelo de datos para los Contactos en el cliente
public class Contacto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string Email { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Cargo { get; set; } = "";
    public int EmpresaId { get; set; }
    public bool Activo { get; set; } = true;
}
