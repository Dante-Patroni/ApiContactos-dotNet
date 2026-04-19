using System.Text;
using ApiContactos.DataBase;
using ApiContactos.Helpers;
using ApiContactos.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

// CONFIGURACIÓN DEL CONSTRUCTOR DE LA APLICACIÓN
// Crea un builder que configura los servicios y middleware de ASP.NET Core
var builder = WebApplication.CreateBuilder(args);

// ===== REGISTRO DE SERVICIOS (Inyección de Dependencias) =====

// Añade las listas en memoria con datos iniciales (usuarios y contactos)
builder.Services.AddUsuarioDb();

// Registra ContactoService como Singleton
// Singleton: una única instancia compartida durante toda la vida de la aplicación
builder.Services.AddSingleton<ContactoService>();

// Registra AuthService como Scoped
// Scoped: nueva instancia por petición HTTP
builder.Services.AddScoped<PasswordHasher>();
builder.Services.AddScoped<AuthService>();

// Registra TokenProvider como Scoped para generar tokens JWT
builder.Services.AddScoped<TokenProvider>();

// Añade soporte para controladores API
builder.Services.AddControllers();

// Añade generador de documentación Swagger
builder.Services.AddEndpointsApiExplorer();

// ===== CONFIGURACIÓN DE SWAGGER/OPENAPI =====
builder.Services.AddSwaggerGen(c =>
{
    // Define el esquema de seguridad Bearer para tokens JWT
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.SecuritySchemeType.Http,
        Scheme = JwtBearerDefaults.AuthenticationScheme,
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.ParameterLocation.Header,
        Description = "Ingrese el token JWT"
    });

    // Añade el requerimiento de seguridad Bearer a los endpoints protegidos
    c.AddSecurityRequirement(document => new Microsoft.OpenApi.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer", document),
            []
        }
    });
});

// ===== CONFIGURACIÓN DE AUTENTICACIÓN JWT =====
// Configura la autenticación mediante tokens JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // No requiere HTTPS en desarrollo
        options.RequireHttpsMetadata = false;
        
        // Guarda el token en la petición autenticada
        options.SaveToken = true;
        
        // Configura los parámetros de validación del token JWT
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // Valida que el emisor del token sea el correcto
            ValidateIssuer = true,
            // Valida que la audiencia del token sea la correcta
            ValidateAudience = true,
            // Valida que la firma digital del token sea válida
            ValidateIssuerSigningKey = true,
            // Valida que el token no haya expirado
            ValidateLifetime = true,
            // Emisor válido (obtenido de appsettings.json)
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            // Audiencia válida (obtenida de appsettings.json)
            ValidAudience = builder.Configuration["Jwt:Audience"],
            // Clave secreta para validar la firma del token
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!)
            ),
            // Sin tolerancia de tiempo para la expiración
            ClockSkew = TimeSpan.Zero
        };
    });

// Añade servicios de autorización
builder.Services.AddAuthorization();

// ===== CONSTRUCCIÓN Y CONFIGURACIÓN DEL MIDDLEWARE =====
var app = builder.Build();

// Habilita Swagger en desarrollo
app.UseSwagger();
app.UseSwaggerUI();

// Orden importante del middleware:
// 1. Autenticación: identifica al usuario
// 2. Autorización: verifica permisos
// 3. Mapeo de controladores: ejecuta los endpoints
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

//Minimal API para obtener todos los contactos sin autenticación (solo para pruebas)
app.MapGet("/minimal/contactos", (ContactoService service) =>
    Results.Ok(service.ObtenerTodos()));
    
// Inicia la aplicación
app.Run();
