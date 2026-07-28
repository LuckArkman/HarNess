using Database.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Middleware.Extensions;
using Repositories.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Configuração do Swagger com suporte ao Header 'Authorization: Bearer <token>'
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "WebApp AI Platform API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token JWT gerado no endpoint de Login. Exemplo: 'eyJhbGciOi...'"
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

// Registrar Camadas
var connectionString = builder.Configuration.GetConnectionString("PostgreSQL");
builder.Services.AddDbContext<PostgresDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddRepositories();
builder.Services.AddMiddlewareServices(builder.Configuration); // Passa a Configuration

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Importante: Autenticação antes de Autorização
// A ORDEM AQUI É FUNDAMENTAL:
app.UseAuthentication(); // 1º Processa o Token e valida a identidade
app.UseAuthorization();  // 2º Avalia as Roles e Permissões do endpoint

app.MapControllers();

app.Run();