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

public partial class ExecutiveBiService
{
    public async Task<Result<InsuranceIndemnityRecoverySummaryLegacyDto>> QueryInsuranceIndemnityRecoveriesLegacyAsync(
        int companyId,
        string? carrierName = null,
        string? search = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<InsuranceIndemnityRecoverySummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.InsuranceIndemnityRecoveryRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(carrierName) && !string.Equals(carrierName, "TODAS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.InsuranceCarrierName.Contains(carrierName.Trim()));

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.InsuranceCarrierName.Contains(term) ||
                x.PaymentConcept.Contains(term) ||
                x.BankReferenceTrackingNumber.Contains(term));
        }

        var rows = await query.OrderByDescending(x => x.PaymentDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var items = rows.Select(MapIndemnityDto).ToList();

        return Result<InsuranceIndemnityRecoverySummaryLegacyDto>.Success(new InsuranceIndemnityRecoverySummaryLegacyDto(
            items.Count,
            items.Sum(i => i.IndemnifiedGrossAmount),
            items.Sum(i => i.DeductibleSubtractedAmount),
            items.Sum(i => i.NetRecoveredAmount),
            items));
    }

    public async Task<Result<InsuranceIndemnityRecoveryLegacyDto>> UpsertInsuranceIndemnityRecoveryLegacyAsync(
        UpsertInsuranceIndemnityRecoveryLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertInsuranceIndemnityRecoveryLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<InsuranceIndemnityRecoveryLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        if (request.DeductibleSubtractedAmount > request.IndemnifiedGrossAmount)
            return Result<InsuranceIndemnityRecoveryLegacyDto>.Failure("El deducible no puede exceder el monto bruto indemnizado.", "DEDUCTIBLE_EXCEEDS_GROSS");

        InsuranceIndemnityRecoveryRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.InsuranceIndemnityRecoveryRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<InsuranceIndemnityRecoveryLegacyDto>.Failure($"Recuperación de seguro #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new InsuranceIndemnityRecoveryRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.InsuranceIndemnityRecoveryRecords.Add(entity);
        }

        entity.AccidentSiniestroRecordId = request.AccidentSiniestroRecordId;
        entity.InsuranceCarrierName = request.InsuranceCarrierName.Trim();
        entity.PaymentConcept = request.PaymentConcept.Trim();
        entity.IndemnifiedGrossAmount = request.IndemnifiedGrossAmount;
        entity.DeductibleSubtractedAmount = request.DeductibleSubtractedAmount;
        entity.NetRecoveredAmount = request.IndemnifiedGrossAmount - request.DeductibleSubtractedAmount;
        entity.BankReferenceTrackingNumber = request.BankReferenceTrackingNumber.Trim();
        entity.PaymentDateUtc = request.PaymentDateUtc;
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<InsuranceIndemnityRecoveryLegacyDto>.Success(MapIndemnityDto(entity));
    }

    public async Task<Result<Nom068PhysicalMechanicalSummaryLegacyDto>> QueryNom068InspectionsLegacyAsync(
        int companyId,
        string? economicNumber = null,
        string? inspectionType = null,
        string? overallResult = null,
        bool? onlyOutOfService = null,
        CancellationToken ct = default)
    {
        if (companyId <= 0)
            return Result<Nom068PhysicalMechanicalSummaryLegacyDto>.Failure("CompanyId es obligatorio.", "VALIDATION_ERROR");

        var query = _dbContext.Nom068PhysicalMechanicalInspectionRecords
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(economicNumber))
            query = query.Where(x => x.EconomicNumber.Contains(economicNumber.Trim()));

        if (!string.IsNullOrWhiteSpace(inspectionType) && !string.Equals(inspectionType, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.InspectionType == inspectionType.Trim().ToUpperInvariant());

        if (!string.IsNullOrWhiteSpace(overallResult) && !string.Equals(overallResult, "TODOS", StringComparison.OrdinalIgnoreCase))
            query = query.Where(x => x.OverallResult == overallResult.Trim().ToUpperInvariant());

        if (onlyOutOfService == true)
            query = query.Where(x => x.IsOutOfService);

        var rows = await query.OrderByDescending(x => x.InspectionDateUtc).ThenByDescending(x => x.Id).ToListAsync(ct);
        var items = rows.Select(MapNom068Dto).ToList();

        return Result<Nom068PhysicalMechanicalSummaryLegacyDto>.Success(new Nom068PhysicalMechanicalSummaryLegacyDto(
            items.Count,
            items.Count(i => i.OverallResult == "APROBADO"),
            items.Count(i => i.IsOutOfService),
            items.Count(i => i.MaintenanceOrderId is > 0),
            items));
    }

    public async Task<Result<Nom068PhysicalMechanicalInspectionLegacyDto>> UpsertNom068InspectionLegacyAsync(
        UpsertNom068PhysicalMechanicalInspectionLegacyRequest request,
        CancellationToken ct = default)
    {
        var val = await new UpsertNom068PhysicalMechanicalInspectionLegacyRequestValidator().ValidateAsync(request, ct);
        if (!val.IsValid)
            return Result<Nom068PhysicalMechanicalInspectionLegacyDto>.Failure(string.Join("; ", val.Errors.Select(e => e.ErrorMessage)), "VALIDATION_ERROR");

        Nom068PhysicalMechanicalInspectionRecord entity;
        if (request.Id > 0)
        {
            var existing = await _dbContext.Nom068PhysicalMechanicalInspectionRecords
                .FirstOrDefaultAsync(x => x.Id == request.Id && x.CompanyId == request.CompanyId && !x.IsDeleted, ct);
            if (existing == null)
                return Result<Nom068PhysicalMechanicalInspectionLegacyDto>.Failure($"Inspección físico-mecánica #{request.Id} no encontrada.", "NOT_FOUND");
            entity = existing;
        }
        else
        {
            entity = new Nom068PhysicalMechanicalInspectionRecord
            {
                CompanyId = request.CompanyId,
                CreatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim()
            };
            _dbContext.Nom068PhysicalMechanicalInspectionRecords.Add(entity);
        }

        var result = request.OverallResult.Trim().ToUpperInvariant();
        entity.InspectionFolio = request.InspectionFolio.Trim();
        entity.EconomicNumber = request.EconomicNumber.Trim().ToUpperInvariant();
        entity.OperatorName = request.OperatorName.Trim();
        entity.InspectorName = request.InspectorName.Trim();
        entity.InspectionDateUtc = request.InspectionDateUtc;
        entity.InspectionType = string.IsNullOrWhiteSpace(request.InspectionType) ? "PREVIA_VIAJE" : request.InspectionType.Trim().ToUpperInvariant();
        entity.OverallResult = result;
        entity.IsOutOfService = result == "RECHAZADO" || request.IsOutOfService;
        entity.MaintenanceOrderId = request.MaintenanceOrderId;
        entity.FindingsNotes = request.FindingsNotes.Trim();
        entity.UpdatedAtUtc = DateTime.UtcNow;
        entity.UpdatedBy = string.IsNullOrWhiteSpace(request.User) ? "SYSTEM" : request.User.Trim();

        await _dbContext.SaveChangesAsync(ct);
        return Result<Nom068PhysicalMechanicalInspectionLegacyDto>.Success(MapNom068Dto(entity));
    }

    private static InsuranceIndemnityRecoveryLegacyDto MapIndemnityDto(InsuranceIndemnityRecoveryRecord x) => new(
        x.Id, x.CompanyId, x.AccidentSiniestroRecordId, x.InsuranceCarrierName, x.PaymentConcept,
        x.IndemnifiedGrossAmount, x.DeductibleSubtractedAmount, x.NetRecoveredAmount,
        x.BankReferenceTrackingNumber, x.PaymentDateUtc);

    private static Nom068PhysicalMechanicalInspectionLegacyDto MapNom068Dto(Nom068PhysicalMechanicalInspectionRecord x) => new(
        x.Id, x.CompanyId, x.InspectionFolio, x.EconomicNumber, x.OperatorName, x.InspectorName,
        x.InspectionDateUtc, x.InspectionType, x.OverallResult, x.IsOutOfService, x.MaintenanceOrderId, x.FindingsNotes);
}
