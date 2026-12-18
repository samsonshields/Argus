using System.Security.Cryptography;
using System.Text.Json;
using Argus.Core.DTOs;
using Argus.Core.Entities;
using Argus.Core.Enums;
using Argus.Core.Interfaces;
namespace Argus.Api.Services;

public sealed class InvestigationService(IInvestigationRepository repository)
{
    public async Task<IReadOnlyList<InvestigationResponse>> ListAsync(string? search, InvestigationStatus? status, CancellationToken ct)
        => (await repository.ListAsync(search, status, ct)).Select(x => x.ToResponse()).ToList();
    public async Task<InvestigationResponse?> GetAsync(Guid id, CancellationToken ct)
        => (await repository.FindAsync(id, ct))?.ToResponse();
    public async Task<InvestigationResponse> CreateAsync(InvestigationRequest request, CancellationToken ct)
    {
        var entity = new Investigation();
        entity.Update(request);
        await repository.AddAsync(entity, ct);
        return entity.ToResponse();
    }
    /// <summary>
    /// Creates at most one investigation per client request ID. A repeat with the same content
    /// returns the original, even if an analyst has since edited it. Replayed is true for repeats.
    /// </summary>
    public async Task<(InvestigationResponse Result, bool Replayed)> CreateOnceAsync(
        Guid requestId, InvestigationRequest request, CancellationToken ct)
    {
        var hash = Convert.ToHexStringLower(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(request)));
        for (var attempt = 0; attempt < 2; attempt++)
        {
            if (await repository.FindByClientRequestAsync(requestId, ct) is var (existing, existingHash))
                return existingHash == hash ? (existing.ToResponse(), true)
                    : throw new Argus.Core.Exceptions.SourceException(409, "This Idempotency-Key was already used for a different investigation.");
            var entity = new Investigation();
            entity.Update(request);
            if (await repository.TryAddAsync(entity, new InvestigationClientRequest(requestId, entity.Id, hash), ct))
                return (entity.ToResponse(), false);
        }
        throw new InvalidOperationException("Client request ID was claimed but could not be read.");
    }
    public async Task<InvestigationResponse?> UpdateAsync(Guid id, InvestigationRequest request, CancellationToken ct)
    {
        var entity = await repository.FindAsync(id, ct);
        if (entity is null) return null;
        entity.Update(request);
        await repository.SaveAsync(ct);
        return entity.ToResponse();
    }
    public async Task<bool> DeleteAsync(Guid id, CancellationToken ct)
    {
        var entity = await repository.FindAsync(id, ct);
        if (entity is null) return false;
        await repository.DeleteAsync(entity, ct);
        return true;
    }
}
