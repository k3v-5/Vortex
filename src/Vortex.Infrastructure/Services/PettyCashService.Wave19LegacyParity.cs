using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<Result<string>> ReviewPettyCashOrTravelVouchersWave19Async(
        ReviewPettyCashOrTravelVouchersWave19Request request,
        CancellationToken cancellationToken = default)
    {
        if (request.SelectedRecordIds is null || request.SelectedRecordIds.Count == 0)
        {
            return Result<string>.Failure("No se seleccionó ningun regristro.");
        }

        var fundsCount = await _context.PettyCashFunds
            .AsNoTracking()
            .CountAsync(f => f.CompanyId == request.CompanyId && !f.IsDeleted, cancellationToken);

        var decision = request.Approve ? "ACEPTADO" : "RECHAZADO";
        foreach (var recordId in request.SelectedRecordIds)
        {
            _context.LegacyWaveOperationRecords.Add(new LegacyWaveOperationRecord
            {
                CompanyId = request.CompanyId,
                ModuleKey = "VoucherReviewWave19",
                ReferenceId = recordId.ToString(),
                Folio = $"{request.ModuleKind.Trim()}-{recordId}",
                OperationCategory = request.ModuleKind.Trim(),
                OperationSubType = decision,
                OperationName = $"review_{recordId}.json",
                FormatTag = ".json",
                ReferencePath = $"/petty-cash/review/{recordId}",
                Status = decision,
                Notes = request.Comments?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = "system",
                IsDeleted = false
            });
        }

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Revision {decision} aplicada a {request.SelectedRecordIds.Count} registro(s) (cajas activas: {fundsCount}).");
    }
}
