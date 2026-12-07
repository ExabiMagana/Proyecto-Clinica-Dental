using System.Text;
using System.Threading.RateLimiting;
using ClinicaDentalAPI.Data;
using ClinicaDentalAPI.Middleware;
using ClinicaDentalAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ═══════════════════════════════════════════════
// 1. SERVICIOS BASE
// ═══════════════════════════════════════════════
builder.Services.AddControllers();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errores = context.ModelState
            .Where(kvp => kvp.Value?.Errors.Count > 0)
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value!.Errors
                    .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage)
                        ? "Valor inválido."
                        : e.ErrorMessage)
                    .ToArray()
            );

        var respuesta = new
        {
            status = 400,
            mensaje = "Hay errores de validación en la petición.",
            traceId = context.HttpContext.TraceIdentifier,
            errores
        };

        return new BadRequestObjectResult(respuesta);
    };
});

builder.Services.AddEndpointsApiExplorer();

// ═══════════════════════════════════════════════
// 2. SWAGGER
// ═══════════════════════════════════════════════
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ClinicaDentalAPI",
        Version = "v1",
        Description = "API REST para gestión de clínica dental"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Pega aquí el token JWT (sin la palabra 'Bearer')."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ═══════════════════════════════════════════════
// 3. BASE DE DATOS
// ═══════════════════════════════════════════════
builder.Services.AddDbContext<ClinicaDentalDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ═══════════════════════════════════════════════
// 4. SERVICIOS DE NEGOCIO
// ═══════════════════════════════════════════════
builder.Services.AddScoped<PasswordService>();
builder.Services.AddScoped<TokenService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<PacienteService>();
builder.Services.AddScoped<HistoriaMedicaService>();
builder.Services.AddScoped<CitaService>();
builder.Services.AddScoped<ConsultaService>();
builder.Services.AddScoped<OdontogramaService>();
builder.Services.AddScoped<TratamientoService>();
builder.Services.AddScoped<ArchivoService>();
builder.Services.AddScoped<ReporteService>();
builder.Services.AddScoped<UsuarioService>();

// ═══════════════════════════════════════════════
// 5. AUTENTICACIÓN JWT
// ═══════════════════════════════════════════════
var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException("Configura Jwt:Key con una clave de al menos 32 bytes.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// ═══════════════════════════════════════════════
// 6. CORS
// ═══════════════════════════════════════════════
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirFrontend", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod()
              .WithExposedHeaders("Content-Disposition");
    });
});

// ═══════════════════════════════════════════════
// 7. RATE LIMITING
// ═══════════════════════════════════════════════
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));

    options.AddPolicy("general", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 100,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

// ═══════════════════════════════════════════════
// 8. CONSTRUIR APP
// ═══════════════════════════════════════════════
var app = builder.Build();

if (app.Configuration.GetValue<bool>("Demo:Sembrar"))
{
    if (!app.Environment.IsDevelopment())
        throw new InvalidOperationException("Los datos de demostración solo se cargan en Development.");

    if (app.Configuration.GetValue<bool>("Demo:PrepararBase"))
    {
        using var alcance = app.Services.CreateScope();
        var db = alcance.ServiceProvider.GetRequiredService<ClinicaDentalDbContext>();
        await db.Database.MigrateAsync();
        await DbSeeder.SembrarUsuariosInicialesAsync(app.Services);
    }
    await DemoSeeder.CargarAsync(app.Services, app.Configuration, app.Environment.ContentRootPath);
    return;
}

// ═══════════════════════════════════════════════
// 9. PIPELINE HTTP
// ═══════════════════════════════════════════════
app.UseErrorHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Sembrar usuarios iniciales
    await DbSeeder.SembrarUsuariosInicialesAsync(app.Services);
}

app.UseCors("PermitirFrontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
