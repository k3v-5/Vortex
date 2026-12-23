using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<int>> ConfigurePartnerAgreementUnitsWave12Async(
        int companyId, ConfigurePartnerAgreementUnitsWave12Request request, string user = "system", CancellationToken ct = default)
    {
        var ids = request.UnitIds.Distinct().ToList();
        var units = await _context.Units
            .Where(u => u.CompanyId == companyId && ids.Contains(u.Id) && !u.IsDeleted)
            .ToListAsync(ct);
        if (units.Count == 0)
            return Result<int>.Failure("No se encontraron unidades para configurar convenio aliados.", "UNITS_NOT_FOUND");

        var now = DateTime.UtcNow;
        foreach (var u in units)
        {
            u.UpdatedAtUtc = now;
            u.UpdatedBy = $"ALIADO:{request.OwnerBeneficiaryId}:{request.CommissionOrRatePercent:F2}";
        }
        await _context.SaveChangesAsync(ct);

        return Result<int>.Success(units.Count);
    }
}
