using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetMasterService
{
    public async Task<Result<QuickCreateTrailerUnitWave08Response>> QuickCreateTrailerUnitWave08Async(
        int companyId, QuickCreateTrailerUnitWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var eco = request.EconomicNumber.Trim().ToUpperInvariant();
        var exists = await _context.Units
            .AsNoTracking()
            .AnyAsync(u => u.CompanyId == companyId && !u.IsDeleted && u.EconomicNumber == eco, ct);
        if (exists)
            return Result<QuickCreateTrailerUnitWave08Response>.Failure($"El remolque {eco} ya existe.", "DUPLICATE_UNIT");

        var entity = new Unit(0, eco, request.Vin.Trim().ToUpperInvariant(), request.Plate.Trim().ToUpperInvariant(),
            request.SubTypeCode.Trim().ToUpperInvariant(), request.ModelYear, "REMOLQUE", companyId);
        entity.CreatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;

        _context.Units.Add(entity);
        await _context.SaveChangesAsync(ct);

        return Result<QuickCreateTrailerUnitWave08Response>.Success(
            new QuickCreateTrailerUnitWave08Response(entity.Id, entity.EconomicNumber, entity.UnitType, entity.Status));
    }
}
