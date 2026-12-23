using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TripAdvanceService
{
    public async Task<Result<string>> AssignCompanionViaticosWave14Async(
        int companyId, CompanionViaticosWave14Request request, string user = "system", CancellationToken ct = default)
    {
        var advance = await _dbContext.TravelExpenseAdvances
            .FirstOrDefaultAsync(x => x.Id == request.TravelExpenseAdvanceId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (advance == null)
            return Result<string>.Failure("Solicitud de viaticos no encontrada.", "VIATICO_ADVANCE_NOT_FOUND");

        advance.AuthorizedAmount += request.AdditionalAmount;
        advance.Notes = $"{advance.Notes} [ACOMPANANTE:{request.CompanionEmployeeName.Trim()}:{request.AdditionalAmount:0.00}]".Trim();
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Acompanante {request.CompanionEmployeeName.Trim()} registrado en viatico {advance.Folio}.");
    }

    public async Task<Result<ViaticosTaxResultWave14Dto>> CalculateViaticosTaxWave14Async(
        int companyId, CalculateViaticosTaxWave14Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.TaxPercentage <= 0m)
            return Result<ViaticosTaxResultWave14Dto>.Failure("No se Genero ningúna Impuesto", "VIATICO_TAX_ZERO");

        var advance = await _dbContext.TravelExpenseAdvances
            .FirstOrDefaultAsync(x => x.Id == request.TravelExpenseAdvanceId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (advance == null)
            return Result<ViaticosTaxResultWave14Dto>.Failure("Solicitud de viaticos no encontrada.", "VIATICO_ADVANCE_NOT_FOUND");

        var taxAmount = decimal.Round(request.BaseAmount * (request.TaxPercentage / 100m), 2);
        var total = decimal.Round(request.BaseAmount + taxAmount, 2);
        advance.TotalDeductibleAmount = total;
        advance.AuthorizedAmount = total;
        advance.UpdatedAtUtc = DateTime.UtcNow;
        advance.UpdatedBy = user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<ViaticosTaxResultWave14Dto>.Success(new ViaticosTaxResultWave14Dto(
            advance.Id, request.BaseAmount, taxAmount, total));
    }
}
