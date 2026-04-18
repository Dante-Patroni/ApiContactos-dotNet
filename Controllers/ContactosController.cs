using ApiContactos.Models;
using ApiContactos.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiContactos.Controllers;

/// <summary>
/// Controlador de contactos.
/// Expone endpoints REST para realizar operaciones CRUD (Crear, Leer, Actualizar) sobre contactos.
/// Requiere autenticación (token JWT) para acceder a todos sus endpoints.
/// La ruta base es: /api/contacto
/// </summary>
[Authorize]
[ApiController]
[Route("api/contacto")]
public class ContactosController(ContactoService service) : ControllerBase
{
    /// <summary>
    /// Obtiene la lista completa de todos los contactos registrados.
    /// Método HTTP: GET /api/contacto
    /// </summary>
    /// <returns>Lista de objetos Contacto con estado HTTP 200 OK.</returns>
    [HttpGet]
    public ActionResult<List<Contacto>> ObtenerTodos()
    {
        return Ok(service.ObtenerTodos());
    }

    /// <summary>
    /// Obtiene un contacto específico por su identificador.
    /// Método HTTP: GET /api/contacto/{id}
    /// </summary>
    /// <param name="id">Identificador único del contacto a obtener.</param>
    /// <returns>
    /// 200 OK con el contacto si existe.
    /// 404 Not Found si el contacto no existe.
    /// </returns>
    [HttpGet("{id:int}")]
    public ActionResult<Contacto> ObtenerPorId(int id)
    {
        var contacto = service.ObtenerPorId(id);

        // Valida que el contacto exista
        if (contacto == null)
        {
            return NotFound();
        }

        return Ok(contacto);
    }

    /// <summary>
    /// Crea un nuevo contacto en el sistema.
    /// Método HTTP: POST /api/contacto/add
    /// </summary>
    /// <param name="contacto">
    /// Objeto Contacto con los datos a crear (Nombre, Apellido, Teléfono, Email).
    /// Se deserializa automáticamente desde el body JSON de la petición.
    /// El ID será asignado automáticamente por el servicio.
    /// </param>
    /// <returns>
    /// 201 Created con el contacto creado y su ID asignado.
    /// El header Location contiene la URL del recurso creado.
    /// </returns>
    [HttpPost("add")]
    public ActionResult<Contacto> Crear(Contacto contacto)
    {
        // Crea el contacto y obtiene la versión con ID asignado
        var creado = service.Crear(contacto);
        
        // Retorna 201 Created con la URL del nuevo recurso en el header Location
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    /// <summary>
    /// Actualiza un contacto existente.
    /// Método HTTP: PUT /api/contacto/edit/{id}
    /// </summary>
    /// <param name="id">Identificador único del contacto a editar.</param>
    /// <param name="contacto">
    /// Objeto Contacto con los nuevos datos (Nombre, Apellido, Teléfono, Email).
    /// Se deserializa automáticamente desde el body JSON de la petición.
    /// </param>
    /// <returns>
    /// 204 No Content si la edición fue exitosa.
    /// 404 Not Found si el contacto no existe.
    /// </returns>
    [HttpPut("edit/{id:int}")]
    public ActionResult Editar(int id, Contacto contacto)
    {
        // Intenta editar el contacto
        var ok = service.Editar(id, contacto);

        // Si el contacto no existe, retorna 404
        if (!ok)
        {
            return NotFound();
        }

        // Si fue exitoso, retorna 204 No Content (sin cuerpo de respuesta)
        return NoContent();
    }

    /// <summary>
    /// Elimina un contacto existente.
    /// Método HTTP: DELETE /api/contacto/delete/{id}
    /// </summary>
    /// <param name="id">Identificador único del contacto a eliminar.</param>
    /// <returns>
    /// 204 No Content si la eliminación fue exitosa.
    /// 404 Not Found si el contacto no existe.
    /// </returns>
    [HttpDelete("delete/{id:int}")]
    public ActionResult Eliminar(int id)
    {
        var ok = service.Eliminar(id);
        if (!ok)
        {
            return NotFound();
        }

        return NoContent();
    }
}
