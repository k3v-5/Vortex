using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Vortex.Application.Dtos;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;

namespace Vortex.Infrastructure.Services;

public partial class OccupationalHealthService
{
    public async Task<IReadOnlyList<DrugAlcoholTestRecordDto>> GetDrugAlcoholTestsAsync(int companyId, string? filter = null, DrugTestResultStatus? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.DrugAlcoholTestRecords
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(x => x.TestFolio.ToLower().Contains(term) ||
                                     x.EmployeeFullName.ToLower().Contains(term) ||
                                     x.ChainOfCustodyFolio.ToLower().Contains(term) ||
                                     x.CertifiedLaboratoryName.ToLower().Contains(term));
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.ResultStatus == status.Value);
        }

        var list = await query.OrderByDescending(x => x.TestDateUtc).ToListAsync(ct);
        return list.Select(MapToDrugTestDto).ToList();
    }

    public async Task<DrugAlcoholTestRecordDto> CreateDrugAlcoholTestAsync(CreateDrugAlcoholTestDto dto, CancellationToken ct = default)
    {
        var validation = await _createDrugTestValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var policy = _policyProvider.GetPolicy<IOccupationalHealthPolicy>(dto.CompanyId);

        bool isAlcoholNegative = dto.BreathAlcoholLevel <= policy.MaxAlcoholToleranceMgL;
        var action = dto.AdministrativeAction;

        if (!isAlcoholNegative || dto.ResultStatus == DrugTestResultStatus.PositiveConfirmed)
        {
            action = SubstanceActionTaken.SuspendedPendingConfirmation;
        }

        int countToday = await _dbContext.DrugAlcoholTestRecords.CountAsync(x => x.CompanyId == dto.CompanyId, ct);
        string folio = $"TOX-{DateTime.UtcNow:yyyyMMdd}-{countToday + 1:D4}";

        var test = new DrugAlcoholTestRecord
        {
            CompanyId = dto.CompanyId,
            TestFolio = folio,
            EmployeeId = dto.EmployeeId,
            EmployeeFullName = dto.EmployeeFullName,
            Reason = dto.Reason,
            TestType = dto.TestType,
            TestDateUtc = dto.TestDateUtc,
            BreathAlcoholLevel = dto.BreathAlcoholLevel,
            IsAlcoholNegative = isAlcoholNegative,
            SubstancesDetectedSummary = dto.SubstancesDetectedSummary,
            ResultStatus = dto.ResultStatus,
            CertifiedLaboratoryName = dto.CertifiedLaboratoryName,
            ChainOfCustodyFolio = dto.ChainOfCustodyFolio,
            MedicalReviewOfficerName = dto.MedicalReviewOfficerName,
            AdministrativeAction = action,
            IsClearinghouseReported = dto.IsClearinghouseReported,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.DrugAlcoholTestRecords.Add(test);
        await _dbContext.SaveChangesAsync(ct);

        return MapToDrugTestDto(test);
    }

    public async Task<IReadOnlyList<OccupationalDisabilityRecordDto>> GetDisabilitiesAsync(int companyId, string? filter = null, DisabilityStatus? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.OccupationalDisabilityRecords
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(x => x.ImssFolio.ToLower().Contains(term) ||
                                     x.EmployeeFullName.ToLower().Contains(term) ||
                                     x.MedicalDiagnosisCie10.ToLower().Contains(term) ||
                                     x.ImssClinicNumber.ToLower().Contains(term));
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        var list = await query.OrderByDescending(x => x.StartDate).ToListAsync(ct);
        return list.Select(MapToDisabilityDto).ToList();
    }

    public async Task<OccupationalDisabilityRecordDto> CreateDisabilityAsync(CreateOccupationalDisabilityDto dto, CancellationToken ct = default)
    {
        var validation = await _createDisabilityValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var record = new OccupationalDisabilityRecord
        {
            CompanyId = dto.CompanyId,
            ImssFolio = dto.ImssFolio,
            EmployeeId = dto.EmployeeId,
            EmployeeFullName = dto.EmployeeFullName,
            DisabilityType = dto.DisabilityType,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            AuthorizedDays = dto.AuthorizedDays,
            MedicalDiagnosisCie10 = dto.MedicalDiagnosisCie10,
            TreatingDoctorName = dto.TreatingDoctorName,
            ImssClinicNumber = dto.ImssClinicNumber,
            Status = DisabilityStatus.PendingApproval,
            HasAccidentInvestigationReport = dto.HasAccidentInvestigationReport,
            SubsidyPercentage = dto.SubsidyPercentage,
            ClinicalEvidenceUrl = dto.ClinicalEvidenceUrl,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.OccupationalDisabilityRecords.Add(record);
        await _dbContext.SaveChangesAsync(ct);

        return MapToDisabilityDto(record);
    }

    public async Task<OccupationalDisabilityRecordDto> AuthorizeDisabilityAsync(int id, AuthorizeDisabilityDto dto, CancellationToken ct = default)
    {
        var validation = await _authorizeDisabilityValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var record = await _dbContext.OccupationalDisabilityRecords
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted, ct);

        if (record == null)
            throw new KeyNotFoundException($"No se encontró el registro de incapacidad con ID {id}.");

        record.Status = dto.Approve ? DisabilityStatus.AuthorizedByHR : DisabilityStatus.Rejected;
        record.AuthorizedByHrUser = dto.AuthorizedByHrUser;
        record.AuthorizedAtUtc = DateTime.UtcNow;
        record.UpdatedAtUtc = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync(ct);

        return MapToDisabilityDto(record);
    }

    private static DrugAlcoholTestRecordDto MapToDrugTestDto(DrugAlcoholTestRecord t) =>
        new(
            t.Id,
            t.CompanyId,
            t.TestFolio,
            t.EmployeeId,
            t.EmployeeFullName,
            t.Reason,
            t.TestType,
            t.TestDateUtc,
            t.BreathAlcoholLevel,
            t.IsAlcoholNegative,
            t.SubstancesDetectedSummary,
            t.ResultStatus,
            t.CertifiedLaboratoryName,
            t.ChainOfCustodyFolio,
            t.MedicalReviewOfficerName,
            t.AdministrativeAction,
            t.IsClearinghouseReported
        );

    private static OccupationalDisabilityRecordDto MapToDisabilityDto(OccupationalDisabilityRecord d) =>
        new(
            d.Id,
            d.CompanyId,
            d.ImssFolio,
            d.EmployeeId,
            d.EmployeeFullName,
            d.DisabilityType,
            d.StartDate,
            d.EndDate,
            d.AuthorizedDays,
            d.MedicalDiagnosisCie10,
            d.TreatingDoctorName,
            d.ImssClinicNumber,
            d.Status,
            d.AuthorizedByHrUser,
            d.AuthorizedAtUtc,
            d.HasAccidentInvestigationReport,
            d.SubsidyPercentage,
            d.ClinicalEvidenceUrl
        );
}
