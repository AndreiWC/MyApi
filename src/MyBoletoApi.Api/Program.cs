using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MyBoletoApi.Application.Interfaces;
using MyBoletoApi.Application.Mapping;
using MyBoletoApi.Application.Services;
using MyBoletoApi.Domain.Repositories.Interfaces;
using MyBoletoApi.Infrastructure.Data;
using MyBoletoApi.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// ---------------------------
// 1) Configuração do Banco de Dados (PostgreSQL)
// ---------------------------
var conn = configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(conn))
    throw new InvalidOperationException("Connection string 'DefaultConnection' não encontrada no appsettings.json.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(conn,
        b => b.MigrationsAssembly("MyBoletoApi.Infrastructure")) //  Define onde ficam as migrations
);

// ---------------------------
// 2) Swagger com Suporte a JWT
// ---------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Define explicitamente a versão do documento OpenAPI
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "MyBoletoApi",
        Description = "API para gerenciamento de boletos e bancos",
        TermsOfService = new Uri("https://example.com/terms"),
        Contact = new OpenApiContact
        {
            Name = "Suporte MyBoletoApi",
            Email = "suporte@myboleto.com"
        },
        License = new OpenApiLicense
        {
            Name = "MIT License",
            Url = new Uri("https://opensource.org/licenses/MIT")
        }
    });

    // Define autenticação JWT no Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer", // minúsculo aqui é importante
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Digite: Bearer {token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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


// ---------------------------
// 3) AutoMapper
// ---------------------------
builder.Services.AddAutoMapper(typeof(MappingProfile));

// ---------------------------
// 4) Repositórios e Serviços (Injeção de Dependência)
// ---------------------------
builder.Services.AddScoped<IBancoRepository, BancoRepository>();
builder.Services.AddScoped<IBoletoRepository, BoletoRepository>();
builder.Services.AddScoped<IBancoService, BancoService>();
builder.Services.AddScoped<IBoletoService, BoletoService>();

// ---------------------------
// 5) JWT Authentication
// ---------------------------
var jwtSection = configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"];

if (!string.IsNullOrWhiteSpace(jwtKey))
{
    var keyBytes = Encoding.ASCII.GetBytes(jwtKey);
    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    }).AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            ValidateLifetime = true
        };
    });
}

// ---------------------------
// 6) Controllers e CORS
// ---------------------------
builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

// ---------------------------
// 7) Build do App
// ---------------------------
var app = builder.Build();

// ---------------------------
// 8) Middleware Pipeline
// ---------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowAll");

if (!string.IsNullOrWhiteSpace(jwtKey))
{
    app.UseAuthentication();
    app.UseAuthorization();
}

app.MapControllers();

// ---------------------------
// 9) Migrações Automáticas (apenas em DEV)
// ---------------------------
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro ao aplicar migrations: {ex.Message}");
    }
}

app.Run();
