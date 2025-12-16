namespace Trialx.AppInfra.AuditTrail
{
    public static class AuditAction
    {
        public static string Build(string operation, string entity) => $"{operation}:{entity}";
    }
}