using System.Security.Claims;
using System.Text;
using ApiContactos.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt; // 👈 cambiar este using

namespace ApiContactos.Helpers;

/// <summary>
/// Proveedor de tokens JWT (JSON Web Tokens).
/// Genera tokens de autenticación firmados que se utilizan para autorizar peticiones en la API.
/// Los tokens contienen información del usuario (claims) y tienen una fecha de vencimiento.
/// </summary>
public class TokenProvider(IConfiguration configuration)
{
    /// <summary>
    /// Crea un token JWT para un usuario autenticado.
    /// El token contiene claims (afirmaciones) sobre el usuario y está firmado con una clave secreta.
    /// </summary>
    /// <param name="usuario">El objeto Usuario para el que se genera el token.</param>
    /// <returns>Un string que representa el token JWT codificado en base64.</returns>
    public string CrearToken(Usuario usuario)
    {
        // Obtiene la clave secreta de configuración (appsettings.json)
        var secretKey = configuration["Jwt:Secret"]!;
        
        // Convierte la clave secreta a bytes en formato UTF-8 para uso criptográfico
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        
        // Crea credenciales de firma usando HmacSha256 (algoritmo de hash seguro)
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        // Configura los detalles del token a crear
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            // Subject contiene los "claims" - afirmaciones sobre el usuario
            Subject = new ClaimsIdentity(
            [
                new Claim(JwtRegisteredClaimNames.Sub, usuario.UsuarioNombre), 
                new Claim(JwtRegisteredClaimNames.Name, usuario.UsuarioNombre),
                new Claim(ClaimTypes.Role, "Admin")
            ]),
            // Define cuándo expira el token (se obtiene de configuración en minutos)
            Expires = DateTime.UtcNow.AddMinutes(
                configuration.GetValue<int>("Jwt:ExpirationInMinutes")
            ),
            // Añade las credenciales de firma al token
            SigningCredentials = credentials,
            // Define el emisor del token (quién lo generó)
            Issuer = configuration["Jwt:Issuer"],
            // Define la audiencia del token (para quién es válido)
            Audience = configuration["Jwt:Audience"]
        };

        // Crea el manejador de tokens JWT
        var handler = new JwtSecurityTokenHandler(); 
        
        // Genera el token basado en el descriptor
        var token = handler.CreateToken(tokenDescriptor);
        
        // Convierte el token a formato string (base64) para enviar al cliente
        return handler.WriteToken(token);
    }
}