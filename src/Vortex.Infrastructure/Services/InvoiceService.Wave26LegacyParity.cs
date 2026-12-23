using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class InvoiceService
{
    public async Task<Result<int>> SaveCxpMassPostingOrVendorMatchingWave26Async(
        InvoiceCxpMassPostingMatchingWave26Request request,
        CancellationToken cancellationToken = default)
    {
        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "InvoiceCxpMassPostingMatchingWave26",
            ReferenceId = request.Folio.Trim(),
            Folio = request.Folio.Trim(),
            OperationCategory = request.ModuleKind.Trim(),
            OperationSubType = string.IsNullOrWhiteSpace(request.CfdiUuid) ? "CXP_MASIVO" : request.CfdiUuid.Trim(),
            OperationName = $"inv26_{request.Folio.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/billing/wave26/{request.Folio.Trim()}",
            Amount = request.TotalAmount,
            Status = "PROCESADO",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _context.LegacyWaveOperationRecords.Add(rec);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<int>.Success(rec.Id);
    }
}
