using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class TripAdvanceService
{
    public async Task<Result<string>> CancelOrDeauthorizeLiquidationWave12Async(
        int companyId, CancelTripLiquidationWave12Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.HasLinkedBankDeposit)
        {
            return Result<string>.Failure(
                "No se puede Cancelar la liquidiacion ya tiene Deposito.",
                "LIQUIDATION_HAS_DEPOSIT");
        }

        var adv = await _dbContext.TripAdvanceRequests
            .FirstOrDefaultAsync(t => t.Id == request.TripAdvanceRequestId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (adv == null)
            return Result<string>.Failure("Liquidacion de viatico no encontrada.", "LIQUIDATION_NOT_FOUND");

        adv.Status = request.IsDeauthorization ? "DESAUTORIZADA" : "CANCELADA";
        adv.RejectionReason = request.CancellationReason.Trim();
        adv.UpdatedAtUtc = DateTime.UtcNow;
        adv.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Liquidacion {adv.AdvanceFolio} actualizada a {adv.Status}.");
    }

    public async Task<Result<string>> RecordTripBitacoraExceptionOrRoundingWave12Async(
        int companyId, TripBitacoraExceptionWave12Request request, string user = "system", CancellationToken ct = default)
    {
        var adv = await _dbContext.TripAdvanceRequests
            .FirstOrDefaultAsync(t => t.Id == request.TripAdvanceRequestId && t.CompanyId == companyId && !t.IsDeleted, ct);
        if (adv == null)
            return Result<string>.Failure("Anticipo o liquidacion no encontrada.", "ADVANCE_NOT_FOUND");

        adv.RejectionReason = $"EXCEPCION:{request.ExceptionReason.Trim()}";
        if (request.RoundingAdjustmentAmount.HasValue)
            adv.BalanceDifferenceAmount += request.RoundingAdjustmentAmount.Value;
        adv.UpdatedAtUtc = DateTime.UtcNow;
        adv.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        await _dbContext.SaveChangesAsync(ct);

        return Result<string>.Success($"Excepcion/redondeo registrado en {adv.AdvanceFolio}.");
    }
}
