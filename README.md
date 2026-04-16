# ApiContactos

Una API web desarrollada en **C# con .NET** diseñada para gestionar contactos. Cuenta con autenticación basada en **JSON Web Tokens (JWT)** y documentación completamente integrada mediante **Swagger** (OpenAPI).

## Características Principales

*   **Autenticación JWT:** Endpoints asegurados mediante tokens portadores (Bearer Tokens).
*   **Minimal APIs y Controladores:** Se combinan los nuevos Minimal APIs junto con el enrutamiento clásico de Controladores.
*   **Swagger (OpenAPI):** Una interfaz gráfica amigable para documentar y probar directamente la API, configurada correctamente para soportar tokens de seguridad.
*   **Arquitectura:** Construida bajo las últimas especificaciones de C# 10+.

## Requisitos

*   [SDK de .NET](https://dotnet.microsoft.com/download) (Compatible con el framework establecido en el `.csproj`).
*   Tu IDE o editor favorito (Visual Studio, Rider, VS Code).

## Cómo Iniciar

1.  Abre una terminal y colócate en la raíz del proyecto (`ApiContactos`).
2.  Restaura los paquetes NuGet y compila la solución usando:
    ```bash
    dotnet build
    ```
3.  Inicia el servidor local de desarrollo con:
    ```bash
    dotnet run
    ```
4.  Abre tu navegador y dirígete a `https://localhost:<puerto>/swagger` (revisa la consola para ver qué puerto asignó .NET) para interactuar con la consola de Swagger.

## Autenticación

Para probar los endpoints protegidos dentro de la consola de Swagger, deberás generar un token válido.

1.  Dirígete al endpoint de **Login**: `POST /api/auth/login`
2.  Ingresa las siguientes credenciales para desarrollo:
    *   **UsuarioNombre:** `admin`
    *   **Password:** `1234`
3.  Copia el token JWT proporcionado en la respuesta.
4.  Dirígete a la parte superior de la página de Swagger, da clic en **"Authorize"** e ingresa la palabra `Bearer ` seguida de un espacio y luego pega tu token (ej. `Bearer eyJhbG...`).

## Endpoints Notables de Ejemplo

*   `POST /api/auth/login`: Usado para obtener el token de autenticación.
*   `GET /minimal/contactos`: Una ruta Minimal API rápida para listar todos los contactos en el sistema.
