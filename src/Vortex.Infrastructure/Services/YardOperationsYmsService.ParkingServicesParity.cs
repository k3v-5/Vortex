using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Features.YardOperationsYms.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class YardOperationsYmsService
{
    public async Task<Result<LegacyParkingServiceDto>> SaveLegacyParkingServiceAsync(
        SaveLegacyParkingServiceRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Concept) || string.IsNullOrWhiteSpace(request.UnitOfMeasure))
            return Result<LegacyParkingServiceDto>.Failure("Ocurrió un error al guardar, contacte a soporte.");

        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;
        var performer = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        YardServiceCatalog? item = null;
        if (request.Id.HasValue && request.Id.Value > 0)
        {
            item = await _dbContext.YardServiceCatalogs
                .FirstOrDefaultAsync(c => c.Id == request.Id.Value && c.CompanyId == companyId && !c.IsDeleted, ct);

            if (item == null)
                return Result<LegacyParkingServiceDto>.Failure("Ocurrió un error al guardar, contacte a soporte.");
        }
        else
        {
            item = new YardServiceCatalog
            {
                CompanyId = companyId,
                ServiceCode = $"PAT-{Guid.NewGuid().ToString("N")[..6].ToUpper()}",
                Status = "ACTIVE",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = performer
            };
            _dbContext.YardServiceCatalogs.Add(item);
        }

        item.Name = request.Concept.Trim();
        item.Description = request.Concept.Trim();
        item.UnitOfMeasure = request.UnitOfMeasure.Trim();
        item.BasePrice = request.BasePrice;
        item.IsTaxable = request.IsTaxable;
        item.FirstServiceInterval = request.FirstService;
        item.EveryServiceInterval = request.EveryService;
        item.AlertThreshold1 = request.Alert1;
        item.AlertThreshold2 = request.Alert2;
        item.UpdatedAtUtc = DateTime.UtcNow;
        item.UpdatedBy = performer;

        await _dbContext.SaveChangesAsync(ct);

        return Result<LegacyParkingServiceDto>.Success(new LegacyParkingServiceDto(
            item.Id,
            item.CompanyId,
            item.ServiceCode,
            item.Name,
            item.UnitOfMeasure,
            item.FirstServiceInterval,
            item.EveryServiceInterval,
            item.AlertThreshold1,
            item.AlertThreshold2,
            item.BasePrice,
            item.Status,
            "Se guardó correctamente."));
    }

    public async Task<Result<string>> DeleteLegacyParkingServiceAsync(
        int id,
        string? user,
        CancellationToken ct = default)
    {
        var companyId = _dbContext.CurrentCompanyId != 0 ? _dbContext.CurrentCompanyId : 1;
        var item = await _dbContext.YardServiceCatalogs
            .FirstOrDefaultAsync(c => c.Id == id && c.CompanyId == companyId && !c.IsDeleted, ct);

        if (item == null)
            return Result<string>.Failure("Ocurrió un error al eliminar, contacte a soporte.");

        item.IsDeleted = true;
        item.Status = "INACTIVE";
        item.DeletedAtUtc = DateTime.UtcNow;
        item.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<string>.Success("Se eliminó correctamente.");
    }
}
