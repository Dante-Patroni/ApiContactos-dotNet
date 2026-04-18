using ApiContactos.Helpers;
using ApiContactos.Models;

namespace ApiContactos.DataBase;

/// <summary>
/// Clase de extensión para IServiceCollection.
/// Configura las listas en memoria con datos iniciales de usuarios y contactos.
/// Patrón: Extension Method para facilitar la inyección de dependencias en Program.cs.
/// </summary>
public static class UsuarioDbExtensions
{
    /// <summary>
    /// Extiende IServiceCollection para añadir las listas de usuarios y contactos como singletons.
    /// Estas listas actúan como "base de datos en memoria" durante la ejecución de la aplicación.
    /// Método de extensión que simplifica la configuración en el contenedor de dependencias.
    /// </summary>
    /// <param name="services">El contenedor de servicios donde se registran las dependencias.</param>
    /// <returns>El mismo IServiceCollection para encadenamiento de configuraciones (fluent pattern).</returns>
    public static IServiceCollection AddUsuarioDb(this IServiceCollection services)
    {
        // Registra una lista singleton de usuarios con un usuario administrador por defecto
        // Singleton: misma instancia compartida durante toda la aplicación
        var hasher = new PasswordHasher();

        services.AddSingleton(new List<Usuario>
        {
            new() { UsuarioNombre = "admin", PasswordHash = hasher.Hash("1234") }
        });

        // Registra una lista singleton de contactos con datos de ejemplo iniciales
        services.AddSingleton(new List<Contacto>
        {
            new()
            {
                Id = 1,
                Nombre = "Ana",
                Apellido = "Gomez",
                Telefono = "3511111111",
                Email = "ana@email.com"
            },
            new()
            {
                Id = 2,
                Nombre = "Luis",
                Apellido = "Perez",
                Telefono = "3512222222",
                Email = "luis@email.com"
            }
        });

        // Retorna el services para poder encadenar más configuraciones
        return services;
    }
}
