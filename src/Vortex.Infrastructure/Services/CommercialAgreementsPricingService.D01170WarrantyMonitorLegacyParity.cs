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
    public async Task<Result<List<FleetWarrantyClaimMonitorLegacyDto>>> QueryFleetWarrantyMonitorLegacyAsync(
        int companyId,
        string? carrierRigCode = null,
        string? modelCode = null,
        string? engineSerial = null,
        string? vehicleVin = null,
        int? modelYear = null,
        string? warrantyFilter = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<List<FleetWarrantyClaimMonitorLegacyDto>>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.FleetWarrantyClaimMonitorRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(carrierRigCode))
            query = query.Where(x => x.CarrierRigCode.Contains(carrierRigCode.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(modelCode))
            query = query.Where(x => x.ModelCode.Contains(modelCode.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(engineSerial))
            query = query.Where(x => x.EngineSerial.Contains(engineSerial.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(vehicleVin))
            query = query.Where(x => x.VehicleVin.Contains(vehicleVin.Trim(), StringComparison.OrdinalIgnoreCase));

        if (modelYear.HasValue && modelYear.Value > 0)
            query = query.Where(x => x.ModelYear == modelYear.Value);

        if (!string.IsNullOrWhiteSpace(warrantyFilter))
        {
            var wf = warrantyFilter.Trim().ToUpperInvariant();
            if (wf == "VIGENTE") query = query.Where(x => !x.IsAlertHighlighted && x.IsWarrantyActive);
            else if (wf == "VENCIDA") query = query.Where(x => x.IsAlertHighlighted || !x.IsWarrantyActive);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.ClaimFolio.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.VehicleVin.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.OemManufacturer.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        var items = await query.OrderByDescending(x => x.IsAlertHighlighted).ThenBy(x => x.WarrantyExpirationDateUtc).ToListAsync(ct);
        return Result<List<FleetWarrantyClaimMonitorLegacyDto>>.Success(items.Select(MapWarrantyDto).ToList());
    }

    public async Task<Result<FleetWarrantyClaimMonitorLegacyDto>> SaveFleetWarrantyClaimLegacyAsync(
        SaveFleetWarrantyClaimLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new SaveFleetWarrantyClaimLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<FleetWarrantyClaimMonitorLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        var folio = request.ClaimFolio.Trim().ToUpperInvariant();
        var actor = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();
        var (isAlert, reason) = EvaluateWarrantyAlert(request.WarrantyExpirationDateUtc, request.MileageLimitKm, request.CurrentKm);

        var entity = await _dbContext.FleetWarrantyClaimMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == request.CompanyId && x.ClaimFolio == folio, ct);

        if (entity == null)
        {
            entity = new FleetWarrantyClaimMonitorRecord
            {
                CompanyId = request.CompanyId,
                ClaimFolio = folio,
                CarrierRigCode = request.CarrierRigCode.Trim().ToUpperInvariant(),
                ModelCode = request.ModelCode.Trim().ToUpperInvariant(),
                EngineSerial = request.EngineSerial.Trim().ToUpperInvariant(),
                VehicleVin = request.VehicleVin.Trim().ToUpperInvariant(),
                ModelYear = request.ModelYear,
                OemManufacturer = request.OemManufacturer.Trim(),
                WarrantyExpirationDateUtc = request.WarrantyExpirationDateUtc.Date,
                CurrentKm = request.CurrentKm,
                MileageLimitKm = request.MileageLimitKm,
                ClaimedAmount = request.ClaimedAmount,
                ApprovedAmount = request.ApprovedAmount,
                CreditNoteFolio = request.CreditNoteFolio.Trim().ToUpperInvariant(),
                IsWarrantyActive = request.IsWarrantyActive,
                IsAlertHighlighted = isAlert,
                AlertReason = reason,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = actor
            };
            _dbContext.FleetWarrantyClaimMonitorRecords.Add(entity);
        }
        else
        {
            entity.CarrierRigCode = request.CarrierRigCode.Trim().ToUpperInvariant();
            entity.ModelCode = request.ModelCode.Trim().ToUpperInvariant();
            entity.EngineSerial = request.EngineSerial.Trim().ToUpperInvariant();
            entity.VehicleVin = request.VehicleVin.Trim().ToUpperInvariant();
            entity.ModelYear = request.ModelYear;
            entity.OemManufacturer = request.OemManufacturer.Trim();
            entity.WarrantyExpirationDateUtc = request.WarrantyExpirationDateUtc.Date;
            entity.CurrentKm = request.CurrentKm;
            entity.MileageLimitKm = request.MileageLimitKm;
            entity.ClaimedAmount = request.ClaimedAmount;
            entity.ApprovedAmount = request.ApprovedAmount;
            entity.CreditNoteFolio = request.CreditNoteFolio.Trim().ToUpperInvariant();
            entity.IsWarrantyActive = request.IsWarrantyActive;
            entity.IsAlertHighlighted = isAlert;
            entity.AlertReason = reason;
            entity.UpdatedAtUtc = DateTime.UtcNow;
            entity.UpdatedBy = actor;
        }

        await _dbContext.SaveChangesAsync(ct);
        return Result<FleetWarrantyClaimMonitorLegacyDto>.Success(MapWarrantyDto(entity));
    }

    public async Task<Result<FleetWarrantyClaimMonitorLegacyDto>> AuthorizeFleetWarrantyClaimLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<FleetWarrantyClaimMonitorLegacyDto>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.FleetWarrantyClaimMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<FleetWarrantyClaimMonitorLegacyDto>.Failure("No se encontró el reclamo de garantía.", "NOT_FOUND");

        var actor = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        entity.IsAuthorized = true;
        entity.AuthorizedBy = actor;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = actor;

        await _dbContext.SaveChangesAsync(ct);
        return Result<FleetWarrantyClaimMonitorLegacyDto>.Success(MapWarrantyDto(entity));
    }

    public async Task<Result<bool>> DeleteFleetWarrantyClaimLegacyAsync(
        int companyId,
        int recordId,
        string? user = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0 || recordId <= 0)
            return Result<bool>.Failure("CompanyId y RecordId son obligatorios.", "VALIDATION_ERROR");

        var entity = await _dbContext.FleetWarrantyClaimMonitorRecords
            .FirstOrDefaultAsync(x => !x.IsDeleted && x.CompanyId == companyId && x.Id == recordId, ct);
        if (entity == null)
            return Result<bool>.Failure("No se encontró el registro de garantía para eliminar.", "NOT_FOUND");
        if (entity.IsAuthorized)
            return Result<bool>.Failure("No se puede eliminar un registro de garantía ya autorizado.", "CANNOT_DELETE_AUTHORIZED_CLAIM");

        entity.IsDeleted = true;
        entity.DeletedAtUtc = DateTime.UtcNow;
        entity.DeletedBy = string.IsNullOrWhiteSpace(user) ? "SYSTEM" : user.Trim();
        await _dbContext.SaveChangesAsync(ct);
        return Result<bool>.Success(true);
    }

    // Legacy brwMonitoreoGarantia.aspx.cs gvDatos_RowDataBound rule: highlights red if expired or MileageLimitKm > 0 and CurrentKm > limit.
    private static (bool IsAlert, string Reason) EvaluateWarrantyAlert(DateTime expirationDateUtc, decimal mileageLimitKm, decimal currentKm)
    {
        var dateExpired = DateTime.UtcNow.Date > expirationDateUtc.Date;
        var kmExceeded = mileageLimitKm > 0m && currentKm > mileageLimitKm;
        if (dateExpired && kmExceeded) return (true, "VENCIDA_Y_KM");
        if (dateExpired) return (true, "VENCIDA_POR_FECHA");
        if (kmExceeded) return (true, "EXCEDE_KILOMETRAJE");
        return (false, "VIGENTE");
    }

    private static FleetWarrantyClaimMonitorLegacyDto MapWarrantyDto(FleetWarrantyClaimMonitorRecord e) =>
        new(
            e.Id,
            e.CompanyId,
            e.ClaimFolio,
            e.CarrierRigCode,
            e.ModelCode,
            e.EngineSerial,
            e.VehicleVin,
            e.ModelYear,
            e.OemManufacturer,
            e.WarrantyExpirationDateUtc,
            e.CurrentKm,
            e.MileageLimitKm,
            e.ClaimedAmount,
            e.ApprovedAmount,
            e.CreditNoteFolio,
            e.IsWarrantyActive,
            e.IsAlertHighlighted,
            e.AlertReason,
            e.IsAuthorized,
            e.AuthorizedBy);
}
