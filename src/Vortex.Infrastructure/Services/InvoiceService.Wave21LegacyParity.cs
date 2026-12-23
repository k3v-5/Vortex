using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<int>> SaveBeneficiaryStampingConfigWave21Async(
        InvoiceBeneficiaryStampingWave21Request request,
        CancellationToken cancellationToken = default)
    {
        var existing = await _context.LegacyWaveOperationRecords
            .FirstOrDefaultAsync(d => d.CompanyId == request.CompanyId
                && d.ModuleKey == "BeneficiaryStampingConfig"
                && d.ReferenceId == request.BeneficiaryId.ToString()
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
            ModuleKey = "BeneficiaryStampingConfig",
            ReferenceId = request.BeneficiaryId.ToString(),
            Folio = $"BEN-{request.BeneficiaryId}",
            OperationCategory = string.IsNullOrWhiteSpace(request.AddendaCode) ? "ESTANDAR" : request.AddendaCode.Trim(),
            OperationSubType = request.BeneficiaryName.Trim(),
            OperationName = $"ben_{request.BeneficiaryId}.json",
            FormatTag = ".json",
            ReferencePath = $"/billing/beneficiaries/{request.BeneficiaryId}",
            Status = "VIGENTE",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _context.LegacyWaveOperationRecords.Add(rec);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
