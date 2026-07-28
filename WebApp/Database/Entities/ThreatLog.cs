using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Database.Entities;

public class ThreatLog
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonElement("timestamp")]
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    [BsonElement("tenantId")]
    public string? TenantId { get; set; }

    [BsonElement("userId")]
    public string? UserId { get; set; }

    [BsonElement("promptContent")]
    public string PromptContent { get; set; } = string.Empty;

    [BsonElement("detectedThreats")]
    public List<string> DetectedThreats { get; set; } = new();

    [BsonElement("actionTaken")]
    public string ActionTaken { get; set; } = "Blocked";
}
