using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class DriverSettlementPayrollService
{
    public async Task<Result<Wave26ActionResultDto>> SaveSettlementOrFuelBonusWave26Async(
        DriverSettlementFuelBonusTripWave26Request request,
        CancellationToken cancellationToken = default)
    {
        if (request.SelectedTripCount <= 0)
            return Result<Wave26ActionResultDto>.Failure("Seleccione un viaje pendiente de pago");
        if (request.IsPaymentPeriodExpired)
            return Result<Wave26ActionResultDto>.Failure("El periodo de Pago Expiro.");

        var rec = new LegacyWaveOperationRecord
        {
            CompanyId = request.CompanyId,
            ModuleKey = "DriverSettlementFuelBonusWave26",
            ReferenceId = request.Folio.Trim(),
            Folio = request.Folio.Trim(),
            OperationCategory = request.ModuleKind.Trim(),
            OperationSubType = $"TRIPS_{request.SelectedTripCount}",
            OperationName = $"liq26_{request.Folio.Trim()}.json",
            FormatTag = ".json",
            ReferencePath = $"/driver-settlement-payroll/wave26/{request.Folio.Trim()}",
            Amount = request.TotalAmount,
            Status = "GENERADA",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        };

        _context.LegacyWaveOperationRecords.Add(rec);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Wave26ActionResultDto>.Success(new Wave26ActionResultDto(rec.Id, "Liquidación Generada Correctamente"));
    }
}
