using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class DriverSettlementPayrollService
{
    public async Task<Result<string>> ValidateDriverLiquidationAndPrintWave17Async(
        int companyId, DriverLiquidationGuardWave17Request request, string user = "system", CancellationToken ct = default)
    {
        if (request.SelectedPolicyIds.Count == 0)
            return Result<string>.Failure("Debe seleccionar al menos una poliza para mandar imprimir", "POLICY_SELECTION_REQUIRED");

        if (request.RealKmCaptured <= 0m)
            return Result<string>.Failure("No se tiene Capturados KMS Reales de la(s) bitacora(s) a liquidar.", "REAL_KMS_REQUIRED");

        if (request.HasPendingSavingsLoan)
            return Result<string>.Failure("Hay una Solicitud de Autorización de Aportación Caja de Ahorro pendiente.", "PENDING_SAVINGS_AUTH");

        var settlement = await _context.DriverPayrollSettlements
            .FirstOrDefaultAsync(x => x.Id == request.SettlementId && x.CompanyId == companyId && !x.IsDeleted, ct);
        if (settlement == null)
            return Result<string>.Failure("Liquidacion de operador no encontrada.", "SETTLEMENT_NOT_FOUND");

        settlement.TotalDistanceKm = request.RealKmCaptured;
        settlement.AuthorizedByUser = user;
        settlement.AuthorizedAtUtc = DateTime.UtcNow;
        settlement.UpdatedAtUtc = DateTime.UtcNow;
        settlement.UpdatedBy = user;
        await _context.SaveChangesAsync(ct);

        return Result<string>.Success($"Liquidacion {settlement.SettlementFolio} validada para {request.SelectedPolicyIds.Count} polizas.");
    }
}
