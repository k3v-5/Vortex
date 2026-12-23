using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Infrastructure.Services;

public partial class CarHaulerService
{
    public async Task<Result<UpdateVinDirectionWave08Response>> UpdateVinDestinationWave08Async(
        int companyId, UpdateVinDirectionWave08Request request, string user = "system", CancellationToken ct = default)
    {
        var ids = request.VinIds.Distinct().ToList();
        var vins = await _context.VehicleVinMasters
            .Where(v => v.CompanyId == companyId && ids.Contains(v.Id) && !v.IsDeleted)
            .ToListAsync(ct);

        if (vins.Count == 0)
            return Result<UpdateVinDirectionWave08Response>.Failure("No se encontraron VINs validos para actualizar destino.", "VINS_NOT_FOUND");

        var now = DateTime.UtcNow;
        foreach (var v in vins)
        {
            v.DestinationDealershipCode = request.DealershipCode.Trim();
            v.DestinationDealershipName = string.IsNullOrWhiteSpace(request.FerryTerminalCode)
                ? request.DealershipName.Trim()
                : $"{request.DealershipName.Trim()} [FERRI:{request.FerryTerminalCode.Trim()}]";
            v.UpdatedAtUtc = now;
            v.UpdatedBy = string.IsNullOrWhiteSpace(user) ? "system" : user;
        }

        await _context.SaveChangesAsync(ct);

        return Result<UpdateVinDirectionWave08Response>.Success(new UpdateVinDirectionWave08Response(
            vins.Count, request.DealershipName.Trim(), $"Destino actualizado en {vins.Count} VIN(s)."));
    }
}
