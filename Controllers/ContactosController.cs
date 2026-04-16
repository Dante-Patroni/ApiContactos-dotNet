using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

[Authorize]
[ApiController]
[Route("api/contacto")]
public class ContactosController : ControllerBase
{
    private readonly ContactoService _service;

    public ContactosController(ContactoService service)
    {
        _service = service;
    }

    [HttpGet("{id}")]
    public ActionResult<Contacto> ObtenerPorId(int id)
    {
        var contacto = _service.ObtenerPorId(id);

        if (contacto == null)
            return NotFound();

        return Ok(contacto);
    }

    [HttpPost("add")]
    public ActionResult<Contacto> Crear(Contacto contacto)
    {
        var creado = _service.Crear(contacto);

        return CreatedAtAction(nameof(ObtenerPorId), new { id = creado.Id }, creado);
    }

    [HttpPut("edit/{id}")]
    public ActionResult Editar(int id, Contacto contacto)
    {
        var ok = _service.Editar(id, contacto);

        if (!ok)
            return NotFound();

        return NoContent();
    }
}