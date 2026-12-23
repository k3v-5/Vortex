using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    public async Task<Result<FreightCostQuotationLegacyDto>> GetFreightCostQuotationByIdLegacyAsync(
        int companyId,
        int quotationId,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || quotationId <= 0)
            return Result<FreightCostQuotationLegacyDto>.Failure("CompanyId y QuotationId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.FreightCostQuotationRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == quotationId, ct);

        if (entity == null)
            return Result<FreightCostQuotationLegacyDto>.Failure("Cotización no encontrada.", "NOT_FOUND");

        var segments = await _dbContext.FreightCostQuotationSegmentRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId && x.QuotationId == quotationId)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

        return Result<FreightCostQuotationLegacyDto>.Success(MapFreightQuotationDto(entity, segments));
    }

    public async Task<Result<FreightCostQuotationLegacyDto>> SaveFreightCostQuotationLegacyAsync(
        SaveFreightCostQuotationLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveFreightCostQuotationLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<FreightCostQuotationLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var actor = request.User.Trim();
        var nowUtc = DateTime.UtcNow;

        FreightCostQuotationRecord? entity = null;
        if (request.QuotationId is > 0)
        {
            entity = await _dbContext.FreightCostQuotationRecords
                .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.QuotationId.Value, ct);
        }

        if (entity == null)
        {
            entity = new FreightCostQuotationRecord
            {
                CompanyId = request.CompanyId,
                ClientId = request.ClientId,
                ClientName = request.ClientName.Trim(),
                UnitNumber = string.IsNullOrWhiteSpace(request.UnitNumber) ? null : request.UnitNumber.Trim(),
                Trailer1Number = string.IsNullOrWhiteSpace(request.Trailer1Number) ? null : request.Trailer1Number.Trim(),
                Trailer2Number = string.IsNullOrWhiteSpace(request.Trailer2Number) ? null : request.Trailer2Number.Trim(),
                RouteSummary = request.RouteSummary?.Trim() ?? string.Empty,
                FreightAmount = request.FreightAmount,
                SettlementFreightAmount = request.SettlementFreightAmount,
                OperatorPayPercent = request.OperatorPayPercent,
                Kilometers = request.Kilometers,
                TractorYieldKmPerLiter = request.TractorYieldKmPerLiter,
                DieselPricePerLiter = request.DieselPricePerLiter,
                Thermo1Liters = request.Thermo1Liters,
                Thermo2Liters = request.Thermo2Liters,
                SegmentTollsAmount = request.SegmentTollsAmount,
                CashTollsAmount = request.CashTollsAmount,
                OperatorExpensesAmount = request.OperatorExpensesAmount,
                UreaAmount = request.UreaAmount,
                CreatedAtUtc = nowUtc,
                CreatedBy = actor
            };
            _dbContext.FreightCostQuotationRecords.Add(entity);
        }
        else
        {
            entity.ClientId = request.ClientId;
            entity.ClientName = request.ClientName.Trim();
            entity.UnitNumber = string.IsNullOrWhiteSpace(request.UnitNumber) ? null : request.UnitNumber.Trim();
            entity.Trailer1Number = string.IsNullOrWhiteSpace(request.Trailer1Number) ? null : request.Trailer1Number.Trim();
            entity.Trailer2Number = string.IsNullOrWhiteSpace(request.Trailer2Number) ? null : request.Trailer2Number.Trim();
            entity.RouteSummary = request.RouteSummary?.Trim() ?? string.Empty;
            entity.FreightAmount = request.FreightAmount;
            entity.SettlementFreightAmount = request.SettlementFreightAmount;
            entity.OperatorPayPercent = request.OperatorPayPercent;
            entity.Kilometers = request.Kilometers;
            entity.TractorYieldKmPerLiter = request.TractorYieldKmPerLiter;
            entity.DieselPricePerLiter = request.DieselPricePerLiter;
            entity.Thermo1Liters = request.Thermo1Liters;
            entity.Thermo2Liters = request.Thermo2Liters;
            entity.SegmentTollsAmount = request.SegmentTollsAmount;
            entity.CashTollsAmount = request.CashTollsAmount;
            entity.OperatorExpensesAmount = request.OperatorExpensesAmount;
            entity.UreaAmount = request.UreaAmount;
            entity.UpdatedAtUtc = nowUtc;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        var segments = await _dbContext.FreightCostQuotationSegmentRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.QuotationId == entity.Id)
            .OrderBy(x => x.Id)
            .ToListAsync(ct);

        return Result<FreightCostQuotationLegacyDto>.Success(MapFreightQuotationDto(entity, segments));
    }

    public async Task<Result<bool>> DeleteFreightCostQuotationLegacyAsync(
        int companyId,
        int quotationId,
        string user,
        CancellationToken ct = default)
    {
        var entity = await _dbContext.FreightCostQuotationRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == quotationId, ct);

        if (entity == null)
            return Result<bool>.Failure("Cotización no encontrada.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var nowUtc = DateTime.UtcNow;
        entity.IsDeleted = true;
        entity.DeletedAtUtc = nowUtc;
        entity.DeletedBy = actor;
        entity.UpdatedAtUtc = nowUtc;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    public async Task<Result<FreightCostQuotationLegacyDto>> AddFreightCostQuotationSegmentLegacyAsync(
        AddFreightCostQuotationSegmentLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new AddFreightCostQuotationSegmentLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<FreightCostQuotationLegacyDto>.Failure(val.Errors[0].ErrorMessage, "VALIDATION_ERROR");

        var quoteExists = await _dbContext.FreightCostQuotationRecords
            .AsNoTracking()
            .AnyAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.Id == request.QuotationId, ct);

        if (!quoteExists)
            return Result<FreightCostQuotationLegacyDto>.Failure("Cotización no encontrada.", "NOT_FOUND");

        var segment = new FreightCostQuotationSegmentRecord
        {
            CompanyId = request.CompanyId,
            QuotationId = request.QuotationId,
            OriginLocationId = request.OriginLocationId,
            OriginName = request.OriginName.Trim(),
            DestinationLocationId = request.DestinationLocationId,
            DestinationName = request.DestinationName.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = request.User.Trim()
        };

        _dbContext.FreightCostQuotationSegmentRecords.Add(segment);
        await _dbContext.SaveChangesAsync(ct);
        return await GetFreightCostQuotationByIdLegacyAsync(request.CompanyId, request.QuotationId, ct);
    }

    public async Task<Result<FreightCostQuotationLegacyDto>> DeleteFreightCostQuotationSegmentLegacyAsync(
        int companyId,
        int segmentId,
        string user,
        CancellationToken ct = default)
    {
        var segment = await _dbContext.FreightCostQuotationSegmentRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == segmentId, ct);

        if (segment == null)
            return Result<FreightCostQuotationLegacyDto>.Failure("Tramo de cotización no encontrado.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        var nowUtc = DateTime.UtcNow;
        segment.IsDeleted = true;
        segment.DeletedAtUtc = nowUtc;
        segment.DeletedBy = actor;
        segment.UpdatedAtUtc = nowUtc;
        segment.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return await GetFreightCostQuotationByIdLegacyAsync(companyId, segment.QuotationId, ct);
    }

    private static FreightCostQuotationLegacyDto MapFreightQuotationDto(
        FreightCostQuotationRecord x,
        List<FreightCostQuotationSegmentRecord> segments)
    {
        // Exact 1:1 calculation from brwCotizador.aspx calcular() (L57-111)
        var litrosTracto = x.TractorYieldKmPerLiter > 0m ? Math.Round(x.Kilometers / x.TractorYieldKmPerLiter, 4) : 0m;
        var dieselTracto = Math.Round(litrosTracto * x.DieselPricePerLiter, 4);
        var dieselThermos = Math.Round((x.Thermo1Liters + x.Thermo2Liters) * x.DieselPricePerLiter, 4);
        var sueldo = Math.Round(x.SettlementFreightAmount * (x.OperatorPayPercent / 100m), 4);
        var autopistas = x.SegmentTollsAmount;
        var gastos = Math.Round(dieselTracto + dieselThermos + sueldo + autopistas + x.OperatorExpensesAmount, 4);
        var utilidad = Math.Round(x.FreightAmount - gastos, 4);
        var ingKm = x.Kilometers > 0m ? Math.Round(x.FreightAmount / x.Kilometers, 4) : 0m;
        var costoKm = x.Kilometers > 0m ? Math.Round(gastos / x.Kilometers, 4) : 0m;

        var pctDieselTracto = x.FreightAmount > 0m ? Math.Round((dieselTracto / x.FreightAmount) * 100m, 4) : 0m;
        var pctDieselThermo = x.FreightAmount > 0m ? Math.Round((dieselThermos / x.FreightAmount) * 100m, 4) : 0m;
        var pctSueldo = x.FreightAmount > 0m ? Math.Round((sueldo / x.FreightAmount) * 100m, 4) : 0m;
        var pctAutopistas = x.FreightAmount > 0m ? Math.Round((autopistas / x.FreightAmount) * 100m, 4) : 0m;
        var pctGastosOp = x.FreightAmount > 0m ? Math.Round((x.OperatorExpensesAmount / x.FreightAmount) * 100m, 4) : 0m;
        var pctGastos = x.FreightAmount > 0m ? Math.Round((gastos / x.FreightAmount) * 100m, 4) : 0m;
        var pctUtilidad = x.FreightAmount > 0m ? Math.Round((utilidad / x.FreightAmount) * 100m, 4) : 0m;

        var metrics = new FreightCostQuotationMetricsLegacyDto(
            litrosTracto, dieselTracto, dieselThermos, sueldo, gastos, utilidad, ingKm, costoKm,
            pctDieselTracto, pctDieselThermo, pctSueldo, pctAutopistas, pctGastosOp, pctGastos, pctUtilidad);

        var segmentDtos = segments.Select(s => new FreightCostQuotationSegmentLegacyDto(
            s.Id, s.QuotationId, s.OriginLocationId, s.OriginName, s.DestinationLocationId, s.DestinationName)).ToList();

        return new FreightCostQuotationLegacyDto(
            x.Id, x.CompanyId, x.ClientId, x.ClientName, x.UnitNumber, x.Trailer1Number, x.Trailer2Number,
            x.RouteSummary, x.FreightAmount, x.SettlementFreightAmount, x.OperatorPayPercent, x.Kilometers,
            x.TractorYieldKmPerLiter, x.DieselPricePerLiter, x.Thermo1Liters, x.Thermo2Liters,
            x.SegmentTollsAmount, x.CashTollsAmount, x.OperatorExpensesAmount, x.UreaAmount, metrics, segmentDtos);
    }
}
