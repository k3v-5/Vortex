using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Common.Results;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class YardTireManagementService
{
    public async Task<Result<List<YardTireRetreadResponseDto>>> GetRetreadOrdersAsync(int companyId, string? status = null, CancellationToken cancellationToken = default)
    {
        var query = _context.YardTireRetreadOrders.Where(o => o.CompanyId == companyId && !o.IsDeleted);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(o => o.Status == status);

        var items = await query.OrderByDescending(o => o.ShipmentDateUtc)
            .Select(o => new YardTireRetreadResponseDto(
                o.Id,
                o.CompanyId,
                o.OrderFolio,
                o.TireInventoryId,
                o.TireCode,
                o.DotSerialNumber,
                o.RetreadPlantName,
                o.ShipmentDateUtc,
                o.ShipmentGuideNumber,
                o.PreRetreadCasingInspectionApproved,
                o.ApprovedRetreadTreadPattern,
                o.RetreadCycleIndex,
                o.ReceptionDateUtc,
                o.ReceptionQualityInspector,
                o.PostRetreadTreadDepthMm,
                o.RetreadCost,
                o.WarrantyPeriodMonths,
                o.Status,
                o.RejectionReason,
                o.Notes
            ))
            .ToListAsync(cancellationToken);

        return Result<List<YardTireRetreadResponseDto>>.Success(items);
    }

    public async Task<Result<YardTireRetreadResponseDto>> CreateRetreadShipmentAsync(CreateRetreadShipmentDto dto, CancellationToken cancellationToken = default)
    {
        var tire = await _context.YardTireInventories.FirstOrDefaultAsync(t => t.Id == dto.TireInventoryId && t.CompanyId == dto.CompanyId && !t.IsDeleted, cancellationToken);
        if (tire == null)
            return Result<YardTireRetreadResponseDto>.Failure("No se encontró el neumático casco para enviar a renovado.");

        var count = await _context.YardTireRetreadOrders.CountAsync(cancellationToken);
        var folio = $"REN-2026-{(count + 1):D5}";

        var order = new YardTireRetreadOrder
        {
            CompanyId = dto.CompanyId,
            OrderFolio = folio,
            TireInventoryId = tire.Id,
            TireCode = tire.TireCode,
            DotSerialNumber = tire.DotSerialNumber,
            RetreadPlantName = dto.RetreadPlantName,
            ShipmentDateUtc = DateTime.UtcNow,
            ShipmentGuideNumber = dto.ShipmentGuideNumber,
            PreRetreadCasingInspectionApproved = dto.PreRetreadCasingInspectionApproved,
            ApprovedRetreadTreadPattern = dto.ApprovedRetreadTreadPattern,
            RetreadCycleIndex = dto.RetreadCycleIndex,
            Status = "EN_PLANTA_RENOVADO",
            Notes = dto.Notes
        };

        tire.Status = "EN_PROCESO_RENOVADO";
        tire.UpdatedAtUtc = DateTime.UtcNow;

        _context.YardTireRetreadOrders.Add(order);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<YardTireRetreadResponseDto>.Success(new YardTireRetreadResponseDto(
            order.Id,
            order.CompanyId,
            order.OrderFolio,
            order.TireInventoryId,
            order.TireCode,
            order.DotSerialNumber,
            order.RetreadPlantName,
            order.ShipmentDateUtc,
            order.ShipmentGuideNumber,
            order.PreRetreadCasingInspectionApproved,
            order.ApprovedRetreadTreadPattern,
            order.RetreadCycleIndex,
            order.ReceptionDateUtc,
            order.ReceptionQualityInspector,
            order.PostRetreadTreadDepthMm,
            order.RetreadCost,
            order.WarrantyPeriodMonths,
            order.Status,
            order.RejectionReason,
            order.Notes
        ));
    }

    public async Task<Result<YardTireRetreadResponseDto>> ReceiveRetreadOrderAsync(ReceiveRetreadOrderDto dto, CancellationToken cancellationToken = default)
    {
        var order = await _context.YardTireRetreadOrders.FirstOrDefaultAsync(o => o.Id == dto.OrderId && !o.IsDeleted, cancellationToken);
        if (order == null)
            return Result<YardTireRetreadResponseDto>.Failure("No se encontró la orden de renovado.");

        order.ReceptionDateUtc = DateTime.UtcNow;
        order.ReceptionQualityInspector = dto.ReceptionQualityInspector;
        order.PostRetreadTreadDepthMm = dto.PostRetreadTreadDepthMm;
        order.RetreadCost = dto.RetreadCost;
        order.WarrantyPeriodMonths = dto.WarrantyPeriodMonths;
        order.Notes = dto.Notes ?? order.Notes;
        order.UpdatedAtUtc = DateTime.UtcNow;

        var tire = await _context.YardTireInventories.FirstOrDefaultAsync(t => t.Id == order.TireInventoryId && !t.IsDeleted, cancellationToken);

        if (dto.IsApproved)
        {
            order.Status = "RECIBIDA_APROBADA";
            if (tire != null)
            {
                tire.Status = "EN_PATIO_STOCK";
                tire.TireCondition = $"RENOVADA_{order.RetreadCycleIndex}";
                tire.RetreadCycleCount += 1;
                tire.TreadDepthMm = dto.PostRetreadTreadDepthMm;
                tire.AccumulatedCost += dto.RetreadCost;
                tire.UpdatedAtUtc = DateTime.UtcNow;
            }
        }
        else
        {
            order.Status = "RECHAZADA_EN_PLANTA";
            order.RejectionReason = dto.RejectionReason ?? "Casco rechazado en inspección no destructiva de planta";
            if (tire != null)
            {
                tire.Status = "BAJA_DESECHO";
                tire.TireCondition = "DESECHO";
                tire.UpdatedAtUtc = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result<YardTireRetreadResponseDto>.Success(new YardTireRetreadResponseDto(
            order.Id,
            order.CompanyId,
            order.OrderFolio,
            order.TireInventoryId,
            order.TireCode,
            order.DotSerialNumber,
            order.RetreadPlantName,
            order.ShipmentDateUtc,
            order.ShipmentGuideNumber,
            order.PreRetreadCasingInspectionApproved,
            order.ApprovedRetreadTreadPattern,
            order.RetreadCycleIndex,
            order.ReceptionDateUtc,
            order.ReceptionQualityInspector,
            order.PostRetreadTreadDepthMm,
            order.RetreadCost,
            order.WarrantyPeriodMonths,
            order.Status,
            order.RejectionReason,
            order.Notes
        ));
    }

    public async Task<Result<List<YardTireScrapResponseDto>>> GetScrapDisposalsAsync(int companyId, CancellationToken cancellationToken = default)
    {
        var items = await _context.YardTireScrapDisposals
            .Where(s => s.CompanyId == companyId && !s.IsDeleted)
            .OrderByDescending(s => s.DisposalDateUtc)
            .Select(s => new YardTireScrapResponseDto(
                s.Id,
                s.CompanyId,
                s.ScrapFolio,
                s.TireInventoryId,
                s.TireCode,
                s.DotSerialNumber,
                s.DisposalDateUtc,
                s.CertifiedTechnicianName,
                s.AuthorizingManagerName,
                s.DamageClassification,
                s.FinalOdometerKm,
                s.AccumulatedTotalKm,
                s.FinalTreadDepthMm,
                s.EcologicalDisposalCertificateNumber,
                s.ScrapRecyclingFacilityName,
                s.SalvageRecoveryAmount,
                s.RootCauseDiagnosis,
                s.Notes
            ))
            .ToListAsync(cancellationToken);

        return Result<List<YardTireScrapResponseDto>>.Success(items);
    }

    public async Task<Result<YardTireScrapResponseDto>> CreateScrapDisposalAsync(RecordScrapDisposalDto dto, CancellationToken cancellationToken = default)
    {
        var tire = await _context.YardTireInventories.FirstOrDefaultAsync(t => t.Id == dto.TireInventoryId && t.CompanyId == dto.CompanyId && !t.IsDeleted, cancellationToken);
        if (tire == null)
            return Result<YardTireScrapResponseDto>.Failure("No se encontró el neumático para dictamen de desecho.");

        var count = await _context.YardTireScrapDisposals.CountAsync(cancellationToken);
        var folio = $"SCRAP-2026-{(count + 1):D5}";

        var scrap = new YardTireScrapDisposal
        {
            CompanyId = dto.CompanyId,
            ScrapFolio = folio,
            TireInventoryId = tire.Id,
            TireCode = tire.TireCode,
            DotSerialNumber = tire.DotSerialNumber,
            DisposalDateUtc = DateTime.UtcNow,
            CertifiedTechnicianName = dto.CertifiedTechnicianName,
            AuthorizingManagerName = dto.AuthorizingManagerName,
            DamageClassification = dto.DamageClassification,
            FinalOdometerKm = dto.FinalOdometerKm,
            AccumulatedTotalKm = dto.AccumulatedTotalKm,
            FinalTreadDepthMm = dto.FinalTreadDepthMm,
            EcologicalDisposalCertificateNumber = dto.EcologicalDisposalCertificateNumber,
            ScrapRecyclingFacilityName = dto.ScrapRecyclingFacilityName,
            SalvageRecoveryAmount = dto.SalvageRecoveryAmount,
            RootCauseDiagnosis = dto.RootCauseDiagnosis,
            Notes = dto.Notes
        };

        tire.Status = "BAJA_DESECHO";
        tire.TireCondition = "DESECHO";
        tire.TreadDepthMm = dto.FinalTreadDepthMm;
        tire.UpdatedAtUtc = DateTime.UtcNow;

        _context.YardTireScrapDisposals.Add(scrap);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<YardTireScrapResponseDto>.Success(new YardTireScrapResponseDto(
            scrap.Id,
            scrap.CompanyId,
            scrap.ScrapFolio,
            scrap.TireInventoryId,
            scrap.TireCode,
            scrap.DotSerialNumber,
            scrap.DisposalDateUtc,
            scrap.CertifiedTechnicianName,
            scrap.AuthorizingManagerName,
            scrap.DamageClassification,
            scrap.FinalOdometerKm,
            scrap.AccumulatedTotalKm,
            scrap.FinalTreadDepthMm,
            scrap.EcologicalDisposalCertificateNumber,
            scrap.ScrapRecyclingFacilityName,
            scrap.SalvageRecoveryAmount,
            scrap.RootCauseDiagnosis,
            scrap.Notes
        ));
    }
}
