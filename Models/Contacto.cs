namespace ApiContactos.Models;

/// <summary>
/// Modelo que representa a un contacto en la agenda.
/// Contiene la información personal básica de una persona.
/// </summary>
public class Contacto
{
    /// <summary>
    /// Identificador único del contacto. Se asigna automáticamente al crear el contacto.
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Nombre de pila del contacto.
    /// </summary>
    public string Nombre { get; set; } = string.Empty;
    
    /// <summary>
    /// Apellido del contacto.
    /// </summary>
    public string Apellido { get; set; } = string.Empty;
    
    /// <summary>
    /// Número de teléfono del contacto.
    /// Formato: puede ser cualquier string válido de número telefónico.
    /// </summary>
    public string Telefono { get; set; } = string.Empty;
    
    /// <summary>
    /// Correo electrónico del contacto.
    /// Idealmente debería validarse el formato de email válido.
    /// </summary>
    public string Email { get; set; } = string.Empty;
}
