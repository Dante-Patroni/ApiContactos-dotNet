using ApiContactos.Models;
using ApiContactos.Services;
using Microsoft.AspNetCore.Mvc;

namespace ApiContactos.Controllers;

/// <summary>
/// Controlador de autenticación.
/// Maneja el endpoint de login para que los usuarios obtengan tokens JWT.
/// Sin atributo [Authorize], permite acceso público (no requiere autenticación).
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController(AuthService authService) : ControllerBase
{
    /// <summary>
    /// Endpoint POST para autenticar un usuario.
    /// Valida las credenciales y retorna un token JWT si son correctas.
    /// </summary>
    /// <param name="login">
    /// Objeto LoginUsuario con UsuarioNombre y Password.
    /// Se deserializa automáticamente desde el body JSON de la petición.
    /// </param>
    /// <returns>
    /// 200 OK con un objeto json {token: "..."} si la autenticación es exitosa.
    /// 401 Unauthorized si las credenciales son incorrectas.
    /// </returns>
    [HttpPost("login")]
    public IActionResult Login(LoginUsuario login)
    {
        try
        {
            // Intenta autenticar el usuario y obtener el token
            return Ok(new { token = authService.Login(login.UsuarioNombre, login.Password) });
        }
        catch (UnauthorizedAccessException)
        {
            // Si el servicio lanza excepción de acceso no autorizado, retorna 401
            return Unauthorized();
        }
    }
}
