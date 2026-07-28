using Database.Entities;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;

namespace Database.Mongo;

public class MongoDbContext : IMongoDbContext
{
    private readonly IMongoDatabase _database;
    private readonly string _auditCollectionName;

    public MongoDbContext(IConfiguration configuration)
    {
        var connectionString = configuration["MongoDb:ConnectionString"] ?? "mongodb://localhost:27017";
        var databaseName = configuration["MongoDb:DatabaseName"] ?? "webapp_audit_db";
        _auditCollectionName = configuration["MongoDb:AuditCollectionName"] ?? "audit_logs";

        var client = new MongoClient(connectionString);
        _database = client.GetDatabase(databaseName);
    }

    public IMongoCollection<AuditLog> AuditLogs => _database.GetCollection<AuditLog>(_auditCollectionName);
    public IMongoCollection<ThreatLog> ThreatLogs => _database.GetCollection<ThreatLog>("threat_logs");
}