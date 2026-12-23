using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class FirstMilePickupService
{
    public async Task<PagedResult<CrossDockHubConsolidationDto>> GetCrossDockManifestsAsync(int companyId, string? status, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.CrossDockHubConsolidations
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<CrossDockStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(x => x.Status == parsedStatus);
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(x => x.InboundArrivalDateUtc)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new CrossDockHubConsolidationDto(
                x.Id,
                x.CompanyId,
                x.HubManifestFolio,
                x.SourceHubWarehouseId,
                x.SourceHubWarehouseName,
                x.DestinationHubWarehouseId,
                x.DestinationHubWarehouseName,
                x.InboundArrivalDateUtc,
                x.SortingDockNumber,
                x.OutboundLoadingDockNumber,
                x.TotalConsolidatedPackages,
                x.TotalConsolidatedWeightKg,
                x.LinehaulTrunkAssignmentOrderId,
                x.Status,
                x.SupervisorEmployeeName,
                x.Notes
            ))
            .ToListAsync(ct);

        return new PagedResult<CrossDockHubConsolidationDto>(items, totalCount, pageNumber, pageSize);
    }

    public async Task<Result<CrossDockHubConsolidationDto>> CreateCrossDockManifestAsync(CreateCrossDockHubConsolidationDto dto, CancellationToken ct = default)
    {
        var exists = await _context.CrossDockHubConsolidations
            .AnyAsync(x => x.CompanyId == dto.CompanyId && x.HubManifestFolio == dto.HubManifestFolio, ct);

        if (exists)
            return Result<CrossDockHubConsolidationDto>.Failure($"Ya existe un manifiesto de hub con el folio {dto.HubManifestFolio}.");

        var manifest = new CrossDockHubConsolidation
        {
            CompanyId = dto.CompanyId,
            HubManifestFolio = dto.HubManifestFolio,
            SourceHubWarehouseId = dto.SourceHubWarehouseId,
            SourceHubWarehouseName = dto.SourceHubWarehouseName,
            DestinationHubWarehouseId = dto.DestinationHubWarehouseId,
            DestinationHubWarehouseName = dto.DestinationHubWarehouseName,
            InboundArrivalDateUtc = DateTime.UtcNow,
            SortingDockNumber = dto.SortingDockNumber,
            OutboundLoadingDockNumber = dto.OutboundLoadingDockNumber,
            TotalConsolidatedPackages = dto.TotalConsolidatedPackages,
            TotalConsolidatedWeightKg = dto.TotalConsolidatedWeightKg,
            LinehaulTrunkAssignmentOrderId = dto.LinehaulTrunkAssignmentOrderId,
            Status = CrossDockStatus.SortingInProcess,
            SupervisorEmployeeName = dto.SupervisorEmployeeName,
            Notes = dto.Notes,
            CreatedBy = "SYSTEM",
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.CrossDockHubConsolidations.Add(manifest);
        await _context.SaveChangesAsync(ct);

        var resultDto = new CrossDockHubConsolidationDto(
            manifest.Id,
            manifest.CompanyId,
            manifest.HubManifestFolio,
            manifest.SourceHubWarehouseId,
            manifest.SourceHubWarehouseName,
            manifest.DestinationHubWarehouseId,
            manifest.DestinationHubWarehouseName,
            manifest.InboundArrivalDateUtc,
            manifest.SortingDockNumber,
            manifest.OutboundLoadingDockNumber,
            manifest.TotalConsolidatedPackages,
            manifest.TotalConsolidatedWeightKg,
            manifest.LinehaulTrunkAssignmentOrderId,
            manifest.Status,
            manifest.SupervisorEmployeeName,
            manifest.Notes
        );

        return Result<CrossDockHubConsolidationDto>.Success(resultDto);
    }

    public async Task<Result<CrossDockHubConsolidationDto>> UpdateCrossDockStatusAsync(UpdateCrossDockStatusDto dto, int companyId, CancellationToken ct = default)
    {
        var manifest = await _context.CrossDockHubConsolidations
            .FirstOrDefaultAsync(x => x.Id == dto.Id && x.CompanyId == companyId, ct);

        if (manifest == null)
            return Result<CrossDockHubConsolidationDto>.Failure("No se encontró el manifiesto de consolidación hub especificado.");

        manifest.Status = dto.NewStatus;
        if (!string.IsNullOrWhiteSpace(dto.Notes))
            manifest.Notes = dto.Notes;
        manifest.UpdatedBy = dto.UpdatedByUser;
        manifest.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(ct);

        var resultDto = new CrossDockHubConsolidationDto(
            manifest.Id,
            manifest.CompanyId,
            manifest.HubManifestFolio,
            manifest.SourceHubWarehouseId,
            manifest.SourceHubWarehouseName,
            manifest.DestinationHubWarehouseId,
            manifest.DestinationHubWarehouseName,
            manifest.InboundArrivalDateUtc,
            manifest.SortingDockNumber,
            manifest.OutboundLoadingDockNumber,
            manifest.TotalConsolidatedPackages,
            manifest.TotalConsolidatedWeightKg,
            manifest.LinehaulTrunkAssignmentOrderId,
            manifest.Status,
            manifest.SupervisorEmployeeName,
            manifest.Notes
        );

        return Result<CrossDockHubConsolidationDto>.Success(resultDto);
    }

    public async Task<Result<PickupDeliveryIncidentRecordDto>> ReportIncidentAsync(ReportPickupIncidentDto dto, int companyId, CancellationToken ct = default)
    {
        var order = await _context.FirstMilePickupOrders
            .FirstOrDefaultAsync(x => x.Id == dto.FirstMilePickupOrderId && x.CompanyId == companyId, ct);

        if (order == null)
            return Result<PickupDeliveryIncidentRecordDto>.Failure("No se encontró la orden de recolección para reportar la incidencia.");

        var incident = new PickupDeliveryIncidentRecord
        {
            FirstMilePickupOrderId = dto.FirstMilePickupOrderId,
            IncidentFolio = dto.IncidentFolio,
            IncidentType = dto.IncidentType,
            ReportedAtUtc = DateTime.UtcNow,
            ReportedByDriverName = dto.ReportedByDriverName,
            DetailedDescription = dto.DetailedDescription,
            EvidencePhotoUrl = dto.EvidencePhotoUrl,
            ResolutionStatus = "PendingSupervisorReview",
            DelayTimeInMinutes = dto.DelayTimeInMinutes,
            CreatedBy = "SYSTEM",
            CreatedAtUtc = DateTime.UtcNow
        };

        order.Status = FirstMilePickupStatus.IncidentDelayed;
        order.UpdatedBy = dto.ReportedByDriverName;
        order.UpdatedAtUtc = DateTime.UtcNow;

        _context.PickupDeliveryIncidentRecords.Add(incident);
        await _context.SaveChangesAsync(ct);

        var incidentDto = new PickupDeliveryIncidentRecordDto(
            incident.Id,
            incident.FirstMilePickupOrderId,
            incident.IncidentFolio,
            incident.IncidentType,
            incident.ReportedAtUtc,
            incident.ReportedByDriverName,
            incident.DetailedDescription,
            incident.EvidencePhotoUrl,
            incident.ResolutionStatus,
            incident.ResolutionNotes,
            incident.DelayTimeInMinutes
        );

        return Result<PickupDeliveryIncidentRecordDto>.Success(incidentDto);
    }

    public async Task<PagedResult<PickupZoneTariffAgreementDto>> GetTariffAgreementsAsync(int companyId, string? search, int pageNumber, int pageSize, CancellationToken ct = default)
    {
        var query = _context.PickupZoneTariffAgreements
            .AsNoTracking()
            .Where(x => x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(x => x.AgreementCode.ToLower().Contains(s) || x.ZoneName.ToLower().Contains(s));
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(x => x.ZoneName)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new PickupZoneTariffAgreementDto(
                x.Id,
                x.CompanyId,
                x.AgreementCode,
                x.ZoneName,
                x.ZoneClassification,
                x.BasePickupFee,
                x.IncludedWeightBaseKg,
                x.PricePerExcessKg,
                x.SpecialHandlingPalletFee,
                x.FreeWaitTimeMinutes,
                x.DetentionFeePerHour,
                x.IsActive,
                x.Notes
            ))
            .ToListAsync(ct);

        return new PagedResult<PickupZoneTariffAgreementDto>(items, totalCount, pageNumber, pageSize);
    }

    public async Task<Result<PickupZoneTariffAgreementDto>> CreateTariffAgreementAsync(CreatePickupZoneTariffAgreementDto dto, CancellationToken ct = default)
    {
        var exists = await _context.PickupZoneTariffAgreements
            .AnyAsync(x => x.CompanyId == dto.CompanyId && x.AgreementCode == dto.AgreementCode, ct);

        if (exists)
            return Result<PickupZoneTariffAgreementDto>.Failure($"Ya existe un convenio tarifario con el código {dto.AgreementCode}.");

        var agreement = new PickupZoneTariffAgreement
        {
            CompanyId = dto.CompanyId,
            AgreementCode = dto.AgreementCode,
            ZoneName = dto.ZoneName,
            ZoneClassification = dto.ZoneClassification,
            BasePickupFee = dto.BasePickupFee,
            IncludedWeightBaseKg = dto.IncludedWeightBaseKg,
            PricePerExcessKg = dto.PricePerExcessKg,
            SpecialHandlingPalletFee = dto.SpecialHandlingPalletFee,
            FreeWaitTimeMinutes = dto.FreeWaitTimeMinutes,
            DetentionFeePerHour = dto.DetentionFeePerHour,
            IsActive = true,
            Notes = dto.Notes,
            CreatedBy = "SYSTEM",
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.PickupZoneTariffAgreements.Add(agreement);
        await _context.SaveChangesAsync(ct);

        var resultDto = new PickupZoneTariffAgreementDto(
            agreement.Id,
            agreement.CompanyId,
            agreement.AgreementCode,
            agreement.ZoneName,
            agreement.ZoneClassification,
            agreement.BasePickupFee,
            agreement.IncludedWeightBaseKg,
            agreement.PricePerExcessKg,
            agreement.SpecialHandlingPalletFee,
            agreement.FreeWaitTimeMinutes,
            agreement.DetentionFeePerHour,
            agreement.IsActive,
            agreement.Notes
        );

        return Result<PickupZoneTariffAgreementDto>.Success(resultDto);
    }
}
