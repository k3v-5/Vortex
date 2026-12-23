using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<int>> SaveCommercialClientRulesWave22Async(
        CommercialClientRulesWave22Request request,
        CancellationToken cancellationToken = default)
    {
        var existing = await _dbContext.LegacyWaveOperationRecords
            .FirstOrDefaultAsync(d => d.CompanyId == request.CompanyId
                && d.ModuleKey == "CommercialClientRulesWave22"
                && d.ReferenceId == request.CustomerId.ToString()
                && !d.IsDeleted, cancellationToken);

        if (existing is not null && !request.ReplaceExisting)
        {
            return Result<int>.Failure("Elimine el registro anterior para poder guardar nuevamente.");
        }

        if (existing is not null)
        {
            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = "system";
        }

        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "CommercialClientRulesWave22",
            ReferenceId = request.CustomerId.ToString(),
            Folio = $"CLI-{request.CustomerId}",
            OperationCategory = "CLIENTE_COMERCIAL",
            OperationSubType = request.CustomerName.Trim(),
            OperationName = $"cli_{request.CustomerId}.json",
            FormatTag = ".json",
            ReferencePath = $"/commercial/wave22/{request.CustomerId}",
            Status = "VIGENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _dbContext.LegacyWaveOperationRecords.Add(rec);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
