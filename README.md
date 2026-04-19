# ApiContactos

Una API web desarrollada en **C# con .NET** diseñada para gestionar contactos. Cuenta con autenticación basada en **JSON Web Tokens (JWT)** y documentación completamente integrada mediante **Swagger** (OpenAPI).

## Características Principales

*   **Autenticación JWT:** Endpoints asegurados mediante tokens portadores (`Bearer`).
*   **Swagger:** Documentación y pruebas directas desde el navegador.
*   **CRUD completo de contactos:** Crear, leer, editar y eliminar contactos.
*   **Minimal API:** Endpoint adicional usando la sintaxis de Minimal APIs de .NET.
*   **Password hashing seguro:** El login usa contraseñas almacenadas como hash con PBKDF2 + SHA512.
*   **Almacenamiento en memoria:** Los datos se almacenan en listas en memoria (sin base de datos). Al reiniciar la aplicación, los datos vuelven al estado inicial.

## Requisitos

*   [SDK de .NET](https://dotnet.microsoft.com/download) compatible con .NET 10.
*   Editor de código (Visual Studio, VS Code, Rider, etc.).

## Estructura del proyecto

```
ApiContactos/
├── Controllers/
│   ├── AuthController.cs        # Endpoint de login (POST /api/auth/login)
│   └── ContactosController.cs   # CRUD de contactos (/api/contacto)
├── DataBase/
│   └── UsuarioDbExtensions.cs   # Datos iniciales en memoria (usuarios y contactos)
├── Helpers/
│   ├── PasswordHasher.cs        # Hash y verificación de contraseñas (PBKDF2 + SHA512)
│   └── TokenProvider.cs         # Generación de tokens JWT
├── Models/
│   ├── Contacto.cs              # Modelo de contacto
│   ├── LoginUsuario.cs          # DTO para el login
│   └── Usuario.cs               # Modelo de usuario
├── Services/
│   ├── AuthService.cs           # Lógica de autenticación
│   └── ContactoService.cs       # Lógica CRUD de contactos
├── appsettings.json             # Configuración general (JWT, etc.)
└── Program.cs                   # Punto de entrada y configuración de middleware
```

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

## Endpoints

### Minimal API (sin autenticación)

*   `GET /minimal/contactos`
    * Lista todos los contactos sin necesidad de token JWT.

### CRUD de Contactos (requieren token JWT)

Todos los endpoints del controlador están bajo la ruta base `/api/contacto`:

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

### Autenticación

*   `POST /api/auth/login`
    * Endpoint público para obtener el token JWT.

## Notas importantes

*   El endpoint de login y el minimal API son los únicos que no requieren token.
*   Para usar los endpoints de contactos, primero hay que obtener el JWT y autorizar en Swagger.
*   El `id` en el cuerpo de `PUT /api/contacto/edit/{id}` no es necesario, ya que la ruta define el recurso.
*   Los datos **no persisten** entre reinicios: la aplicación usa almacenamiento en memoria.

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
