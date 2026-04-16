using System.Collections.Generic;
using System.Linq;

public class ContactoService
{
    private readonly List<Contacto> _contactos = new();
    private int _id = 1;

    public List<Contacto> ObtenerTodos()
    {
        return _contactos;
    }

    public Contacto? ObtenerPorId(int id)
    {
        return _contactos.FirstOrDefault(c => c.Id == id);
    }

    public Contacto Crear(Contacto contacto)
    {
        contacto.Id = _id++;
        _contactos.Add(contacto);
        return contacto;
    }

    public bool Editar(int id, Contacto contacto)
    {
        var existe = ObtenerPorId(id);
        if (existe == null) return false;

        existe.Nombre = contacto.Nombre;
        existe.Apellido = contacto.Apellido;
        existe.Telefono = contacto.Telefono;
        existe.Email = contacto.Email;

        return true;
    }
}