using ApiContactos.Helpers;
using ApiContactos.Models;

namespace ApiContactos.Services;

/// <summary>
/// Servicio de autenticación que gestiona el proceso de login de usuarios.
/// Valida credenciales contra una lista de usuarios y genera tokens JWT para sesiones autenticadas.
/// </summary>
public class AuthService(List<Usuario> usuarios, TokenProvider tokenProvider, PasswordHasher passwordHasher)
{
    /// <summary>
    /// Autentica un usuario validando sus credenciales (usuario y contraseña).
    /// Si las credenciales son válidas, genera y retorna un token JWT para acceso autorizado.
    /// </summary>
    /// <param name="usuarioNombre">
    /// Nombre del usuario a autenticar. Debe coincidir exactamente con el registrado en el sistema.
    /// </param>
    /// <param name="password">
    /// Contraseña del usuario. Debe coincidir exactamente con la contraseña registrada (validación sensible a mayúsculas).
    /// Nota: En productión, las contraseñas deben estar hasheadas, no almacenadas en texto plano.
    /// </param>
    /// <returns>
    /// Un token JWT (JSON Web Token) como string que identifica la sesión autenticada del usuario.
    /// Este token debe incluirse en el header de autorización para acceder a recursos protegidos.
    /// </returns>
    /// <exception cref="UnauthorizedAccessException">
    /// Se lanza si las credenciales son incorrectas o el usuario no existe.
    /// </exception>
    public string Login(string usuarioNombre, string password)
    {
        // Busca un usuario que coincida exactamente con el nombre y la contraseña proporcionados
        // FirstOrDefault retorna null si no encuentra coincidencia
        var usuario = usuarios.FirstOrDefault(u =>
            u.UsuarioNombre == usuarioNombre && passwordHasher.Verificar(password, u.PasswordHash)
        );

        // Validación: si el usuario no fue encontrado, lanza excepción de acceso no autorizado
        if (usuario is null)
        {
            throw new UnauthorizedAccessException("Credenciales incorrectas");
        }

        // Si las credenciales son válidas, genera y retorna un token JWT para el usuario autenticado
        return tokenProvider.CrearToken(usuario);
    }
}
