namespace ApiContactos.Models;

/// <summary>
/// Modelo que representa a un usuario del sistema.
/// Almacena las credenciales básicas necesarias para autenticación.
/// Nota: En producción, la contraseña debe estar hasheada, no en texto plano.
/// </summary>
public class Usuario
{
    /// <summary>
    /// Nombre único del usuario. Se utiliza para identificar y autenticar al usuario.
    /// </summary>
    public string UsuarioNombre { get; set; } = string.Empty;
    
    /// <summary>
    /// Contraseña del usuario en formato hash.
    /// Advertencia: En un entorno de producción, debe almacenarse hasheada con algoritmos seguros como bcrypt o PBKDF2.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;
}
