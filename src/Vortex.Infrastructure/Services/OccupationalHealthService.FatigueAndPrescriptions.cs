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
    public async Task<IReadOnlyList<DriverFatigueAssessmentNOM087Dto>> GetFatigueAssessmentsAsync(int companyId, string? filter = null, Nom087FatigueStatus? status = null, CancellationToken ct = default)
    {
        var query = _dbContext.DriverFatigueAssessmentsNOM087
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(x => x.AssessmentFolio.ToLower().Contains(term) ||
                                     x.EmployeeFullName.ToLower().Contains(term) ||
                                     x.VehicleEconomicNumber.ToLower().Contains(term) ||
                                     x.InspectorOrDoctorName.ToLower().Contains(term));
        }

        if (status.HasValue)
        {
            query = query.Where(x => x.Nom087ComplianceStatus == status.Value);
        }

        var list = await query.OrderByDescending(x => x.AssessmentDateUtc).ToListAsync(ct);
        return list.Select(MapToFatigueDto).ToList();
    }

    public async Task<DriverFatigueAssessmentNOM087Dto> CreateFatigueAssessmentAsync(CreateFatigueAssessmentDto dto, CancellationToken ct = default)
    {
        var validation = await _createFatigueValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        var policy = _policyProvider.GetPolicy<IOccupationalHealthPolicy>(dto.CompanyId);

        var complianceStatus = policy.EvaluateNom087Fatigue(
            dto.ConsecutiveRestHours,
            dto.AccumulatedDrivingHoursLast24,
            dto.BreathAlcoholReading,
            dto.FatigueScore
        );

        bool cleared = (complianceStatus == Nom087FatigueStatus.FitToDriveClear);

        int countToday = await _dbContext.DriverFatigueAssessmentsNOM087.CountAsync(x => x.CompanyId == dto.CompanyId, ct);
        string folio = $"FAT-{DateTime.UtcNow:yyyyMMdd}-{countToday + 1:D4}";

        var assessment = new DriverFatigueAssessmentNOM087
        {
            CompanyId = dto.CompanyId,
            AssessmentFolio = folio,
            EmployeeId = dto.EmployeeId,
            EmployeeFullName = dto.EmployeeFullName,
            AssessmentDateUtc = DateTime.UtcNow,
            VehicleEconomicNumber = dto.VehicleEconomicNumber,
            ConsecutiveRestHours = dto.ConsecutiveRestHours,
            AccumulatedDrivingHoursLast24 = dto.AccumulatedDrivingHoursLast24,
            BreathAlcoholReading = dto.BreathAlcoholReading,
            SystolicBp = dto.SystolicBp,
            DiastolicBp = dto.DiastolicBp,
            FatigueScore = dto.FatigueScore,
            Nom087ComplianceStatus = complianceStatus,
            InspectorOrDoctorName = dto.InspectorOrDoctorName,
            DispatchGateCleared = cleared,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.DriverFatigueAssessmentsNOM087.Add(assessment);
        await _dbContext.SaveChangesAsync(ct);

        return MapToFatigueDto(assessment);
    }

    public async Task<IReadOnlyList<OccupationalConsultationPrescriptionDto>> GetPrescriptionsAsync(int companyId, string? filter = null, CancellationToken ct = default)
    {
        var query = _dbContext.OccupationalConsultationPrescriptions
            .Where(x => x.CompanyId == companyId && !x.IsDeleted)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter))
        {
            var term = filter.Trim().ToLower();
            query = query.Where(x => x.PrescriptionFolio.ToLower().Contains(term) ||
                                     x.EmployeeFullName.ToLower().Contains(term) ||
                                     x.DiagnosisCie10.ToLower().Contains(term) ||
                                     x.TreatingDoctorName.ToLower().Contains(term));
        }

        var list = await query.OrderByDescending(x => x.ConsultationDateUtc).ToListAsync(ct);
        return list.Select(MapToPrescriptionDto).ToList();
    }

    public async Task<OccupationalConsultationPrescriptionDto> CreatePrescriptionAsync(CreateConsultationPrescriptionDto dto, CancellationToken ct = default)
    {
        var validation = await _createPrescriptionValidator.ValidateAsync(dto, ct);
        if (!validation.IsValid)
            throw new ValidationException(validation.Errors);

        int countToday = await _dbContext.OccupationalConsultationPrescriptions.CountAsync(x => x.CompanyId == dto.CompanyId, ct);
        string folio = $"RX-{DateTime.UtcNow:yyyyMMdd}-{countToday + 1:D4}";

        var pres = new OccupationalConsultationPrescription
        {
            CompanyId = dto.CompanyId,
            PrescriptionFolio = folio,
            EmployeeId = dto.EmployeeId,
            EmployeeFullName = dto.EmployeeFullName,
            ConsultationDateUtc = DateTime.UtcNow,
            ChiefComplaint = dto.ChiefComplaint,
            DiagnosisCie10 = dto.DiagnosisCie10,
            PrescribedMedications = dto.PrescribedMedications,
            IsSedativeDrowsinessRisk = dto.IsSedativeDrowsinessRisk,
            RestDaysGiven = dto.RestDaysGiven,
            TreatingDoctorName = dto.TreatingDoctorName,
            DoctorLicenseNumber = dto.DoctorLicenseNumber,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = "SYSTEM"
        };

        _dbContext.OccupationalConsultationPrescriptions.Add(pres);
        await _dbContext.SaveChangesAsync(ct);

        return MapToPrescriptionDto(pres);
    }

    private static DriverFatigueAssessmentNOM087Dto MapToFatigueDto(DriverFatigueAssessmentNOM087 f) =>
        new(
            f.Id,
            f.CompanyId,
            f.AssessmentFolio,
            f.EmployeeId,
            f.EmployeeFullName,
            f.AssessmentDateUtc,
            f.VehicleEconomicNumber,
            f.ConsecutiveRestHours,
            f.AccumulatedDrivingHoursLast24,
            f.BreathAlcoholReading,
            f.SystolicBp,
            f.DiastolicBp,
            f.FatigueScore,
            f.Nom087ComplianceStatus,
            f.InspectorOrDoctorName,
            f.DispatchGateCleared
        );

    private static OccupationalConsultationPrescriptionDto MapToPrescriptionDto(OccupationalConsultationPrescription p) =>
        new(
            p.Id,
            p.CompanyId,
            p.PrescriptionFolio,
            p.EmployeeId,
            p.EmployeeFullName,
            p.ConsultationDateUtc,
            p.ChiefComplaint,
            p.DiagnosisCie10,
            p.PrescribedMedications,
            p.IsSedativeDrowsinessRisk,
            p.RestDaysGiven,
            p.TreatingDoctorName,
            p.DoctorLicenseNumber
        );
}
