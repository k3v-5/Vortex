using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Application.Validators;
using Vortex.Common.Results;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Services;

public partial class CargoInsuranceService
{
    public async Task<PagedResult<AccidentSiniestroRecordDto>> GetSiniestrosAsync(int companyId, int page = 1, int pageSize = 20, string? status = null, CancellationToken ct = default)
    {
        var query = _context.AccidentSiniestroRecords
            .AsNoTracking()
            .Include(s => s.AdjusterAssessment)
            .Include(s => s.CargoClaims)
            .Include(s => s.Indemnifications)
            .Where(s => s.CompanyId == companyId);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(s => s.SiniestroStatus == status);

        var total = await query.CountAsync(ct);
        var entities = await query
            .OrderByDescending(s => s.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        var items = entities.Select(MapSiniestroToDto).ToList();
        return new PagedResult<AccidentSiniestroRecordDto>(items, total, page, pageSize);
    }

    public async Task<Result<AccidentSiniestroRecordDto>> GetSiniestroByIdAsync(int id, int companyId, CancellationToken ct = default)
    {
        var s = await _context.AccidentSiniestroRecords
            .AsNoTracking()
            .Include(x => x.AdjusterAssessment)
            .Include(x => x.CargoClaims)
            .Include(x => x.Indemnifications)
            .FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == companyId, ct);

        if (s == null)
            return Result<AccidentSiniestroRecordDto>.Failure($"No se encontró el siniestro con ID {id}.");

        return Result<AccidentSiniestroRecordDto>.Success(MapSiniestroToDto(s));
    }

    public async Task<Result<AccidentSiniestroRecordDto>> CreateSiniestroAsync(CreateAccidentSiniestroRecordDto dto, int companyId, string user, CancellationToken ct = default)
    {
        var validator = new CreateAccidentSiniestroRecordValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<AccidentSiniestroRecordDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var now = DateTime.UtcNow;
        var countThisMonth = await _context.AccidentSiniestroRecords
            .CountAsync(s => s.CompanyId == companyId && s.CreatedAtUtc.Year == now.Year && s.CreatedAtUtc.Month == now.Month, ct);
        var siniestroFolio = $"SIN-{now:yyyyMM}-{(countThisMonth + 1):D4}";

        var siniestro = new AccidentSiniestroRecord
        {
            CompanyId = companyId,
            SiniestroFolio = siniestroFolio,
            InsuranceReportNumber = dto.InsuranceReportNumber.Trim(),
            InsurancePolicyId = dto.InsurancePolicyId,
            AssignmentOrderId = dto.AssignmentOrderId,
            AssignmentOrderFolio = dto.AssignmentOrderFolio?.Trim(),
            UnitId = dto.UnitId,
            UnitEconomicNumber = dto.UnitEconomicNumber.Trim(),
            TrailerEconomicNumber = dto.TrailerEconomicNumber?.Trim(),
            OperatorEmployeeId = dto.OperatorEmployeeId,
            OperatorName = dto.OperatorName.Trim(),
            IncidentDateUtc = dto.IncidentDateUtc,
            HighwayLocationDescription = dto.HighwayLocationDescription.Trim(),
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            SiniestroType = dto.SiniestroType.Trim(),
            SiniestroSeverity = string.IsNullOrWhiteSpace(dto.SiniestroSeverity) ? "LEVE" : dto.SiniestroSeverity.Trim(),
            HasInjuries = dto.HasInjuries,
            InjuredPersonsCount = dto.InjuredPersonsCount,
            HasFatalities = dto.HasFatalities,
            FatalitiesCount = dto.FatalitiesCount,
            IsCompanyAtFault = dto.IsCompanyAtFault,
            RequiresCraneTowTruck = dto.RequiresCraneTowTruck,
            TowYardLocation = dto.TowYardLocation?.Trim() ?? string.Empty,
            SiniestroStatus = "REPORTADO",
            DriverDeclarationStatement = dto.DriverDeclarationStatement?.Trim() ?? string.Empty,
            LegalRepresentativeAssigned = dto.LegalRepresentativeAssigned?.Trim() ?? string.Empty,
            Notes = dto.Notes?.Trim() ?? string.Empty,
            CreatedAtUtc = now,
            CreatedBy = user
        };

        _context.AccidentSiniestroRecords.Add(siniestro);
        await _context.SaveChangesAsync(ct);

        return await GetSiniestroByIdAsync(siniestro.Id, companyId, ct);
    }

    public async Task<Result<SiniestroAdjusterAssessmentDto>> CreateAdjusterAssessmentAsync(RegisterAdjusterAssessmentDto dto, int companyId, string user, CancellationToken ct = default)
    {
        var validator = new RegisterAdjusterAssessmentValidator();
        var validation = await validator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            return Result<SiniestroAdjusterAssessmentDto>.Failure(string.Join("; ", validation.Errors.Select(e => e.ErrorMessage)));

        var siniestro = await _context.AccidentSiniestroRecords
            .Include(s => s.AdjusterAssessment)
            .FirstOrDefaultAsync(s => s.Id == dto.AccidentSiniestroRecordId && s.CompanyId == companyId, ct);

        if (siniestro == null)
            return Result<SiniestroAdjusterAssessmentDto>.Failure($"No se encontró el siniestro vial {dto.AccidentSiniestroRecordId}.");

        var totalEstimated = dto.EstimatedTractorRepairCost + dto.EstimatedTrailerRepairCost + dto.EstimatedCargoLossCost + dto.EstimatedThirdPartyDamageCost;

        if (siniestro.AdjusterAssessment == null)
        {
            var assessment = new SiniestroAdjusterAssessment
            {
                CompanyId = companyId,
                AccidentSiniestroRecordId = siniestro.Id,
                AdjusterFullName = dto.AdjusterFullName.Trim(),
                InsuranceCompanyName = dto.InsuranceCompanyName.Trim(),
                AdjusterLicenseNumber = dto.AdjusterLicenseNumber?.Trim() ?? string.Empty,
                AdjusterContactPhone = dto.AdjusterContactPhone?.Trim() ?? string.Empty,
                AssessmentDateUtc = DateTime.UtcNow,
                ResponsibilityVerdict = dto.ResponsibilityVerdict.Trim(),
                TractorDamageVerdict = dto.TractorDamageVerdict?.Trim() ?? "SIN_DANO",
                TrailerDamageVerdict = dto.TrailerDamageVerdict?.Trim() ?? "SIN_DANO",
                CargoDamageVerdict = dto.CargoDamageVerdict?.Trim() ?? "SIN_DANO",
                EstimatedTractorRepairCost = dto.EstimatedTractorRepairCost,
                EstimatedTrailerRepairCost = dto.EstimatedTrailerRepairCost,
                EstimatedCargoLossCost = dto.EstimatedCargoLossCost,
                EstimatedThirdPartyDamageCost = dto.EstimatedThirdPartyDamageCost,
                TotalEstimatedLossAmount = totalEstimated,
                DeductiblePayableAmount = dto.DeductiblePayableAmount,
                AssignedWorkshopName = dto.AssignedWorkshopName?.Trim() ?? string.Empty,
                SettlementAgreementNumber = dto.SettlementAgreementNumber?.Trim() ?? string.Empty,
                AssessmentNotes = dto.AssessmentNotes?.Trim() ?? string.Empty,
                CreatedAtUtc = DateTime.UtcNow,
                CreatedBy = user
            };
            _context.SiniestroAdjusterAssessments.Add(assessment);
            siniestro.AdjusterAssessment = assessment;
        }
        else
        {
            siniestro.AdjusterAssessment.AdjusterFullName = dto.AdjusterFullName.Trim();
            siniestro.AdjusterAssessment.InsuranceCompanyName = dto.InsuranceCompanyName.Trim();
            siniestro.AdjusterAssessment.ResponsibilityVerdict = dto.ResponsibilityVerdict.Trim();
            siniestro.AdjusterAssessment.TractorDamageVerdict = dto.TractorDamageVerdict?.Trim() ?? siniestro.AdjusterAssessment.TractorDamageVerdict;
            siniestro.AdjusterAssessment.TrailerDamageVerdict = dto.TrailerDamageVerdict?.Trim() ?? siniestro.AdjusterAssessment.TrailerDamageVerdict;
            siniestro.AdjusterAssessment.CargoDamageVerdict = dto.CargoDamageVerdict?.Trim() ?? siniestro.AdjusterAssessment.CargoDamageVerdict;
            siniestro.AdjusterAssessment.EstimatedTractorRepairCost = dto.EstimatedTractorRepairCost;
            siniestro.AdjusterAssessment.EstimatedTrailerRepairCost = dto.EstimatedTrailerRepairCost;
            siniestro.AdjusterAssessment.EstimatedCargoLossCost = dto.EstimatedCargoLossCost;
            siniestro.AdjusterAssessment.EstimatedThirdPartyDamageCost = dto.EstimatedThirdPartyDamageCost;
            siniestro.AdjusterAssessment.TotalEstimatedLossAmount = totalEstimated;
            siniestro.AdjusterAssessment.DeductiblePayableAmount = dto.DeductiblePayableAmount;
            siniestro.AdjusterAssessment.AssignedWorkshopName = dto.AssignedWorkshopName?.Trim() ?? siniestro.AdjusterAssessment.AssignedWorkshopName;
            siniestro.AdjusterAssessment.SettlementAgreementNumber = dto.SettlementAgreementNumber?.Trim() ?? siniestro.AdjusterAssessment.SettlementAgreementNumber;
            siniestro.AdjusterAssessment.AssessmentNotes = dto.AssessmentNotes?.Trim() ?? siniestro.AdjusterAssessment.AssessmentNotes;
            siniestro.AdjusterAssessment.UpdatedAtUtc = DateTime.UtcNow;
            siniestro.AdjusterAssessment.UpdatedBy = user;
        }

        siniestro.SiniestroStatus = "DICTAMINADO";
        siniestro.UpdatedAtUtc = DateTime.UtcNow;
        siniestro.UpdatedBy = user;

        await _context.SaveChangesAsync(ct);

        var a = siniestro.AdjusterAssessment;
        var assessmentDto = new SiniestroAdjusterAssessmentDto(
            a.Id, a.CompanyId, a.AccidentSiniestroRecordId, a.AdjusterFullName, a.InsuranceCompanyName,
            a.AdjusterLicenseNumber, a.AdjusterContactPhone, a.AssessmentDateUtc, a.ResponsibilityVerdict,
            a.TractorDamageVerdict, a.TrailerDamageVerdict, a.CargoDamageVerdict, a.EstimatedTractorRepairCost,
            a.EstimatedTrailerRepairCost, a.EstimatedCargoLossCost, a.EstimatedThirdPartyDamageCost,
            a.TotalEstimatedLossAmount, a.DeductiblePayableAmount, a.AssignedWorkshopName,
            a.SettlementAgreementNumber, a.AssessmentNotes, a.CreatedAtUtc
        );

        return Result<SiniestroAdjusterAssessmentDto>.Success(assessmentDto);
    }

    private static AccidentSiniestroRecordDto MapSiniestroToDto(AccidentSiniestroRecord s)
    {
        return new AccidentSiniestroRecordDto(
            s.Id, s.CompanyId, s.SiniestroFolio, s.InsuranceReportNumber, s.InsurancePolicyId,
            s.AssignmentOrderId, s.AssignmentOrderFolio, s.UnitId, s.UnitEconomicNumber, s.TrailerEconomicNumber,
            s.OperatorEmployeeId, s.OperatorName, s.IncidentDateUtc, s.HighwayLocationDescription,
            s.Latitude, s.Longitude, s.SiniestroType, s.SiniestroSeverity, s.HasInjuries, s.InjuredPersonsCount,
            s.HasFatalities, s.FatalitiesCount, s.IsCompanyAtFault, s.RequiresCraneTowTruck, s.TowYardLocation,
            s.SiniestroStatus, s.DriverDeclarationStatement, s.LegalRepresentativeAssigned, s.Notes, s.CreatedAtUtc,
            s.AdjusterAssessment == null ? null : new SiniestroAdjusterAssessmentDto(
                s.AdjusterAssessment.Id, s.AdjusterAssessment.CompanyId, s.AdjusterAssessment.AccidentSiniestroRecordId,
                s.AdjusterAssessment.AdjusterFullName, s.AdjusterAssessment.InsuranceCompanyName,
                s.AdjusterAssessment.AdjusterLicenseNumber, s.AdjusterAssessment.AdjusterContactPhone,
                s.AdjusterAssessment.AssessmentDateUtc, s.AdjusterAssessment.ResponsibilityVerdict,
                s.AdjusterAssessment.TractorDamageVerdict, s.AdjusterAssessment.TrailerDamageVerdict,
                s.AdjusterAssessment.CargoDamageVerdict, s.AdjusterAssessment.EstimatedTractorRepairCost,
                s.AdjusterAssessment.EstimatedTrailerRepairCost, s.AdjusterAssessment.EstimatedCargoLossCost,
                s.AdjusterAssessment.EstimatedThirdPartyDamageCost, s.AdjusterAssessment.TotalEstimatedLossAmount,
                s.AdjusterAssessment.DeductiblePayableAmount, s.AdjusterAssessment.AssignedWorkshopName,
                s.AdjusterAssessment.SettlementAgreementNumber, s.AdjusterAssessment.AssessmentNotes,
                s.AdjusterAssessment.CreatedAtUtc
            ),
            s.CargoClaims.Select(c => new CargoDamageClaimRecordDto(
                c.Id, c.CompanyId, c.ClaimFolio, c.AccidentSiniestroRecordId, c.AssignmentOrderId,
                c.AssignmentOrderFolio, c.CustomerId, c.CustomerBusinessName, c.GoodsDescription,
                c.SerialOrVinNumber, c.DamageOrigin, c.DamageExternalPart, c.DamageType, c.DamageSeverity,
                c.ClaimedDamageAmount, c.AssessedDamageAmount, c.DeductibleApplicableAmount,
                c.InsuranceCoveredAmount, c.OperatorLiabilityAmount, c.CompanyAbsorbedAmount,
                c.ResolutionType, c.ClaimStatus, c.IsQualityInspectionApproved, c.QualityInspectorUser,
                c.QualityInspectedAtUtc, c.ResolutionNotes, c.CreatedAtUtc
            )).ToList(),
            s.Indemnifications.Select(r => new InsuranceIndemnificationRecoveryDto(
                r.Id, r.CompanyId, r.RecoveryFolio, r.AccidentSiniestroRecordId, r.CargoDamageClaimRecordId,
                r.InsuranceCarrierName, r.PaymentConcept, r.IndemnifiedGrossAmount, r.DeductibleSubtractedAmount,
                r.NetSettlementPaidAmount, r.Currency, r.SettlementDateUtc, r.PaymentMethod,
                r.BankReferenceTrackingNumber, r.BankAccountId, r.RecoveryStatus, r.Notes, r.CreatedAtUtc
            )).ToList()
        );
    }
}
