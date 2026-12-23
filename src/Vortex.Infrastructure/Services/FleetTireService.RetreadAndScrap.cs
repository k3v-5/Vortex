using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.FleetTires.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FleetTireService
{
    public async Task<IReadOnlyList<FleetTireRetreadOrderDto>> GetRetreadOrdersAsync(string? status, CancellationToken ct = default)
    {
        var query = _dbContext.FleetTireRetreadOrders.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status) && status != "ALL")
        {
            query = query.Where(r => r.Status == status);
        }

        var list = await query
            .OrderByDescending(r => r.SentDateUtc)
            .ToListAsync(ct);

        return list.Select(MapToRetreadOrderDto).ToList();
    }

    public async Task<Result<FleetTireRetreadOrderDto>> CreateRetreadOrderAsync(CreateRetreadOrderPayload payload, CancellationToken ct = default)
    {
        var val = await _retreadValidator.ValidateAsync(payload, ct);
        if (!val.IsValid)
            return Result<FleetTireRetreadOrderDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var tire = await _dbContext.FleetTireMasters.FindAsync(new object[] { payload.TireId }, ct);
        if (tire == null)
            return Result<FleetTireRetreadOrderDto>.Failure($"No se encontró el neumático especificado (ID {payload.TireId}).");

        if (tire.Status == FleetTireStatus.EN_UNIDAD)
            return Result<FleetTireRetreadOrderDto>.Failure("No se puede enviar a renovado un neumático montado en una unidad. Primero debe desmontarse.");

        if (tire.Status == FleetTireStatus.DESECHO)
            return Result<FleetTireRetreadOrderDto>.Failure("El neumático está en estatus de desecho y su casco no es admisible para renovado.");

        var casingAgeYears = (decimal)(DateTime.UtcNow - tire.CreatedAtUtc).TotalDays / 365.25m;
        var (isEligible, reason) = Policy.ValidateRetreadEligibility(tire.RetreadLifeCount, casingAgeYears, false);
        if (!isEligible)
        {
            return Result<FleetTireRetreadOrderDto>.Failure($"Casco no apto para proceso de renovado: {reason}");
        }

        if (!Enum.TryParse<TireRetreadRepairType>(payload.RepairType, true, out var repairType))
            repairType = TireRetreadRepairType.RENOVADO_COMPLETO_BANDA;

        var retreadFolio = $"REN-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        var order = new FleetTireRetreadOrder
        {
            CompanyId = CurrentCompanyId,
            RetreadFolio = retreadFolio,
            TireId = tire.Id,
            TireCode = tire.TireCode,
            SerialNumber = tire.SerialNumber,
            DotCode = tire.DotCode,
            VendorProviderId = payload.VendorProviderId,
            VendorProviderName = payload.VendorProviderName.Trim(),
            CasingTrackingToken = payload.CasingTrackingToken.Trim(),
            RepairType = repairType,
            TreadPatternModel = payload.TreadPatternModel.Trim(),
            NewTreadDepthMm = 18.0m,
            SentDateUtc = DateTime.UtcNow,
            RetreadCostMxn = payload.RetreadCostMxn,
            WarrantyMonths = payload.WarrantyMonths,
            PassedCasingInspection = true,
            Status = "EN_PROCESO",
            Remarks = payload.Remarks,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        tire.Status = FleetTireStatus.EN_RENOVADO;
        tire.WarehouseLocation = $"PLANTA_RENOVADO_{payload.VendorProviderName.Trim().ToUpperInvariant()}";
        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "SYSTEM";

        await _dbContext.FleetTireRetreadOrders.AddAsync(order, ct);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Orden de renovado generada: {Folio} para llanta {Code}", order.RetreadFolio, tire.TireCode);
        return Result<FleetTireRetreadOrderDto>.Success(MapToRetreadOrderDto(order));
    }

    public async Task<Result<FleetTireRetreadOrderDto>> ReceiveRetreadOrderAsync(int retreadOrderId, decimal newTreadDepthMm, bool passedInspection, string? remarks, CancellationToken ct = default)
    {
        var order = await _dbContext.FleetTireRetreadOrders.FindAsync(new object[] { retreadOrderId }, ct);
        if (order == null)
            return Result<FleetTireRetreadOrderDto>.Failure($"No se encontró la orden de renovado con ID {retreadOrderId}.");

        if (order.Status != "EN_PROCESO")
            return Result<FleetTireRetreadOrderDto>.Failure($"La orden de renovado {order.RetreadFolio} ya fue finalizada anteriormente ({order.Status}).");

        var tire = await _dbContext.FleetTireMasters.FindAsync(new object[] { order.TireId }, ct);
        if (tire == null)
            return Result<FleetTireRetreadOrderDto>.Failure($"No se encontró el neumático asociado (ID {order.TireId}).");

        order.ReceivedDateUtc = DateTime.UtcNow;
        order.PassedCasingInspection = passedInspection;
        order.Remarks = remarks;
        order.UpdatedAtUtc = DateTime.UtcNow;
        order.UpdatedBy = "SYSTEM";

        if (passedInspection)
        {
            order.Status = "RECIBIDO_CONFORME";
            order.NewTreadDepthMm = newTreadDepthMm > 0 ? newTreadDepthMm : 18.0m;

            tire.RetreadLifeCount += 1;
            tire.CurrentTreadDepthMm = order.NewTreadDepthMm;
            tire.Status = FleetTireStatus.RENOVADA;
            tire.WarehouseLocation = "ALMACEN_CENTRAL_LLANTAS";
        }
        else
        {
            order.Status = "RECHAZADO_CASCO_FATIGADO";
            tire.Status = FleetTireStatus.DESECHO;
            tire.WarehouseLocation = "PATIO_CONFINAMIENTO_DESECHO";
            tire.Notes = $"{tire.Notes} | Casco rechazado en renovado: {remarks}".Trim(' ', '|');
        }

        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "SYSTEM";

        await _dbContext.SaveChangesAsync(ct);
        _logger.LogInformation("Recepción de renovado {Folio} completada. Aprobado={Passed}", order.RetreadFolio, passedInspection);

        return Result<FleetTireRetreadOrderDto>.Success(MapToRetreadOrderDto(order));
    }

    public async Task<IReadOnlyList<FleetTireScrapRecordDto>> GetScrapRecordsAsync(CancellationToken ct = default)
    {
        var list = await _dbContext.FleetTireScrapRecords.AsNoTracking()
            .OrderByDescending(s => s.ScrapDateUtc)
            .ToListAsync(ct);

        return list.Select(MapToScrapRecordDto).ToList();
    }

    public async Task<Result<FleetTireScrapRecordDto>> CreateScrapAsync(RegisterScrapPayload payload, CancellationToken ct = default)
    {
        var val = await _scrapValidator.ValidateAsync(payload, ct);
        if (!val.IsValid)
            return Result<FleetTireScrapRecordDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)));

        var tire = await _dbContext.FleetTireMasters.FindAsync(new object[] { payload.TireId }, ct);
        if (tire == null)
            return Result<FleetTireScrapRecordDto>.Failure($"No se encontró el neumático especificado (ID {payload.TireId}).");

        if (tire.Status == FleetTireStatus.EN_UNIDAD)
            return Result<FleetTireScrapRecordDto>.Failure("No se puede dictaminar el desecho de un neumático que continúa montado en una unidad. Primero proceda con el desmontaje en taller o patio.");

        var totalLifecycles = tire.RetreadLifeCount + 1;
        var salvageValue = Policy.CalculateScrapSalvageValue(tire.PurchaseCost, totalLifecycles);
        var scrapFolio = $"SCRAP-LL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

        var record = new FleetTireScrapRecord
        {
            CompanyId = CurrentCompanyId,
            ScrapFolio = scrapFolio,
            TireId = tire.Id,
            TireCode = tire.TireCode,
            SerialNumber = tire.SerialNumber,
            ScrapDateUtc = DateTime.UtcNow,
            TechnicalScrapReason = payload.TechnicalScrapReason.Trim(),
            FinalTreadDepthMm = payload.FinalTreadDepthMm,
            LifetimeAccumulatedKm = tire.AccumulatedKm,
            TotalLifecyclesCompleted = totalLifecycles,
            CertifiedInspectorName = payload.CertifiedInspectorName.Trim(),
            DisposalMethod = payload.DisposalMethod.Trim(),
            ScrapSalvageValueMxn = salvageValue,
            Notes = payload.Notes,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        tire.Status = FleetTireStatus.DESECHO;
        tire.WarehouseLocation = "PATIO_CONFINAMIENTO_DESECHO";
        tire.Notes = $"{tire.Notes} | Desecho dictaminado: {payload.TechnicalScrapReason}".Trim(' ', '|');
        tire.UpdatedAtUtc = DateTime.UtcNow;
        tire.UpdatedBy = "SYSTEM";

        await _dbContext.FleetTireScrapRecords.AddAsync(record, ct);
        await _dbContext.SaveChangesAsync(ct);

        _logger.LogInformation("Dictamen de desecho registrado: {Folio} para llanta {Code}, Valor rescate: ${Salvage}", record.ScrapFolio, tire.TireCode, salvageValue);
        return Result<FleetTireScrapRecordDto>.Success(MapToScrapRecordDto(record));
    }
}
