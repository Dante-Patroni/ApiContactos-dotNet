# ApiContactos

Una API web desarrollada en **C# con .NET** diseñada para gestionar contactos. Cuenta con autenticación basada en **JSON Web Tokens (JWT)** y documentación completamente integrada mediante **Swagger** (OpenAPI).

## Características Principales

*   **Autenticación JWT:** Endpoints asegurados mediante tokens portadores (`Bearer`).
*   **Swagger:** Documentación y pruebas directas desde el navegador.
*   **CRUD completo de contactos:** Crear, leer, editar y eliminar contactos.
*   **Password hashing seguro:** El login usa contraseñas almacenadas como hash con PBKDF2 + SHA512.

## Requisitos

*   [SDK de .NET](https://dotnet.microsoft.com/download) compatible con .NET 10.
*   Editor de código (Visual Studio, VS Code, Rider, etc.).

## Cómo iniciar

1.  Abre una terminal y sitúate en la carpeta del proyecto:
    ```bash
    cd "ApiContactos"
    ```
2.  Compila el proyecto:
    ```bash
    dotnet build
    ```
3.  Ejecuta la API:
    ```bash
    dotnet run
    ```
4.  Abre Swagger en el navegador:
    ```text
    https://localhost:<puerto>/swagger
    ```

## Autenticación JWT

1.  Llama a `POST /api/auth/login` con el body:
    ```json
    {
      "usuarioNombre": "admin",
      "password": "1234"
    }
    ```
2.  Copia el token JWT devuelto en la respuesta.
3.  En Swagger, haz clic en **Authorize** y pega solo el token.

### Ejemplo de JWT generado

```text
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9....
```

## Endpoints del CRUD de Contactos

Todos los endpoints del controlador de contactos están bajo la ruta base:

```text
/api/contacto
```

*   `GET /api/contacto`
    * Lista todos los contactos.
*   `GET /api/contacto/{id}`
    * Obtiene un contacto por su ID.
*   `POST /api/contacto/add`
    * Crea un nuevo contacto.
    * Ejemplo de body:
      ```json
      {
        "nombre": "Ana",
        "apellido": "Gomez",
        "telefono": "3511111111",
        "email": "ana@email.com"
      }
      ```
*   `PUT /api/contacto/edit/{id}`
    * Actualiza un contacto existente.
    * Usa el ID de la URL y envía el objeto completo en el body.
*   `DELETE /api/contacto/delete/{id}`
    * Elimina un contacto por su ID.

## Notas importantes

*   El endpoint de login es el único que no requiere token.
*   Para usar los endpoints de contactos, primero hay que obtener el JWT y autorizar en Swagger.
*   El `id` en el cuerpo de `PUT /api/contacto/edit/{id}` no es necesario, ya que la ruta define el recurso.

## Datos iniciales

El proyecto arranca con estos datos en memoria:

*   `admin` / `1234` (usuario para login)
*   Contactos de ejemplo:
    * ID 1: Ana Gómez
    * ID 2: Luis Pérez

## Cómo entregar

*   Eliminar las carpetas `bin` y `obj` antes de crear el ZIP.
*   Incluir una captura de pantalla de Swagger funcionando.
*   Incluir un ejemplo de JWT generado.
*   Opcional: subir el proyecto a un repositorio como GitHub o GitLab.
