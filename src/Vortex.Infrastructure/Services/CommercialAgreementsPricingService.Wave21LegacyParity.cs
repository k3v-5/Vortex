using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<string>> ManageBillingGroupOrDistributorRuleWave21Async(
        CommercialBillingGroupOrRuleWave21Request request,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(request.ActionType, "DELETE", StringComparison.OrdinalIgnoreCase))
        {
            if (!request.RecordId.HasValue || request.RecordId.Value <= 0)
            {
                return Result<string>.Failure("Debe Seleccionar un registro a eliminar!.");
            }

            var existing = await _dbContext.LegacyWaveOperationRecords
                .FirstOrDefaultAsync(d => d.CompanyId == request.CompanyId
                    && d.Id == request.RecordId.Value
                    && !d.IsDeleted, cancellationToken);
            if (existing is null)
            {
                return Result<string>.Failure($"Registro comercial {request.RecordId.Value} no encontrado.");
            }

            existing.IsDeleted = true;
            existing.DeletedAtUtc = DateTime.UtcNow;
            existing.DeletedBy = "system";
            await _dbContext.SaveChangesAsync(cancellationToken);
            return Result<string>.Success($"Registro {existing.Folio} eliminado.");
        }

        var code = request.Code.Trim();
        _dbContext.LegacyWaveOperationRecords.Add(new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "CommercialAbcCatalog",
            ReferenceId = code,
            Folio = code,
            OperationCategory = request.ActionType.Trim(),
            OperationSubType = request.Name.Trim(),
            OperationName = $"com_{code}.json",
            FormatTag = ".json",
            ReferencePath = $"/commercial/wave21/{code}",
            Amount = request.FactorRate ?? 0m,
            Status = "ACTIVO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Registro comercial {code} guardado.");
    }
}
