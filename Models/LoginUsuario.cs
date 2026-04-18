namespace ApiContactos.Models;

/// <summary>
/// DTO (Data Transfer Object) que encapsula las credenciales para el proceso de login.
/// Se utiliza para recibir el nombre de usuario y contraseña desde el cliente.
/// </summary>
public class LoginUsuario
{
    /// <summary>
    /// Nombre del usuario que intenta autenticarse.
    /// </summary>
    public string UsuarioNombre { get; set; } = string.Empty;
    
    /// <summary>
    /// Contraseña del usuario en texto plano (enviada desde el cliente).
    /// Esta se valida contra la contraseña almacenada en el servidor.
    /// </summary>
    public string Password { get; set; } = string.Empty;
}
