using Database.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Middleware.Extensions;
using Middleware.Http; // Importa o TenantMiddleware
using Repositories.Extensions;
using HarNess.Extensions;
using SkillTree.Extensions;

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

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = System.IO.Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (System.IO.File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// Registrar Camadas
var connectionString = builder.Configuration.GetConnectionString("PostgreSQL");
builder.Services.AddDbContext<PostgresDbContext>(options => options.UseNpgsql(connectionString));

builder.Services.AddRepositories();
builder.Services.AddMiddlewareServices(builder.Configuration); // Passa a Configuration
builder.Services.AddHarnessServices();
builder.Services.AddSkillTreeServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Importante: Autenticação antes de Autorização
// A ORDEM AQUI É FUNDAMENTAL:
app.UseAuthentication(); // 1. Autentica e lê as claims
app.UseMiddleware<TenantMiddleware>(); // 2. Extrai a claim "TenantId" para o TenantContext
app.UseMiddleware<AuditLoggingMiddleware>(); // Intercepta requisições para log de auditoria no MongoDb
app.UseAuthorization();  // 3. Avalia as permissões

app.MapControllers();

app.Run();public partial class Program { }
