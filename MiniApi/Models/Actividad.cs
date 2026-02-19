
namespace MiniApi.Models;

// Registro de una interacción o tarea realizada con un contacto
public class Actividad
{
    // Identificador único de la actividad
    public int Id { get; set; }

    // El contacto con el que se realizó la actividad (Clave Foránea)
    public int ContactoId { get; set; }

    // Tipo de interacción: Llamada, Email, Reunión, etc.
    public string Tipo { get; set; } = "";

    // Detalles o comentarios sobre lo ocurrido en la actividad
    public string Notas { get; set; } = "";

    // Fecha y hora en la que se realizó la actividad
    public DateTime Fecha { get; set; }
}