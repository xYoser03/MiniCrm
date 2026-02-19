namespace MiniApi.Models;

// Representa a una persona de contacto asociada a una empresa
public class Contacto
{
    // Identificador único del contacto
    public int Id { get; set; }
    // Nombre completo de la persona
    public string Nombre { get; set; } = "";
    // Correo electrónico de contacto
    public string Email { get; set; } = "";
    // Número de teléfono
    public string Telefono { get; set; } = "";
    // Puesto o rol dentro de su empresa (ej: Gerente, Desarrollador)
    public string Cargo { get; set; } = "";
    // Relación con la Empresa (Clave Foránea)
    public int EmpresaId { get; set; }  // FK
    // Estado del contacto (si sigue activo para seguimiento)
    public bool Activo { get; set; } = true;
}