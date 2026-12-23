using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FuelAndDieselService
{
    public async Task<Result<FuelPurchaseCostingLegacyDto?>> GetFuelPurchaseCostingByIdLegacyAsync(
        int companyId, int id, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.FuelPurchaseCostings
                .AsNoTracking()
                .Include(c => c.ConventionItems.Where(d => !d.IsDeleted))
                .Include(c => c.DetailsV2.Where(d => !d.IsDeleted))
                .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == id && !c.IsDeleted, ct);

            if (entity == null)
            {
                return Result<FuelPurchaseCostingLegacyDto?>.Success(null);
            }

            return Result<FuelPurchaseCostingLegacyDto?>.Success(MapPurchaseCostingToDto(entity, string.Empty));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar costeo diesel de compras {Id} en empresa {CompanyId}", id, companyId);
            return Result<FuelPurchaseCostingLegacyDto?>.Failure("Ocurrió un error al consultar el costeo de combustible.");
        }
    }

    public async Task<Result<FuelPurchaseCostingLegacyDto>> SaveFuelPurchaseCostingV1LegacyAsync(
        int companyId, SaveFuelPurchaseCostingHeaderLegacyRequest request, string user, CancellationToken ct = default)
    {
        try
        {
            var actor = ResolveActor(request.User, user);
            FuelPurchaseCosting entity;

            if (request.Id > 0)
            {
                var existing = await _dbContext.FuelPurchaseCostings
                    .Include(c => c.ConventionItems.Where(d => !d.IsDeleted))
                    .Include(c => c.DetailsV2.Where(d => !d.IsDeleted))
                    .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == request.Id && !c.IsDeleted, ct);

                if (existing == null)
                {
                    return Result<FuelPurchaseCostingLegacyDto>.Failure("El registro no fue actualizado, intente más tarde o llame a soporte por favor.");
                }

                existing.CustomerId = request.IdCliente;
                existing.CustomerName = request.Cliente?.Trim() ?? string.Empty;
                existing.Corridor = request.Corredor?.Trim() ?? existing.Corridor;
                existing.EffectiveDateUtc = request.Fecha ?? existing.EffectiveDateUtc;
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = actor;
                entity = existing;
            }
            else
            {
                entity = new FuelPurchaseCosting
                {
                    CompanyId = companyId,
                    CustomerId = request.IdCliente,
                    CustomerName = request.Cliente?.Trim() ?? string.Empty,
                    Corridor = request.Corredor?.Trim() ?? string.Empty,
                    EffectiveDateUtc = request.Fecha ?? DateTime.UtcNow,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = actor
                };
                _dbContext.FuelPurchaseCostings.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<FuelPurchaseCostingLegacyDto>.Success(MapPurchaseCostingToDto(entity, "Registro guardado correctamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar encabezado v1 de costeo diesel en empresa {CompanyId}", companyId);
            return Result<FuelPurchaseCostingLegacyDto>.Failure("El registro no fue actualizado, intente más tarde o llame a soporte por favor.");
        }
    }

    public async Task<Result<FuelPurchaseCostingLegacyDto>> SaveFuelPurchaseCostingV2LegacyAsync(
        int companyId, SaveFuelPurchaseCostingHeaderLegacyRequest request, string user, CancellationToken ct = default)
    {
        try
        {
            var actor = ResolveActor(request.User, user);
            FuelPurchaseCosting entity;

            if (request.Id > 0)
            {
                var existing = await _dbContext.FuelPurchaseCostings
                    .Include(c => c.ConventionItems.Where(d => !d.IsDeleted))
                    .Include(c => c.DetailsV2.Where(d => !d.IsDeleted))
                    .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == request.Id && !c.IsDeleted, ct);

                if (existing == null)
                {
                    return Result<FuelPurchaseCostingLegacyDto>.Failure("Ocurrió un error al intentar ejecutar esta acción. [A01]");
                }

                existing.CustomerId = request.IdCliente;
                existing.CustomerName = request.Cliente?.Trim() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(request.Corredor))
                {
                    existing.Corridor = request.Corredor.Trim();
                }
                if (request.Fecha.HasValue)
                {
                    existing.EffectiveDateUtc = request.Fecha.Value;
                }
                existing.UpdatedAtUtc = DateTime.UtcNow;
                existing.UpdatedBy = actor;
                entity = existing;
            }
            else
            {
                entity = new FuelPurchaseCosting
                {
                    CompanyId = companyId,
                    CustomerId = request.IdCliente,
                    CustomerName = request.Cliente?.Trim() ?? string.Empty,
                    Corridor = request.Corredor?.Trim() ?? string.Empty,
                    EffectiveDateUtc = request.Fecha ?? DateTime.UtcNow,
                    Status = "ACTIVO",
                    CreatedAtUtc = DateTime.UtcNow,
                    CreatedBy = actor
                };
                _dbContext.FuelPurchaseCostings.Add(entity);
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<FuelPurchaseCostingLegacyDto>.Success(MapPurchaseCostingToDto(entity, "Registro guardado correctamente"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar encabezado v2 de costeo diesel en empresa {CompanyId}", companyId);
            return Result<FuelPurchaseCostingLegacyDto>.Failure("Ocurrió un error al intentar ejecutar esta acción. [A01]");
        }
    }

    public async Task<Result<string>> DeleteFuelPurchaseCostingLegacyAsync(
        int companyId, int id, string user, CancellationToken ct = default)
    {
        try
        {
            var entity = await _dbContext.FuelPurchaseCostings
                .Include(c => c.ConventionItems.Where(d => !d.IsDeleted))
                .Include(c => c.DetailsV2.Where(d => !d.IsDeleted))
                .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Id == id && !c.IsDeleted, ct);

            if (entity == null)
            {
                return Result<string>.Failure("El registro NO fue eliminado intente nuevamente por favor.");
            }

            var now = DateTime.UtcNow;
            var actor = ResolveActor(user, "SYSTEM");
            entity.IsDeleted = true;
            entity.DeletedAtUtc = now;
            entity.DeletedBy = actor;
            entity.Status = "INACTIVO";

            foreach (var item in entity.ConventionItems)
            {
                item.IsDeleted = true;
                item.DeletedAtUtc = now;
                item.DeletedBy = actor;
                item.Status = "INACTIVO";
            }

            foreach (var det in entity.DetailsV2)
            {
                det.IsDeleted = true;
                det.DeletedAtUtc = now;
                det.DeletedBy = actor;
                det.Status = "INACTIVO";
            }

            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success($"El registro <b>{id}</b> fue eliminado.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar costeo diesel {Id} en empresa {CompanyId}", id, companyId);
            return Result<string>.Failure("El registro NO fue eliminado intente nuevamente por favor.");
        }
    }

    public async Task<Result<List<FuelPurchaseCostingConventionItemDto>>> GetFuelPurchaseCostingDetailsV1LegacyAsync(
        int companyId, int idCosteo, CancellationToken ct = default)
    {
        try
        {
            var items = await _dbContext.FuelPurchaseCostingConventionItems
                .AsNoTracking()
                .Where(d => d.CompanyId == companyId && d.FuelPurchaseCostingId == idCosteo && !d.IsDeleted)
                .OrderBy(d => d.Id)
                .Select(d => new FuelPurchaseCostingConventionItemDto(
                    d.Id,
                    d.FuelPurchaseCostingId,
                    d.CustomerId,
                    d.EffectiveFromUtc,
                    d.Corridor,
                    d.CommercialFreightAgreementId,
                    d.FuelCost,
                    d.Efficiency,
                    d.ExchangeRate,
                    d.Observations,
                    d.SingleLineOnly,
                    d.DoNotCalculateKms))
                .ToListAsync(ct);

            return Result<List<FuelPurchaseCostingConventionItemDto>>.Success(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al consultar detalle v1 de costeo {IdCosteo} en empresa {CompanyId}", idCosteo, companyId);
            return Result<List<FuelPurchaseCostingConventionItemDto>>.Failure("Ocurrió un error al consultar el detalle de costeo.");
        }
    }

    public async Task<Result<FuelPurchaseCostingConventionItemDto>> SaveFuelPurchaseCostingDetailV1LegacyAsync(
        int companyId, SaveFuelPurchaseCostingDetailV1Request request, string user, CancellationToken ct = default)
    {
        if (request.IdConvenio <= 0)
        {
            return Result<FuelPurchaseCostingConventionItemDto>.Failure("Seleccione el convenio");
        }

        if (request.CostoCombustible <= 0.00m)
        {
            return Result<FuelPurchaseCostingConventionItemDto>.Failure("Indique el costo del combustible");
        }

        try
        {
            var headerExists = await _dbContext.FuelPurchaseCostings
                .AnyAsync(c => c.CompanyId == companyId && c.Id == request.IdCosteo && !c.IsDeleted, ct);
            if (!headerExists)
            {
                return Result<FuelPurchaseCostingConventionItemDto>.Failure("Ocurrió un error al guardar, contacte a soporte.");
            }

            var actor = ResolveActor(request.User, user);
            var item = new FuelPurchaseCostingConventionItem
            {
                CompanyId = companyId,
                FuelPurchaseCostingId = request.IdCosteo,
                CustomerId = request.IdCliente,
                EffectiveFromUtc = request.FechaAPartirDe,
                Corridor = request.Corredor?.Trim() ?? string.Empty,
                CommercialFreightAgreementId = request.IdConvenio,
                FuelCost = request.CostoCombustible,
                Efficiency = request.Eficiencia,
                ExchangeRate = request.TipoCambio,
                Observations = request.Observaciones?.Trim() ?? string.Empty,
                SingleLineOnly = request.UnaSolaLinea,
                DoNotCalculateKms = request.NoCalcularKms,
                Status = "ACTIVO",
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };

            _dbContext.FuelPurchaseCostingConventionItems.Add(item);
            await _dbContext.SaveChangesAsync(ct);

            return Result<FuelPurchaseCostingConventionItemDto>.Success(new FuelPurchaseCostingConventionItemDto(
                item.Id,
                item.FuelPurchaseCostingId,
                item.CustomerId,
                item.EffectiveFromUtc,
                item.Corridor,
                item.CommercialFreightAgreementId,
                item.FuelCost,
                item.Efficiency,
                item.ExchangeRate,
                item.Observations,
                item.SingleLineOnly,
                item.DoNotCalculateKms));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al guardar detalle v1 de costeo {IdCosteo} en empresa {CompanyId}", request.IdCosteo, companyId);
            return Result<FuelPurchaseCostingConventionItemDto>.Failure("Ocurrió un error al guardar, contacte a soporte.");
        }
    }

    public async Task<Result<string>> DeleteFuelPurchaseCostingDetailV1LegacyAsync(
        int companyId, int detailId, string user, CancellationToken ct = default)
    {
        try
        {
            var item = await _dbContext.FuelPurchaseCostingConventionItems
                .FirstOrDefaultAsync(d => d.CompanyId == companyId && d.Id == detailId && !d.IsDeleted, ct);

            if (item == null)
            {
                return Result<string>.Failure("Ocurrió un error al eliminar, contacte a soporte.");
            }

            item.IsDeleted = true;
            item.DeletedAtUtc = DateTime.UtcNow;
            item.DeletedBy = ResolveActor(user, "SYSTEM");
            item.Status = "INACTIVO";

            await _dbContext.SaveChangesAsync(ct);
            return Result<string>.Success("Se eliminó correctamente");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al eliminar detalle v1 {DetailId} en empresa {CompanyId}", detailId, companyId);
            return Result<string>.Failure("Ocurrió un error al eliminar, contacte a soporte.");
        }
    }

    private static FuelPurchaseCostingLegacyDto MapPurchaseCostingToDto(FuelPurchaseCosting entity, string message)
    {
        var detailsV1 = entity.ConventionItems
            .Where(d => !d.IsDeleted)
            .OrderBy(d => d.Id)
            .Select(d => new FuelPurchaseCostingConventionItemDto(
                d.Id,
                d.FuelPurchaseCostingId,
                d.CustomerId,
                d.EffectiveFromUtc,
                d.Corridor,
                d.CommercialFreightAgreementId,
                d.FuelCost,
                d.Efficiency,
                d.ExchangeRate,
                d.Observations,
                d.SingleLineOnly,
                d.DoNotCalculateKms))
            .ToList();

        var detailsV2 = entity.DetailsV2
            .Where(d => !d.IsDeleted)
            .OrderBy(d => d.Id)
            .Select(d => new FuelPurchaseCostingDetailV2Dto(
                d.Id,
                d.FuelPurchaseCostingId,
                d.CustomerId,
                d.CommercialFreightAgreementId,
                d.Factor,
                d.Efficiency,
                d.IepsAmount,
                d.Currency,
                d.ApplyAllCustomerAgreements,
                d.StartDateUtc,
                d.EndDateUtc,
                d.Observations))
            .ToList();

        return new FuelPurchaseCostingLegacyDto(
            entity.Id,
            entity.CompanyId,
            entity.CustomerId,
            entity.CustomerName,
            entity.Corridor,
            entity.EffectiveDateUtc,
            detailsV1,
            detailsV2,
            message);
    }

    private static string ResolveActor(string? requestedUser, string fallbackUser) =>
        !string.IsNullOrWhiteSpace(requestedUser)
            ? requestedUser.Trim()
            : (!string.IsNullOrWhiteSpace(fallbackUser) ? fallbackUser.Trim() : "SYSTEM");
}
