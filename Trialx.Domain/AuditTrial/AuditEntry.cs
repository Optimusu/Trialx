using System.ComponentModel.DataAnnotations;

namespace Trialx.Domain.AuditTrial;

public class AuditEntry
{
    [Key]
    public Guid AuditEntryId { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string Actor { get; set; } = string.Empty; // usuario o sistema
    public string Action { get; set; } = string.Empty; // e.g. "UpdateCustomer"
    public string Entity { get; set; } = string.Empty; // e.g. "Customer"
    public string EntityId { get; set; } = string.Empty; // e.g. "CUST-001"
    public string ChangesJson { get; set; } = string.Empty; // JSON con diffs
    public string SourceIp { get; set; } = string.Empty;
    public string Context { get; set; } = string.Empty; // e.g. "Blazor UI", "API"
    public string UserAgent { get; set; } = string.Empty; // navegador/dispositivo
    public string Referer { get; set; } = string.Empty; // URL origen
    public int CorporationId { get; set; }
    public string Hash { get; set; } = string.Empty; // para verificacion
}