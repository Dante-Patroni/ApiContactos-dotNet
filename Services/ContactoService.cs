using ApiContactos.Models;

namespace ApiContactos.Services;

/// <summary>
/// Servicio que gestiona las operaciones CRUD (Crear, Leer, Actualizar, Eliminar) para contactos.
/// Implementa patrón de inyección de dependencias a través del constructor principal.
/// Nota: Utiliza una colección en memoria en lugar de una base de datos persistente.
/// </summary>
public class ContactoService(List<Contacto> contactos)
{
    /// <summary>
    /// Lista privada que almacena todos los contactos en memoria durante la sesión.
    /// </summary>
    private readonly List<Contacto> _contactos = contactos;
    
    /// <summary>
    /// Contador privado para asignar IDs únicos a nuevos contactos de forma automática.
    /// Se inicializa basándose en el máximo ID existente para evitar duplicados.
    /// </summary>
    private int _id = contactos.Count == 0 ? 1 : contactos.Max(c => c.Id) + 1;

    /// <summary>
    /// Obtiene la lista completa de todos los contactos registrados.
    /// </summary>
    /// <returns>Una colección de tipo List con todos los contactos almacenados en memoria.</returns>
    public List<Contacto> ObtenerTodos()
    {
        return _contactos;
    }

    /// <summary>
    /// Busca un contacto específico por su identificador único.
    /// </summary>
    /// <param name="id">El identificador único del contacto que se desea obtener.</param>
    /// <returns>
    /// El contacto encontrado o null (nulo) si no existe un contacto con ese ID.
    /// El tipo de retorno Contacto? indica que puede ser null (tipo nullable).
    /// </returns>
    public Contacto? ObtenerPorId(int id)
    {
        // FirstOrDefault busca el primer elemento que cumpla la condición, o null si no lo encuentra
        return _contactos.FirstOrDefault(c => c.Id == id);
    }

    /// <summary>
    /// Crea un nuevo contacto y lo añade a la lista de contactos.
    /// Asigna automáticamente un ID único al contacto creado.
    /// </summary>
    /// <param name="contacto">
    /// El objeto contacto con los datos a registrar (Nombre, Apellido, Teléfono, Email).
    /// Su propiedad Id será asignada por este método.
    /// </param>
    /// <returns>El contacto creado con su ID ya asignado.</returns>
    public Contacto Crear(Contacto contacto)
    {
        // Asigna el siguiente ID disponible al nuevo contacto usando post-incremento
        contacto.Id = _id++;
        
        // Añade el contacto a la colección en memoria
        _contactos.Add(contacto);
        
        return contacto;
    }

    /// <summary>
    /// Actualiza los datos de un contacto existente identificado por su ID.
    /// Modifica los campos: Nombre, Apellido, Teléfono y Email.
    /// </summary>
    /// <param name="id">El identificador único del contacto a editar.</param>
    /// <param name="contacto">
    /// Objeto contacto con los nuevos valores para Nombre, Apellido, Teléfono y Email.
    /// Su ID será ignorado, el contacto se identifica por el parámetro 'id'.
    /// </param>
    /// <returns>
    /// true si la edición fue exitosa (el contacto existía y fue actualizado).
    /// false si el contacto no fue encontrado o no se pudo actualizar.
    /// </returns>
    public bool Editar(int id, Contacto contacto)
    {
        // Busca el contacto existente por ID
        var existe = ObtenerPorId(id);
        
        // Validación: si el contacto no existe, retorna false
        if (existe == null)
        {
            return false;
        }

        // Actualiza cada propiedad del contacto encontrado con los nuevos valores
        existe.Nombre = contacto.Nombre;
        existe.Apellido = contacto.Apellido;
        existe.Telefono = contacto.Telefono;
        existe.Email = contacto.Email;

        // Retorna true indicando que la operación fue exitosa
        return true;
    }

    /// <summary>
    /// Elimina un contacto existente identificado por su ID.
    /// </summary>
    /// <param name="id">El identificador único del contacto a eliminar.</param>
    /// <returns>true si el contacto fue eliminado; false si no se encontró.</returns>
    public bool Eliminar(int id)
    {
        var contacto = ObtenerPorId(id);
        if (contacto == null)
        {
            return false;
        }

        _contactos.Remove(contacto);
        return true;
    }
}
