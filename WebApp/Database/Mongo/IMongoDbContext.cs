using Database.Entities;
using MongoDB.Driver;

namespace Database.Mongo;

public interface IMongoDbContext
{
    IMongoCollection<AuditLog> AuditLogs { get; }
    IMongoCollection<ThreatLog> ThreatLogs { get; }
}