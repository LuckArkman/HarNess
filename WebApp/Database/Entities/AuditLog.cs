using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Database.Entities;

public class AuditLog
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [BsonElement("userId")]
    public string? UserId { get; set; }

    [BsonElement("tenantId")]
    public string? TenantId { get; set; }

    [BsonElement("httpMethod")]
    public string HttpMethod { get; set; } = string.Empty;

    [BsonElement("requestPath")]
    public string RequestPath { get; set; } = string.Empty;

    [BsonElement("statusCode")]
    public int StatusCode { get; set; }

    [BsonElement("requestBody")]
    public string? RequestBody { get; set; }

    [BsonElement("responseBody")]
    public string? ResponseBody { get; set; }

    [BsonElement("executionTimeMs")]
    public long ExecutionTimeMs { get; set; }

    [BsonElement("clientIp")]
    public string? ClientIp { get; set; }
}