using Trialx.Domain.AuditTrial;

namespace Trialx.AppInfra.AuditTrail;

public interface IAuditTrailService
{
    void Record(AuditEntry entry);

    Task<IEnumerable<AuditEntry>> GetByEntityAsync(string entity, string entityId);
}