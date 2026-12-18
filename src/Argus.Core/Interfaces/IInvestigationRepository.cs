using Argus.Core.Entities;
using Argus.Core.Enums;
namespace Argus.Core.Interfaces;

public interface IInvestigationRepository
{
    Task<IReadOnlyList<Investigation>> ListAsync(string? search, InvestigationStatus? status, CancellationToken ct);
    Task<Investigation?> FindAsync(Guid id, CancellationToken ct);
    Task<(Investigation Investigation, string RequestHash)?> FindByClientRequestAsync(Guid requestId, CancellationToken ct);
    /// <summary>Saves both in one transaction. Returns false, adding nothing, when the request ID is already taken.</summary>
    Task<bool> TryAddAsync(Investigation investigation, InvestigationClientRequest request, CancellationToken ct);
    Task AddAsync(Investigation investigation, CancellationToken ct);
    Task SaveAsync(CancellationToken ct);
    Task DeleteAsync(Investigation investigation, CancellationToken ct);
}
