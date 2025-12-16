using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using Trialx.Domain.AuditTrial;

namespace Trialx.AppInfra.AuditTrail;

public class AuditTrailService : IAuditTrailService
{
    private readonly DataContext _context;

    public AuditTrailService(DataContext context)
    {
        _context = context;
    }

    public void Record(AuditEntry entry)
    {
        entry.Hash = ComputeHash(entry); // SHA256 del contenido
        _context.Set<AuditEntry>().Add(entry);
        _context.SaveChanges();
    }

    public async Task<IEnumerable<AuditEntry>> GetByEntityAsync(string entity, string entityId)
    {
        return await _context.Set<AuditEntry>()
            .Where(e => e.Entity == entity && e.EntityId == entityId)
            .OrderByDescending(e => e.Timestamp)
            .ToListAsync();
    }

    private string ComputeHash(AuditEntry entry)
    {
        var raw = $"{entry.Timestamp:o}|{entry.Actor}|{entry.Action}|{entry.Entity}|{entry.EntityId}|{entry.ChangesJson}";
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes);
    }
}