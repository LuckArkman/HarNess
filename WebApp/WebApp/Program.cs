using Database.Contexts;
using Microsoft.EntityFrameworkCore;
using Middleware.Extensions;
using Repositories.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Controllers e Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. Camada Database: DbContext
var connectionString = builder.Configuration.GetConnectionString("PostgreSQL");
builder.Services.AddDbContext<PostgresDbContext>(options =>
    options.UseNpgsql(connectionString));

// 2. Camada Repositories: Repositórios Genéricos + Específicos + UnitOfWork
builder.Services.AddRepositories();

// 3. Camada Middleware: Serviços de Negócio (UserService)
builder.Services.AddMiddlewareServices();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();