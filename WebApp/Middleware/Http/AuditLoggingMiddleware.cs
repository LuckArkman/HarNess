using System.Diagnostics;
using System.Text;
using Database.Entities;
using Database.Mongo;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Middleware.Interfaces;

namespace Middleware.Http;

public class AuditLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public AuditLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context, 
        IMongoDbContext mongoDbContext, 
        ICurrentUserService currentUserService, 
        ILogger<AuditLoggingMiddleware> logger)
    {
        // Ignora Swagger e chamadas de arquivos estáticos para não sobrecarregar o log de auditoria
        if (context.Request.Path.StartsWithSegments("/swagger") || 
            context.Request.Path.StartsWithSegments("/favicon.ico"))
        {
            await _next(context);
            return;
        }

        var stopwatch = Stopwatch.StartNew();

        // 1. Habilita o reuso da leitura do corpo da requisição (RequestBody)
        context.Request.EnableBuffering();
        string requestBodyText = await ReadRequestBodyAsync(context.Request);

        // 2. Intercepta a resposta da requisição (ResponseBody)
        var originalResponseBodyStream = context.Response.Body;
        using var responseBodyMemoryStream = new MemoryStream();
        context.Response.Body = responseBodyMemoryStream;

        try
        {
            await _next(context); // Processa a requisição nos controllers
        }
        finally
        {
            stopwatch.Stop();

            // 3. Lê o corpo da resposta enviada
            responseBodyMemoryStream.Seek(0, SeekOrigin.Begin);
            string responseBodyText = await new StreamReader(responseBodyMemoryStream).ReadToEndAsync();
            
            // Restaura o fluxo para enviar a resposta de volta ao cliente HTTP
            responseBodyMemoryStream.Seek(0, SeekOrigin.Begin);
            await responseBodyMemoryStream.CopyToAsync(originalResponseBodyStream);

            // 4. Constrói o objeto AuditLog
            var auditLog = new AuditLog
            {
                Timestamp = DateTime.UtcNow,
                UserId = currentUserService.UserId?.ToString(),
                TenantId = currentUserService.TenantId?.ToString(),
                HttpMethod = context.Request.Method,
                RequestPath = context.Request.Path,
                StatusCode = context.Response.StatusCode,
                RequestBody = SanitizeBody(requestBodyText),
                ResponseBody = SanitizeBody(responseBodyText),
                ExecutionTimeMs = stopwatch.ElapsedMilliseconds,
                ClientIp = context.Connection.RemoteIpAddress?.ToString()
            };

            // 5. Salva no MongoDB de forma assíncrona
            _ = Task.Run(async () =>
            {
                try
                {
                    await mongoDbContext.AuditLogs.InsertOneAsync(auditLog);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Falha ao gravar log de auditoria no MongoDB.");
                }
            });
        }
    }

    private static async Task<string> ReadRequestBodyAsync(HttpRequest request)
    {
        request.Body.Seek(0, SeekOrigin.Begin);
        using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
        string body = await reader.ReadToEndAsync();
        request.Body.Seek(0, SeekOrigin.Begin); // Reseta a posição do cursor da stream
        return body;
    }

    private static string SanitizeBody(string body)
    {
        if (string.IsNullOrWhiteSpace(body)) return string.Empty;

        // Oculta informações de senhas em endpoints de login/registro no log de auditoria
        if (body.Contains("password", StringComparison.OrdinalIgnoreCase))
        {
            return "[DADOS SENSÍVEIS OMITIDOS]";
        }

        return body.Length > 2000 ? string.Concat(body.AsSpan(0, 2000), "... [TRUNCADO]") : body;
    }
}