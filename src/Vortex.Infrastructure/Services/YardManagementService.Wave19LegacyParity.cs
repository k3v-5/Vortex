using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class YardManagementService
{
    public async Task<Result<YardReportSummaryWave19Dto>> ExportYardReportWave19Async(
        int companyId,
        int? yardLocationId,
        CancellationToken cancellationToken = default)
    {
        if (!yardLocationId.HasValue || yardLocationId.Value <= 0)
        {
            return Result<YardReportSummaryWave19Dto>.Failure("Seleccione primero un patio para exportar.");
        }

        var query = _context.YardGateAccesses
            .AsNoTracking()
            .Where(a => a.CompanyId == companyId && a.YardLocationId == yardLocationId.Value && !a.IsDeleted);

        var total = await query.CountAsync(cancellationToken);
        var exits = await query.CountAsync(a => a.AccessType == "SALIDA", cancellationToken);
        return Result<YardReportSummaryWave19Dto>.Success(new YardReportSummaryWave19Dto(yardLocationId.Value, total, exits));
    }

    public async Task<Result<string>> SaveOrDeleteYardExitWave19Async(
        YardExitWave19Request request,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(request.ActionType, "DELETE", StringComparison.OrdinalIgnoreCase))
        {
            var access = await _context.YardGateAccesses
                .FirstOrDefaultAsync(a => a.CompanyId == request.CompanyId
                    && a.Id == (request.ExistingAccessId ?? 0)
                    && !a.IsDeleted, cancellationToken);
            if (access is null)
            {
                return Result<string>.Failure($"Salida a patio {request.ExistingAccessId} no encontrada.");
            }

            access.IsDeleted = true;
            access.DeletedAtUtc = DateTime.UtcNow;
            access.DeletedBy = "system";
            await _context.SaveChangesAsync(cancellationToken);
            return Result<string>.Success("El Registro ha sigo Eliminado!.");
        }

        _context.YardGateAccesses.Add(new YardGateAccess
        {
            CompanyId = request.CompanyId,
            YardLocationId = request.YardLocationId,
            AccessFolio = $"SAL-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(100, 999)}",
            AccessType = "SALIDA",
            UnitEconomicNumber = request.UnitEconomicNumber.Trim(),
            DriverFullName = request.DriverFullName.Trim(),
            AccessDateUtc = DateTime.UtcNow,
            GateGuardUser = "system",
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "system",
            IsDeleted = false
        });

        await _context.SaveChangesAsync(cancellationToken);
        return Result<string>.Success("El Registro ha sigo Guardado!.");
    }
}
