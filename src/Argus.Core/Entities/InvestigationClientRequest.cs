namespace Argus.Core.Entities;

/// <summary>Records which investigation a client's Idempotency-Key created, and a hash of that request.</summary>
public sealed class InvestigationClientRequest(Guid requestId, Guid investigationId, string requestHash)
{
    public Guid RequestId { get; private set; } = requestId;
    public Guid InvestigationId { get; private set; } = investigationId;
    public string RequestHash { get; private set; } = requestHash;
}
