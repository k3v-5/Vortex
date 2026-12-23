using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class PettyCashService
{
    public async Task<Result<string>> ManagePettyCashOrLayoutPrintWave22Async(
        PettyCashLayoutPrintWave22Request request,
        CancellationToken cancellationToken = default)
    {
        if (request.SelectedPolicyIds is null || request.SelectedPolicyIds.Count == 0)
        {
            return Result<string>.Failure("Debe seleccionar al menos una poliza para mandar imprimir");
        }

        var fund = await _context.PettyCashFunds
            .AsNoTracking()
            .FirstOrDefaultAsync(f => f.CompanyId == request.CompanyId && f.Id == request.FundId && !f.IsDeleted, cancellationToken);
        if (fund is null)
        {
            return Result<string>.Failure($"Caja chica {request.FundId} no encontrada.");
        }

        _context.LegacyWaveOperationRecords.Add(new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "PettyCashLayoutPrintWave22",
            ReferenceId = fund.Id.ToString(),
            Folio = fund.FundCode,
            OperationCategory = request.ActionType.Trim(),
            OperationSubType = "LAYOUT_POLIZA",
            OperationName = $"caja_{fund.Id}.pdf",
            FormatTag = ".pdf",
            ReferencePath = $"/petty-cash/wave22/{fund.Id}",
            Status = "IMPRESO",
            Notes = string.Join(",", request.SelectedPolicyIds),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        });

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success($"Layout {fund.FundCode} procesado para {request.SelectedPolicyIds.Count} poliza(s).");
    }
}
